using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2MagnaCentipedeCaptureTests
{
    [Fact]
    public void PullUsesAStoredTargetAndEightPixelsIsStillOutside()
    {
        var role = new MagnaCentipedeCaptureControl();
        role.BeginPull(80, 110, 92, 110);
        Assert.True(role.Pull(0x178, Keys.NONE));
        Assert.Equal(84 << 8, role.X256);
        Assert.True(role.Pulling);
        Assert.False(role.Arrived);
        Assert.True(role.Pull(0x178, Keys.LEFT));
        Assert.Equal((88 << 8) - 0x178, role.X256);
        Assert.True(role.Arrived);
        Assert.False(role.Pull(0x178, Keys.NONE));
        role.Cancel();
        Assert.False(role.Arrived);
    }

    [Fact]
    public void PullExpiresBeforeTestingArrivalAndFreshButtonsCountOnce()
    {
        var role = new MagnaCentipedeCaptureControl();
        role.BeginPull(0, 32, 484, 32);
        for (int i = 0; i < 119; i++)
            Assert.True(role.Pull(0, Keys.NONE));
        Assert.Equal(1, role.Remaining);
        Assert.True(role.Pull(0, Keys.NONE));
        Assert.False(role.Arrived);
        Assert.False(role.Pulling);
        Assert.True(role.Struggle(Keys.SHOT | Keys.JUMP));
        Assert.False(role.Struggle(Keys.JUMP));
        Assert.True(role.Struggle(Keys.SHOT | Keys.JUMP));
        Assert.False(role.Struggle(Keys.SHOT | Keys.JUMP));
    }

    [Fact]
    public void PullProjectsBothAxesAndRightHasPriority()
    {
        var role = new MagnaCentipedeCaptureControl();
        role.BeginPull(20, 20, 50, 60);
        role.Pull(0x178, Keys.LEFT | Keys.RIGHT);
        Assert.Equal(614, role.SpeedX);
        Assert.Equal(819, role.SpeedY);
        Assert.Equal((20 << 8) + 614 + 0x178, role.X256);
        Assert.Equal((20 << 8) + 819, role.Y256);
    }

    [Theory]
    [InlineData(0, false, false, 126, 57)]
    [InlineData(2, true, false, 76, 57)]
    [InlineData(4, false, true, 113, 147)]
    [InlineData(0x46, true, true, 102, 134)]
    public void GripUsesByteIndexAndHonorsTheDetachedMarker(byte marker, bool right, bool inverted, int x, int y)
    {
        var role = new MagnaCentipedeCaptureControl();
        role.Grip(100, 100, marker, right, inverted);
        role.Grip(255, 255, 0x90, right, inverted);
        Assert.Equal(x << 8, role.X256);
        Assert.Equal(y << 8, role.Y256);
    }

    [Fact]
    public void ThrowPublishesTheContactPoseAndReleasesOnTheFollowingTurn()
    {
        var role = new MagnaCentipedeCaptureControl();
        role.Grip(100, 100, 2, true, false);
        role.BeginThrow(true);
        Assert.Equal(0, role.SpeedY);
        Assert.True(role.Throw((x, _) => x >= 96 ? (CollisionData)0x3B : CollisionData.NONE));
        Assert.Equal(80 << 8, role.X256);
        Assert.Equal((57 << 8) + 64, role.Y256);
        for (int i = 0; i < 3; i++)
            Assert.True(role.Throw((x, _) => x >= 96 ? (CollisionData)0x3B : CollisionData.NONE));
        Assert.Equal(89 << 8, role.X256);
        Assert.False(role.Throw((_, _) => CollisionData.NONE));
        Assert.False(role.Throwing);
    }

    [Fact]
    public void NoTerrainGivesFiftyNineMotionUpdatesBeforeRelease()
    {
        var role = new MagnaCentipedeCaptureControl();
        role.Grip(300, 100, 2, false, false);
        role.BeginThrow(false);
        for (int i = 1; i < 60; i++)
            Assert.True(role.Throw((_, _) => CollisionData.NONE));
        Assert.False(role.Throw((_, _) => CollisionData.NONE));
        Assert.Equal((324 - 4 * 59) << 8, role.X256);
        Assert.Equal((57 << 8) + 64 * 59 * 60 / 2, role.Y256);
    }
}

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(2, 0x375, false)]
    [InlineData(3, -0x301, true)]
    [InlineData(3, -0x300, false)]
    [InlineData(3, 0x2FF, false)]
    [InlineData(3, 0x300, true)]
    public void MagnaCentipedeThirdDrainInjectsSideContactsOnlyAtFastSpeeds(int drain, int vx, bool expected)
    {
        var player = CapturePlayer();
        typeof(Sprite).GetProperty(nameof(Sprite.CheckCollisionWithWorld))!.SetValue(player, false);
        typeof(Sprite).GetProperty(nameof(Sprite.CheckCollisionWithSolidSprites))!.SetValue(player, true);
        player.Velocity = new Vector(FixedSingle.FromSubpixels(vx), 0);
        player.ApplyMagneticContacts(drain);
        Assert.Equal(expected, player.BlockedLeft);
        Assert.Equal(expected, player.BlockedRight);
    }

    [Theory]
    [InlineData(3, -0x500, -0x500)]
    [InlineData(4, -0x500, -0x380)]
    [InlineData(4, -0x4FF, -0x4FF)]
    [InlineData(4, 0x540, 0x540)]
    public void MagnaCentipedeFourthDrainDoesNotClampFalling(int drain, int vy, int expected)
    {
        var player = CapturePlayer();
        player.Velocity = new Vector(1, FixedSingle.FromSubpixels(vy));
        player.ApplyMagneticJumpLimit(drain);
        Assert.Equal(new Vector(1, FixedSingle.FromSubpixels(expected)), player.Velocity);
    }
}
