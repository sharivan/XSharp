using XSharp.Enemies.X1;
using XSharp.Engine.Demos;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void IntroCarrierApproachRequestsTheFullRegionBeforeItsFirstEffectiveEdge()
    {
        var carrier = PrepareCarrierImport(false);
        var camera = engine.Camera;
        var limits = new Box(0, 256, 7168, 224);
        var request = new Box(6976, 256, 704, 224);
        engine.CameraConstraintsBox = limits;
        camera.SetOrigin((7008, 384), false);
        engine.Player.Origin = new Vector(7008, 436);
        SpawnImportedActor(carrier);
        Box? Requested() => MovieSceneTrace.X1CameraRequest([carrier], engine.CameraConstraintsBox, camera);
        Assert.Null(Requested());
        AdvanceImportedCarrier(carrier);
        Assert.Equal(limits, engine.CameraConstraintsBox);
        Assert.Equal(request, Requested());
        camera.SetOrigin((7009, 384), false);
        AdvanceImportedCarrier(carrier);
        Assert.Equal(new Box(6883, 256, 797, 224), engine.CameraConstraintsBox);
        Assert.Equal(request, Requested());
        engine.CameraConstraintsBox = limits;
        Assert.Null(Requested());
        carrier.OnCameraUpdated();
        Assert.Equal(limits, engine.CameraConstraintsBox);
    }

    [Fact]
    public void IntroCarrierPanPublishesBothLimitsAfterFollowingWithoutMovingTwice()
    {
        var ram = CarrierRam(true);
        var carrier = PrepareCarrierImport(true);
        var camera = engine.Camera;
        var slots = RoadAttackerCarrier.EnemySlots(engine);
        engine.Player.AlignX1LogicClock(ram[0xB9C]);
        Assert.True(RoadAttackerCarrier.TryImportCarrier(engine, slots, ram, SpawnImportedActor));
        Box? Requested() => MovieSceneTrace.X1CameraRequest([carrier], engine.CameraConstraintsBox, camera);
        Assert.Equal(new Box(7286, 256, 256, 224), Requested());
        Assert.Equal(new Box(7212, 256, 330, 224), engine.CameraConstraintsBox);
        for (int tick = 0; tick < 38; tick++)
            AdvanceImportedCarrier(carrier);
        engine.NoCameraConstraints = camera.NoConstraints = false;
        camera.FocusOn = engine.Player;
        camera.PostThink();
        Assert.Equal(7286, camera.FollowSnapshot.Left);

        carrier.Motion.Step = 14;
        engine.Player.Origin = new Vector(7331, 436);
        carrier.CenterOnPlayer();
        Assert.Equal(new Box(7203, 256, 256, 224), Requested());
        camera.PostThink();
        carrier.OnCameraUpdated();
        Assert.Equal(7286, camera.Left.Floor());
        Assert.Equal(new Box(7284, 256, 256, 224), engine.CameraConstraintsBox);
        Assert.Equal(7284, camera.FollowSnapshot.Left);
        Assert.Equal(7284, camera.FollowSnapshot.Right);
        Assert.Equal(new Box(7203, 256, 256, 224), Requested());

        var owned = engine.CameraConstraintsBox;
        engine.CameraConstraintsBox = new Box(7284, 256, 264, 224);
        Assert.Null(Requested());
        carrier.OnCameraUpdated();
        engine.CameraConstraintsBox = owned;
        Assert.Null(Requested());
    }

    [Fact]
    public void IntroCarrierCannotReclaimAnExpiredStationaryPinWhenTheMapReturnsToTheSameEdges()
    {
        var ram = CarrierRam(true);
        var carrier = PrepareCarrierImport(true);
        var slots = RoadAttackerCarrier.EnemySlots(engine);
        engine.Player.AlignX1LogicClock(ram[0xB9C]);
        Assert.True(RoadAttackerCarrier.TryImportCarrier(engine, slots, ram, SpawnImportedActor));
        for (int tick = 0; tick < 38; tick++)
            AdvanceImportedCarrier(carrier);

        Box? Requested() => MovieSceneTrace.X1CameraRequest([carrier], engine.CameraConstraintsBox, engine.Camera);
        var pinned = new Box(7286, 256, 256, 224);
        var external = new Box(7168, 256, 512, 224);
        Assert.Equal(pinned, Requested());
        engine.CameraConstraintsBox = external;
        Assert.Null(Requested());
        engine.CameraConstraintsBox = pinned;
        Assert.Equal(pinned, Requested()); // A diagnostic read does not relinquish the lock.

        engine.CameraConstraintsBox = external;
        carrier.OnCameraUpdated();
        engine.CameraConstraintsBox = pinned;
        Assert.Null(Requested());
        carrier.Motion.Step = 14;
        carrier.CenterOnPlayer();
        carrier.OnCameraUpdated();
        Assert.Equal(pinned, engine.CameraConstraintsBox);
        carrier.Kill();
        Assert.Equal(pinned, engine.CameraConstraintsBox);
    }

    [Fact]
    public void IntroCarrierPreviousScrollConsumesThePrecedingArrivalPulseOnce()
    {
        var ram = CarrierRam(false);
        var carrier = PrepareCarrierImport(false);
        var camera = engine.Camera;
        var slots = RoadAttackerCarrier.EnemySlots(engine);
        engine.Player.AlignX1LogicClock(ram[0xB9C]);
        Assert.True(RoadAttackerCarrier.TryImportCarrier(engine, slots, ram, SpawnImportedActor));
        Assert.Equal(new Vector(3, 0), carrier.CameraShakeOffset);
        var initial = camera.LeftTop;
        AdvanceImportedCarrier(carrier);
        camera.PostThink();
        Assert.Equal(initial + new Vector(3, 0), camera.PreviousScroll);
        Assert.Equal(initial, camera.LeftTop);
        Assert.Equal(Vector.NULL_VECTOR, carrier.CameraShakeOffset);
        AdvanceImportedCarrier(carrier);
        camera.PostThink();
        Assert.Equal(initial, camera.PreviousScroll);
        Assert.Equal(new Vector(3, 0), carrier.CameraShakeOffset);
    }
}
