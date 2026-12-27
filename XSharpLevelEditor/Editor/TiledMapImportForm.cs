using System.ComponentModel;
using XSharp.LevelEditing;

namespace XSharp.Editor;

internal partial class TiledMapImportForm : Form
{
    private const string Hint = "Import creates a new .xproject and .assets folder. Relative project paths use the map folder. Your Tiled files stay unchanged.";
    private readonly Func<IWin32Window, bool>? confirmClose;
    private readonly Func<string, string, string, Task>? import;
    private string suggestedProject = "";
    private bool importing;

    public TiledMapImportForm()
    {
        InitializeComponent();
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

        game.SelectedIndex = 0;
        status.Text = Hint;
        browseMap.Click += BrowseMap;
        browseProject.Click += BrowseProject;
        source.TextChanged += SourceChanged;
        destination.TextChanged += (_, _) => SetStatus(Hint);
        accept.Click += async (_, _) => await TryImportAsync();
        FormClosing += (_, e) => { if (importing) e.Cancel = true; };
    }

    internal TiledMapImportForm(string? defaultGame, Func<IWin32Window, bool> confirmClose,
        Func<string, string, string, Task> import) : this()
    {
        this.confirmClose = confirmClose;
        this.import = import;
        if (defaultGame is "X1" or "X2" or "X3") game.SelectedItem = defaultGame;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal string MapPath { get => source.Text.Trim().Trim('"'); set => source.Text = value; }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal string ProjectPath { get => destination.Text.Trim().Trim('"'); set => destination.Text = value; }
    internal string Game => (string)game.SelectedItem!;

    private void SourceChanged(object? sender, EventArgs e)
    {
        SetStatus(Hint);
        if (ProjectPath.Length != 0 && ProjectPath != suggestedProject) return;
        string map = MapPath;
        suggestedProject = Path.ChangeExtension(Path.IsPathFullyQualified(map) ? map : Path.GetFileName(map), LevelProject.Extension);
        ProjectPath = suggestedProject;
    }

    private void BrowseMap(object? sender, EventArgs e)
    {
        using var open = new OpenFileDialog
        {
            Title = "Choose a Tiled map",
            InitialDirectory = Path.GetDirectoryName(MapPath),
            Filter = "Tiled maps|*.tmj;*.json;*.tmx|Tiled JSON maps|*.tmj;*.json|Tiled XML maps|*.tmx",
            RestoreDirectory = true,
            CheckFileExists = true
        };
        if (open.ShowDialog(this) == DialogResult.OK) MapPath = open.FileName;
    }

    private void BrowseProject(object? sender, EventArgs e)
    {
        using var save = new SaveFileDialog
        {
            Title = "Choose a new project name",
            Filter = "XSharp source project|*.xproject",
            FileName = Path.GetFileName(ProjectPath),
            InitialDirectory = Path.GetDirectoryName(Path.IsPathFullyQualified(ProjectPath) ? ProjectPath : MapPath),
            DefaultExt = "xproject",
            RestoreDirectory = true,
            // This picker only selects a path. Existing destinations are always rejected.
            OverwritePrompt = false
        };
        if (save.ShowDialog(this) == DialogResult.OK) ProjectPath = save.FileName;
    }

    internal async Task<bool> TryImportAsync()
    {
        if (importing || import == null || confirmClose == null) return false;
        try
        {
            if (MapPath.Length == 0 || Path.GetExtension(MapPath).ToLowerInvariant() is not (".tmj" or ".json" or ".tmx"))
                throw new InvalidDataException("Choose a .tmj, .json or .tmx map.");
            string map = Path.GetFullPath(MapPath);
            if (!File.Exists(map)) throw new FileNotFoundException("The selected Tiled map could not be found.", map);
            if (ProjectPath.Length == 0) throw new InvalidDataException("Choose a new project name.");
            string project = Path.GetFullPath(ProjectPath, Path.GetDirectoryName(map)!);
            if (Path.EndsInDirectorySeparator(project)) throw new InvalidDataException("Enter a project file name.");
            if (!Path.HasExtension(project)) project += LevelProject.Extension;
            TiledMapImporter.ValidateDestination(project);
            if (ProjectPath == suggestedProject) suggestedProject = project;
            ProjectPath = project;
            SetStatus(Hint);
            if (!confirmClose(this))
            {
                SetStatus("Import canceled. Your project is still open. Check Output if saving failed.");
                return false;
            }

            // Keep the owner modal and the choices stable while the converter writes.
            SetImporting(true);
            SetStatus("Importing the map and preparing the project...");
            await import(map, project, Game);
        }
        catch (Exception error)
        {
            SetStatus(error.Message, true);
            return false;
        }
        finally { SetImporting(false); }

        DialogResult = DialogResult.OK;
        return true;
    }

    private void SetImporting(bool value)
    {
        importing = value;
        UseWaitCursor = value;
        source.Enabled = destination.Enabled = browseMap.Enabled = browseProject.Enabled =
            game.Enabled = accept.Enabled = cancel.Enabled = !value;
    }

    private void SetStatus(string message, bool error = false)
    {
        status.ForeColor = error ? Color.Firebrick : SystemColors.ControlText;
        status.Text = message;
    }
}
