using Moq;
using XSharp.Enemies.X2;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, 56255)]
    [InlineData(1, 56255)]
    [InlineData(2, 37714)]
    [InlineData(3, 47371)]
    public void RabbitLandingReservesTheCompanionBeforeRollingForEachPuff(int free, int seed)
    {
        PrepareEventSpawning();
        PrepareMovieInventory(OriginalGame.X2);
        engine.UseOriginalObjectSlots = true;
        PrepareFacingSprite<NativeLandingDust>("X Effects", "WallSlideEffect", 6);
        SpawnTestController<X2ActorDispatcher>();
        var emitter = SpawnTestController<PlayerWeaponController>();
        emitter.EnableNativeDust = true;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40 - free; i++)
            Assert.True(pool.TryAllocate(1000 + i, out _));

        engine.RNG.UpdateSeed(56255);
        ((IX2DustEmitter)emitter).EmitRabbitLanding((1520, 1302));
        Assert.Equal(seed, engine.RNG.Value);
        Assert.Equal(free > 0 ? 1 : 0, engine.Entities.OfType<RabbitLandingSlot>().Count());
        var puffs = engine.Entities.OfType<NativeLandingDust>().OrderBy(p => p.NativeSlotAddress).ToArray();
        Assert.Equal(System.Math.Max(0, free - 1), puffs.Length);
        Assert.False(pool.HasFree);
        foreach (var puff in puffs)
        {
            FinishSpawn(puff);
            Assert.Equal(new Vector(puff == puffs[0] ? 1530 : 1509, 1330), puff.Origin);
            Assert.Equal(new X2WallDustOriginalState(5, 0, 3, 0xC69B), puff.OriginalState);
            for (int age = 1; age <= 24; age++)
            {
                puff.PreThink();
                puff.DoFrame();
                puff.PostThink();
                Assert.Equal(age == 24, puff.MarkedToRemove);
            }
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    [InlineData(40)]
    public void CrystalBridgeUsesVehicleContactAndClearsBeforeAllocatingDebris(int free)
    {
        PrepareX2CameraPool(true);
        PrepareCrystalBlock();
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(CrystalBridge).AssemblyQualifiedName!] =
            new PrecacheAction(typeof(CrystalBridge)) { Called = true };
        var package = X2EncounterTerrain("06", new Box(1360, 1120, 256, 192));
        var row = package.Entries["events/native.json"].EnumerateArray().Single(e =>
            e.GetProperty("type").GetInt32() == 3 && e.GetProperty("id").GetInt32() == 0x4F);
        Vector anchor = (row.GetProperty("x").GetInt32(), row.GetProperty("y").GetInt32());
        Assert.Equal(new Vector(1472, 1208), anchor);
        Target().Origin = anchor;
        engine.Camera.SetOrigin(anchor, false);
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, 0x4F, engine, 0, anchor, out var bridge));
        bridge.CreateResources();
        engine.CompleteGameplaySpawns();
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        Assert.True(bridge.Alive);
        StepCrystalRoom(bridge);
        for (int x = 1408; x <= 1520; x += 16) CrystalMap((x, 1200), 1);

        var armor = ReinforcedArmor((1472, 1164));
        for (int i = 0; i < 2; i++) armor.Control.Step(Keys.NONE, Keys.NONE, true, false, false);
        Assert.True(armor.Control.Mount());
        StepCrystalRoom(bridge);
        CrystalMap((1472, 1200), 1);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = free; i < 40; i++) Assert.True(pool.TryAllocate(600 + i, out _));
        armor.Origin += (0, 1);
        StepCrystalRoom(bridge);
        for (int x = 1408; x <= 1520; x += 16) CrystalMap((x, 1200), 0);
        CrystalMap((1392, 1200), 392);
        CrystalMap((1536, 1200), 358);
        Assert.True(bridge.MarkedToRemove || !bridge.Alive);
        var pieces = engine.Entities.OfType<X2EnemyDebris>().ToArray();
        Assert.Equal(System.Math.Min(13, free), pieces.Length);
        for (int i = 0; i < pieces.Length; i++)
        {
            Assert.Equal(new Vector(1504 - 8 * i, 1208), pieces[i].Origin);
            Assert.InRange(pieces[i].FragmentSubtype, (byte)0x85, (byte)0x88);
        }
    }
}

