using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3BeetleSelectionTests
{
    [Theory]
    [InlineData(true, 4)]
    [InlineData(false, 131)]
    [InlineData(true, 149)]
    [InlineData(false, 190)]
    public void TheBeetleBannerOwnsOneArrivalAfterADefeatAtBuffalo(bool visiting, int elapsed)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true)
        {
            ProfileOverride = visiting ? PlayerProfile.X1Strict : PlayerProfile.X3
        };
        stage.LoadX3(2, 2, levelTest: true);
        var game = stage.Game;
        for (int t = 0; t < 480 && game.Player is not { Alive: true, InputLocked: false, PlayerSpawning: false }; t++)
            stage.Tick();
        Assert.True(game.Player.Alive);
        game.Player.Die();
        for (int t = 0; t < 120 && !game.DyingEffectActive; t++) stage.Tick();
        Assert.True(game.DyingEffectActive);
        for (int i = 0; i < elapsed; i++) stage.Tick();
        var path = Path.Combine(NativeLevelAnimationTests.Root, "XSharp.LevelSandbox", "Assets", "Levels", "X3", "03.xlevel");
        var loads = new List<int>();
        game.LevelLoading += engine => loads.Add(engine.CurrentStage);
        game.LoadLevel(LevelDefinition.FromFile(NativeStageFiles.Resolve(path)), 0);
        var arrivals = new HashSet<(Player, long)>();
        int firstBanner = -1, firstPlayer = -1;
        for (int t = 0; t < 420; t++)
        {
            stage.Tick();
            if (game.ReadyHUD is { Alive: true, Visible: true } && firstBanner < 0) firstBanner = t;
            if (game.Player is not { Alive: true } x) continue;
            if (firstPlayer < 0) firstPlayer = t;
            arrivals.Add((x, x.SpawnFrame));
        }
        Assert.Equal(new[] { 3 }, loads);
        Assert.Single(arrivals);
        Assert.True(firstBanner >= 0 && firstPlayer > firstBanner, $"READY {firstBanner}, player {firstPlayer}");
        Assert.True(game.Player is { Alive: true, InputLocked: false, PlayerSpawning: false, Visible: true });
        Assert.False(game.DyingEffectActive);
    }
}
