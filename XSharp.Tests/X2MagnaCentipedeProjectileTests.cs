using XSharp.Bosses.X2;
using Xunit;
using Shot = XSharp.Bosses.X2.MagnaCentipedeProjectile;

namespace XSharp.Tests;

public sealed class X2MagnaCentipedeProjectileTests
{
    [Theory]
    [InlineData(false, false, 384, 320, 256)]
    [InlineData(true,  false, 384, 448,   0)]
    [InlineData(false, true,  128, 192, 256)]
    [InlineData(true,  true,  128,  64,   0)]
    public void EachFanMirrorsItsOwnOriginAndAngles(bool right, bool inverted, int first, int middle, int last)
    {
        int[] fan = [first, middle, last];
        for (int role = 0; role < 3; role++)
        {
            var shot = Shot.Create(128, 128, role, right, inverted);
            Assert.Equal(fan[role], shot.Angle);
            int x = (128 + (role == 0 ? 0 : right ? 16 : -16)) << 8;
            int y = (128 + (role == 2 ? 0 : inverted ? 16 : -16)) << 8;
            shot.Advance(64, 64, 0, 0);
            Assert.True(shot.Visible);
            Assert.False(shot.Contact);
            Assert.Equal(0, shot.Horizontal);
            shot.Advance(64, 64, 0, 0);
            Assert.True(shot.Contact);
            Assert.Equal((x, y), (shot.X256, shot.Y256));
            Assert.Equal(0, shot.AnimationAge);
            if (role == 2)
                Assert.Equal(right ? 1023 : -1024, shot.Horizontal);
            if (role == 0)
                Assert.Equal(inverted ? -1023 : 1024, shot.Upward);

            for (int i = 1; i <= 9; i++)
            {
                shot.Advance(64, 64, 0, 0);
                Assert.Equal(fan[role], shot.Angle);
                Assert.Equal((x + i * shot.Horizontal, y - i * shot.Upward), (shot.X256, shot.Y256));
                Assert.Equal(i, shot.AnimationAge);
            }
            shot.Advance(right ? 0 : 256, shot.Y256 >> 8, 0, 0);
            Assert.Equal((fan[role] + (right ^ inverted ? 4 : -4)) & 511, shot.Angle);
        }
    }

    [Fact]
    public void StopsTurningAfterNinetyMovesAndRestoresAtTheBoundary()
    {
        var shot = Shot.Create(500, 500, 2, true, false);
        // Keep the aim away from the current heading through the steering interval.
        void Move(Shot s)
        {
            int x = s.X256 >> 8, y = s.Y256 >> 8;
            s.Advance(x - 24 + (s.Angle < 128 ? -80 : 80), y, x - 128, y - 112);
        }
        for (int i = 0; i < 91; i++) Move(shot);
        Assert.Equal(320, shot.Angle);
        var copy = BossSnapshot.Restore(shot);
        for (int i = 0; i < 10; i++)
        {
            Move(shot);
            Move(copy);
            Assert.Equal(324, shot.Angle);
            Assert.Equal((shot.X256, shot.Y256, shot.Horizontal, shot.Upward, shot.Angle),
                (copy.X256, copy.Y256, copy.Horizontal, copy.Upward, copy.Angle));
        }
    }

    [Fact]
    public void RightmostRoleAimsTwentyFourPixelsToTheRightOfThePlayer()
    {
        var shot = Shot.Create(128, 128, 2, true, false);
        for (int i = 0; i < 11; i++) shot.Advance(0, 0, 0, 0);
        int x = shot.X256 >> 8;
        var other = BossSnapshot.Restore(shot);
        shot.Advance(x - 23, 128, 0, 0);
        other.Advance(x - 25, 128, 0, 0);
        Assert.Equal(0, shot.Angle);
        Assert.Equal(4, other.Angle);
    }

    [Theory]
    [InlineData(-33, 0, false)]
    [InlineData(-32, -16, true)]
    [InlineData(287, 239, true)]
    [InlineData(288, 0, false)]
    [InlineData(0, 240, false)]
    [InlineData(0, -17, false)]
    public void RetiresOnTheUpdateAfterDrawRejection(int dx, int dy, bool visible)
    {
        var shot = Shot.Create(1024 + dx - 16, 512 + dy, 2, true, false);
        shot.Advance(0, 0, 1024, 512);
        Assert.Equal(visible, shot.Visible);
        Assert.False(shot.Retired);
        shot.Advance(0, 0, 1024, 512);
        Assert.Equal(!visible, shot.Retired);
    }
}
