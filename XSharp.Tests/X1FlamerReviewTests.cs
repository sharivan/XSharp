using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1FlamerReviewTests
{
    [Theory]
    [InlineData(0, 100, -1, 100, Direction.RIGHT)]
    [InlineData(-1, 100, 0, 100, Direction.LEFT)]
    [InlineData(100, 0, 100, -1, Direction.RIGHT)]
    [InlineData(100, -1, 100, 0, Direction.RIGHT)]
    public void AttackRejectsOppositeEndsOfAWordAndRetriesImmediately(
        int x, int y, int playerX, int playerY, Direction expectedFacing)
    {
        var origin = new Vector(x, y);
        var body = new FlamerMotion(origin, Direction.LEFT);
        var links = new List<(byte, byte, Direction)>();
        bool Emit(byte part, byte distance, Direction facing)
        {
            links.Add((part, distance, facing));
            return true;
        }

        for (int i = 0; i < 4; i++)
            body.Advance(origin, (playerX, playerY), Emit);

        Assert.Empty(links);
        Assert.Equal(expectedFacing, body.Facing);
        Assert.Equal(2, body.Mode);
        Assert.Equal(0, body.Wait);
        Assert.Equal(origin, body.Origin);

        body.Advance(origin, origin, Emit);

        Assert.Equal(((byte) 1, (byte) 15, Direction.RIGHT), Assert.Single(links));
        Assert.Equal(4, body.Mode);
        Assert.Equal(80, body.Wait);
        var firing = new NativeSpriteAnimation();
        FlamerMotion.SetAnimation(firing, 1);
        FlamerMotion.AdvanceAnimation(firing);
        Assert.Equal(firing.ScriptAddress, body.Animation.ScriptAddress);
        Assert.Equal(firing.Frame, body.Animation.Frame);
    }
}
