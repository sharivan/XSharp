using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private LevelPackage CrabDrainPackage(bool enabled, bool includeMarker)
    {
        using var source = OpenCameraPackage("03", "X2");
        using var events = source.GetEntry("events/native.json")!.Open();
        var record = JsonNode.Parse(events)!.AsArray()[117]!;
        Assert.Equal(0, record["type"]!.GetValue<int>());
        Assert.Equal(0x10, record["id"]!.GetValue<int>());
        Assert.Equal(3104, record["x"]!.GetValue<int>());
        Assert.Equal(1384, record["y"]!.GetValue<int>());
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X2";
        fixture["level.json"]["stageId"] = 3;
        fixture["level.json"]["nativeControllers"] = enabled;
        fixture["events/native.json"] = includeMarker ? new JsonArray(record.DeepClone()) : new JsonArray();
        using var archive = LevelPackageTests.Archive(fixture);
        return LevelPackage.Read(archive);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void PlayerWaterDrainRequiresAnEnabledPlacement(bool enabled, bool includeMarker)
    {
        PrepareEventSpawning();
        var package = CrabDrainPackage(enabled, includeMarker);
        Set("customLevel", new JsonLevelLoader(package));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)3);
        foreach (var create in LevelEntityLoader.Prepare(package)) create(engine);
        Assert.Empty(engine.Entities.OfType<IDynamicWaterSource>());
        Assert.Null(engine.CurrentWaterSurface);
    }

    [Theory]
    [InlineData(3102, true, false)]
    [InlineData(3102, true, true)]
    [InlineData(3104, false, false)]
    [InlineData(3105, false, false)]
    public void PlayerWaterDrainAdmitsOnlyTheNearSideAndReleasesAfter224Increments(
        int initialX, bool admitted, bool disableDuringHold)
    {
        PrepareEventSpawning();
        var package = CrabDrainPackage(true, true);
        Set("customLevel", new JsonLevelLoader(package));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)3);
        Set("cameraConstraints", new List<Vector>());
        engine.CameraConstraintsBox = new Box(0, 0, 4096, 2048);
        // The fixture's map ends at 1024. Position the camera at the
        // approach scroll without clamping against this smaller map.
        engine.Camera.SetOrigin((3104, 1408), false);
        Assert.Equal(new Vector(2976, 1280), engine.Camera.LeftTop);
        var player = engine.Entities.Create<Player>().Target;
        player.Origin = (initialX, 1392);
        player.Alive = true;
        player.Health = 16;
        Set("player", engine.Entities.GetReferenceTo<Player>(player));

        foreach (var create in LevelEntityLoader.Prepare(package)) create(engine);
        var water = Assert.Single(engine.Entities.OfType<IDynamicWaterSource>());
        var controller = Assert.IsAssignableFrom<Entity>(water);
        FinishSpawn(controller);
        TickRecoveryActor(controller);
        Assert.Null(water.GetSurfaceY(player.Origin));
        player.Origin = (3104, 1392);
        TickRecoveryActor(controller);
        Assert.False(player.InputLocked);
        player.Origin = (3105, 1392);
        TickRecoveryActor(controller);
        if (!admitted)
        {
            Assert.False(player.InputLocked);
            Assert.Null(water.GetSurfaceY(player.Origin));
            return;
        }
        var shake = Assert.IsAssignableFrom<ICameraShakeSource>(controller);
        Assert.True(player.InputLocked);
        Assert.Equal(2976, engine.CameraConstraintsBox.Left.Floor());
        Assert.Equal(3232, engine.CameraConstraintsBox.Right.Floor());
        if (disableDuringHold)
        {
            Set("customLevel", new JsonLevelLoader(CrabDrainPackage(false, true)));
            Assert.Null(engine.CurrentWaterSurface);
            Assert.Null(water.GetSurfaceY(player.Origin));
            Assert.False(shake.CameraShakeActive);
            TickRecoveryActor(controller);
            Assert.False(player.InputLocked);
            Assert.Equal(4096, engine.CameraConstraintsBox.Right.Floor());
            return;
        }
        for (int i = 0; i < 224; i++)
        {
            Assert.Equal(1280 + i, water.GetSurfaceY(player.Origin));
            Assert.Equal(1280 + i, engine.CurrentWaterSurface);
            Assert.Equal(i < 112, water.IsSubmerged(player.Origin));
            Assert.True(player.InputLocked);
            Assert.True(shake.CameraShakeActive);
            Assert.Equal(new Vector(0, (i + 1) / 2 % 2 == 0 ? 2 : 0), shake.CameraShakeOffset);
            TickRecoveryActor(controller);
        }
        Assert.Equal(1504, water.GetSurfaceY(player.Origin));
        Assert.False(player.InputLocked);
        Assert.Equal(2976, engine.CameraConstraintsBox.Left.Floor());
        Assert.Equal(4096, engine.CameraConstraintsBox.Right.Floor());
        for (int i = 225; i < 240; i++)
        {
            Assert.True(shake.CameraShakeActive);
            TickRecoveryActor(controller);
        }
        Assert.False(shake.CameraShakeActive);
    }
}
