using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2FinalStageTests
{
    [Fact]
    public void TheLastRoomAdvancesTheRouteWithoutClearingCentipede()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var game = stage.Game;
        stage.LoadX2(5, 0, variant: StageVariant.X2Final);
        var campaign = Assert.IsType<CampaignContext>(game.GameManager.Context);
        campaign.NativeStageVariant = 4;
        for (int i = 0; i < 370; i++) stage.Tick();
        game.GameManager.OnBossDefeated(game, game.Player);
        Assert.Equal(5, campaign.NativeStageVariant);
        Assert.Empty(campaign.DefeatedMavericks);
        Assert.Empty(campaign.CompletedStages);
        Assert.True(game.Player.StageExitActive);
    }

    [Theory]
    [InlineData(StageVariant.Original, 0x13)]
    [InlineData(StageVariant.X2Final, 0x2B)]
    public void ReusesCentralComputerWithTheRouteMusic(StageVariant route, byte expected)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var game = stage.Game;
        var music = new List<byte>();
        game.NativeMusicRequested += (g, command) => { if (g == OriginalGame.X2) music.Add(command); };
        stage.LoadX2(5, 0, levelTest: true, variant: route);
        Assert.Equal(5, game.CurrentStage);
        Assert.Equal(route == StageVariant.X2Final, game.X2FinalStage);
        Assert.Equal(0, game.CurrentCheckpoint.Point);
        Assert.Equal(new Vector(0, 272), game.CurrentCheckpoint.CameraPos);
        for (int i = 0; i < 370; i++) stage.Tick();
        Assert.True(game.Player.Alive && game.Player.Standing && !game.Player.InputLocked);
        Assert.Equal(128, game.Player.Origin.X.Floor());
        Assert.Equal([expected], music);
    }
}
