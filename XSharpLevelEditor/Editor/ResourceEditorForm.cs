using XSharp.LevelEditing;

namespace XSharp.Editor;

internal partial class ResourceEditorForm : Form
{
    private readonly TileResourceEditor session = null!;
    private bool updating = true;

    private Dictionary<string, byte[]>? accepted;
    internal Dictionary<string, byte[]> Result => accepted ?? session.Changes();
    internal TileResourceEditor.Position Selection => session.Selection;

    public ResourceEditorForm()
    {
        InitializeComponent();
        if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
            InitializeBindings();
    }

    internal ResourceEditorForm(Dictionary<string, byte[]> source, string name, int selected,
        TileResourceKind kind = TileResourceKind.Map) : this()
    {
        session = new(source, name, kind, selected);
        if (!session.EditingMap)
        {
            mapLabel.Text = "2x2 preview";
            mapId.Visible = addMap.Visible = quadrant.Visible = flags.Visible = false;
            collision.Visible = collisionLabel.Visible = false;
            if (session.TileCount > 0) tileId.Minimum = 0;
            mapView.GridStep = 16;
        }
        else
        {
            mapView.GridStep = 8;
            mapView.EditPixel = (x, y, _) => quadrant.SelectedIndex = (y / 8) * 2 + x / 8;
        }
        mapView.Pixels = MapPixels;
        tileView.Pixels = session.TilePixels;
        tileView.EditPixel = EditPixel;
        tileView.StrokeEnded = () => { session.EndStroke(); RefreshHistory(); };
        paletteView.Pixels = session.PalettePixels;
        paletteView.EditPixel = PickColor;
        RefreshFields();
    }

    private uint[] MapPixels()
    {
        if (session.EditingMap) return session.Preview.Pixels(Selection.Map);
        var pixels = new uint[256];
        var tile = session.TilePixels();
        for (int i = 0; i < 256; i++)
            pixels[i] = tile[(i / 16 % 8) * 8 + i % 8];
        return pixels;
    }

    private void EditPixel(int x, int y, MouseButtons button)
    {
        if (button == MouseButtons.Middle) session.Sample(x, y);
        else session.Paint(x, y, button == MouseButtons.Right);
        RefreshViews();
    }

    private void PickColor(int x, int y, MouseButtons button)
    {
        session.SelectColor(y * 4 + x);
        RefreshViews();
        if (button != MouseButtons.Right || Selection.Color == 0) return;

        uint argb = session.PalettePixels()[Selection.Color];
        using var dialog = new ColorDialog { Color = Color.FromArgb(unchecked((int)argb)), FullOpen = true };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        session.SetColor(unchecked((uint)dialog.Color.ToArgb()));
        RefreshViews();
    }

    private void SelectMap()
    {
        if (updating || !session.EditingMap || quadrant.SelectedIndex < 0) return;
        session.SelectMap((int)mapId.Value, quadrant.SelectedIndex);
        RefreshFields();
    }

    private void ApplyCell()
    {
        if (updating) return;
        session.SetCell((int)tileId.Value, (int)bank.Value, mirrored.Checked, flipped.Checked, priority.Checked);
        RefreshViews();
    }

    private void RefreshFields()
    {
        updating = true;
        try
        {
            mapId.Maximum = System.Math.Max(0, session.Preview.Count - 1);
            mapId.Value = System.Math.Max(0, Selection.Map);
            quadrant.SelectedIndex = Selection.Quadrant;
            tileId.Maximum = session.TileCount - 1;
            tileId.Value = Selection.Tile;
            bank.Maximum = session.BankCount - 1;
            bank.Value = Selection.Bank;
            mirrored.Checked = session.Mirrored;
            flipped.Checked = session.Flipped;
            priority.Checked = session.Priority;
            collision.Value = session.Preview.Collision(Selection.Map);
            addMap.Enabled = session.Preview.Count < 1024;
            addTile.Enabled = session.TileCount < 1024;
        }
        finally { updating = false; }
        RefreshViews();
    }

