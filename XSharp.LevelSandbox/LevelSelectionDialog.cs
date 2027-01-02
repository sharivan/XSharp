using XSharp.Engine.Content;

namespace XSharp.LevelSandbox;

internal partial class LevelSelectionDialog : Form
{
    private readonly SandboxLevelCatalog? catalog;
    private readonly Action<SandboxLevel, ushort>? load;

    public LevelSelectionDialog()
    {
        InitializeComponent();
    }

    internal LevelSelectionDialog(SandboxLevelCatalog catalog, string? currentPath, ushort checkpoint, Action<SandboxLevel, ushort> load, XSharp.Engine.Levels.StageVariant variant = XSharp.Engine.Levels.StageVariant.Automatic)
        : this()
    {
        this.catalog = catalog;
        this.load = load;
        gameBox.Items.AddRange(Enum.GetValues<OriginalGame>().Cast<object>().ToArray());
        // Measure the actual UI font at the monitor DPI, including the collapsed selector.
        int widest = catalog.Levels.Select(level => TextRenderer.MeasureText(level.Label, levelBox.Font).Width)
            .DefaultIfEmpty().Max();
        int extra = widest + SystemInformation.VerticalScrollBarWidth + 12 - levelBox.Width;
        if (extra > 0)
            ClientSize = new Size(System.Math.Min(Screen.FromControl(this).WorkingArea.Width - 32,
                ClientSize.Width + extra), ClientSize.Height);
        levelBox.DropDownWidth = System.Math.Max(levelBox.Width, widest + SystemInformation.VerticalScrollBarWidth + 12);
        var current = currentPath == null ? null : catalog.Find(currentPath, variant);
        gameBox.SelectedItem = current?.Game ?? OriginalGame.X1;
        if (current != null)
        {
            levelBox.SelectedItem = current;
            if (checkpointBox.Items.Contains(checkpoint))
                checkpointBox.SelectedItem = checkpoint;
        }
    }

    private void GameChanged(object? sender, EventArgs e)
    {
        levelBox.Items.Clear();
        if (catalog == null || gameBox.SelectedItem is not OriginalGame game)
            return;
        levelBox.Items.AddRange(catalog.Levels.Where(level => level.Game == game)
            .OrderBy(level => level.MenuNumber).ThenBy(level => level.Variant).ThenBy(level => level.Label, StringComparer.Ordinal)
            .Cast<object>().ToArray());
        if (levelBox.Items.Count > 0)
            levelBox.SelectedIndex = 0;
        else
            UpdateCheckpoints();
    }

    private void LevelChanged(object? sender, EventArgs e)
    {
        UpdateCheckpoints();
    }

    internal string FailureDetails { get; private set; } = "";

    private void ClearStatus()
    {
        FailureDetails = "";
        detailsButton.Visible = false;
        statusLabel.Text = "";
    }

    internal void ShowFailure(string context, Exception failure)
    {
        // Keep the original load error first, even if restoring another
        // level failed too. Retain all wrappers and stacks for diagnosis.
        var error = failure.GetBaseException();
        bool restoreFailed = failure is LevelRestoreException;
        if (error is AggregateException { InnerExceptions.Count: > 0 } group)
            error = group.InnerExceptions[0].GetBaseException();

        string reason = $"{error.GetType().Name} — {error.Message}";
        statusLabel.Text = restoreFailed ? $"Restore also failed. {reason}" : reason;
        FailureDetails = $"{context} — {statusLabel.Text}{Environment.NewLine}{failure}";
        detailsButton.Visible = true;
        XSharp.Engine.BaseEngine.Engine?.LogModalError(FailureDetails, "LevelSandbox");
    }

    private void ShowDetails(object? sender, EventArgs e)
    {
        using var dialog = new Form
        {
            Text = "Level selection error",
            StartPosition = FormStartPosition.CenterParent,
            ShowInTaskbar = false,
            MinimizeBox = false,
            ClientSize = new Size(720, 360)
        };
        var text = new TextBox
        {
            Name = "exceptionDetails",
            AccessibleName = "Error details",
            ReadOnly = true,
            Multiline = true,
            ScrollBars = ScrollBars.Both,
            WordWrap = false,
            Dock = DockStyle.Fill,
            Text = FailureDetails
        };
        var close = new Button { Text = "Close", AutoSize = true, Dock = DockStyle.Bottom, DialogResult = DialogResult.Cancel };
        dialog.Controls.Add(text);
        dialog.Controls.Add(close);
        dialog.CancelButton = close;
        text.Select(0, 0);
        dialog.ShowDialog(this);
    }

    private void UpdateCheckpoints()
    {
        ClearStatus();
        checkpointBox.Items.Clear();
        var level = levelBox.SelectedItem as SandboxLevel;
        checkpointBox.Enabled = loadButton.Enabled = level != null;
        if (level == null)
        {
            statusLabel.Text = "No installed stages for this game. Open a level package to continue.";
            return;
        }
        int count;
        try
        {
            count = level.CheckpointCount;
        }
        catch (Exception exception)
        {
            checkpointBox.Enabled = loadButton.Enabled = false;
            ShowFailure($"Read checkpoints for {level.Game} stage {level.Stage:D2}", exception);
            return;
        }
        for (int point = 0; point < count; point++)
            if (level.HasCheckpoint(point))
                checkpointBox.Items.Add((ushort) point);
        checkpointBox.SelectedIndex = 0;
    }

    private void BrowseLevel(object? sender, EventArgs e)
    {
        if (catalog == null)
            return;
        using var browse = new OpenFileDialog
        {
            Title = "Open level package",
            Filter = "XSharp levels (*.xlevel)|*.xlevel",
            CheckFileExists = true
        };
        if (browse.ShowDialog(this) == DialogResult.OK)
            OpenPackage(browse.FileName);
    }

    internal void OpenPackage(string path)
    {
        if (catalog == null)
            return;
        try
        {
            var level = catalog.AddFile(path);
            gameBox.SelectedItem = level.Game;
            GameChanged(gameBox, EventArgs.Empty);
            levelBox.SelectedItem = level;
        }
        catch (Exception exception) when (exception is InvalidDataException or IOException or UnauthorizedAccessException or ArgumentException)
        {
            ShowFailure($"Open {Path.GetFileName(path)}", exception);
        }
    }

    private void LoadLevel(object? sender, EventArgs e)
    {
        if (load == null || levelBox.SelectedItem is not SandboxLevel level || checkpointBox.SelectedItem is not ushort point)
            return;
        loadButton.Enabled = false;
        ClearStatus();
        try
        {
            load(level, point);
            DialogResult = DialogResult.OK;
        }
        catch (Exception exception)
        {
            ShowFailure($"Load {level.Game} stage {level.Stage:D2}, checkpoint {point}, variant {level.Variant}", exception);
        }
        finally
        {
            loadButton.Enabled = true;
        }
    }
}

internal sealed class LevelRestoreException(Exception loading, Exception restoring)
    : AggregateException("Loading the selected level and restoring the previous one both failed.", loading, restoring)
{
}
