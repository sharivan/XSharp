using System.ComponentModel;
using XSharp.LevelEditing;

namespace XSharp.Editor;

internal partial class AsepriteImportForm : Form
{
    private readonly MapDocument? document;
    private readonly Point spritePosition;
    private string suggested = "";
    private bool busy;

    internal AsepriteImportResult? Result { get; private set; }
    internal bool Attached => attach.Checked;
    internal Guid? PlacedEntityId { get; private set; }

    public AsepriteImportForm()
    {
        InitializeComponent();
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        browseSource.Click += (_, _) => BrowseSource();
        browseImage.Click += (_, _) => BrowseImage();
        browseOutput.Click += (_, _) => BrowseOutput();
        sourcePath.TextChanged += (_, _) =>
        {
            imagePath.Clear();
            imagePath.Enabled = browseImage.Enabled = sourcePath.Text.Trim().EndsWith(".json", StringComparison.OrdinalIgnoreCase);
            SuggestDestination();
            ResetPreview();
        };
        attach.CheckedChanged += (_, _) =>
        {
            placeSprite.Enabled = document != null && attach.Checked;
            if (!placeSprite.Enabled) placeSprite.Checked = false;
            SuggestDestination();
        };
        placeSprite.CheckedChanged += (_, _) => status.Text = placeSprite.Checked
            ? $"Place the sprite at ({spritePosition.X}, {spritePosition.Y}) using the selected or first tag."
            : "Import creates a new .xanim and PNG.";
        customPivot.CheckedChanged += (_, _) =>
        {
            pivotX.Enabled = pivotY.Enabled = customPivot.Checked;
            ResetPreview();
        };
        imagePath.TextChanged += (_, _) => ResetPreview();
        columns.ValueChanged += (_, _) => ResetPreview();
        pivotX.ValueChanged += (_, _) => ResetPreview();
        pivotY.ValueChanged += (_, _) => ResetPreview();
        preview.Click += async (_, _) => await ProcessAsync(import: false);
        import.Click += async (_, _) => await ProcessAsync(import: true);
        FormClosing += (_, e) => { if (busy) e.Cancel = true; };
        DragEnter += (_, e) => e.Effect = !busy && DroppedSource(e) != null ? DragDropEffects.Copy : DragDropEffects.None;
        DragDrop += (_, e) => { if (!busy && DroppedSource(e) is string file) sourcePath.Text = file; };
        BindPreview();
        ResetPreview();
    }

    internal AsepriteImportForm(MapDocument? document, RectangleF? visibleMap = null) : this()
    {
        this.document = document;
        if (document == null) return;
        spritePosition = PlacementPoint(document, visibleMap);
        attach.Enabled = true;
        attach.Text = "Add both files to " + Path.GetFileName(document.FilePath) + " as project assets";
    }

    private static Point PlacementPoint(MapDocument document, RectangleF? visibleMap)
    {
        // Clip each axis to the gameplay layout before applying the editor's eight-pixel entity snap.
        static int Center(float start, float end, int extent)
        {
            float first = System.Math.Clamp(start, 0, extent), last = System.Math.Clamp(end, 0, extent);
            int middle = (int)((first + last) / 2);
            return System.Math.Min(middle / 8 * 8, extent - 8);
        }

        var foreground = document.Project.Layers.Single(layer => layer.Name == "ForegroundLayout");
        var (width, height) = document.Size(foreground);
        var area = visibleMap is { Width: > 0, Height: > 0 } view ? view : new RectangleF(0, 0, width * 16, height * 16);
        return new Point(Center(area.Left, area.Right, width * 16), Center(area.Top, area.Bottom, height * 16));
    }

    private static string? DroppedSource(DragEventArgs e) =>
        e.Data?.GetData(DataFormats.FileDrop) is string[] { Length: 1 } files &&
        Path.GetExtension(files[0]).ToLowerInvariant() is ".ase" or ".aseprite" or ".json" ? files[0] : null;

    private void BrowseSource()
    {
        using var open = new OpenFileDialog
        {
            Title = "Choose an Aseprite sprite or exported timeline",
            Filter = "Aseprite files|*.ase;*.aseprite;*.json|Aseprite sprites|*.ase;*.aseprite|JSON sprite sheets|*.json",
            RestoreDirectory = true
        };
        if (open.ShowDialog(this) == DialogResult.OK) sourcePath.Text = open.FileName;
    }

    private void BrowseImage()
    {
        using var open = new OpenFileDialog { Title = "Choose the PNG for this JSON", Filter = "PNG sheet|*.png", RestoreDirectory = true };
        if (open.ShowDialog(this) == DialogResult.OK) imagePath.Text = open.FileName;
    }

