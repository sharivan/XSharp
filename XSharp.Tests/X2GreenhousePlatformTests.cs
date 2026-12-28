using Moq;
using Moq.Protected;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Sound;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X2GreenhousePlatformPublishesTheMovingLayerAndRequestsTheVisibleMotor(bool audio)
    {
        var (parent, follow, scan) = PrepareGreenhousePlatform();
        scan(2144);
        engine.CompleteGameplaySpawns();
        follow.Change(default, BackgroundFollowMode.Hold);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        void Step(int tick)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)tick);
            StepScenery(parent);
            StepScenery(follow);
        }
        Step(31);
        Assert.Empty(cues);
        Step(32);
        if (audio)
        {
            Assert.Contains(cues, cue => cue is { Command: 0x71, Context: "Song-14" });
            cues.Clear();
            Step(33);
            follow.Hide();
            Step(64);
            Assert.Empty(cues);
            follow.Show();
            Step(96);
            Assert.Equal(0x71, Assert.Single(cues).Command);
            return;
        }

        var scroll = BackgroundLayout.FindScroll();
        Assert.True(scroll.BackgroundVisible);
        Assert.True(scroll.UpperBackgroundOverTerrain);
        Assert.False(scroll.UpperBackgroundOverActors);
        Assert.Equal(5, scroll.RepeatingSceneRow);
        follow.Change(default, BackgroundFollowMode.Half);
        Assert.False(BackgroundLayout.FindScroll().UpperBackgroundOverTerrain);
        Assert.Null(scroll.RepeatingSceneRow);
    }

    [Fact]
    public void X2GreenhousePlatformRendersTheSameLoadedRowAtAllFiveContacts()
    {
        using var graphics = new StageGraphics(engine);
        var (parent, follow, scan) = PrepareGreenhousePlatform();
        scan(2144);
        engine.CompleteGameplaySpawns();
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>())
            .Returns<int>(id => new Mock<Scene>(id).Object);
        var root = PalettePackage("X2", 2);
        var loader = LoadStageGraphics(root, root.DefaultResources);
        loader.ApplyGeometry(engine);
        Set("checkpoints", new List<EntityReference<Checkpoint>>());
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(Checkpoint).AssemblyQualifiedName!] =
            new(typeof(Checkpoint)) { Called = true };
        loader.ApplyCheckpoints(engine);
        engine.RecordRespawnCheckpoint(engine.Checkpoints[0]);
        follow.Change(default, BackgroundFollowMode.Hold);
        var layout = engine.World.BackgroundLayout;
        var scene = Mock.Get(layout[5, 0]);
        foreach (var child in engine.Entities.OfType<GreenhousePlatform>().Where(p => p.PlatformNumber != 0))
        {
            // A rider can be anywhere in a 256 px screen, including a
            // viewport crossing the resident page's vertical boundary.
            foreach (int top in new[] { 24, 176 })
            {
                engine.Camera.LeftTop = child.Origin - (128, top);
                follow.ApplyPlatformAnchor(new Vector(128, 1392) - parent.Origin, 5);
                scene.Invocations.Clear();
                BackgroundLayout.RenderGrid(layout, 1, follow);
                var draws = scene.Invocations.Where(i => i.Method.Name == "RenderLayer")
                    .Select(i => (Box)i.Arguments[^1]).ToList();
                // Resident source Y=1392 is 112 pixels below the page origin.
                Assert.Contains(draws, b => b.Left + 128 == child.Origin.X &&
                    b.Top + 112 == child.Origin.Y + Consts.WORLD_OFFSET.Y);
            }
        }
    }

    private (GreenhousePlatform Parent, BackgroundFollow Follow, Action<int> Scan) PrepareGreenhousePlatform(bool bounded = true)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = bounded;
        engine.Content.RegisterModule(new X2EnemiesModule());
        engine.Camera.NoConstraints = true;
        var player = Target();
        player.Origin = (2300, 896);
        using var zip = OpenCameraPackage("02", "X2");
        using var native = zip.GetEntry("events/native.json")!.Open();
        using var events = JsonDocument.Parse(native);
        using var stream = zip.GetEntry("entities/entities.json")!.Open();
        using var entities = JsonDocument.Parse(stream);
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X2";
        fixture["level.json"]["stageId"] = 2;
        fixture["events/native.json"] = JsonSerializer.SerializeToNode(events.RootElement.EnumerateArray().Where(row =>
            row.GetProperty("type").GetInt32() == 3 && row.GetProperty("id").GetInt32() == 0x1C).ToArray())!;
        fixture["entities/entities.json"] = JsonSerializer.SerializeToNode(entities.RootElement.EnumerateArray().Where(row =>
            row.GetProperty("ClassName").GetString() == "env_background_follow" ||
            row.GetProperty("ClassName").GetString() == "original_object" &&
            row.GetProperty("Properties").GetProperty("id").GetInt32() == 0x1C).ToArray())!;
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        Set("customLevel", new JsonLevelLoader(package));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, package.Stage);
        foreach (var type in new[] { typeof(BackgroundFollow), typeof(GreenhousePlatform) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        foreach (var action in LevelEntityLoader.Prepare(package)) action(engine);
        var follow = Assert.Single(engine.Entities.OfType<BackgroundFollow>());
        var parent = Assert.Single(engine.Entities.OfType<GreenhousePlatform>());
        Assert.True(parent.SpawnOnCameraColumn);
        Assert.Equal(new Vector(2400, 896), parent.ProximitySpawnOrigin);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        engine.CompleteGameplaySpawns();
        void Scan(int left)
        {
            engine.Camera.SetOrigin(left + 128, 896, false);
            scanner.OnCameraUpdated();
        }
        Scan(2143);
        Assert.False(parent.Alive || parent.Spawning);
        return (parent, follow, Scan);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X2GreenhousePlatformEntersFromItsOwnColumnAndDrivesTheBackground(bool bounded)
    {
        var (parent, follow, scan) = PrepareGreenhousePlatform(bounded);
        scan(2144);
        Assert.True(parent.Spawning);
        Assert.Equal(bounded ? 0x0D18 : 0, parent.SlotAddress);
        Assert.Single(engine.Entities.OfType<GreenhousePlatform>());
        engine.CompleteGameplaySpawns();
        var children = engine.Entities.OfType<GreenhousePlatform>().Where(e => e != parent).ToArray();
        Assert.Equal(new[] { 5, 4, 3, 2, 1 }, children.Select(e => e.PlatformNumber));
        Assert.Equal(new[] { 1408, 1152, 896, 640, 384 }, children.Select(e => e.Origin.Y.Floor()));
        for (int i = 0; i < children.Length; i++)
        {
            Assert.Equal(bounded ? 0x0D58 + 64 * i : 0, children[i].SlotAddress);
            Assert.True(children[i].Alive);
            Assert.False(children[i].Visible);
        }
        follow.Change(default, BackgroundFollowMode.Hold);
        parent.PreThink();
        follow.PreThink();
        engine.AdvanceAfterCameraControllers(false);
        Assert.Equal(new Vector(2432, 895), parent.Origin);
        Assert.Equal(engine.Camera.LeftTop + new Vector(128, 1392) - parent.Origin, follow.BackgroundCameraPosition);
        engine.Player.Origin = (2175, 896);
        StepScenery(parent);
        Assert.True(parent.MarkedToRemove && parent.KilledOnOffscreen);
        Assert.Equal(0, parent.SlotAddress);
        FinishRemoval(parent);
        foreach (var child in children)
        {
            StepScenery(child);
            Assert.True(child.MarkedToRemove && !child.KilledOnOffscreen);
            FinishRemoval(child);
        }
        engine.Player.Origin = (2176, 896);
        scan(2143);
        scan(2144);
        Assert.True(parent.Spawning);
        engine.CompleteGameplaySpawns();
        StepScenery(parent);
        Assert.False(parent.MarkedToRemove);
        Assert.Equal(6, engine.Entities.OfType<GreenhousePlatform>().Count());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(6)]
    public void X2GreenhousePlatformUsesOnlyFreeActorSlotsAndKeepsPartialGroups(int free)
    {
        var (parent, _, scan) = PrepareGreenhousePlatform();
        var ram = new byte[8192];
        for (int i = 0; i < 15 - free; i++) ram[0xD18 + 64 * i] = 1;
        var dispatcher = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        dispatcher.ImportInitialEnemyPool(ram);
        scan(2144);
        Assert.Equal(free > 0, parent.Spawning);
        engine.CompleteGameplaySpawns();
        Assert.False(dispatcher.HasFreeEnemySlot);
        var children = engine.Entities.OfType<GreenhousePlatform>().Where(e => e != parent).ToArray();
        Assert.Equal(Enumerable.Range(0, System.Math.Max(0, free - 1)).Select(i => 5 - i), children.Select(e => e.PlatformNumber));
        if (children.Length == 0) return;
        children[0].Kill();
        FinishRemoval(children[0]);
        Assert.True(dispatcher.HasFreeEnemySlot);
        StepScenery(parent);
        Assert.True(dispatcher.HasFreeEnemySlot);
    }

    [Fact]
    public void X2GreenhousePlatformReusesAReleasedSlotOnlyWhenTheCameraReenters()
    {
        var (parent, _, scan) = PrepareGreenhousePlatform();
        var dispatcher = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        var ram = new byte[8192];
        for (int i = 1; i < 15; i++) ram[0xD18 + 64 * i] = 1;
        dispatcher.ImportInitialEnemyPool(ram);
        Assert.True(dispatcher.AllocateLinkedEnemy(engine.Player, out _));
        scan(2144);
        Assert.False(parent.Spawning);
        engine.Player.Origin = (2300.25, 896.5);
        dispatcher.ReleaseEnemySlot(engine.Player);
        scan(2144);
        Assert.False(parent.Spawning);
        scan(2143);
        scan(2144);
        Assert.True(parent.Spawning);
        engine.CompleteGameplaySpawns();
        Assert.Single(engine.Entities.OfType<GreenhousePlatform>());
        Assert.Equal(new Vector(2432.25, 896.5), parent.Origin);
    }

    [Fact]
    public void X2GreenhousePlatformAChildInAnEarlierHoleWaitsUntilTheNextScan()
    {
        var (parent, _, scan) = PrepareGreenhousePlatform();
        var dispatcher = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        Assert.True(dispatcher.AllocateLinkedEnemy(engine.Player, out var first));
        scan(2144);
        Assert.Equal(0xD58, parent.SlotAddress);
        engine.Player.Origin = (2300.75, 896.125);
        dispatcher.ReleaseEnemySlot(engine.Player);
        engine.CompleteGameplaySpawns();
        var early = Assert.Single(engine.Entities.OfType<GreenhousePlatform>(), e => e.SlotAddress == first.Address);
        var later = Assert.Single(engine.Entities.OfType<GreenhousePlatform>(), e => e.PlatformNumber == 4);
        Assert.Equal(5, early.PlatformNumber);
        StepScenery(early);
        StepScenery(later);
        Assert.Equal(new Vector(2432.75, 1408.125), early.Origin);
        Assert.Equal(1151, later.Origin.Y.Floor());
        StepScenery(early);
        Assert.Equal(new Vector(2432.75, 1407.125), early.Origin);
    }

    [Theory]
    [InlineData(2672.75, 2673, 848, true, false, false)]
    [InlineData(2673, 2672.75, 848, false, true, false)]
    [InlineData(2673, 2674, 848, true, true, false)]
    [InlineData(2671, 2672, 847, true, true, true)]
    [InlineData(2672, 2673, 847, true, true, true)]
    [InlineData(2673, 2672, 847, false, false, true)]
    [InlineData(2673, 2671, 847, false, true, false)]
    [InlineData(2673, 2175, 900, false, false, true)]
    public void X2GreenhousePlatformChecksRetirementBeforeCrossingTheMaskBoundary(
        double previous, double current, int y, bool before, bool after, bool released)
    {
        var (parent, follow, scan) = PrepareGreenhousePlatform();
        scan(2144);
        engine.CompleteGameplaySpawns();
        if (!before) follow.Hide();
        engine.Player.Origin = (previous, y);
        parent.PreThink();
        engine.Player.Origin = (current, y);
        parent.DoFrame();
        Assert.Equal(released, parent.MarkedToRemove);
        Assert.Equal(after, follow.BackgroundVisible);
    }

    [Fact]
    public void X2GreenhousePlatformCrossingYieldsToTheLaterTransitionInTheSameUpdate()
    {
        var (parent, follow, scan) = PrepareGreenhousePlatform();
        scan(2144);
        engine.CompleteGameplaySpawns();
        var marker = SpawnTestController<BackgroundTransition>();
        marker.Target = follow.TargetName;
        marker.MinimumX = 1728;
        marker.FirstX = 2128;
        marker.SecondX = 2704;
        marker.MaximumX = 3008;
        marker.MaximumY = 1024;
        marker.FirstPage = (0, 1280);
        follow.Hide();
        engine.Player.Origin = (2673, 848);
        parent.PreThink();
        follow.PreThink();
        marker.PreThink();
        engine.Player.Origin = (2672, 848);
        engine.AdvanceAfterCameraControllers(false);
        Assert.False(follow.BackgroundVisible);
        Assert.True(follow.Rising);
        Assert.Equal(marker.FirstPage, follow.BackgroundCameraPosition);
    }

    private Player GreenhouseRider()
    {
        var player = engine.Player;
        typeof(Sprite).GetField("spriteCollider", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .SetValue(player, new XSharp.Engine.Collision.SpriteCollider(player, player.Hitbox) { CheckCollisionWithSolidSprites = true });
        return player;
    }

    [Theory]
    [InlineData(-71, 0, Direction.NONE, 0, 0, Direction.NONE)]
    [InlineData(-70, 0, Direction.RIGHT, 0, 0, Direction.RIGHT)]
    [InlineData(68, 0, Direction.LEFT, 2, 0, Direction.LEFT)]
    [InlineData(0, 0, Direction.RIGHT, -6, 0, Direction.RIGHT)]
    [InlineData(-60, -22, Direction.RIGHT, -6, 0, Direction.RIGHT)]
    [InlineData(-60, -23, Direction.DOWN, 0, -3, Direction.RIGHT)]
    [InlineData(0, -29, Direction.DOWN, 0, -1, Direction.RIGHT)]
    [InlineData(0, -30, Direction.NONE, 0, 0, Direction.NONE)]
    [InlineData(1, 28, Direction.UP, 0, 3, Direction.LEFT)]
    [InlineData(1, 29, Direction.UP, 0, 3, Direction.NONE)]
    [InlineData(0, 31, Direction.UP, 0, 1, Direction.NONE)]
    [InlineData(0, 32, Direction.NONE, 0, 0, Direction.NONE)]
    public void X2GreenhousePlatformResolvesInclusiveEdgesWithIntegerPushAndCarry(
        int dx, int dy, Direction side, int pushX, int pushY, Direction wall)
    {
        var (_, _, scan) = PrepareGreenhousePlatform();
        scan(2144);
        engine.CompleteGameplaySpawns();
        var child = Assert.Single(engine.Entities.OfType<GreenhousePlatform>(), e => e.PlatformNumber == 3);
        var player = GreenhouseRider();
        var start = new Vector(2432.5 + dx, 895.25 + dy);
        player.Origin = start;
        StepScenery(child);
        Assert.Equal(new PlayerSolidContact(side, wall), child.GetPlayerSolidContact(player));
        Assert.Equal(start + new Vector(pushX, pushY), player.Origin);
        player.RefreshSolidContacts();
        if (wall != Direction.NONE) Assert.Equal(wall, player.GetWallJumpDir());
    }

    [Fact]
    public void X2GreenhousePlatformDisablesContactForThirtyMovingUpdatesBeforeWrapping()
    {
        var (_, _, scan) = PrepareGreenhousePlatform();
        scan(2144);
        engine.CompleteGameplaySpawns();
        var child = Assert.Single(engine.Entities.OfType<GreenhousePlatform>(), e => e.PlatformNumber == 1);
        for (int i = 0; i < 176; i++) StepScenery(child);
        Assert.Equal(new Vector(2432, 208), child.Origin);
        Assert.Equal(0, child.ReturnTicks);
        var player = GreenhouseRider();
        player.Origin = (2432, 178.5);
        StepScenery(child);
        Assert.Equal(207, child.Origin.Y.Floor());
        Assert.Equal(Direction.DOWN, child.GetPlayerSolidContact(player).BlockingSides);
        Assert.Equal(new Vector(2432, 177.5), player.Origin);
        Assert.Equal(30, child.ReturnTicks);
        for (int i = 1; i <= 30; i++)
        {
            StepScenery(child);
            Assert.Equal(i == 30 ? 1457 : 207 - i, child.Origin.Y.Floor());
            Assert.Equal(30 - i, child.ReturnTicks);
            Assert.Equal(default, child.GetPlayerSolidContact(player));
            Assert.Equal(new Vector(2432, 177.5), player.Origin);
        }
        player.Origin = (2432, 1427.5);
        StepScenery(child);
        Assert.Equal(new Vector(2432, 1426.5), player.Origin);
    }

    [Fact]
    public void X2GreenhousePlatformInterruptingARiseKeepsTheAnchorBlockedUntilAnotherRiseCompletes()
    {
        var (follow, visible) = PrepareGreenhouseTransition();
        Assert.False(visible(2128, 896));
        Assert.False(visible(2128, 896));
        Assert.False(visible(2704, 896));
        Assert.Equal(BackgroundFollowMode.Half, follow.Mode);
        Assert.False(follow.Rising);
        var anchor = new Vector(15, 37);
        var before = follow.BackgroundCameraPosition;
        follow.ApplyCameraAnchor(anchor);
        Assert.Equal(before, follow.BackgroundCameraPosition);
        for (int i = 0; i < 34; i++)
        {
            Assert.False(visible(2128, 896));
            before = follow.BackgroundCameraPosition;
            follow.ApplyCameraAnchor(anchor);
            Assert.Equal(before, follow.BackgroundCameraPosition);
        }
        Assert.True(visible(2128, 896));
        follow.ApplyCameraAnchor(anchor);
        Assert.Equal(engine.Camera.LeftTop.RoundToFloor() + anchor, follow.BackgroundCameraPosition);
    }
}

public sealed class X2GreenhousePlatformSourceTests
{
    [SourceFact]
    public void X2GreenhousePlatformUsesTheReviewedProgramAndPhysicalDescriptor()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        void Check(int first, int end, string hash) =>
            Assert.Equal(hash, Convert.ToHexString(SHA256.HashData(rom.Read(first, end - first))));
        Assert.Equal("2216B80260", Convert.ToHexString(rom.Read(0x00FCEA, 5)));
        Assert.Equal("0000401080018002800380048005", Convert.ToHexString(rom.Read(0x06C5FC, 14)));
        Check(0x02B816, 0x02B945, "49CEE9C155D5AEC5891ABFC3BE2D4787A4A0E46D33ECB19786B79C20632541D9");
        Check(0x00D228, 0x00D250, "07F0E925F31B85F1556364FF1783C68E705D4365388FC15F091CAB5F1DDB1F1C");
        Check(0x00E26D, 0x00E28B, "B634E72DFF8A99262D4AD8EF8521568F1E8664C1DFE79A760F3D4AFF9E54844D");
        Check(0x08CC7F, 0x08CD4D, "7873F1642AB136F2774E7799C96F8BB411A4033A4CC27A9EBB99110E23B5C1A9");
        Check(0x08D651, 0x08D685, "A1867A0B5D311AF270425935BEA1DCE0CBDDCD6BF3F4AC26F2267E42240DC11F");
        Check(0x0898EE, 0x08990A, "7836FBE9862E88258C8A31D968D5FA62CA7CDA93BBAE5447F0E5C7F9ACD074A0");
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the supplied X2 image.";
        }
    }
}
