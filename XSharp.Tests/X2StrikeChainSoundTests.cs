using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2StrikeChainSoundTests
{
    [Theory]
    [InlineData(false, 0x46)]
    [InlineData(true, 0x47)]
    public void ThePlayerAndTheHookDoNotBothIssueTheLaunchCommand(bool charged, byte command)
    {
        using var stage = new PackagedStage(true);
        stage.LoadX2(8, 0);
        var game = stage.Game;
        const string id = BaseEngine.StrikeChainWeaponId;
        for (int i = 0; i < 300 && (game.Player == null || game.Player.PlayerSpawning); i++)
            stage.Tick();
        var player = game.Player;
        Assert.NotNull(player);
        Assert.False(player.PlayerSpawning);
        game.TryUnlockWeapon(id);
        Assert.True(game.TrySelectWeapon(id));
        var requests = new List<NativeSoundRequest>();
        game.NativeSoundRequested += r =>
        {
            if (r.Command is 0x46 or 0x47)
                requests.Add(r);
        };

        Assert.True(game.TrySetWeaponEnergy(id, 255));
        Assert.False(game.TryFireSelectedWeapon(player, charged));
        Assert.Empty(requests);
        Assert.True(game.TrySetWeaponEnergy(id, 1024));
        Assert.True(game.TryFireSelectedWeapon(player, charged));
        // $08:C4E9 runs during player admission. Only the ordinary hook
        // issues a cue from its own initialization ($01:985C).
        Assert.Equal(charged ? 1 : 0, requests.Count);
        Assert.False(game.TryFireSelectedWeapon(player, charged));
        Assert.Equal(896, game.GetWeaponEnergy(id));
        for (int i = 0; i < 15; i++)
            stage.Tick();
        var cue = Assert.Single(requests);
        Assert.Equal(OriginalGame.X2, cue.Game);
        Assert.Equal("Common", cue.Context);
        Assert.Equal(command, cue.Command);
        Assert.False(cue.Loop);
    }
}
