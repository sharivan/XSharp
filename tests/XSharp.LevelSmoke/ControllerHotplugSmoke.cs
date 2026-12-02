using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Input;
using XSharp.Engine.Menus;

internal static class ControllerHotplugSmoke
{
    internal sealed class Provider : IJoystickProvider
    {
        public JoystickDevice[] Devices = [];
        public readonly List<Pad> Opened = [];
        public IReadOnlyList<JoystickDevice> GetDevices()
        {
            return Devices;
        }

        public IJoystick Open(JoystickDevice device)
        {
            var pad = new Pad();
            Opened.Add(pad);
            return pad;
        }
    }
    internal sealed class Pad : IJoystick, IJoystickState, ICapabilities
    {
        public int Disposals;
        public int ButtonCount => 8;
        public bool[] Buttons => new bool[8];
        public int[] PointOfViewControllers => [-1];
        public ICapabilities Capabilities => this;
        public IJoystickState GetCurrentState()
        {
            return this;
        }

        public void Poll()
        {
        }
        public void Dispose()
        {
            Disposals++;
        }
    }
    internal static int Run(BaseEngine engine, Provider provider)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        void Require(bool ok, string message)
        {
            if (!ok)
                throw new InvalidOperationException(message);
        }
        var logs = new List<EngineLogEntry>();
        engine.Logged += logs.Add;
        object Monitor() => typeof(BaseEngine).GetField("joystickConnections", flags)!.GetValue(engine)!;
        void Discover()
        {
            // Advance hardware discovery without waiting for wall time. The production
            // OnFrame path still performs discovery and renders/flashes the HUD notice.
            var monitor = Monitor();
            monitor.GetType().GetField("nextDiscovery", flags)!.SetValue(monitor, 0L);
            BaseEngine.RunSingleFrame();
        }
        void Check(string message, int count, bool checkToast = true)
        {
            if (checkToast)
                Require((string?) typeof(BaseEngine).GetField("infoMessage", flags)!.GetValue(engine) == message, "HUD notice missing.");
            Require(engine.Console.Lines.Any(l => l.Text.Contains(message)), "Console notice missing.");
            Require(logs.Count(l => l.Message.StartsWith("Controller ")) == count, "Duplicate/missing device event.");
        }
        engine.Console.Enqueue("con_pause 1");
        engine.Console.IsOpen = true;
        long frame = engine.FrameCounter;
        provider.Devices = [new("smoke-a", "Smoke gamepad")];
        Discover();
        Check("Controller connected: Smoke gamepad.", 1);
        Require(engine.FrameCounter == frame, "Console-open discovery advanced the simulation.");
        engine.Console.IsOpen = false;
        engine.PauseGame();
        if (engine.PauseMenu?.SourceGame != null)
        {
            for (int tick = 0; engine.NativePausePhase != NativePauseMenuPhase.Active && tick < 96; tick++)
                BaseEngine.RunSingleFrame();
            Require(engine.NativePausePhase == NativePauseMenuPhase.Active, "Native pause menu did not finish opening.");
        }
        var first = provider.Opened.Single();
        provider.Devices = [];
        Discover();
        Check("Controller disconnected: Smoke gamepad.", 2);
        int notificationPixels = 0;
        if (engine.PauseMenu?.SourceGame != null)
        {
            string capture = Path.Combine(Path.GetTempPath(), "xsharp-controller-menu-" + Guid.NewGuid().ToString("N") + ".png");
            try
            {
                using var surface = ((DX9Engine) engine).Device.GetRenderTarget(0);
                SharpDX.Direct3D9.Surface.ToFile(surface, capture, SharpDX.Direct3D9.ImageFileFormat.Png);
                using var bitmap = new System.Drawing.Bitmap(capture);
                var menu = (uint[]) typeof(BaseEngine).GetField("nativePausePixels", flags)!.GetValue(engine)!;
                Require(bitmap.Width == 768 && bitmap.Height == 672, "This fixture expects a3x native viewport.");
                for (int y = 0; y < 20; y++)
                    for (int x = 0; x < 256; x++)
                        if (unchecked((uint) bitmap.GetPixel(x * 3 + 1, y * 3 + 1).ToArgb()) != menu[y * 256 + x])
                            notificationPixels++;
                Require(notificationPixels > 20, "The native pause menu covered the controller notification.");
            }
            finally { File.Delete(capture); }
        }
        Require(engine.ActiveControllerName == null && first.Disposals == 1, "Disconnected handle leaked.");
        provider.Devices = [new("smoke-a", "Smoke gamepad")];
        Discover();
        Check("Controller connected: Smoke gamepad.", 3);
        Require(engine.ActiveControllerName == "Smoke gamepad" && provider.Opened.Count == 2, "Reconnection failed.");
        var monitorBefore = Monitor();
        typeof(BaseEngine).GetMethod("ResetDevice", flags)!.Invoke(engine, null);
        Discover();
        Require(ReferenceEquals(monitorBefore, Monitor()) && provider.Opened.Count == 2, "Graphics reset replaced the active controller.");
        // Native menu resource rebuilding may legitimately outlast the3s toast.
        Check("Controller connected: Smoke gamepad.", 3, checkToast: false);
        BaseEngine.DisposeEngine();
        Require(provider.Opened.All(p => p.Disposals == 1), "Shutdown leaked or double-disposed a handle.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            controllerHotplug = true,
            hudAndConsole = true,
            consoleOpen = true,
            paused = true,
            reconnect = true,
            survivesGraphicsReset = true,
            handlesDisposed = true,
            nativeMenuNotificationPixels = notificationPixels,
            syntheticDevices = true,
            muted = true
        }));
        return 0;
    }
}
