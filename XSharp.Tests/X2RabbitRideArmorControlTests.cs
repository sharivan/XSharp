using XSharp.Engine;
using XSharp.Objects.X2;
using Xunit;
using Attack = XSharp.Objects.X2.RabbitRideArmorAttack;
using State = XSharp.Objects.X2.RabbitRideArmorState;

namespace XSharp.Tests;

// Relative update numbers and marker boundaries from test_x2_bank03_rabbit*.py.
// The host supplies resolved contacts. These cases do not approximate terrain in the control.
public sealed class X2RabbitRideArmorControlTests
{
    private static void Tick(RabbitRideArmorControl c, Keys held = Keys.NONE, Keys pressed = Keys.NONE,
        bool floor = true, bool ceiling = false, bool wall = false, int frame = 0)
        => c.Step(held, pressed, floor, ceiling, wall, frame);

    private static RabbitRideArmorControl Ready(int facing = 1)
    {
        var c = new RabbitRideArmorControl();
        c.Reset(facing);
        Tick(c);
        Tick(c);
        Assert.True(c.CanMount);
        c.Mount();
        for (int tick = 0; tick < 31; tick++)
            Tick(c);
        Assert.Equal(State.Standing, c.State);
        Assert.True(c.Mounted);
        return c;
    }

    [Fact]
    public void EmptyArmorFallsSettlesOpensAndOnlyThenAcceptsTheRider()
    {
        var c = new RabbitRideArmorControl();
        c.Reset(1);
        for (int tick = 1; tick <= 63; tick++)
        {
            Tick(c, floor: tick >= 13);
            if (tick < 32)
                Assert.False(c.CanMount);
            if (tick == 1) Assert.Equal((State.Idle, 26), (c.State, c.Image));
            if (tick == 2) Assert.Equal((State.Falling, false), (c.State, c.MoveThisFrame));
            if (tick == 3) Assert.Equal((12, 64, 64), (c.Image, c.VelocityY, c.MovementY));
            if (tick == 12) Assert.Equal(640, c.VelocityY);
            if (tick == 13) Assert.Equal((State.Dismounting, true), (c.State, c.LandingThisFrame));
            if (tick == 14) Assert.Equal((24, 64), (c.Image, c.VelocityY));
            if (tick == 30) Assert.Equal((State.Idle, 26), (c.State, c.Image));
            if (tick == 32)
            {
                Assert.True(c.CanMount);
                c.Mount();
                Assert.Equal((State.Mounting, 9, 26), (c.State, (int)c.RiderPose, c.Image));
                Assert.Contains((byte)3, c.SoundCommands);
                Assert.False(c.TakeDamage(2));
            }
            if (tick == 40) Assert.Equal(25, c.Image);
            if (tick == 48) Assert.Equal(24, c.Image);
            if (tick == 61) Assert.Equal((State.Mounting, 0), (c.State, c.Image));
            if (tick == 62) Assert.Equal((State.Standing, 9), (c.State, (int)c.RiderPose));
            if (tick == 63) Assert.Equal((0, 64), ((int)c.RiderPose, c.VelocityY));
        }
    }

    [Fact]
    public void WalkChangesPrecedeJumpAndShotAndFootstepsUsePostAdvanceMarkers()
    {
        var c = Ready();
        Tick(c, Keys.LEFT | Keys.RIGHT, Keys.SHOT | Keys.JUMP);
        Assert.Equal((State.Walking, -1, false), (c.State, c.Facing, c.MoveThisFrame));
        Tick(c, Keys.NONE, Keys.SHOT | Keys.JUMP);
        Assert.Equal(State.Standing, c.State);
        Tick(c, Keys.RIGHT, Keys.NONE);
        for (int tick = 1; tick <= 50; tick++)
        {
            Tick(c, Keys.RIGHT);
            Assert.Equal((0x178, 0), (c.MovementX, c.MovementY));
            if (tick is 12 or 37)
                Assert.Equal((byte)(tick == 12 ? 0x32 : 0x33), Assert.Single(c.SoundCommands));
            else
                Assert.Empty(c.SoundCommands);
        }
        Assert.Equal(1, c.Image);
        Tick(c, Keys.RIGHT, Keys.SHOT | Keys.JUMP);
        Assert.Equal(State.Jumping, c.State);
        Assert.False(c.MoveThisFrame);
    }

