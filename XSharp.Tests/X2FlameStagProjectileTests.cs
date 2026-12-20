using XSharp.Bosses.X2;
using Xunit;

using static XSharp.Bosses.X2.FlameStagControl;
using Shot = XSharp.Bosses.X2.FlameStagProjectile;

namespace XSharp.Tests;

public sealed class X2FlameStagProjectileTests
{
    private static readonly Input Room = new(100, 256, 0);
    private static Contact Air(Probe p) => new(p.X256, p.Y256);
    private static Contact Ground(Probe p) => new(100 << 8, 256 << 8, Floor: true);

    private static void Advance(Shot shot, FlameStagControl body, int count)
    {
        for (int i = 0; i < count; i++)
            shot.Advance(body, 0, 0, i);
    }

    private static void Reach(FlameStagControl body, Behavior mode, Step step)
    {
        for (int i = 0; i < 240 && (body.Mode != mode || body.Phase != step); i++)
            body.Advance(Room, Air);
        Assert.Equal((mode, step), (body.Mode, body.Phase));
    }

    private static FlameStagControl Decision(byte stage = 4)
    {
        var body = new FlameStagControl(stage);
        body.Advance(Room, Air);
        body.Advance(Room, Air);
        body.Advance(Room, Ground);
        Reach(body, Behavior.WallJump, Step.Air);
        body.Advance(Room, p => new(p.X256, 63 << 8, Wall: true));
        Reach(body, Behavior.WallJump, Step.Drop);
        body.Advance(Room, Ground);
        Reach(body, Behavior.Decide, Step.Start);
        return body;
    }

