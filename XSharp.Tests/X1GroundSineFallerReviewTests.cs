using XSharp.Enemies.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1GroundSineFallerReviewTests
{
    private static X1TerrainResult Air(GroundSineFallerQuery query)
    {
        return new(query.Moved, 0, 0, 0, 255, query.Gravity);
    }

    [Theory]
    [InlineData(0, -32, 4)]
    [InlineData(0, -31, 2)]
    [InlineData(0, -1, 2)]
    [InlineData(0, 32, 2)]
    [InlineData(0, 33, 4)]
    [InlineData(24, -8, 4)]
    [InlineData(24, -7, 2)]
    public void DescentChecksBothBorrowAndWrappedDifferenceAfterMoving(int cameraTop, int movedY, int mode)
    {
        var placement = new Vector(100, movedY - 2);
        var body = new GroundSineFallerMotion(placement);
        var script = (body.Animation.ScriptAddress, body.Animation.Remaining);
        body.Advance(placement, cameraTop, Air);

        Assert.Equal(mode, body.Mode);
        Assert.Equal(0, body.Phase);
        Assert.Equal(new Vector(100, movedY), body.Origin);
        Assert.Equal(-512, body.Upward);
        Assert.Equal(0, body.Horizontal);
        Assert.NotEqual(script, (body.Animation.ScriptAddress, body.Animation.Remaining));

        body.Advance(placement, cameraTop, Air);
        Assert.Equal(mode == 4 ? 2 : 0, body.Phase);
        Assert.Equal(new Vector(100, mode == 4 ? movedY : movedY + 2), body.Origin);
        Assert.Equal(mode == 4 ? -64 : -512, body.Upward);
    }

    [Theory]
    [InlineData(263, 199, 2)]
    [InlineData(264, 8, 6)]
    [InlineData(8, 200, 6)]
    [InlineData(-1, 8, 6)]
    [InlineData(8, -1, 6)]
    public void EscapeUsesUnsignedAnchorAndPlayerWords(int playerX, int playerY, int mode)
    {
        var body = new GroundSineFallerMotion((8, 8));
        var player = new Vector(playerX, playerY);
        body.Advance(player, 0, Air);
        Assert.Equal(mode, body.Mode);
        Assert.Equal(0, body.Phase);
        Assert.Equal(new Vector(8, 10), body.Origin);
        Assert.Equal(-512, body.Upward);

        body.Advance(player, 0, Air);
        Assert.Equal(mode == 6 ? 1 : 0, body.Phase);
        Assert.Equal(new Vector(8, mode == 6 ? 6 : 12), body.Origin);
        Assert.Equal(mode == 6 ? 1024 : -512, body.Upward);
    }
}