    private void BrowseOutput()
    {
        using var save = new SaveFileDialog
        {
            Title = "Choose a new animation name",
            Filter = "XSharp sprite animation|*.xanim",
            DefaultExt = "xanim",
            FileName = outputPath.Text,
            OverwritePrompt = false,
            CheckPathExists = false,
            RestoreDirectory = true
        };
        if (save.ShowDialog(this) == DialogResult.OK) outputPath.Text = save.FileName;
    }

    private void SuggestDestination()
    {
        if (outputPath.Text.Length != 0 && outputPath.Text != suggested) return;
        string source = sourcePath.Text.Trim();
        string stem = Path.GetFileNameWithoutExtension(source);
        string folder = Path.GetDirectoryName(source) ?? "";
        if (document != null && attach.Checked)
            folder = Path.Combine(Path.GetDirectoryName(document.FilePath)!, Path.GetFileNameWithoutExtension(document.FilePath) + ".assets", "animations");
        else if (imagePath.Enabled)
            stem += ".imported"; // Never suggest overwriting a same-name JSON companion PNG.
        suggested = source.Length == 0 ? "" : Path.Combine(folder, stem + ".xanim");
        outputPath.Text = suggested;
    }

    private AsepriteImportOptions ReadOptions() => new(
        ImagePath: imagePath.Enabled && !string.IsNullOrWhiteSpace(imagePath.Text) ? imagePath.Text.Trim() : null,
        PivotX: customPivot.Checked ? (int)pivotX.Value : null,
        PivotY: customPivot.Checked ? (int)pivotY.Value : null,
        Columns: columns.Value == 0 ? null : (int)columns.Value);

    private string CheckDestination()
    {
        if (string.IsNullOrWhiteSpace(outputPath.Text)) throw new ArgumentException("Choose a new output file ending in .xanim.");
        string file = Path.GetFullPath(outputPath.Text.Trim());
        if (placeSprite.Checked && document?.Project.EntityClasses.Any(c => c.Name == "prop_sprite" && c.RuntimeClass != "prop_sprite") == true)
            throw new InvalidDataException("This project maps prop_sprite to another runtime class. Turn off Place sprite to import the animation without a placement.");
        if (document != null) SpriteAnimationAssets.CheckTarget(document, file, attach.Checked, placeSprite.Checked);
        foreach (string target in new[] { file, Path.ChangeExtension(file, ".png") })
            if (File.Exists(target) || Directory.Exists(target))
                throw new IOException($"'{target}' already exists. Choose a new name for the animation and its PNG sheet.");
        return file;
    }

    private async Task ProcessAsync(bool import)
    {
        if (busy) return;
        try
        {
            string source = sourcePath.Text.Trim();
            if (source.Length == 0) throw new ArgumentException("Choose an .ase, .aseprite or .json file to continue.");
            var options = ReadOptions();
            string destination = import ? CheckDestination() : "";
            busy = true;
            layout.Enabled = false;
            UseWaitCursor = true;
            status.Text = import ? "Writing the animation and PNG…" : "Reading the animation…";
            if (import)
            {
                var result = await Task.Run(() => AsepriteImporter.Import(source, destination, options));
                FinishImport(result);
            }
            else
            {
                ResetPreview();
                var conversion = await Task.Run(() => AsepriteImporter.Convert(source, "preview.png", options));
                DisplayPreview(conversion);
                status.Text = "Preview only. Import to write both files.";
            }
        }
        catch (Exception error)
        {
            status.Text = "Check the details and try again.";
            details.ForeColor = Color.Firebrick;
            details.Text = error.Message;
        }
        finally
        {
            busy = false;
            layout.Enabled = true;
            UseWaitCursor = false;
        }
        if (Result != null) DialogResult = DialogResult.OK;
    }

    internal static string AssetEntry(AsepriteImportResult result) => "animations/" + Path.GetFileName(result.ManifestPath);

    private void FinishImport(AsepriteImportResult result)
    {
        if (document != null && attach.Checked)
        {
            try
            {
                ProjectEntity? entity = null;
                if (placeSprite.Checked)
                {
                    entity = new ProjectEntity { ClassName = "prop_sprite", X = spritePosition.X, Y = spritePosition.Y };
                    string? selectedTag = null;
                    // Import rereads the source. A tag can be renamed or removed after the preview.
                    if (tagList.SelectedItem is string tag)
                    {
                        if (result.TagNames.Contains(tag, StringComparer.Ordinal))
                            selectedTag = tag;
                        else
                            result = result with { Warnings = [.. result.Warnings,
                                $"Preview tag '{tag}' is missing from the imported source. The sprite will use the first tag."] };
                    }
                    SpriteAnimationField.BindImport(document.Project, entity, AssetEntry(result), selectedTag);
                }
                SpriteAnimationAssets.Attach(document, result.ManifestPath, entity);
                PlacedEntityId = entity?.Id;
            }
            catch (Exception error)
            {
                throw new IOException($"Exported '{result.ManifestPath}' and '{result.SheetPath}'. " +
                    "Could not add them to the project. " + error.Message, error);
            }
        }
        Result = result;
    }
}
