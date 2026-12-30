using XSharp.Engine;
using XSharp.Engine.Entities.Objects;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1FortressPlatformTests
{
    [Theory]
    [InlineData(9, 7)]
    [InlineData(10, 3)]
    public void FortressPlatformsUseTheirOwnDeckAndPivot(int number, int count)
    {
        using var stage = new PackagedStage(originalSlots: true);
        var game = stage.Game;
        stage.LoadX1(number, 0);
        foreach (var point in game.Entities.OfType<PathPlatformPoint>().ToArray())
            point.StartPath();
        game.CompleteGameplaySpawns();
        var platforms = game.Entities.OfType<PathPlatform>().ToArray();
        Assert.Equal(count, platforms.Length);
        foreach (var platform in platforms)
        {
            Assert.Equal(number == 9 ? "HoverPlatform" : X1AirportPrograms.CircuitSheet, platform.SpriteSheetName);
            Assert.Equal(number == 9 ? "Moving" : "Original", platform.CurrentAnimationName);
            Assert.Equal(Vector.NULL_VECTOR, platform.CurrentAnimation.Offset);
            Assert.Equal(number == 9 ? -11 : -18, (platform.Hitbox.Top - platform.Origin.Y).Floor());
        }
    }
}
