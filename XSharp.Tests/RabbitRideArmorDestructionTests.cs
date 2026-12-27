using System.Reflection;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private (RabbitRideArmor Armor, ContentObjectSlotPool Pool) BreakRabbit(int available,
        int first = 0, bool mounted = true, int facing = 1, int images = 62, int exitEdge = 0, bool nativeSlots = true)
    {
        engine.UseOriginalObjectSlots = nativeSlots;
        engine.Content.RegisterModule(new X2EnemiesModule());
        var (player, armor) = BoardRabbit();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        T Field<T>(string name) => (T) typeof(BaseEngine).GetField(name, flags)!.GetValue(engine)!;
        var actions = Field<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(RideroidG), typeof(X2EnemyDebris), typeof(X2EnemyExplosion), typeof(ExplosionEffect) })
            actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };

        void Install(string key, string name, int count)
        {
            var sheets = Field<List<SpriteSheet>>("spriteSheets");
            var sheet = new Sheet();
            var sequence = sheet.AddFrameSquence(name);
            for (int i = 0; i < count; i++)
                sequence.AddFrame(new Box(0, 0, 16, 16), Box.EMPTY_BOX, 1, i == 0);
            Field<Dictionary<string, int>>("spriteSheetsByName")[key] = sheets.Count;
            sheets.Add(sheet);
        }

        Install(RideroidG.Data.Key, "Original", images);
        Field<Dictionary<string, int>>("precachedPalettesByName")[RideroidG.Data.Key] = 0;
        Install("X2 Enemy Explosion", "Original", 9);
        Install("Explosion", "Explosion", 9);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(0x1234));
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        if (nativeSlots)
        {
            for (int i = 0; i < 40; i++)
            {
                Assert.True(pool.TryAllocate(14000 + i, out _));
                pool.WriteRetainedWord(14000 + i, 0x0C, 0xABBA);
            }
            for (int i = first; i < first + available; i++)
                pool.Release(14000 + i, (22.75, 11.25));
        }

        var source = engine.Entities.Create<RabbitTarget>().Target;
        source.Alive = true;
        source.Origin = (facing == 1 ? 460 : 0, 160);
        source.Hurt(armor, 32);
        Assert.True(armor.Control.Overheating);
        for (int i = 1; i < 494; i++)
        {
            if (i == exitEdge - 1)
                armor.ReadRiderInput(player, Keys.UP, Keys.NONE);
            if (i == exitEdge)
                armor.ReadRiderInput(player, Keys.UP | Keys.JUMP, Keys.JUMP);
            AdvanceRabbit(armor);
            if (i == 100 && !mounted)
                player.DismountVehicle(Vector.NULL_VECTOR);
        }
        Assert.Equal(mounted && (exitEdge == 0 || exitEdge >= 493), player.MountedVehicle == armor);
        Assert.Empty(engine.Entities.OfType<X2EnemyDebris>());
        Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
        Assert.Equal(0x1234, engine.RNG.Value);
        var breakup = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += request =>
        {
            if (request.Command != 0x29) return;
            Assert.Empty(engine.Entities.OfType<X2EnemyDebris>());
            Assert.Equal(0x1234, engine.RNG.Value);
            breakup.Add(request);
        };
        if (exitEdge == 494)
            armor.ReadRiderInput(player, Keys.UP | Keys.JUMP, Keys.JUMP);
        AdvanceRabbit(armor);
        if (images >= 56)
            Assert.Equal(OriginalGame.X2, Assert.Single(breakup).Game);
        else
            Assert.Empty(breakup);
        Assert.Null(player.MountedVehicle);
        Assert.Equal(RabbitRideArmorState.Exploding, armor.Phase);
        Assert.Equal(0, armor.PhaseAge);
        return (armor, pool);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 3)]
    [InlineData(8, 0)]
    [InlineData(9, 0)]
    [InlineData(10, 3)]
    [InlineData(16, 2)]
    [InlineData(17, 1)]
    [InlineData(19, 4)]
    public void X2RabbitBreakupAdmitsNineThenEightAndDrawsOnlyForReservedSlots(int available, int first)
    {
        // $03:89E1 + $01:F068, seed $1234. The two $37 requests in
        // Rideroid G's own mounted death are absent in the vehicle path.
        (int X, int Up)[] speeds =
        [
            (256, 384), (-32, 448), (-96, 512), (192, 448), (-32, 704),
            (-96, 448), (-32, 448), (192, 512), (-32, 704),
            (512, 896), (704, 1216), (704, 1216), (512, 1216),
            (-544, 896), (704, 960), (704, 960), (512, 768)
        ];
        var (armor, pool) = BreakRabbit(available, first);
        var pieces = engine.Entities.OfType<X2EnemyDebris>().OrderBy(p => p.NativeSlotAddress).ToArray();
        Assert.Equal(System.Math.Min(available, 17), pieces.Length);
        Assert.Equal(available - pieces.Length, pool.FreeCount);
        Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
        Assert.Empty(engine.Entities.OfType<X2EnemyExplosion>());
        var expected = new RNG(0x1234);
        for (int i = 0; i < pieces.Length; i++)
        {
            var piece = pieces[i];
            int subtype = i < 9 ? 0x38 + i : 0x3F + (i & 1);
            int image = 47 + subtype - 0x38;
            Assert.Equal(subtype, piece.FragmentSubtype);
            Assert.Equal(0x1818 + 32 * (first + i), piece.NativeSlotAddress);
            Assert.Equal(i < 9 ? 0 : 0xABBA, pool.ReadRetainedWord(piece.Index, 0x0C));
            piece.NotifySpawn();
            piece.PostSpawn();
            Assert.Equal(RideroidG.Data.Key, piece.SpriteSheetName);
            Assert.Equal(Direction.RIGHT, piece.Direction);
            Assert.Equal(image, piece.CurrentAnimation.CurrentFrame);
            Assert.Equal(0xD351 + 5 * (image - 47), piece.OriginalState.AnimationScript);
            Assert.Equal(16, piece.OriginalState.AnimationRemaining);
            Assert.False(piece.Visible);
            Assert.Equal(armor.Origin.RoundToFloor() + new Vector(0.75, 0.25), piece.Origin);
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(speeds[i].X), FixedSingle.FromSubpixels(-speeds[i].Up)), piece.Velocity);
            expected.NextValue();
            expected.NextValue();
        }
        Assert.Equal(expected.Value, engine.RNG.Value);
        foreach (var piece in pieces)
        {
            Vector start = piece.Origin, velocity = piece.Velocity;
            int image = piece.CurrentAnimation.CurrentFrame;
            for (int tick = 1; tick <= 17; tick++)
            {
                piece.PreThink();
                piece.DoFrame();
                piece.PostThink();
                velocity += (0, FixedSingle.FromSubpixels(48));
                start += velocity;
                Assert.Equal(start, piece.Origin);
                Assert.Equal(velocity, piece.Velocity);
                Assert.Equal(image, piece.CurrentAnimation.CurrentFrame);
                Assert.Equal(16 - tick % 16, piece.OriginalState.AnimationRemaining);
                Assert.Equal((tick & 1) != ((piece.NativeSlotAddress - 0x1818) / 32 & 1), piece.Visible);
            }
        }
        engine.Camera.SetOrigin((700, 620), false);
        foreach (var piece in pieces)
        {
            var before = piece.Origin;
            piece.PreThink();
            piece.DoFrame();
            piece.PostThink();
            Assert.True(piece.MarkedToRemove);
            Assert.Equal(before, piece.Origin);
        }
        Assert.Equal(available, pool.FreeCount);
        Assert.Equal(expected.Value, engine.RNG.Value);
    }

    [Theory]
    [InlineData(492, false, -16)]
    [InlineData(493, true, -16)]
    [InlineData(494, true, -3)]
    public void X2RabbitOrdinaryExitOnTheBreakupVisitStillLaunchesOnceWithAnEmptyCockpit(
        int edge, bool launchedNow, int dx)
    {
        var (armor, _) = BreakRabbit(18, exitEdge: edge);
        Assert.Equal(launchedNow, armor.Control.EjectThisFrame);
        Assert.Null(armor.Rider);
        engine.RNG.UpdateSeed(0x1234);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, 8L);
        AdvanceRabbit(armor);
        Assert.False(armor.Control.EjectThisFrame);
        var burst = Assert.Single(engine.Entities.OfType<X2EnemyExplosion>());
        Assert.Equal(armor.Origin.RoundToFloor() + new Vector(dx, 13), burst.Origin);
    }

    [Fact]
    public void X2RabbitUnboundedHostAdmitsAllPiecesWithoutRecycledCoordinates()
    {
        var (armor, pool) = BreakRabbit(17, facing: -1, nativeSlots: false);
        Assert.False(pool.UsesNativeSlots);
        var pieces = engine.Entities.OfType<X2EnemyDebris>().ToArray();
        Assert.Equal(17, pieces.Length);
        foreach (var piece in pieces)
        {
            piece.NotifySpawn();
            piece.PostSpawn();
            Assert.Equal(0, piece.NativeSlotAddress);
            Assert.Equal(armor.Origin.RoundToFloor(), piece.Origin);
            Assert.Equal(Direction.LEFT, piece.Direction);
        }
    }

    [Fact]
    public void X2RabbitIncompleteFragmentSheetRetainsTheSingleSharedBurst()
    {
        var (armor, pool) = BreakRabbit(18, images: 55);
        Assert.Single(engine.Entities.OfType<ExplosionEffect>());
        Assert.Empty(engine.Entities.OfType<X2EnemyDebris>());
        for (int i = 0; i < 31; i++)
            AdvanceRabbit(armor);
        Assert.True(armor.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<X2EnemyExplosion>());
        Assert.Equal(18, pool.FreeCount);
        Assert.Equal(0x1234, engine.RNG.Value);
    }

    [Theory]
    [InlineData(true, 1, 8, -3, 13, 2, 0x1234)]
    [InlineData(true, -1, 16, 0, 22, 3, 0x1234)]
    [InlineData(true, 1, 16, 1, 23, 3, 0x1235)]
    [InlineData(false, -1, 8, 10, 13, 2, 0x1234)]
    [InlineData(false, 1, 8, -16, 13, 2, 0x1234)]
    [InlineData(true, 1, 1, 0, 0, 0, 0x1234)]
    public void X2RabbitLateBurstsRespectPreviousOccupancyAndLogicClock(
        bool mounted, int facing, long frame, int dx, int dy, int draws, int seed)
    {
        var (armor, _) = BreakRabbit(19, mounted: mounted, facing: facing);
        var commands = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += commands.Add;
        engine.RNG.UpdateSeed((ushort) seed);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, frame);
        AdvanceRabbit(armor);
        var expected = new RNG((ushort) seed);
        for (int i = 0; i < draws; i++)
            expected.NextValue();
        Assert.Equal(expected.Value, engine.RNG.Value);
        if (draws == 3)
            Assert.Equal(seed == 0x1234 ? 0x23 : 0x26, Assert.Single(commands).Command);
        else
            Assert.Empty(commands);
        commands.Clear();
        if (draws == 0)
            Assert.Empty(engine.Entities.OfType<X2EnemyExplosion>());
        else
        {
            var burst = Assert.Single(engine.Entities.OfType<X2EnemyExplosion>());
            Assert.Equal(armor.Origin.RoundToFloor() + new Vector(dx, dy), burst.Origin);
        }

        // Stay on a non-request clock value until the independent final route.
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, 17L);
        for (int i = 2; i <= 30; i++)
            AdvanceRabbit(armor);
        Assert.False(armor.MarkedToRemove);
        var bursts = engine.Entities.OfType<X2EnemyExplosion>().OrderBy(e => e.NativeSlotAddress).ToArray();
        Assert.Equal(draws == 0 ? 1 : 2, bursts.Length);
        Assert.Equal(armor.Origin.RoundToFloor(), bursts[^1].Origin);
        Assert.Equal(0x23, Assert.Single(commands).Command);
        Assert.Equal(expected.Value, engine.RNG.Value);
        AdvanceRabbit(armor);
        Assert.True(armor.MarkedToRemove);
    }

    [Theory]
    [InlineData(-65, 0, 0)]
    [InlineData(-64, -64, 3)]
    [InlineData(319, 287, 3)]
    [InlineData(320, 0, 0)]
    [InlineData(0, 288, 0)]
    public void X2RabbitLateSpreadDrawsBeforeFullPoolRejectionButAfterCameraGate(int dx, int dy, int draws)
    {
        var (armor, _) = BreakRabbit(0);
        armor.KillOnOffscreen = false;
        engine.Camera.SetOrigin(armor.Origin.RoundToFloor() + new Vector(256 - dx, 256 - dy), false);
        Assert.Equal(new Vector(dx, dy), armor.Origin.RoundToFloor() - engine.Camera.LeftTop);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, 16L);
        AdvanceRabbit(armor);
        var expected = new RNG(0x1234);
        for (int i = 0; i < draws; i++)
            expected.NextValue();
        Assert.Equal(expected.Value, engine.RNG.Value);
        Assert.Empty(engine.Entities.OfType<X2EnemyExplosion>());
        Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
    }
}

