using System.Reflection;
using Moq;
using Moq.Protected;
using XSharp.CommandConsole;
using XSharp.Engine;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private ConVar PrepareGraphicsDriver()
    {
        Mock.Get(engine).SetupGet(e => e.GraphicsDriver).Returns("dx9");
        Mock.Get(engine).SetupGet(e => e.AvailableGraphicsDrivers).Returns(GraphicsDriverNames.Desktop);
        var variable = engine.Console.Variables["r_driver"];
        variable.Set("dx9", force: true);
        return variable;
    }

    [Fact]
    public void HeadlessGraphicsDefaultsRoundTripThroughTheConsoleRegistryWithoutRequestingHardware()
    {
        engine.ConfirmGraphicsRestart = _ => throw new Exception("Headless state restoration must not request hardware.");
        Assert.Equal("auto", engine.Console.Variables["r_driver"].String);
        Assert.Equal("auto", engine.Console.Variables["r_device"].String);
        string snapshot = engine.Console.CaptureState();
        engine.Console.RestoreState(snapshot);
        Assert.Equal("auto", engine.Console.Variables["r_driver"].String);
        Assert.Null(engine.GraphicsRestartTarget);
    }

    [Fact]
    public void GraphicsDriverChangeRequiresConfirmationAndWaitsForACompleteFrame()
    {
        var variable = PrepareGraphicsDriver();
        int confirmations = 0;
        engine.ConfirmGraphicsRestart = next => { Assert.Equal("dx11", next); confirmations++; return true; };
        long frame = engine.FrameCounter;
        variable.Set("direct3d11");
        Assert.Equal(1, confirmations); Assert.Equal("dx9", engine.GraphicsDriver);
        Assert.Equal("dx11", engine.GraphicsRestartTarget); Assert.Equal(frame, engine.FrameCounter);
        Assert.False(variable.AffectsSimulation); Assert.Equal(ConVarPersistence.AcrossSessions, variable.Persistence);
        Assert.Contains("r_driver \"dx11\"", engine.Console.ExportConfig());
        Assert.Equal("dx9", engine.Console.Variables["r_driver_active"].String);
    }

    [Fact]
    public void CancellingGraphicsRestartPreservesDriverAndArchivedPreference()
    {
        var variable = PrepareGraphicsDriver();
        engine.ConfirmGraphicsRestart = _ => false;
        var error = Assert.Throws<ConsoleCommandException>(() => variable.Set("gl"));
        Assert.Contains("cancelled", error.Message);
        Assert.Null(engine.GraphicsRestartTarget); Assert.Equal("dx9", variable.String);
        Assert.Contains("r_driver \"dx9\"", engine.Console.ExportConfig());
    }

    [Fact]
    public void DesktopDriverSelectionRejectsWebGlAndHostsWithoutConfirmation()
    {
        var variable = PrepareGraphicsDriver();
        Assert.Throws<ConsoleCommandException>(() => variable.Set("webgl"));
        Assert.Throws<ConsoleCommandException>(() => variable.Set("gl"));
        Assert.Null(engine.GraphicsRestartTarget);
        Assert.Equal(new[] { "webgl" }, GraphicsDriverNames.Browser);
        Assert.Equal(new[] { "dx9", "dx11", "gl" }, GraphicsDriverNames.Desktop);
    }

    [Fact]
    public void RestoringGameStateDoesNotSelectAnotherHostDriver()
    {
        var variable = PrepareGraphicsDriver();
        engine.ConfirmGraphicsRestart = _ => throw new Exception("State restoration must not open confirmation.");
        typeof(BaseEngine).GetField("restoringConsolePreferences", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(engine, true);
        variable.Set("gl", force: true);
        Assert.Null(engine.GraphicsRestartTarget); Assert.Equal("dx9", engine.GraphicsDriver);
    }

    [Fact]
    public void GraphicsDeviceChangeIsConfirmedAndSameDriverSelectionDoesNotLoseItsPendingRestart()
    {
        PrepareGraphicsDriver();
        var first = new GraphicsDeviceInfo("first", "First GPU", "dx9", 0, 0, 1);
        var second = first with { Id = "second", Name = "Second GPU", BackendIndex = 1 };
        engine.ConfigureGraphicsPreferences("dx9", "first", [first, second]);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.ActiveGraphicsDevice))!.SetValue(engine, first);
        engine.ConfirmGraphicsRestart = _ => true;
        long frame = engine.FrameCounter;
        engine.Console.Variables["r_device"].Set("second");
        Assert.Equal("first", engine.GraphicsDevicePreference); Assert.Equal("second", engine.RequestedGraphicsDevice);
        engine.Console.Variables["r_driver"].Set("direct3d9");
        Assert.Equal("dx9", engine.GraphicsRestartTarget); Assert.Equal(frame, engine.FrameCounter);
        Assert.Equal(first, engine.ActiveGraphicsDevice);
    }

    [Fact]
    public void FailedDeviceRestartRestoresItsPreferenceWithoutAdvancingTheWorld()
    {
        PrepareGraphicsDriver();
        var first = new GraphicsDeviceInfo("first", "First GPU", "dx9", 0, 0, 1);
        var second = first with { Id = "second", Name = "Second GPU", BackendIndex = 1 };
        engine.ConfigureGraphicsPreferences("dx9", "first", [first, second]);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.ActiveGraphicsDevice))!.SetValue(engine, first);
        engine.ConfirmGraphicsRestart = _ => true;
        Mock.Get(engine).Protected().Setup<bool>("TryRestartGraphicsDevice", Moq.Protected.ItExpr.IsAny<string>()).Throws(new InvalidOperationException("Device unavailable"));
        engine.Console.Variables["r_device"].Set("second");
        long frame = engine.FrameCounter;
        var method = typeof(BaseEngine).GetMethod("ApplyGraphicsRestart", BindingFlags.Instance | BindingFlags.NonPublic)!;
        Assert.False((bool)method.Invoke(engine, null)!);
        Assert.Null(engine.GraphicsRestartTarget); Assert.Equal("first", engine.GraphicsDevicePreference);
        Assert.Equal("first", engine.Console.Variables["r_device"].String); Assert.Equal(first, engine.ActiveGraphicsDevice);
        Assert.Equal(frame, engine.FrameCounter);
    }
}
