using System.Security.Cryptography;
using Moq;
using Moq.Protected;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Engine.Players;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, 56255)]
    [InlineData(1, 47371)]
    public void ChaserSmokeDrawsTwoOffsetsOnlyForAnAdmittedParticle(int free, int expectedSeed)
    {
        PrepareEventSpawning();
        PrepareMovieInventory(OriginalGame.X2);
        engine.UseOriginalObjectSlots = true;
        PrepareFacingSprite<NativeDashDust>("X Effects", "WallSlideEffect", 6);
        SpawnTestController<X2ActorDispatcher>();
        var emitter = SpawnTestController<PlayerWeaponController>();
        emitter.EnableNativeDust = true;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = free; i < 40; i++) Assert.True(pool.TryAllocate(1000 + i, out _));
        engine.RNG.UpdateSeed(56255);
        ((IX2DustEmitter)emitter).EmitVehicleHit((1377, 5512), true);
        Assert.Equal(expectedSeed, engine.RNG.Value);
        Assert.Equal(free, engine.Entities.OfType<NativeDashDust>().Count());
        if (free == 1)
            Assert.Equal(new Vector(1379, 5507), engine.Entities.OfType<NativeDashDust>().Single().Origin);
        Assert.False(pool.HasFree);
    }
}

[Collection("Engine singleton")]
public sealed class X2RideChaserStageTests
{
    // Index planes for the five pilot images, in mask order 0..15. The bank
    // contains the rider, helmet variant, arms, legs and torso, in that order.
    private static readonly string[] PilotHashes =
    [
        "0F48ABF20B6DB51D3C6D96A520A826618B0408C02772A27E85C72730CC4532A3",
        "1286F97921694D130D98055F828DAB46830748D44C2EFA16D32CA4C74999A9FD",
        "E278CC8E10B2CB3038495D15F53D5760178C93D3E689C624CD1CAD97E6009467",
        "CE1E6684C4FB0C2B0A47ED3C16A143B69BE7D28CA46E7CC302E9B1FD081A20A5",
        "C3AE09FFF8377DB9026F745A404ACA1EBEA43859403B507ED9A88D8015155915"
    ];

    [Theory]
    [InlineData(0, "CA1336F3DF94F81B7C977FFA90ECF380A388154227143D00CD3012605C2BE94A")]
    [InlineData(6, "247AFB7023E5E7BF84DC65B304964A055A218F80416EE847CBD54C3427C5B829")]
    [InlineData(24, "D44FD8B9A510790D003EF993E8A7606A9463E87A8AA312949A953BC65EEF7696")]
    public void SlopeRotationMatchesTheResidentThirtyTwoPixelSquare(int frame, string digest)
    {
        using var stream = GetType().Assembly.GetManifestResourceStream("Objects/X2/OstrichSlope.bin")!;
        using var reader = new BinaryReader(stream);
        reader.ReadBytes(32);
        var pixels = reader.ReadBytes(512);
        var rotations = Enumerable.Range(0, 4).Select(i => BaseEngine.RotateObject(pixels, 95 - i * 2)).ToArray();
        var indices = BaseEngine.ComposeRotation(rotations, frame);
        Assert.Equal(digest, Convert.ToHexString(SHA256.HashData(indices)));
    }

    [Fact]
    public void AllThirtyFiveInclinationsMatchTheCoprocessor()
    {
        using var bytes = new MemoryStream();
        using var output = new BinaryWriter(bytes);
        for (int angle = 416; angle <= 484; angle += 2)
        {
            var step = OstrichSegmentedSlope.Components(angle);
            Vector last = default;
            for (int n = 1; n <= 13; n++)
            {
                last = OstrichSegmentedSlope.Center(step, n);
                output.Write((ushort)(2360 + last.X.Floor()));
                output.Write((ushort)(5096 + last.Y.Floor()));
            }
            int dx = last.X.Floor(), dy = last.Y.Floor() - 25;
            int height = OstrichSegmentedSlope.Contact(step, dx, dy, false)!.Value;
            Assert.Null(OstrichSegmentedSlope.Contact(step, dx + 1, dy, false));
            Assert.Null(OstrichSegmentedSlope.Contact(step, dx, height - 6, false));
            Assert.Equal(height, OstrichSegmentedSlope.Contact(step, dx, height - 5, false));
            Assert.Null(OstrichSegmentedSlope.Contact(step, dx, height - 1, true));
            Assert.Equal(height, OstrichSegmentedSlope.Contact(step, dx, height + 23, true));
            Assert.Null(OstrichSegmentedSlope.Contact(step, dx, height + 24, true));
            output.Write((ushort)(5096 + height));
            output.Write((byte)(angle < 448 ? 1 : 4));
        }
        Assert.Equal("A3A4CB2CFB1592C3D037028155B975C1DCFB1637AE97F033B31A29EC86E30E74",
            Convert.ToHexString(SHA256.HashData(bytes.ToArray())));
    }

