using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private void HitArmorBeforeExit(ChimeraRideArmor armor, int sign)
    {
        var attacker = engine.Entities.Create<ChimeraRideArmor>().Target;
        attacker.Alive = true;
        attacker.Origin = armor.Origin + (-5 * sign, 0);
        attacker.Hurt(armor, 1);
        Assert.Equal(31, armor.Health.Floor());
        Assert.Equal(0x79, armor.DamageCooldown);
    }

    // test_x3_vehicle_controls.py checks the occupied $18/01 with +$0B=$42.
    // $03:9DB9 accepts the chord before Shot, support and the recoil gate.
    // $03:A554 applies the remaining kick after the selected action.
    [Theory]
    [InlineData(RideArmorModels.Kangaroo, 1, true)]
    [InlineData(RideArmorModels.Kangaroo, -1, false)]
    [InlineData(RideArmorModels.Hawk, -1, true)]
    public void X3RideArmorRecoilExitSeparatesBeforeTheNextKickStep(
        RideArmorModels model, int sign, bool holdJump)
    {
        var (pilot, armor, step) = PrepareRideArmorExit(model);
        step(Keys.NONE, false);
        step(Keys.NONE, false);
        Assert.Equal(ChimeraState.Falling, armor.Phase);
        var start = armor.Origin;
        HitArmorBeforeExit(armor, sign);

        step(Keys.NONE, false);
        Assert.Equal(start, armor.Origin);
        Assert.Equal(ExitMotion(sign * 256, 0), armor.Velocity);
        step(Keys.UP | Keys.JUMP | Keys.SHOT, false);
        Assert.Equal(ChimeraState.Dismounting, armor.Phase);
        Assert.Same(armor, pilot.MountedVehicle);
        Assert.NotNull(armor.PilotImage);
        Assert.Empty(engine.Entities.OfType<X3RideArmorShot>());
        var request = start + ExitMotion(sign * 192, 64);
        Assert.Equal(request, armor.Origin);
        Assert.Equal(ExitMotion(sign * 192, 64), armor.Velocity);
        var seat = request.RoundToFloor() + ExitMotion(19, 35);
        Assert.Equal(seat, pilot.Origin);

        step(holdJump ? Keys.LEFT | Keys.JUMP : Keys.NONE, false);
        Assert.Null(armor.Rider);
        Assert.Null(armor.PilotImage);
        Assert.Null(pilot.MountedVehicle);
        Assert.True(pilot.Visible && !pilot.InputLocked);
        Assert.Equal(ChimeraState.Falling, armor.Phase);
        var body = request + ExitMotion(sign * 128, 128);
        Assert.Equal(body, armor.Origin);
        Assert.Equal(ExitMotion(sign * 128, 128), armor.Velocity);
        Assert.Equal(0x76, armor.DamageCooldown);
        var launch = holdJump ? ExitMotion(-376, -1299) : ExitMotion(0, 64);
        Assert.Equal(launch, pilot.Velocity);
        Assert.Equal(seat + launch, pilot.Origin);
        Assert.Equal(holdJump, pilot.NormalJumping);
        Assert.True(holdJump ? pilot.AirPresentation is { Image: 23, Ticks: 3 }
                             : pilot.AirPresentation is { Image: 25, Ticks: 3 });

        // The first empty $18 clears both velocities and horizontal acceleration.
        step(holdJump ? Keys.JUMP : Keys.NONE, false);
        Assert.Equal(body + ExitMotion(0, 64), armor.Origin);
        Assert.Equal(ExitMotion(0, 64), armor.Velocity);
        Assert.Equal(18, armor.CurrentAnimation.CurrentFrame);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3RideArmorRecoilExitSurvivesAHitAfterTheRequest(bool supportOnRelease)
    {
        var (pilot, armor, step) = PrepareRideArmorExit(RideArmorModels.Kangaroo);
        step(Keys.NONE, false);
        step(Keys.NONE, false);
        step(Keys.UP | Keys.JUMP, false);
        Assert.Equal(ChimeraState.Dismounting, armor.Phase);
        var seat = pilot.Origin;
        HitArmorBeforeExit(armor, 1);

        // A hit after the input check cannot retract action $16. Its first
        // visit checks the current support even when +$0B bit 1 is set.
        step(Keys.JUMP, supportOnRelease);
        Assert.Null(pilot.MountedVehicle);
        Assert.Null(armor.Rider);
        Assert.Equal(seat + ExitMotion(0, -1299), pilot.Origin);
        Assert.Equal(ExitMotion(256, 0), armor.Velocity);
        Assert.Equal(supportOnRelease ? ChimeraState.Opening : ChimeraState.Falling, armor.Phase);
        if (!supportOnRelease)
        {
            step(Keys.JUMP, false);
            Assert.Equal(ExitMotion(0, 64), armor.Velocity);
            return;
        }

        // $03:9D6E skips the ordinary integrator while still advancing $0A.
        Assert.Equal(0, armor.CurrentAnimation.CurrentFrame);
        for (int age = 2; age <= 8; age++)
        {
            step(Keys.JUMP, true);
            Assert.Equal(age < 8 ? 0 : 3, armor.CurrentAnimation.CurrentFrame);
        }
    }

    [Theory]
    [InlineData(RideArmorModels.Chimera)]
    [InlineData(RideArmorModels.Kangaroo)]
    [InlineData(RideArmorModels.Frog)]
    public void X3RideArmorRecoilExitStillNeedsANewJumpDuringAscent(RideArmorModels model)
    {
        var (pilot, armor, step) = PrepareRideArmorExit(model);
        for (int tick = 1; tick <= 11; tick++) step(Keys.JUMP, tick == 1);
        HitArmorBeforeExit(armor, 1);
        step(Keys.UP | Keys.JUMP, false);
        Assert.Equal(ChimeraState.Jumping, armor.Phase);
        step(Keys.UP, false);
        step(Keys.UP | Keys.JUMP, false);
        Assert.Equal(ChimeraState.Dismounting, armor.Phase);
        Assert.Same(armor, pilot.MountedVehicle);
        step(Keys.JUMP | Keys.RIGHT, false);
        Assert.Null(pilot.MountedVehicle);
        Assert.Equal(ExitMotion(376, -1299), pilot.Velocity);
        Assert.Equal(ChimeraState.Falling, armor.Phase);
    }

    [Theory]
    [InlineData(RideArmorModels.Kangaroo)]
    [InlineData(RideArmorModels.Hawk)]
    [InlineData(RideArmorModels.Frog)]
    public void X3RideArmorRecoilExitPreservesShotPriorityAtTakeoff(RideArmorModels model)
    {
        var (pilot, armor, step) = PrepareRideArmorExit(model);
        for (int tick = 1; tick <= 9; tick++) step(tick == 1 ? Keys.JUMP : Keys.NONE, tick == 1);
        var start = armor.Origin;
        HitArmorBeforeExit(armor, 1);
        step(Keys.UP | Keys.JUMP | Keys.SHOT, false);
        bool melee = model == RideArmorModels.Kangaroo;
        Assert.Equal(melee ? ChimeraState.AirPunch : ChimeraState.Jumping, armor.Phase);
        Assert.Equal(melee ? 0 : 2, engine.Entities.OfType<X3RideArmorShot>().Count());
        Assert.Same(armor, pilot.MountedVehicle);
        Assert.Equal(start, armor.Origin);
        Assert.Equal(ExitMotion(256, 0), armor.Velocity);
    }

    [Fact]
    public void X3RideArmorRecoilExitKeepsTheDashMarkerStrideAndSpeedClass()
    {
        var (pilot, armor, step) = PrepareRideArmorExit(RideArmorModels.Chimera);
        for (int tick = 1; tick <= 3; tick++) step(Keys.DASH, true);
        for (int tick = 4; tick <= 12; tick++) step(tick == 4 ? Keys.JUMP : Keys.NONE, tick == 4);
        var marker = armor.Origin + ExitMotion(1024, 0);
        HitArmorBeforeExit(armor, -1);
        step(Keys.UP | Keys.JUMP, false);
        Assert.Equal(ChimeraState.Dismounting, armor.Phase);
        Assert.Equal(marker, armor.Origin);
        Assert.Equal(ExitMotion(-256, 0), armor.Velocity);
        Assert.Equal(marker + ExitMotion(19, 35), pilot.Origin);
        step(Keys.JUMP | Keys.LEFT, false);
        Assert.Null(armor.Rider);
        Assert.Equal(ExitMotion(-885, -1299), pilot.Velocity);
        Assert.Equal(marker + ExitMotion(19 - 885, 35 - 1299), pilot.Origin);
        Assert.Equal(marker + ExitMotion(-192, 64), armor.Origin);
    }

    [Fact]
    public void X3RideArmorRecoilExitLetsTheWetFrogFireBeforeReleasing()
    {
        var (pilot, armor, step) = PrepareRideArmorExit(RideArmorModels.Frog, wet: true);
        step(Keys.DASH, true);
        step(Keys.NONE, false);
        HitArmorBeforeExit(armor, 1);
        var start = armor.Origin;
        step(Keys.UP | Keys.JUMP | Keys.SHOT, false);
        Assert.Equal(ChimeraState.Dismounting, armor.Phase);
        Assert.Equal(2, engine.Entities.OfType<X3RideArmorShot>().Count());
        Assert.Same(armor, pilot.MountedVehicle);
        step(Keys.JUMP | Keys.RIGHT, false);
        Assert.Null(pilot.MountedVehicle);
        Assert.Equal(ExitMotion(885, -1299), pilot.Velocity);
        Assert.Equal(start + ExitMotion(192, 32), armor.Origin);
        step(Keys.JUMP, false);
        Assert.Equal(start + ExitMotion(192, 64), armor.Origin);
        Assert.Equal(ExitMotion(0, 32), armor.Velocity);
    }
}