    [Fact]
    public void JumpIntegratesAfterGravityThenHoverSpendsOnlyHeldVisits()
    {
        var c = Ready();
        Tick(c, Keys.JUMP, Keys.JUMP);
        Assert.False(c.MoveThisFrame);
        int dy = 0;
        for (int tick = 1; tick <= 23; tick++)
        {
            Tick(c, Keys.JUMP, floor: false);
            dy += c.MovementY;
            if (tick == 1)
                Assert.Equal((-0x513, 12, true), (c.VelocityY, c.Image, c.ThrustThisFrame));
        }
        Assert.Equal((State.Falling, 45, false), (c.State, c.VelocityY, c.MoveThisFrame));
        Assert.Equal(-54, dy >> 8);
        for (int remaining = 40; remaining > 0; remaining--)
        {
            Tick(c, Keys.JUMP | Keys.LEFT, floor: false, ceiling: remaining == 4);
            Assert.Equal((remaining - 1, true, remaining % 4 == 0),
                (c.HoverRemaining, c.Hovering, c.ThrustThisFrame));
            Assert.Equal((-0x178, -0xC0), (c.MovementX, c.MovementY));
            if (remaining == 30)
            {
                Tick(c, floor: false);
                Assert.Equal((29, false, -0x80), (c.HoverRemaining, c.Hovering, c.VelocityY));
            }
        }
        Tick(c, Keys.JUMP, floor: false);
        Assert.Equal((-0x80, false), (c.VelocityY, c.Hovering));
        for (int tick = 0; tick < 40; tick++)
            Tick(c, floor: false);
        Assert.Equal(0x5C0, c.VelocityY);
        Tick(c, pressed: Keys.SHOT);
        Assert.Equal(State.Landing, c.State);
        Tick(c, floor: false);
        Assert.True(c.LandingThisFrame);
        Assert.Equal(13, c.Image);
        for (int tick = 1; tick <= 14; tick++)
            Tick(c);
        Assert.Equal(State.Standing, c.State);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void OrdinaryPunchAdvancesOnEntryAndMirrorsAllThreeCollisionRecords(int facing)
    {
        var c = Ready(facing);
        for (int t = 0; t <= 19; t++)
        {
            Tick(c, pressed: t == 0 ? Keys.SHOT : Keys.NONE);
            Assert.Equal(t == 1, c.PunchRequestedThisFrame);
            Assert.Equal(t is >= 1 and < 12, c.PunchActive);
            Assert.Equal(t < 19 ? Attack.Punch : Attack.None, c.Attack);
            if (!c.PunchActive)
                continue;
            var (image, reach, y, radius) = t < 3 ? (9, 7, 7, 15) : t < 6 ? (10, 32, 2, 15) : (11, 40, 4, 19);
            Assert.Equal((image, facing * reach, y, 21, radius),
                (c.Image, c.PunchX, c.PunchY, c.PunchHalfWidth, c.PunchHalfHeight));
            Assert.Equal((0x19, 16), ((int)c.PunchKind, c.PunchDamage));
        }
        Assert.Equal(State.Standing, c.State);
    }

    [Fact]
    public void AirStrikeCanSteerBackwardAndResumeAscentWithoutRestartingIt()
    {
        var c = Ready();
        for (int t = 0; t <= 26; t++)
        {
            Tick(c, Keys.JUMP | (t == 4 ? Keys.LEFT : Keys.NONE),
                t == 0 ? Keys.JUMP : t == 3 ? Keys.SHOT : Keys.NONE, t == 0);
            if (t == 4)
                Assert.Equal((1, -0x178, -1171, 16), (c.Facing, c.MovementX, c.VelocityY, c.Image));
            if (t == 22)
                Assert.Equal((State.Jumping, Attack.None, -83, false), (c.State, c.Attack, c.VelocityY, c.MoveThisFrame));
            if (t == 23)
                Assert.Equal((-19, false), (c.VelocityY, c.ThrustThisFrame));
        }
        Assert.Equal((State.Falling, 39), (c.State, c.HoverRemaining));
        Tick(c, pressed: Keys.SHOT, floor: false);
        Tick(c, floor: false, ceiling: true);
        Assert.Equal((Attack.AirPunch, 64), (c.Attack, c.MovementY));
        Tick(c);
        Assert.Equal(State.Landing, c.State);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(11, true)]
    [InlineData(12, false)]
    public void DoubleTapRetainsTheFirstMaskForTwelveFurtherVisits(int misses, bool dash)
    {
        var c = Ready(-1);
        Tick(c, Keys.LEFT, Keys.LEFT | Keys.RIGHT);
        for (int i = 0; i < misses; i++)
            Tick(c);
        Tick(c, Keys.LEFT | Keys.DASH, dash ? Keys.LEFT | Keys.DASH : Keys.LEFT);
        Assert.Equal(dash, c.State == State.Dashing);
        if (dash)
        {
            Assert.Equal(-0x400, c.MovementX);
            Tick(c, Keys.LEFT);
            Assert.Equal(State.Dashing, c.State);
            Tick(c, Keys.DASH);
            Assert.Equal((State.DashEnd, false), (c.State, c.MoveThisFrame));
        }
    }

    [Theory]
    [InlineData(false, 65, 260)]
    [InlineData(true, 66, 256)]
    public void DashPunchSpendsTheSameTimerAndResumesTheExistingDash(bool punch, int visits, int dx)
    {
        var c = Ready();
        int displacement = 0;
        for (int tick = 0; tick < visits; tick++)
        {
            Tick(c, Keys.DASH, tick == 0 ? Keys.DASH : punch && tick == 2 ? Keys.SHOT : Keys.NONE);
            displacement += c.MovementX;
            if (tick == 0)
                Assert.Equal((0x400, 63), (c.MovementX, c.DashRemaining));
            if (punch && tick == 3)
                Assert.Equal((Attack.DashPunch, 21, 61, 0x19), (c.Attack, c.Image, c.DashRemaining, (int)c.PunchKind));
            if (punch && tick == 21)
                Assert.Equal((State.Dashing, Attack.None, 43, 0), (c.State, c.Attack, c.DashRemaining, c.MovementX));
        }
        Assert.Equal(dx * 256, displacement);
        Assert.Equal((State.DashEnd, 255), (c.State, c.DashRemaining));
        Tick(c);
        Assert.Equal((7, 0x178, 0), ((int)c.RiderPose, c.SpeedClass, c.MovementX));
    }

    [Theory]
    [InlineData(false, 65, 96)]
    [InlineData(true, 68, 112)]
    public void ChargeCountsAfterTheFirstSampleAndOnlyADashingReleasePromotesTheWeapon(bool dash, int release, int dx)
    {
        var c = Ready();
        int displacement = 0;
        for (int t = 0; t <= release + 19; t++)
        {
            var held = (t < release ? Keys.SHOT : Keys.NONE) | (dash && t >= 64 ? Keys.DASH : Keys.NONE);
            Tick(c, held, t == 0 ? Keys.SHOT : dash && t == 64 ? Keys.DASH : Keys.NONE, frame: t + 65);
            displacement += c.MovementX;
            if (t <= 60)
                Assert.Equal(60 - t, c.ChargeRemaining);
            Assert.Equal(t is 1 or 61, c.PunchRequestedThisFrame);
            if (t == 60)
                Assert.Equal((Attack.Charging, false), (c.Attack, c.PunchActive));
            if (t == 61)
                Assert.Equal((27, 11, 8, 27, 16), (c.Image, c.PunchX, c.PunchY, c.PunchHalfWidth, c.PunchHalfHeight));
            if (t == 63)
                Assert.Contains((byte)0x35, c.SoundCommands);
            if (t == 64 && dash)
                Assert.Equal((Attack.ChargedDash, 0, 64), (c.Attack, c.MovementX, c.DashRemaining));
            if (t == release)
                Assert.Equal((Attack.ChargedPunch, 0x600, 16, dash ? 16 : 15),
                    (c.Attack, c.VelocityX, c.DashRemaining, (int)c.RiderPose));
            if (t >= 61 && t < release + 16)
            {
                Assert.True(c.PunchActive);
                bool promoted = dash && t >= release + 5;
                Assert.Equal((promoted ? 0x1A : 0x19, promoted ? 32 : 16), ((int)c.PunchKind, c.PunchDamage));
            }
            if (t == release + 16)
                Assert.Equal((Attack.ChargedRecovery, false, 0), (c.Attack, c.PunchActive, c.DashRemaining));
        }
        Assert.Equal((dx * 256, State.Standing, Attack.None), (displacement, c.State, c.Attack));
    }

    [Fact]
    public void ChargeReleaseMovesBeforeOppositionButNotAfterLossOfSupport()
    {
        foreach (bool grounded in new[] { true, false })
        {
            var c = Ready();
            for (int t = 0; t <= 61; t++)
                Tick(c, Keys.SHOT);
            Tick(c);
            Tick(c, Keys.LEFT, floor: grounded);
            Assert.Equal(grounded ? 0x600 : 0, c.MovementX);
            Assert.Equal(grounded ? Attack.ChargedRecovery : Attack.None, c.Attack);
            Assert.Equal(16, c.DashRemaining);
            if (!grounded)
                Assert.Equal(State.Falling, c.State);
        }
    }

    [Theory]
    [InlineData(false, 0x178)]
    [InlineData(true, 0x375)]
    public void AirborneExitDefersTheRiderLaunchAndDropsAnUnpoweredArmor(bool dash, int playerSpeed)
    {
        var c = Ready();
        if (dash)
            Tick(c, Keys.DASH, Keys.DASH);
        Tick(c, Keys.JUMP, Keys.JUMP);
        Tick(c, Keys.JUMP | Keys.LEFT, floor: false);
        Assert.Equal(dash ? -0x400 : -0x178, c.MovementX);
        Tick(c, Keys.UP | Keys.JUMP, Keys.JUMP, floor: false);
        Assert.Equal((State.Dismounting, true, false), (c.State, c.Mounted, c.EjectThisFrame));
        Tick(c, floor: false);
        Assert.Equal((State.Falling, false, true, playerSpeed), (c.State, c.Mounted, c.EjectThisFrame, c.ExitHorizontalSpeed));
        Assert.Equal((0, 0, false), (c.VelocityX, c.VelocityY, c.MoveThisFrame));
        Tick(c, Keys.JUMP | Keys.LEFT, floor: false);
        Assert.Equal((0, 64, false), (c.MovementX, c.MovementY, c.EjectThisFrame));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void RecoilFreezesInputUntilAfterItsLastStepAndDamageRearmsOnExpiry(int direction)
    {
        var c = Ready();
        Assert.True(c.TakeDamage(2, direction));
        int dx = 0;
        for (int tick = 1; tick <= 121; tick++)
        {
            Tick(c, Keys.DASH, tick == 9 ? Keys.DASH : Keys.NONE);
            Assert.Equal(tick < 9, c.Hurt);
            Assert.Equal(121 - tick, c.DamageCooldown);
            Assert.Equal((tick & 1) == 1, c.Visible);
            Assert.Equal(State.Standing, c.State);
            dx += c.MovementX;
            if (tick == 1)
                Assert.Equal((-direction, direction * 512, 0), (c.Facing, c.VelocityX, c.MovementX));
            if (tick == 9)
                Assert.Equal((direction * 7 * 256, 0, 0), (dx, c.VelocityX, c.VelocityY));
            if (tick < 121)
                Assert.False(c.TakeDamage(1));
        }
        Assert.Equal(30, c.Health);
        Assert.True(c.TakeDamage(1));
    }

    [Fact]
    public void OverheatingStillAllowsDashUntilTheThirtiethPulseAndRetiresAfterTheLastExplosion()
    {
        var c = Ready();
        Assert.True(c.TakeDamage(30));
        for (int t = 0; t < 121; t++)
            Tick(c);
        Assert.True(c.TakeDamage(2, -1));
        int pulses = 0;
        for (int t = 1; t <= 525; t++)
        {
            Tick(c, t == 10 ? Keys.DASH : Keys.NONE, t == 10 ? Keys.DASH : Keys.NONE);
            Assert.Equal(t == 494, c.EjectThisFrame);
            Assert.Equal(t < 494, c.Mounted);
            Assert.Equal(t == 525, c.Destroyed);
            if (c.OverheatPulse)
                pulses++;
            if (t == 10)
                Assert.Equal((State.Dashing, 0x400, 0), (c.State, c.MovementX, c.Health));
            if (t is 29 or 30 or 60 or 493 or 494)
                Assert.Equal(t switch { 29 => 0, 30 => 1, 60 => 2, 493 => 29, _ => 30 }, pulses);
            if (t is >= 494 and < 525)
                Assert.Equal((State.Exploding, false), (c.State, c.Visible));
        }
        c.Reset(-1);
        Assert.Equal((State.Idle, false, false, 32, 26), (c.State, c.Overheating, c.Destroyed, c.Health, c.Image));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ExitKeepsTheOccupiedTerrainShapeUntilTheNextIdleInitialization(bool airborne)
    {
        var c = Ready();
        Assert.False(c.OpenSensorShape);
        if (airborne)
        {
            Tick(c, Keys.JUMP, Keys.JUMP);
            Tick(c, Keys.JUMP, floor: false);
        }
        Tick(c, Keys.UP | Keys.JUMP, Keys.JUMP, floor: !airborne);
        Tick(c, floor: !airborne);
        Assert.True(c.EjectThisFrame);
        c.Detach();
        Assert.False(c.Mounted);
        Assert.False(c.OpenSensorShape);
        if (airborne)
        {
            Assert.Equal(State.Falling, c.State);
            Tick(c, floor: false);
            Tick(c);
            Tick(c);
        }
        Assert.Equal(State.Dismounting, c.State);
        for (int t = 1; t <= 16; t++)
        {
            Tick(c);
            Assert.False(c.OpenSensorShape);
        }
        Assert.Equal(State.Idle, c.State);
        Tick(c);
        Assert.True(c.OpenSensorShape);
        Assert.False(c.CanMount);
        Tick(c);
        Assert.True(c.CanMount);
    }

    [Theory]
    [InlineData(63, 0, State.Dashing)]
    [InlineData(64, 255, State.DashEnd)]
    public void DashPunchTestsThePostDecrementSignBeforeReturningFromAWall(
        int movements, int timer, State next)
    {
        var c = Ready();
        for (int t = 0; t < movements; t++)
            Tick(c, Keys.DASH, t == 0 ? Keys.DASH : Keys.NONE);
        Tick(c, Keys.DASH, Keys.SHOT);
        Assert.Equal(Attack.DashPunch, c.Attack);
        Tick(c, Keys.DASH, wall: true);
        Assert.Equal((next, timer, false), (c.State, c.DashRemaining, c.MoveThisFrame));
        Assert.Equal(0x400, c.SpeedClass);
    }

    [Fact]
    public void DashButtonOverridesASimultaneousChargedTapAndCancelCanStillRelease()
    {
        var c = Ready();
        for (int update = 0; update < 62; update++)
            Tick(c, Keys.SHOT);
        Tick(c, Keys.SHOT | Keys.RIGHT, Keys.RIGHT);
        Tick(c, Keys.SHOT);
        Tick(c, Keys.SHOT | Keys.RIGHT | Keys.DASH, Keys.RIGHT | Keys.DASH);
        Assert.Equal((Attack.ChargedDash, 64, 0), (c.Attack, c.DashRemaining, c.MovementX));
        Tick(c, Keys.SHOT | Keys.DASH);
        Assert.Equal((Attack.ChargedDash, 63, 0x400), (c.Attack, c.DashRemaining, c.MovementX));
        Tick(c, Keys.LEFT);
        Assert.Equal((Attack.ChargedPunch, 16, 0x400, 0x600),
            (c.Attack, c.DashRemaining, c.MovementX, c.VelocityX));
        Assert.Equal(16, (int)c.RiderPose);
    }

    [Fact]
    public void AHitPausesChargeAcrossBothSetupAndRecovery()
    {
        var c = Ready();
        Tick(c, Keys.SHOT);
        Tick(c, Keys.SHOT);
        Assert.Equal(59, c.ChargeRemaining);
        Assert.True(c.TakeDamage(2));
        for (int tick = 0; tick < 9; tick++)
        {
            Tick(c);
            Assert.Equal(59, c.ChargeRemaining);
        }
        Tick(c, Keys.SHOT);
        Assert.Equal(58, c.ChargeRemaining);
        Tick(c);
        Tick(c, Keys.SHOT);
        Assert.Equal(60, c.ChargeRemaining);
    }
}
