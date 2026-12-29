using Moq;
using Moq.Protected;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(96, 0)]
    [InlineData(-96, 0)]
    [InlineData(0, 64)]
    [InlineData(0, -64)]
    public void SlidameWaitsAtTheExcludedEdgeOfItsProximityWindow(int dx, int dy)
    {
        var body = SpawnSlidame(0);
        var player = Target();
        Vector start = body.Origin;
        player.Origin = start + (dx, dy);

        TickSlidame(body);
        TickSlidame(body);
        Assert.Equal(start, body.Origin);
        Assert.Equal("Idle", body.CurrentAnimationName);

        player.Origin = start + (dx - System.Math.Sign(dx), dy - System.Math.Sign(dy));
        TickSlidame(body);
        Assert.Equal(start, body.Origin);
        TickSlidame(body);
        Assert.Equal(start + (0, -FixedSingle.FromSubpixels(0x02A0)), body.Origin);
    }

    [Theory]
    [InlineData(0, 422, 105)]
    [InlineData(1, 294, 154)]
    [InlineData(2, 238, 175)]
    [InlineData(3, 238, 175)]
    [InlineData(4, 142, 212)]
    [InlineData(5, 422, 105)]
    [InlineData(0x103, 422, 105)]
    public void SlidameReachesItsLayoutAnchorOnTheOriginalMovementUpdate(int source, int targetY, int updates)
    {
        var body = SpawnSlidame((ushort) source);
        var player = Target();
        player.Origin = body.Origin + (95, 63);
        var cues = new List<int>();
        engine.NativeSoundRequested += cue => cues.Add(cue.Command);

        TickSlidame(body);
        Assert.Equal(new Vector(100, 700), body.Origin);
        player.Origin = (0, 0);

        FixedSingle step = FixedSingle.FromSubpixels(0x02A0);
        for (int i = 1; i < updates; i++)
        {
            TickSlidame(body);
            Assert.Equal(new Vector(100, 700 - step * i), body.Origin);
            Assert.Equal(new Vector(0, -step), body.Velocity);
        }

        TickSlidame(body);
        Assert.Equal(new Vector(100, targetY), body.Origin);
        for (int frame = 0; frame < 3; frame++)
        {
            Assert.Equal(new Vector(0, -step), body.Velocity);
            TickSlidame(body);
            Assert.Equal(new Vector(100, targetY), body.Origin);
        }
        Assert.Empty(cues);
    }

    [Theory]
    [InlineData(0, 0x71, "Song-19", false)]
    [InlineData(0, 0x71, "Song-19", true)]
    [InlineData(9, 0x72, "Song-29", false)]
    public void SlidameSidesFollowTerrainAndQueueTheFieldCues(ushort stage, byte command, string context, bool originalMaps)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, stage);
        Floor();
        if (originalMaps)
            SetSlidamePackage();
        var body = SpawnSlidame(0, new Vector(256, 688));
        var player = Target();
        player.Origin = (183, 688);
        engine.World.ForegroundLayout.AddMap((160, 400), CollisionData.SOLID);
        engine.World.ForegroundLayout.AddMap((336, 400), CollisionData.SOLID);
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;

        for (int tick = 51; tick <= 365; tick++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long) tick);
            AdvanceSlidameEncounter(body);
            // The reference encounter started at x=6528, this fixture at x=256.
            var devices = engine.Entities.OfType<Sprite>()
                .Where(entity => entity.Alive && entity.GetType().Name == "SlidameSideDevice")
                .OrderBy(entity => (double) entity.Origin.X).ToArray();
            if (tick == 156)
                Assert.Equal(new Vector[] { (240, 415), (270, 415) }, devices.Select(d => d.Origin));
            if (tick == 190 || tick == 230)
                Assert.Equal(new Vector[] { (174, 415), (336, 415) }, devices.Select(d => d.Origin));
            if (tick == 364)
                Assert.Equal(new Vector[] { (240.5, 415), (269.5, 415) }, devices.Select(d => d.Origin));
        }

        var movement = requests.Where(r => r.Command == command).ToArray();
        Assert.Equal(16, movement.Length);
        Assert.All(movement, request => Assert.Equal(context, request.Context));
        Assert.Equal(Enumerable.Range(0, 8).SelectMany(i => Enumerable.Repeat(240L + 16L * i, 2)),
            movement.Select(request => request.Frame));
        var closure = requests.Where(r => r.Command == 0x5D).ToArray();
        Assert.Equal(Enumerable.Range(358, 8).Select(tick => (long) tick), closure.Select(request => request.Frame));
        Assert.All(closure, request => Assert.Equal("Common", request.Context));
        Assert.Equal(new Vector(256, 410), body.Origin);
        Assert.Equal(Vector.NULL_VECTOR, body.RequestedPhysicsOrigin - body.Origin);

        // The prototype's templates remain untouched. Only a revision-pinned
        // imported package uses the Slidame rows, at the field positions.
        var layout = engine.World.ForegroundLayout;
        string changes = layout.CaptureMapChanges();
        if (!originalMaps)
        {
            Assert.Equal("[]", changes);
            return;
        }

        using var cells = JsonDocument.Parse(changes);
        Assert.Equal(244, cells.RootElement.GetArrayLength());
        string canonical = string.Join("\n", cells.RootElement.EnumerateArray()
            .Select(cell => $"{cell.GetProperty("Row").GetInt32()},{cell.GetProperty("Col").GetInt32()},{cell.GetProperty("Map").GetInt32()}"));
        Assert.Equal("72825CAC007E86760CDB269582487A35FBABF90A8E40ECCE0F988294E3B991A4",
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(canonical))));
        layout.RestoreMapChanges(changes);
        Assert.Equal(changes, layout.CaptureMapChanges());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SlidameFieldContactHonorsNoClipInImportedLevels(bool noClip)
    {
        var body = PrepareSlidameContactEncounter(out var player);
        var field = Assert.Single(engine.Entities.OfType<SlidameField>(), field => field.FieldType == 1 && field.StartOffset < 0);
        player.NoClip = noClip;
        player.Origin = field.Origin + (12, 0);
        Vector before = player.Origin;
        AdvanceSlidameEncounter(body);
        Assert.Equal(before + (noClip ? 0 : 4, 0), player.Origin);
        Assert.Equal(32, (int) player.Health);
    }

    [Theory]
    [InlineData(ArmorParts.None, 10)]
    [InlineData(ArmorParts.Body, 12)]
    public void SlidamePairedFieldContactAppliesTheNativeCrushDamageThroughInvulnerability(ArmorParts parts, int hp)
    {
        var body = PrepareSlidameContactEncounter(out var player);
        var manager = new LevelTestGameManager(new LevelDefinition("slidame-contact", () => new MemoryStream()));
        manager.Context.Armor = parts;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        var middle = engine.Entities.OfType<SlidameField>().Where(field => field.FieldType == 1).ToArray();
        Assert.Equal(2, middle.Length);
        var left = middle.Single(field => field.StartOffset < 0);
        var right = middle.Single(field => field.StartOffset > 0);
        for (int i = 232; i <= 358 && right.PixelOrigin.X - left.PixelOrigin.X > 28; i++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long) i);
            AdvanceSlidameEncounter(body);
        }
        Assert.Equal(28, (int) (right.PixelOrigin.X - left.PixelOrigin.X));
        player.MakeInvincible();
        player.Health = 60;
        player.Origin = (left.Origin.X.Floor() + 14, 551);
        Vector before = player.Origin;
        AdvanceSlidameEncounter(body);
        Assert.Equal(before + (-1, 0), player.Origin);
        Assert.Equal(hp, (int) player.Health);
    }

    // $01:AD88 requests row two after the small allocations but before
    // the first admitted fragment runs. The item pool is independent.
    [Theory]
    [InlineData(187, 38, false, 0, 5, 18205)]
    [InlineData(188, 38, false, 1, 5, 18206)]
    [InlineData(229, 38, false, 1, 5, 14259)]
    [InlineData(230, 38, false, 2, 5, 14260)]
    [InlineData(188, 0, false, 1, 0, 702)]
    [InlineData(188, 1, false, 1, 0, 702)]
    [InlineData(188, 2, false, 1, 1, 6880)]
    [InlineData(188, 6, false, 1, 5, 18206)]
    [InlineData(188, 38, true, 0, 5, 18206)]
    public void SlidameRollsHealthBeforeFragmentMotion(int seed, int free, bool full,
        int size, int fragments, int finalSeed)
    {
        engine.UseOriginalObjectSlots = true;
        Floor();
        SetSlidamePackage();
        Set("customLevel", new JsonLevelLoader(engine.CurrentLevelPackage));
        PrepareBusterSheet();
        foreach (var type in new[] { typeof(SmallHealthRecover), typeof(BigHealthRecover) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new PrecacheAction(type) { Called = true };
        var body = SpawnSlidame(0, (256, 688));
        var player = Target();
        player.Origin = (183, 688);
        engine.Camera.LeftTop = (128, 512);
        PrepareSlidameDestruction();
        var small = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        // The two live attachments reserve the first two records on entry.
        for (int i = free + 2; i < 40; i++)
            Assert.True(small.TryAllocateAt(10000 + i, i, out _));
        if (full)
        {
            var items = SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16).Pool;
            for (int i = 0; i < 16; i++)
                Assert.True(items.TryAllocateAt(20000 + i, i, out _));
        }

        for (int tick = 51; tick <= 73; tick++)
        {
            SetSlidameFrame(tick);
            AdvanceSlidameEncounter(body);
        }
        Assert.Equal(630, body.PixelOrigin.Y.Floor());
        Assert.Equal(free, small.FreeCount);
        engine.RNG.UpdateSeed((ushort)seed);
        player.Hurt(body, 1);
        AdvanceSlidameEncounter(body);
        Assert.Equal(fragments, engine.Entities.OfType<X2EnemyDebris>().Count());
        Assert.Equal(free == 0 ? 0 : 1, engine.Entities.OfType<X2EnemyExplosion>().Count());
        Assert.Equal(finalSeed, engine.RNG.Value);
        var drops = engine.Entities.OfType<Item>();
        if (size == 0)
            Assert.Empty(drops);
        else
        {
            var drop = Assert.Single(drops);
            Assert.IsType(size == 1 ? typeof(SmallHealthRecover) : typeof(BigHealthRecover), drop);
            Assert.Equal(new Vector(256, 630), drop.PixelOrigin);
        }
        body.Break();
        Assert.Equal(finalSeed, engine.RNG.Value);
    }

    [Fact]
    public void SlidameHitDuringRiseSpawnsFiveNativeFragmentsAndKeepsAHiddenBody()
    {
        Floor();
        var body = SpawnSlidame(0, (256, 688));
        var player = Target();
        player.Origin = (183, 688);
        PrepareSlidameDestruction();
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;

        for (int tick = 51; tick <= 73; tick++)
        {
            SetSlidameFrame(tick);
            AdvanceSlidameEncounter(body);
        }

        engine.RNG.UpdateSeed(27942);
        player.Hurt(body, 1);
        AdvanceSlidameEncounter(body);
        Assert.True(body.Alive && !body.Visible && !body.MarkedToRemove);
        Assert.Equal(FixedSingle.ZERO, body.Health);
        Assert.Equal((byte) 0x23, Assert.Single(requests).Command);
        Assert.Empty(engine.Entities.OfType<SlidameSideDevice>());
        AssertSlidameFragments(
            [6, 6, 6, 7, 7],
            [(-256, 1408), (256, 1408), (512, 512), (512, 512), (-512, 1408)],
            [new(256, 630), new(256, 630), new(256, 630), new(256, 630), new(256, 630)]);
        Assert.Equal(25877, engine.RNG.Value);
        body.Break();
        Assert.Single(requests);
    }

    [Fact]
    public void SlidameHitWhileFieldsMoveRemovesTrailsInGenerationOrderBeforeBothSideExplosions()
    {
        var body = PrepareSlidameContactEncounter(out var player);
        PrepareSlidameDestruction();
        for (int tick = 232; tick < 244; tick++)
        {
            SetSlidameFrame(tick);
            AdvanceSlidameEncounter(body);
        }

        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        SetSlidameFrame(244);
        engine.RNG.UpdateSeed(8800);
        player.Hurt(body, 1);
        AdvanceSlidameEncounter(body);
        Assert.True(body.Alive && !body.Visible && !body.MarkedToRemove);
        AssertSlidameFragments([6, 6, 6], [(512, 1408), (-384, 512), (-640, 640)],
            [new(256, 410), new(256, 410), new(256, 410)]);
        Assert.Equal(65062, engine.RNG.Value);
        AssertSlidameFieldX([175, 191, 191, 337, 321, 321]);

        for (int tick = 245; tick <= 282; tick++)
        {
            SetSlidameFrame(tick);
            // Pin the native seed at the side allocation to isolate the two
            // fragment draws from unrelated global RNG updates between batches.
            if (tick == 279)
                engine.RNG.UpdateSeed(22685);
            AdvanceSlidameEncounter(body);
            AssertSlidameFieldX([175, 191.5, 191.5, 337, 320.5, 320.5]);
        }

        var sides = engine.Entities.OfType<SlidameSideDevice>().ToArray();
        Assert.Equal(2, sides.Length);
        Assert.All(sides, side => Assert.True(side.Ruined && !side.Visible));
        Assert.Equal(67, requests.Count);
        Assert.Equal(new[] { 244L, 279L, 279L }, requests.Where(r => r.Action == "Enemy explosion").Select(r => r.Frame));
        Assert.Equal(Enumerable.Range(247, 32).SelectMany(tick => new[] { (long) tick, tick }),
            requests.Where(r => r.Action == "Slidame trail destruction").Select(r => r.Frame));
        Assert.All(requests, request =>
        {
            Assert.Equal((byte) 0x23, request.Command);
            Assert.Equal("Common", request.Context);
        });
        AssertSlidameFragments([6, 6, 6, 7, 7],
            [(512, 1408), (-384, 512), (-640, 640), (384, 1024), (-640, 1152)],
            [new(256, 410), new(256, 410), new(256, 410), new(181, 415), new(329, 415)]);
        Assert.Equal(538, engine.RNG.Value);
    }

    [Fact]
    public void SlidameHitNearTheTargetAcceleratesTeardownAndContinuesMovingItsFields()
    {
        var body = PrepareSlidameContactEncounter(out var player);
        PrepareSlidameDestruction();
        for (int tick = 232; tick < 349; tick++)
        {
            SetSlidameFrame(tick);
            AdvanceSlidameEncounter(body);
        }

        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        SetSlidameFrame(349);
        player.Hurt(body, 1);
        AdvanceSlidameEncounter(body);

        // Original Intro F2180â€“F2190, in low-WRAM slot order, translated to the
        // fixture's anchor. The field persists after the side burst at F2183.
        double[][] fieldX =
        [
            [227.5, 243.5, 243.5, 284.5, 268.5, 268.5],
            [227.5, 244, 244, 284.5, 268, 268],
            [228, 244.5, 244.5, 284, 267.5, 267.5],
            [228, 245, 245, 284, 267, 267],
            [228.5, 245.5, 245.5, 283.5, 266.5, 266.5],
            [229, 246, 246, 283, 266, 266],
            [229.5, 246.5, 246.5, 282.5, 265.5, 265.5],
            [230, 247, 247, 282, 265, 265],
            [230.5, 247.5, 247.5, 281.5, 264.5, 265],
            [231, 248, 247.5, 281.5, 264.5, 265],
            [231, 248, 247.5, 281.5, 264.5, 265],
        ];
        AssertSlidameFieldX(fieldX[0]);
        for (int offset = 1; offset < fieldX.Length; offset++)
        {
            SetSlidameFrame(349 + offset);
            AdvanceSlidameEncounter(body);
            AssertSlidameFieldX(fieldX[offset]);
            if (offset == 8)
                CheckClosingColumn(264);
            if (offset == 9)
                CheckClosingColumn(248);
        }

        Assert.Equal(new[] { 349L, 352L, 352L }, requests.Where(r => r.Action == "Enemy explosion").Select(r => r.Frame));
        Assert.Equal(new[] { 350L, 350L, 351L, 351L }, requests.Where(r => r.Action == "Slidame trail destruction").Select(r => r.Frame));
        Assert.All(requests, request => Assert.Equal((byte) 0x23, request.Command));
        Assert.All(engine.Entities.OfType<SlidameSideDevice>(), side => Assert.True(side.Ruined && side.FieldStopped));

        void CheckClosingColumn(int x)
        {
            int[] maps = [5, 2, 3, 4, 5, 2, 3, 4, 5];
            for (int row = 0; row < maps.Length; row++)
                Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", maps[row]),
                    engine.World.ForegroundLayout.GetMapFrom((x, 487 + row * 16)));
        }
    }

    private void AssertSlidameFieldX(double[] expected)
    {
        Assert.Equal(expected, engine.Entities.OfType<SlidameField>().Select(field => (double) field.Origin.X));
    }

    private void AssertSlidameFragments(byte[] subtypes, (int X, int Up)[] speed, Vector[] origins)
    {
        var fragments = engine.Entities.OfType<X2EnemyDebris>().OrderBy(fragment => fragment.Index).ToArray();
        Assert.Equal(subtypes, fragments.Select(fragment => fragment.FragmentSubtype));
        Assert.Equal(origins, fragments.Select(fragment => fragment.PixelOrigin));
        Assert.Equal(speed.Select(v => new Vector(FixedSingle.FromSubpixels(v.X), FixedSingle.FromSubpixels(-v.Up))),
            fragments.Select(fragment => fragment.Velocity));
        Assert.All(fragments, fragment =>
        {
            Assert.Equal(Slidame.Data.Key, fragment.SpriteSheetName);
            Assert.Equal(fragment.FragmentSubtype == 6 ? 26 : 27, fragment.OriginalState.AnimationFrame);
        });
    }

    private void PrepareSlidameDestruction()
    {
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(X2ActorDispatcher), typeof(X2EnemyExplosion), typeof(X2EnemyDebris) })
            actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };

        var sheet = new MemorySheet();
        var animation = sheet.AddFrameSquence("Original");
        for (int frame = 0; frame < 9; frame++)
            animation.AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")["X2 Enemy Explosion"] = sheets.Count;
        sheets.Add(sheet);

        var channel = new Mock<SoundChannel>(new object[] { 0f });
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
        Set("soundChannels", Enumerable.Repeat(channel.Object, 8).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("Enemy Die (1)", "fixture") });
        Set("precachedSoundsByName", new Dictionary<string, int> { ["Enemy Die (1)"] = 0 });

        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        dispatcher.NotifySpawn();
        dispatcher.PostSpawn();
    }

    private void SetSlidameFrame(int tick)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long) tick);
    }

    private Slidame PrepareSlidameContactEncounter(out Player player)
    {
        Floor();
        SetSlidamePackage();
        var body = SpawnSlidame(0, (256, 688));
        player = Target();
        player.Origin = (183, 688);
        engine.Camera.LeftTop = (128, 512);
        engine.World.ForegroundLayout.AddMap((160, 400), CollisionData.SOLID);
        engine.World.ForegroundLayout.AddMap((336, 400), CollisionData.SOLID);

        for (int i = 51; i <= 231; i++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long) i);
            AdvanceSlidameEncounter(body);
            player.Origin = (0, 0);
        }

        return body;
    }

    private void SetSlidamePackage(int stage = 0, int lastMapId = 5)
    {
        var package = LevelPackageTests.Fixture();
        package["level.json"]["game"] = "X2";
        package["level.json"]["stageId"] = stage;
        package["level.json"]["sourceSha1"] = "637079014421563283CDED6AEAA0604597B2E33C";
        var tilemap = package["tilemaps/test.json"];
        package.Remove("tilemaps/test.json");
        package.Add("tilemaps/ForegroundTilemap.json", tilemap);
        tilemap["name"] = "ForegroundTilemap";
        package["blocks/blocks.json"][0]!["tilemap"] = "ForegroundTilemap";
        var maps = tilemap["maps"]!.AsArray();
        for (int id = 1; id <= lastMapId; id++)
        {
            var copy = maps[0]!.DeepClone();
            copy["id"] = id;
            maps.Add(copy);
        }
        // The mock has no level loader. Install the declared map IDs in the
        // live layout as well so native terrain writes can resolve them.
        var layout = engine.World.ForegroundLayout;
        while (layout.GetMapByID(lastMapId) == null)
            layout.AddMap();
        using var input = LevelPackageTests.Archive(package);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelPackage))!.SetValue(engine, LevelPackage.Read(input));
    }

    private void AdvanceSlidameEncounter(Slidame body)
    {
        var actors = engine.Entities.Where(entity => entity.Alive && !entity.MarkedToRemove &&
            (entity is X2ActorDispatcher || entity.GetType().Name.StartsWith("Slidame", StringComparison.Ordinal)))
            .OrderBy(entity => entity.UpdateAfterCamera).ThenBy(entity => entity.ControllerPriority).ToArray();
        foreach (var actor in actors)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        foreach (var entity in engine.Entities.Where(entity => entity.Spawning).ToArray())
        {
            if (entity is Sprite sprite)
                sprite.CreateResources();
            entity.NotifySpawn();
            entity.PostSpawn();
        }
    }

    private void PrepareSlidameParts()
    {
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in typeof(Slidame).Assembly.GetTypes()
            .Where(type => type.Name.StartsWith("Slidame", StringComparison.Ordinal) && typeof(Entity).IsAssignableFrom(type))
            .Append(typeof(SnesObjectPoolController)))
            actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
    }

    private Slidame SpawnSlidame(ushort source, Vector? origin = null)
    {
        PrepareSlidameParts();
        Prepare(typeof(Slidame));
        var placement = Slidame.Data.PlacementParameters(source, origin ?? new Vector(100.5, 700.5));
        Slidame body = engine.Entities.Create<Slidame>(placement);
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        body.KillOnOffscreen = false;
        return body;
    }

    private static void TickSlidame(Slidame body)
    {
        body.PreThink();
        body.DoFrame();
        body.PostThink();
    }
}
