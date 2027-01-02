using System.Buffers.Binary;
using System.Reflection;
using System.Security.Cryptography;
using XSharp.Bosses.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.DigLabour;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using XSharp.Graphics;
using Xunit;
using Phase = XSharp.Bosses.X1.SparkMandrillState;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1MandrillStageTests
{
    private static Mandrill Enter(PackagedStage stage)
    {
        stage.LoadX1(6, 2, levelTest: true);
        var game = stage.Game;
        var boss = Assert.IsType<Mandrill>(game.Boss);
        for (int i = 0; i < 1200 && (!boss.Alive || boss.Control.State == Phase.Admission); i++)
        {
            game.Player.Invincible = true;
            stage.Tick(i < 330 ? Keys.NONE : Keys.RIGHT);
        }
        Assert.True(boss.Alive, $"Player {game.Player.Origin}, boss {boss.Origin}, camera {game.Camera.LeftTop}");
        Assert.Equal(Phase.FadeIn, boss.Control.State);
        Assert.Equal(1, boss.Control.Brightness);
        return boss;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PunchDislodgesXAndWaitsUntilAfterTheRebound(bool strict)
    {
        using var stage = new PackagedStage(strict) { ProfileOverride = strict ? PlayerProfile.X1Strict : PlayerProfile.X1 };
        var boss = Enter(stage);
        var player = stage.Game.Player;
        for (int i = 0; i < 600 && boss.Control.State <= Phase.Ready; i++) stage.Tick();
        Assert.True(boss.Control.State > Phase.Ready);
        player.Invincible = true;
        for (int i = 0; i < 60 && !player.BlockedLeft; i++) stage.Tick(Keys.LEFT);
        Assert.True(player.BlockedLeft);
        for (int i = 0; i < 18; i++) stage.Tick(Keys.LEFT | Keys.JUMP);
        for (int i = 0; i < 30 && !player.WallSliding; i++) stage.Tick(Keys.LEFT);
        Assert.True(player.WallSliding, $"Expected wall contact, got {player.State} at {player.Origin}");
        var hp = player.Health;
        typeof(SparkMandrillControl).GetProperty("State")!.SetValue(boss.Control, Phase.Impact);
        typeof(SparkMandrillControl).GetProperty("Timer")!.SetValue(boss.Control, 15);
        stage.Tick(Keys.LEFT);
        Assert.True(player.IsEncounterHeldBy(boss));
        Assert.False(player.IsCaptured);
        var start = player.Origin;
        stage.Tick(Keys.LEFT);
        Assert.False(player.WallSliding);
        Assert.Equal(start, player.Origin);
        bool fell = false, bounced = false;
        for (int i = 0; i < 110 && player.IsEncounterHeldBy(boss); i++)
        {
            var y = player.Origin.Y;
            player.Invincible = true;
            stage.Tick(Keys.LEFT | Keys.JUMP);
            if (player.Origin.Y > start.Y) fell = true;
            if (fell && player.Origin.Y < y) bounced = true;
        }
        Assert.True(fell && bounced);
        Assert.False(player.InputLocked);
        Assert.Equal(hp, player.Health);
    }

    [Fact]
    public void EntranceSubtractsFromSceneryAndThenBodyWithoutWashingOutPlayer()
    {
        using var stage = new PackagedStage(false, keepFrames: true);
        var raster = X2StageRaster.Attach(stage.Game);
        var boss = Enter(stage);
        using var pixels = new MandrillPixels(stage.Game, raster);
        CheckEntrance(stage, boss, pixels, "7A327E19C8458B9464F43BF8A20DA3D79AB64E174BACD34DD1805579DE7E8200");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SecondFortressCheckpointReachesTheRematchThroughTheMiners(bool lethal)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true)
            { ProfileOverride = PlayerProfile.X1Strict };
        var game = stage.Game;
        var raster = X2StageRaster.Attach(game);
        stage.LoadX1(11, 2, levelTest: true);
        var boss = Assert.Single(game.Entities.OfType<Mandrill>());
        using var pixels = new MandrillPixels(game, raster);
        using var axes = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var approach = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var crossing = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        Span<byte> sample = stackalloc byte[20];

        using var clock = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        void SampleClock()
        {
            Span<byte> state = stackalloc byte[3];
            BinaryPrimitives.WriteUInt16LittleEndian(state, game.RNG.Value);
            state[2] = game.Player.X1LogicCounter;
            clock.AppendData(state);
        }

        // linux_x1_boss_entry.py --mandrill-rematch. Tick 314 starts the
        // first walk. The shaft, both hits and the door use pad input alone.
        for (int n = 686; n <= 1607; n++)
        {
            stage.Tick(FortressInput(n));
            // The packaged checkpoint skips the title and stage select.
            // Import only the opening gameplay seed, before X lands.
            if (n == 953) game.RNG.UpdateSeed(63635);
            if (n >= 953) SampleClock();
            if (n is >= 1116 and <= 1352)
            {
                foreach (var axe in game.AliveEntities.OfType<DigLabourPickaxe>()
                    .Where(a => a.FrameCounter > 0 && !a.MarkedToRemove).OrderBy(a => a.CameraEventSlotAddress))
                {
                    Assert.Equal((byte)2, axe.ReleasedQueue);
                    BinaryPrimitives.WriteInt32LittleEndian(sample, n);
                    BinaryPrimitives.WriteInt32LittleEndian(sample[4..], axe.CameraEventSlotAddress);
                    BinaryPrimitives.WriteInt32LittleEndian(sample[8..], axe.Origin.X.RawValue >> 8);
                    BinaryPrimitives.WriteInt32LittleEndian(sample[12..], axe.Origin.Y.RawValue >> 8);
                    axes.AppendData(sample[..16]);
                }
            }
            if (n is >= 1122 and <= 1352)
            {
                var roader = Assert.Single(game.AliveEntities.OfType<RushRoader>());
                var pilot = game.Player;
                BinaryPrimitives.WriteInt32LittleEndian(sample, pilot.Origin.X.RawValue >> 8);
                BinaryPrimitives.WriteInt32LittleEndian(sample[4..], pilot.Origin.Y.RawValue >> 8);
                BinaryPrimitives.WriteInt32LittleEndian(sample[8..], pilot.Health.Floor());
                BinaryPrimitives.WriteInt32LittleEndian(sample[12..], roader.Origin.X.RawValue >> 8);
                BinaryPrimitives.WriteInt32LittleEndian(sample[16..], roader.Origin.Y.RawValue >> 8);
                approach.AppendData(sample);
                if (n is 1175 or 1176 or 1281 or 1282)
                    Assert.Equal(n < 1176 ? 16 : n < 1282 ? 14 : 11, pilot.Health.Floor());
            }
            if (n == 1320)
            {
                var miners = game.AliveEntities.OfType<DigLabour>().OrderBy(m => m.Origin.X.Floor()).ToArray();
                Assert.Equal(2, miners.Length);
                Assert.Equal(new Vector(1194, 604), miners[0].Origin);
                Assert.Equal(new Vector(1232, 684), miners[1].Origin);
            }
            if (n < 1353) continue;
            var player = game.Player;
            if (n == 1353) Assert.True(player.CrossingBossDoor);
            BinaryPrimitives.WriteInt32LittleEndian(sample, player.Origin.X.RawValue >> 8);
            BinaryPrimitives.WriteInt32LittleEndian(sample[4..], player.Origin.Y.RawValue >> 8);
            BinaryPrimitives.WriteInt32LittleEndian(sample[8..], game.Camera.Left.Floor());
            BinaryPrimitives.WriteInt32LittleEndian(sample[12..], game.Camera.Top.Floor());
            BinaryPrimitives.WriteInt32LittleEndian(sample[16..], player.Health.Floor());
            crossing.AppendData(sample);
        }
        Assert.Equal("0BCF398D06CBA69186AC877B2014FFD53577D059D9699CD9A99CD21C9311B47F",
            Convert.ToHexString(axes.GetHashAndReset()));
        Assert.Equal("D89ADDDF2FE268685D3AD503251DB1844322CA3EBA95D9763B7C0AF559AE2C0C",
            Convert.ToHexString(approach.GetHashAndReset()));
        Assert.Equal("B8C045017A3E7158861A7D54CDA331609FEEB122364EC3E2AFEDE9EC33AB0CFA",
            Convert.ToHexString(crossing.GetHashAndReset()));
        Assert.Equal(new Vector(1488, 584), boss.Origin);
        Assert.Same(boss, game.Boss);
        Assert.Equal(new Vector(1280, 512), game.Camera.LeftTop);
        Assert.Equal(Phase.FadeIn, boss.Control.State);
        CheckEntrance(stage, boss, pixels, "B6146BE775D0F4511A6CAC8CED3F120CBE2CB82F0BE14A8C8604FE72C02A1DFC", SampleClock);
        Assert.Equal("B242F63EAA76D16BE3CF6F5B0B280E3A6DDD60B4E677D1E60F3A25EF65FE84B4",
            Convert.ToHexString(clock.GetHashAndReset()));

        if (lethal)
        {
            for (int t = 213; t <= 428; t++) stage.Tick();
            CheckRematchDefeat(stage, boss, raster);
            CheckRematchExit(stage, boss, raster);
            return;
        }

        using var logic = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var display = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        Span<byte> row = stackalloc byte[24];
        for (int t = 213; t <= 612; t++)
        {
            stage.Tick();
            Assert.Equal(t >= 251, boss.HealthHUD.Visible);
            Assert.Equal(t is >= 439 and <= 442, boss.PaletteName == MandrillAtlas.ReleasePalette);
            BinaryPrimitives.WriteInt32LittleEndian(row, game.RNG.Value);
            BinaryPrimitives.WriteInt32LittleEndian(row[4..], game.Player.X1LogicCounter);
            BinaryPrimitives.WriteInt32LittleEndian(row[8..], game.Player.Origin.X.RawValue >> 8);
            BinaryPrimitives.WriteInt32LittleEndian(row[12..], game.Player.Origin.Y.RawValue >> 8);
            BinaryPrimitives.WriteInt32LittleEndian(row[16..], game.Player.Health.Floor());
            BinaryPrimitives.WriteInt32LittleEndian(row[20..], boss.Health.Floor());
            logic.AppendData(row);
            // Full frame, including the overlap of the two discharge layers.
            display.AppendData(raster.Present());
        }
        Assert.Equal("35F66365A3458DC293ECFFEE04EC2AAAFBA9C69EEF576033D8823748891E9490",
            Convert.ToHexString(logic.GetHashAndReset()));
        Assert.Equal("EDB6BC0DA586C78A1A61D36793052192BF35E4A3E8F99C7822666030015EACDB",
            Convert.ToHexString(display.GetHashAndReset()));
    }

    // linux_x1_boss_entry.py --rematch-armor. Native $1F99 uses bit 1
    // for the arms and bit 2 for the chest, unlike the equipment enum.
    [Theory]
    [InlineData(ArmorParts.Helmet, 433, 532, 1607,
        "B3BDDFE9B9880C079DA48111B709C08F39CAA2025543C67382016A887DCA863B",
        "25F4298653B9AA4D00C700945EDC75B9A71EDB391133F403170DB52C8F3E601E")]
    [InlineData(ArmorParts.Arms, 434, 533, 1607,
        "40546642B0986D7F3FCC82E87A7999FE39EE5785B2413D5D43365F2CA1A2190E",
        "E957BA1FE273068E173597304BC06EC2A3397A4D5287FD01FB2BE9EB9A7A5448")]
    [InlineData(ArmorParts.Helmet | ArmorParts.Arms, 434, 533, 1607,
        "40546642B0986D7F3FCC82E87A7999FE39EE5785B2413D5D43365F2CA1A2190E",
        "94CBF54CBF6753DA7870071E3F3122B3521079F5044369061BA88E5C05BECB90")]
    [InlineData(ArmorParts.Body, 437, 612, 1604,
        "069A82173327CB34218FFCC44867BF27381D1D0A741A839C6DB03EFA9D612B8A",
        "F35173C83702EAFCF1A9A88974326C40269F81BEF249BD54E644F5185B68FF80")]
    [InlineData(ArmorParts.Body | ArmorParts.Helmet, 437, 612, 1604,
        "069A82173327CB34218FFCC44867BF27381D1D0A741A839C6DB03EFA9D612B8A",
        "04C02C929B87F5A881D4CBE88C40CDCB7A3111C86ECB77E5BEA640EFA33209A1")]
    [InlineData(ArmorParts.Body | ArmorParts.Arms, 437, 612, 1604,
        "68A4D5642A73CCAAB6887772AD887D84002E9B7B4BB28016F7EC46ABA44DB0F0",
        "AAAAFE355908C64F44FD2E897FCEB608E6EB41D48F543306D0CC3312A2D98D81", 1129)]
    [InlineData(ArmorParts.Helmet | ArmorParts.Arms | ArmorParts.Body, 437, 612, 1604,
        "069A82173327CB34218FFCC44867BF27381D1D0A741A839C6DB03EFA9D612B8A",
        "F9B02CC47269218B888C28258DE5286DEBE8408FA53A1718B727686FDE392D15")]
    [InlineData(ArmorParts.Legs, 434, 533, 1607,
        "40546642B0986D7F3FCC82E87A7999FE39EE5785B2413D5D43365F2CA1A2190E",
        "C5D0EC52270E038C798675CD8F6F437A0E2C850D557EAB61115F71B490F55B87")]
    [InlineData(ArmorParts.Helmet | ArmorParts.Legs, 434, 533, 1607,
        "40546642B0986D7F3FCC82E87A7999FE39EE5785B2413D5D43365F2CA1A2190E",
        "325645C7A55ECD4375272B14F1ED58C6A647C018C807AD2C8827E7D6C6E0D053")]
    [InlineData(ArmorParts.Arms | ArmorParts.Legs, 434, 533, 1607,
        "B3BDDFE9B9880C079DA48111B709C08F39CAA2025543C67382016A887DCA863B",
        "C1A1BB15957E74EC56B7DAA6B0F4FB5810BCB9A881ED5E49682BFA4E6DFCEAAC", 1129)]
    [InlineData(ArmorParts.Helmet | ArmorParts.Arms | ArmorParts.Legs, 434, 533, 1607,
        "B3BDDFE9B9880C079DA48111B709C08F39CAA2025543C67382016A887DCA863B",
        "64CD6A45B129954A30822F5BA0F865E9BDB20424A1FB12585B823C56F6D872B0", 1129)]
    [InlineData(ArmorParts.Body | ArmorParts.Legs, 436, 611, 1604,
        "2A113D68BBFF96F5604FF068A9B5FC9AC4C629FD999A144279BDD0EB54E8CF61",
        "4089118B3C3223161734CF4F57249264FD34747EFD7A948AD9F0421E13B8C906", 1129)]
    [InlineData(ArmorParts.Helmet | ArmorParts.Body | ArmorParts.Legs, 436, 611, 1604,
        "2A113D68BBFF96F5604FF068A9B5FC9AC4C629FD999A144279BDD0EB54E8CF61",
        "13E855245B05FC11812429450C3D3BA572D3589A0A53F21F9CC634CA04851051", 1129)]
    [InlineData(ArmorParts.Arms | ArmorParts.Body | ArmorParts.Legs, 434, 610, 1606,
        "BBEB0E964A4E434F3EAFD07177FB3073F9842ED32C750E91D4D065117D8BC6A2",
        "AD3EEA7134D985CB669EDADBED96D8FF18271F343AA77C595C614D536B994C3F", 1129, 1132, 1134, 1139, 1143)]
    [InlineData(ArmorParts.Helmet | ArmorParts.Arms | ArmorParts.Body | ArmorParts.Legs, 436, 612, 1604,
        "79ED183D21BFF1271D1B63861B8CC36A0176B6112811C090EB7270C399228CDD",
        "1A4A085FD7CBA083CFFDD8002BEE0D90A53E9EA9C1CEF16E3089E67187665EC6", 1129, 1133, 1138)]
    public void EquippedRematchUsesTheOriginalContactAndRecoil(ArmorParts parts, int first, int last,
        int fadeIn, string expected, string screen, params int[] heldFrames)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true)
            { ProfileOverride = PlayerProfile.X1Strict };
        var game = stage.Game;
        var raster = X2StageRaster.Attach(game);
        stage.LoadX1(11, 2, levelTest: true);
        game.EquipArmor(ArmorLoadout.FromParts(parts, OriginalGame.X1));
        var boss = Assert.Single(game.Entities.OfType<Mandrill>());
        using var pixels = new MandrillPixels(game, raster);
        for (int n = 686; n <= fadeIn; n++)
        {
            // The video clock advances during equipment transfers.
            // Only send the next pad input on an actual player visit.
            if (Array.IndexOf(heldFrames, n) >= 0) continue;
            stage.Tick(FortressInput(n));
            if (n == 953) game.RNG.UpdateSeed(63635);
        }
        Assert.Equal(Phase.FadeIn, boss.Control.State);
        using var logic = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var display = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        Span<byte> row = stackalloc byte[32];
        var player = game.Player;
        for (int t = 2; t <= last; t++)
        {
            stage.Tick();
            if (t < first) continue;
            BinaryPrimitives.WriteInt32LittleEndian(row, game.RNG.Value);
            BinaryPrimitives.WriteInt32LittleEndian(row[4..], player.X1LogicCounter);
            BinaryPrimitives.WriteInt32LittleEndian(row[8..], player.Origin.X.RawValue >> 8);
            BinaryPrimitives.WriteInt32LittleEndian(row[12..], player.Origin.Y.RawValue >> 8);
            BinaryPrimitives.WriteInt32LittleEndian(row[16..], player.Health.Floor());
            BinaryPrimitives.WriteInt32LittleEndian(row[20..], boss.Health.Floor());
            BinaryPrimitives.WriteInt32LittleEndian(row[24..], boss.PixelOrigin.X.Floor());
            BinaryPrimitives.WriteInt32LittleEndian(row[28..], boss.PixelOrigin.Y.Floor());
            logic.AppendData(row);
            display.AppendData(raster.Present());
            if (parts == ArmorParts.Body && t is >= 495 and <= 555)
            {
                Assert.Equal(0, player.X1StaggerRemaining);
                Assert.True(player.Standing);
            }
        }
        Assert.Equal(expected, Convert.ToHexString(logic.GetHashAndReset()));
        Assert.Equal(screen, Convert.ToHexString(display.GetHashAndReset()));
    }

    private static Keys FortressInput(int n) => n switch
    {
        >= 1000 and <= 1042 or >= 1139 and <= 1399 => Keys.RIGHT,
        >= 1050 and <= 1125 => Keys.LEFT,
        _ => Keys.NONE
    };

    [Fact]
    public void IdleColumnsMatchAllFifteenEquippedOamRecords()
    {
        // n2053, in ascending order of the original $1F99 equipment byte.
        using var rows = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        Span<byte> line = stackalloc byte[40];
        for (int mask = 1; mask < 16; mask++)
        {
            var parts = ArmorParts.None;
            if ((mask & 1) != 0) parts |= ArmorParts.Helmet;
            if ((mask & 2) != 0) parts |= ArmorParts.Arms;
            if ((mask & 4) != 0) parts |= ArmorParts.Body;
            if ((mask & 8) != 0) parts |= ArmorParts.Legs;
            var equipment = ArmorLoadout.FromParts(parts, OriginalGame.X1);
            Assert.Equal(0, X1DefeatScanlines.IdleColumns(-25, equipment));
            Assert.Equal(0, X1DefeatScanlines.IdleColumns(16, equipment));
            for (int y = 0; y < line.Length; y++)
                line[y] = (byte)X1DefeatScanlines.IdleColumns(y - 24, equipment);
            rows.AppendData(line);
        }
        Assert.Equal("EBEFC5316DD710D33434E7D29124B8C3B535D3CCF6E0CB649AD98E10AA76B157",
            Convert.ToHexString(rows.GetHashAndReset()));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void EquippedPilotOccupiesColumnsDuringTheRematchExplosions(bool chest)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true)
            { ProfileOverride = PlayerProfile.X1Strict };
        var game = stage.Game;
        var raster = X2StageRaster.Attach(game);
        stage.LoadX1(11, 2, levelTest: true);
        var parts = ArmorParts.Helmet | ArmorParts.Arms | ArmorParts.Legs;
        if (chest) parts |= ArmorParts.Body;
        game.EquipArmor(ArmorLoadout.FromParts(parts, OriginalGame.X1));
        var boss = Assert.Single(game.Entities.OfType<Mandrill>());
        using var pixels = new MandrillPixels(game, raster);
        // $1F99 = 11 or 15. The extra refreshes precede FadeIn.
        for (int n = 686; n <= (chest ? 1604 : 1607); n++)
        {
            if (n == 1129 || chest && n is 1133 or 1138) continue;
            stage.Tick(FortressInput(n));
            if (n == 953) game.RNG.UpdateSeed(63635);
        }
        Assert.Equal(Phase.FadeIn, boss.Control.State);
        for (int t = 2; t <= (chest ? 428 : 429); t++) stage.Tick();
        CheckRematchDefeat(stage, boss, raster);
    }

    private static void CheckRematchDefeat(PackagedStage stage, Mandrill boss, X2StageRaster raster)
    {
        var game = stage.Game;
        var parts = game.PlayerArmorEquipment.Parts;
        bool leap = (parts & ArmorParts.Body) != 0;
        using var seeds = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var screen = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        Span<byte> seed = stackalloc byte[2];

        // --rematch-defeat fires on the first playable visit. Set only HP
        // immediately before contact and keep the checkpoint random stream.
        for (int t = 0; t < 528; t++)
        {
            if (t == 23)
            {
                Assert.Equal(32, boss.Control.Health);
                typeof(SparkMandrillControl).GetProperty("Health")!.SetValue(boss.Control, 1);
                boss.Health = 1;
            }
            stage.Tick(t == 0 ? Keys.SHOT : Keys.NONE);
            Assert.Equal(unchecked((byte)((leap ? 64 : 70) + t)), game.Player.X1LogicCounter);
            if (t is 23 or 24)
            {
                Assert.Equal(Phase.Defeat, boss.Control.State);
                Assert.Equal(t == 23 && !leap ? 2 : 0, game.AliveEntities.OfType<MandrillShot>()
                    .Count(s => s.Visible && !s.MarkedToRemove));
            }
            BinaryPrimitives.WriteUInt16LittleEndian(seed, game.RNG.Value);
            seeds.AppendData(seed);
            var rgb = raster.Present();
            for (int i = 0; i < rgb.Length; i++) rgb[i] &= 248;
            screen.AppendData(rgb);
        }
        Assert.Equal(Phase.Removed, boss.Control.State);
        Assert.Equal(leap
            ? "6CF7B7F89F1ABCA1FF960E9A5AD7D63A307F3AB40D73DD2D650E11C5E25EDD82"
            : "4A566CEC0A1C18456215AE1F99AF0B91D9D54BA012B73DBE4A7144F2AE8D5EE4",
            Convert.ToHexString(seeds.GetHashAndReset()));
        Assert.Equal(leap ? "5FDD09D3D2D0759E1DC837BE0F7EFCCADAAA28038869CFAD79082A406E5D08CF"
            : parts != ArmorParts.None ? "6BAABABC017517AD147A987DA77F09B70AA54A2A2DC60E81BF23D1B0646A719D"
            : "2D2412C529F74725438CEEC956C3449A9482F32FC783D3818C377E99E75E725C",
            Convert.ToHexString(screen.GetHashAndReset()));
    }

    private static void CheckRematchExit(PackagedStage stage, Mandrill boss, X2StageRaster raster)
    {
        // --rematch-exit keeps Right held through the gate, the camera
        // descent, the wall landing and the first Gulpfer suction cycle.
        var game = stage.Game;
        var player = game.Player;
        using var state = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var screen = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        Span<byte> sample = stackalloc byte[28];
        for (int t = 957; t <= 1511; t++)
        {
            stage.Tick(Keys.RIGHT);
            Assert.False(boss.Alive);
            Assert.Equal(t < 1036 ? 2 : 3, game.CurrentCheckpoint.Point);
            if (t == 1233)
            {
                Assert.Equal(PlayerState.STAND, player.State);
                Assert.Equal<byte?>(3, player.X1RequestPresentation?.Image);
                Assert.Equal<byte?>(2, player.X1MovementRequestTicks);
            }
            BinaryPrimitives.WriteInt32LittleEndian(sample, game.RNG.Value);
            BinaryPrimitives.WriteInt32LittleEndian(sample[4..], player.X1LogicCounter);
            BinaryPrimitives.WriteInt32LittleEndian(sample[8..], player.Origin.X.RawValue >> 8);
            BinaryPrimitives.WriteInt32LittleEndian(sample[12..], player.Origin.Y.RawValue >> 8);
            BinaryPrimitives.WriteInt32LittleEndian(sample[16..], game.Camera.Left.Floor());
            BinaryPrimitives.WriteInt32LittleEndian(sample[20..], game.Camera.Top.Floor());
            BinaryPrimitives.WriteInt32LittleEndian(sample[24..], player.Health.Floor());
            state.AppendData(sample);
            var rgb = raster.Present();
            for (int i = 0; i < rgb.Length; i++) rgb[i] &= 248;
            screen.AppendData(rgb);
        }
        Assert.Equal("1E77CE1310864833C963684B61342A7F923E5CD2BBF10A72E0D68A45C16085FC",
            Convert.ToHexString(state.GetHashAndReset()));
        Assert.Equal("83190CA2271622B19F34F8D82C6D26AFD19B6818644C6599F391979DA776CC7F",
            Convert.ToHexString(screen.GetHashAndReset()));
    }

    private static void CheckEntrance(PackagedStage stage, Mandrill boss, MandrillPixels pixels, string? expected = null,
        Action? afterTick = null)
    {
        var game = stage.Game;
        using var frames = expected == null ? null : IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        for (int t = 1; t <= 212; t++)
        {
            if (t > 1)
            {
                stage.Tick();
                afterTick?.Invoke();
            }
            if (frames != null || t is 2 or 30 or 31 or 60 or 61 or 68 or 100 or 108 or 140 or 148 or 179 or 180 or 181 or 195 or 210 or 211)
                pixels.RenderEntrance(t, frames);
            int level = System.Math.Clamp(System.Math.Min(t, 211 - t), 0, 31);
            Assert.Equal(level, boss.Control.Brightness);
            Assert.Equal(t >= 61, boss.Visible);
            if (t >= 60) Assert.Equal(t switch { < 68 or (>= 100 and < 108) or (>= 140 and < 148) => 14,
                < 180 => 15, _ => 13 }, boss.Pose);
            pixels.Check(boss, boss.Pose, t >= 61, dark: t < 180 ? 0 : level);
            for (int i = 0; i < 32; i++)
            {
                var input = new Color(i * 8, 248 - i * 8, 128, 99);
                var dark = new Color(System.Math.Max(0, input.R - 8 * level), System.Math.Max(0, input.G - 8 * level),
                    System.Math.Max(0, input.B - 8 * level), 99);
                Assert.Equal(dark, FadingControl.Apply(input, game.World.ForegroundLayout.FadingControl));
                Assert.Equal(dark, FadingControl.Apply(input, game.World.BackgroundLayout.FadingControl));
                Assert.Equal(t < 180 ? input : dark, FadingControl.Apply(input, boss.FadingControl));
                Assert.Equal(input, FadingControl.Apply(input, game.FadingControl));
            }
        }
        // linux_x1_boss_entry.py, 1906..2117 or fortress 1612..1824 minus one repeat, RGB with the lower three bits cleared.
        if (frames != null)
            Assert.Equal(expected, Convert.ToHexString(frames.GetHashAndReset()));
    }

    [Theory]
    [InlineData("x1")]
    [InlineData("x1-strict")]
    [InlineData("x2")]
    [InlineData("x3")]
    public void LethalHitAdvancesTheBodyDuringTheHoldAndStopsDrawingAtTheLastScatter(string profile)
    {
        bool strict = profile == "x1-strict";
        using var stage = new PackagedStage(strict, keepFrames: true) { ProfileOverride = profile switch
        {
            "x2" => PlayerProfile.X2, "x3" => PlayerProfile.X3,
            _ => strict ? PlayerProfile.X1Strict : PlayerProfile.X1
        } };
        var raster = X2StageRaster.Attach(stage.Game);
        var boss = Enter(stage);
        using var pixels = new MandrillPixels(stage.Game, raster);
        for (int i = 0; i < 600 && boss.Control.State <= Phase.Ready; i++) stage.Tick();
        Assert.True(boss.Control.State > Phase.Ready);
        typeof(Mandrill).GetField("pendingDamage", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(boss, (byte)boss.Control.Health);
        stage.Tick();
        CheckDefeat(stage, boss, strict, pixels);
    }

    [Fact]
    public void SingleLemonDuringTheLeapMatchesTheDefeatThroughRetirement()
    {
        using var stage = new PackagedStage(true, keepFrames: true) { ProfileOverride = PlayerProfile.X1Strict };
        var game = stage.Game;
        var raster = X2StageRaster.Attach(game);
        var boss = Enter(stage);
        using var pixels = new MandrillPixels(game, raster);
        for (int tick = 2; tick < 428; tick++) stage.Tick();
        // Select the same first action as the Snes9x route. Set one HP
        // before the first playable visit, then use the regular Buster.
        Assert.Equal(Phase.Ready, boss.Control.State);
        game.RNG.UpdateSeed(3);
        stage.Tick();
        Assert.Equal(Phase.LeapStart, boss.Control.State);
        typeof(SparkMandrillControl).GetProperty("Health")!.SetValue(boss.Control, 1);
        boss.Health = 1;
        stage.Tick(Keys.SHOT);
        for (int t = 1; t < 23; t++) stage.Tick();
        Assert.Equal(Phase.LeapFlight, boss.Control.State);
        Assert.Equal(1, boss.Control.Health);
        // Immediately before the lethal contact in the paired power-on
        // runs. Let the player, smoke and burst dispatches consume the RNG.
        game.Player.AlignX1LogicClock(46);
        game.RNG.UpdateSeed(59876);
        stage.Tick();
        Assert.Equal(0, boss.Control.Health);
        Assert.Equal((7623, 910), (boss.Origin.X.Floor(), boss.Origin.Y.Floor()));
        var impact = boss.Origin;
        using var screen = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var seeds = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        void CompareVisit(int u)
        {
            Assert.Equal(unchecked((byte)(47 + u)), game.Player.X1LogicCounter);
            ushort seed = game.RNG.Value;
            seeds.AppendData(new byte[] { (byte)seed, (byte)(seed >> 8) });
            // The original releases the first burst at 83, while its last
            // submitted image is still on screen.
            if (u is 82 or 83)
            {
                var pool = SnesObjectPoolController.GetOrCreate(game, 0x1928, 32, 31).Pool;
                Assert.Equal(u == 83, pool.IsVacant(2));
            }
            var rgb = raster.Present();
            for (int i = 0; i < rgb.Length; i++) rgb[i] &= 248;
            screen.AppendData(rgb);
        }
        CheckDefeat(stage, boss, true, pixels, CompareVisit);
        for (int u = 376; u <= 504; u++)
        {
            stage.Tick();
            Assert.False(boss.Visible);
            Assert.Equal(impact, boss.Origin);
            Assert.Equal(u < 504 ? Phase.Defeat : Phase.Removed, boss.Control.State);
            CompareVisit(u);
        }
        Assert.Equal("42437901C9B083090C2BDA08EF557EE489574853A095FD61A8D85BAA2AE3B377",
            Convert.ToHexString(seeds.GetHashAndReset()));
        Assert.Equal("8B208E24FDD79A27DBCAF39139BA40D70737478629E5CE69BDA034C884498845",
            Convert.ToHexString(screen.GetHashAndReset()));
        stage.Tick();
        Assert.False(boss.Alive);
    }

    [Theory]
    [InlineData(false, 0, 0, Phase.Recovery)]
    [InlineData(true, 0, 0, Phase.DashRun)]
    [InlineData(false, 0, 7, Phase.ClimbRise)]
    [InlineData(true, 2, 2, Phase.Impact)]
    public void FortressRematchAcceptsTheLastBusterShotAndRunsTheDefeatHold(
        bool strict, int shotOffset, int finalOffset, Phase lethalFrom)
    {
        using var stage = new PackagedStage(strict, keepFrames: true, nativeCameraBounds: true)
            { ProfileOverride = strict ? PlayerProfile.X1Strict : PlayerProfile.X1 };
        var raster = X2StageRaster.Attach(stage.Game);
        stage.LoadX1(11, 0, levelTest: true);
        using var pixels = new MandrillPixels(stage.Game, raster);
        var game = stage.Game;
        var boss = Assert.Single(game.Entities.OfType<Mandrill>());
        Assert.True(boss.Fortress);
        // The first admission update now runs on door release. Keep
        // the previous combat seed and both independent lethal routes.
        for (int t = 0; t < 331; t++) stage.Tick();

        // Approach the second door through the camera columns. Jumping
        // straight to the door misses the event in the original slot pool.
        var player = game.Player;
        game.CameraConstraintsBox = new Box(1024, 512, 256, 224);
        player.Origin = (1216, 675);
        player.StopMoving();
        player.UpdatePartition(true);
        var scan = Assert.Single(game.Entities.OfType<CameraEventSpawner>());
        for (int x = 128; x <= 1152; x += 16)
        {
            game.Camera.SetOrigin((x, 640), false);
            scan.OnCameraUpdated();
        }

        bool crossed = false;
        for (int t = 0; t < 600 && (!boss.Alive || boss.Control.State == Phase.Admission); t++)
        {
            player.Invincible = true;
            stage.Tick(!game.BossBattle && player.Origin.X < 1408 ? Keys.RIGHT : Keys.NONE);
            crossed |= player.CrossingBossDoor;
        }
        Assert.True(crossed);
        Assert.Same(boss, game.Boss);
        Assert.Equal(new Vector(1280, 512), game.Camera.LeftTop);
        Assert.Equal(Phase.FadeIn, boss.Control.State);
        CheckEntrance(stage, boss, pixels);
        for (int t = 0; t < 600 && boss.Control.State <= Phase.Ready; t++) stage.Tick();
        Assert.Equal(32, boss.Control.Health);

        // Only pad input and player invincibility during combat. Keep
        // firing while changing direction outside the close-range band.
        var prior = boss.Control.State;
        var arcs = new HashSet<SparkMandrillSparkState>();
        for (int t = 0; t < 5000 && boss.Control.State != Phase.Defeat; t++)
        {
            prior = boss.Control.State;
            player.Invincible = true;
            Keys keys = player.Origin.X < boss.Origin.X - 24 ? Keys.RIGHT :
                player.Origin.X > boss.Origin.X + 24 ? Keys.LEFT : Keys.NONE;
            // Vary only the pad cadence to reach both sides of each transition.
            int offset = boss.Control.Health == 1 ? finalOffset : shotOffset;
            stage.Tick(t % 9 == offset ? keys | Keys.SHOT : keys);
            foreach (var shot in game.Entities.OfType<MandrillShot>())
            {
                if (shot.Ice || !shot.Visible || !shot.Alive || shot.MarkedToRemove) continue;
                arcs.Add(shot.Spark.State);
                pixels.Check(shot, shot.CurrentAnimation.CurrentFrame, true);
                Assert.Same(game.GetPaletteByName("X1.SparkMandrill.Spark"), shot.Palette);
            }
        }
        Assert.Contains(SparkMandrillSparkState.Horizontal, arcs);
        Assert.Contains(SparkMandrillSparkState.Vertical, arcs);
        Assert.Equal(lethalFrom, prior);
        Assert.Equal(0, boss.Control.Health);
        CheckDefeat(stage, boss, strict, pixels);
    }

    private static void CheckDefeat(PackagedStage stage, Mandrill boss, bool strict, MandrillPixels pixels,
        Action<int>? compareVisit = null)
    {
        Assert.Equal(Phase.Defeat, boss.Control.State);
        Assert.Equal(strict, boss.UseX1DefeatSequence);
        var impact = boss.Origin;
        using var mask = strict && !boss.Fortress ? IncrementalHash.CreateHash(HashAlgorithmName.SHA256) : null;
        for (int u = 0; u <= 375; u++)
        {
            if (u > 0) stage.Tick();
            int expected = u switch { < 2 => 3, < 4 => 4, < 16 when u % 4 >= 2 => 6, _ => 5 };
            Assert.True(boss.Pose == expected, $"u{u} pose {boss.Pose}, expected {expected}");
            Assert.Equal(impact, boss.Origin);
            Assert.Equal(u < 374, boss.Visible);
            if (boss.Visible) Assert.Equal(expected, boss.CurrentAnimation.CurrentFrame);
            // Effect tick zero follows the 60-visit hold. The strict profile
            // raises the black silhouette one five-bit step per tick from 283.
            int tick = u - 61;
            float fade = strict ? 0 : System.Math.Clamp(tick - 165, 0, 59) / 59f;
            pixels.Check(boss, expected, u < 374, fade: fade, defeat: strict ? tick : -1, mask: mask);
            if (u is 0 or 2 or 4 or 6 or 16 or 59 or 61 or 120 or 175 or 250 or 301 or 355 or 373)
                pixels.CheckContribution(boss, u);
            compareVisit?.Invoke(u);
        }
        if (mask != null)
            Assert.Equal("E9F89955BFDE76D9C2E9A9892C89A88B9E44B86D2D837350CC598E58EADC8FAC",
                Convert.ToHexString(mask.GetHashAndReset()));
    }

    [Fact]
    public void BothArcsKeepObjectPaletteSixUntilRetired()
    {
        using var stage = new PackagedStage(false, keepFrames: true);
        var raster = X2StageRaster.Attach(stage.Game);
        var boss = Enter(stage);
        using var pixels = new MandrillPixels(stage.Game, raster);
        for (int i = 0; i < 600 && boss.Control.State <= Phase.Ready; i++) stage.Tick();
        // Observe the first real pair. The actor can start another discharge before retirement.
        var game = stage.Game;
        for (int t = 0; t < 1200 && !game.Entities.OfType<MandrillShot>().Any(s => s.Visible && s.Alive); t++)
        {
            game.Player.Invincible = true;
            stage.Tick();
        }
        var shots = game.Entities.OfType<MandrillShot>().Where(s => s.Visible && s.Alive && !s.Ice).ToArray();
        Assert.Equal(2, shots.Length);
        for (int i = 0; i < 120; i++)
        {
            if (i > 0) stage.Tick();
            foreach (var shot in shots)
            {
                Assert.True(shot.Visible && shot.Alive && !shot.MarkedToRemove);
                pixels.Check(shot, shot.CurrentAnimation.CurrentFrame, true);
                if (i is 10 or 13 or 26 or 45 or 50 or 60 or 75 or 91 or 104 or 115)
                    pixels.CheckContribution(shot, i);
                Assert.Equal("X1.SparkMandrill.Spark", shot.PaletteName);
                Assert.Same(stage.Game.GetPaletteByName(shot.PaletteName), shot.Palette);
            }
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DischargeMatchesSnes9xUnderTheCeilingAndMeters(bool originalSlots)
    {
        using var stage = new PackagedStage(originalSlots, keepFrames: true);
        var game = stage.Game;
        var raster = X2StageRaster.Attach(game);
        var boss = Enter(stage);
        using var pixels = new MandrillPixels(game, raster);
        for (int tick = 2; tick <= 438; tick++) stage.Tick();

        // Reproduce the release conditions of linux_x1_boss_entry, visit 2471.
        // The preceding move and the player route are outside this comparison.
        Assert.Equal(Phase.DischargeWindup, boss.Control.State);
        typeof(SparkMandrillControl).GetProperty("X")!.SetValue(boss.Control, 7473 << 8);
        game.Player.Health = 10;
        game.Player.Invincible = true;
        stage.Tick();
        Assert.Equal(Phase.DischargeRelease, boss.Control.State);
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        for (int t = 0; t < 120; t++)
        {
            // Choose the climb after recovery. Its ceiling impact shakes the room again.
            if (t == 47) game.RNG.UpdateSeed(16);
            game.Player.Invincible = true;
            stage.Tick();
            var shots = game.Entities.OfType<MandrillShot>().Where(s => s.Alive && s.Visible).ToArray();
            Assert.Equal(2, shots.Length);
            Assert.True(shots[0].Priority > shots[1].Priority);
            pixels.AppendDischarge(hash, shots);
        }
        Assert.Equal("80866F13811E5AF145DF91818752A7886B8317E60D3C49D69044F97610965744",
            Convert.ToHexString(hash.GetHashAndReset()));
    }

    [Fact]
    public void ReusedDischargeSlotsKeepTheirOwnQueues()
    {
        using var stage = new PackagedStage(true);
        var boss = Enter(stage);
        var game = stage.Game;
        for (int tick = 2; tick <= 438; tick++) stage.Tick();
        Assert.Equal(Phase.DischargeWindup, boss.Control.State);
        var pool = SnesObjectPoolController.GetOrCreate(game, 0x1428, 64, 8).Pool;
        Assert.True(pool.TryAllocate(6000, out var left));
        Assert.True(pool.TryAllocate(6001, out var right));
        Assert.Equal(0x1428, left.Address);
        Assert.Equal(0x1468, right.Address);
        pool.WriteRetainedByte(6000, 0x12, 6);
        pool.WriteRetainedByte(6001, 0x12, 2);
        pool.Release(6000, (0, 0));
        pool.Release(6001, (0, 0));
        stage.Tick();
        stage.Tick();
        var shots = game.Entities.OfType<MandrillShot>().Where(s => s.Alive).ToArray();
        Assert.Equal(2, shots.Length);
        Assert.Equal((byte)6, shots[0].ReleasedQueue);
        Assert.Equal((byte)2, shots[1].ReleasedQueue);
        Assert.Equal((byte)4, boss.ReleasedQueue);
        Assert.True(shots[0].Priority < shots[1].Priority);
    }

    // Decode the source separately from the renderer's cropped L8 texture.
    // Index colors come from the body. The spark uses row 2 at the same indices.
    private sealed class MandrillPixels : IDisposable
    {
        private readonly BaseEngine game;
        private readonly X2StageRaster raster;
        private readonly SnesPassCapture pass;
        private readonly byte[] expected = new byte[256 * 224 * 3];
        private byte[]? scene;
        private readonly byte[] indices;
        private readonly int stride;
        private readonly Color[] body = MandrillAtlas.Palette(0);
        private readonly Color[] spark = MandrillAtlas.Palette(2);

        public MandrillPixels(BaseEngine game, X2StageRaster raster)
        {
            this.game = game;
            this.raster = raster;
            game.StageSize = (256, 224);
            game.DrawScale = 1;
            pass = new SnesPassCapture(game, 256, 224, logicalTarget: true);
            raster.Connect(pass);
            using var source = typeof(Mandrill).Assembly.GetManifestResourceStream("XSharp.Bosses.X1.Assets.Mandrill.png");
            var image = CommonEnemyArtTests.ReadPng(source!);
            stride = image.Width;
            indices = new byte[stride * image.Height];
            for (int i = 0; i < indices.Length; i++)
            {
                int at = 4 * i;
                if (image.Pixels[at + 3] == 0) continue;
                int index = Array.FindIndex(body, c => c.R == image.Pixels[at] &&
                    c.G == image.Pixels[at + 1] && c.B == image.Pixels[at + 2]);
                indices[i] = checked((byte)index);
            }
        }

        // Compare the pixels actually contributed by this actor. A shot or
        // explosion in front can obscure some of the separately checked mask.
        public void CheckContribution(Sprite actor, int tick)
        {
            Assert.True(actor.Visible);
            var full = raster.Present().ToArray();
            byte[] without;
            // Keep the actor in the OBJ scanline budget. Removing the
            // actor also changes which explosions fit on the same row.
            var animation = actor.CurrentAnimation;
            Assert.True(animation.Visible);
            animation.Visible = false;
            try { without = raster.Present().ToArray(); }
            finally { animation.Visible = true; }
            // The Impact rematch can end while the camera is still shaking.
            // Isolated sprites use the logical camera, the scene uses the shaken one.
            var offset = game.WorldShakeOffset;
            int changed = 0;
            for (int i = 0; i < expected.Length; i += 3)
            {
                var sample = full.AsSpan(i, 3);
                if (sample.SequenceEqual(without.AsSpan(i, 3))) continue;
                int x = i / 3 % 256 + offset.X.Floor(), y = i / 768 + offset.Y.Floor();
                if ((uint)x >= 256 || (uint)y >= 224 || !sample.SequenceEqual(expected.AsSpan((y * 256 + x) * 3, 3)))
                    Assert.Fail($"{actor.GetType().Name} tick {tick} at {x},{y}, shake {offset}");
                changed++;
            }
            Assert.True(changed > 0, $"{actor.GetType().Name} at {tick} contributed no pixels at {actor.Origin}");
        }

        public void AppendDischarge(IncrementalHash hash, MandrillShot[] shots)
        {
            var rgb = raster.Present().ToArray();
            foreach (var shot in shots)
            {
                int pose = shot.CurrentAnimation.CurrentFrame;
                var cut = MandrillArt.Frames[pose];
                var origin = game.WorldVectorToScreen(shot.PixelOrigin, false);
                int ox = (int)origin.X - game.WorldShakeOffset.X.Floor();
                int oy = (int)origin.Y - game.WorldShakeOffset.Y.Floor();
                hash.AppendData(new byte[] { (byte)ox, (byte)oy, (byte)pose });
                // Both arc masks are symmetric. Sample scanout in screen order,
                // even where a previous slot, foreground or gauge hides the arc.
                for (int y = 0; y < cut.Height; y++)
                for (int x = 0; x < cut.Width; x++)
                {
                    if (indices[(cut.Y + y) * stride + cut.X + x] == 0) continue;
                    int sx = ox + x - cut.HotspotX;
                    int sy = oy + y - cut.HotspotY;
                    hash.AppendData(rgb, 3 * (sy * 256 + sx), 3);
                }
            }
        }

        public void RenderEntrance(int tick, IncrementalHash? frames)
        {
            scene = raster.Present().ToArray();
            frames?.AppendData(scene);
            int lit = 0;
            for (int y = 36; y < 134; ++y)
            for (int x = 40; x < 136; ++x)
            {
                int i = (y * 256 + x) * 3;
                if ((scene[i] | scene[i + 1] | scene[i + 2]) != 0) lit++;
            }
            if (tick is >= 31 and <= 180) Assert.Equal(0, lit);
            if (tick is 2 or 211) Assert.True(lit > 500, $"Insufficient scenery at {tick}: {lit}");

            raster.StartActorPlane(unchecked((int)0xFF010101));
            game.Player.Render(null!);
            var player = raster.Scanout();
            int opaque = 0;
            for (int i = 0; i < player.Length; i += 3)
            {
                if (player[i] == 1) continue;
                opaque++;
                Assert.True(player.AsSpan(i, 3).SequenceEqual(scene.AsSpan(i, 3)),
                    $"Player at {i / 3 % 256},{i / 768}, tick {tick}");
            }
            Assert.True(opaque > 100, $"Player at {tick}: {opaque}");
        }

        public void Check(Sprite actor, int pose, bool visible, int dark = 0, float fade = 0,
            int defeat = -1, IncrementalHash? mask = null)
        {
            // A non-black matte distinguishes a black silhouette from a missing submission.
            raster.StartActorPlane(unchecked((int)0xFF010101));
            actor.Render(null!);
            Array.Fill(expected, (byte)1);
            byte Channel(int c, bool red = false)
            {
                if (defeat >= 283) return (byte)((defeat - 282) * 8);
                if (defeat >= 0)
                {
                    int amount = System.Math.Clamp((defeat - 130) / 2, 0, 31) * 8;
                    return (byte)System.Math.Max(0, System.Math.Min(248, c + (red ? 56 : 0)) - amount);
                }
                return (byte)System.Math.Round(System.Math.Max(0, c - 8 * dark) * (1 - fade));
            }
            var rendered = raster.Scanout();
            Span<byte> rgb = stackalloc byte[3];
            if (visible)
            {
                mask?.AppendData(new byte[] { (byte)pose });
                var colors = actor is MandrillShot ? spark : body;
                var cut = MandrillArt.Frames[pose];
                var origin = game.WorldVectorToScreen(actor.PixelOrigin, false);
                bool right = actor.Direction == Direction.RIGHT;
                for (int y = 0; y < cut.Height; y++)
                for (int x = 0; x < cut.Width; x++)
                {
                    int sx = (int)origin.X + (right ? cut.HotspotX - 1 - x : x - cut.HotspotX);
                    int sy = (int)origin.Y + y - cut.HotspotY;
                    if ((uint)sx >= 256 || (uint)sy >= 224) continue;
                    int index = indices[(cut.Y + y) * stride + cut.X + x];
                    if (index == 0) continue;
                    var color = colors[index];
                    int dest = (sy * 256 + sx) * 3;
                    if (mask != null)
                    {
                        // Normalize facing and position, include the three global flash pairs.
                        var pixel = FadingControl.Apply(new Color(rendered[dest], rendered[dest + 1], rendered[dest + 2], (byte)255),
                            game.FadingControl);
                        (rgb[0], rgb[1], rgb[2]) = (pixel.R, pixel.G, pixel.B);
                        mask.AppendData(rgb);
                    }
                    expected[dest] = Channel(color.R, red: true);
                    expected[dest + 1] = Channel(color.G);
                    expected[dest + 2] = Channel(color.B);
                }
            }
            Assert.True(rendered.AsSpan().SequenceEqual(expected),
                $"{actor.GetType().Name} pose {pose} defeat {defeat} fade {fade} dark {dark} at {actor.Origin} facing {actor.Direction}, visible {visible}");
            if (scene != null)
            {
                raster.StartActorPlane(unchecked((int)0xFF010101));
                game.World.RenderForeground(1);
                // The upper foreground covers the hands hanging from the ceiling.
                var foreground = raster.Scanout();
                int covered = 0;
                for (int i = 0; i < expected.Length; i += 3)
                {
                    if (expected[i] == 1) continue;
                    bool upper = foreground[i] != 1;
                    if (upper) covered++;
                    var sample = upper ? foreground : expected;
                    if (!sample.AsSpan(i, 3).SequenceEqual(scene.AsSpan(i, 3)))
                        Assert.Fail($"Mandrill pose {pose} at {i / 3 % 256},{i / 768}, dark {dark}, foreground {upper}");
                }
                if (pose == 13) Assert.InRange(covered, 1, 500);
                scene = null;
            }
        }

        public void Dispose() => pass.Dispose();
    }
}
