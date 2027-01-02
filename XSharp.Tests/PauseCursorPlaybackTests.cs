using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Menus;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class PauseCursorPlaybackTests
{
    [Theory]
    [InlineData(OriginalGame.X1, 0x2C, "homing_torpedo", "chameleon_sting")]
    [InlineData(OriginalGame.X2, 0x1C, "crystal_hunter", "bubble_splash")]
    [InlineData(OriginalGame.X3, 0x1C, "acid_burst", "parasitic_bomb")]
    public void RapidNavigationRetriggersTheActiveCursorVoice(OriginalGame source, byte command, string first, string second)
    {
        using var stage = new PackagedStage(false);
        var game = stage.Game;
        game.PauseMenu = PauseMenuProfile.FromName(source.ToString());
        stage.MountCommonEffects(source, command);
        switch (source)
        {
            case OriginalGame.X1: stage.LoadX1(1, 0, levelTest: true); break;
            case OriginalGame.X2: stage.LoadX2(3, 0, levelTest: true); break;
            case OriginalGame.X3: stage.LoadX3(1, 0, levelTest: true); break;
        }
        game.TryUnlockWeapon(first);
        game.TryUnlockWeapon(second);
        for (int i = 0; i < 500; i++) stage.Tick();
        stage.Tick(Keys.START);
        for (int i = 0; i < 90 && game.NativePausePhase != NativePauseMenuPhase.Active; i++) stage.Tick();
        Assert.Equal(NativePauseMenuPhase.Active, game.NativePausePhase);
        var controller = (INativePauseMenuController)typeof(BaseEngine)
            .GetField("nativePauseController", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(game)!;
        var requests = new List<NativeSoundRequest>();
        game.NativeSoundRequested += requests.Add;
        long frame = game.FrameCounter;
        var outputs = new[] { 4, 6, 7 }.Select(game.GetSoundChannelByIndex).ToArray();
        long starts = outputs.Sum(c => c.PlaybackRevision);
        void Input(Keys keys, int cursor, int moves)
        {
            stage.Tick(keys);
            Assert.Equal(cursor, controller.Cursor);
            Assert.Equal(frame, game.FrameCounter);
            Assert.Equal(moves, requests.Count);
            Assert.Equal(command, requests[^1].Command);
            Assert.Equal(starts + moves, outputs.Sum(c => c.PlaybackRevision));
            Assert.Single(outputs, c => c.Playing);
        }

        Input(Keys.DOWN, 1, 1);
        Input(Keys.UP, 0, 2);
        Input(Keys.DOWN, 1, 3);
        Input(Keys.DOWN, 1, 3);
        Input(Keys.NONE, 1, 3);
        Input(Keys.DOWN, 2, 4);
        Input(Keys.UP, 1, 5);
    }
}
