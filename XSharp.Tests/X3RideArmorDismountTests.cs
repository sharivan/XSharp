using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private (Probe Pilot, ChimeraRideArmor Armor, Action<Keys, bool> Step) PrepareRideArmorExit(RideArmorModels model)
    {
        var pilot = PrepareFrostShield();
        PrepareRideArmorSprites();
        pilot.CapturePhysics(PlayerPhysicsProfile.MegaManX3);
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX3;
        engine.Camera.LeftTop = Vector.NULL_VECTOR;
        pilot.Origin = new Vector(128, 159) + ExitMotion(19, 35);
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var sequence = engine.GetSpriteSheetByName(nameof(ChimeraRideArmor)).GetFrameSequence(model.ToString());
        for (int i = 16; i < 54; i++)
            sequence.AddFrame(new Box(0, 0, 8, 8), Box.EMPTY_BOX, 1, false);
        using var source = GetType().Assembly.GetManifestResourceStream("Objects/X3/RideArmor.bin");
        typeof(BaseEngine).GetProperty("RideArmorScripts", flags)!.SetValue(engine, new RideArmorArt(source!).Scripts);
        var armor = engine.Entities.Create<ChimeraRideArmor>().Target;
        armor.Alive = true;
        armor.Direction = Direction.RIGHT;
        armor.CreateResources();
        Assert.True(armor.DeployAtStation(pilot, model, (128, 159)));
        armor.StationHeld = false;
        armor.CheckTouchingEntities = false;
        // Supply the support bit explicitly. Run the production input, pose,
        // physics and rider synchronization in XSharp's player-first order.
        void Step(Keys keys, bool supported)
        {
            if (supported) armor.ApplySolidContact(pilot, Direction.DOWN, 0, 0);
            armor.PreThink();
            pilot.Tick(keys, animate: true);
            armor.DoFrame();
            armor.PostThink();
            Assert.False(armor.MarkedToRemove);
        }
        return (pilot, armor, Step);
    }

    private static Vector ExitMotion(int x, int y) =>
        new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));

    // X3 USA, test_x3_vehicle_exit.py. The Hawk has already switched to
    // descent. The Frog's dry launch preserves horizontal motion until exit.
    [Theory]
    [InlineData(RideArmorModels.Chimera, 0, -5855, 0, -1043)]
    [InlineData(RideArmorModels.Kangaroo, 0, -5855, 0, -1043)]
    [InlineData(RideArmorModels.Hawk, 0, -2342, 0, 128)]
    [InlineData(RideArmorModels.Frog, 1520, -5855, 304, -1043)]
    public void X3RideArmorAirExitKeepsTheBodyClosedAndSeparatesBothTrajectories(
        RideArmorModels model, int dx, int dy, int vx, int vy)
    {
        var (pilot, armor, step) = PrepareRideArmorExit(model);
        var start = armor.Origin;
        for (int tick = 1; tick <= 14; tick++)
            step(tick <= 11 ? Keys.JUMP : Keys.NONE, tick == 1);
        var body = start + ExitMotion(dx, dy);
        var rider = body.RoundToFloor() + ExitMotion(19, 35);
        Assert.Equal(body, armor.Origin);
        Assert.Equal(ExitMotion(vx, vy), armor.Velocity);
        Assert.Equal(rider, pilot.Origin);
        Assert.Equal(18, armor.CurrentAnimation.CurrentFrame);

        step(Keys.UP | Keys.JUMP | Keys.RIGHT, false);
        Assert.Equal(ChimeraState.Dismounting, armor.Phase);
        Assert.Same(armor, pilot.MountedVehicle);
        Assert.Equal(body, armor.Origin);
        Assert.Equal(ExitMotion(vx, vy), armor.Velocity);
        Assert.Equal(18, armor.CurrentAnimation.CurrentFrame);

        step(Keys.JUMP | Keys.RIGHT, false);
        Assert.Null(pilot.MountedVehicle);
        Assert.Null(armor.Rider);
        Assert.True(pilot.Visible && !pilot.InputLocked && pilot.NormalJumping);
        Assert.Equal(ChimeraState.Falling, armor.Phase);
        Assert.Equal(body, armor.Origin);
        Assert.Equal(Vector.NULL_VECTOR, armor.Velocity);
        Assert.Equal(18, armor.CurrentAnimation.CurrentFrame);
        Assert.Equal(rider + ExitMotion(376, -1299), pilot.Origin);
        Assert.Equal(ExitMotion(376, -1299), pilot.Velocity);
        Assert.True(pilot.AirPresentation is { Image: 23, Ticks: 3 });

        step(Keys.JUMP | Keys.LEFT, false);
        Assert.Equal(ExitMotion(-376, -1235), pilot.Velocity);
        Assert.Equal(rider + ExitMotion(0, -2534), pilot.Origin);
        Assert.True(pilot.AirPresentation is { Image: 23, Ticks: 2 });
        Assert.Equal(body + ExitMotion(0, 64), armor.Origin);
        Assert.Equal(ExitMotion(0, 64), armor.Velocity);
        Assert.Equal(18, armor.CurrentAnimation.CurrentFrame);

        step(Keys.NONE, false);
        Assert.True(pilot.Falling);
        Assert.Equal(ExitMotion(0, 64), pilot.Velocity);
        Assert.True(pilot.AirPresentation is { Image: 25, Ticks: 3 });
        Assert.Equal(body + ExitMotion(0, 192), armor.Origin);
        Assert.Equal(ExitMotion(0, 128), armor.Velocity);
        Assert.Equal(18, armor.CurrentAnimation.CurrentFrame);

        step(Keys.NONE, true);
        Assert.Equal(ChimeraState.Opening, armor.Phase);
        Assert.Equal(18, armor.CurrentAnimation.CurrentFrame);
        Assert.True(armor.CameraShakeActive);
        var landed = armor.Origin;
        for (int age = 1; age <= 25; age++)
        {
            step(Keys.NONE, true);
            Assert.Equal(landed, armor.Origin);
            Assert.Equal(age < 25 ? ChimeraState.Opening : ChimeraState.Empty, armor.Phase);
            Assert.Equal(age switch { < 8 => 0, < 16 => 3, < 24 => 2, _ => 1 }, armor.CurrentAnimation.CurrentFrame);
        }
    }

    [Theory]
    [InlineData(RideArmorModels.Chimera)]
    [InlineData(RideArmorModels.Kangaroo)]
    [InlineData(RideArmorModels.Hawk)]
    [InlineData(RideArmorModels.Frog)]
    public void X3RideArmorAirExitAllowsReleaseOnTheHandoffUpdate(RideArmorModels model)
    {
        var (pilot, armor, step) = PrepareRideArmorExit(model);
        for (int tick = 1; tick <= 14; tick++)
            step(tick <= 11 ? Keys.JUMP : Keys.NONE, tick == 1);
        step(Keys.UP | Keys.JUMP, false);
        var origin = pilot.Origin;
        step(Keys.NONE, false);
        Assert.True(pilot.Falling);
        Assert.Equal(ExitMotion(0, 64), pilot.Velocity);
        Assert.Equal(origin + ExitMotion(0, 64), pilot.Origin);
        Assert.True(pilot.AirPresentation is { Image: 25, Ticks: 3 });
        Assert.Equal(ChimeraState.Falling, armor.Phase);
        Assert.Equal(Vector.NULL_VECTOR, armor.Velocity);
    }

    [Theory]
    [InlineData(RideArmorModels.Chimera)]
    [InlineData(RideArmorModels.Kangaroo)]
    [InlineData(RideArmorModels.Hawk)]
    public void X3RideArmorDashJumpExitUsesTheFastClassEvenWithZeroHorizontalSpeed(RideArmorModels model)
    {
        var (pilot, armor, step) = PrepareRideArmorExit(model);
        for (int tick = 1; tick <= 3; tick++)
            step(Keys.DASH, true);
        for (int tick = 4; tick <= 16; tick++)
            step(tick < 16 ? Keys.JUMP : Keys.NONE, tick == 4);
        step(Keys.UP | Keys.JUMP, false);
        var body = armor.Origin;
        step(Keys.JUMP, false);
        Assert.Equal(ChimeraState.Falling, armor.Phase);
        Assert.Equal(body, armor.Origin);
        Assert.Equal(ExitMotion(0, -1299), pilot.Velocity);
        Assert.Equal(FixedSingle.FromSubpixels(885), pilot.AirSpeed);
        step(Keys.JUMP | Keys.LEFT, false);
        Assert.Equal(ExitMotion(-885, -1235), pilot.Velocity);
        Assert.Equal(body + ExitMotion(0, 64), armor.Origin);
    }

    [Fact]
    public void X3RideArmorFrogIgnoresExitDuringPreparationAndUsesTheHopSpeedClass()
    {
        var (pilot, armor, step) = PrepareRideArmorExit(RideArmorModels.Frog);
        for (int tick = 1; tick <= 6; tick++)
            step(Keys.RIGHT, true);
        Assert.Equal(ChimeraState.FrogHop, armor.Phase);
        step(Keys.UP | Keys.JUMP, true);
        Assert.Equal(ChimeraState.FrogHop, armor.Phase);
        for (int tick = 8; tick <= 16; tick++)
            step(Keys.NONE, false);
        Assert.Equal(18, armor.CurrentAnimation.CurrentFrame);
        step(Keys.UP | Keys.JUMP, false);
        step(Keys.JUMP | Keys.RIGHT, false);
        Assert.Equal(ChimeraState.Falling, armor.Phase);
        Assert.Equal(ExitMotion(885, -1299), pilot.Velocity);
    }

    [Theory]
    [InlineData(RideArmorModels.Chimera)]
    [InlineData(RideArmorModels.Kangaroo)]
    [InlineData(RideArmorModels.Hawk)]
    [InlineData(RideArmorModels.Frog)]
    public void X3RideArmorLaunchMarkerAdvancesBeforeTheFirstAllowedExit(RideArmorModels model)
    {
        var (pilot, armor, step) = PrepareRideArmorExit(model);
        // The feet still touch the launch floor. The negative impulse
        // suppressed support before the handoff clears both body speeds.
        engine.World.ForegroundLayout.AddMap((112, 192), CollisionData.SOLID);
        engine.World.ForegroundLayout.AddMap((128, 192), CollisionData.SOLID);
        var start = armor.Origin;
        for (int tick = 1; tick <= 9; tick++)
            step(tick < 9 ? Keys.JUMP : Keys.NONE, tick == 1);
        Assert.Equal(16, armor.CurrentAnimation.CurrentFrame);
        step(Keys.UP | Keys.JUMP, false);
        Assert.Equal(ChimeraState.Dismounting, armor.Phase);
        Assert.Same(armor, pilot.MountedVehicle);
        Assert.Equal(start, armor.Origin);
        Assert.Equal(18, armor.CurrentAnimation.CurrentFrame);
        step(Keys.JUMP, false);
        Assert.Equal(ChimeraState.Falling, armor.Phase);
        Assert.Null(pilot.MountedVehicle);
        Assert.Equal(start, armor.Origin);
        Assert.Equal(18, armor.CurrentAnimation.CurrentFrame);
    }

    [Fact]
    public void X3RideArmorDryLeftFrogLeapRetainsTheSignedExitClass()
    {
        var (pilot, armor, step) = PrepareRideArmorExit(RideArmorModels.Frog);
        step(Keys.LEFT, true);
        step(Keys.LEFT | Keys.JUMP, true);
        for (int tick = 3; tick <= 12; tick++) step(Keys.LEFT, false);
        Assert.Equal(FixedSingle.FromSubpixels(-304), armor.Velocity.X);
        step(Keys.UP | Keys.JUMP, false);
        step(Keys.JUMP | Keys.LEFT, false);
        Assert.Equal(ChimeraState.Falling, armor.Phase);
        Assert.Equal(ExitMotion(-885, -1299), pilot.Velocity);
    }

    [Theory]
    [InlineData(false, 885)]
    [InlineData(true, 376)]
    public void X3RideArmorWetFrogKeepsTheOutgoingStrokeUntilItsFirstFallVisit(bool idleFirst, int exitSpeed)
    {
        var (armor, motion, visit) = PrepareFrogSwim(384, 1759);
        var pilot = Assert.IsType<Probe>(armor.Rider);
        pilot.CapturePhysics(PlayerPhysicsProfile.MegaManX3);
        Assert.True(pilot.MountVehicle(armor));
        var start = armor.Origin;
        if (idleFirst) visit(Keys.NONE);
        visit(Keys.DASH);
        for (int i = 0; i < 3; i++) visit(Keys.NONE);
        var position = start + ExitMotion(3 * 376, -2304);
        Assert.True(motion.Submerged);
        Assert.Equal(position, armor.Origin);
        var stroke = armor.CurrentAnimation.CurrentFrame;
        visit(Keys.UP | Keys.JUMP);
        Assert.Equal(ChimeraState.Dismounting, armor.Phase);
        Assert.Equal(ExitMotion(376, -736), armor.Velocity);
        Assert.Equal(stroke, armor.CurrentAnimation.CurrentFrame);
        visit(Keys.NONE);
        Assert.Equal(ChimeraState.Falling, armor.Phase);
        Assert.Null(pilot.MountedVehicle);
        Assert.Equal(ExitMotion(0, -1363), pilot.Velocity); // Before player control.
        Assert.Equal(FixedSingle.FromSubpixels(exitSpeed), pilot.AirSpeed);
        Assert.Equal(position, armor.Origin);
        Assert.Equal(Vector.NULL_VECTOR, armor.Velocity);
        Assert.Equal(stroke, armor.CurrentAnimation.CurrentFrame);
        visit(Keys.NONE);
        Assert.Equal(5, armor.CurrentAnimation.CurrentFrame); // Synthetic fall row in PrepareFrogSwim.
        Assert.Equal(position + ExitMotion(0, 32), armor.Origin);
        Assert.Equal(ExitMotion(0, 32), armor.Velocity);
        visit(Keys.NONE);
        Assert.Equal(position + ExitMotion(0, 96), armor.Origin);
        Assert.Equal(ExitMotion(0, 64), armor.Velocity);
    }

    [Fact]
    public void X3RideArmorSupportedExitDoesNotStartAnUnoccupiedFall()
    {
        var (pilot, armor, step) = PrepareRideArmorExit(RideArmorModels.Chimera);
        var start = armor.Origin;
        step(Keys.UP | Keys.JUMP, true);
        Assert.Equal(ChimeraState.Dismounting, armor.Phase);
        step(Keys.JUMP, true);
        Assert.Null(pilot.MountedVehicle);
        Assert.Null(armor.Rider);
        Assert.Equal(ChimeraState.Opening, armor.Phase);
        Assert.False(armor.CameraShakeActive);
        Assert.Equal(start, armor.Origin);
        Assert.Equal(Vector.NULL_VECTOR, armor.Velocity);
    }
}