    private static SnesPassCapture PrepareTransfer(PackagedStage stage, out X2StageRaster raster)
    {
        Mock.Get(stage.Game).Protected().SetupGet<bool>("SupportsSnesColorComposition").Returns(true);
        raster = X2StageRaster.Attach(stage.Game);
        stage.LoadX2(7, 1);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        var pass = new SnesPassCapture(game, 256, 224, logicalTarget: true);
        raster.Connect(pass);
        for (int tick = 0; tick < 700 && game.Player is not
            { Alive: true, State: PlayerState.STAND, InputLocked: false, Landed: true }; tick++)
            stage.Tick(Keys.NONE);
        foreach (var receiver in game.Entities.OfType<IX2LogicClockReceiver>())
            receiver.AlignLogicClock(200);
        game.Player.CapturePhysics(game.PlayerPhysics with { AllowHeldDashGroundJumps = false });
        game.RNG.UpdateSeed(14352);

        return pass;
    }

    private static Keys TransferInput(int tick)
    {
        Keys input = Keys.RIGHT;
        if (tick is >= 531 and <= 592 or >= 596 and <= 616) input |= Keys.DASH;
        if (tick is >= 596 and <= 634) input |= Keys.JUMP;
        return input;
    }

    [Fact]
    public void ReversingAwayFromTheWallKeepsTheRecoilAndExplosionColumns()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        using var pass = PrepareTransfer(stage, out var raster);
        var game = stage.Game;
        for (int tick = 0; tick < 1572; tick++) stage.Tick(TransferInput(tick));

