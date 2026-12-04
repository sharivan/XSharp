using System.Diagnostics;
using System.Text;
using XSharp.ConsoleUI;
using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;
using Keys = System.Windows.Forms.Keys;

internal static class ConsoleSmoke
{
    internal static int Run(Form game, BaseEngine engine, bool interactive)
    {
        game.Show();
        game.Activate();
        Application.DoEvents();
        var window = game.Controls.OfType<DeveloperConsoleForm>().Single();
        if (interactive)
        {
            engine.Console.Enqueue("sv_cheats 1;god;con_pause 1");
            var clock = Stopwatch.StartNew();
            while (!game.IsDisposed && game.Visible && clock.Elapsed < TimeSpan.FromMinutes(5))
            {
                BaseEngine.RunSingleFrame();
                game.Text = "XSharp Console Interactive Test";
                Application.DoEvents();
                Thread.Sleep(16);
            }
            return 0;
        }
        void Step()
        {
            BaseEngine.RunSingleFrame();
            Application.DoEvents();
        }
        void Command(string text)
        {
            engine.Console.Enqueue(text);
            Step();
        }
        static void Require(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException(message);
        }

        var toggle = Message.Create(game.Handle, 0x100, (IntPtr) (int) Keys.Oemtilde, IntPtr.Zero);
        Require(Application.FilterMessage(ref toggle) && engine.Console.IsOpen, "The ` hotkey did not open the console.");
        Application.DoEvents();
        Require(window.Visible && !window.TopLevel && window.Parent == game, "Console did not open inside the renderer.");
        var bottom = window.Controls.OfType<Panel>().Single();
        Require(bottom.Controls.OfType<Button>().All(b => bottom.ClientRectangle.Contains(b.Bounds)), "Console buttons extend beyond the command panel.");
        var repeat = Message.Create(game.Handle, 0x100, (IntPtr) (int) Keys.Oemtilde, (IntPtr) (1L << 30));
        Require(Application.FilterMessage(ref repeat) && engine.Console.IsOpen, "Holding the console key toggled it repeatedly.");
        engine.Console.SetBinding("grave", ""); engine.Console.SetBinding("f6", "toggleconsole");
        var disabled = Message.Create(game.Handle, 0x100, (IntPtr)(int)Keys.Oemtilde, IntPtr.Zero);
        Require(!Application.FilterMessage(ref disabled) && engine.Console.IsOpen, "An unbound console key still toggled the window.");
        var rebound = Message.Create(game.Handle, 0x100, (IntPtr)(int)Keys.F6, IntPtr.Zero);
        Require(Application.FilterMessage(ref rebound) && !engine.Console.IsOpen, "The rebound key could not close the console.");
        Require(Application.FilterMessage(ref rebound) && engine.Console.IsOpen, "The rebound key could not reopen the console.");
        engine.Console.SetBinding("grave", "toggleconsole"); engine.Console.RemoveBinding("f6");
        window.CommandText = "set console_test_value 7";
        window.Submit();
        Step();
        Require(engine.Console.Variables["console_test_value"].Int == 7, "Console entry did not dispatch to the engine.");
        window.CommandText = "draft survives docking";
        engine.Console.Variables["con_docked"].Set("0");
        Application.DoEvents();
        Require(window.Visible && window.TopLevel && window.Parent == null && window.CommandText == "draft survives docking", "Undocking lost state or failed to create a popup.");
        engine.Console.Variables["con_docked"].Set("1");
        Application.DoEvents();
        Require(!window.TopLevel && window.Parent == game && window.CommandText == "draft survives docking", "Redocking lost the command draft.");
        window.CommandText = "con_pause 1";
        window.Submit();
        Step();
        long frozen = engine.FrameCounter;
        Step();
        Require(engine.FrameCounter == frozen, "Console pause advanced simulation.");
        Command("host_framestep");
        Require(engine.FrameCounter == frozen + 1, "Console frame step did not advance exactly once.");
        Step();
        Require(engine.FrameCounter == frozen + 1, "Frame step remained held.");
        Command("con_pause 0;host_frameadvance;sv_cheats 1;god;sv_noclip 1");
        engine.Console.IsOpen = false;
        Step();

        Command("host_timescale 0");
        frozen = engine.FrameCounter;
        Step();
        Require(engine.FrameCounter == frozen, "Zero timescale advanced simulation.");
        Command("host_framestep");
        Require(engine.FrameCounter == frozen + 1, "Frame step failed at zero timescale.");
        Step();
        Require(engine.FrameCounter == frozen + 1, "Zero-timescale frame step stayed held.");
        Command("host_timescale 0.5;host_frameadvance");
        frozen = engine.FrameCounter;
        var timedFrame = typeof(BaseEngine).GetMethod("RenderConsoleTimedFrame", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!;
        timedFrame.Invoke(engine, null);
        Require(engine.FrameCounter == frozen, "Half timescale advanced its first host frame.");
        timedFrame.Invoke(engine, null);
        Require(engine.FrameCounter == frozen + 1, "Half timescale failed to accumulate a simulation tick.");
        Command("host_timescale 2");
        frozen = engine.FrameCounter;
        timedFrame.Invoke(engine, null);
        Require(engine.FrameCounter == frozen + 2, "Double timescale did not advance two simulation ticks.");
        Command("host_timescale 1");

        // No media dependencies: exercise the actual registered mapper I/O and shared diagnostic API.
        XSharp.Engine.Entities.Logical.PointConsole logger = engine.Entities.Create<XSharp.Engine.Entities.Logical.PointConsole>();
        logger.TargetName = "console_log_probe";
        logger.Message = "Configured native log";
        logger.Spawn();
        Step();
        engine.Log("Native C# API log", "ConsoleSmoke");
        Command("ent_fire console_log_probe Warning \"Native entity warning\"; script engine.call(\"log\", \"Native Lua API log\")");
        Require(engine.Console.Lines.Any(l => l.Text.Contains("Native C# API log"))
            && engine.Console.Lines.Any(l => l.Text.Contains("Native entity warning") && l.Kind == XSharp.CommandConsole.ConsoleLineKind.Warning)
            && engine.Console.Lines.Any(l => l.Text.Contains("Native Lua API log")), "Native C#/Lua/entity diagnostics did not reach the console.");

        // Snapshot the console's globals and delayed command buffer along with the real engine.
        Command("set console_snapshot 3; wait 3; set console_snapshot 9");
        using var state = new MemoryStream();
        using (var writer = new BinaryWriter(state, Encoding.UTF8, true))
            engine.Serialize(writer);
        for (int i = 0; i < 4; i++)
            Step();
        Require(engine.Console.Variables["console_snapshot"].Int == 9, "Delayed console buffer did not complete.");
        state.Position = 0;
        using (var reader = new BinaryReader(state, Encoding.UTF8, true))
            engine.Deserialize(reader);
        Require(engine.Console.Variables["console_snapshot"].Int == 3, "Save state lost global convars.");
        for (int i = 0; i < 4; i++)
            Step();
        Require(engine.Console.Variables["console_snapshot"].Int == 9, "Save state lost pending console commands.");

        Command("set console_movie 0;sv_noclip 1");
        string movie = Path.Combine(Path.GetTempPath(), "xsharp-console-" + Guid.NewGuid().ToString("N") + ".bk2");
        try
        {
            var origin = engine.Player.Origin;
            engine.Demo.StartRecording(movie);
            string[] expected = Observe(recording: true, origin);
            var recorded = engine.Demo.StopRecording();
            Require(recorded.ConsoleCommands.Count >= 3, "The movie did not record world-changing console commands.");
            engine.Demo.StartPlayback(movie);
            Require(expected.SequenceEqual(Observe(recording: false, origin)), "Console commands diverged during real BK2 replay.");
            engine.Demo.StopPlayback();
        }
        finally { if (File.Exists(movie)) File.Delete(movie); }

        Require(!engine.Console.Lines.Any(l => l.Kind == XSharp.CommandConsole.ConsoleLineKind.Error), "Console smoke reported a command error: " + string.Join(";", engine.Console.Lines.Where(l => l.Kind == XSharp.CommandConsole.ConsoleLineKind.Error).Select(l => l.Text)));
        Console.WriteLine("Developer console: ` toggle/repeat guard, in-game window/popup/redocking with retained draft, text submit, pause/frame step/timescale, C#/Lua/entity diagnostics, convars/pending-buffer save restoration and frame-exact console-command BK2 replay passed. Audio remained output-muted.");
        return 0;

        string[] Observe(bool recording, Vector origin)
        {
            var rows = new List<string>();
            for (int tick = 0; tick < 24; tick++)
            {
                if (recording)
                {
                    if (tick == 2)
                        engine.Console.Enqueue("set console_movie 7");
                    if (tick == 6)
                        engine.Console.Enqueue(FormattableString.Invariant($"setpos {(double) origin.X + 12} {(double) origin.Y - 8}"));
                    if (tick == 12)
                        engine.Console.Enqueue("sv_gravity 0.5");
                    if (tick == 18)
                        engine.Console.Enqueue("noclip");
                }
                Step();
                rows.Add($"{engine.FrameCounter}:{engine.RNG.Value}:{engine.Player.Origin}:{engine.Player.Velocity}:{engine.Player.NoClip}:{engine.Console.Variables["console_movie"].String}:{engine.Player.Physics.Gravity}");
                for (int i = 0; i < 8; i++)
                    Require(engine.GetSoundChannelByIndex(i) is XSharp.Engine.Sound.NAudioSoundChannel { Muted: true, OutputVolume: 0 }, "A test channel became audible.");
            }
            return rows.ToArray();
        }
    }
}
