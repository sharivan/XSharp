using XSharp.CommandConsole;

namespace XSharp.ConsoleUI;

/// <summary>A Source-style console tool window which can be parented inside the renderer or undocked as a popup.</summary>
public partial class DeveloperConsoleForm : Form
{
    private DeveloperConsole console;
    private Control game;
    private bool changing;
    private int historyIndex;
    private string historyDraft = "";
    private string completionSeed;
    private string[] completions = [];
    private int completionIndex = -1;
    private Rectangle dockBounds;
    private Rectangle popupBounds;
    private int outputLineCount;
    public bool Docked { get; private set; } = true;
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public string CommandText
    {
        get => command.Text; set => command.Text = value;
    }
    public string OutputText => output.Text;
    public DeveloperConsoleForm() => InitializeComponent();

    public void Attach(Control host, DeveloperConsole service)
    {
        if (console != null)
            throw new InvalidOperationException("Console is already attached.");
        game = host;
        console = service;
        console.Printed += ConsolePrinted;
        console.Cleared += ConsoleCleared;
        console.HistoryChanged += ConsoleHistoryChanged;
        console.VisibilityChanged += ConsoleVisibility;
        console.Variables["con_docked"].Changed += DockPreferenceChanged;
        foreach (var line in console.Lines)
            Append(line);
        SetDocked(console.Variables["con_docked"].Bool);
        if (console.IsOpen)
            ConsoleVisibility(true);
    }
    public void SetDocked(bool value)
    {
        bool wasVisible = Visible;
        if (game == null)
        {
            Docked = value;
            return;
        }
        if (Docked == value && Parent == (value ? game : null) && TopLevel == !value)
            return;
        changing = true;
        try
        {
            if (Visible)
            {
                if (Docked)
                    dockBounds = Bounds;
                else
                    popupBounds = Bounds;
            }
            Hide();
            Parent?.Controls.Remove(this);
            Owner = null;
            TopLevel = !value;
            Docked = value;
            dock.Text = value ? "Undock" : "Dock";
            if (value)
            {
                game.Controls.Add(this);
                Bounds = dockBounds.IsEmpty ? new Rectangle(16, 20, System.Math.Max(380, System.Math.Min(644, game.ClientSize.Width - 32)), System.Math.Max(220, System.Math.Min(370, game.ClientSize.Height - 40))) : dockBounds;
            }
            else
                Bounds = popupBounds.IsEmpty ? new Rectangle(game.PointToScreen(new Point(30, 30)), new Size(644, 370)) : popupBounds;
            if (wasVisible || console?.IsOpen == true)
                ShowConsole();
        }
        finally { changing = false; CaptureInput(); }
    }
    private void ShowConsole()
    {
        if (TopLevel)
        {
            if (!Visible)
                Show(game.FindForm());
            Activate();
        }
        else
        {
            Show();
            BringToFront();
        }
        command.Focus();
        command.SelectionStart = command.TextLength;
        historyIndex = console.History.Count;
        CaptureInput();
    }
    private void ConsoleHistoryChanged()
    {
        if (IsDisposed) return;
        if (InvokeRequired) { BeginInvoke(ConsoleHistoryChanged); return; }
        historyIndex = console.History.Count;
        historyDraft = command.Text;
    }
    private void ConsoleVisibility(bool visible)
    {
        if (IsDisposed)
            return;
        if (InvokeRequired)
        {
            BeginInvoke(() => ConsoleVisibility(visible));
            return;
        }
        if (visible)
            ShowConsole();
        else
        {
            Hide();
            game?.Focus();
        }
    }
    private void CaptureInput()
    {
        if (console != null)
            console.CapturesInput = console.IsOpen && (Docked || ContainsFocus);
    }
    private void ConsoleActivated(object sender, EventArgs e)
    {
        CaptureInput();
    }

    private void ConsoleDeactivated(object sender, EventArgs e)
    {
        if (IsHandleCreated)
            BeginInvoke(CaptureInput);
    }
    private void DockPreferenceChanged(ConVar _, string previous)
    {
        SetDocked(console.Variables["con_docked"].Bool);
    }

    private void DockClick(object sender, EventArgs e)
    {
        console.Variables["con_docked"].Set(Docked ? "0" : "1");
    }

