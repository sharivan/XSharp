using System.Runtime.InteropServices;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.CommandConsole;

namespace XSharp.LevelSandbox;

/// <summary>Adds an action to the host's system menu without occupying the render target.</summary>
internal sealed class SandboxLevelSelector : NativeWindow, IDisposable
{
    private const int SystemCommand = 0x0112;
    private const int KeyDown = 0x0100;
    private const int SelectLevelCommand = 0x1D10;

    private readonly Form owner;
    private readonly SandboxLevelCatalog catalog;
    private bool selecting;

    public SandboxLevelSelector(Form owner, string assets)
    {
        this.owner = owner;
        catalog = new SandboxLevelCatalog(assets);
        BaseEngine.Engine.Console.Register(new ConCommand("sandbox_level_select", "Open the Sandbox level/checkpoint selector.",
            args => { args.Require(1, 1, "sandbox_level_select"); QueueSelector(); }, MutatesWorld: false));
        owner.HandleCreated += Attach;
        owner.HandleDestroyed += Detach;
        if (owner.IsHandleCreated)
            Attach(owner, EventArgs.Empty);
    }

    private void Attach(object? sender, EventArgs e)
    {
        AssignHandle(owner.Handle);
        var menu = GetSystemMenu(Handle, false);
        if (menu != 0)
            AppendMenu(menu, 0, SelectLevelCommand, "Select &level...\tF8");
    }

    private void Detach(object? sender, EventArgs e)
    {
        if (Handle != 0)
            ReleaseHandle();
    }

    protected override void WndProc(ref Message message)
    {
        if ((message.Msg == SystemCommand && (message.WParam.ToInt32() & 0xFFF0) == SelectLevelCommand) ||
            (message.Msg == KeyDown && message.WParam.ToInt32() == (int) System.Windows.Forms.Keys.F8 &&
             !BaseEngine.Engine.Console.Bindings.ContainsKey("f8")))
        {
            // Ignore the repeated key messages while F8 is held.
            if (!selecting && (message.Msg == SystemCommand || (message.LParam.ToInt64() & (1L << 30)) == 0))
            {
                QueueSelector();
            }
            return;
        }
        base.WndProc(ref message);
    }

    private void QueueSelector()
    {
        if (selecting || owner.IsDisposed || !owner.IsHandleCreated) return;
        selecting = true;
        owner.BeginInvoke(ShowSelector);
    }

    private void ShowSelector()
    {
        try
        {
            if (owner.IsDisposed || BaseEngine.Engine is not { } engine)
                return;
            var current = engine.CurrentLevelDefinition;
            string? currentPath = current?.FilePath;
            if (currentPath == null && current?.Id.StartsWith("file:", StringComparison.Ordinal) == true)
                currentPath = current.Id[5..];
            Exception? catalogError = null;
            if (File.Exists(currentPath))
            {
                try
                {
                    catalog.AddFile(currentPath!);
                }
                catch (Exception exception) when (exception is InvalidDataException or IOException or UnauthorizedAccessException or ArgumentException)
                {
                    catalogError = exception;
                }
            }
            using var dialog = new LevelSelectionDialog(catalog, currentPath, engine.CurrentCheckpoint?.Point ?? 0,
                (level, checkpoint) => LoadLevel(engine, level, checkpoint), engine.CurrentStageVariant);
            if (catalogError != null)
                dialog.ShowFailure($"Read {Path.GetFileName(currentPath)}", catalogError);
            dialog.ShowDialog(owner);
        }
        finally
        {
            selecting = false;
        }
    }

    private static void LoadLevel(BaseEngine engine, SandboxLevel level, ushort checkpoint)
    {
        if (engine.Demo.Mode != DemoMode.Idle)
            throw new InvalidOperationException("Stop the active demo before switching levels.");

        var previous = engine.CurrentLevelDefinition;
        ushort previousPoint = engine.CurrentCheckpoint?.Point ?? 0;
        bool paused = engine.Paused;
        try
        {
            engine.LoadLevel(XSharp.Engine.Levels.LevelDefinition.FromFile(level.Path, level.Variant), checkpoint);
        }
        catch (Exception loading)
        {
            // Archive validation runs before the current level is replaced.
            if (previous != null && engine.CurrentLevelDefinition != previous)
            {
                try
                {
                    engine.LoadLevel(previous, previousPoint);
                    engine.Paused = paused;
                }
                catch (Exception restoring)
                {
                    engine.Paused = true;
                    throw new LevelRestoreException(loading, restoring);
                }
            }
            throw;
        }
    }

    public void Dispose()
    {
        owner.HandleCreated -= Attach;
        owner.HandleDestroyed -= Detach;
        if (Handle == 0)
            return;
        var menu = GetSystemMenu(Handle, false);
        if (menu != 0)
            RemoveMenu(menu, SelectLevelCommand, 0);
        ReleaseHandle();
    }

    [DllImport("user32.dll")]
    private static extern nint GetSystemMenu(nint window, [MarshalAs(UnmanagedType.Bool)] bool revert);

    [DllImport("user32.dll", EntryPoint = "AppendMenuW", CharSet = CharSet.Unicode)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool AppendMenu(nint menu, uint flags, nuint command, string text);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool RemoveMenu(nint menu, uint position, uint flags);
}