        using var display = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var bytes = new MemoryStream();
        using var output = new BinaryWriter(bytes);
        // --chaser-reverse changes direction on the first grounded request.
        // Compare all 443 displays including the full OAM at tick 1677.
        for (int tick = 1572; tick < 2015; tick++)
        {
            stage.Tick(Keys.LEFT);
            var player = game.Player;
            display.AppendData(raster.Present());
            if (tick is 1804 or 1805 or 1813 or 1814)
            {
                // The blocked landing posts idle with the walk image.
                // The tired script starts on the following visit.
                Assert.Equal((byte?)(tick switch { 1804 => 3, 1814 => 0, _ => 0x1E }), player.X2TransferImage);
            }
            if (tick is >= 1616 and <= 1676)
            {
                Assert.Equal(1676 - tick, player.RemainingInvincibilityFrames);
                Assert.Equal(tick % 2 == 1, player.InvisibleOnNextFrame);
            }
            if (tick <= 1577)
            {
                Assert.Equal(tick == 1577 ? PlayerState.WALK : PlayerState.PRE_WALK, player.State);
                Assert.Equal(tick == 1572 ? 0 : -256, player.Velocity.X.RawValue >> 8);
                Assert.Equal(tick == 1572 ? 0 : 0x51, player.X2TransferImage.GetValueOrDefault());
            }
            if (tick is 1586 or 1592 or 1595)
            {
                Assert.Equal(PlayerState.TAKING_DAMAGE, player.State);
                Assert.Equal((byte?)(tick switch { 1586 => 0x33, 1592 => 0x35, _ => 0x34 }), player.X2TransferImage);
                Assert.Equal(6, player.Health.Floor());
            }
            output.Write((ushort)game.Camera.EventScroll.X.Floor());
            output.Write((ushort)game.Camera.EventScroll.Y.Floor());
            output.Write(player.Origin.X.RawValue >> 8);
            output.Write(player.Origin.Y.RawValue >> 8);
            output.Write((byte)player.Health.Floor());
            output.Write((ushort)game.RNG.Value);
        }
        Assert.Equal("6AC2942AE1D30EA0BD89C8221792C6EC708AFC42A4BCA45EAB5F7E043D0C6D50",
            Convert.ToHexString(SHA256.HashData(bytes.ToArray())));
        Assert.Equal("626594613DDE350877F72C84D3721AC45A16A3E8CEF42556E62BAD58D4DD37AC",
            Convert.ToHexString(display.GetHashAndReset()));
    }

    [Fact]
    public void TransferToSecondChaserDuringRecoilAndBreakTheSandMachine()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        using var pass = PrepareTransfer(stage, out var raster);
        var game = stage.Game;
        using var sand = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var hull = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var effects = new MemoryStream();
        using var records = new BinaryWriter(effects);
        using var complete = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var step = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var wall = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var wind = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var recoil = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var bytes = new MemoryStream();
        using var output = new BinaryWriter(bytes);
        for (int tick = 0; tick < 2017; tick++)
        {
            stage.Tick(TransferInput(tick));
            // Full BG3 composition while walking, riding and approaching the machine.
            if (tick is >= 1293 and <= 1353 or >= 1381 and <= 1518)
            {
                var rgb = raster.Present();
                if (tick is <= 1353 or >= 1388 and <= 1413 or >= 1498)
                    sand.AppendData(rgb);
                if (tick >= 1381) hull.AppendData(rgb);
            }

            if (tick is >= 1519 and <= 1544) wind.AppendData(raster.Present());
            // Include every display, even when the PPU runs out of OBJ columns.
            if (tick is >= 1545 and <= 1606)
            {
                var rgb = raster.Present();
                complete.AppendData(rgb);
                if (tick <= 1560) wall.AppendData(rgb);
                if (tick is >= 1574 and <= 1591) step.AppendData(rgb);
            }
            if (tick is >= 1354 and <= 1380) recoil.AppendData(raster.Present());

            var player = game.Player;
            var body = game.Entities.OfType<RideChaser>().SingleOrDefault(v => v.Alive);
            if (tick is 697 or 960 or 1138 or 1353)
                Assert.Equal(tick switch { 697 => 14, 960 => 12, 1138 => 10, _ => 8 }, player.Health.Floor());
            if (tick is 1239 or 1437 or 1438 or 1439 or 1518 or 1519 or 1544 or 1545)
            {
                var slots = SnesObjectPoolController.GetOrCreate(game, 0x1818, 32, 40).Pool;
                if (tick == 1239)
                {
                    Assert.True(slots.TryGetOwner(0x1818, out int pilot));
                    Assert.Equal(0x0D98, slots.ReadRetainedWord(pilot, 12));
                }
                if (tick is 1518 or 1519)
                {
                    Assert.True(slots.TryGetOwner(0x1898, out int owner));
                    var effect = game.Entities.Single(e => e.Index == owner);
                    if (tick == 1518) Assert.IsType<CrashRoaderSmoke>(effect);
                    else Assert.IsType<XSharp.Engine.Entities.Logical.ItemTracerTarget>(effect);
                }
                if (tick is 1239 or 1544)
                {
                    Assert.True(slots.TryGetOwner(0x18B8, out int owner));
                    Assert.Equal(0x0D98, slots.ReadRetainedWord(owner, 12));
                }
                if (tick is 1437 or 1438 or 1439)
                {
                    Assert.True(slots.TryGetOwner(0x1818, out int owner));
                    var effect = game.Entities.Single(e => e.Index == owner);
                    if (tick == 1437) Assert.IsType<RideChaserTrail>(effect);
                    else Assert.IsType<XSharp.Engine.Entities.Logical.PaletteAnimation>(effect);
                }
                if (tick is 1544 or 1545)
                {
                    Assert.Equal(tick == 1544, slots.TryGetOwner(0x1998, out _));
                    Assert.Equal(tick == 1544, slots.TryGetOwner(0x18B8, out _));
                    Assert.True(slots.TryGetOwner(0x18D8, out _));
                }
            }
            if (tick is >= 1572 and <= 1575)
            {
                Assert.Equal(tick <= 1573 ? PlayerState.PRE_WALK : PlayerState.STAND, player.State);
                Assert.Equal(tick is 1573 or 1574 ? 256 : 0, player.Velocity.X.RawValue >> 8);
                Assert.Equal(4121 * 256 + 6, player.Origin.X.RawValue >> 8);
            }
            if (tick == 1595)
            {
                // Field 3088 requests wall slide with image $33 still
                // active. The following display holds the recoil pivot.
                Assert.Equal(PlayerState.WALL_SLIDE, player.State);
                Assert.Equal((byte)0x33, player.MovementRequestPresentation?.Image);
                Assert.Equal("D001E6CCB49C2CD5D4807E83226AC2F5479F720F640C421B0ABD2382DBAD421F",
                    Convert.ToHexString(SHA256.HashData(raster.Present())));
            }
            if (tick == 1558)
            {
                // $08:C171 has produced one sheet $17 particle. There is no
                // second smoke cloud from the generic slide effect.
                Assert.Single(game.Entities.OfType<NativeWallSlideDust>(),
                    effect => effect.Alive && effect.GetType() == typeof(NativeWallSlideDust));
                Assert.DoesNotContain(game.Entities.OfType<XSharp.Engine.Entities.Effects.WallSlideEffect>(),
                    effect => effect.Alive);
            }
            if (tick is >= 1544 and <= 1606)
            {
                var slots = SnesObjectPoolController.GetOrCreate(game, 0x1818, 32, 40).Pool;
                var actors = game.Entities.ToDictionary(e => e.Index);
                for (byte slot = 0; slot < 40; slot++)
                {
                    if (!slots.TryGetOwner((ushort)(0x1818 + 32 * slot), out int owner)) continue;
                    var point = actors[owner].PixelOrigin;
                    records.Write(slot);
                    records.Write(unchecked((ushort)point.X.Floor()));
                    records.Write(unchecked((ushort)point.Y.Floor()));
                }
                records.Write(byte.MaxValue);
            }
            if (tick == 1380) Assert.True(player.TakingDamage);
            if (tick is 1461 or 1462 or 1469 or 1476 or 1484 or 1491 or 1499)
            {
                Assert.NotNull(body);
                Assert.Equal(tick switch
                {
                    1462 or 1484 => 0,
                    1476 or 1499 => 2,
                    _ => 1
                }, body.CurrentAnimation.CurrentFrame);
            }
            if (tick is 1381 or 1382)
            {
                Assert.NotNull(body);
                Assert.Same(body, player.MountedVehicle);
                Assert.Equal(new Vector(3544, tick == 1381 ? 4944 : 4947), player.PixelOrigin);
            }
            if (tick == 1544) Assert.Null(player.MountedVehicle);
            if (tick == 1591) Assert.Equal(6, player.Health.Floor());
            if (tick == 1735) Assert.Equal(12, player.Health.Floor());
            if (tick == 1911) Assert.Equal(5007, player.PixelOrigin.Y.Floor());
            output.Write((ushort)game.Camera.EventScroll.X.Floor());
            output.Write((ushort)game.Camera.EventScroll.Y.Floor());
            output.Write(player.Origin.X.RawValue >> 8);
            output.Write(player.Origin.Y.RawValue >> 8);
            output.Write((byte)(body?.Health.Floor() ?? 0));
            output.Write(body == null ? 0 : body.Origin.X.RawValue >> 8);
            output.Write(body == null ? 0 : body.Origin.Y.RawValue >> 8);
            output.Write((byte)player.Health.Floor());
            output.Write((ushort)game.RNG.Value);
        }
        Assert.Equal("A574D0C6AFC88AFDC51BB4651DA85E94A16E54B2E0B3B80DC2A1412DF07E82FA",
            Convert.ToHexString(recoil.GetHashAndReset()));
        Assert.Equal("D3E5C3A2DDF5AB6482324FEF92DEA01EEDAC49220BDC2F27D087EAD07DB24D0B",
            Convert.ToHexString(hull.GetHashAndReset()));
        Assert.Equal("5384037B128E70B42AAF4C2559F733C35C32870A344BF68BBBAEAE66E434CE5F",
            Convert.ToHexString(sand.GetHashAndReset()));
        Assert.Equal(63 + 2064 * 5, effects.Length);
        Assert.Equal("47E55951A06B0179C6A96E161D55DEDD3A9072270E40E35DBE88A77939D1A7FA",
            Convert.ToHexString(SHA256.HashData(effects.ToArray())));
        Assert.Equal("EF3AF95C8B83B49F774499B9C86238BF09D24681CEC95F66DC9548AE38D57218",
            Convert.ToHexString(complete.GetHashAndReset()));
        Assert.Equal("295D8167C8B62E521B6BFC9CDDD21FB08D2E663E993BC2FCD3094C21989D0237",
            Convert.ToHexString(step.GetHashAndReset()));
        Assert.Equal("14DF4C620572420C7B70A5949761F7A0E9325736DE69289D5C66A9825FC7710B",
            Convert.ToHexString(wall.GetHashAndReset()));
        Assert.Equal("C9044C0E9407D2FDD2A97FA6E52E2D4E27482E20A3FD196FAA0D8DC2EA5050FF",
            Convert.ToHexString(wind.GetHashAndReset()));
        Assert.Equal("77F9DDB6F2697711E80C6625ED51045E66761F256D70DA5AC4453A7D492FD44C",
            Convert.ToHexString(SHA256.HashData(bytes.ToArray())));
    }

    public enum Approach { Direct, Shoot, Boost }

    [Theory]
    [InlineData(Approach.Direct, 947,
        "C45EC2772CF9785B7B7D448E0D4227534F58EC735CDBE843C34AFA22F13E4AEE",
        "AC010448CD9B5CA4D46E6795E32EDAEDE87F34FD7D349C05B0EC9C57399FC302",
        "2762EAF23CED5DD1FC002041A9B7A690B1E17919D73F20A0AD744423027DDE5B",
        "194A894E5D331DFD40B87A65FAD5E6BF3F72FFB095C340274ACACC14DCBE7758")]
    [InlineData(Approach.Shoot, 948,
        "AB15E3091E17234263FD3BC63F1DD0C56B951D11D8394CA6DDA6984825EF492B",
        "F8F1C547CFF0A7D6692D17CCC7F5EE39E64E052A9ADA3FFEF3D2B91DFB0F2812",
        "B2E7943F40511ED9931DFE34D9897A465E9E7AEB039F7FAD1B779163C91CB197",
        "026B340A0873DAB90AD1099131BB84249D059FD042C9D5B2E02315FF52641B3D")]
    [InlineData(Approach.Boost, 917,
        "F53AC1B47F2B8859CCCC2A96F63CAE570E16DC9955C0C3BA2D1E7BD7A8FA72CA",
        "BE5C8362C4FDD5A4925764683860769B6C18A7EC0855A3FD09DCE2BC737808C3",
        "CFC0B8A2B23D0045081952C0C32E282E1CA6382FC7C810F8FA55C1BC18BE56C1",
        "C59F114049A1B4C82C57D873073B4FFB569A88C0E67DE7F7C66D5BF0EBC52819")]
    public void DriveFromReadyThroughBothRoadersAndOntoTheSegmentedSurface(
        Approach approach, int visits, string route, string slope, string debris, string scene)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        Mock.Get(stage.Game).Protected().SetupGet<bool>("SupportsSnesColorComposition").Returns(true);
        var raster = X2StageRaster.Attach(stage.Game);
        stage.LoadX2(7, 1);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        for (int tick = 0; tick < 700 && game.Player is not
            { Alive: true, State: PlayerState.STAND, InputLocked: false, Landed: true }; tick++)
            stage.Tick(Keys.NONE);
        foreach (var receiver in game.Entities.OfType<IX2LogicClockReceiver>())
            receiver.AlignLogicClock(200);
        game.RNG.UpdateSeed(14352);

        using var bytes = new MemoryStream();
        using var output = new BinaryWriter(bytes);
        using var pass = new SnesPassCapture(game, 256, 224, logicalTarget: true);
        raster.Connect(pass);
        using var screen = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var ramp = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var wreck = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);

        void AppendPlane(IncrementalHash stream, IEnumerable<Sprite> sprites)
        {
            raster.StartActorPlane(unchecked((int)0xFF010101));
            foreach (var sprite in sprites.Where(s => s.Visible).OrderBy(s => s.Priority))
                sprite.Render(null!);
            var rgb = raster.Scanout();
            // Isolated draws precede the horizontal shake in the scene pass.
            var offset = game.ObserveForegroundScroll() - game.Camera.LeftTop;
            int shift = 3 * offset.X.Floor();
            Assert.True(shift is 0 or 9);
            Assert.Equal(0, offset.Y.Floor());
            if (shift > 0)
                for (int i = 0; i < rgb.Length; i += 768)
                {
                    rgb.AsSpan(i + shift, 768 - shift).CopyTo(rgb.AsSpan(i));
                    rgb.AsSpan(i + 768 - shift, shift).Fill(1);
                }
            stream.AppendData(rgb);
        }

        for (int tick = 0; tick < visits; tick++)
        {
            var extra = approach switch
            {
                Approach.Shoot when tick == 551 => Keys.SHOT,
                Approach.Boost when tick is >= 531 and <= 592 => Keys.DASH,
                _ => Keys.NONE
            };
            stage.Tick(Keys.RIGHT | extra);
            if (approach == Approach.Direct && tick is 573 or 574 or 575)
            {
                var slots = SnesObjectPoolController.GetOrCreate(game, 0x1818, 32, 40).Pool;
                Assert.True(slots.TryGetOwner(0x1818, out int index));
                var owner = game.AliveEntities.Single(entity => entity.Index == index);
                if (tick == 573) Assert.IsType<RideChaserTrail>(owner);
                else Assert.IsType<XSharp.Engine.Entities.Logical.PaletteAnimation>(owner);
                Assert.Equal(tick == 573 ? 2297 : tick == 574 ? 2432 : 4, owner.PixelOrigin.X.Floor());
            }
            // The number of repeated video fields depends on the approach.
            bool sample = approach switch
            {
                Approach.Boost => tick is >= 483 and <= 571 or >= 575 and <= 586 or 591,
                Approach.Shoot => tick is >= 546 and <= 555 or 579 or >= 587 and <= 601 or 606,
                _ => tick is >= 546 and <= 583 or >= 591 and <= 603 or 608
            };
            if (sample)
            {
                screen.AppendData(raster.Present());
                var actors = game.AliveEntities.OfType<Sprite>();
                AppendPlane(ramp, actors.Where(s => s is OstrichSlopePart or OstrichSegmentedSlope));
                if (tick >= (approach == Approach.Boost ? 576 : 594))
                    AppendPlane(wreck, actors.OfType<X2EnemyDebris>().Where(s => s.FragmentSubtype is >= 0xA0 and <= 0xA4));
            }
            var player = game.Player;
            var body = game.Entities.OfType<RideChaser>().SingleOrDefault(v => v.Alive);
            output.Write((ushort)game.Camera.EventScroll.X.Floor());
            output.Write((ushort)game.Camera.EventScroll.Y.Floor());
            output.Write((ushort)player.PixelOrigin.X.Floor());
            output.Write((ushort)player.PixelOrigin.Y.Floor());
            output.Write((byte)player.Health.Floor());
            output.Write((byte)(body?.Health.Floor() ?? 0));
            output.Write(body == null ? 0 : body.Origin.X.RawValue >> 8);
            output.Write(body == null ? 0 : body.Origin.Y.RawValue >> 8);
            output.Write((ushort)game.RNG.Value);
            if (approach == Approach.Boost && tick == 576)
            {
                Assert.Null(player.MountedVehicle);
                Assert.Equal(new Vector(2416, 4960), player.PixelOrigin);
            }
            if (approach != Approach.Boost && tick == 594)
            {
                Assert.Null(player.MountedVehicle);
                Assert.Equal(new Vector(2377, approach == Approach.Shoot ? 5039 : 5032), player.PixelOrigin);
                var parts = game.AliveEntities.OfType<OstrichSlopePart>().ToArray();
                Assert.Equal(13, parts.Length);
                Assert.Contains(parts, part => part.Visible && part.CurrentAnimation != null);
            }
            if (approach == Approach.Direct && tick is 594 or 595 or 598 or 599)
            {
                var visible = game.AliveEntities.OfType<OstrichSlopePart>().Where(p => p.Visible).ToArray();
                Assert.NotEmpty(visible);
                Assert.All(visible, p => Assert.Equal(tick == 594 ? 0 : tick < 599 ? 6 : 24,
                    p.CurrentAnimation.CurrentFrame));
            }
            if (approach == Approach.Direct && tick is 747 or 748)
                Assert.Equal(tick == 747 ? 5257 : 5263, player.PixelOrigin.Y.Floor());
        }
        Assert.Equal(route, Convert.ToHexString(SHA256.HashData(bytes.ToArray())));
        Assert.Equal(slope, Convert.ToHexString(ramp.GetHashAndReset()));
        Assert.Equal(debris, Convert.ToHexString(wreck.GetHashAndReset()));
        Assert.Equal(scene, Convert.ToHexString(screen.GetHashAndReset()));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CrashRoadersDamageTheHullAndTheWallCrashReleasesControl(bool originalSlots)
    {
        using var stage = new PackagedStage(originalSlots, nativeCameraBounds: true);
        stage.LoadX2(7, 1);
        var game = stage.Game;
        for (int tick = 0; tick < 720 && game.Player?.MountedVehicle == null; tick++)
            stage.Tick(Keys.RIGHT);
        var player = game.Player;
        var machine = Assert.IsType<RideChaser>(player.MountedVehicle);
        var health = player.Health;
        var hits = new List<int>();
        for (int i = 0; i < 600 && player.MountedVehicle != null; i++)
        {
            var before = machine.Health;
            stage.Tick(Keys.RIGHT);
            if (machine.Health < before)
            {
                Assert.Contains(game.Entities.OfType<CrashRoader>(),
                    r => r.Alive && (r.Origin.X - player.Origin.X).Abs < 32);
                hits.Add(machine.Health.Floor());
            }
            Assert.Equal(health, player.Health);
        }
        Assert.Equal(new[] { 8, 6 }, hits);
        Assert.Null(player.MountedVehicle);
        Assert.True(player.Visible && !player.InputLocked);
        Assert.Equal(2377, player.PixelOrigin.X.Floor());

        // Keep Jump released through the automatic ejection, then back
        // away from the wall and start a fresh jump on foot.
        for (int i = 0; i < 30; i++) stage.Tick(Keys.RIGHT);
        Assert.True(player.Landed);
        Assert.False(player.GoingUp);
        for (int i = 0; i < 10; i++) stage.Tick(Keys.LEFT);
        Assert.True(player.Origin.X < 2440);
        int floor = player.PixelOrigin.Y.Floor();
        for (int i = 0; i < 8; i++) stage.Tick(Keys.JUMP);
        Assert.True(player.Origin.Y < floor - 10);
    }

    [Theory]
    [InlineData(AclandaProjectileKind.NarrowBody, 39, 3, false)]
    [InlineData(AclandaProjectileKind.WideBody, 35, 3, false)]
    [InlineData(AclandaProjectileKind.BallisticHead, 2, 2, false)]
    [InlineData(AclandaProjectileKind.NarrowBody, 39, 3, true)]
    [InlineData(AclandaProjectileKind.WideBody, 35, 3, true)]
    [InlineData(AclandaProjectileKind.BallisticHead, 2, 2, true)]
    public void AclandaCanOnlyDamageTheHullOnItsOwnContactPass(
        AclandaProjectileKind kind, int firstContact, int damage, bool leaveDrawWindow)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX2(7, 1);
        var game = stage.Game;
        for (int i = 0; i < 720 && game.Player?.MountedVehicle == null; i++) stage.Tick(Keys.RIGHT);
        var rider = game.Player;
        var machine = Assert.IsType<RideChaser>(rider.MountedVehicle);
        for (int i = 0; i < 20; i++) stage.Tick(Keys.RIGHT);
        var owner = game.Entities.Create<Aclanda>(new { Origin = machine.Origin + (104, -64) }).Target;
        owner.Spawn();
        stage.Tick();
        Assert.True(owner.Alive);
        var dispatcher = Assert.Single(game.Entities.OfType<X2ActorDispatcher>());
        Assert.True(dispatcher.SpawnAclandaProjectile(owner, kind, machine.Origin, (3, 0)));
        game.CompleteGameplaySpawns();
        var shot = Assert.Single(game.Entities.OfType<AclandaProjectile>());
        var hp = rider.Health;
        int firstHit = firstContact + (leaveDrawWindow ? 2 : 0);
        for (int visit = 1; visit <= firstHit; visit++)
        {
            // Keep the charging projectile over the moving hull, as in the CPU probe.
            var position = leaveDrawWindow && visit == firstContact
                ? new Vector(machine.Origin.X, game.Camera.Top - 32) : machine.Origin;
            shot.OnWeaponDisplacement(position - shot.Origin);
            stage.Tick();
            Assert.Same(machine, rider.MountedVehicle);
            Assert.Equal(hp, rider.Health);
            int expected = visit == firstHit ? 10 - damage : 10;
            Assert.True(machine.Health == expected,
                $"{kind} visit {visit}, routine {shot.OriginalState.Routine}, hull HP {machine.Health}, expected {expected}");
        }
        stage.Tick();
        Assert.Equal(10 - damage, machine.Health.Floor());
        Assert.Equal(hp, rider.Health);
    }

    [Fact]
    public void RoadRiderHitsTheHullAndFlashesItsOwnColorsForOneUpdate()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX2(7, 1);
        var game = stage.Game;
        for (int tick = 0; tick < 720 && game.Player?.MountedVehicle == null; tick++)
            stage.Tick(Keys.RIGHT);
        var x = game.Player;
        var machine = Assert.IsType<RideChaser>(x.MountedVehicle);
        for (int t = 0; t < 20; t++) stage.Tick(Keys.RIGHT);
        var normal = machine.Palette;
        Assert.NotNull(normal);
        var hp = x.Health;
        Assert.Equal(10, machine.Health.Floor());
        // Place an actual $47 in the path after the startup protection expires.
        var enemy = game.Entities.Create<RoadRider>(new { Origin = machine.Origin + (16, 0) }).Target;
        enemy.Spawn();
        for (int t = 0; t < 8 && machine.Health.Floor() == 10; t++) stage.Tick(Keys.RIGHT);
        Assert.Equal(8, machine.Health.Floor());
        Assert.Same(normal, machine.Palette);
        stage.Tick(Keys.RIGHT);
        Assert.Same(machine, x.MountedVehicle);
        Assert.Equal(hp, x.Health);
        Assert.True(machine.Visible);
        Assert.NotNull(machine.Palette);
        Assert.NotSame(normal, machine.Palette);
        // Sort by the normal RGB so a sheet-specific index permutation cannot
        // conceal a swapped pair. The digest comes from test_x2_chaser_contact.
        var pairs = Enumerable.Range(1, 15)
            .Select(i => (Body: normal.GetColor(i), Hit: machine.Palette.GetColor(i)))
            .OrderBy(p => (p.Body.R, p.Body.G, p.Body.B))
            .SelectMany(p => new[] { p.Body.R, p.Body.G, p.Body.B, p.Hit.R, p.Hit.G, p.Hit.B });
        Assert.Equal("DBE1BA977E47DD42623327F494264E6A9C28BC8A702FDE0871D66C6568D98CA1",
            Convert.ToHexString(SHA256.HashData(pairs.ToArray())));
        stage.Tick(Keys.RIGHT);
        Assert.Same(normal, machine.Palette);
        Assert.False(machine.Visible);
        Assert.Equal(8, machine.Health.Floor());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void MountedArmorCoversTheHullAndReleasesWhenXJumpsOff(bool turn)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX2(7, 1);
        var game = stage.Game;
        // A legacy package has just the combined vehicle and stock rider.
        // A missing sheet in a package that declares the bank is a failure.
        if (typeof(RideChaserPilot).Assembly.GetManifestResourceInfo("Objects/X2/RideChaserPilot.bin") == null)
        {
            Assert.Null(RideChaserPilot.Select(game, 104));
            return;
        }
        var pilot = game.GetSpriteSheetByName("X2.RideChaserPilot");
        Assert.NotNull(pilot);
        Assert.Equal(25, pilot.FrameCount);
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        game.EquipArmor(ArmorLoadout.FromParts((ArmorParts)15, OriginalGame.X2));
        for (int tick = 0; tick < 720 && game.Player?.MountedVehicle == null; tick++)
            stage.Tick(Keys.RIGHT);
        var x = game.Player;
        Assert.NotNull(x);
        var machine = Assert.IsType<RideChaser>(x.MountedVehicle);
        var frames = Enumerable.Range(0, 25).Select(i => pilot.GetFrame(i).Texture).ToArray();
        int stop = turn ? 77 : 154;
        for (int t = 2; t <= stop; t++)
        {
            if (t != 2) stage.Tick(turn ? t >= 20 ? Keys.LEFT : Keys.NONE : Keys.RIGHT);
            Assert.Same(machine, x.MountedVehicle);
            Assert.True(x.Visible && machine.Visible);
            if (turn)
            {
                Assert.Equal(t < 46 ? Direction.RIGHT : Direction.LEFT, x.Direction);
                Assert.Equal(t < 70 ? Direction.RIGHT : Direction.LEFT, machine.Direction);
                if (t is 30 or 53) CheckLayers(game, machine, pilot, frames, 107, t == 30 ? 7 : 10);
                if (t is 43 or 48) CheckLayers(game, machine, pilot, frames, 108, t == 43 ? 8 : 9);
            }
            else
            {
                if (t is 2 or 78 or 148) CheckLayers(game, machine, pilot, frames, 104, t == 78 ? 1 : 0);
                if (t is 53 or 70 or 121) CheckLayers(game, machine, pilot, frames, 106, t == 70 ? 2 : 1);
                if (t is 61 or 129) CheckLayers(game, machine, pilot, frames, 105, 2);
            }
        }

        stage.Tick(Keys.UP | Keys.JUMP);
        Assert.Null(x.MountedVehicle);
        Assert.Null(game.SelectPlayerPoseEffect(x));
        Assert.True(x.Visible);
        var free = Draw(game);
        Assert.DoesNotContain(free, draw => frames.Contains(draw.Arguments[0]));
        Assert.Equal("X", x.SpriteSheetName);
        Assert.Equal(4, free.Count(draw => ReferenceEquals(draw.Arguments[1], x.Palette)));
    }

    private static IInvocation[] Draw(BaseEngine game)
    {
        var mock = Mock.Get(game);
        mock.Invocations.Clear();
        game.DrawWorldActors(0);
        game.DrawWorldActors(1);
        return mock.Invocations.Where(i => i.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
    }

    private static void CheckLayers(BaseEngine game, RideChaser machine, SpriteSheet pilot, ITexture[] frames, int image, int hullFrame)
    {
        var x = game.Player;
        Assert.NotNull(x);
        var clock = x.X2ScenePresentation;
        Assert.True(clock.HasValue);
        Assert.Equal(image, (int)clock.Value.Image);
        Assert.Equal(machine.PixelOrigin, x.PixelOrigin);
        var palette = Enumerable.Range(1, 15).ToDictionary(i => pilot.CurrentPalette.GetColor(i).ToBgra(), i => (byte)i);
        palette[0] = 0;
        Assert.Equal(hullFrame, machine.CurrentAnimation.CurrentFrame);
        var hull = machine.SpriteSheet.GetFrameSequence("Original")[hullFrame].Texture;
        var strip = new byte[16 * 64 * 80];
        for (int mask = 0; mask < 16; mask++)
        {
            game.EquipArmor(ArmorLoadout.FromParts((ArmorParts)mask, OriginalGame.X2));
            var draws = Draw(game);
            var chassis = Assert.Single(draws, call => ReferenceEquals(call.Arguments[0], hull));
            var layers = draws.Where(call => frames.Contains(call.Arguments[0])).ToArray();
            int n = image - 104;
            var expected = new List<ITexture> { frames[n + ((mask & 1) != 0 ? 5 : 0)] };
            if ((mask & 4) != 0) expected.Add(frames[10 + n]);
            if ((mask & 8) != 0) expected.Add(frames[15 + n]);
            if ((mask & 2) != 0) expected.Add(frames[20 + n]);
            Assert.Equal(expected, layers.Select(c => (ITexture)c.Arguments[0]));
            Assert.True(Array.IndexOf(draws, chassis) < Array.IndexOf(draws, layers[0]));
            Assert.All(layers, call => Assert.Same(x.Palette, call.Arguments[1]));
            if (mask == 15) CheckDepth(game, chassis, layers, image);
            var plane = X2IndexedActorPlane.Compose(game, layers);
            int left = (x.PixelOrigin.X - game.Camera.Left).Floor();
            int top = (x.PixelOrigin.Y - game.Camera.Top).Floor();
            for (int y = 0; y < 80; y++)
            for (int u = 0; u < 64; u++)
            {
                int screenX = left + (x.Direction == Direction.RIGHT ? u - 32 : 31 - u);
                strip[(mask * 80 + y) * 64 + u] = palette[plane[(top + y - 64) * 256 + screenX]];
            }
        }
        Assert.Equal(clock, x.X2ScenePresentation);
        Assert.Equal(PilotHashes[image - 104], Convert.ToHexString(SHA256.HashData(strip)));
    }

    // Visible contributions from front to back (body, legs, arms, pilot).
    // The central turn pose still submits its completely transparent legs.
    private static readonly int[][] VisibleBySlot =
    [
        [102, 109, 44, 158],
        [125, 110, 32, 139],
        [121, 110, 48, 137],
        [30, 43, 74, 174],
        [56, 0, 74, 165]
    ];

    private static void CheckDepth(BaseEngine game, IInvocation hull, IInvocation[] layers, int image)
    {
        var plane = X2IndexedActorPlane.Compose(game, [hull, ..layers]);
        var occupied = new bool[plane.Length];
        int rank = 0;
        foreach (var layer in layers.Reverse().Append(hull))
        {
            var samples = X2IndexedActorPlane.Compose(game, layer);
            int visible = 0;
            for (int i = 0; i < samples.Length; i++)
            {
                if (samples[i] == 0 || occupied[i]) continue;
                Assert.Equal(samples[i], plane[i]);
                occupied[i] = true;
                visible++;
            }
            if (rank < 4)
                Assert.Equal(VisibleBySlot[image - 104][rank++], visible);
            else
                Assert.True(visible > 0);
        }
    }
}
