using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false)] // Tornado Fang, 1422..1424, jump request.
    [InlineData(true)]  // Frost Shield, 3560..3562, falling.
    public void CrablasterSparkRecoilStartsOnTheNextPlayerDispatch(bool falling)
    {
        var (player, spark) = falling
            ? PrepareCrablasterSpark(0x13D8, 160, 8, 0xF8, 20)
            : PrepareCrablasterSpark(0x1498, 208, 0xF4, 0x50, 22);
        for (int step = 0; step < (falling ? 16 : 7); step++)
            AdvanceSparkActor(spark);

        var position = falling ? new Vector(117.92578125, 91.2265625) : new Vector(175.6484375, 143.234375);
        var incoming = new Vector(0, FixedSingle.FromSubpixels(falling ? 192 : -1363));
        var action = falling ? PlayerState.FALL : PlayerState.JUMP;
        int remaining = falling ? 17 : 19;
        player.SetFiringPose(action, Direction.RIGHT, 0);
        player.Origin = position;
        player.Velocity = incoming;
        AdvanceSparkActor(spark);

        Assert.Equal(remaining, player.Health.Floor());
        Assert.Equal(action, player.State);
        Assert.Equal(position, player.Origin);
        Assert.Equal(incoming, player.Velocity);
        // +30 already inhibits a second receiver even while the old action is visible.
        spark.Hurt(player, spark.ContactDamage);
        Assert.Equal(remaining, player.Health.Floor());

        player.Tick(Keys.NONE);
        Assert.True(player.TakingDamage);
        Assert.Equal(position, player.Origin);
        Assert.Equal(new Vector(-0.5390625, -2), player.Velocity);
        AdvanceSparkActor(spark);
        player.Tick(Keys.NONE);
        var motion = new Vector(-0.5390625, -1.75);
        Assert.Equal(position + motion, player.Origin);
        Assert.Equal(motion, player.Velocity);
        Assert.Equal(remaining, player.Health.Floor());
    }
}
