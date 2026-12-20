using XSharp.Bosses.X3;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Child = XSharp.Bosses.X3.CrushCrawfishProjectileControl;
using Kind = XSharp.Bosses.X3.CrushCrawfishProjectile;
using Xunit;

namespace XSharp.Tests;

public sealed class X3CrushCrawfishProjectileControlTests
{
    private readonly CrushCrawfishControl body = new((64, 96));
    private static CollisionData Empty(int x, int y) => default;
    private static CollisionData Room(int x, int y) =>
        x >= 96 || y < 64 || y >= 128 ? (CollisionData)0x33 : default;

    [Theory]
    [InlineData(true, false, 1024, 0, 8)]
    [InlineData(false, false, -1024, 0, 8)]
    [InlineData(true, true, 722, -722, 10)]
    [InlineData(false, true, -722, -722, 10)]
    public void ClawLaunchUsesSavedHeightAndTicksTheSelectedScript(bool right, bool above, int dx, int dy, int script)
    {
        var shot = Child.FromRole(0, (64.5, 96.25), right, above);
        Assert.Equal(new Vector(64, 96), shot.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(dx), FixedSingle.FromSubpixels(dy)), shot.Velocity);
        Assert.Equal(script, shot.Script);
        Assert.Equal(4, shot.Health);
        Assert.Equal(0x0D, shot.Receiver);
        int first = above ? 11 : 8;
        for (int i = 1; i <= 20; i++)
        {
            Assert.Equal(first + ((i / 5) switch { 1 or 3 => 1, 2 => 2, _ => 0 }), shot.Pose);
            shot.Advance(default, body, default, Empty);
        }
    }

    [Fact]
    public void ClawStopsOneMoveShortAndSignalsTheOwnerExactlyOnce()
    {
        var shot = new Child(Kind.Claw, (64, 96), true);
        for (int i = 0; i < 3; i++) shot.Advance(default, body, default, Room);
        Assert.Equal(Child.Phase.Returning, shot.State);
        Assert.Equal(3, shot.DistanceTicks);
        Assert.Equal(new Vector(73, 96), shot.Origin);
        Assert.Equal(new Vector(-4, 0), shot.Velocity);
        Assert.Equal(7, shot.Script);
        Assert.Equal(10, shot.Pose);
        shot = BossSnapshot.Restore(shot);
        for (int i = 0; i < 2; i++)
        {
            shot.Advance(default, body, default, Room);
            Assert.False(shot.ClawReturned);
        }
        Assert.Equal(new Vector(65, 96), shot.Origin);
        shot.Advance(default, body, default, Room);
        Assert.Equal(new Vector(65, 96), shot.Origin);
        Assert.True(shot.Retiring);
        Assert.True(shot.ClawReturned);
        shot.Advance(default, body, default, Room);
        Assert.False(shot.ClawReturned);
        Assert.True(shot.Retired);
    }

    [Fact]
    public void DiagonalClawReversesBothComponentsOnOnlyACeilingHit()
    {
        var shot = new Child(Kind.Claw, (64, 84), false, true);
        shot.Advance(default, body, default, Room);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(722), FixedSingle.FromSubpixels(722)), shot.Velocity);
        Assert.Equal(9, shot.Script);
        Assert.Equal(13, shot.Pose);
        Assert.Equal(82, shot.Origin.Y.Floor());
        Assert.Equal(1, shot.DistanceTicks);
    }

    [Fact]
    public void EighthContactPrecedesOneMoreMoveThenAimAndDelayedOffscreenRetirement()
    {
        var shot = Child.FromRole(2, (64, 96), true, false);
        Vector target = (1, 76);
        for (int i = 0; i < 6; i++) shot.Advance(default, body, target, Room);
        Assert.Equal(7, shot.ContactsLeft);
        Assert.Equal(new Vector(87, 96), shot.Origin);
        Assert.Equal(new Vector(0, -4), shot.Velocity);
        Assert.Equal(28, shot.Pose);
        for (int i = 0; i < 100 && shot.ContactsLeft > 0; i++) shot.Advance(default, body, target, Room);
        Assert.Equal(0, shot.ContactsLeft);
        Assert.Equal(Child.Phase.Bouncing, shot.State);
        Assert.Equal(new Vector(87, 72), shot.Origin);
        Assert.Equal(new Vector(0, 4), shot.Velocity);
        shot.Advance(default, body, target, Room);
        Assert.Equal(new Vector(87, 76), shot.Origin);
        Assert.Equal(Child.Phase.Aimed, shot.State);
        Assert.Equal(new Vector(-4, 0), shot.Velocity);
        for (int i = 0; i < 30; i++) shot.Advance(default, body, target, Room);
        Assert.Equal(-33, shot.Origin.X.Floor());
        Assert.False(shot.Visible);
        Assert.False(shot.Retiring);
        shot.Advance(default, body, target, Room);
        Assert.Equal(-37, shot.Origin.X.Floor());
        Assert.True(shot.Retiring);
    }

    [Fact]
    public void VolleyChecksOverlapBeforeMotionAndSkipsPlayerWriteOnLocalHeightBoundary()
    {
        var shot = new Child(Kind.Volley, (64, 409), false);
        Vector player = (61.5, 409.25);
        shot.Advance((0, 256), body, player, Empty, playerOverlap: true);
        Assert.True(shot.CapturePlayer);
        Assert.Equal(Child.Phase.Attaching, shot.State);
        Assert.Equal(new Vector(64, 409), shot.Origin);
        shot.Advance((0, 256), body, player, Empty);
        Assert.Equal(new Vector(61, 423), shot.Origin);
        Assert.Equal(new Vector(0, -1), shot.Velocity);
        Assert.False(shot.HoldPlayer);
        shot.Advance((0, 256), body, player, Empty);
        Assert.Equal(new Vector(0, -0.75), shot.Velocity);
        Assert.Equal(new Vector(61.5, 408.25), shot.HeldPlayerOrigin);
        Assert.True(shot.HoldPlayer);
        shot = BossSnapshot.Restore(shot);
        for (int i = 0; i < 6; i++) shot.Advance((0, 256), body, player, Empty);
        Assert.True(shot.HoldPlayer);
        Assert.False(shot.ReleasePlayer);
        shot.Advance((0, 256), body, player, Empty);
        Assert.Equal(new Vector(61, 424), shot.Origin);
        Assert.True(shot.ReleasePlayer);
        Assert.False(shot.HoldPlayer);
        Assert.False(shot.HitPlayer);
        Assert.True(shot.Retiring);
    }

    [Fact]
    public void ContactMovesOppositeFacingAndWritesPlayerBeforeWallCorrection()
    {
        Vector player = (88.5, 96.25);
        var shot = Child.FromRole(6, player, true, false);
        static CollisionData Left(int x, int y) => x < 64 ? (CollisionData)0x33 : default;
        shot.Advance(default, body, player, Left);
        Assert.True(shot.CapturePlayer);
        Assert.False(shot.HoldPlayer);
        Assert.False(shot.Visible);
        Assert.Equal(new Vector(-4, 0), shot.Velocity);
        shot.Advance(default, body, player, Left);
        Assert.Equal(new Vector(84.5, 96.25), shot.HeldPlayerOrigin);
        Assert.False(shot.HitPlayer);
        shot.Advance(default, body, player, Left);
        Assert.Equal(new Vector(80.5, 96.25), shot.HeldPlayerOrigin);
        Assert.Equal(new Vector(82, 96), shot.Origin);
        Assert.True(shot.HoldPlayer);
        Assert.True(shot.ReleasePlayer);
        Assert.True(shot.HitPlayer);
        Assert.Equal(6, shot.ContactDamage);
        shot.Advance(default, body, player, Left);
        Assert.False(shot.HitPlayer);
        Assert.True(shot.Retired);
    }

    [Fact]
    public void FirstContactProbesRightEvenWhenHeadingLeftAndUnusedRoleFreesItsSlot()
    {
        var shot = new Child(Kind.Contact, (80, 96), true);
        shot.Advance(default, body, default, Room);
        Assert.False(shot.CapturePlayer);
        Assert.True(shot.HitPlayer);
        Assert.True(shot.Retiring);
        Assert.True(Child.FromRole(4, default, true, false).Retired);
    }

    [Fact]
    public void LosingThePlayerAbortsTheCarryWithoutImpact()
    {
        var shot = new Child(Kind.Contact, (80, 96), false);
        shot.Advance(default, body, default, Empty);
        shot.Advance(default, body, default, Empty, playerAlive: false);
        Assert.True(shot.ReleasePlayer);
        Assert.False(shot.CapturePlayer);
        Assert.False(shot.HitPlayer);
        Assert.True(shot.Retired);
    }
}
