using XSharp.Engine;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3OpeningReturnTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AFlushFloorAtTheEndOfTheTeleportEnablesTheNextPlayerVisit(bool slots)
    {
        using var stage = new PackagedStage(slots, nativeCameraBounds: true);
        stage.LoadX3(0, 2);
        var player = stage.Game.Player;
        for (int i = 0; i < 450 && !(player.Alive && player.Landed); ++i)
            stage.Tick(Keys.RIGHT);
        Assert.True(player.Alive && player.Landed);
        Assert.Equal((6528, 687), (player.Origin.X.Floor(), player.Origin.Y.Floor()));
        Assert.Equal("Spawn", player.CurrentAnimationName);
        stage.Tick(Keys.RIGHT);
        Assert.Equal("SpawnEnd", player.CurrentAnimationName);
        for (int i = 0; i < 30; ++i) stage.Tick(Keys.RIGHT);
        Assert.True(player.Walking && player.Origin.X > 6528 && player.Origin.Y.Floor() == 687);
    }
}
