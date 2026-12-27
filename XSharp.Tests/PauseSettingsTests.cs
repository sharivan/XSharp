using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Input;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData("x1")][InlineData("x2")][InlineData("x3")][InlineData("custom")]
    public void SidePanelGrantsTestWeaponsOnlyWithCheatsAndScrollsAcrossGames(string profile)
    {
        PrepareMenuHost();
        engine.ConsoleAutoConfig = false;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
            new XSharp.Engine.Games.DemoGameManager("equipment", new("test", () => new System.IO.MemoryStream())));
        engine.PauseMenu = PauseMenuProfile.FromName(profile);
        for (int i = 0; i < 22; i++)
            engine.RegisterSpecialWeapon(new($"test_{i:D2}", $"Test {i:D2}", 28, 1), _ => true);
        engine.TryUnlockWeapon("test_00");
        SettingsCall("PrecachePauseSettings");
        Set("paused", true);
        var layout = engine.Stage.GetMenuLayout("pause.settings");
        var hud = layout.Elements.OfType<PauseSettingsHUD>().Single();
        hud.Open = true; hud.Slide = 115; hud.Selection = 3;
        SettingsCall("UpdatePauseSettings", Keys.SHOT);
        Assert.Equal(8, hud.Section);
        string[] Rows() => (string[])typeof(BaseEngine).GetMethod("SettingsRows", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(engine, [hud])!;
        Assert.Equal(3, Rows().Length);
        engine.Console.Variables["sv_cheats"].Set("1");
        Assert.Equal(24, Rows().Length);
        SettingsCall("UpdatePauseSettings", Keys.UP);
        SettingsCall("UpdatePauseSettings", Keys.UP);
        Assert.Equal(22, hud.Selection);
        Assert.Contains("+Test 21", Rows());
        SettingsCall("RenderPauseSettings");
        SettingsCall("UpdatePauseSettings", Keys.JUMP);
        Assert.Equal("test_21", engine.SelectedSpecialWeapon.Id);
        Assert.Equal(28, engine.GetWeaponEnergy("test_21"));
        Assert.False(engine.Paused);
        engine.Console.Variables["sv_cheats"].Set("0");
        hud.Section = 8;
        Assert.Equal(4, Rows().Length);
        Assert.Contains("*Test 21 28", Rows());
    }

    private void SettingsCall(string method, params object[] values) => typeof(BaseEngine)
        .GetMethod(method, BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(engine, values);
    [Theory]
    [InlineData("x1")] [InlineData("x2")] [InlineData("x3")] [InlineData("custom")]
    public void GraphicsDriverOpensAListBeforeAnyRestartAndSelectionStillConfirms(string profile)
    {
        PrepareMenuHost(); engine.ConsoleAutoConfig=false; engine.PauseMenu=PauseMenuProfile.FromName(profile);
        PrepareGraphicsDriver();
        SettingsCall("PrecachePauseSettings"); Set("paused",true);
        var hud=engine.Stage.GetMenuLayout("pause.settings").Elements.OfType<PauseSettingsHUD>().Single();
        hud.Open=true;hud.Slide=115;hud.Section=2;hud.Selection=3;
        int confirmations=0;engine.ConfirmGraphicsRestart=_=>{confirmations++;return true;};
        SettingsCall("UpdatePauseSettings",Keys.SHOT);
        Assert.Equal(7,hud.Section);Assert.Equal(0,confirmations);Assert.Null(engine.GraphicsRestartTarget);
        var rows=(string[])typeof(BaseEngine).GetMethod("SettingsRows",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(engine,[hud])!;
        Assert.Contains("recommended",rows[0]);Assert.Contains(rows,r=>r.Contains("dx9"));
        Assert.Contains(rows,r=>r.Contains("dx11"));Assert.Contains(rows,r=>r.Contains("gl"));
        hud.Selection=2;SettingsCall("UpdatePauseSettings",Keys.SHOT);
        Assert.Equal(1,confirmations);Assert.Equal("dx11",engine.GraphicsRestartTarget);
        Assert.Equal(2,hud.Section);Assert.Equal(3,hud.Selection);
    }
    [Fact]
    public void GraphicsDeviceListMarksAutomaticSelectionAsRecommended()
    {
        var hud=new PauseSettingsHUD{Section=6};
        var rows=(string[])typeof(BaseEngine).GetMethod("SettingsRows",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(engine,[hud])!;
        Assert.Contains("recommended",rows[0]);
    }

    [Theory]
    [InlineData("x1")] [InlineData("x2")] [InlineData("x3")] [InlineData("custom")]
    public void ChargeAudioSettingsUsePersistentConvarsAndTheSoundPage(string profile)
    {
        PrepareMenuHost(); engine.ConsoleAutoConfig = false;
        engine.PauseMenu = PauseMenuProfile.FromName(profile);
        SettingsCall("PrecachePauseSettings"); Set("paused", true);
        var layout = engine.Stage.GetMenuLayout("pause.settings"); layout.Active = true; layout.Advance(Keys.NONE);
        var hud = layout.Elements.OfType<PauseSettingsHUD>().Single();
        hud.Open = true; hud.Slide = 115; hud.Section = 3;
        hud.Selection = 2; SettingsCall("UpdatePauseSettings", Keys.LEFT);
        Assert.Equal(.45, engine.Console.Variables["snd_buster_charge_volume"].Float, 5);
        hud.Selection = 3; SettingsCall("UpdatePauseSettings", Keys.RIGHT);
        Assert.Equal(2, engine.Console.Variables["snd_buster_charge_full_mode"].Int);
        SettingsCall("UpdatePauseSettings", Keys.RIGHT);
        Assert.Equal(0, engine.Console.Variables["snd_buster_charge_full_mode"].Int);
        hud.Selection = 4; SettingsCall("UpdatePauseSettings", Keys.RIGHT);
        Assert.Equal(.30, engine.Console.Variables["snd_buster_charge_full_volume"].Float, 5);
        hud.Selection = 5; SettingsCall("UpdatePauseSettings", Keys.LEFT);
        Assert.Equal(1.65, engine.Console.Variables["snd_buster_charge_fade_time"].Float, 5);
        foreach (string name in new[] { "snd_buster_charge_volume", "snd_buster_charge_full_mode",
            "snd_buster_charge_full_volume", "snd_buster_charge_fade_time" })
            Assert.Contains(name, engine.Console.ExportConfig());
        hud.Selection = 6; SettingsCall("UpdatePauseSettings", Keys.SHOT);
        Assert.Equal(0, hud.Section);
    }
    [Theory]
    [InlineData("x1")][InlineData("x2")][InlineData("x3")][InlineData("custom")]
    public void SettingsArePrecachedHudEntitiesWithIsolatedSlidingNavigationAndWorkingAudioControls(string profile)
    {
        PrepareMenuHost(); engine.ConsoleAutoConfig = false;
        engine.PauseMenu = PauseMenuProfile.FromName(profile);
        SettingsCall("PrecachePauseSettings");
        Set("paused", true);
        var layout = engine.Stage.GetMenuLayout("pause.settings");
        layout.Active = true; layout.Advance(Keys.NONE);
        var hud = Assert.Single(layout.Elements.OfType<PauseSettingsHUD>());
        Assert.Equal(2, layout.Elements.OfType<MenuPanelHUD>().Count());
        Assert.Equal(16, layout.Elements.OfType<MenuTextHUD>().Count());
        Assert.All(layout.Elements, element => Assert.True(element.Alive));
        long gameplay = engine.FrameCounter;
        SettingsCall("UpdatePauseSettings", Keys.RWS);
        Assert.True(engine.PauseSettingsOpen); Assert.Equal(3, hud.Slide);
        for (int i = 0; i < 38; i++) SettingsCall("UpdatePauseSettings", Keys.NONE);
        Assert.Equal(115, hud.Slide); Assert.False(engine.PauseSettingsTransitioning);
        SettingsCall("UpdatePauseSettings", Keys.DOWN); SettingsCall("UpdatePauseSettings", Keys.DOWN);
        SettingsCall("UpdatePauseSettings", Keys.SHOT);
        Assert.Equal(3, hud.Section);
        SettingsCall("UpdatePauseSettings", Keys.LEFT);
        Assert.Equal(.95, engine.Console.Variables["volume"].Float, 5);
        SettingsCall("UpdatePauseSettings", Keys.DOWN); SettingsCall("UpdatePauseSettings", Keys.SHOT);
        Assert.True(engine.Console.Variables["snd_mute"].Bool);
        SettingsCall("UpdatePauseSettings", Keys.LWS); SettingsCall("UpdatePauseSettings", Keys.LWS);
        for (int i = 0; i < 39; i++) SettingsCall("UpdatePauseSettings", Keys.NONE);
        Assert.False(engine.PauseSettingsOpen); Assert.Equal(0, hud.Slide);
        Assert.Equal(gameplay, engine.FrameCounter);
    }
    [Theory]
    [InlineData("AUTO", false, "Legacy", Keys.RIGHT, "xbox")]
    [InlineData(" auto ", true, "auto", Keys.LEFT, "legacy14")]
    [InlineData("", false, "Legacy", Keys.LEFT, "legacy14")]
    [InlineData(" PlayStation ", false, "playstation", Keys.RIGHT, "ds3")]
    [InlineData("LEGACY14", true, "legacy14", Keys.RIGHT, "auto")]
    public void ControllerLayoutLabelAndNavigationUseTheSamePreset(string requested, bool autoSetup,
        string label, Keys direction, string next)
    {
        PrepareMenuHost();
        engine.ConsoleAutoConfig = false;
        engine.PauseMenu = PauseMenuProfile.X3;
        SettingsCall("PrecachePauseSettings");
        Set("paused", true);
        var hud = engine.Stage.GetMenuLayout("pause.settings").Elements.OfType<PauseSettingsHUD>().Single();
        hud.Open = true; hud.Slide = 115; hud.Section = 5;
        hud.Selection = BaseEngine.GamepadActions.Length + 1;
        var console = engine.Console;
        console.Variables["joy_autoconfig"].Set(autoSetup ? "1" : "0");
        console.Variables["joy_layout"].Set(requested);
        console.SetBinding("joy9", "+dash");

        var rows = (string[])typeof(BaseEngine).GetMethod("SettingsRows", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(engine, [hud])!;
        Assert.Equal("Layout: " + label, rows[hud.Selection]);
        SettingsCall("UpdatePauseSettings", direction);
        Assert.Equal(next, console.Variables["joy_layout"].String);
        Assert.Equal("+dash", console.Bindings["joy9"]);
        Assert.Equal(autoSetup, console.Variables["joy_autoconfig"].Bool);
    }

    [Fact]
    public void CaptureChangesOnlyTheSelectedActionAndPersistsThroughTheExistingConfiguration()
    {
        PrepareMenuHost(); engine.ConsoleAutoConfig = false; engine.PauseMenu = PauseMenuProfile.X3;
        SettingsCall("PrecachePauseSettings"); Set("paused", true);
        var layout = engine.Stage.GetMenuLayout("pause.settings");
        layout.Active = true; layout.Advance(Keys.NONE);
        var hud = layout.Elements.OfType<PauseSettingsHUD>().Single();
        hud.Open = true; hud.Slide = 115; hud.Section = 5;
        SettingsCall("UpdatePauseSettings", Keys.SHOT);
        Assert.Equal(0, hud.CaptureAction);
        hud.CaptureDelay = 0;
        SettingsCall("TryCaptureSettingsGamepadButton", 8);
        Assert.Equal(-1, hud.CaptureAction);
        Assert.Equal("+attack", engine.Console.Bindings["joy9"]);
        Assert.Equal(-1, engine.Console.Variables["joy_jump"].Int);
        Assert.Contains("joy9", engine.Console.ExportConfig());
    }
    [Fact]
    public void KeyboardCaptureReplacesOnlyItsActionAndDoesNotRunTheNewBindingDuringCapture()
    {
        PrepareMenuHost(); engine.ConsoleAutoConfig = false; engine.PauseMenu = PauseMenuProfile.X3;
        SettingsCall("PrecachePauseSettings"); Set("paused", true);
        var layout = engine.Stage.GetMenuLayout("pause.settings"); layout.Active = true; layout.Advance(Keys.NONE);
        var hud = layout.Elements.OfType<PauseSettingsHUD>().Single();
        hud.Open = true; hud.Slide = 115; hud.Section = 4;
        engine.Console.SetBinding("joy1", "+attack");
        SettingsCall("UpdatePauseSettings", Keys.SHOT); hud.CaptureDelay = 0;
        SettingsCall("CaptureSettingsKeyboard", new ConsoleKeyboard([Key.Z]));
        Assert.Equal(-1, hud.CaptureAction);
        Assert.Equal("+attack", engine.Console.Bindings["z"]);
        Assert.Equal("", engine.Console.Bindings["v"]);
        Assert.Equal("+jump", engine.Console.Bindings["c"]);
        Assert.Equal("+attack", engine.Console.Bindings["joy1"]);
        Assert.Equal(Keys.NONE, (Keys)typeof(BaseEngine).GetProperty("ConsoleButtonState", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine)!);
        Assert.Contains("+attack", engine.Console.ExportConfig());
    }
}
