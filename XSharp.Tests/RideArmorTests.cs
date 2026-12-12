using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Objects.X1;
using Xunit;

namespace XSharp.Tests;

public partial class RideArmorTests
{
    private static RideArmorControl Ready()
    {
        var control = new RideArmorControl();
        control.Reset(-1);
        control.Mount();
        for (int i = 0; i < 200 && control.State != RideArmorState.Idle; i++)
            control.Step(Keys.NONE, Keys.NONE, true, false, false);
        Assert.Equal(RideArmorState.Idle, control.State);
        control.Step(Keys.NONE, Keys.NONE, true, false, false);
        return control;
    }
    [Fact]
    public void EmptyCockpitHoldsItsOriginalOpenPoseInsteadOfPlayingTheMountSequence()
    {
        var c = new RideArmorControl();
        c.Reset(-1);
        int frame = c.Animation.Frame;
        Assert.Equal(26, frame);
        for (int i = 0; i < 600; i++)
            c.Step(Keys.NONE, Keys.NONE, true, false, false);
        Assert.Equal(RideArmorState.Empty, c.State);
        Assert.Equal(frame, c.Animation.Frame);
    }
    [Fact]
    public void AirborneExitDefersRiderReleaseAndDoesNotGiveTheEmptyArmorAnUpwardImpulse()
    {
        var c = Ready();
        c.Step(Keys.JUMP, Keys.JUMP, true, false, false);
        c.Step(Keys.JUMP, Keys.NONE, false, false, false);
        c.Step(Keys.UP | Keys.JUMP, Keys.JUMP, false, false, false);
        Assert.True(c.Mounted);
        Assert.False(c.EjectThisFrame);
        c.Step(Keys.UP | Keys.JUMP, Keys.NONE, false, false, false);
        Assert.False(c.Mounted);
        Assert.True(c.EjectThisFrame);
        Assert.False(c.MoveThisFrame);
        Assert.Equal(RideArmorState.Fall, c.State);
        c.Step(Keys.NONE, Keys.NONE, false, false, false);
        Assert.Equal(-0x40, c.VelocityY);
    }
    [Fact]
    public void GroundJumpUsesNativeEightEightImpulseAndGravity()
    {
        var c = Ready();
        c.Step(Keys.JUMP, Keys.JUMP, true, false, false);
        Assert.Equal(RideArmorState.Jump, c.State);
        c.Step(Keys.JUMP, Keys.NONE, true, false, false);
        Assert.True(c.MoveThisFrame);
        Assert.Equal(0x513, c.VelocityY);
        c.Step(Keys.JUMP, Keys.NONE, false, false, false);
        Assert.Equal(0x4D3, c.VelocityY);
    }
    [Fact]
    public void JumpReleaseRequestsFallBeforeClearingMotionOnNextUpdate()
    {
        var c = Ready();
        c.Step(Keys.JUMP, Keys.JUMP, true, false, false);
        c.Step(Keys.JUMP, Keys.NONE, false, false, false);
        c.Step(Keys.NONE, Keys.NONE, false, false, false);
        Assert.Equal(RideArmorState.Fall, c.State);
        Assert.False(c.MoveThisFrame);
        c.Step(Keys.NONE, Keys.NONE, false, false, false);
        Assert.Equal(-0x40, c.VelocityY);
        for (int i = 0; i < 100; i++)
            c.Step(Keys.NONE, Keys.NONE, false, false, false);
        Assert.Equal(-0x580, c.VelocityY);
    }
    [Fact]
    public void WalkDashAndDashJumpUseSeparateNativeSpeeds()
    {
        var c = Ready();
        c.Step(Keys.RIGHT, Keys.RIGHT, true, false, false);
        c.Step(Keys.RIGHT, Keys.NONE, true, false, false);
        Assert.Equal(0x178, c.VelocityX);
        c.Step(Keys.RIGHT | Keys.DASH, Keys.DASH, true, false, false);
        Assert.Equal(RideArmorState.Dash, c.State);
        Assert.Equal(0x400, c.VelocityX);
        c.Step(Keys.RIGHT | Keys.DASH | Keys.JUMP, Keys.JUMP, true, false, false);
        c.Step(Keys.RIGHT | Keys.JUMP, Keys.NONE, false, false, false);
        Assert.Equal(RideArmorState.Jump, c.State);
        Assert.Equal(0x400, c.VelocityX);
    }
    [Fact]
    public void HeldButtonDashUsesNativePostMotionSignedCountdown()
    {
        var c = Ready();
        int moves = 0;
        c.Step(Keys.DASH, Keys.DASH, true, false, false);
        if (c.MoveThisFrame)
            moves++;
        while (c.State == RideArmorState.Dash && moves < 100)
        {
            c.Step(Keys.DASH, Keys.NONE, true, false, false);
            if (c.MoveThisFrame)
                moves++;
        }
        Assert.Equal(65, moves); // DEC $2C then BMI, not BEQ: the zero-count update still moves.
        Assert.Equal(RideArmorState.DashEnd, c.State);
    }
    [Fact]
    public void DoubleTapHasTwelveUpdateWindowAndDashEndsOnRelease()
    {
        var c = Ready();
        c.Step(Keys.RIGHT, Keys.RIGHT, true, false, false);
        c.Step(Keys.NONE, Keys.NONE, true, false, false);
        c.Step(Keys.RIGHT, Keys.RIGHT, true, false, false);
        Assert.Equal(RideArmorState.Dash, c.State);
        c.Step(Keys.NONE, Keys.NONE, true, false, false);
        Assert.Equal(RideArmorState.DashEnd, c.State);
        c = Ready();
        c.Step(Keys.RIGHT, Keys.RIGHT, true, false, false);
        for (int i = 0; i < 12; i++)
            c.Step(Keys.NONE, Keys.NONE, true, false, false);
        c.Step(Keys.RIGHT, Keys.RIGHT, true, false, false);
        Assert.NotEqual(RideArmorState.Dash, c.State);
    }
    [Fact]
    public void EjectRequiresFreshJumpAndRetainsDashLaunchClass()
    {
        var c = Ready();
        c.Step(Keys.DASH, Keys.DASH, true, false, false);
        c.Step(Keys.UP | Keys.JUMP, Keys.JUMP, true, false, false);
        Assert.False(c.EjectThisFrame);
        Assert.True(c.Mounted);
        c.Step(Keys.UP | Keys.JUMP, Keys.NONE, true, false, false);
        Assert.True(c.EjectThisFrame);
        Assert.False(c.Mounted);
        Assert.Equal(0x375, c.ExitHorizontalSpeed);
        c = Ready();
        c.Step(Keys.UP | Keys.JUMP, Keys.NONE, true, false, false);
        Assert.False(c.EjectThisFrame);
        c.Step(Keys.UP | Keys.JUMP, Keys.JUMP, true, false, false);
        Assert.False(c.EjectThisFrame);
        c.Step(Keys.UP | Keys.JUMP, Keys.NONE, true, false, false);
        Assert.True(c.EjectThisFrame);
        Assert.Equal(0x178, c.ExitHorizontalSpeed);
    }
    [Fact]
    public void FinalRecoilStepRestoresDashSpeedOnlyAfterHorizontalMovement()
    {
        var c = Ready();
        c.Step(Keys.RIGHT, Keys.RIGHT, true, false, false);
        c.Step(Keys.RIGHT, Keys.NONE, true, false, false);
        c.Step(Keys.RIGHT | Keys.DASH, Keys.DASH, true, false, false);
        Assert.Equal(0x400, c.VelocityX);
        c.TakeDamage(2, -1);
        c.Step(Keys.RIGHT, Keys.NONE, false, false, false);
        Assert.False(c.MoveThisFrame);
        for (int speed = -448; speed <= 0; speed += 64)
        {
            c.Step(Keys.RIGHT, Keys.NONE, false, false, false);
            Assert.True(c.MoveThisFrame);
            Assert.Equal(speed, c.MovementX);
            Assert.Equal(speed == 0 ? 0x400 : speed, c.VelocityX);
        }
    }

