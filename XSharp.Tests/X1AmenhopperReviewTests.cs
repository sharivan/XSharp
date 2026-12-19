using XSharp.Enemies.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1AmenhopperReviewTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void OverlapsBecomeEligibleOnlyAfterTheFirstDraw(bool grounded, bool playerHit)
    {
        var shot = new AmenhopperProjectileMotion((100.5, 200.25));
        var calls = new List<string>();
        void Step() => AmenhopperProjectile.AdvanceLive(shot,
            () => { calls.Add("random"); return 0; },
            q => { calls.Add("terrain"); return new(q.Moved, grounded ? (byte) 4 : (byte) 0, 0); },
            () => { calls.Add("player"); return playerHit; },
            () => { calls.Add("weapon"); return 255; },
            row => calls.Add($"drop {row}"),
            () => { calls.Add("draw"); return true; });

        Step();
        Assert.Equal(new[] { "random", "terrain", "draw" }, calls);
        Assert.True(shot.RequestsDraw);
        Assert.False(shot.Finished);
        Assert.False(shot.RequestsExplosion);
        Assert.Equal(grounded ? 6 : 2, shot.Mode);
        Assert.Equal(24, shot.Remaining);
        Assert.Equal(9, shot.Animation.Frame);
        Assert.Equal(new Vector(100.5, 200.25), shot.Origin);
        Assert.Equal(0, shot.Upward);

        calls.Clear();
        Step();
        var expected = new List<string>();
        if (!grounded)
            expected.Add("terrain");
        expected.Add("player");
        if (!playerHit)
        {
            expected.Add("weapon");
            expected.Add("drop 255");
        }
        Assert.Equal(expected, calls);
        Assert.True(shot.Finished);
        Assert.True(shot.RequestsExplosion);
        Assert.False(shot.RequestsDraw);
        Assert.Equal(grounded ? 23 : 24, shot.Remaining);
        Assert.Equal(grounded ? 0 : -64, shot.Upward);
        Assert.Equal(new Vector(100.5, grounded ? 200.25 : 200.5), shot.Origin);
    }

    [Fact]
    public void FailedInitialDrawRemovesTheProjectileBeforeAnyOverlapCanExplodeIt()
    {
        var shot = new AmenhopperProjectileMotion((100, 200));
        AmenhopperProjectile.AdvanceLive(shot, () => 0, q => new(q.Moved, 0, 0),
            () => true, () => 255, _ => Assert.Fail("Unexpected item drop."), () => false);
        Assert.True(shot.Finished);
        Assert.False(shot.RequestsDraw);
        Assert.False(shot.RequestsExplosion);
    }
}
