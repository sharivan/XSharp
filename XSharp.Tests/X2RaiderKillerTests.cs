using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Entities.Enemies;
using XSharp.Enemies.X2;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Engine.IO;
using XSharp.Graphics.Snes;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void PrepareRaiderKiller(bool bounded = true, bool useBanks = false)
    {
        PrepareX2CameraPool(bounded);
        if (!useBanks)
        {
            PrepareFacingSprite<RaiderKiller>(RaiderKiller.SheetName, "Original", 44);
            PrepareFacingSprite<RaiderProjectile>(RaiderKiller.ShotSheet, "Original", 44);
            PrepareFacingSprite<TargetingScanner>(TargetingScanner.SheetName, "Original", 20);
        }
        var piece = typeof(ScannerPiece);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[piece.AssemblyQualifiedName!] =
            new PrecacheAction(piece) { Called = true };
        PrepareEnemyExplosion();
    }

    [Theory]
    [InlineData(0x33, 5824, 1460)]
    [InlineData(0x3D, 4240, 1608)]
    public void RaiderKillerAndScannerUseTheRealStageEvents(ushort id, int x, int y)
    {
        PrepareRaiderKiller();
        var package = X2EncounterTerrain("05", new Box(x - 16, y - 16, 32, 32));
        var row = package.Entries["events/native.json"].EnumerateArray().Single(e =>
            e.GetProperty("type").GetInt32() == 3 && e.GetProperty("id").GetUInt16() == id);
        Vector anchor = (row.GetProperty("x").GetInt32(), row.GetProperty("y").GetInt32());
        Assert.Equal(new Vector(x, y), anchor);
        Target().Origin = anchor - (48, 0);
        engine.Camera.SetOrigin(anchor, false);
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, id, engine,
            row.GetProperty("subtype").GetUInt16(), anchor, out var placed));
        var actor = Assert.IsAssignableFrom<Sprite>(placed);
        Assert.Equal(anchor, actor.Origin);
        Assert.True(actor.SpawnOnNear);
    }

    [Theory]
    [InlineData("RaiderKiller", 5, 192, 44, 0, "CB1BC98F3B8E41796DBCD42A4857082C70FE7D831022471804FBD5C600C9BA02")]
    [InlineData("RaiderKiller", 5, 192, 44, 1, "C3CD2F57862F8A4301BF63D24921A40D5DCB7B8660009AE182DC2A09F08C210D")]
    [InlineData("RaiderKiller", 5, 192, 44, 2, "A20AED166FB3D571CFFC4B47195EE1A04223F8AB9CB9D0709FD5C612F8977E39")]
    [InlineData("RaiderKiller", 5, 192, 44, 3, "99111E9AAADF40D5D7104FE40F5F878D18D4DC0A7804979C079EF874772BCB94")]
    [InlineData("RaiderKiller", 5, 192, 44, 4, "17B8F5A2A9AE5E8D562FC4A8971353FF619B103BB750C4EFE159775B422C9D9C")]
    [InlineData("TargetingScanner", 1, 46, 20, 0, "CBE8CF2D1B88F39043FDD099C2048B78223EE36FF87111BBBDCC9C3F7AEE035A")]
    public void RaiderKillerDecodesEveryObjectPivotAndPixel(string name, int palettes, int tiles,
        int count, int lane, string expected)
    {
        using var stream = GetType().Assembly.GetManifestResourceStream($"Objects/X2/{name}.bin");
        Assert.NotNull(stream);
        using var reader = new BinaryReader(stream);
        var colors = Enumerable.Range(0, palettes).Select(_ => NativeObjectArt.ReadColors(reader)).ToArray();
        var group = NativeObjectArt.ReadGroup(reader, "Original", count, reader.ReadBytes(tiles * 32), colors[lane], 96);
        Assert.Equal(stream.Length, stream.Position);
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (var frame in group.Frames)
        {
            int[] geometry = [frame.X, frame.Y, frame.Width, frame.Height];
            hash.AppendData(MemoryMarshal.AsBytes(geometry.AsSpan()));
            hash.AppendData(MemoryMarshal.AsBytes(frame.Pixels.AsSpan()));
        }
        Assert.Equal(expected, Convert.ToHexString(hash.GetHashAndReset()));
    }

    private static readonly Box RaiderRoom = new(5632, 1296, 256, 224);
    private static readonly Box RaiderApproach = new(4096, 1024, 3072, 1024);

    private T EnterCentipedeEvent<T>(ushort id, Vector pos, Vector camera, Vector player, byte scans,
        bool useBanks = false) where T : Sprite
    {
        PrepareRaiderKiller(useBanks: useBanks);
        X2EncounterTerrain("05", id == 0x33 ? RaiderRoom : new Box(4160, 1504, 176, 192));
        Set("cameraConstraints", new List<Vector>());
        engine.CameraConstraintsBox = RaiderApproach;
        engine.StageSize = (256, 224);
        engine.Camera.SetOrigin(camera, false);
        Target().Origin = player;
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, id, engine, 0, pos, out var placed));
        var body = Assert.IsType<T>(placed);
        body.CreateResources();
        engine.CompleteGameplaySpawns();
        var dispatcher = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        dispatcher.CompletedScans = scans;
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.True(body.Spawning);
        engine.CompleteGameplaySpawns();
        return body;
    }

    private void VisitCentipedeEvent(Sprite body, int visits = 1)
    {
        for (int i = 0; i < visits; i++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            if (body is TargetingScanner)
                foreach (var piece in engine.Entities.OfType<ScannerPiece>().Where(p => p.Alive && !p.MarkedToRemove).ToArray())
                {
                    piece.PreThink();
                    piece.DoFrame();
                    piece.PostThink();
                }
            body.PreThink();
            body.DoFrame();
            body.PostThink();
            engine.CompleteGameplaySpawns();
        }
    }

    private RaiderKiller RaiderAtGate(byte scans, bool useBanks = false)
    {
        var actor = EnterCentipedeEvent<RaiderKiller>(0x33, (5824, 1460), (5759, 1424), (5698, 1471), scans, useBanks);
        Assert.False(actor.Visible);
        VisitCentipedeEvent(actor);
        Assert.Equal(RaiderRoom, engine.CameraConstraintsBox);
        Assert.True(engine.Player.InputLocked);
        engine.Camera.SetOrigin(5759, 1424, false);
        VisitCentipedeEvent(actor);
        Assert.Equal(RaiderPhase.Camera, actor.Phase);
        engine.Camera.SetOrigin(5760, 1424, false);
        VisitCentipedeEvent(actor, 30);
        Assert.Equal(RaiderPhase.Delay, actor.Phase);
        VisitCentipedeEvent(actor);
        Assert.Equal(RaiderPhase.Window, actor.Phase);
        Assert.Equal(32, actor.Health.Floor());
        VisitCentipedeEvent(actor, 2);
        Assert.True(actor.Visible);
        Assert.Equal(0, actor.CurrentAnimation.CurrentFrame);
        for (int i = 0; i < 150 && actor.Phase != RaiderPhase.Scan; i++)
            VisitCentipedeEvent(actor);
        Assert.Equal(RaiderPhase.Scan, actor.Phase);
        return actor;
    }

    [Fact]
    public void RaiderKillerOpensOnlyTheObjectWindowAndAttenuatesAfterFortySteps()
    {
        var actor = EnterCentipedeEvent<RaiderKiller>(0x33, (5824, 1460), (5759, 1424), (5698, 1471), 0);
        Set("customLevel", new JsonLevelLoader(PalettePackage("X2", 5)));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)5);
        var clock = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        VisitCentipedeEvent(actor);
        engine.Camera.SetOrigin(5760, 1424, false);
        VisitCentipedeEvent(actor, 31);
        Assert.False(engine.ConfigureCentipedeAlarm());
        VisitCentipedeEvent(actor);
        Assert.Equal((byte?)4, actor.OriginalObjectPalette);
        var frame = Get<SnesWindowColorFrame>("snesColor");
        int steps = 0;
        for (int i = 0; i < 146; i++)
        {
            Assert.True(engine.ConfigureCentipedeAlarm());
            int radius = System.Math.Min(40, steps);
            const int black = unchecked((int)0xFF000000);
            int[] row = Enumerable.Repeat(black, 256).ToArray();
            frame.Apply(row, 256, 1, SnesColorLayer.ObjectLow);
            for (int x = 0; x < 256; x++)
                Assert.Equal(x <= 136 || System.Math.Abs(x - 184) <= radius ? black : 0, row[x]);
            if (steps == 0)
            {
                Array.Fill(row, black);
                frame.Apply(row, 256, 1, SnesColorLayer.ObjectHigh);
                Assert.Equal(black | 0x00FFFF, row[184]);
                Assert.Equal(0, row[185]);
            }
            if (steps == 40) Assert.Equal((0, 0, 31), ((int)frame.Red, (int)frame.Green, (int)frame.Blue));
            if (steps == 42) Assert.Equal((0, 30, 30), ((int)frame.Red, (int)frame.Green, (int)frame.Blue));
            if (actor.Phase == RaiderPhase.Scan) break;
            VisitCentipedeEvent(actor);
            steps += clock.CurrentLogicCounter & 1;
        }
        Assert.Equal(72, steps);
        Assert.Equal(0, frame.Red | frame.Green | frame.Blue);
        VisitCentipedeEvent(actor, 2);
        Assert.False(engine.ConfigureCentipedeAlarm());
    }

    [Theory]
    [InlineData((int)RaiderAction.Select, -38, 28, -37, 31)]
    [InlineData((int)RaiderAction.Rise, -29, 19, -35, 45)]
    [InlineData((int)RaiderAction.Hover, -30, 28, -27, 25)]
    [InlineData((int)RaiderAction.Descend, -37, 33, -29, 23)]
    public void RaiderKillerUsesTheSameDescriptorForBodyAndPellet(int action, int left, int right, int top, int bottom)
    {
        var actor = RaiderAtGate(0);
        VisitCentipedeEvent(actor, 2);
        typeof(RaiderKiller).GetProperty(nameof(RaiderKiller.Action),
            BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(actor, (RaiderAction)action);
        var shot = X2ContactBullet(actor, 0, 0);
        foreach (int facing in new[] { 1, -1 })
        {
            actor.Direction = facing == 1 ? Direction.LEFT : Direction.RIGHT;
            foreach (int x in new[] { left, right })
            foreach (int y in new[] { top, bottom })
            {
                shot.Origin = actor.PixelOrigin + (facing * x, y);
                Assert.True(shot.CanHit(actor));
                shot.Origin += (facing * System.Math.Sign(x), 0);
                Assert.False(shot.CanHit(actor));
                shot.Origin = actor.PixelOrigin + (facing * x, y + System.Math.Sign(y));
                Assert.False(shot.CanHit(actor));
            }
        }
    }

    [Fact]
    public void RaiderKillerConsumesOneShotPerVisitEvenOnLastResistantTick()
    {
        var actor = RaiderAtGate(0);
        VisitCentipedeEvent(actor, 2);
        engine.RNG.UpdateSeed(12);
        actor.Direction = Direction.LEFT;
        var first = X2ContactBullet(actor, -38, -37);
        var next = X2ContactBullet(actor, 0, 0);
        VisitCentipedeEvent(actor);
        Assert.Equal((31, 29, 1, 0), (actor.Health.Floor(), actor.HitTicks, first.Hits, next.Hits));
        first.Damage = 0;
        VisitCentipedeEvent(actor, 29);
        Assert.Equal((31, 0, 29, 0), (actor.Health.Floor(), actor.HitTicks, next.Hits, next.LastDamage));
        VisitCentipedeEvent(actor);
        Assert.Equal((30, 29, 30, 1), (actor.Health.Floor(), actor.HitTicks, next.Hits, next.LastDamage));
    }

    [Fact]
    public void RaiderKillerAppearsWithoutScansFiresFromTheActivePoseAndReleasesTheExit()
    {
        var actor = RaiderAtGate(0);
        VisitCentipedeEvent(actor, 2);
        Assert.Equal(RaiderPhase.Fight, actor.Phase);
        Assert.False(engine.Player.InputLocked);
        Assert.True(actor.AcceptShots);
        Assert.Equal(4, actor.ContactDamage.Floor());
        Assert.Empty(engine.Entities.OfType<TargetingScanner>());
        engine.RNG.UpdateSeed(12);
        VisitCentipedeEvent(actor);
        Assert.Equal(RaiderAction.Volley, actor.Action);
        VisitCentipedeEvent(actor, 33);
        Assert.Empty(engine.Entities.OfType<RaiderProjectile>());
        VisitCentipedeEvent(actor);
        var shot = Assert.Single(engine.Entities.OfType<RaiderProjectile>());
        Assert.Equal(1, shot.Pattern);
        Assert.Equal(15, actor.Pose);
        Assert.Equal(new Vector(5777, 1474), shot.Origin);
        VisitCentipedeEvent(shot, 11);
        Assert.Equal(new Vector(5777, 1474), shot.Origin);
        VisitCentipedeEvent(shot);
        Assert.Equal(new Vector(5773.25, 1474), shot.Origin);
        actor.Break();
        Assert.Equal(RaiderPhase.Defeat, actor.Phase);
        VisitCentipedeEvent(actor, 240);
        Assert.False(actor.MarkedToRemove);
        Assert.Equal(RaiderRoom, engine.CameraConstraintsBox);
        VisitCentipedeEvent(actor);
        Assert.True(actor.MarkedToRemove);
        Assert.Equal(new Box(5632, 1024, 1536, 1024), engine.CameraConstraintsBox);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RaiderKillerWaitsOnlyForAdmittedScannersAndRestoresOnAbandonment(bool full)
    {
        var actor = RaiderAtGate(1);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        var pool = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        if (full)
            for (int i = 0; i < 14; i++) Assert.True(pool.AllocateLinkedEnemy(new Scriver { Index = 600 + i }, out _));
        VisitCentipedeEvent(actor);
        Assert.Equal(RaiderPhase.Wait, actor.Phase);
        if (full) Assert.Empty(engine.Entities.OfType<TargetingScanner>());
        else
        {
            var scan = Assert.Single(engine.Entities.OfType<TargetingScanner>());
            VisitCentipedeEvent(scan, 184);
            Assert.Equal(2, cues.Count(c => c is { Command: 0x75, Context: "Song-13" }));
            Assert.False(scan.Acknowledged);
            Assert.Equal(1, pool.CompletedScans);
            VisitCentipedeEvent(actor);
            Assert.Equal(RaiderPhase.Wait, actor.Phase);
            VisitCentipedeEvent(scan);
            Assert.True(scan.Acknowledged);
        }
        VisitCentipedeEvent(actor);
        Assert.Equal(RaiderPhase.Brighten, actor.Phase);
        for (int i = 0; i < 132 && actor.Phase != RaiderPhase.Release; i++) VisitCentipedeEvent(actor);
        Assert.Equal(1, actor.CompletedPasses);
        Assert.Contains(cues, c => c is { Command: 0x79, Context: "Song-13" });
        Assert.True(engine.Player.InputLocked);
        actor.Kill();
        Assert.False(engine.Player.InputLocked);
        Assert.Equal(RaiderApproach, engine.CameraConstraintsBox);
    }

    [Theory]
    [InlineData(0, 29, 47)]
    [InlineData(1, 33, 51)]
    [InlineData(2, 37, 55)]
    public void ScannerSignalsBothPoseTenEdgesAndStopsOnRelease(int level, int first, int second)
    {
        var scan = EnterCentipedeEvent<TargetingScanner>(0x3D, (4240, 1608), (4240, 1608), (4240, 1608), 0);
        typeof(TargetingScanner).GetProperty(nameof(TargetingScanner.SearchLevel),
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.SetValue(scan, level);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        for (int i = 0; i < 110 && scan.Phase != ScannerPhase.Hold; i++) VisitCentipedeEvent(scan);
        Assert.Equal(ScannerPhase.Hold, scan.Phase);
        Assert.Empty(cues);
        var start = engine.FrameCounter;
        for (int tick = 1; tick <= 94; tick++)
        {
            VisitCentipedeEvent(scan);
            if (tick == first || tick == second)
                Assert.Equal(10, scan.CurrentAnimation.CurrentFrame);
        }
        Assert.False(engine.Player.IsCaptured);
        Assert.Equal(new long[] { first, second }, cues.Select(c => c.Frame - start));
        Assert.All(cues, cue => Assert.True(cue is { Game: OriginalGame.X2, Command: 0x75, Context: "Song-13" }));
    }

    [Fact]
    public void ScannerThatMissesDoesNotRequestLockPulses()
    {
        var scan = EnterCentipedeEvent<TargetingScanner>(0x3D, (4240, 1608), (4240, 1608), (4184, 1608), 0);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        VisitCentipedeEvent(scan, 74);
        Assert.Equal(ScannerPhase.Sample, scan.Phase);
        engine.Player.Origin = (4464, 1608);
        VisitCentipedeEvent(scan, 10);
        Assert.Equal(ScannerPhase.Depart, scan.Phase);
        Assert.False(engine.Player.IsCaptured);
        Assert.Empty(cues);
    }

    [Fact]
    public void RaiderKillerScannerHoldsWithoutDamageIncrementsOnlyAtExpiryThenHandsOff()
    {
        var scan = EnterCentipedeEvent<TargetingScanner>(0x3D, (4240, 1608), (4240, 1608), (4183, 1608), 3);
        var pool = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        VisitCentipedeEvent(scan);
        Assert.Equal(ScannerPhase.Approach, scan.Phase);
        engine.Player.Origin = (4184, 1608);
        VisitCentipedeEvent(scan);
        Assert.Equal(ScannerPhase.Initialize, scan.Phase);
        Assert.Equal(3, pool.CompletedScans);
        engine.Player.Origin = (4240, 1608);
        VisitCentipedeEvent(scan, 27);
        Assert.Equal(8, engine.Entities.OfType<ScannerPiece>().Count(p => p.Alive && !p.MarkedToRemove));
        VisitCentipedeEvent(scan, 26);
        Assert.DoesNotContain(engine.Entities.OfType<ScannerPiece>(), p => p.Alive && !p.MarkedToRemove);
        VisitCentipedeEvent(scan, 20);
        Assert.Equal(ScannerPhase.Sample, scan.Phase);
        Assert.Equal(0, pool.CompletedScans);
        VisitCentipedeEvent(scan, 2);
        Assert.Same(scan, engine.Player.CaptureOwner);
        VisitCentipedeEvent(scan, 76);
        Assert.Equal(ScannerPhase.Hold, scan.Phase);
        Assert.Equal(0, pool.CompletedScans);
        VisitCentipedeEvent(scan);
        Assert.Equal(1, pool.CompletedScans);
        Assert.Equal(32, engine.Player.Health.Floor());
        VisitCentipedeEvent(scan, 16);
        Assert.False(engine.Player.IsCaptured);
        VisitCentipedeEvent(scan, 19);
        var next = Assert.Single(engine.Entities.OfType<TargetingScanner>(), t => t != scan);
        Assert.Equal(1, next.Station);
        Assert.Equal(0, next.SearchLevel);
        Assert.Equal(new Vector(4560, 1608), next.PixelOrigin);
        Assert.Equal(1, pool.CompletedScans);
    }

    [Theory]
    [InlineData(0, 6, 0, 10, 0)]
    [InlineData(1, 6, 0, 10, 0)]
    [InlineData(2, 3, 6, 7, 0)]
    [InlineData(3, 3, 4, 5, 4)]
    public void RaiderKillerUsesTheFourSelectionRows(int scans, int volley, int jumps, int hover, int specials)
    {
        var results = Enumerable.Range(0, 16).Select(i => RaiderKiller.Choose(scans, i)).ToArray();
        Assert.Equal(volley, results.Count(x => x == RaiderAction.Volley));
        Assert.Equal(jumps, results.Count(x => x == RaiderAction.Jump));
        Assert.Equal(hover, results.Count(x => x == RaiderAction.JumpShot));
        Assert.Equal(specials, results.Count(x => x == RaiderAction.Special));
    }

    [Fact]
    public void RaiderKillerWaveUsesBothBackgroundPagesAndTheLivePaletteIndices()
    {
        using var stream = GetType().Assembly.GetManifestResourceStream("Objects/X2/RaiderWave.bin");
        Assert.NotNull(stream);
        var pages = RaiderProjectile.DecodeWave(stream);
        Assert.Equal(2, pages.Length);
        Assert.Equal("AAFD43C02F4B1AA4EDBD28FE0E67BCD72A198B3063520CAA317251717F0D395C",
            Convert.ToHexString(SHA256.HashData(pages[0])));
        Assert.Equal("DF931BB0107F623402BA780F5885527DACC197AB02CBD842EADA1BFE9619E416",
            Convert.ToHexString(SHA256.HashData(pages[1])));
        for (int y = 0; y < 64; y++)
        for (int x = 0; x < 40; x++)
            Assert.Equal(pages[0][40 * y + x], pages[1][40 * y + 39 - x]);
    }

    [Theory]
    [InlineData(0, 5, 2, 0)]
    [InlineData(5, 5, 2, 2)]
    [InlineData(5, 5, 3, 3)]
    [InlineData(5, 4, 2, 0)]
    [InlineData(5, 5, 4, 0)]
    public void RaiderKillerOnlyRestoresValidCaptureCountsInTheMatchingStage(
        ushort stage, byte importedStage, byte scans, byte expected)
    {
        PrepareRaiderKiller();
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, stage);
        var pool = X2EnemyFactories.EnsureDispatcher(engine);
        engine.CompleteGameplaySpawns();
        var ram = new byte[8192];
        ram[0x1FAD] = importedStage;
        ram[0x1F59] = scans;
        pool.ImportInitialEnemyPool(ram);
        Assert.Equal(expected, pool.CompletedScans);
        pool.CompletedScans = 3;
        pool.NotifySpawn();
        Assert.Equal(0, pool.CompletedScans);
    }

    [Fact]
    public void RaiderKillerScannerEscapeWidensTheSuccessorWithoutAddingACapture()
    {
        var scan = EnterCentipedeEvent<TargetingScanner>(0x3D, (4240, 1608), (4240, 1608), (4184, 1608), 1);
        VisitCentipedeEvent(scan, 74);
        engine.Player.Origin = (4464, 1608);
        VisitCentipedeEvent(scan, 2);
        Assert.Equal(ScannerPhase.Escape, scan.Phase);
        VisitCentipedeEvent(scan, 9);
        var next = Assert.Single(engine.Entities.OfType<TargetingScanner>(), t => t != scan);
        Assert.Equal(1, next.Station);
        Assert.Equal(1, next.SearchLevel);
        Assert.Equal(0, Assert.Single(engine.Entities.OfType<X2ActorDispatcher>()).CompletedScans);
    }

    [Fact]
    public void RaiderKillerHoverPausesBothAxesAndRequestsAllThreeSplitChildren()
    {
        var actor = RaiderAtGate(0);
        PrepareX2HurtSound();
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        engine.RNG.UpdateSeed(1);
        VisitCentipedeEvent(actor, 3);
        Assert.Equal(RaiderAction.JumpShot, actor.Action);
        VisitCentipedeEvent(actor, 24);
        Assert.Equal(RaiderAction.Rise, actor.Action);
        Assert.Equal(new Vector(-1.75, -6), actor.Velocity);
        VisitCentipedeEvent(actor, 33);
        Assert.Equal(RaiderAction.Hover, actor.Action);
        var apex = actor.Origin;
        VisitCentipedeEvent(actor, 7);
        var emitter = Assert.Single(engine.Entities.OfType<RaiderProjectile>());
        Assert.Equal(2, emitter.Pattern);
        Assert.Contains(cues, c => c is { Command: 0x76, Context: "Song-13" });
        Assert.Equal(apex, actor.Origin);
        VisitCentipedeEvent(emitter, 12);
        Assert.Equal(new[] { 2, 3, 4, 5 }, engine.Entities.OfType<RaiderProjectile>().Select(p => p.Pattern).ToArray());
        VisitCentipedeEvent(actor, 17);
        Assert.Equal(RaiderAction.Descend, actor.Action);
        Assert.Equal(apex, actor.Origin);
        for (int i = 0; i < 40 && actor.Action == RaiderAction.Descend; i++) VisitCentipedeEvent(actor);
        Assert.Equal(RaiderAction.Recover, actor.Action);
        Assert.Equal(28, engine.Player.Health.Floor());
        Assert.Equal(1460, actor.Origin.Y.Floor());
    }

    [Fact]
    public void RaiderKillerLinkedShotChargesAcceleratesAndRetiresAtTheTransformedEdge()
    {
        var actor = RaiderAtGate(0);
        VisitCentipedeEvent(actor, 2);
        Assert.Single(engine.Entities.OfType<X2ActorDispatcher>()).CompletedScans = 3;
        engine.RNG.UpdateSeed(1);
        VisitCentipedeEvent(actor);
        Assert.Equal(RaiderAction.Special, actor.Action);
        VisitCentipedeEvent(actor, 47);
        var shot = Assert.Single(engine.Entities.OfType<RaiderProjectile>());
        Assert.Equal(6, shot.Pattern);
        Assert.Equal(new Vector(5796, 1452), shot.Origin);
        VisitCentipedeEvent(shot, 61);
        Assert.Equal(new Vector(5796, 1452), shot.Origin);
        VisitCentipedeEvent(shot);
        Assert.Equal(new Vector(5794.9375, 1452), shot.Origin);
        Assert.Equal(2, shot.ContactDamage.Floor());
        for (int i = 0; i < 60 && !shot.MarkedToRemove; i++) VisitCentipedeEvent(shot);
        Assert.True(shot.MarkedToRemove);
        Assert.True(shot.Origin.X.Floor() - 5632 <= 28);
    }
}
