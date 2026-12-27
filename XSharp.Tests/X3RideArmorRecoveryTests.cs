using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // tools/parity/test_x3_ride_armor_recovery.py. Feed the stage 7 floor
    // correction and contact separately from the velocity integrator.
    [Theory]
    [InlineData(RideArmorModels.Chimera, 54, 3, 222, 1344)]
    [InlineData(RideArmorModels.Kangaroo, 54, 3, 222, 1344)]
    [InlineData(RideArmorModels.Hawk, 14, 1, 128, 192)]
    [InlineData(RideArmorModels.Frog, 52, 2, 34, 1325)]
    public void X3RideArmorLandingAllowsSteeringButWaitsForTheNextIdleJump(
        RideArmorModels model, int touchdown, int correction, int fraction, int storedY)
    {
        var (pilot, armor, step) = PrepareRideArmorExit(model);
        var start = armor.Origin;
        for (int tick = 1; tick < touchdown; tick++)
        {
            step(tick == 1 ? Keys.JUMP : Keys.NONE, tick == 1);
            if (tick <= 2)
                Assert.Equal(FixedSingle.FromSubpixels(tick == 1 ? 0 : -1363), armor.Velocity.Y);
        }
        armor.ApplySolidContact(pilot, Direction.DOWN, 0, -correction);
        step(Keys.NONE, false);
        var floor = start + ExitMotion(model == RideArmorModels.Frog ? 12768 : 0, fraction);
        Assert.Equal(floor, armor.Origin);
        Assert.Equal(ChimeraState.Landing, armor.Phase);
        Assert.Equal(18, armor.CurrentAnimation.CurrentFrame);
        Assert.Equal(18, armor.PilotImage);

        for (int age = 1; age <= 17; age++)
        {
            Keys keys = age is 1 or 5 or 13 or 16 ? Keys.JUMP : Keys.NONE;
            if (age <= 4) keys |= Keys.RIGHT;
            step(keys, age <= 16);
            var phase = age switch { <= 14 => ChimeraState.Landing, 15 => ChimeraState.Idle, _ => ChimeraState.Jumping };
            int image = age switch { < 3 => 0, < 6 => 16, < 10 => 17, < 14 => 16, _ => 0 };
            int dx = System.Math.Min(4, age) * (model == RideArmorModels.Frog ? 64 : 304);
            Assert.Equal(phase, armor.Phase);
            Assert.Equal(floor + ExitMotion(dx, 0), armor.Origin);
            Assert.Equal(FixedSingle.FromSubpixels(age < 17 ? storedY : -1363), armor.Velocity.Y);
            Assert.Equal(image, armor.CurrentAnimation.CurrentFrame);
            Assert.Equal(image, armor.PilotImage);
            Assert.Same(armor, pilot.MountedVehicle);
        }
    }

    [Theory]
    [InlineData(RideArmorModels.Chimera)]
    [InlineData(RideArmorModels.Kangaroo)]
    [InlineData(RideArmorModels.Hawk)]
    [InlineData(RideArmorModels.Frog)]
    public void X3RideArmorGroundDirectionPrecedesJumpAndFirstRightTurnDoesNotMove(RideArmorModels model)
    {
        var (_, armor, step) = PrepareRideArmorExit(model);
        var start = armor.Origin;
        step(Keys.LEFT | Keys.JUMP, true);
        Assert.Equal(ChimeraState.Walking, armor.Phase);
        Assert.Equal(Direction.LEFT, armor.Direction);
        Assert.Equal(start, armor.Origin);
        step(Keys.LEFT, true);
        var moved = start + ExitMotion(model == RideArmorModels.Frog ? -64 : -304, 0);
        Assert.Equal(moved, armor.Origin);
        step(Keys.RIGHT, true);
        Assert.Equal(ChimeraState.Idle, armor.Phase);
        Assert.Equal(Direction.RIGHT, armor.Direction);
        Assert.Equal(moved, armor.Origin);
        step(Keys.RIGHT, true);
        Assert.Equal(ChimeraState.Walking, armor.Phase);
        Assert.Equal(moved, armor.Origin);
        step(Keys.RIGHT | Keys.JUMP, true);
        Assert.Equal(ChimeraState.Jumping, armor.Phase);
        Assert.Equal(moved, armor.Origin);
    }

    [Theory]
    [InlineData(RideArmorModels.Chimera)]
    [InlineData(RideArmorModels.Kangaroo)]
    [InlineData(RideArmorModels.Hawk)]
    public void X3RideArmorDashTakeoffKeepsItsLastStrideWhenThePilotQueuesAnExit(RideArmorModels model)
    {
        var (pilot, armor, step) = PrepareRideArmorExit(model);
        var start = armor.Origin;
        for (int tick = 1; tick <= 3; tick++) step(Keys.DASH, true);
        for (int tick = 4; tick <= 12; tick++) step(tick == 4 ? Keys.JUMP : Keys.NONE, tick == 4);
        Assert.Equal(start + ExitMotion(10240, 0), armor.Origin);
        step(Keys.UP | Keys.JUMP, false);
        var marker = start + ExitMotion(11264, 0);
        Assert.Equal(ChimeraState.Dismounting, armor.Phase);
        Assert.Equal(marker, armor.Origin);
        Assert.Equal(ExitMotion(1024, -1363), armor.Velocity);
        Assert.Equal(18, armor.CurrentAnimation.CurrentFrame);
        Assert.Equal(marker + ExitMotion(19, 35), pilot.Origin);
        step(Keys.JUMP | Keys.LEFT, false);
        Assert.Equal(ChimeraState.Falling, armor.Phase);
        Assert.Equal(marker, armor.Origin);
        Assert.Equal(Vector.NULL_VECTOR, armor.Velocity);
        Assert.Equal(ExitMotion(-885, -1299), pilot.Velocity);
        Assert.Equal(marker + ExitMotion(19 - 885, 35 - 1299), pilot.Origin);
        Assert.True(pilot.AirPresentation is { Image: 23, Ticks: 3 });
    }

    [Theory]
    [InlineData(RideArmorModels.Chimera)]
    [InlineData(RideArmorModels.Kangaroo)]
    [InlineData(RideArmorModels.Hawk)]
    public void X3RideArmorAirborneRightTurnClearsOneStrideBeforeAnExit(RideArmorModels model)
    {
        var (pilot, armor, step) = PrepareRideArmorExit(model);
        var start = armor.Origin;
        for (int tick = 1; tick <= 10; tick++) step(Keys.JUMP, tick == 1);
        step(Keys.JUMP | Keys.RIGHT, false);
        Assert.Equal(start + ExitMotion(304, -2534), armor.Origin);
        step(Keys.JUMP | Keys.LEFT, false);
        Assert.Equal(start + ExitMotion(0, -3705), armor.Origin);
        step(Keys.JUMP | Keys.RIGHT, false);
        Assert.Equal(Direction.RIGHT, armor.Direction);
        Assert.Equal(ExitMotion(0, -1107), armor.Velocity);
        Assert.Equal(start + ExitMotion(0, -4812), armor.Origin);
        step(Keys.RIGHT | Keys.JUMP, false);
        Assert.Equal(start + ExitMotion(304, -5855), armor.Origin);
        Assert.Equal(armor.Origin.RoundToFloor() + ExitMotion(19, 35), pilot.Origin);
    }

    [Theory]
    [InlineData(Direction.NONE, false)]
    [InlineData(Direction.LEFT, false)]
    [InlineData(Direction.RIGHT, false)]
    [InlineData(Direction.UP, false)]
    [InlineData(Direction.DOWN, true)]
    [InlineData(Direction.DOWN | Direction.RIGHT, true)]
    public void X3RideArmorExitUsesResolvedPlatformSupportEvenDuringAscent(Direction contact, bool supported)
    {
        var (pilot, armor, step) = PrepareRideArmorExit(RideArmorModels.Chimera);
        for (int tick = 1; tick <= 12; tick++) step(tick <= 11 ? Keys.JUMP : Keys.NONE, tick == 1);
        step(Keys.UP | Keys.JUMP, false);
        Assert.True(armor.Velocity.Y < 0);
        if (contact != Direction.NONE)
            armor.ApplySolidContact(pilot, contact, contact == Direction.LEFT ? 1 : 0, supported ? -1 : 0);
        var body = armor.Origin;
        step(Keys.JUMP | Keys.RIGHT, false);
        Assert.Equal(supported ? ChimeraState.Opening : ChimeraState.Falling, armor.Phase);
        Assert.Equal(supported ? 0 : 18, armor.CurrentAnimation.CurrentFrame);
        Assert.Equal(body, armor.Origin);
        Assert.Equal(Vector.NULL_VECTOR, armor.Velocity);
        Assert.Equal(body.RoundToFloor() + ExitMotion(19 + 376, 35 - 1299), pilot.Origin);
        Assert.Null(pilot.MountedVehicle);
    }

    [Theory]
    [InlineData(RideArmorModels.Chimera, 0)]
    [InlineData(RideArmorModels.Kangaroo, 0)]
    [InlineData(RideArmorModels.Hawk, 0)]
    [InlineData(RideArmorModels.Hawk, 6)]
    [InlineData(RideArmorModels.Frog, 0)]
    [InlineData(RideArmorModels.Frog, 6)]
    public void X3RideArmorTakeoffTestsTheShotBeforeTheExitChord(RideArmorModels model, int active)
    {
        var (pilot, armor, step) = PrepareRideArmorExit(model);
        for (int tick = 1; tick <= 9; tick++) step(tick < 9 ? Keys.JUMP : Keys.NONE, tick == 1);
        for (int i = 0; i < active; i++)
            engine.Entities.Create<X3RideArmorShot>().Target.Launch(armor, i % 2, engine.X3WeaponPool());
        var origin = armor.Origin;
        step(Keys.UP | Keys.JUMP | Keys.SHOT, false);
        bool ranged = model is RideArmorModels.Hawk or RideArmorModels.Frog;
        Assert.Equal(ranged ? ChimeraState.Jumping : ChimeraState.AirPunch, armor.Phase);
        Assert.Equal(ranged && active == 0 ? 39 : 18, armor.CurrentAnimation.CurrentFrame);
        Assert.Equal(ranged && active == 0 ? 2 : active, engine.Entities.OfType<X3RideArmorShot>().Count());
        Assert.Equal(origin, armor.Origin);
        Assert.Same(armor, pilot.MountedVehicle);
    }

    [Theory]
    [InlineData(RideArmorModels.Hawk)]
    [InlineData(RideArmorModels.Frog)]
    public void X3RideArmorRangedExitKeepsTheAdvancedAirShotUntilTheFirstEmptyFall(RideArmorModels model)
    {
        var (pilot, armor, step) = PrepareRideArmorExit(model);
        for (int tick = 1; tick <= 9; tick++) step(tick == 1 ? Keys.JUMP : Keys.NONE, tick == 1);
        step(Keys.SHOT | Keys.JUMP, false);
        Assert.Equal(39, armor.CurrentAnimation.CurrentFrame);
        step(Keys.NONE, false);
        var position = armor.Origin;
        step(Keys.UP | Keys.JUMP, false);
        Assert.Equal(ChimeraState.Dismounting, armor.Phase);
        int image = model == RideArmorModels.Hawk ? 39 : 40;
        Assert.Equal(image, armor.CurrentAnimation.CurrentFrame);
        Assert.Equal(position, armor.Origin);
        step(Keys.JUMP, false);
        Assert.Null(pilot.MountedVehicle);
        Assert.Equal(image, armor.CurrentAnimation.CurrentFrame);
        Assert.Equal(ChimeraState.Falling, armor.Phase);
        Assert.Equal(position, armor.Origin);
        step(Keys.JUMP, false);
        Assert.Equal(18, armor.CurrentAnimation.CurrentFrame);
        Assert.Equal(position + ExitMotion(0, 64), armor.Origin);
    }

    [Fact]
    public void X3RideArmorEmptyLandingKeepsItsFractionsThroughReboardingAndAnotherJump()
    {
        var (pilot, armor, step) = PrepareRideArmorExit(RideArmorModels.Chimera);
        var start = armor.Origin;
        for (int tick = 1; tick <= 14; tick++) step(tick <= 11 ? Keys.JUMP : Keys.NONE, tick == 1);
        step(Keys.UP | Keys.JUMP, false);
        for (int age = 1; age <= 15; age++) step(Keys.NONE, false);
        armor.ApplySolidContact(pilot, Direction.DOWN, 0, -3);
        step(Keys.NONE, false);
        Assert.Equal(ChimeraState.Opening, armor.Phase);
        Assert.Equal(start + ExitMotion(0, 97), armor.Origin);
        Assert.Equal(ExitMotion(0, 896), armor.Velocity);

        // The native player comes to rest under the hatch before the sensor
        // runs. Supply that contact result while testing the empty slot.
        pilot.Origin = start + ExitMotion(19, 16 * 256 + 227);
        for (int age = 17; age <= 43; age++)
        {
            armor.ApplySolidContact(pilot, Direction.DOWN, 0, 0);
            armor.PreThink();
            armor.DoFrame();
            armor.PostThink();
            int fraction = (97 + System.Math.Min(25, age - 16) * 64) & 255;
            Assert.Equal(start + ExitMotion(0, fraction), armor.Origin);
            Assert.Equal(ExitMotion(0, 64), armor.Velocity);
            Assert.Equal(age < 41 ? ChimeraState.Opening : age < 43 ? ChimeraState.Empty : ChimeraState.Boarding, armor.Phase);
            Assert.Equal(age switch { < 24 => 0, < 32 => 3, < 40 => 2, _ => 1 }, armor.CurrentAnimation.CurrentFrame);
            if (age < 43) Assert.Null(armor.Rider);
        }
        Assert.Same(armor, pilot.MountedVehicle);
        Assert.Equal(start + ExitMotion(19, 227), pilot.Origin);
        for (int age = 44; age <= 63; age++) step(Keys.NONE, true);
        Assert.Equal(ChimeraState.Idle, armor.Phase);
        step(Keys.JUMP, true);
        Assert.Equal(ChimeraState.Jumping, armor.Phase);
        step(Keys.NONE, false);
        Assert.Equal(ExitMotion(0, -1363), armor.Velocity);
        Assert.Equal(start + ExitMotion(0, 161), armor.Origin);
    }

    [Theory]
    [InlineData(false, 64)]
    [InlineData(true, 32)]
    public void X3RideArmorOpeningKeepsFallingWhenThePlatformMovesAway(bool wet, int gravity)
    {
        var (_, armor, step) = PrepareRideArmorExit(wet ? RideArmorModels.Frog : RideArmorModels.Chimera, wet);
        if (wet)
        {
            step(Keys.DASH, true);
            for (int i = 0; i < 3; i++) step(Keys.NONE, false);
        }
        else
        {
            for (int tick = 1; tick <= 14; tick++) step(tick <= 11 ? Keys.JUMP : Keys.NONE, tick == 1);
        }
        step(Keys.UP | Keys.JUMP, false);
        for (int age = 1; age <= 3; age++) step(Keys.NONE, false);
        step(Keys.NONE, true);
        step(Keys.NONE, true);
        Assert.Equal(ChimeraState.Opening, armor.Phase);
        var previous = armor.Origin;
        for (int age = 2; age <= 5; age++)
        {
            step(Keys.NONE, false);
            Assert.Equal(ChimeraState.Opening, armor.Phase);
            Assert.Equal(ExitMotion(0, age * gravity), armor.Velocity);
            Assert.Equal(previous + armor.Velocity, armor.Origin);
            previous = armor.Origin;
        }
    }

    [Theory]
    [InlineData(RideArmorModels.Hawk)]
    [InlineData(RideArmorModels.Frog)]
    public void X3RideArmorRangedJumpKeepsItsLastShotImageUntilAnotherRequest(RideArmorModels model)
    {
        var (pilot, armor, step) = PrepareRideArmorExit(model);
        for (int tick = 1; tick <= 9; tick++) step(Keys.JUMP, tick == 1);
        step(Keys.SHOT | Keys.JUMP, false);
        for (int age = 1; age <= 20; age++)
        {
            step(Keys.JUMP, false);
            int image = age switch { < 2 => 39, < 5 => 40, < 15 => 41, < 17 => 40, _ => 39 };
            Assert.Equal(image, armor.CurrentAnimation.CurrentFrame);
            if (age >= 17) Assert.Equal(39, armor.PilotImage);
        }
        step(Keys.NONE, false);
        step(Keys.UP | Keys.JUMP, false);
        Assert.Equal(ChimeraState.Dismounting, armor.Phase);
        Assert.Equal(39, armor.CurrentAnimation.CurrentFrame);
        step(Keys.JUMP, false);
        Assert.Null(pilot.MountedVehicle);
        Assert.Equal(39, armor.CurrentAnimation.CurrentFrame);
        step(Keys.JUMP, false);
        Assert.Equal(18, armor.CurrentAnimation.CurrentFrame);
    }

    [Theory]
    [InlineData(Direction.DOWN, ChimeraState.Landing, 109)]
    [InlineData(Direction.UP, ChimeraState.Jumping, 64)]
    [InlineData(Direction.BOTH_VERTICAL, ChimeraState.Jumping, 64)]
    public void X3RideArmorFrogTestsCeilingBeforeTheOccupiedLanding(Direction contacts, ChimeraState phase, int vy)
    {
        var (pilot, armor, step) = PrepareRideArmorExit(RideArmorModels.Frog);
        for (int tick = 1; tick <= 32; tick++) step(tick == 1 ? Keys.JUMP : Keys.NONE, tick == 1);
        var before = armor.Origin;
        Assert.Equal(ExitMotion(304, 109), armor.Velocity);
        armor.ApplySolidContact(pilot, contacts, 0, 0);
        step(Keys.NONE, false);
        Assert.Equal(phase, armor.Phase);
        Assert.Equal(ExitMotion(304, vy), armor.Velocity);
        Assert.Equal(phase == ChimeraState.Landing ? before : before + armor.Velocity, armor.Origin);
    }

    [Fact]
    public void X3RideArmorUnoccupiedTouchdownRechecksThePlatformBeforeOpening()
    {
        var (_, armor, step) = PrepareRideArmorExit(RideArmorModels.Chimera);
        for (int tick = 1; tick <= 14; tick++) step(tick <= 11 ? Keys.JUMP : Keys.NONE, tick == 1);
        step(Keys.UP | Keys.JUMP, false);
        for (int age = 1; age <= 3; age++) step(Keys.NONE, false);
        step(Keys.NONE, true);
        Assert.Equal(ChimeraState.Opening, armor.Phase);
        var body = armor.Origin;
        step(Keys.NONE, false);
        Assert.Equal(ChimeraState.Falling, armor.Phase);
        Assert.Equal(18, armor.CurrentAnimation.CurrentFrame);
        Assert.Equal(body, armor.Origin);
        Assert.Equal(ExitMotion(0, -476), armor.Velocity);
        step(Keys.NONE, false);
        Assert.Equal(body + ExitMotion(0, 64), armor.Origin);
        Assert.Equal(ExitMotion(0, 64), armor.Velocity);
    }
}
