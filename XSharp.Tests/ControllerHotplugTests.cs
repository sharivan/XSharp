using Moq;
using Moq.Protected;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Input;
using Xunit;

namespace XSharp.Tests;

public sealed class ControllerHotplugTests
{
    private static readonly JoystickDevice A = new("a", "Controller A"), B = new("b", "Controller B");
    private sealed class Pad : IJoystick, IJoystickState, ICapabilities
    {
        public int Disposals, Polls;
        public int ButtonCount { get; set; } = 8;
        public bool[] Buttons { get; set; } = new bool[8];
        public int[] PointOfViewControllers { get; set; } = [-1];
        public ICapabilities Capabilities => this;
        public bool FailRead;
        public void Poll()
        {
            Polls++;
        }

        public IJoystickState GetCurrentState()
        {
            return FailRead ? throw new IOException("read failure") : this;
        }

        public void Dispose()
        {
            Disposals++;
        }
    }
    private sealed class Provider : IJoystickProvider
    {
        public JoystickDevice[] Devices = [];
        public int Enumerations;
        public bool FailDiscovery;
        public HashSet<string> FailOpen = [];
        public List<(string Id, Pad Pad)> Opened = [];
        public IReadOnlyList<JoystickDevice> GetDevices()
        {
            Enumerations++;
            return FailDiscovery ? throw new IOException("discovery failure") : Devices;
        }
        public IJoystick Open(JoystickDevice device)
        {
            if (FailOpen.Contains(device.Id))
                throw new IOException("open failure");
            var pad = new Pad();
            Opened.Add((device.Id, pad));
            return pad;
        }
    }
    private sealed class Rig : IDisposable
    {
        public readonly Provider Provider = new();
        public readonly List<(string Id, bool Connected)> Events = [];
        public readonly List<string> Warnings = [];
        public readonly JoystickConnectionMonitor Monitor;
        public Rig() => Monitor = new(Provider, () => throw new Exception("Unexpected legacy factory"),
            (d, c) => Events.Add((d.Id, c)), Warnings.Add);
        public void Dispose()
        {
            Monitor.Dispose();
        }
    }

    [Fact]
    public void ConnectDisconnectReconnectOwnsOneHandleAndReportsEachEdgeOnce()
    {
        using var r = new Rig();
        r.Monitor.Update(0);
        Assert.Null(r.Monitor.Current);
        r.Provider.Devices = [A];
        r.Monitor.Update(500);
        var first = r.Provider.Opened.Single().Pad;
        r.Monitor.Update(1000);
        Assert.Same(first, r.Monitor.Current);
        r.Provider.Devices = [];
        r.Monitor.Update(1500);
        Assert.Null(r.Monitor.Current);
        Assert.Equal(1, first.Disposals);
        r.Monitor.Update(2000);
        r.Provider.Devices = [A];
        r.Monitor.Update(2500);
        Assert.NotSame(first, r.Monitor.Current);
        Assert.Equal(new[] { ("a", true), ("a", false), ("a", true) }, r.Events);
        var second = r.Provider.Opened.Last().Pad;
        r.Monitor.Dispose();
        r.Monitor.Dispose();
        r.Monitor.Update(3000);
        Assert.Equal(1, second.Disposals);
        Assert.Equal(3, r.Events.Count);
    }

    [Fact]
    public void ReorderedInventoryKeepsActiveControllerAndRemovalFallsBack()
    {
        using var r = new Rig();
        r.Provider.Devices = [A, B];
        r.Monitor.Update(0);
        var first = r.Monitor.Current;
        r.Provider.Devices = [B, A];
        r.Monitor.Update(500);
        Assert.Same(first, r.Monitor.Current);
        r.Provider.Devices = [B];
        r.Monitor.Update(1000);
        Assert.Equal("b", r.Monitor.ActiveDevice.Id);
        Assert.Equal(1, ((Pad) first).Disposals);
        Assert.Equal(new[] { ("a", true), ("b", true), ("a", false) }, r.Events);
    }

