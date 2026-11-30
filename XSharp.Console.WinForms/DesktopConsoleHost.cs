using XSharp.Engine;
using Keys = System.Windows.Forms.Keys;

namespace XSharp.ConsoleUI;

/// <summary>Installs console input on this game's windows only; never a system keyboard hook.</summary>
public sealed class DesktopConsoleHost : IMessageFilter, IDisposable
{
    private readonly Control game;
    private readonly BaseEngine engine;
    public DeveloperConsoleForm Window
    {
        get;
    }
    public DesktopConsoleHost(Control game, BaseEngine engine)
    {
        this.game = game;
        this.engine = engine;
        Window = new DeveloperConsoleForm();
        Window.Attach(game, engine.Console);
        Application.AddMessageFilter(this);
        game.Disposed += GameDisposed;
    }
    private void GameDisposed(object sender, EventArgs e)
    {
        Dispose();
    }

    public bool PreFilterMessage(ref Message m)
    {
        const int KeyDown = 0x100, Character = 0x102;
        if (m.Msg is not (KeyDown or Character or 0x201 or 0x202 or 0x204 or 0x205 or 0x207 or 0x208 or 0x20A))
            return false;
        Control target = Control.FromHandle(m.HWnd) ?? Control.FromChildHandle(m.HWnd);
        if (target == null || !(target == game || game.Contains(target) || target == Window || Window.Contains(target)))
            return false;
        if (m.Msg >= 0x200)
        {
            string key = m.Msg switch
            {
                0x201 or 0x202 => "mouse1",
                0x204 or 0x205 => "mouse2",
                0x207 or 0x208 => "mouse3",
                _ => ((int) m.WParam >> 16) > 0 ? "mwheelup" : "mwheeldown"
            };
            engine.Console.KeyState(key, m.Msg is 0x201 or 0x204 or 0x207 or 0x20A);
            if (m.Msg == 0x20A)
                engine.Console.KeyState(key, false);
            return false;
        }
        bool toggle = m.Msg == KeyDown && (Keys) (int) m.WParam == Keys.Oemtilde
            || m.Msg == Character && (char) (int) m.WParam == '`';
        if (!toggle || !engine.Console.Variables["con_enable"].Bool || (Control.ModifierKeys & (Keys.Control | Keys.Alt)) != 0)
            return false;
        if (m.Msg == KeyDown && (((long) m.LParam >> 30) & 1) != 0)
            return true;
        engine.Console.IsOpen = !engine.Console.IsOpen;
        return true;
    }
    public void Dispose()
    {
        Application.RemoveMessageFilter(this);
        game.Disposed -= GameDisposed;
        Window.Dispose();
    }
}
