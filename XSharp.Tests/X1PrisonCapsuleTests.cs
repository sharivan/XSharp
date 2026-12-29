using System.Text.Json.Nodes;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using XSharp.Util;
using Xunit;

namespace XSharp.Tests;

public sealed class X1PrisonCapsuleArtTests
{
    [Fact]
    public void PosesMatchTheStageDirectoryAndIndependentCompositor()
    {
        using var stream = typeof(X1VileCapsule).Assembly.GetManifestResourceStream("X1Fortress.9D.bin");
        Assert.NotNull(stream);
        X1OceanArtTests.CompareArt(stream, 9, 0x9D, 0x96, 0x1D6, 21, 80);
    }
}

public partial class CommonEnemyIntegrationTests
{
    private static readonly Lazy<LevelPackage> fortressEntrance = new(() => LevelPackage.Read(Path.Combine(
        NativeLevelAnimationTests.Root, "XSharp.LevelSandbox", "Assets", "Levels", "X1", "09.xlevel")));

    private void PrepareFortressCrossing(int index, string? alias = null)
    {
        var package = fortressEntrance.Value;
        engine.PlayerProfile = PlayerProfile.X1Strict;
        engine.UpdatePlayerPhysicsBeforeActors = engine.UseOriginalObjectSlots = true;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, package.Stage);
        PrepareEventSpawning();
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>()).Returns<int>(id => new Mock<Scene>(id).Object);
        var loader = new JsonLevelLoader(package);
        loader.ApplyGeometry(engine);
        Set("customLevel", loader);
        var layout = engine.World.ForegroundLayout;
        Set("partition", new Partition<Entity>(layout.BoundingBox, layout.SceneRowCount, layout.SceneColCount));
        Set("cameraConstraints", new List<Vector>());
        engine.CameraConstraintsBox = layout.BoundingBox;
        engine.Camera.NoConstraints = true;
        engine.Content.RegisterModule(new X1ObjectsModule());
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(X1PrisonField), typeof(X1PrisonFragment), typeof(X1FortressEncounter) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        PrepareFacingSprite<X1VileCapsule>("X1 Fortress prison", "Original", 21);
        var record = package.Entries["events/native.json"][index];
        var point = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
        var original = Assert.Single(package.Entries["entities/entities.json"].EnumerateArray().Where(e =>
            e.GetProperty("ClassName").GetString() == "original_object" &&
            JsonLevelLoader.Position(e.GetProperty("Properties").GetProperty("origin")) == point &&
            e.GetProperty("Properties").GetProperty("id").GetInt32() == record.GetProperty("id").GetInt32()));
        var placement = JsonNode.Parse(original.GetRawText())!;
        if (alias != null) placement["ClassName"] = alias;
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X1";
        fixture["level.json"]["stageId"] = 9;
        fixture["entities/entities.json"] = new JsonArray(placement);
        fixture["events/native.json"] = new JsonArray(JsonNode.Parse(record.GetRawText()));
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var apply in LevelEntityLoader.Prepare(LevelPackage.Read(archive)))
            apply(engine);
        var player = Target();
        player.CapturePhysics(engine.PlayerPhysics);
        player.Origin = point - (128, -4);
        player.NoClip = true;
    }

    private X1VileCapsule AdmitPrison(int marker, int occupied, bool alias = false)
    {
        PrepareFortressCrossing(marker, alias ? "prop_prision_capsule" : null);
        var capsule = Assert.Single(engine.Entities.OfType<X1VileCapsule>());
        Assert.True(capsule.UseX1CameraEventSlot);
        int edge = marker == 49 ? 2624 : 2944;
        var regular = SnesObjectPoolController.GetOrCreate(engine, 0xE68, 64, 15).Pool;
        for (int i = 0; i < occupied; i++)
            Assert.True(regular.TryAllocate(5000 + i, out _));
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        engine.Camera.LeftTop = (edge - 1, 1280);
        scanner.OnCameraUpdated();
        Assert.False(capsule.Spawning);
        engine.Camera.Left = edge;
        scanner.OnCameraUpdated();
        Assert.Equal(occupied < 15, capsule.Spawning);
        Assert.Equal(occupied < 15 ? 0xE68 + 64 * occupied : 0, capsule.CameraEventSlotAddress);
        Assert.Equal(System.Math.Max(0, 14 - occupied), regular.FreeCount);
        return capsule;
    }

    [Theory]
    [InlineData(49, 0)]
    [InlineData(49, 14)]
    [InlineData(49, 15)]
    [InlineData(54, 0)]
    [InlineData(54, 14)]
    [InlineData(54, 15)]
    public void X1PrisonRequiresOneRegularSlotBeforeRequestingTheSmallField(int marker, int occupied)
    {
        var capsule = AdmitPrison(marker, occupied);
        engine.CompleteGameplaySpawns();
        if (occupied == 15)
        {
            Assert.Empty(engine.Entities.OfType<X1PrisonField>());
            return;
        }
        var light = Assert.Single(engine.Entities.OfType<X1PrisonField>());
        Assert.Equal(0, light.NativeSlot);
        Assert.Equal(2, capsule.Phase);
        Assert.False(capsule.Visible);
    }

    [Theory]
    [InlineData(49, 0)]
    [InlineData(49, 1)]
    [InlineData(49, 2)]
    [InlineData(49, 18)]
    [InlineData(49, 19)]
    [InlineData(49, 20)]
    [InlineData(49, 21)]
    [InlineData(49, 31)]
    [InlineData(54, 31)]
    public void X1PrisonReleaseKeepsTheLinkedFieldForThirtyTwoVisitsAndUsesTheFreePrefix(int marker, int free)
    {
        var capsule = AdmitPrison(marker, 0, alias: marker == 54);
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        for (int i = 0; i < 31 - free; i++) Assert.True(effects.TryAllocate(6000 + i, out _));
        var state = X1FortressEncounter.For(engine);
        state.ReachArmor();
        engine.CompleteGameplaySpawns();
        engine.CompleteGameplaySpawns();
        var light = engine.Entities.OfType<X1PrisonField>().SingleOrDefault();
        Assert.Equal(free != 0, light is not null);
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        for (int t = 1; t <= 35; t++)
        {
            clock.SetValue(engine, (long)t);
            if (t == 1) state.BreakArmor();
            if (t == 2) state.SignalRelease();
            TickRecoveryActor(capsule);
            if (t < 2) Assert.Equal(2, capsule.Phase);
            else if (t < 34) Assert.Equal((4, 34 - t), ((int)capsule.Phase, (int)capsule.Delay));
            else if (t == 34) Assert.Equal(6, capsule.Phase);
            Assert.Equal(t == 35, capsule.MarkedToRemove);
            if (light == null) continue;
            Assert.Equal(t >= 34, light.MarkedToRemove);
            if (t >= 34) continue;
            TickRecoveryActor(light);
            Assert.Equal(t % 15, light.Step);
        }
        engine.CompleteGameplaySpawns();
        var fragments = engine.Entities.OfType<X1PrisonFragment>().OrderBy(fragment => fragment.NativeSlot).ToArray();
        Assert.Equal(System.Math.Min(20, free), fragments.Length);
        int x = marker == 49 ? 2911 : 3215;
        for (int i = 0; i < fragments.Length; i++)
        {
            var piece = fragments[i];
            Assert.Equal(31 - free + i, piece.NativeSlot);
            Assert.Equal((i & 1) == 0 ? Direction.LEFT : Direction.RIGHT, piece.Direction);
            Assert.Equal(0, piece.Control.Tick);
            Assert.False(piece.Visible);
        }
        if (fragments.Length > 0)
            Assert.Equal((new Vector(x - 13, 1390), -448, 1280),
                (fragments[0].Origin, (int)fragments[0].Vx, (int)fragments[0].Vy));
        if (fragments.Length == 20)
            Assert.Equal((new Vector(x, 1444), -512, 576),
                (fragments[19].Origin, (int)fragments[19].Vx, (int)fragments[19].Vy));
        AssertPrisonEdit();
    }

    [Theory]
    [InlineData(49)]
    [InlineData(54)]
    public void X1PrisonResolvedEntryUsesTheSameAbsoluteStripAddresses(int marker)
    {
        var capsule = AdmitPrison(marker, 0);
        X1FortressEncounter.For(engine).BreakArmor();
        engine.CompleteGameplaySpawns();
        Assert.True(capsule.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<X1PrisonField>());
        Assert.Empty(engine.Entities.OfType<X1PrisonFragment>());
        AssertPrisonEdit();
    }

    private void AssertPrisonEdit()
    {
        int[] ids = [16, 171, 173, 271, 161, 162, 212, 213];
        for (int i = 0; i < ids.Length; i++)
        {
            int x = 2904 + (i % 2) * 16;
            int y = 1384 + (i / 2) * 16 + (i >= 4 ? 16 : 0);
            Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", ids[i]),
                engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET));
        }
    }
}
