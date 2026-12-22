using XSharp.Enemies.X2;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class CannonDriverBikeSignalTests
{
    [Fact]
    public void CannonDriverBreakupUsesTheDetachedBikeBeforeMotionAndPublishesOnlyOnce()
    {
        var bike = new X2IntroBikeSignal();
        Assert.False(bike.Advance((0xD40, 658)));
        Assert.False(bike.Advance((3743.75, 658)));
        Assert.False(bike.Advance((3748.25, 658)));
        Assert.Equal(new Vector(3748, 658), bike.Origin);
        Vector player = (3920, 608);
        for (int i = 1; i <= 27; i++)
        {
            Assert.False(bike.Advance(player));
            Assert.Equal(new Vector(3748 + 12 * i, 658), bike.Origin);
        }
        Assert.False(bike.Released);

        using var buffer = new MemoryStream();
        using var serializer = new BinarySerializer(buffer);
        serializer.WriteObject(bike);
        buffer.Position = 0;
        bike = Assert.IsType<X2IntroBikeSignal>(serializer.ReadObject());

        // Native frame 1731, type 14 in slot $1838. X has already left the bike.
        Assert.True(bike.Advance(player));
        Assert.Equal(new Vector(4072, 658), bike.Origin);
        Assert.True(bike.Released);
        Assert.False(bike.Advance((4096, 644)));
        Assert.True(bike.Released);
    }

    [Fact]
    public void CannonDriverBikeDetachesAtInclusiveThresholdAndIgnoresSubsequentPlayerMotion()
    {
        var bike = new X2IntroBikeSignal();
        Assert.False(bike.Advance((0xD40, 658)));
        Assert.False(bike.Advance((0xEA0, 658)));
        Assert.False(bike.Advance((0xFE0, 600)));
        Assert.Equal(new Vector(0xEAC, 658), bike.Origin);
    }
}
