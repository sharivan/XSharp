using Xunit;

namespace XSharp.LevelEditing.Tests;

public sealed class BackgroundRepeatTests
{
    [Theory]
    [InlineData(1, -0.5, 255.5)]
    [InlineData(1, 257, 1)]
    [InlineData(2, -513, 511)]
    [InlineData(3, 512, 0)]
    public void RepeatingBackgroundUsesAtMostTwoAvailableScenes(int columns, double source, double expected)
    {
        var repeat = new XSharp.Engine.World.BackgroundRepeat(columns);
        Assert.Equal(columns == 1 ? 256 : 512, repeat.Width);
        Assert.Equal(expected, (double)repeat.Wrap((XSharp.Math.Fixed.FixedSingle)source));
    }
}
