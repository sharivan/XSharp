using System.Text.Json;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    public sealed class EncounterOwner : Entity
    {
        internal void Prepare() => Alive = true;
        protected override Box GetHitbox() => Box.EMPTY_BOX;
    }

    [Theory]
    [InlineData(2, 0x31, 1, 0)]
    [InlineData(3, 0x32, 2, 4)]
    public void X1EncounterRequestRetainsTheOutgoingFiringCellForOnePlayerVisit(
        int age, byte image, byte ticks, int index)
    {
        var player = X1TransitionPlayer();
        engine.HealthCapacity = 16;
        player.Health = 2;
        var owner = engine.Entities.Create<EncounterOwner>().Target;
        owner.Prepare();
        player.Tick(Keys.RIGHT, true);
        for (int i = 1; i <= age; i++)
            player.Tick(Keys.RIGHT | (i == 1 ? Keys.SHOT : Keys.NONE), true);
        var outgoing = new Player.X1AirPose(image, ticks, "Shooting", index);
        Assert.Equal(outgoing, player.X1PreWalkFiringPresentation);
        var at = player.Origin;
        var velocity = player.ControllerVelocity;

        player.BeginEncounterHold(owner);
        Assert.True(player.IsEncounterHeldBy(owner) && player.Standing);
        Assert.False(player.Shooting);
        Assert.Null(player.X1BusterPoseTimer);
        Assert.Null(player.X1StandPresentation);
        Assert.Equal(outgoing, player.X1PreWalkFiringPresentation);
        Assert.Equal(outgoing, player.X1PreWalkFiringPresentation);
        Assert.Equal(velocity, player.ControllerVelocity);

        player.Tick(Keys.RIGHT, true);
        Assert.Null(player.X1PreWalkFiringPresentation);
        Assert.Equal(new Player.X1StandPose(0, 80, "Stand", 0, 0xA378), player.X1StandPresentation);
        player.Tick(Keys.RIGHT, true);
        Assert.Equal((byte)79, player.X1StandPresentation!.Value.Ticks);
        Assert.Equal(at, player.Origin);
    }
}

public partial class CommonEnemyIntegrationTests
{
    private static string? CarrierHoldTrace(RoadAttackerCarrier carrier)
    {
        var state = ((IMovieActorState)carrier).DescribeMovieActor();
        var json = JsonSerializer.SerializeToElement(state);
        return json.TryGetProperty("playerHold", out var hold) ? hold.GetString() : null;
    }

    [Fact]
    public void X1CarrierHandoffReportsTheActualOwnerAcrossTheCameraRequest()
    {
        var ram = CarrierRam(false);
        var carrier = PrepareCarrierImport(false);
        var slots = RoadAttackerCarrier.EnemySlots(engine);
        Assert.True(RoadAttackerCarrier.TryImportCarrier(engine, slots, ram, SpawnImportedActor));
        Assert.Null(CarrierHoldTrace(carrier));
        carrier.VehicleRetired();
        carrier.VehicleRetired();
        carrier.Motion.Phase = 10;
        carrier.Motion.Step = 2;
        AdvanceImportedCarrier(carrier);
        Assert.True(engine.Player.IsEncounterHeldBy(carrier));
        Assert.Equal("Request", CarrierHoldTrace(carrier));
        AdvanceImportedCarrier(carrier);
        Assert.Equal("Waiting", CarrierHoldTrace(carrier));
        engine.Player.EndEncounterHold(carrier);
        Assert.Null(CarrierHoldTrace(carrier));
    }

    [Fact]
    public void X1CarrierHandoffRestoresAnInitializedWaitWithoutAnotherRequest()
    {
        var carrier = PrepareCarrierImport(true);
        var slots = RoadAttackerCarrier.EnemySlots(engine);
        Assert.True(RoadAttackerCarrier.TryImportCarrier(engine, slots, CarrierRam(true), SpawnImportedActor));
        Assert.Equal("Waiting", CarrierHoldTrace(carrier));
    }
}