    private void RefreshViews()
    {
        int index = Selection.Color;
        paletteView.Highlight = new(index % 4, index / 4, 1, 1);
        if (session.EditingMap)
            mapView.Highlight = new(Selection.Quadrant % 2 * 8, Selection.Quadrant / 2 * 8, 8, 8);
        duplicateTile.Enabled = Selection.Tile >= 0 && session.TileCount < 1024;
        string value = index == 0 ? "transparent" : !session.HasColor ? "undefined"
            : $"#{session.PalettePixels()[index] & 0xFFFFFF:X6}";
        colorHint.Text = $"Index {index}  {value}\n\nColors are shared.\nRight-click a color to edit.\nMiddle-click tile to sample.\nRight-click tile to erase.";
        instructions.Text = !session.EditingMap ? "The preview repeats this tile.\nChanging banks only updates the preview."
            : Selection.Tile < 0 ? "Tile -1 leaves this quadrant empty.\nSelect a tile or create one to paint."
            : "Click a quadrant. Painting edits all uses.\nDuplicate isolates the tile pixels.";
        RefreshHistory();
        mapView.Invalidate();
        tileView.Invalidate();
        paletteView.Invalidate();
    }

    private void RefreshHistory()
    {
        undo.Enabled = session.CanUndo;
        redo.Enabled = session.CanRedo;
    }

    private void NavigateHistory(bool forward)
    {
        if (forward) session.Redo();
        else session.Undo();
        RefreshFields();
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (session != null && (keyData == (Keys.Control | Keys.Z) || keyData == (Keys.Control | Keys.Y)
            || keyData == (Keys.Control | Keys.Shift | Keys.Z)))
        {
            NavigateHistory(keyData != (Keys.Control | Keys.Z));
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    internal static void RunSmoke(Dictionary<string, byte[]> assets, string tilemap)
    {
        static void Need(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }

        using var tiles = new ResourceEditorForm(assets, tilemap, 1, TileResourceKind.Tile);
        tiles.bank.Value = 1;
        tiles.tileId.Value = 2;
        Need(tiles.Result.Count == 0 && !tiles.undo.Enabled, "Browsing tiles changed a map.");
        Need(!tiles.tileView.TryPick(new Point(-1, 9), out _) && !tiles.tileView.TryPick(new Point(9, -1), out _),
            "A drag outside the canvas wrote the first row or column.");
        using var scaled = new ResourceCanvas { Size = new Size(384, 384), GridSize = 8 };
        Need(scaled.TryPick(new Point(383, 383), out var hit) && hit == new Point(7, 7),
            "A scaled tile view did not map the last pixel to its displayed cell.");
        tiles.paletteView.EditPixel!(1, 0, MouseButtons.Left);
        tiles.tileView.EditPixel!(0, 0, MouseButtons.Left);
        tiles.tileView.EditPixel!(1, 0, MouseButtons.Left);
        tiles.tileView.StrokeEnded!();
        Need(tiles.undo.Enabled && tiles.Result.Keys.Single().StartsWith("tilesets/"), "A stroke modified unrelated assets.");
        var message = new Message();
        Need(tiles.ProcessCmdKey(ref message, Keys.Control | Keys.Z) && tiles.Result.Count == 0 && tiles.redo.Enabled,
            "Ctrl+Z did not restore the whole tile stroke.");
        Need(tiles.ProcessCmdKey(ref message, Keys.Control | Keys.Y) && tiles.Result.Count == 1,
            "Ctrl+Y did not restore the tile stroke.");
        using var maps = new ResourceEditorForm(assets, tilemap, 1);
        maps.quadrant.SelectedIndex = 2;
        maps.tileId.Value = -1;
        Need(maps.tileView.Pixels!().All(p => p == 0), "An empty quadrant did not clear the tile view.");
        maps.ProcessCmdKey(ref message, Keys.Control | Keys.Z);
        Need(maps.tileId.Value == 1 && maps.Result.Count == 0, "Undo did not restore the selected quadrant.");
    }
}