    [Fact]
    public void DiscoveryIsThrottledAndTransientFailurePreservesInputWithoutRepeatedWarnings()
    {
        using var r = new Rig();
        r.Provider.Devices = [A];
        r.Monitor.Update(0);
        var first = r.Monitor.Current;
        for (int i = 1; i < 500; i++)
            r.Monitor.Update(i);
        Assert.Equal(1, r.Provider.Enumerations);
        r.Provider.FailDiscovery = true;
        r.Monitor.Update(500);
        r.Monitor.Update(1000);
        Assert.Same(first, r.Monitor.Current);
        Assert.Single(r.Warnings);
        Assert.Single(r.Events);
        r.Provider.FailDiscovery = false;
        r.Provider.Devices = [];
        r.Monitor.Update(1500);
        Assert.Null(r.Monitor.Current);
        Assert.Equal(2, r.Events.Count);
    }

    [Fact]
    public void UnavailableDeviceDoesNotBlockOtherControllersOrFloodWarnings()
    {
        using var r = new Rig();
        r.Provider.Devices = [A, B];
        r.Provider.FailOpen.Add("a");
        r.Monitor.Update(0);
        Assert.Equal("b", r.Monitor.ActiveDevice.Id);
        r.Provider.Devices = [A];
        r.Monitor.Update(500);
        r.Monitor.Update(1000);
        Assert.Null(r.Monitor.Current);
        Assert.Single(r.Warnings);
        r.Provider.FailOpen.Clear();
        r.Monitor.Update(1500);
        Assert.Equal("a", r.Monitor.ActiveDevice.Id);
        Assert.Equal(new[] { ("a", true), ("b", true), ("b", false) }, r.Events);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PollFailureRefreshesInventoryButDelaysReacquisition(bool detached)
    {
        using var r = new Rig();
        r.Provider.Devices = [A];
        r.Monitor.Update(0);
        var first = r.Provider.Opened.Single().Pad;
        if (detached)
            r.Provider.Devices = [];
        r.Monitor.PollFailed(new IOException("lost access"), 10);
        Assert.Null(r.Monitor.Current);
        Assert.Equal(1, first.Disposals);
        Assert.Equal(detached ? 2 : 1, r.Events.Count);
        Assert.Equal(detached ? 0 : 1, r.Warnings.Count);
        r.Monitor.Update(509);
        Assert.Single(r.Provider.Opened);
        r.Monitor.Update(510);
        Assert.Equal(detached ? 1 : 2, r.Provider.Opened.Count);
    }

    [Fact]
    public void LegacyHostsRemainCompatibleAndRetryAfterFailure()
    {
        var events = new List<bool>();
        var first = new Pad();
        int calls = 0;
        using var monitor = new JoystickConnectionMonitor(null!, () => { calls++; return calls == 1 ? null! : first; },
            (_, c) => events.Add(c), _ => { });
        monitor.Update(0);
        monitor.Update(499);
        Assert.Equal(1, calls);
        monitor.Update(500);
        Assert.Same(first, monitor.Current);
        monitor.PollFailed(new IOException(), 510);
        monitor.Update(1009);
        Assert.Equal(2, calls);
        Assert.Equal(new[] { true, false }, events);
    }

    [Theory]
    [InlineData(0, Keys.UP)]
    [InlineData(4500, Keys.UP | Keys.RIGHT)]
    [InlineData(9000, Keys.RIGHT)]
    [InlineData(13500, Keys.RIGHT | Keys.DOWN)]
    [InlineData(18000, Keys.DOWN)]
    [InlineData(22500, Keys.DOWN | Keys.LEFT)]
    [InlineData(27000, Keys.LEFT)]
    [InlineData(31500, Keys.LEFT | Keys.UP)]
    [InlineData(-1, Keys.NONE)]
    public void PovRetainsTheExistingEightDirections(int angle, Keys expected)
    {
        Assert.Equal(expected, JoystickInputMapper.Read(new Pad { PointOfViewControllers = [angle] }));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(7)]
    [InlineData(8)]
    public void SparseButtonsAreSafeAndPreserveMappedButtons(int count)
    {
        var pad = new Pad { Buttons = Enumerable.Repeat(true, count).ToArray(), PointOfViewControllers = [] };
        var expected = (count > 0 ? Keys.JUMP : Keys.NONE) | (count > 1 ? Keys.DASH : Keys.NONE)
            | (count > 2 ? Keys.SHOT : Keys.NONE) | (count > 4 ? Keys.LWS : Keys.NONE)
            | (count > 5 ? Keys.RWS : Keys.NONE) | (count > 7 ? Keys.START : Keys.NONE);
        Assert.Equal(expected, JoystickInputMapper.Read(pad));
        Assert.Equal(1, pad.Polls);
    }

    [Fact]
    public void ReverseLayoutNullArraysAndFailedReadsAreHandledWithoutPartialInput()
    {
        var pad = new Pad { ButtonCount = 14, Buttons = [true, false, false] };
        Assert.Equal(Keys.SHOT, JoystickInputMapper.Read(pad));
        pad.Buttons = [false, true, false];
        Assert.Equal(Keys.JUMP, JoystickInputMapper.Read(pad));
        pad.Buttons = [false, false, true];
        Assert.Equal(Keys.DASH, JoystickInputMapper.Read(pad));
        pad.Buttons = null!;
        pad.PointOfViewControllers = null!;
        Assert.Equal(Keys.NONE, JoystickInputMapper.Read(pad));
        pad.FailRead = true;
        Keys input = Keys.LEFT;
        Assert.Throws<IOException>(() => input |= JoystickInputMapper.Read(pad));
        Assert.Equal(Keys.LEFT, input);
    }

    [Fact]
    public void EnginePublishesConnectionEdgesToBothHudAndConsoleWithoutDuplication()
    {
        var provider = new Provider();
        var mock = new Mock<BaseEngine> { CallBase = true };
        mock.Protected().Setup<IJoystickProvider>("CreateJoystickProvider").Returns(provider);
        var engine = mock.Object;
        engine.ConsoleAutoConfig = false;
        var logs = new List<EngineLogEntry>();
        engine.Logged += logs.Add;
        void Drain() => typeof(BaseEngine).GetMethod("DrainEngineLogs", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(engine, null);
        string? Hud() => (string?) typeof(BaseEngine).GetField("infoMessage", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine);
        engine.UpdateControllerConnections(0);
        provider.Devices = [A];
        engine.UpdateControllerConnections(500);
        Drain();
        Assert.Equal("Controller A", engine.ActiveControllerName);
        Assert.Equal("Controller connected: Controller A.", Hud());
        Assert.Contains(engine.Console.Lines, l => l.Text.Contains(Hud()!));
        engine.UpdateControllerConnections(1000);
        Drain();
        Assert.Single(logs);
        provider.Devices = [];
        engine.UpdateControllerConnections(1500);
        Drain();
        Assert.Null(engine.ActiveControllerName);
        Assert.Equal("Controller disconnected: Controller A.", Hud());
        Assert.Contains(engine.Console.Lines, l => l.Text.Contains(Hud()!));
        Assert.Equal(2, logs.Count);
        typeof(BaseEngine).GetMethod("ShutdownControllerConnections", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(engine, null);
    }
    [Fact]
    public void AutomaticDefaultsAreOptInAndNeverReplaceTheUsersButtonOverrides()
    {
        var provider = new Provider { Devices = [new("sony", "DualSense Wireless Controller", 0x054C, 0x0CE6)] };
        var mock = new Mock<BaseEngine> { CallBase = true };
        mock.Protected().Setup<IJoystickProvider>("CreateJoystickProvider").Returns(provider);
        var engine = mock.Object; engine.ConsoleAutoConfig = false;
        engine.UpdateControllerConnections(0);
        Assert.False(engine.Console.Variables["joy_autoconfig"].Bool);
        Assert.Equal("legacy", engine.CurrentGamepadLayout.Name);
        engine.Console.Variables["joy_shot"].Set("6");
        engine.Console.Variables["joy_autoconfig"].Set("1");
        Assert.Equal("playstation", engine.CurrentGamepadLayout.Name);
        Assert.Equal(6, engine.GamepadButton(Keys.SHOT, engine.CurrentGamepadLayout.Shot));
        provider.Devices = []; engine.UpdateControllerConnections(500);
        provider.Devices = [new("xbox", "Xbox Controller", 0x045E, 0x028E)]; engine.UpdateControllerConnections(1000);
        Assert.Equal("xbox", engine.CurrentGamepadLayout.Name);
        Assert.Equal(6, engine.GamepadButton(Keys.SHOT, engine.CurrentGamepadLayout.Shot));
        engine.Console.Variables["joy_autoconfig"].Set("0");
        Assert.Equal("legacy", engine.CurrentGamepadLayout.Name);
        engine.Console.Variables["joy_layout"].Set("playstation");
        Assert.Equal("playstation", engine.CurrentGamepadLayout.Name);
        Assert.Contains("joy_autoconfig", engine.Console.ExportConfig());
        typeof(BaseEngine).GetMethod("ShutdownControllerConnections", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(engine, null);
    }
}
