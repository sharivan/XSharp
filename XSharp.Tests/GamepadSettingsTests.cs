using System.Reflection;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Input;
using Xunit;

namespace XSharp.Tests;

public sealed class GamepadSettingsTests
{
    [Theory]
    [InlineData(0x054C, 0x05C4, 14, "playstation")]
    [InlineData(0x054C, 0x09CC, 14, "playstation")]
    [InlineData(0x054C, 0x0CE6, 14, "playstation")]
    [InlineData(0x054C, 0x0DF2, 14, "playstation")]
    [InlineData(0x054C, 0x0268, 17, "ds3")]
    [InlineData(0x045E, 0x02FF, 14, "xbox")]
    public void DeviceIdentitySelectsThePhysicalLayoutBeforeTheLegacyButtonCount(int vendor, int product, int count, string expected)
    {
        var layout = GamepadLayout.Resolve("auto", new("pad", "Game controller", (ushort)vendor, (ushort)product), count);
        Assert.Equal(expected, layout.Name);
        Assert.Equal(expected == "ds3" ? 15 : expected == "xbox" ? 2 : 0, layout.Shot);
        Assert.Equal(expected == "ds3" ? 14 : expected == "xbox" ? 0 : 1, layout.Jump);
        Assert.Equal(expected == "ds3" ? 13 : expected == "xbox" ? 1 : 2, layout.Dash);
        Assert.Equal(expected == "ds3" ? 3 : expected == "xbox" ? 7 : 9, layout.Pause);
    }
    private sealed class Pad : IJoystick, IJoystickState, ICapabilities
    {
        public int ButtonCount => Buttons.Length;
        public bool[] Buttons { get; set; } = new bool[17];
        public int[] PointOfViewControllers => [-1];
        public ICapabilities Capabilities => this;
        public void Poll() { }
        public IJoystickState GetCurrentState() => this;
        public void Dispose() { }
    }
    [Theory]
    [InlineData("AUTO")]
    [InlineData("  AuTo  ")]
    [InlineData("")]
    [InlineData("   ")]
    public void AutomaticLayoutFromEnvironmentHonorsOptInAndKeepsArchivedSettings(string requested)
    {
        var engine = new Mock<BaseEngine> { CallBase = true }.Object;
        engine.ConsoleAutoConfig = false;
        // A 14-button device uses JOY1 for Jump in legacy mode, Shoot with detection enabled.
        var pad = new Pad { Buttons = new bool[14] };
        typeof(BaseEngine).GetField("joystick", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(engine, pad);
        var console = engine.Console;
        console.ApplyEnvironment(name => name == "XSHARP_CVAR_JOY_LAYOUT" ? requested : null);
        console.EnqueueStartupConfig("joy_layout xbox; bind joy9 \"+dash\"");
        console.Flush();

        Assert.False(console.Variables["joy_autoconfig"].Bool);
        Assert.Same(GamepadLayout.Legacy, engine.CurrentGamepadLayout);
        pad.Buttons[0] = true;
        Assert.Equal(Keys.JUMP, engine.ReadConfiguredGamepad());

        console.Variables["joy_autoconfig"].Set("1");
        Assert.Same(GamepadLayout.Legacy14, engine.CurrentGamepadLayout);
        Assert.Equal(Keys.SHOT, engine.ReadConfiguredGamepad());
        pad.Buttons[0] = false;
        pad.Buttons[8] = true;
        Assert.Equal(Keys.DASH, engine.ReadConfiguredGamepad());
        Assert.Contains("joy_layout \"xbox\"", console.ExportConfig());
    }

    [Fact]
    public void StandardDs3DriverWithAHatDoesNotUseTheNativeSixaxisDirectionalButtons()
    {
        var layout = GamepadLayout.Resolve("auto", new("ds3", "DualShock 3", 0x054C, 0x0268), 17, hasPov: true);
        Assert.Equal(GamepadLayout.PlayStation, layout);
    }
    [Theory]
    [InlineData("xbox")][InlineData("playstation")][InlineData("ds3")]
    public void EveryRequestedActionReadsItsOwnButtonAndCustomBindingsOverrideAutomaticDefaults(string mode)
    {
        var layout = GamepadLayout.Resolve(mode, null!, 0);
        var pad = new Pad();
        foreach (var action in new[] { Keys.SHOT, Keys.JUMP, Keys.DASH, Keys.LWS, Keys.RWS, Keys.START })
        {
            Array.Clear(pad.Buttons); pad.Buttons[layout.Button(action)] = true;
            Assert.Equal(action, JoystickInputMapper.Read(pad, layout));
        }
        Array.Clear(pad.Buttons); pad.Buttons[12] = true;
        Assert.Equal(Keys.SHOT, JoystickInputMapper.Read(pad, layout, (action, index) => action == Keys.SHOT ? 12 : -2));
        Assert.Equal(Keys.NONE, JoystickInputMapper.Read(pad, layout, (_, _) => -2));
    }
    [Fact]
    public void CustomControllerSettingsSurviveConfigurationExportAndDoNotGetReplacedByDetection()
    {
        var engine = new Mock<BaseEngine> { CallBase = true }.Object;
        engine.ConsoleAutoConfig = false;
        var c = engine.Console;
        c.Variables["joy_shot"].Set("8");
        c.Variables["joy_pause"].Set("-2");
        Assert.Equal(8, engine.GamepadButton(Keys.SHOT, GamepadLayout.PlayStation.Shot));
        Assert.Equal(8, engine.GamepadButton(Keys.SHOT, GamepadLayout.Xbox.Shot));
        Assert.Equal(-2, engine.GamepadButton(Keys.START, engine.CurrentGamepadLayout.Pause));
        Assert.Contains("joy9", c.ExportConfig());
        Assert.Contains("joy8", c.ExportConfig());
        Assert.DoesNotContain("joy_shot", c.ExportConfig());
        Assert.Throws<ArgumentException>(() => c.Variables["joy_layout"].Set("invalid"));
        Assert.Equal("auto", c.Variables["joy_layout"].String);
    }
    [Fact]
    public void RawJoystickBindsShareConsoleCommandsAndSurviveExportWithoutRunningTheDefaultActionToo()
    {
        var engine = new Mock<BaseEngine> { CallBase = true }.Object;
        engine.ConsoleAutoConfig = false;
        var pad = new Pad();
        typeof(BaseEngine).GetField("joystick", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(engine, pad);
        engine.Console.SetBinding("joy1", "+attack");
        pad.Buttons[0] = true;
        Assert.Equal(Keys.SHOT, engine.ReadConfiguredGamepad()); // Legacy JOY1 jump is overridden.
        typeof(BaseEngine).GetField("consolePressedButtons", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(engine, Keys.NONE);
        pad.Buttons[0] = false;
        Assert.Equal(Keys.NONE, engine.ReadConfiguredGamepad());
        engine.Console.SetBinding("joy1", "+attack; +jump");
        pad.Buttons[0] = true;
        Assert.Equal(Keys.SHOT | Keys.JUMP, engine.ReadConfiguredGamepad());
        string config = engine.Console.ExportConfig();
        var restored = new Mock<BaseEngine> { CallBase = true }.Object;
        restored.ConsoleAutoConfig = false;
        restored.Console.Enqueue(config); restored.Console.Flush();
        Assert.Equal("+attack; +jump", restored.Console.Bindings["joy1"]);
        Assert.Equal("+attack", restored.Console.Bindings["v"]);
        restored.Console.Enqueue("unbind joy1"); restored.Console.Flush();
        typeof(BaseEngine).GetField("joystick", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(restored, pad);
        Assert.Equal(Keys.NONE, restored.ReadConfiguredGamepad());
    }
}
