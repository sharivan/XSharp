using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void MothSlopeContactPreservesAirVelocityUntilTheFollowingWalkUpdate()
    {
        // Moth (begin with burner), samples 556..559, translated by whole tiles.
        const int offsetX = 704, offsetY = 560;
        var foreground = engine.World.ForegroundLayout;
        foreground.AddMap((128, 128), CollisionData.SLOPE_16_8);
        foreground.AddMap((144, 128), CollisionData.SLOPE_8_0);
        foreground.AddMap((128, 144), CollisionData.UP_SLOPE_BASE);
        foreground.AddMap((144, 144), CollisionData.UP_SLOPE_BASE);
        foreground.AddMap((160, 128), CollisionData.UP_SLOPE_BASE);
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManX2);
        player.Fall();
        player.ClearFloorContact();
        var speed = FixedSingle.FromSubpixels(885);
        player.SetAirSpeed(speed);
        player.Velocity = (speed, FixedSingle.FromSubpixels(512));
        player.Origin = (FixedSingle.FromSubpixels(217518) - offsetX, FixedSingle.FromSubpixels(172781) - offsetY);
        player.PushKeys(Keys.RIGHT);
        player.PushKeys(Keys.RIGHT);

        Check(218403, 173101, 885, 576, PlayerState.FALL);
        Check(218779, 173101, 376, 0, PlayerState.WALK);
        Check(219155, 172845, 376, 0, PlayerState.WALK);

        void Check(int x, int y, int vx, int vy, PlayerState pose)
        {
            player.Tick(Keys.RIGHT);
            Assert.Equal(FixedSingle.FromSubpixels(x) - offsetX, player.Origin.X);
            Assert.Equal(FixedSingle.FromSubpixels(y) - offsetY, player.Origin.Y);
            Assert.Equal(FixedSingle.FromSubpixels(vx), player.Velocity.X);
            Assert.Equal(FixedSingle.FromSubpixels(vy), player.Velocity.Y);
            Assert.Equal(pose, player.State);
            Assert.True(player.Landed);
        }
    }
}