    private void ConsoleFormClosing(object sender, FormClosingEventArgs e)
    {
        if (console != null && e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            console.IsOpen = false;
        }
    }
    private void ConsoleKeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape)
        {
            console.IsOpen = false;
            e.SuppressKeyPress = true;
        }
    }
    private void SubmitClick(object sender, EventArgs e)
    {
        Submit();
    }

    public void Submit()
    {
        if (console == null || string.IsNullOrWhiteSpace(command.Text))
            return;
        console.Submit(command.Text);
        command.Clear();
        historyIndex = console.History.Count;
        historyDraft = "";
        command.Focus();
    }
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (console != null && (keyData & Keys.KeyCode) == Keys.Escape)
        {
            console.IsOpen = false;
            return true;
        }
        // A single-line TextBox treats Tab as dialog navigation before KeyDown is raised.
        if (console != null && command.Focused && (keyData & Keys.KeyCode) == Keys.Tab)
        {
            CommandKeyDown(command, new KeyEventArgs(keyData));
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }
    private void CommandKeyDown(object sender, KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.Enter:
                Submit();
                break;
            case Keys.Tab:
                if (completionSeed == null)
                {
                    completionSeed = command.Text;
                    completions = console.Complete(completionSeed);
                    completionIndex = -1;
                }
                if (completions.Length != 0)
                {
                    completionIndex = completionIndex < 0 ? (e.Shift ? completions.Length - 1 : 0)
                        : (completionIndex + (e.Shift ? -1 : 1) + completions.Length) % completions.Length;
                    changing = true;
                    command.Text = completions[completionIndex];
                    command.SelectionStart = command.TextLength;
                    changing = false;
                }
                break;
            case Keys.Up:
                if (historyIndex == console.History.Count)
                    historyDraft = command.Text;
                if (historyIndex > 0)
                    command.Text = console.History[--historyIndex];
                command.SelectionStart = command.TextLength;
                break;
            case Keys.Down:
                if (historyIndex < console.History.Count)
                    historyIndex++;
                command.Text = historyIndex == console.History.Count ? historyDraft : console.History[historyIndex];
                command.SelectionStart = command.TextLength;
                break;
            case Keys.PageUp:
                output.Focus();
                SendKeys.Send("{PGUP}");
                return;
            case Keys.PageDown:
                output.Focus();
                SendKeys.Send("{PGDN}");
                return;
            default:
                return;
        }
        e.SuppressKeyPress = true;
    }
    private void CommandTextChanged(object sender, EventArgs e)
    {
        if (changing || console == null)
            return;
        completionSeed = null;
        completionIndex = -1;
        suggestions.BeginUpdate();
        suggestions.Items.Clear();
        if (command.TextLength != 0)
            suggestions.Items.AddRange(console.Complete(command.Text));
        suggestions.Visible = suggestions.Items.Count != 0;
        suggestions.EndUpdate();
    }
    private void SuggestionDoubleClick(object sender, EventArgs e)
    {
        if (suggestions.SelectedItem is string text)
        {
            command.Text = text;
            command.SelectionStart = text.Length;
            command.Focus();
        }
    }
    private void ConsolePrinted(ConsoleLine line)
    {
        if (IsDisposed)
            return;
        if (InvokeRequired)
            BeginInvoke(() => Append(line));
        else
            Append(line);
    }
    private void Append(ConsoleLine line)
    {
        bool follow = output.SelectionStart >= output.TextLength;
        int start = output.SelectionStart, length = output.SelectionLength;
        output.SelectionStart = output.TextLength;
        output.SelectionLength = 0;
        output.SelectionColor = line.Kind switch
        {
            ConsoleLineKind.Error => Color.Salmon,
            ConsoleLineKind.Warning => Color.Khaki,
            ConsoleLineKind.Command => Color.WhiteSmoke,
            _ => Color.Gainsboro
        };
        output.AppendText(line.Text + Environment.NewLine);
        if (++outputLineCount > 4096)
        {
            // Trim occasionally without rebuilding all lines on every message or losing severity colors.
            int removed = output.GetFirstCharIndexFromLine(1024);
            output.Select(0, removed);
            output.SelectedText = "";
            outputLineCount -= 1024;
            start = System.Math.Max(0, start - removed);
        }
        if (follow)
        {
            output.SelectionStart = output.TextLength;
            output.ScrollToCaret();
        }
        else
            output.Select(System.Math.Min(start, output.TextLength), System.Math.Min(length, output.TextLength - System.Math.Min(start, output.TextLength)));
    }
    private void ConsoleCleared()
    {
        if (InvokeRequired)
        {
            BeginInvoke(ConsoleCleared);
            return;
        }
        output.Clear();
        outputLineCount = 0;
    }
    private void DetachConsole()
    {
        if (console == null)
            return;
        console.Printed -= ConsolePrinted;
        console.Cleared -= ConsoleCleared;
        console.VisibilityChanged -= ConsoleVisibility;
        console.Variables["con_docked"].Changed -= DockPreferenceChanged;
        console.HistoryChanged -= ConsoleHistoryChanged;
        console.CapturesInput = false;
        console = null;
    }
}
