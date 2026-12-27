using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X3GravityWellPlatformControllerLandsWalksAndJumpsFromTheSharedEdge()
    {
        // Catfish climb, X3 USA. Seed state 768 relative to (960,768).
        // Subsequent positions, speeds and support bits are assertions only.
        var (player, platform) = PrepareStationaryGravitySupport();
        static Vector Subpixels(int x, int y) =>
            new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
        player.SetFiringPose(PlayerState.FALL, Direction.LEFT, 0);
        player.SetAirSpeed(player.Physics.DashSpeed);
        player.ClearFloorContact();
        player.Origin = Subpixels(35354, 25139);
        player.Velocity = Subpixels(-885, 256);
        player.PushKeys(Keys.LEFT | Keys.DASH);
        player.PushKeys(Keys.LEFT);
        StepGravityPlatform(platform);
        StepGravityPlatform(platform);
        Assert.Equal(Direction.NONE, GravityPlatformContact(player));

        (Keys Input, int X, int Y, int Vx, int Vy, Direction Support)[] rows =
        [
            (Keys.LEFT, 34469, 25459, -885, 320, Direction.DOWN),
            (Keys.LEFT, 34093, 25459, -376, 0, Direction.DOWN),
            (Keys.LEFT, 33717, 25459, -376, 0, Direction.DOWN),
            (Keys.LEFT, 33341, 25459, -376, 0, Direction.DOWN),
            (Keys.UP,   33341, 25459, -376, 0, Direction.DOWN),
            (Keys.NONE, 33341, 25459,    0, 0, Direction.DOWN),
            (Keys.RIGHT, 33341, 25459,    0, 0, Direction.DOWN),
            (Keys.RIGHT, 33717, 25459,  376, 0, Direction.DOWN),
            (Keys.RIGHT, 34093, 25459,  376, 0, Direction.DOWN),
            (Keys.RIGHT, 34469, 25459,  376, 0, Direction.DOWN),
            (Keys.RIGHT, 34845, 25459,  376, 0, Direction.DOWN),
            (Keys.RIGHT | Keys.JUMP, 35221, 24160, 376, -1299, Direction.NONE)
        ];
        foreach (var row in rows)
        {
            player.Tick(row.Input);
            StepGravityPlatform(platform);
            Assert.Equal(Subpixels(row.X, row.Y), player.Origin);
            Assert.Equal(Subpixels(row.Vx, row.Vy), player.Velocity);
            Assert.Equal(row.Support, GravityPlatformContact(player));
        }
        Assert.True(player.Jumping || player.GoingUp);
        Assert.False(player.Landed);
    }
}