public sealed class X2RabbitRideArmorDestructionSourceTests
{
    private sealed class RabbitSourceFactAttribute : FactAttribute
    {
        public RabbitSourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Requires a local X2 reference ROM.";
        }
    }

    [RabbitSourceFact]
    public void FragmentImagesReuseTheExactRideroidAssemblyAndAllLaunchRowsUseIndependentDraws()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("x2", rom.Profile.Game);
        var (_, vehicle) = SpriteExtractor.Frames(rom, 0x1E);
        var (_, enemy) = SpriteExtractor.Frames(rom, 0x86);
        var cursor = new RideroidGAnimation();
        for (int i = 0; i < 9; i++)
        {
            int descriptor = 0x06EB38 + 4 * (0x38 + i);
            Assert.Equal(0x1E, rom.Number(descriptor + 1));
            int selector = rom.Number(descriptor + 2);
            Assert.Equal(20 + i, selector);
            int table = rom.Number(0x2FA000 + 0x1E * 3, 3);
            int script = table + rom.Number(table + selector * 2, 2);
            cursor.Set((byte) selector);
            Assert.Equal(script & 65535, cursor.ScriptAddress);
            Assert.Equal(rom.Number(script), cursor.Remaining);
            Assert.Equal(rom.Number(script + 1), cursor.Flags);
            Assert.Equal(rom.Number(script + 2), cursor.Frame);
            Assert.Equal(47 + i, cursor.Frame);
            Assert.Equal(vehicle[cursor.Frame].Address, enemy[cursor.Frame].Address);
            var original = vehicle[cursor.Frame].Parts;
            var cell = RideroidG.Data.Art.Frames[cursor.Frame];
            Assert.Equal(-original.Min(p => p.X), cell.OriginX);
            Assert.Equal(-original.Min(p => p.Y), cell.OriginY);
            Assert.Equal(original.Max(p => p.X + p.Size), cell.Width - cell.OriginX);
            Assert.Equal(original.Max(p => p.Y + p.Size), cell.Height - cell.OriginY);
        }

        foreach (bool tail in new[] { false, true })
            for (int x = 0; x < 4; x++)
                for (int y = 0; y < 4; y++)
                {
                    int table = tail ? 0x06B2D8 : 0x06B2C8;
                    var launch = RideroidGFragmentsAttribute.Launch(tail, (ushort) (0xFFF9 | x * 2), (ushort) (0xFFF9 | y * 2));
                    Assert.Equal(unchecked((short) rom.Number(table + 2 * x, 2)), launch.X);
                    Assert.Equal(unchecked((short) rom.Number(table + 8 + 2 * y, 2)), launch.Up);
                }
    }
}
