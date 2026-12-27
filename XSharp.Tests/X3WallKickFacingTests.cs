using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData("x3", false, Keys.LEFT, Direction.LEFT)]
    [InlineData("x3", true, Keys.RIGHT, Direction.RIGHT)]
    [InlineData("x3", true, Keys.NONE, Direction.LEFT)]
    [InlineData("x3", false, Keys.RIGHT, Direction.RIGHT)]
    // Gator Capsule 831..832 and 1022..1023 turn at dash speed,
    // 1495..1496 at walk speed. Both use $08:9865 -> $BEB3.
    [InlineData("x2", false, Keys.LEFT, Direction.LEFT)]
    [InlineData("x2", true, Keys.RIGHT, Direction.RIGHT)]
    [InlineData("x2", true, Keys.NONE, Direction.LEFT)]
    [InlineData("custom", false, Keys.LEFT, Direction.RIGHT)]
    public void WallKickTurnsOnTheFirstControlledX3AscentUpdate(string profile, bool leftWall, Keys input, Direction expected)
    {
        // Catfish heart 209..223 and the mirrored turn in neons 485..486.
        engine.PlayerProfile = PlayerProfile.FromName(profile);
        for (int y = 176; y <= 320; y += 16)
            engine.World.ForegroundLayout.AddMap((leftWall ? 192 : 240, y), CollisionData.SOLID);
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(profile == "x2" ? PlayerPhysicsProfile.MegaManX2 : PlayerPhysicsProfile.MegaManX3);
        player.ClearFloorContact();
        player.Fall();
        var wall = leftWall ? Direction.LEFT : Direction.RIGHT;
        var toward = leftWall ? Keys.LEFT : Keys.RIGHT;
        player.Direction = wall;
        player.Origin = (leftWall ? 214 : 233, 250);
        player.Velocity = (leftWall ? -1 : 1, 0);
        player.PushKeys(toward);
        for (int age = 1; age <= 13; age++)
            player.Tick(Keys.JUMP | (age <= 5 ? toward : age >= 10 ? input : Keys.NONE));
        Assert.Equal(13, player.WallJumpAge);
        var position = player.Origin;
        var speed = player.Velocity;
        player.Tick(input | Keys.JUMP);
        Assert.Equal(14, player.WallJumpAge);
        Assert.Equal(position, player.Origin);
        Assert.Equal(speed, player.Velocity);
        Assert.Equal(wall, player.Direction);

        player.Tick(input | Keys.JUMP);
        Assert.False(player.WallJumping);
        Assert.Equal(expected, player.Direction);
        if (profile is "x2" or "x3")
        {
            var vx = input == Keys.LEFT ? -376 : input == Keys.RIGHT ? 376 : 0;
            var velocity = new Vector(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-851));
            Assert.Equal(velocity, player.Velocity);
            Assert.Equal(position + velocity, player.Origin);
        }
    }
}
