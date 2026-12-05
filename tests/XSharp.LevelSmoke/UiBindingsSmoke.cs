using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.Json;
using XSharp.ConsoleUI;
using XSharp.Engine;
using XSharp.LevelSandbox;

internal static class UiBindingsSmoke
{
    // No level, sound device or GPU is initialized. Run on a private Windows
    // desktop to exercise modal/docked UI without activating the user's apps.
    internal static int Run(string levels)
    {
        var engine = new DX9Engine { ConsoleAutoConfig = false };
        var global = typeof(BaseEngine).GetProperty(nameof(BaseEngine.Engine))!;
        global.SetValue(null, engine);
        try
        {
            using var owner = new Form { ClientSize = new Size(900, 720), ShowInTaskbar = false };
            using var host = new DesktopConsoleHost(owner, engine);
            owner.Show(); Application.DoEvents();
            int checks = 0;
            void Require(bool value) { checks++; if (!value) throw new InvalidOperationException("UI binding check " + checks + " failed."); }
            bool Key(System.Windows.Forms.Keys key, bool repeat = false)
            {
                var message = Message.Create(owner.Handle, 0x100, (nint)(int)key, repeat ? (nint)(1L << 30) : 0);
                return Application.FilterMessage(ref message);
            }
            var c = engine.Console;
            var frozen=typeof(BaseEngine).GetField("frameAdvance",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!;
            for(int i=0;i<6;i++)
            {
                Require(Key(System.Windows.Forms.Keys.Pause));c.Flush();
                Require((bool)frozen.GetValue(engine)! == ((i&1)==0));
                Require(Key(System.Windows.Forms.Keys.Pause,true));c.Flush();
                Require((bool)frozen.GetValue(engine)! == ((i&1)==0));
            }
            Require(Key(System.Windows.Forms.Keys.Oemtilde) && c.IsOpen);
            Require(Key(System.Windows.Forms.Keys.Oemtilde, true) && c.IsOpen);
            c.SetBinding("grave", ""); c.SetBinding("f6", "toggleconsole");
            Require(!Key(System.Windows.Forms.Keys.Oemtilde) && c.IsOpen);
            Require(Key(System.Windows.Forms.Keys.F6) && !c.IsOpen);
            Require(Key(System.Windows.Forms.Keys.F6) && c.IsOpen);
            Require(Key(System.Windows.Forms.Keys.F6, true) && c.IsOpen);
            Require(Key(System.Windows.Forms.Keys.F6) && !c.IsOpen);
            using var selector = new SandboxLevelSelector(owner, levels);
            c.SetBinding("f8", ""); c.SetBinding("f7", "sandbox_level_select");
            int dialogs = 0;
            using var timer = new System.Windows.Forms.Timer { Interval = 20 };
            timer.Tick += (_, _) =>
            {
                var dialog = Application.OpenForms.OfType<LevelSelectionDialog>().FirstOrDefault();
                if (dialog == null) return;
                dialogs++; dialog.DialogResult = DialogResult.Cancel;
            };
            timer.Start();
            Require(PostMessage(owner.Handle, 0x100, (nint)(int)System.Windows.Forms.Keys.F8, 0));
            Application.DoEvents(); Require(dialogs == 0);
            c.KeyState("f7", true); c.KeyState("f7", false); c.Flush();
            Application.DoEvents(); timer.Stop();
            Require(dialogs == 1);
            Require(c.ExportConfig().Contains("bind \"f7\" \"sandbox_level_select\""));
            Require(engine.FrameCounter == 0);
            Console.WriteLine(JsonSerializer.Serialize(new { uiBindings = true, checks,
                consoleOpenClose = true, repeatSuppressed = true, disabledGrave = true,
                reboundSelector = true, configurationExport = true, noGraphicsDevice = true, noAudioDevice = true }));
            return 0;
        }
        finally { global.SetValue(null, null); }
    }

    [DllImport("user32.dll", EntryPoint = "PostMessageW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool PostMessage(nint window, uint message, nint wParam, nint lParam);
}
