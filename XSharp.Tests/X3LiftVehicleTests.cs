using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Objects;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (VerticalLift Lift, RideArmor Armor, Player Player) PrepareVehicleLift(bool mounted, int travel = 280)
    {
        var lift = PrepareLiftImport(false, new Vector(120, 136));
        PrepareFacingSprite<VerticalLiftMotor>(nameof(VerticalLiftMotor), "Original", 5);
        PrepareArmorContent();
        var player = Target();
        player.Origin = (20.125, 24.875);
        lift.Spawn();
        FinishSpawn(lift);
        lift.Travel = travel;
        lift.RequiresProgress = false;
        lift.KillOnOffscreen = false;
        var armor = engine.Entities.Create<RideArmor>(new { Origin = new Vector(120.25, 96.5) }).Target;
        armor.Spawn();
        FinishSpawn(armor);
        if (mounted) Assert.True(armor.TryMount(player));
        return (lift, armor, player);
    }

    private static void TickVehicleLift(VerticalLift lift)
    {
        lift.PreThink();
        lift.DoFrame();
    }

    [Theory]
    [InlineData(false, 280)]
    [InlineData(true, 280)]
    [InlineData(false, -624)]
    [InlineData(true, -624)]
    public void X3LiftVehicleCanBoardAndKeepItsFractions(bool mounted, int travel)
    {
        var (lift, armor, player) = PrepareVehicleLift(mounted, travel);
        var initial = player.Origin;
        for (int i = 0; i < 20; i++)
        {
            TickVehicleLift(lift);
            Assert.True(lift.InTransit);
            Assert.True(armor.Landed);
            Assert.Equal(Direction.NONE, lift.GetPlayerSolidContact(player).BlockingSides);
            int offset = travel > 0 ? i * 240 / 256 : -((System.Math.Max(0, i - 1) * 240 + 255) / 256);
            Assert.Equal(new Vector(120.25, 96.5 + offset), armor.Origin);
            Assert.Equal(mounted ? initial + (0, offset) : initial, player.Origin);
        }
        armor.Origin += (48, 0);
        TickVehicleLift(lift);
        Assert.False(armor.Landed);
    }

    [Theory]
    [InlineData(false, -47, -40, 0, 0, true)]
    [InlineData(true, 48, -40, 0, 0, false)]
    [InlineData(false, 0, -41, 0, 0, false)]
    [InlineData(true, 0, -35, 0, -2, true)]
    [InlineData(false, 0, -33, 6, 0, false)]
    [InlineData(false, -45, 0, -2, 0, false)]
    [InlineData(false, 0, 39, 0, 0, false)]
    [InlineData(true, 0, 39, 0, 3, false)]
    public void X3LiftVehicleUsesTheActiveTerrainShape(bool mounted, int x, int y, int pushX, int pushY, bool starts)
    {
        var (lift, armor, _) = PrepareVehicleLift(mounted);
        var origin = lift.Origin + (x, y);
        armor.Origin = origin;
        TickVehicleLift(lift);
        Assert.Equal(origin + (pushX, pushY), armor.Origin);
        Assert.Equal(starts, lift.InTransit);
    }

    [Fact]
    public void X3LiftVehicleRestingArmorRetainsSupportWhileLockedAndLosesItOnRemoval()
    {
        var (lift, armor, _) = PrepareVehicleLift(false);
        lift.Locked = true;
        for (int i = 0; i < 4; i++)
        {
            TickVehicleLift(lift);
            armor.PreThink();
            armor.DoFrame();
            Assert.True(armor.Landed);
            Assert.Equal(RideArmorState.Empty, armor.Control.State);
            Assert.False(lift.InTransit);
        }
        lift.Kill();
        Assert.False(armor.Landed);
        armor.PreThink();
        armor.DoFrame();
        Assert.Equal(RideArmorState.Fall, armor.Control.State);
    }

    [Fact]
    public void X3LiftVehicleIgnoresOverheatingArmorEvenWhenMounted()
    {
        var (lift, armor, _) = PrepareVehicleLift(true);
        armor.Control.TakeDamage(16);
        TickVehicleLift(lift);
        Assert.False(lift.InTransit);
    }
}
