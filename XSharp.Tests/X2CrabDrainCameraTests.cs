using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.IO;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, false, 3584)]
    [InlineData(false, true, 3584)]
    [InlineData(true, false, 3584)]
    [InlineData(true, true, 3584)]
    [InlineData(false, false, 4096)]
    [InlineData(true, true, 4096)]
    [InlineData(true, true, 3584, true)]
    [InlineData(false, false, 3584, true)]
    public void CrabDrainCameraRestoresTheDestinationFromTheEnteringColumn(
        bool approachFromBelow, bool nativeFollow, int right, bool withShutters = false)
    {
        // X2/03's lower lock ends at 3072. The upper lock opens the
        // corridor before the camera can scan the marker's column.
        var rom = new Moq.Mock<IRomLevelRuntime>();
        rom.SetupGet(r => r.Type).Returns((byte)OriginalGame.X2);
        Set("mmx", rom.Object);
        engine.UseOriginalObjectSlots = nativeFollow;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)3);
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, new World(16, 16));
        Set("partition", new Partition<Entity>(new Box(0, 0, 4096, 2048), 16, 8));
        Set("cameraConstraints", new List<Vector>());
        engine.PlayerProfile = PlayerProfile.X2;
        var layout = engine.World.ForegroundLayout;
        if (withShutters)
        {
            for (int i = 0; i <= 10; i++)
                if (layout.GetMapByID(i) == null)
                    layout.AddMap(i == 3 ? CollisionData.SOLID : CollisionData.NONE);
            foreach (int x in new[] { 2984, 3224 })
                foreach (int y in new[] { 1368, 1384, 1400 })
                    layout.SetMap((x, y), layout.GetMapByID(3));
        }
        for (int x = 2752; x < 3408; x += 16)
            layout.AddMap((x, 1408), CollisionData.SOLID);
        var player = engine.Entities.Create<Probe>(new { Origin = new Vector(2920, 1391) }).Target;
        player.Prepare(PlayerPhysicsProfile.MegaManX2);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        var camera = engine.Camera;
        camera.Size = (256, 224);
        engine.NoCameraConstraints = camera.NoConstraints = false;
        engine.CameraConstraintsBox = new Box(0, 1280, approachFromBelow ? 3072 : right, 224);
        camera.SetOrigin((2800 + 128, 1408), false);
        camera.FocusOn = player;
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X2";
        fixture["level.json"]["stageId"] = 3;
        fixture["level.json"]["nativeControllers"] = true;
        static JsonObject Marker(int id, int x) => new()
        {
            ["type"] = 0, ["id"] = id, ["subtype"] = 0, ["x"] = x, ["y"] = 1384
        };
        fixture["events/native.json"] = withShutters
            ? new JsonArray(Marker(15, 2984), Marker(16, 3104), Marker(15, 3224))
            : new JsonArray(Marker(16, 3104));
        using var file = LevelPackageTests.Archive(fixture);
        foreach (var place in LevelEntityLoader.Prepare(LevelPackage.Read(file))) place(engine);
        var drain = Assert.Single(engine.Entities.OfType<X2WaterDescent>());
        var gates = engine.Entities.OfType<X2CrabShutter>().ToArray();
        Assert.Equal(withShutters ? 2 : 0, gates.Length);
        var policy = nativeFollow ? engine.Entities.Create<CameraBoundsController>().Target : null;
        if (policy != null) policy.Spawn();
        static void Tick(Entity controller)
        {
            if (controller.Spawning)
            {
                controller.NotifySpawn();
                controller.PostSpawn();
            }
            if (!controller.Alive || controller.MarkedToRemove) return;
            controller.PreThink();
            controller.DoFrame();
            controller.PostThink();
        }
        void Scan()
        {
            engine.Entities.OfType<CameraEventSpawner>().SingleOrDefault()?.OnCameraUpdated();
            foreach (var gate in gates) Tick(gate);
            Tick(drain);
        }

        if (policy != null) Tick(policy);
        Scan();
        Assert.False(drain.Alive);
        if (approachFromBelow)
        {
            var destination = new Box(0, 1280, right, 224);
            if (policy != null)
                Assert.True(policy.TrySetSceneBounds(destination, out _));
            else
                engine.CameraConstraintsBox = destination;
        }
        // Let the effective bound follow the requested one each update.
        // Jumping the camera ahead of its old limit without a camera pass
        // leaves the prior corridor active regardless of the drain.
        for (int left = 2801; left <= 2976; left++)
        {
            policy?.BeforePlayerUpdate(player);
            camera.SetOrigin((left + 128, 1408), false);
            player.Origin = (left + 126, 1391);
            if (policy != null) Tick(policy);
            policy?.OnCameraUpdated();
            Scan();
            Assert.Equal(left >= 2848, drain.Alive);
        }
        int drainAddress = nativeFollow ? withShutters ? 0x1548 : 0x1518 : 0;
        Assert.Equal(drainAddress, drain.CameraEventSlotAddress);
        if (withShutters)
        {
            Assert.True(gates[0].MarkedToRemove);
            Assert.True(gates[1].Alive);
            Assert.Equal(3, layout.GetMapFrom((3224, 1384)).ID);
        }
        Assert.False(player.InputLocked);
        player.Origin = (3105, 1391);
        Tick(drain);
        Assert.True(player.InputLocked);
        for (int i = 0; i < 224; i++)
        {
            policy?.BeforePlayerUpdate(player);
            Tick(drain);
            if (policy != null) Tick(policy);
            policy?.OnCameraUpdated();
        }
        Assert.False(player.InputLocked);
        Assert.Equal(drainAddress, drain.CameraEventSlotAddress);
        Tick(drain);
        Assert.Equal(0, drain.CameraEventSlotAddress);
        Assert.Equal(1504, drain.GetSurfaceY(player.Origin));
        Assert.Equal(right, policy == null ? engine.CameraConstraintsBox.Right.Floor() : policy.RequestedBounds.MaxX + 256);
        Assert.Equal(2976, policy == null ? engine.CameraConstraintsBox.Left.Floor() : policy.RequestedBounds.MinX);
        bool crossedWhileOpen = false;
        for (int tick = 0; tick < 165; tick++)
        {
            var before = player.Origin;
            policy?.BeforePlayerUpdate(player);
            player.Tick(Keys.RIGHT, animate: true);
            foreach (var gate in gates) Tick(gate);
            if (policy != null) Tick(policy);
            camera.PostThink();
            policy?.OnCameraUpdated();
            Assert.True(player.Origin.X >= before.X, $"X moved back at {tick} from {before} to {player.Origin}.");
            if (withShutters && before.X <= 3224 && player.Origin.X > 3224)
            {
                foreach (int y in new[] { 1368, 1384, 1400 })
                    Assert.Equal(10, layout.GetMapFrom((3224, y)).ID);
                crossedWhileOpen = true;
            }
        }
        Assert.True(player.Origin.X > 3224, $"Failed to reach the far shutter from {player.Origin}.");
        if (withShutters)
        {
            Assert.True(crossedWhileOpen);
            Assert.True(gates[1].MarkedToRemove);
            foreach (int y in new[] { 1368, 1384, 1400 })
                Assert.Equal(3, layout.GetMapFrom((3224, y)).ID);
        }
    }
}
