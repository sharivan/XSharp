using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(5 * 256, 5)]
    [InlineData(5 * 256 + 255, 5)]
    public void FailedFloorSearchNeverMovesPastItsLastProbe(int distance, int pixels)
    {
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.Common);
        player.Origin = (96, 85 + FixedSingle.HALF);
        var collider = player.WorldCollider;
        var start = collider.Box.Origin;
        var limit = FixedSingle.FromSubpixels(distance);
        Assert.False(collider.TryMoveContactFloor(limit));
        Assert.Equal(start, collider.Box.Origin);
        Assert.False(collider.MoveContactFloor(limit));
        Assert.Equal(start.Y + pixels, collider.Box.Origin.Y);
    }

    [Fact]
    public void FallingRoadApproachWaitsForCenterBeforeLandingAndJumping()
    {
        // Intro falling floor, frames 201..205. Translate the $05/$39 column
        // by whole tiles, keeping the preceding cell empty and all fractions.
        var foreground = engine.World.ForegroundLayout;
        foreground.AddMap((128, 128), CollisionData.SLOPE_16_12);
        foreground.AddMap((128, 144), CollisionData.UP_SLOPE_BASE);
        // $84:978F skips the side probe. The center reaches the base on the
        // next update and sets contact before $81:856B consumes it.
        CheckFallingRoadSteps(966072, 96649, 1216,
            (Keys.RIGHT, 966448, 97929, 1280, PlayerState.FALL, false),
            (Keys.RIGHT, 966824, 98249, 1344, PlayerState.FALL, true),
            (Keys.RIGHT, 967200, 98249, 0, PlayerState.WALK, true),
            (Keys.RIGHT | Keys.JUMP, 967576, 96950, -1299, PlayerState.JUMP, false));
    }

    [Fact]
    public void FallingRoadTangentKeepsTheFallUntilTheCenterPenetratesTheSlope()
    {
        // Intro falling floor, 221..224. At 222 the center of the feet
        // is exactly tangent. $84:979E rejects equality. The next tick
        // retains the integrated fraction and VY, then $81:856B lands.
        var foreground = engine.World.ForegroundLayout;
        foreground.AddMap((144, 128), CollisionData.SLOPE_12_8);
        foreground.AddMap((160, 128), CollisionData.SLOPE_8_4);
        foreground.AddMap((144, 144), CollisionData.UP_SLOPE_BASE);
        foreground.AddMap((160, 144), CollisionData.UP_SLOPE_BASE);
        CheckFallingRoadSteps(973592, 95639, 704,
            (Keys.RIGHT, 973968, 96407, 768, PlayerState.FALL, false),
            (Keys.RIGHT, 974344, 96471, 832, PlayerState.FALL, true),
            (Keys.RIGHT, 974720, 96215, 0, PlayerState.WALK, true));
    }

    private void CheckFallingRoadSteps(int initialX, int initialY, int initialVy,
        params (Keys Input, int X, int Y, int Vy, PlayerState State, bool Landed)[] steps)
    {
        const int offsetX = 3648, offsetY = 256;
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        player.Fall();
        player.ClearFloorContact();
        var speed = FixedSingle.FromSubpixels(376);
        player.SetAirSpeed(speed);
        player.Velocity = (speed, FixedSingle.FromSubpixels(initialVy));
        player.Origin = (FixedSingle.FromSubpixels(initialX) - offsetX, FixedSingle.FromSubpixels(initialY) - offsetY);
        player.PushKeys(Keys.RIGHT);
        player.PushKeys(Keys.RIGHT);

        foreach (var (input, x, y, vy, state, landed) in steps)
        {
            player.Tick(input);
            Assert.Equal(FixedSingle.FromSubpixels(x) - offsetX, player.Origin.X);
            Assert.Equal(FixedSingle.FromSubpixels(y) - offsetY, player.Origin.Y);
            Assert.Equal(speed, player.Velocity.X);
            Assert.Equal(FixedSingle.FromSubpixels(vy), player.Velocity.Y);
            Assert.Equal(state, player.State);
            Assert.Equal(landed, player.Landed);
        }
    }
}
