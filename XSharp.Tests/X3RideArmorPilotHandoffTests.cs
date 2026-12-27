using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // $03:A170 clears +$6B before $04:81E4 can suppress an alternating
    // submission. Both $03:A178 and $03:A1F8 explicitly restore +$0E.
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void X3RideArmorReboardingClearsTheOldBlinkWithoutChangingGodMode(bool station, bool godMode)
    {
        var (pilot, armor, step) = PrepareRideArmorExit(RideArmorModels.Chimera);
        pilot.DismountVehicle(Vector.NULL_VECTOR);
        pilot.GodMode = godMode;
        pilot.MakeInvincible(60, blink: true);
        pilot.InvisibleOnNextFrame = true;
        if (station)
        {
            Assert.True(armor.DeployAtStation(pilot, RideArmorModels.Hawk, armor.Origin));
            armor.StationHeld = false;
        }
        else
        {
            // Keep the player inside the open hatch until the sensor runs.
            for (int tick = 1; tick <= 27; tick++)
            {
                armor.ApplySolidContact(pilot, Direction.DOWN, 0, 0);
                armor.PreThink();
                armor.DoFrame();
                armor.PostThink();
            }
            Assert.Equal(ChimeraState.Boarding, armor.Phase);
        }
        Assert.Same(armor, pilot.MountedVehicle);
        Assert.NotNull(armor.PilotImage);
        Assert.False(pilot.Visible);
        Assert.False(pilot.Blinking);
        Assert.False(pilot.InvisibleOnNextFrame);
        Assert.True(pilot.Invincible);
        Assert.Equal(godMode, pilot.GodMode);

        if (!station)
            for (int tick = 0; tick < 20; tick++) step(Keys.NONE, true);
        step(Keys.UP | Keys.JUMP, true);
        step(Keys.JUMP, true);
        Assert.Null(armor.PilotImage);
        Assert.True(pilot.Visible);
        Assert.False(pilot.Blinking);
        Assert.False(pilot.InvisibleOnNextFrame);
        Assert.True(pilot.AirPresentation is { Image: 23, Ticks: 3 });
        Assert.Equal(godMode, pilot.GodMode);
        pilot.Invincible = false;
        Assert.Equal(godMode, pilot.IsDamageImmune);
    }

    [Fact]
    public void X3RideArmorSwimmingEntryAndHeldJumpDoNotConsumeASecondEdge()
    {
        var (pilot, armor, step) = PrepareRideArmorExit(RideArmorModels.Frog, wet: true);
        const Keys held = Keys.UP | Keys.JUMP;
        step(Keys.DASH | Keys.SHOT | held, true);
        Assert.Equal(ChimeraState.Swimming, armor.Phase);
        Assert.Empty(engine.Entities.OfType<X3RideArmorShot>());
        step(held, false);
        step(held | Keys.SHOT, false);
        step(held | Keys.SHOT, false);
        Assert.Equal(ChimeraState.Swimming, armor.Phase);
        Assert.Same(armor, pilot.MountedVehicle);
        Assert.Equal(2, engine.Entities.OfType<X3RideArmorShot>().Count());
        step(Keys.UP, false);
        step(held, false);
        Assert.Equal(ChimeraState.Dismounting, armor.Phase);
        Assert.Equal(2, engine.Entities.OfType<X3RideArmorShot>().Count());
    }

    // $03:986D..9882 tests the count once, launches both torpedoes
    // when admitted, then tests Up + Jump even when the volley failed.
    [Theory]
    [InlineData(0, 2)]
    [InlineData(5, 7)]
    [InlineData(6, 6)]
    public void X3RideArmorSwimmingShotPrecedesTheExitOnTheSameEdge(int active, int expected)
    {
        var (pilot, armor, step) = PrepareRideArmorExit(RideArmorModels.Frog, wet: true);
        step(Keys.DASH, true);
        for (int i = 0; i < 3; i++) step(Keys.NONE, false);
        Assert.Equal(ChimeraState.Swimming, armor.Phase);
        for (int i = 0; i < active; i++)
            engine.Entities.Create<X3RideArmorShot>().Target.Launch(armor, i % 2, engine.X3WeaponPool());
        var origin = armor.Origin;
        int image = armor.CurrentAnimation.CurrentFrame;
        step(Keys.UP | Keys.JUMP | Keys.SHOT, false);
        var shots = engine.Entities.OfType<X3RideArmorShot>().ToArray();
        Assert.Equal(expected, shots.Length);
        Assert.Equal(ChimeraState.Dismounting, armor.Phase);
        Assert.Equal(origin, armor.Origin);
        Assert.Equal(image, armor.CurrentAnimation.CurrentFrame);
        Assert.Same(armor, pilot.MountedVehicle);

        step(Keys.JUMP | Keys.SHOT, false);
        Assert.Null(armor.Rider);
        Assert.Null(pilot.MountedVehicle);
        Assert.Equal(ChimeraState.Falling, armor.Phase);
        Assert.Equal(expected, engine.Entities.OfType<X3RideArmorShot>().Count());
        Assert.All(shots, shot =>
        {
            Assert.Same(armor, shot.Launcher);
            Assert.Same(pilot, shot.Shooter);
        });
    }
}
