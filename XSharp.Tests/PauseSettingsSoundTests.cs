using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData("x1", OriginalGame.X1, 0x2C, 0x2D)]
    [InlineData("x2", OriginalGame.X2, 0x1C, 0x1D)]
    [InlineData("x3", OriginalGame.X3, 0x1C, 0x1D)]
    public void SettingsUseTheMenuProfilesCursorAndArmRaiseCues(string profile, OriginalGame game, int cursor, int confirm)
    {
        PrepareMenuHost(); engine.ConsoleAutoConfig = false;
        engine.PauseMenu = PauseMenuProfile.FromName(profile);
        SettingsCall("PrecachePauseSettings"); Set("paused", true);
        var hud = engine.Stage.GetMenuLayout("pause.settings").Elements.OfType<PauseSettingsHUD>().Single();
        hud.Open = true; hud.Slide = 115;
        var sounds = new List<NativeSoundRequest>(); engine.NativeSoundRequested += sounds.Add;
        SettingsCall("UpdatePauseSettings", Keys.DOWN);
        SettingsCall("UpdatePauseSettings", Keys.SHOT);
        SettingsCall("UpdatePauseSettings", Keys.NONE);
        Assert.Equal(2, sounds.Count);
        Assert.All(sounds, cue => { Assert.Equal(game, cue.Game); Assert.Equal("Common", cue.Context); Assert.False(cue.Loop); });
        Assert.Equal(cursor, sounds[0].Command);
        Assert.Equal(confirm, sounds[1].Command);
        Assert.Equal(2, hud.Section);
    }

    [Theory]
    [InlineData("x1")]
    [InlineData("x2")]
    [InlineData("x3")]
    public void SettingsSlideAndBindingCaptureDoNotRepeatNavigationOrSelectionSounds(string profile)
    {
        PrepareMenuHost(); engine.ConsoleAutoConfig = false; engine.PauseMenu = PauseMenuProfile.FromName(profile);
        SettingsCall("PrecachePauseSettings"); Set("paused", true);
        var hud = engine.Stage.GetMenuLayout("pause.settings").Elements.OfType<PauseSettingsHUD>().Single();
        var sounds = new List<NativeSoundRequest>(); engine.NativeSoundRequested += sounds.Add;
        SettingsCall("UpdatePauseSettings", Keys.RWS);
        for (int i=0; i<38; i++) SettingsCall("UpdatePauseSettings", Keys.DOWN | Keys.SHOT);
        Assert.Empty(sounds);
        hud.Slide=115; hud.Open=true; hud.Section=4; hud.Selection=0;
        SettingsCall("UpdatePauseSettings", Keys.JUMP);
        Assert.Single(sounds);
        Assert.Equal(0, hud.CaptureAction);
        for (int i=0; i<5; i++) SettingsCall("UpdatePauseSettings", Keys.DOWN | Keys.SHOT);
        Assert.Single(sounds);
    }

    [Fact]
    public void CustomSettingsUseOnlyTheCurrentGamesCommonSoundBank()
    {
        PrepareMenuHost(); engine.ConsoleAutoConfig=false; engine.PauseMenu=PauseMenuProfile.Custom;
        SettingsCall("PrecachePauseSettings"); Set("paused",true);
        var hud=engine.Stage.GetMenuLayout("pause.settings").Elements.OfType<PauseSettingsHUD>().Single();
        hud.Open=true; hud.Slide=115;
        var sounds=new List<NativeSoundRequest>(); engine.NativeSoundRequested+=sounds.Add;
        SettingsCall("UpdatePauseSettings",Keys.UP); // wrap to Back
        SettingsCall("UpdatePauseSettings",Keys.JUMP);
        Assert.Equal(2,sounds.Count);
        Assert.All(sounds,cue=>Assert.Equal(engine.CurrentGame,cue.Game));
        Assert.Equal(engine.CurrentGame==OriginalGame.X1?0x2C:0x1C,sounds[0].Command);
        Assert.Equal(engine.CurrentGame==OriginalGame.X1?0x2D:0x1D,sounds[1].Command);
        Assert.False(hud.Open);
    }
}