[Collection("Engine singleton")]
public sealed class X2CrystalBridgeStageTests
{
    [Fact]
    public void RabbitFromReadySurvivesRefleczerBreaksTheBridgeAndLandsOnSpikes()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX2(6, 0);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        for (int t = 0; t < 700 && game.Player is not
            { Alive: true, State: PlayerState.STAND, InputLocked: false, Landed: true }; t++)
            stage.Tick();
        foreach (var receiver in game.Entities.OfType<IX2LogicClockReceiver>())
            receiver.AlignLogicClock(221);
        game.RNG.UpdateSeed(62622);
        var player = game.Player;
        using var path = new MemoryStream();
        using var motion = new BinaryWriter(path);
        using var trace = new MemoryStream();
        using var sample = new BinaryWriter(trace);
        RabbitRideArmor armor = null!;
        for (int n = 1421; n <= 2430; n++)
        {
            stage.Tick(Keys.RIGHT | (n is >= 1612 and < 1632 ? Keys.JUMP : Keys.NONE));
            if (n == 1664) Assert.Equal(15, player.Health.Floor());
            if (n == 1880) armor = Assert.Single(game.Entities.OfType<RabbitRideArmor>(), a => a.Alive);
            motion.Write(player.Origin.X.RawValue >> 8);
            motion.Write(player.Origin.Y.RawValue >> 8);
            motion.Write((short)(player.Velocity.X.RawValue >> 8));
            motion.Write((short)(player.Velocity.Y.RawValue >> 8));
            motion.Write((byte)player.Health.Floor());
            motion.Write(n < 1880 ? 0 : armor.Origin.X.RawValue >> 8);
            motion.Write(n < 1880 ? 0 : armor.Origin.Y.RawValue >> 8);
            motion.Write(game.RNG.Value);
            motion.Write((ushort)game.Camera.EventScroll.X.Floor());
            motion.Write((ushort)game.Camera.EventScroll.Y.Floor());
            if (n < 1913)
            {
                Assert.Null(player.MountedVehicle);
                continue;
            }
            Assert.Same(armor, player.MountedVehicle);
            Assert.Equal(n < 2204 ? 32 : 30, armor.Control.Health);
            if (n is 2247 or 2248)
            {
                var beam = Assert.Single(game.Entities.OfType<RefleczerBeam>(), p => p.Alive);
                Assert.Equal(new Vector(1511 + XSharp.Math.Fixed.FixedSingle.FromSubpixels(196),
                    1128 + XSharp.Math.Fixed.FixedSingle.FromSubpixels(60)), beam.Origin);
                if (n == 2248) Assert.Equal(0, beam.ContactDamage.Floor());
            }
            if (n == 2249)
                Assert.DoesNotContain(game.Entities.OfType<RefleczerBeam>(), p => p.Alive && !p.MarkedToRemove);
            if (n > 2268) continue; // End of the isolated bank 03 comparison.
            int age = n - 1913;
            sample.Write(armor.Origin.X.RawValue >> 8);
            sample.Write(armor.Origin.Y.RawValue >> 8);
            sample.Write((ushort)player.Origin.X.Floor());
            sample.Write((ushort)player.Origin.Y.Floor());
            sample.Write((byte)player.Health.Floor());
            if (age == 313) Assert.Contains(game.Entities.OfType<CrystalBridge>(), b => b.Alive);
            if (age == 314)
            {
                Assert.DoesNotContain(game.Entities.OfType<CrystalBridge>(), b => b.Alive);
                Assert.Equal(13, game.Entities.OfType<X2EnemyDebris>()
                    .Count(p => p.Alive && p.FragmentSubtype is >= 0x85 and <= 0x88));
            }
            if (age >= 338)
            {
                Assert.True(armor.Landed && armor.WorldCollider.LandedOnLethalSpike);
                Assert.Equal(1302, armor.Origin.Y.Floor());
            }
        }
        Assert.Equal("70f4390c9adb70e1b092903a5b8af476b559b534d98ffb6d5188ef023c73a158",
            Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(path.ToArray())));
        Assert.Equal("66e0270bb503c638b676012581b6058bcab8aeaa8e8ab0b06a889c4a0d251372",
            Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(trace.ToArray())));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void RabbitBreaksTheBridgeInThePackagedShaft(bool originalSlots)
    {
        using var stage = new PackagedStage(originalSlots, keepFrames: true);
        var armor = EnterRabbit(stage);
        var game = stage.Game;
        var player = game.Player;
        bool seen = false;
        for (int t = 0; t < 420 && armor.Origin.Y < 1200; t++)
        {
            stage.Tick(armor.Origin.X < 1464 ? Keys.RIGHT : Keys.NONE);
            seen |= game.Entities.OfType<CrystalBridge>().Any(b => b.Alive);
        }
        Assert.True(seen && armor.Origin.Y >= 1200, $"bridge {seen} {armor.Origin} {armor.Phase} cam {game.Camera.LeftTop}");
        Assert.Same(armor, player.MountedVehicle);
        for (int x = 1408; x <= 1520; x += 16)
            Assert.Same(game.ResolveLevelMap("ForegroundTilemap", 0),
                game.World.ForegroundLayout.GetMapFrom(new Vector(x, 1200) + Consts.WORLD_OFFSET));

        using var reader = new BinaryReader(GetType().Assembly.GetManifestResourceStream("Objects/X2/CrystalBlock.bin")!);
        var colors = NativeObjectArt.ReadColors(reader);
        var frames = NativeObjectArt.ReadGroup(reader, "Original", 5, reader.ReadBytes(47 * 32), colors, 96).Frames;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        var mock = Mock.Get(game);
        var pieces = game.Entities.OfType<X2EnemyDebris>()
            .Where(p => p.Alive && p.FragmentSubtype is >= 0x85 and <= 0x88).ToArray();
        Assert.Equal(13, pieces.Length);
        var rendered = new HashSet<X2EnemyDebris>();
        for (int t = 0; t < 4; t++)
        {
            if (t > 0) stage.Tick();
            foreach (var piece in pieces)
            {
                Assert.True(piece.Alive);
                int slot = (piece.NativeSlotAddress - 0x1818) >> 5;
                bool visible = (piece.OriginalState.Counter & 1) != (slot & 1);
                Assert.Equal(visible, piece.Visible);
                mock.Invocations.Clear();
                piece.Render(null!);
                var calls = mock.Invocations.Where(i => i.Method.Name == nameof(BaseEngine.RenderSprite));
                if (!visible)
                {
                    Assert.Empty(calls);
                    continue;
                }

                var call = Assert.Single(calls);
                var screen = X2IndexedActorPlane.Compose(game.Camera.LeftTop.RoundToFloor(), [call], null);
                var cut = frames[piece.FragmentSubtype - 0x84];
                var origin = game.WorldVectorToScreen(piece.PixelOrigin, false);
                int left = (int)origin.X - cut.X, top = (int)origin.Y - cut.Y;
                var expected = new int[256 * 224];
                for (int y = 0; y < cut.Height; y++)
                    Array.Copy(cut.Pixels, cut.Width * y, expected, (top + y) * 256 + left, cut.Width);
                Assert.True(screen.AsSpan().SequenceEqual(expected),
                    $"Fragment {piece.FragmentSubtype:X2} slot {slot} at {left},{top}");
                rendered.Add(piece);
            }
        }
        Assert.Equal(13, rendered.Count);
    }

    [Fact]
    public void RabbitCockpitPreservesEveryContestedPilotPixelInBothDirections()
    {
        using var stage = new PackagedStage(true, keepFrames: true);
        var armor = EnterRabbit(stage);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        var mock = Mock.Get(game);
        int[] sequence = [26, 25, 24, 0, 1, 2, 3, 4, 5, 6, 7, 8];
        int next = 0;
        for (int t = 0; t < 160 && next < sequence.Length; t++)
        {
            Assert.Same(armor, game.Player.MountedVehicle);
            int image = armor.Control.Image;
            if (image == sequence[next])
            {
                // Native idle and first walk cycle, b68-rabbit-cockpit.md.
                foreach (var facing in new[] { Direction.LEFT, Direction.RIGHT })
                {
                    armor.Direction = facing;
                    var (blue, full, blueOverlap, fullOverlap) = image switch
                    {
                        2 or 4 or 6 or 8 => (230, 244, 111, 114),
                        3 or 7 => (219, 232, 107, 112),
                        _ => (241, 256, 116, 118)
                    };
                    Check(0, blue, blueOverlap);
                    Check(15, full, fullOverlap);
                    if (image == 0)
                    {
                        Check(1, 248, 116);
                        Check(4, 241, 116);
                        Check(5, 248, 116);
                    }
                }
                next++;
            }
            stage.Tick(next >= 4 ? Keys.RIGHT : Keys.NONE);
        }
        Assert.Equal(sequence.Length, next);

        void Check(int mask, int count, int overlap)
        {
            game.EquipArmor(ArmorLoadout.FromParts((ArmorParts)mask, OriginalGame.X2));
            mock.Invocations.Clear();
            armor.Render(null!);
            var calls = mock.Invocations.Where(i => i.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
            Assert.Same(armor.Palette, calls[0].Arguments[1]);
            var hull = X2IndexedActorPlane.Compose(game, calls[0]);
            var pilot = X2IndexedActorPlane.Compose(game, calls[1..]);
            var result = X2IndexedActorPlane.Compose(game, calls);
            Assert.Equal(count, pilot.Count(c => c != 0));
            Assert.Equal(overlap, pilot.Where((c, i) => c != 0 && hull[i] != 0).Count());
            for (int i = 0; i < pilot.Length; i++)
                if (pilot[i] != 0) Assert.Equal(pilot[i], result[i]);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RabbitCockpitFollowsThePunchAndStopsDrawingThePilotOnExit(bool airborne)
    {
        using var stage = new PackagedStage(true, keepFrames: true);
        var armor = EnterRabbit(stage);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        var mock = Mock.Get(game);
        for (int t = 0; t < 80 && armor.Phase != RabbitRideArmorState.Standing; t++)
            stage.Tick();
        Assert.Equal(RabbitRideArmorState.Standing, armor.Phase);
        if (airborne)
            for (int t = 0; t < 7; t++) stage.Tick(Keys.JUMP);

        int[] sequence = airborne ? [12, 16, 17, 18, 17, 16, 12] : [0, 9, 10, 11, 10, 9, 0];
        int next = 0;
        // Native pilot / hull masks in test_x2_rabbit_cockpit.py.
        const int frameBytes = 48 * 32;
        int stripBytes = frameBytes * sequence.Length;
        var left = new byte[16 * stripBytes];
        var right = new byte[left.Length];
        for (int t = 0; t < 40 && next < sequence.Length; t++)
        {
            Assert.Same(armor, game.Player.MountedVehicle);
            int image = armor.Control.Image;
            if (image == sequence[next])
            {
                foreach (var facing in new[] { Direction.LEFT, Direction.RIGHT })
                {
                    armor.Direction = facing;
                    var strip = facing == Direction.RIGHT ? right : left;
                    for (int gear = 0; gear < 16; gear++)
                    {
                        // CPU bit 1 is arms, bit 2 is chest. ArmorParts reverses them.
                        int mask = (gear & 9) | ((gear & 2) << 1) | ((gear & 4) >> 1);
                        game.EquipArmor(ArmorLoadout.FromParts((ArmorParts)mask, OriginalGame.X2));
                        mock.Invocations.Clear();
                        armor.Render(null!);
                        var calls = mock.Invocations.Where(i => i.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
                        var hull = X2IndexedActorPlane.Compose(game, calls[0]);
                        var pilot = X2IndexedActorPlane.Compose(game, calls[1..]);
                        var result = X2IndexedActorPlane.Compose(game, calls);
                        var origin = game.WorldVectorToScreen(armor.PixelOrigin, false);
                        int offset = gear * stripBytes + next * frameBytes;
                        for (int i = 0; i < pilot.Length; i++)
                        {
                            if (pilot[i] == 0) continue;
                            Assert.Equal(pilot[i], result[i]);
                            int x = i % 256 - (int)origin.X;
                            int u = (facing == Direction.RIGHT ? x : -1 - x) + 24;
                            int v = i / 256 - (int)origin.Y + 48;
                            Assert.InRange(u, 0, 47);
                            Assert.InRange(v, 0, 31);
                            strip[offset + v * 48 + u] = (byte)(hull[i] == 0 ? 1 : 2);
                        }
                    }
                }
                next++;
            }
            stage.Tick((airborne ? Keys.JUMP : Keys.NONE) | (t == 0 ? Keys.SHOT : Keys.NONE));
        }
        Assert.Equal(sequence.Length, next);
        string expected = airborne
            ? "24B44F6F4D00243740A5254C1F641EE98F8BECE72F040BADB0D87378565F7B08"
            : "6F3A8748F4F3714E6EF08A88AADFCAFFE73E28E5CDC152E4D26A24A04BC4D44A";
        Assert.Equal(expected, Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(right)));
        Assert.Equal(right, left);

        stage.Tick(Keys.UP);
        stage.Tick(Keys.UP | Keys.JUMP);
        for (int t = 0; t < 5 && game.Player.MountedVehicle != null; t++) stage.Tick();
        Assert.Null(game.Player.MountedVehicle);
        mock.Invocations.Clear();
        armor.Render(null!);
        Assert.Single(mock.Invocations.Where(i => i.Method.Name == nameof(BaseEngine.RenderSprite)));
    }

    internal static RabbitRideArmor EnterRabbit(PackagedStage stage)
    {
        stage.LoadX2(6, 0);
        var game = stage.Game;
        for (int t = 0; t < 700 && game.Player is not
            { Alive: true, State: PlayerState.STAND, InputLocked: false, Landed: true }; t++)
            stage.Tick();
        var player = game.Player;
        player.Origin = (1057, 847);
        game.NoCameraConstraints = game.Camera.NoConstraints = true;
        game.Camera.SetOrigin(player.Origin, false);
        game.Camera.FocusOn = player;
        game.RestartImportedCameraEvents([]);
        for (int t = 0; t < 100 && player.MountedVehicle == null; t++) stage.Tick(t < 40 ? Keys.NONE : Keys.RIGHT);
        return Assert.IsType<RabbitRideArmor>(player.MountedVehicle);
    }
}
