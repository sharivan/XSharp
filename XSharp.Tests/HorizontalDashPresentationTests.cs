using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private sealed class DashSheet : SpriteSheet
    {
        public override Frame AddFrame(Box box, Box hitbox)
        {
            var texture = Mock.Of<ITexture>(t => t.Width == box.Width.Floor() && t.Height == box.Height.Floor());
            var frame = CreateFrame(frames.Count, box - box.Origin, hitbox, texture, true);
            frames.Add(frame);
            return frame;
        }
    }

    [Fact]
    public void HorizontalDashX2SparkRetainsSevenIndexedAssembliesFromTheSustainedTransfer()
    {
        var assets = typeof(LadderGapPhysicsTests).Assembly;
        using var body = assets.GetManifestResourceStream(BaseEngine.X2DashResource);
        using var spark = assets.GetManifestResourceStream(BaseEngine.X2DashSparkResource);
        Assert.NotNull(body);
        Assert.NotNull(spark);
        Assert.Equal(4454, body.Length);
        Assert.Equal(179, spark.Length);
        Mock.Get(engine).Setup(e => e.CreateEmptyTexture(64, 64, Format.L8))
            .Returns(() => new LevelReaderTests.MemoryTexture(64, 64, Format.L8));
        using var sheet = new DashSheet();
        engine.BuildDashGraphics(OriginalGame.X2, sheet, body, spark);
        Assert.Equal(37, sheet.FrameCount);
        var sequence = sheet.GetFrameSequence("DashSparkEffect");
        Assert.Equal(7, sequence.Count);

        // Indexed pixels from the original VRAM and OBJ lists, in script
        // order. Palette index 13 changes color during the first hold.
        using var hash = System.Security.Cryptography.IncrementalHash.CreateHash(
            System.Security.Cryptography.HashAlgorithmName.SHA256);
        for (int i = 0; i < sequence.Count; i++)
        {
            var frame = sequence[i];
            Assert.Equal(new Vector(-40, -16), frame.BoundingBox.Mins);
            var texture = Assert.IsType<LevelReaderTests.MemoryTexture>(frame.Texture);
            for (int y = 0; y < 64; y++)
                hash.AppendData(texture.Bytes, texture.Pitch * y, 64);
        }
        Assert.Equal("76347569EBFC4ECF9939A573E8D11F8639DC97C90F96A4FA563C724E46AE1E14",
            Convert.ToHexString(hash.GetHashAndReset()));
    }

    // Independent hashes of native sheet 00/18/5D/5F/5E indices from the
    // three transfer payloads, mirrored around the same integer origin.
    [Theory]
    [InlineData(OriginalGame.X1)]
    [InlineData(OriginalGame.X2)]
    [InlineData(OriginalGame.X3)]
    public void HorizontalDashRenderUploadsEveryOriginalLayerWithoutLosingWhiteIndices(OriginalGame game)
    {
        bool x1 = game == OriginalGame.X1;
        bool x3 = game == OriginalGame.X3;
        using var stream = typeof(LadderGapPhysicsTests).Assembly.GetManifestResourceStream(
            x1 ? "Players/X1/Dash.bin" : x3 ? BaseEngine.X3DashResource : BaseEngine.X2DashResource);
        Assert.NotNull(stream);
        Assert.Equal(x1 ? 3554 : x3 ? 4474 : 4454, stream.Length);
        var mock = Mock.Get(engine);
        mock.Setup(e => e.CreateEmptyTexture(64, 64, Format.L8))
            .Returns(() => new LevelReaderTests.MemoryTexture(64, 64, Format.L8));
        using var sheet = new DashSheet();
        engine.BuildDashGraphics(game, sheet, stream);
        Assert.Equal(30, sheet.FrameCount);
        Assert.Null(sheet.GetFrameSequence("DashSparkEffect"));
        string[] digest = x1 ?
        [
            "ACFE23CAE7FAD507A8C2CAF6CC4C96BB300911228A1C45E6C4244AC2EF7BA415",
            "C8B6FB5C76D2EF0064ACB12857B2F8691026AC8F35D756248D8EB5B2C946DCF3",
            "7AF2CDAB4A6EE40942052B25072522720784B23CF396D3A27329E2EFC66E276F",
            "C08254BC09ADBD348B8418CF6A49638BF6D7788F2BA9271A69E6647350F78FA8",
            "B5F852C14495BB44A5F4ADFB967FA9A41F5C3A5A814482C4720D5A56C73A4168",
            "93A4AF01936021DCE0BAA2BB79A2B7C3F28FAA99CD1D2D695A0B72509E31053C"
        ] : x3 ?
        [
            "9869EF9381931F8B36397D9DD9CFC8EBBD73FEBA3AA5F750CA5EE476796F1F18",
            "57BAE2BFF1CDE43E9E71C63FC789E1771EE4CC428E1ABEBAA1DCB43A6C680348",
            "4551B072255590E7AB81062A9652FBC46275D41B6160020611DA323FD42478BF",
            "DCAD2524FB402B9CEB5BA8EC73534AABF8D09AB72B4F2051E3BDE9D89CEE4AA7",
            "0F7E7D15874F02AD91EF61D086B189CEEC4386BFEC54D15C3CD7BD6656FA6EB4",
            "6A3B1636F56F5CAEA2447C5994C585E4096FAB0F672F6289525233BD96A3D239"
        ] :
        [
            "5D5524A05B98C4E7D718F51213E070002F9314E24E6AB9816938C531B5FAFE3A",
            "9559A01EBB53CB11B27D55B393AEE14903AA152B12D872CC101656256BF1D6AA",
            "752B1DA8375237A9059C147D96A884C2AC8644B5A51A30D87610537A7D6A0D5D",
            "88C95DEFB6DF8B063ADF032994973DF75BE003A10F1919B95DD43819CD630761",
            "1FDC2B014A3693E45B18B46886E4416CA058143AFF9F696F3C050934D5EF2753",
            "82B103B48CDAA2192DB09C1325E82F5E74EFAD674B573E4BE6500E0CEB4B8D8C"
        ];
        for (int i = 0; i < digest.Length; i++)
        {
            using var hash = System.Security.Cryptography.IncrementalHash.CreateHash(System.Security.Cryptography.HashAlgorithmName.SHA256);
            for (int layer = 0; layer < 5; layer++)
            {
                var frame = sheet.GetFrame(5 * i + layer);
                Assert.Equal(new Vector(-26, -16), frame.BoundingBox.Mins);
                var texture = Assert.IsType<LevelReaderTests.MemoryTexture>(frame.Texture);
                for (int y = 0; y < 64; y++)
                    hash.AppendData(texture.Bytes, texture.Pitch * y, 64);
            }
            Assert.Equal(digest[i], Convert.ToHexString(hash.GetHashAndReset()));
        }

        var source = new DashSheet();
        XSharp.Engine.Entities.Player.AddPlayerSequences(source);
        engine.BuildPlayerArmorGraphics(source, sheet);
        PrepareX2Boots();
        ObserveWeaponRequestsWithoutAllocatingEntities(_ => { });
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        player.Direction = Direction.LEFT;
        player.Tick(Keys.NONE, true);
        var part = new ArmorPartEquipment(game);
        engine.EquipArmor(new ArmorLoadout { Arms = part, Legs = part, Body = part });
        var cell = source.GetFrameSequence("ShootPreDashing")[0];
        byte image = 58;
        void Check(params int[] expected)
        {
            mock.Invocations.Clear();
            engine.RenderHorizontalDash(player.CurrentAnimation, null!, game, image, cell);
            var draws = mock.Invocations.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
            Assert.Equal(expected.Length, draws.Length);
            for (int i = 0; i < draws.Length; i++)
                if (expected[i] >= 0)
                    Assert.Same(sheet.GetFrame(expected[i]).Texture, draws[i].Arguments[0]);
                else
                    Assert.IsNotType<LevelReaderTests.MemoryTexture>(draws[i].Arguments[0]);
        }
        Check(20, 22, 23, 24);
        engine.EquipArmor(ArmorParts.Helmet, part);
        Check(21, 22, 23, 24);
        Assert.True(engine.UsesNativeDashBase(game));
        var other = x3 ? OriginalGame.X2 : OriginalGame.X3;
        engine.EquipArmor(ArmorParts.Legs, new(other));
        if (x1)
        {
            // Helmet and legs jointly supply the torso and spark in X1.
            Check(-1, 22, -1, 24);
            Assert.False(engine.UsesNativeDashBase(game));
            engine.EquipArmor(ArmorParts.Helmet, new(other));
            engine.EquipArmor(ArmorParts.Legs, part);
            Check(-1, 22, -1, 24);
            Assert.False(engine.UsesNativeDashBase(game));
            return;
        }
        Check(21, 22, -1, 24);
        Assert.True(engine.UsesNativeDashBase(game));
        engine.EquipArmor(ArmorParts.Helmet, new(OriginalGame.X1));
        Check(-1, 22, -1, 24);
        Assert.False(engine.UsesNativeDashBase(game));

        int start = sheet.FrameCount;
        using var otherStream = typeof(LadderGapPhysicsTests).Assembly.GetManifestResourceStream(x3 ? BaseEngine.X2DashResource : BaseEngine.X3DashResource);
        engine.BuildDashGraphics(other, sheet, otherStream!);
        engine.EquipArmor(ArmorParts.Helmet, new(other));
        Check(start + 21, 22, start + 23, 24);

        // With an X1 helmet the X2/X3 legs alone omit the lower body
        // and startup spark. Air dash has no separate startup effect.
        int first = sheet.FrameCount;
        using var x1Stream = typeof(LadderGapPhysicsTests).Assembly.GetManifestResourceStream("Players/X1/Dash.bin");
        engine.BuildDashGraphics(OriginalGame.X1, sheet, x1Stream!);
        engine.EquipArmor(ArmorParts.Helmet, new(OriginalGame.X1));
        engine.EquipArmor(ArmorParts.Legs, part);
        image = 55;
        Check(5, first + 6, 7, 8, 9);
        Assert.True(engine.UsesNativeDashBase(game));
        image = 56;
        Check(10, first + 11, 12, 13, 14);
        engine.EquipArmor(ArmorParts.Helmet, part);
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X1));
        Check(11, 12, first + 13, 14);
        image = 55;
        Check(6, 7, first + 8, 9);
        Assert.True(engine.UsesNativeDashBase(game));
    }

    [Theory]
    [InlineData(Direction.LEFT, 0)]
    [InlineData(Direction.RIGHT, 0)]
    [InlineData(Direction.LEFT, 1)]
    [InlineData(Direction.RIGHT, 1)]
    [InlineData(Direction.LEFT, 3)]
    [InlineData(Direction.RIGHT, 3)]
    public void HorizontalDashRenderX1KeepsTheOutgoingLayerAndRespondsToFireOnJump(Direction direction, int shotAt)
    {
        var mock = Mock.Get(engine);
        mock.Setup(e => e.CreateEmptyTexture(64, 64, Format.L8))
            .Returns(() => new LevelReaderTests.MemoryTexture(64, 64, Format.L8));
        using var source = new DashSheet();
        XSharp.Engine.Entities.Player.AddPlayerSequences(source);
        var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(engine)!;
        sheets[0] = source;
        using var armor = new DashSheet();
        using var stream = typeof(LadderGapPhysicsTests).Assembly.GetManifestResourceStream("Players/X1/Dash.bin");
        Assert.NotNull(stream);
        engine.BuildDashGraphics(OriginalGame.X1, armor, stream);
        engine.BuildPlayerArmorGraphics(source, armor);
        PrepareX2Boots("x1-strict");
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X1));
        var shots = ObserveWeaponRequestsWithoutAllocatingEntities();
        engine.PlayerBuster = BusterProfile.X1Strict with { UseRegisteredFactories = true, SourceGame = null };
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.Direction = direction;
        player.Tick(Keys.NONE, true);

        // Penguin Fight 921..924 fires as X leaves the ground, changing
        // $37 to $3A on the request. The first aerial cell follows it.
        int jump = shotAt == 3 ? 3 : 5;
        for (int step = 1; step <= jump; step++)
        {
            player.Tick(Keys.DASH | (step == shotAt ? Keys.SHOT : Keys.NONE) |
                (step == jump ? Keys.JUMP : Keys.NONE), true);
            mock.Invocations.Clear();
            player.DrawPose();
            int offset = step switch { 1 => 0, 2 or 3 => 1, _ => 2 };
            int start = (offset + (shotAt > 0 && step >= shotAt ? 3 : 0)) * 5;
            var draws = mock.Invocations.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
            Assert.Equal(2, draws.Length);
            Assert.Same(armor.GetFrame(start).Texture, draws[0].Arguments[0]);
            Assert.Same(armor.GetFrame(start + 3).Texture, draws[1].Arguments[0]);
            Assert.Equal(draws[0].Arguments[3], draws[1].Arguments[3]);
        }
        Assert.Equal(shotAt == 0 ? 0 : 1, shots.Count);
        player.Tick(Keys.JUMP, true);
        Assert.Null(player.HorizontalDashPresentation);
        mock.Invocations.Clear();
        player.DrawPose();
        Assert.DoesNotContain(mock.Invocations, c => c.Method.Name == nameof(BaseEngine.RenderSprite) &&
            c.Arguments[0] is LevelReaderTests.MemoryTexture);
    }

    [Fact]
    public void X2DashWallRequestPreservesTheOutgoingClockAcrossDrawingAndSave()
    {
        using var sheet = X2LadderSheet();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        player.Direction = Direction.RIGHT;
        player.Tick(Keys.NONE, true);
        for (int i = 0; i < 4; i++)
            player.Tick(Keys.DASH, true);
        player.ResolvedWallContact = Direction.RIGHT;
        var before = player.Origin;
        var active = player.HorizontalDashPresentation;
        Assert.Equal((byte)56, active?.Image);
        Assert.Equal((byte)2, active?.Ticks);
        player.Tick(Keys.DASH, true);
        Assert.True(player.PostDashing);
        Assert.Equal(before, player.Origin);
        Assert.Equal(active, player.HorizontalDashPresentation);
        CheckX2StandingCell(player, sheet, "Dashing", 0);

        using var stream = new MemoryStream();
        using var serializer = new EngineBinarySerializer(stream);
        serializer.WriteSnapshotHeader();
        serializer.WriteObject(player, ignoreItems: true);
        stream.Position = 0;
        Assert.True(serializer.ReadSnapshotHeader());
        var restored = Assert.IsType<Probe>(serializer.ReadObject(ignoreItems: true));
        serializer.Resolve();
        Assert.Equal(active, restored.HorizontalDashPresentation);

        player.Tick(Keys.RIGHT, true);
        Assert.True(player.WalkingOnly);
        Assert.Equal((byte)54, player.HorizontalDashPresentation?.Image);
        Assert.Equal((byte)2, player.HorizontalDashPresentation?.Ticks);
        CheckX2StandingCell(player, sheet, "PostDashing", 0);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2DashStopClockHoldsTheFinalTickAndRestartsOnAcceptedFire(bool shoot)
    {
        using var sheet = X2LadderSheet();
        engine.PlayerBuster = BusterProfile.X2;
        var shots = ObserveWeaponRequestsWithoutAllocatingEntities();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        player.Direction = Direction.RIGHT;
        player.Tick(Keys.NONE, true);
        for (int i = 0; i < 7; i++)
            player.Tick(Keys.DASH, true);
        player.Tick(Keys.NONE, true);
        Assert.True(player.PostDashing);
        Assert.Equal((byte)1, player.HorizontalDashPresentation?.Ticks);
        byte[] expected = shoot ? [1, 6, 1, 6, 5, 4, 3, 3] : [1, 6, 5, 4, 3, 2, 1, 1];
        for (int i = 0; i < expected.Length; i++)
        {
            player.Tick(shoot && i == 2 ? Keys.SHOT : Keys.NONE, true);
            Assert.Equal(i == 7, player.Standing);
            var dash = player.HorizontalDashPresentation;
            Assert.Equal((byte)(shoot && i >= 2 ? 57 : 54), dash?.Image);
            Assert.Equal(expected[i], dash?.Ticks);
            CheckX2StandingCell(player, sheet, shoot && i >= 2 ? "ShootPostDashing" : "PostDashing", 0);
            Assert.Equal(dash, player.HorizontalDashPresentation);
        }
        Assert.Equal(shoot ? 1 : 0, shots.Count);
        player.Tick(Keys.NONE, true);
        Assert.Null(player.HorizontalDashPresentation);
    }

    [Theory]
    [InlineData(false, false, false)]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    [InlineData(true, true, false)]
    [InlineData(false, false, true)]
    [InlineData(true, false, true)]
    [InlineData(false, true, true)]
    [InlineData(true, true, true)]
    public void HorizontalDashRenderKeepsTheNativePivotThroughStop(bool shooting, bool airborne, bool x3)
    {
        var sheet = new DashSheet();
        XSharp.Engine.Entities.Player.AddPlayerSequences(sheet);
        var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(engine)!;
        sheets[0] = sheet;
        if (airborne || x3)
            PrepareX2Boots(x3 ? "x3" : "x2");
        if (x3)
        {
            engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X3));
            // Use the registered factory for hardware-free shooting with either movement profile.
            engine.PlayerBuster = BusterProfile.X2;
        }
        ObserveWeaponRequestsWithoutAllocatingEntities(_ => { });
        var player = StandingPlayer(x3 ? PlayerPhysicsProfile.MegaManX3 : PlayerPhysicsProfile.MegaManX2);
        if (airborne)
        {
            player.Origin = (128, 110);
            player.ClearFloorContact();
            player.Fall();
        }
        player.Direction = Direction.RIGHT;
        player.Tick(Keys.NONE, true);
        for (int step = 1; step <= 8; step++)
        {
            player.Tick((step <= 6 ? Keys.DASH : Keys.NONE) | (shooting && step == 1 ? Keys.SHOT : Keys.NONE), true);
            var before = (player.Origin, player.Velocity, player.Hitbox);
            var calls = Mock.Get(engine).Invocations;
            calls.Clear();
            player.DrawPose();
            var draw = Assert.Single(calls.Where(call => call.Method.Name == nameof(BaseEngine.RenderSprite)));
            var box = (Box)draw.Arguments[3];
            // X2/X3 sheet 00, images 54/57 and 56/59. Right-facing graphics
            // mirror the native cell at -x-width, before world translation.
            var expected = step is >= 4 and <= 7 ? new Vector(-15, -9) : new Vector(-10, -15);
            Assert.Equal(expected, box.LeftTop - player.PixelOrigin);
            var pose = player.HorizontalDashPresentation;
            Assert.Equal(x3 ? OriginalGame.X3 : OriginalGame.X2, pose?.Game);
            int offset = step switch { 2 or 3 => 1, >= 4 and <= 7 => 2, _ => 0 };
            Assert.Equal((byte)((shooting ? 57 : 54) + offset), pose?.Image);
            // X2 $54 also exposes +$13. Release holds the sixth tick's
            // cell and neutral recovery then spends the first stop tick.
            Assert.Equal((byte)(step is 4 or 6 or 7 ? 2 : 1), pose?.Ticks);
            if (x3)
                Assert.Null(player.X2DashGunPose);
            Assert.Equal(before, (player.Origin, player.Velocity, player.Hitbox));
        }
        if (airborne && !x3)
        {
            player.Tick(Keys.NONE, true);
            Assert.True(player.RecoveringAirDash);
            var recovery = player.HorizontalDashPresentation;
            Assert.Equal((byte)(shooting ? 57 : 54), recovery?.Image);
            Assert.Equal(shooting ? "ShootPostDashing" : "PostDashing", recovery?.Sequence);
            Assert.Equal((byte)6, recovery?.Ticks);
        }
    }
}
