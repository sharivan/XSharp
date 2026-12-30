using XSharp.Engine;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1CheckpointBackgroundTests
{
    [Theory]
    [InlineData(3, 2, 2432, 1152)]
    [InlineData(9, 4, 2688, 1280)]
    [InlineData(10, 3, 2432, 768)]
    public void DisplacedNativeBackgroundConvergesBeforeTheBossDoor(int stage, int checkpoint, int left, int top)
    {
        using var level = new PackagedStage(false, nativeCameraBounds: true);
        level.LoadX1(stage, (ushort)checkpoint, levelTest: true);
        var game = level.Game;
        for (int i = 0; i < 320; i++) level.Tick();
        var follow = Assert.IsType<BackgroundFollow>(BackgroundLayout.FindScroll());
        Assert.Equal(BackgroundFollowMode.Half, follow.Mode);
        Assert.False(follow.X2CheckpointTracking);
        Assert.Equal(new Vector(left, top), follow.BackgroundCameraPosition);
        var background = game.World.BackgroundLayout;
        Assert.NotNull(background.GetSceneFrom(new Vector(left, top)));
        Assert.True(follow.BackgroundVisible);
        if (stage != 9) return;
        for (int i = 0; i < 640 && !game.BossBattle; i++)
            level.Tick(Keys.RIGHT);
        Assert.True(game.BossBattle);
        for (int i = 0; i < 32; i++) level.Tick();
        Assert.Equal(new Vector(5632, 256), game.Camera.LeftTop);
        Assert.Equal(new Vector(2816, 1280), follow.BackgroundCameraPosition);
        Assert.True(follow.BackgroundVisible);
        var maps = Enumerable.Range(0, 16).Select(col => background.GetMapFrom((2824 + 16 * col, 1288)));
        Assert.True(maps.Where(map => map != null).Distinct().Count() > 1);
    }
}
