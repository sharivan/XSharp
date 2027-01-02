using System.Security.Cryptography;
using Moq;
using Moq.Protected;
using XSharp.Graphics;
using XSharp.Enemies.X2;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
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
    [Theory]
    [InlineData(0, 23, 6, 19, "DE8338FB1CD2F8A015A79C591D3C35E0B5C253C948D01326396907A579CD0F09")]
    [InlineData(1, 24, 5, 19, "228A7367D0B61D210A29FFDEFC29AED65C413802367ED301280D87B275AC8561")]
    [InlineData(2, 31, 5, 30, "46E9D9EF945DC0FE4FCAB3E9AE8D75F9026A597B1E3A29CB0A0C577DA012907E")]
    [InlineData(3, 34, 8, 23, "9FFFE920A553B18CD7D0C23DBFB8D08F5F89C2781C7D6C26AD84F0331C9017DD")]
    [InlineData(4, 35, 8, 23, "8CBB7C4FDE9D74EEC6D601AF65436BBC4CAE9E97440AB5494878516978941CF7")]
    [InlineData(6, 25, -9, 45, "1CCA8993B100A87060A7DCE30767E1310C601496AD0FB91756A49AA9989CCB43", 14)]
    [InlineData(7, 27, -3, 37, "3A317C53A3DCF2C05F5F11E4B2344FC1D102D601D3CF32913AFD73289FE186EA", 14)]
    [InlineData(8, 26, 9, 46, "FC7C1FEB6B14252614CE14C67C93DFD682D153F70D746EB5721B66E0BCC780A5", 17)]
    [InlineData(9, 23, 13, 46, "B8EDE5CCAFBC22CA72545602076D9EEAEC3DB373C2A9CC1FAB300CFB0C4F3BDE", 14)]
    [InlineData(10, 22, 17, 45, "288DF16D5DA6F6E8F3F45A23E0C30DABF6D4787DAA4D2810F7FEBEFFDA6EAC65", 16)]
    public void RabbitEffectImagesMatchTheSubmittedPieces(int index, int x, int y, int width, string digest, int height = 8)
    {
        using var stream = GetType().Assembly.GetManifestResourceStream("Objects/X2/RabbitEffects.bin")!;
        using var reader = new BinaryReader(stream);
        _ = NativeObjectArt.ReadColors(reader);
        _ = NativeObjectArt.ReadColors(reader);
        var tiles = reader.ReadBytes(18 * 32);
        var group = NativeObjectArt.ReadGroup(reader, "Original", 11, tiles, Enumerable.Range(0, 16).ToArray());
        Assert.Equal(stream.Length, stream.Position);
        var frame = group.Frames[index];
        Assert.Equal((x, y, width, height), (frame.X, frame.Y, frame.Width, frame.Height));
        Assert.Equal(digest, Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
            frame.Pixels.Select(p => (byte)p).ToArray())));
    }

    [Fact]
    public void CrystalLightAddsToBothTerrainPlanesAndBypassesOtherLayers()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX2(6, 0);
        var game = stage.Game;
        game.StageSize = (1024, 896);
        game.DrawScale = 4;
        using var pass = new SnesPassCapture(game, 1024, 896);
        var additions = new List<(byte, byte)>();
        bool accelerated = true;
        var mock = Mock.Get(game).Protected();
        mock.SetupGet<bool>("SupportsSnesForegroundAddition").Returns(() => accelerated);
        mock.Setup("DrawSnesForegroundAddition", ItExpr.IsAny<ITexture>(), ItExpr.IsAny<byte>(), ItExpr.IsAny<byte>())
            .Callback<ITexture, byte, byte>((_, red, blue) => additions.Add((red, blue)));
        int uploads = 0;
        pass.Read = (_, pixels) => pixels[0] = unchecked((int)0xFF000000);
        pass.Upload = texture =>
        {
            byte[] pixels = Assert.IsType<LevelReaderTests.MemoryTexture>(texture).Bytes;
            var color = Assert.Single(game.AliveEntities.OfType<X2CrystalLight>());
            Assert.Equal((byte)(color.Blue * 8 + (color.Blue >> 2)), pixels[0]);
            Assert.Equal(0, pixels[1]);
            Assert.Equal((byte)(color.Red * 8), pixels[2]);
            Assert.Equal(255, pixels[3]);
            Assert.Equal(0, pixels[7]);
            uploads++;
        };
        for (int tick = 0; tick <= 665; tick++)
        {
            stage.Tick();
            if (tick is not (310 or 417 or 665)) continue;
            accelerated = true;
            additions.Clear();
            uploads = 0;
            Assert.Equal(tick != 310, (bool)pass.Call("RenderStageColor", Color.Black)!);
            Assert.Equal(0, uploads);
            if (tick == 310)
            {
                Assert.Empty(additions);
                continue;
            }
            Assert.Equal(2, additions.Count);
            Assert.All(additions, pair => Assert.Equal(tick == 417 ? (0, 5) : (3, 0), ((int)pair.Item1, (int)pair.Item2)));
            accelerated = false;
            Assert.True((bool)pass.Call("RenderStageColor", Color.Black)!);
            Assert.Equal(2, uploads);
        }
    }

    private static void TickShaft(PackagedStage stage, int n)
    {
        var game = stage.Game;
        stage.Tick(n <= 1420 ? Keys.NONE : Keys.RIGHT | (n is >= 1612 and < 1632 ? Keys.JUMP : Keys.NONE));
        if (n == 1420)
        {
            foreach (var receiver in game.Entities.OfType<IX2LogicClockReceiver>())
                receiver.AlignLogicClock(221);
            game.RNG.UpdateSeed(62622);
        }
    }

    [Theory]
    [InlineData(ArmorParts.None, "e054670f73307cef2e28109fe26e1d8997c996fb4dbc7dddfe1642b1a751e774")]
    [InlineData(ArmorParts.Arms, "acb235fce45efb2a82427505a808f87a6149e4094930766fee62f9af3fb7bd52")]
    [InlineData(ArmorParts.Helmet | ArmorParts.Body | ArmorParts.Arms | ArmorParts.Legs, "5637c50a65f6be746c633f1325bd92cebf9372b1e3509545b62573b4db6f403e")]
    public void RabbitShaftKeepsThePilotHighlightsAcrossImpactAndLanding(ArmorParts parts, string digest)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        Mock.Get(game).Protected().SetupGet<bool>("SupportsSnesColorComposition").Returns(true);
        var raster = X2StageRaster.Attach(game);
        stage.LoadX2(6, 0);
        game.EquipArmor(ArmorLoadout.FromParts(parts, OriginalGame.X2));
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        using var pass = new SnesPassCapture(game, 256, 224, logicalTarget: true);
        raster.Connect(pass);
        using var screen = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        // --shaft displays the preceding visit's submissions.
        // The original repeats a display without advancing the clock at
        // 2236 (full suit) or 2248 (arms). Compare each logic visit once.
        int last = parts == ArmorParts.None ? 2313 : 2312;
        for (int n = 961; n <= last; n++)
        {
            TickShaft(stage, n);
            // $0D58 and $0D98 each spend their first visit on $2F:F653.
            if (parts == ArmorParts.Arms && n is >= 1899 and <= 2009)
            {
                if (n is >= 1942 and <= 1962)
                {
                    var effect = Assert.Single(game.AliveEntities.OfType<RabbitLandingSlot>());
                    Assert.Equal(0x1878, effect.Slot);
                    Assert.Equal(Direction.LEFT, effect.Direction);
                    Assert.Equal(new Vector(1120, 868), effect.PixelOrigin);
                    Assert.Equal(n > 1942, effect.Visible);
                    Assert.Empty(game.AliveEntities.OfType<NativeLandingDust>());
                }
                screen.AppendData(raster.Present());
                if (n == 2009)
                    Assert.Equal("11b6173931b939b0585915759131ce98c098679d9c5c216e81cc8e1735c41cb3",
                        Convert.ToHexStringLower(screen.GetHashAndReset()));
            }
            if (parts == ArmorParts.None && n is 2158 or 2159 or 2184 or 2185)
            {
                Vector origin = n < 2184 ? (1414, 1013) : (1524, 1118);
                var emitter = Assert.Single(game.AliveEntities.OfType<Refleczer>(), e => e.PixelOrigin == origin);
                Assert.Equal(n is 2158 or 2184 ? 8 : 10, emitter.CurrentAnimation.CurrentFrame);
            }
            if (n >= 2203) screen.AppendData(raster.Present());
        }
        Assert.Equal(digest, Convert.ToHexStringLower(screen.GetHashAndReset()));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CrystalLightMatchesBothFullCyclesAcrossReadyAndTheShaft(bool limited)
    {
        using var stage = new PackagedStage(limited, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX2(6, 0);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        var colors = new List<byte>();
        using var debris = new BinaryWriter(new MemoryStream());
        using var shards = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var impact = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var landing = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var mock = Mock.Get(game);
        void Capture(IncrementalHash hash, IEnumerable<Sprite> actors)
        {
            mock.Invocations.Clear();
            foreach (var actor in actors.Where(a => !a.MarkedToRemove).OrderBy(a => a.Priority))
                actor.Render(null!);
            var calls = mock.Invocations.Where(i => i.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
            var indices = new byte[256 * 224];
            X2IndexedActorPlane.Compose(game.Camera.EventScroll.RoundToFloor(), calls, indices);
            hash.AppendData(indices);
        }

        for (int n = 961; n <= 2430; n++)
        {
            TickShaft(stage, n);
            if (n < 1068) continue;
            var light = Assert.Single(game.AliveEntities.OfType<X2CrystalLight>());
            // --shaft actors.csv. Allocate READY, initialize $27 and
            // $33, then write the first colors on three separate visits.
            if (n == 1068)
            {
                Assert.True(game.ReadyHUD.Alive);
                Assert.Equal(game.ReadyHUD.SimulationFrame, game.ReadyHUD.SpawnFrame);
                Assert.False(light.Active);
                continue;
            }
            if (n is 1069 or 1070 or 1420)
            {
                int Timer(string resource) => Assert.Single(game.AliveEntities.OfType<PaletteAnimation>(),
                    a => a.Program == $"animations/palette-{resource}.json").Remaining;
                Assert.Equal(n switch { 1069 => (0, 0), 1070 => (47, 79), _ => (15, 75) },
                    (Timer("13"), Timer("12")));
            }
            if (limited) Assert.Equal(0x1838, light.CameraEventSlotAddress);
            Assert.Equal((n - 1069) % 498, light.Phase);
            if (n >= 1420)
            {
                colors.Add(light.Red);
                colors.Add(0);
                colors.Add(light.Blue);
            }
            // Only the native gameplay module installs the small-effect emitter.
            if (limited && n is >= 2205 and <= 2225)
            {
                var hit = Assert.Single(game.AliveEntities.OfType<RabbitLinkedEffect>());
                Assert.False(hit.Thrust);
                Assert.Equal(0x1878, hit.Slot);
                Assert.Equal(Direction.RIGHT, hit.Direction);
                if (n > 2205) Assert.Equal(Assert.Single(game.AliveEntities.OfType<RabbitRideArmor>()).PixelOrigin, hit.PixelOrigin);
                Assert.Equal(n > 2205, hit.Visible);
                Assert.Equal(6 + System.Math.Min(4, (n - 2205) % 12 / 2), hit.CurrentAnimation.CurrentFrame);
            }
            if (n == 2226 && limited)
                Assert.DoesNotContain(game.AliveEntities.OfType<RabbitLinkedEffect>(), hit => !hit.MarkedToRemove);
            if (n == 2227 && limited)
                Assert.Contains(game.AliveEntities.OfType<X2EnemyDebris>(), piece => piece.NativeSlotAddress == 0x1878);
            if (limited && n is >= 2227 and <= 2314)
            {
                foreach (var piece in game.AliveEntities.OfType<X2EnemyDebris>()
                    .Where(p => !p.MarkedToRemove && p.FragmentSubtype is >= 0x85 and <= 0x88)
                    .OrderBy(p => p.NativeSlotAddress))
                {
                    debris.Write((ushort)n);
                    debris.Write((ushort)piece.NativeSlotAddress);
                    debris.Write((byte)piece.CurrentAnimation.CurrentFrame);
                    debris.Write(piece.Origin.X.RawValue >> 8);
                    debris.Write(piece.Origin.Y.RawValue >> 8);
                    debris.Write(piece.Visible);
                    debris.Write(piece.OriginalState.Counter);
                }
            }
            // The next OAM transfer contains this visit's submissions.
            if (limited && n is >= 2227 and <= 2313)
                Capture(shards, game.AliveEntities.OfType<X2EnemyDebris>());
            if (limited && n is >= 2205 and <= 2226)
                Capture(impact, game.AliveEntities.OfType<RabbitLinkedEffect>());
            if (limited && n is >= 2253 and <= 2274)
                Capture(landing, game.AliveEntities.OfType<RabbitLandingSlot>());
            if (n == 2253 && limited)
            {
                Assert.Equal(0x18B8, Assert.Single(game.AliveEntities.OfType<RabbitLandingSlot>()).Slot);
                Assert.Equal(new ushort[] { 0x1A58, 0x1A78 }, game.AliveEntities.OfType<NativeLandingDust>()
                    .Select(dust => dust.NativeSlotAddress).Order());
            }
        }
        if (limited)
        {
            Assert.Equal("5A4B45A36E40996D6143E4CE6B7F1678BFBFCC755B986E8DCA7C914BC3FC42F7",
                Convert.ToHexString(shards.GetHashAndReset()));
            Assert.Equal("2AAB8A8BF35055D2600712CD04B4B35AA7D526B38F96A7A09D82C7130A7A4204",
                Convert.ToHexString(impact.GetHashAndReset()));
            Assert.Equal("2E9B93AAF25C425CF8A31BA849A82B4ED90360B1D9E2283280323C37B3984ADD",
                Convert.ToHexString(landing.GetHashAndReset()));
            Assert.Equal(924 * 15, debris.BaseStream.Length);
            debris.BaseStream.Position = 0;
            Assert.Equal("1DA730B2C079A59FD58F0D84B6DEF36BB400BE5C1D56BC07599DDE092790CE69",
                Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(debris.BaseStream)));
        }
        Assert.Equal("103D7CD9603DEF2FD87298230EC74ACFD5CAFF67BEE0A01C07D53D25E18EC4A3",
            Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(colors.ToArray())));
    }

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
            if (n is >= 2253 and <= 2273)
            {
                var landing = Assert.Single(game.AliveEntities.OfType<RabbitLandingSlot>());
                Assert.Equal(new Vector(1520, 1302), landing.PixelOrigin);
                Assert.Equal(Direction.RIGHT, landing.Direction);
                Assert.Equal(n > 2253, landing.Visible);
                Assert.Equal(System.Math.Min(4, (n - 2253) / 4), landing.CurrentAnimation.CurrentFrame);
                Assert.Equal((byte)0, landing.ReleasedQueue);
                Assert.Equal(-1, landing.GetSpawnPriority([armor]));
                foreach (var puff in game.AliveEntities.OfType<NativeLandingDust>())
                    Assert.Equal(0, landing.GetSpawnPriority([puff]));
            }
            if (n == 2274)
                Assert.DoesNotContain(game.Entities.OfType<RabbitLandingSlot>(), e => e.Alive && !e.MarkedToRemove);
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
    public void ThrustFollowsTheHullForTwoVisitsAndTheNextLightCannotRestartTheCycle()
    {
        using var stage = new PackagedStage(true, keepFrames: true);
        var armor = EnterRabbit(stage);
        var game = stage.Game;
        var lights = game.Entities.OfType<X2CrystalLight>().ToArray();
        Assert.Equal(4, lights.Length);
        var first = Assert.Single(lights, light => light.Alive);
        int phase = first.Phase;
        var duplicate = Assert.Single(lights, light => light.ProximitySpawnOrigin == new Vector(2712, 880));
        duplicate.Spawn();
        stage.Tick();
        stage.Tick();
        Assert.False(duplicate.Alive);
        Assert.Equal((phase + 2) % 498, first.Phase);
        for (int t = 0; t < 80 && armor.Phase != RabbitRideArmorState.Standing; t++)
            stage.Tick();
        Assert.Equal(RabbitRideArmorState.Standing, armor.Phase);
        for (int t = 0; t < 55; t++)
        {
            stage.Tick(Keys.JUMP);
            // Launch and ten pulses during hover. $01:F139 samples the
            // position only on visits one and two, then clears the slot.
            int age = t < 15 ? t - 1 : (t - 15) % 4;
            var effects = game.AliveEntities.OfType<RabbitLinkedEffect>().Where(e => !e.MarkedToRemove);
            if (age is < 0 or > 2)
            {
                Assert.Empty(effects);
                continue;
            }
            var jet = Assert.Single(effects);
            Assert.True(jet.Thrust);
            Assert.Same(armor, jet.Owner);
            Assert.Equal(0, jet.GetSpawnPriority([armor]));
            Assert.Equal(12, armor.CurrentAnimation.CurrentFrame);
            Assert.Equal(5, jet.CurrentAnimation.CurrentFrame);
            Assert.Equal(age != 0, jet.Visible);
            if (jet.Visible) Assert.Equal(armor.PixelOrigin, jet.PixelOrigin);
        }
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