    [Fact]
    public void HeadUsesFlagAnchorsDuringEntryAndHidesOnRecoil()
    {
        var body = new FlameStagControl(4);
        body.Advance(Room, Air);
        var head = new Shot(body.Advance(Room, Air).Spawn.Value);
        head.Advance(body, 0, 0, 0);
        // Air pose 35 carries flag $8E. Anchor 14 is (-14,-22) before mirroring.
        Assert.Equal((114, 106, 5, 14), (head.X, head.Y, head.Script, head.Pose));
        Assert.True(head.Visible);
        Assert.False(head.Contact);
        Assert.False(head.UseEffectSheet);
        var target = Decision();
        target.Advance(Room with { AcceptedHit = new Hit(20, 8, true) }, Air);
        target.Advance(Room, Air);
        head.Advance(target, 0, 0, 1);
        Assert.False(head.Visible);
        Assert.False(head.Removed);
        target.Advance(Room with { AcceptedHit = new Hit(0, 0, true) }, Ground);
        head.Advance(target, 0, 0, 2);
        Assert.True(head.Removed);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FirstShotLaunchesAfterItsAnticipationThenRunsAlongTheFloor(bool right)
    {
        var body = new FlameStagControl(4);
        var shot = new Shot(new(Child.FirstShot, 100, 80, right));
        Advance(shot, body, 21);
        Assert.Equal((100, 80, 0, 21, 9), (shot.X, shot.Y, shot.Script, shot.ScriptAge, shot.Pose));
        Assert.True(shot.CountsAsTrail);
        Assert.False(shot.Contact);
        shot.Advance(body, 0, 0, 21);
        int sign = right ? 1 : -1;
        Assert.Equal((100 + sign * 20, 85, 1, 1, 10), (shot.X, shot.Y, shot.Script, shot.ScriptAge, shot.Pose));
        Assert.False(shot.Contact);
        shot.Advance(body, 0, 0, 22);
        Assert.Equal((100 + sign * 25, (85 << 8) + 16, -16), (shot.X, shot.Y256, shot.Upward));
        Assert.True(shot.Contact);
        Assert.Equal(2, shot.ContactDamage);
        shot.Advance(body, 0, 0, 23, p => new(p.X256, 84 << 8, Floor: true));
        Assert.Equal((4, 19, 84, 0), (shot.Script, shot.Pose, shot.Y, shot.Upward));
        var restored = BossSnapshot.Restore(shot);
        restored.Advance(body, 0, 0, 24);
        Assert.Equal((100 + sign * 35, 84), (restored.X, restored.Y));
        restored.Advance(body, 0, 0, 25, p => new(p.X256, p.Y256, Wall: true));
        Assert.True(restored.Removed);
        Assert.False(restored.CountsAsTrail);
        Assert.False(restored.Contact);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SecondShotAcceleratesUpwardThenClimbsTheWallAndRechecksTheCeiling(bool right)
    {
        var body = new FlameStagControl(4);
        var shot = new Shot(new(Child.SecondShot, 100, 80, right));
        Advance(shot, body, 6);
        Assert.Equal((2, 6), (shot.Script, shot.ScriptAge));
        Advance(shot, body, 2);
        Assert.Equal((3, 2, 18), (shot.Script, shot.ScriptAge, shot.Pose));
        shot.Advance(body, 0, 0, 8);
        int sign = right ? 1 : -1;
        Assert.Equal((100 + sign * 28, 80, 1), (shot.X, shot.Y, shot.Script));
        shot.Advance(body, 0, 0, 9, p =>
        {
            Assert.Equal(sign * 2, p.Box.Center.X.Floor());
            Assert.Equal(40, p.Upward);
            return new(p.X256, p.Y256, Wall: true);
        });
        Assert.Equal((5, 23, 0, 0x500), (shot.Script, shot.Pose, shot.Horizontal, shot.Upward));
        int checks = 0;
        shot.Advance(body, 0, 0, 10, p =>
        {
            checks++;
            Assert.Equal(checks == 1 ? (75 << 8) - 40 : 76 << 8, p.Y256);
            return new(p.X256, 76 << 8, Ceiling: checks == 2);
        });
        Assert.Equal(2, checks);
        Assert.True(shot.Removed);
    }

    [Fact]
    public void RecoilCancelsAnticipationButLeavesAnAlreadyReleasedShotAlive()
    {
        var body = Decision();
        var starting = new Shot(new(Child.FirstShot, 100, 100, false));
        var released = new Shot(new(Child.FirstShot, 100, 100, false));
        Advance(released, body, 22);
        body.Advance(Room with { AcceptedHit = new Hit(21, 8, true) }, Air);
        body.Advance(Room, Air);
        starting.Advance(body, 0, 0, 0);
        released.Advance(body, 0, 0, 0);
        Assert.True(starting.Removed);
        Assert.True(released.Contact);
        released.Advance(body, 160, 0, 1);
        Assert.True(released.Removed);
    }

    [Fact]
    public void TrailShrinksBeforeAnimationAdvanceAndTheIndependentSmokeHasNoContact()
    {
        var body = new FlameStagControl(4);
        var spawn = new Request(Child.Trail, 90, 160, false);
        var flame = new Shot(spawn);
        var smoke = new Shot(spawn, decorative: true);
        Advance(flame, body, 6);
        Assert.Equal((29, 32), (flame.Pose, flame.Hitbox.Height.Floor()));
        Assert.True(flame.Contact);
        Advance(flame, body, 1);
        Assert.Equal(16, flame.Hitbox.Height.Floor());
        Advance(flame, body, 18);
        Assert.Equal(8, flame.Hitbox.Height.Floor());
        Advance(flame, body, 29);
        Assert.Equal(54, flame.ScriptAge);
        Assert.True(flame.CountsAsTrail);
        Advance(flame, body, 1);
        Assert.True(flame.Removed);
        Advance(smoke, body, 1);
        Assert.False(smoke.Visible);
        Advance(smoke, body, 52);
        Assert.True(smoke.CountsAsTrail);
        Assert.False(smoke.Contact);
        Assert.Equal(42, smoke.Pose);
        Advance(smoke, body, 1);
        Assert.True(smoke.Removed);
    }

    [Fact]
    public void DashFlameBlinksWithoutSkippingContactAndRetiresWhenDashEnds()
    {
        var body = Decision();
        body.Advance(Room with { Random = 4 }, Air);
        var flame = new Shot(body.Advance(Room, Air).Spawn.Value);
        flame.Advance(body, 0, 0, 0);
        Assert.Equal((3, 9), (flame.Script, flame.Pose));
        Assert.False(flame.Contact);
        Reach(body, Behavior.Dash, Step.Rush);
        flame.Advance(body, 0, 0, 1);
        Assert.Equal((9, 32), (flame.Script, flame.Pose));
        Assert.False(flame.Contact);
        flame.Advance(body, 0, 0, 3);
        Assert.True(flame.Contact);
        Assert.False(flame.Visible);
        Assert.Equal(3, flame.ContactDamage);
        flame.Advance(body, 0, 0, 4);
        Assert.True(flame.Visible);
        body.Advance(Room, p => new(p.X256, p.Y256, Wall: true));
        flame.Advance(body, 0, 0, 5);
        Assert.True(flame.Removed);
    }

    [Fact]
    public void RisingFlameAndHeadTrackDifferentAnchorsDuringWallAscent()
    {
        var body = Decision();
        body.Advance(Room with { PlayerY = 200, Random = 5 }, Air);
        Reach(body, Behavior.WallRise, Step.Air);
        body.Advance(Room, p => new(p.X256, 167 << 8, Wall: true));
        for (int i = 0; i < 14; i++)
            body.Advance(Room, Air);
        var rise = new Shot(body.Advance(Room, Air).Spawn.Value);
        var head = new Shot(new(Child.HeadFlame, body.X, body.Y, true));
        rise.Advance(body, 0, 0, 0);
        head.Advance(body, 0, 0, 0);
        Assert.Equal((10, 33, body.X, 160), (rise.Script, rise.Pose, rise.X, rise.Y));
        Assert.True(rise.Contact);
        Assert.Equal((21, 126, !body.FacingRight), (head.Script, head.Y, head.FacingRight));
        Assert.True(head.VerticalFlip);
        body.Advance(Room, Air);
        rise.Advance(body, 0, 0, 1);
        Assert.True(rise.Removed);
    }

    [Fact]
    public void GrabOverlayTracksRushCaptureAndSlamWithoutItsOwnAttack()
    {
        var body = Decision(12);
        var target = Room with { PlayerX = 200, Random = 8, Frame = 1 };
        body.Advance(target, Air);
        var flame = new Shot(body.Advance(target, Air).Spawn.Value);
        flame.Advance(body, 0, 0, 0);
        Assert.True(flame.Powered);
        Reach(body, Behavior.Grab, Step.Rush);
        flame.Advance(body, 0, 0, 1);
        Assert.Equal(9, flame.Script);
        body.Advance(target with { AcceptedContact = true }, Air);
        body.Advance(target, Air);
        flame.Advance(body, 0, 0, 2);
        Assert.Equal(10, flame.Script);
        Assert.False(flame.Visible);
        Reach(body, Behavior.Grab, Step.Slam);
        flame.Advance(body, 0, 0, 3);
        Assert.Equal(19, flame.Script);
        flame.Advance(body, 0, 0, 4);
        Assert.Equal(48, flame.Pose);
        Assert.True(flame.Visible);
        Assert.False(flame.Contact);
        body.Advance(Room, Ground);
        flame.Advance(body, 0, 0, 5);
        Assert.True(flame.Removed);
    }
}
