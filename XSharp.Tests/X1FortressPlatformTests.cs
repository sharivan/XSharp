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
            // $14 uses $86:DB98, the same primary extents as $0E.
            // The graphic's pivot stays fixed when the solid top moves.
            if (number == 10)
            {
                Assert.Equal(30, platform.Hitbox.Width.Floor());
                Assert.Equal(12, platform.Hitbox.Height.Floor());
            }
            Assert.Equal(number == 9 ? -11 : -19, (platform.Hitbox.Top - platform.Origin.Y).Floor());
        }
    }
}