    [Fact]
    public void DamageHas121TicksOfImmunityButDoesNotLockInputForAllOfThem()
    {
        var c = Ready();
        c.TakeDamage(2, -1);
        Assert.Equal(14, c.Health);
        Assert.Equal(121, c.DamageCooldown);
        c.TakeDamage(5);
        Assert.Equal(14, c.Health);
        for (int i = 0; i < 12; i++)
            c.Step(Keys.NONE, Keys.NONE, true, false, false);
        c.Step(Keys.RIGHT, Keys.RIGHT, true, false, false);
        c.Step(Keys.RIGHT, Keys.NONE, true, false, false);
        Assert.True(c.DamageCooldown > 0);
        Assert.Equal(0x178, c.VelocityX);
    }
    [Fact]
    public void NativeOverheatStoresOldIntervalBeforeDecrementAndThenDestroysAfterThirtyTicks()
    {
        var c = Ready();
        c.TakeDamage(16);
        int ticks = 0;
        do
        {
            c.Step(Keys.NONE, Keys.NONE, true, false, false);
            ticks++;
        } while (!c.EjectThisFrame && ticks < 600);
        Assert.Equal(494, ticks);
        Assert.False(c.Destroyed);
        Assert.False(c.Mounted);
        for (int i = 0; i < 29; i++)
            c.Step(Keys.NONE, Keys.NONE, true, false, false);
        Assert.False(c.Destroyed);
        c.Step(Keys.NONE, Keys.NONE, true, false, false);
        Assert.True(c.Destroyed);
    }
    [Fact]
    public void NativePunchWindowsAndAllAnimationSelectorsStayWithinExtractedFrames()
    {
        var c = Ready();
        c.Step(Keys.SHOT, Keys.SHOT, true, false, false);
        bool active = false;
        for (int i = 0; i < 80; i++)
        {
            c.Step(Keys.NONE, Keys.NONE, true, false, false);
            active |= c.PunchActive;
            Assert.InRange(c.Animation.Frame, 0, RideArmor.Data.Art.Frames.Length - 1);
        }
        Assert.True(active);
        Assert.Equal(5, NativeRideArmorData.PunchDamage);
        Assert.Equal(10, NativeRideArmorData.DashPunchDamage);
        for (int selector = 0; selector < 11; selector++)
        {
            var clock = new XSharp.Objects.Common.OriginalObjectAnimation();
            clock.Set(selector, RideArmor.AnimationData);
            for (int i = 0; i < 300; i++)
            {
                Assert.InRange(clock.Frame, 0, 49);
                clock.Advance(RideArmor.AnimationData);
            }
        }
    }
    [Theory]
    [InlineData(0, -7, 7, 21, 15)]
    [InlineData(1, -32, 2, 21, 15)]
    [InlineData(2, -40, 4, 21, 19)]
    public void PlayerRideArmorFistUsesWeapon19BoxesAndIntegerPosition(int phase, int x, int y, int halfWidth, int halfHeight)
    {
        var origin = new XSharp.Math.Fixed.Geometry.Vector(100.75, 200.25);
        foreach (int facing in new[] { -1, 1 })
        {
            var box = NativeRideArmorData.PlayerPunchBox(phase, origin, facing);
            int centerX = 100 - facing * x;
            Assert.Equal((XSharp.Math.Fixed.FixedSingle) (centerX - halfWidth), box.Left);
            Assert.Equal((XSharp.Math.Fixed.FixedSingle) (centerX + halfWidth), box.Right);
            Assert.Equal((XSharp.Math.Fixed.FixedSingle) (200 + y - halfHeight), box.Top);
            Assert.Equal((XSharp.Math.Fixed.FixedSingle) (200 + y + halfHeight), box.Bottom);
        }
        Assert.NotEqual(NativeRideArmorData.PunchBox(phase, origin, -1), NativeRideArmorData.PlayerPunchBox(phase, origin, -1));
    }
    [Fact]
    public void NeutralObjectModuleHasNoEnemyOrBossDependencies()
    {
        Assert.DoesNotContain(typeof(RideArmor).Assembly.GetReferencedAssemblies(), r =>
            r.Name!.StartsWith("XSharp.Enemies.") || r.Name.StartsWith("XSharp.Bosses."));
        Assert.Equal(RideArmor.Data.Art.RomSha1, RideArmor.AnimationData.RomSha1);
        Assert.Contains(typeof(RideArmor).Assembly.GetManifestResourceNames(), n => n.EndsWith("RideArmorRider.png"));
    }
    [Fact]
    public void ExactNeutralSubtypeTakesPrecedenceRegardlessOfModuleOrderAndRollsBackOnFailure()
    {
        foreach (bool reverse in new[] { false, true })
        {
            var r = new EnemyContentRegistry();
            int selected = 0;
            void Body() => r.Register(OriginalGame.X1, 0x2F, (_, _, _) => { selected = 1; return null!; });
            void Neutral() => r.RegisterSubtype(OriginalGame.X1, 0x2F, 1, (_, _, _) => { selected = 2; return null!; });
            if (reverse)
            {
                Neutral();
                Body();
            }
            else
            {
                Body();
                Neutral();
            }
            Assert.True(r.TryCreate(OriginalGame.X1, 0x2F, null!, 1, default, out _));
            Assert.Equal(2, selected);
            Assert.True(r.TryCreate(OriginalGame.X1, 0x2F, null!, 0x80, default, out _));
            Assert.Equal(1, selected);
            Assert.False(r.TryCreate(OriginalGame.X2, 0x2F, null!, 1, default, out _));
            Assert.Throws<InvalidOperationException>(() => r.RegisterModule(new BadModule()));
            Assert.False(r.TryCreate(OriginalGame.X3, 0x2F, null!, 1, default, out _));
        }
    }
    private sealed class BadModule : IGameContentModule
    {
        public string Id => "bad-subtype";
        public void Register(EnemyContentRegistry r)
        {
            r.RegisterSubtype(OriginalGame.X3, 0x2F, 1, (_, _, _) => null!);
            r.RegisterSubtype(OriginalGame.X3, 0x2F, 1, (_, _, _) => null!);
        }
    }
}
