using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(3.75, false)]
    [InlineData(4.00, true)]
    [InlineData(195.75, true)]
    [InlineData(196.00, false)]
    public void ArmorSoldierAlertSamplesIntegerPixelsWithInclusiveLeftAndExclusiveRight(double playerX, bool alerted)
    {
        PrepareArmorContent();
        var player = Target();
        var soldier = SpawnSoldier();
        soldier.Origin = (100.75, 100);
        player.Origin = (playerX, 100);

        StepArmorSoldier(soldier);
        player.Origin = (230, 100);
        for (int i = 0; i < 59; i++)
            StepArmorSoldier(soldier);
        Assert.Equal(0, soldier.NativeState);
        StepArmorSoldier(soldier);
        Assert.Equal(alerted ? 2 : 0, soldier.NativeState);
    }

    [Theory]
    [InlineData(99.75, Direction.LEFT, -1)]
    [InlineData(100.25, Direction.RIGHT, 1)]
    public void ArmorSoldierFinishesBoardingJumpWhenXStealsTheArmorInFlight(double vehicleX, Direction facing, int dx)
    {
        PrepareArmorContent();
        Floor();
        var player = Target();
        var soldier = SpawnSoldier();
        soldier.Origin = (100.75, 172);
        var vehicle = Assert.Single(engine.Entities.OfType<RideArmor>());
        vehicle.CreateResources();
        vehicle.NotifySpawn();
        vehicle.PostSpawn();
        vehicle.Origin = (vehicleX, 40);

        soldier.Health = 2;
        StepArmorSoldier(soldier);
        Assert.Equal(2, soldier.NativeState);
        var start = soldier.Origin;
        StepArmorSoldier(soldier);
        var launch = new Vector(dx, FixedSingle.FromSubpixels(-0x4C0));
        Assert.Equal(facing, soldier.Direction);
        Assert.Equal(launch, soldier.Velocity);
        Assert.Equal(start + launch, soldier.Origin);

        player.Origin = vehicle.Origin;
        Assert.True(vehicle.TryMount(player));
        StepArmorSoldier(soldier);
        Assert.Equal(2, soldier.NativeState);
        Assert.Equal(new Vector(dx, FixedSingle.FromSubpixels(-0x480)), soldier.Velocity);
        for (int i = 0; i < 60 && soldier.NativeState == 2; i++)
            StepArmorSoldier(soldier);
        Assert.Equal(0x14, soldier.NativeState);
        Assert.True(soldier.Landed);
        Assert.False(soldier.Armored);
        Assert.Same(vehicle, player.MountedVehicle);
        Assert.False(vehicle.MarkedToRemove);
    }

    private static void StepArmorSoldier(ArmorSoldier soldier)
    {
        soldier.PreThink();
        soldier.DoFrame();
        soldier.PostThink();
    }
}
