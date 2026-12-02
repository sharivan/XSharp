using XSharp.Enemies.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class CannonDriverDropTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(127, 0)]
    [InlineData(128, 1)]
    [InlineData(215, 1)]
    [InlineData(216, 2)]
    [InlineData(255, 2)]
    public void NativeRowFourBoundariesSelectTheOriginalHealthOrNoDrop(byte random, byte expected)
    {
        Assert.Equal(expected, (byte) CannonDriverDrop.Select(random));
    }

    [Fact]
    public void AllRandomBytesProduceTheOriginal128None88SmallAnd40BigHealthDistribution()
    {
        var outcomes = Enumerable.Range(0, 256).Select(i => CannonDriverDrop.Select((byte) i)).ToArray();
        Assert.Equal(128, outcomes.Count(x => x == CannonDriverDropKind.None));
        Assert.Equal(88, outcomes.Count(x => x == CannonDriverDropKind.SmallHealth));
        Assert.Equal(40, outcomes.Count(x => x == CannonDriverDropKind.BigHealth));
    }
}
