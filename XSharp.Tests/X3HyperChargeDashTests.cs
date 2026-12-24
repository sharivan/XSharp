using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Gameplay.X3;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, false, false)]
    [InlineData(false, false, true)]
    [InlineData(false, true, false)]
    [InlineData(false, true, true)]
    [InlineData(true, false, false)]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    [InlineData(true, true, true)]
    public void HyperChargeDashUsesTheX3NeonRuleAndRetiresTheDash(bool second, bool upward, bool enabled)
    {
        var player = HyperPlayer();
        engine.EquipArmor(ArmorParts.Legs, new(upward ? OriginalGame.X3 : OriginalGame.X2, upward));
        Assert.True(engine.TrySetWeaponEnergy(BaseEngine.HyperChargeWeaponId, X3HyperChargeControl.Capacity));
        if (second)
        {
            // Holding Shot across initialization starts a pair without buffering its second shot.
            TickOnlyWeaponInput(player, Keys.SHOT);
            TickOnlyWeaponInput(player, Keys.SHOT);
            Assert.True(player.NativeArmFiringState.Active);
            for (int i = 0; i < 64 && player.NativeArmFiringState.Active; i++)
                TickOnlyWeaponInput(player, Keys.NONE);
            Assert.False(player.NativeArmFiringState.Active);
            Assert.Equal(0, player.NativeBusterChargeState.FirstStored);
            Assert.Equal(2, player.NativeBusterChargeState.SecondStored);
        }
        else
        {
            TickOnlyWeaponInput(player, Keys.NONE);
            Assert.Equal(2, player.HyperChargeState.Phase);
        }

        player.ClearFloorContact();
        player.Fall();
        player.Origin = (128, 320);
        player.Direction = Direction.RIGHT;
        player.Velocity = (0, FixedSingle.FromSubpixels(192));
        player.SetAirSpeed(engine.PlayerPhysics.WalkingSpeed);
        player.Tick(Keys.DASH | (upward ? Keys.UP : Keys.RIGHT));
        Assert.True(player.AirDashing);
        Assert.Equal(upward, player.ArmorAirDashState.Upward);
        if (!second)
        {
            // Steering on the next update ends recovery before the weapon input is dispatched.
            player.Tick(Keys.NONE);
            Assert.True(player.RecoveringAirDash);
        }

        var console = ConsoleForTest();
        Execute(console, "sv_x2_neon_jump " + (enabled ? "0" : "1"));
        Execute(console, "sv_x3_neon_jump_horizontal " + (upward != enabled ? "1" : "0"));
        Execute(console, "sv_x3_neon_jump_up " + (upward == enabled ? "1" : "0"));

        var origin = player.Origin;
        player.Tick(Keys.RIGHT | Keys.JUMP | Keys.SHOT | (second ? Keys.DASH : Keys.NONE));
        var firing = player.NativeArmFiringState;
        Assert.True(firing.Active);
        Assert.Equal(second, firing.Second);
        Assert.Equal(upward, firing.UpwardDash);
        Assert.False(player.AirDashing);
        Assert.False(player.RecoveringAirDash);
        Assert.Equal(enabled ? FixedSingle.FromSubpixels(-0x553) : FixedSingle.ZERO, player.Velocity.Y);
        Assert.Equal(origin, player.Origin);
        Assert.NotEqual(0, firing.PendingSelector);
    }
}
