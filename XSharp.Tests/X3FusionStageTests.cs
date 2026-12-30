using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Objects;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3FusionStageTests
{
    [Fact]
    public void DopplerEntranceUsesNativeMessagesAndReleasesAfterFusion()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        EnterBattle(stage);
    }

    private static Godkarmachine EnterBattle(PackagedStage stage)
    {
        stage.LoadX3(10, 2, levelTest: true);
        var game = stage.Game;
        var player = game.Player;
        var boss = Assert.Single(game.Entities.OfType<Godkarmachine>());
        var songs = new List<byte>();
        game.NativeMusicRequested += (_, id) => songs.Add(id);
        for (int t = 0; t < 500 && (!player.Alive || !player.Landed || player.InputLocked || player.PlayerSpawning); t++)
            stage.Tick();
        var door = game.Entities.OfType<BossDoor>().Single(d => d.StartBossBattle && d.Origin.Y > 1792 && d.Origin.Y < 2048);
        for (int t = 0; t < 200 && door.State != BossDoorState.OPENING; t++) stage.Tick(Keys.RIGHT);
        Assert.Equal(BossDoorState.OPENING, door.State);
        var fade = Assert.IsAssignableFrom<IStageMusicEffect>(door);
        float first = fade.StageMusicGain;
        for (int t = 0; t < 710 && (!boss.Alive || boss.Control.Phase != FusionPhase.Dialogue); t++) stage.Tick();
        Assert.True(boss.Alive);
        Assert.Equal(FusionPhase.Dialogue, boss.Control.Phase);
        stage.Tick();
        Assert.True(fade.StageMusicGain < first);
        Assert.Empty(game.Entities.OfType<Dialogue>().Where(h => h.Alive));
        var hud = Assert.Single(game.Entities.OfType<X3CapsuleDialogueHUD>().Where(h => h.Alive));
        Assert.Equal(0x4C, hud.InitialMessageId);
        Assert.Equal(2, game.Entities.OfType<GodkarmachinePart>().Count(p => p.Alive));
        bool printed = false;
        for (int i = 0; i < 1350 && boss.Control.Phase == FusionPhase.Dialogue; i++)
        {
            Assert.True(player.InputLocked);
            printed |= hud.TextState.HasValue;
            stage.Tick((i & 1) == 0 ? Keys.JUMP : Keys.NONE);
        }
        Assert.True(printed);
        Assert.False(hud.Alive);
        for (int t = 0; t < 610 && !boss.Control.Fighting; t++) stage.Tick();
        Assert.True(boss.Control.Fighting);
        Assert.False(player.InputLocked);
        Assert.Equal(32, boss.Control.Fill);
        Assert.Equal(new byte[] { 0x17, 0x22 }, songs);
        return boss;
    }
}
