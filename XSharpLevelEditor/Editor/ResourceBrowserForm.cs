using System.Globalization;
using XSharp.LevelEditing;
namespace XSharp.Editor;

/// <summary>Edits a detached resource/library snapshot. Apply is one document history command.</summary>
internal partial class ResourceBrowserForm : Form
{
    internal Dictionary<string, byte[]> Assets { get; } = [];
    internal List<TileComposition> Compositions { get; } = [];
    internal TileStamp? Placement { get; private set; }
    private TilemapPreview atlas = null!;
    private readonly string tilemap = "";
    private bool loading;
    private readonly Dictionary<int, Bitmap> thumbnails = [];
    private record Entry(int Id, string Name, TileComposition? Composition = null) { public override string ToString() => Name; }
    private Entry? Selected => entries.SelectedItem as Entry;
    private string Kind => kind.SelectedItem?.ToString() ?? "Tilemaps";
    private TileResourceKind ResourceKind => Kind switch
    {
        "Palettes" => TileResourceKind.Palette,
        "Tilesets" => TileResourceKind.Tile,
        _ => TileResourceKind.Map
    };

    public ResourceBrowserForm()
    {
        InitializeComponent();
        if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime) Bind();
    }
    internal ResourceBrowserForm(MapDocument document, string tilemap, int selected = 0) : this()
    {
        this.tilemap = tilemap;
        foreach (var pair in document.Assets) Assets.Add(pair.Key, pair.Value);
        Compositions.AddRange(LevelProject.Clone(document.Project.Compositions));
        if (Compositions.Count == 0) Compositions.AddRange(CompositionLibrary.FromLayers(document.Project));
        Text = "Visual resources - " + tilemap;
        atlas = new(Assets, tilemap);
        kind.SelectedItem = "Tilemaps";
        if (entries.Items.Count > 0) entries.SelectedIndex = System.Math.Clamp(selected, 0, entries.Items.Count - 1);
    }
    private void Bind()
    {
        kind.SelectedIndexChanged += (_, _) => RefreshEntries();
        entries.SelectedIndexChanged += (_, _) => SelectEntry();
        entries.DrawItem += DrawEntry;
        entries.DoubleClick += (_, _) => EditEntry();
        accept.Click += (_, _) => { if (!NamesValid()) DialogResult = DialogResult.None; };
        edit.Click += (_, _) => EditEntry();
        add.Click += (_, _) => NewComposition(false);
        duplicate.Click += (_, _) => NewComposition(true);
        resourceName.TextChanged += (_, _) => { if (!loading && Selected?.Composition is { } c) { c.Name = resourceName.Text; entries.Invalidate(); } };
        place.Click += (_, _) =>
        {
            if (Selected is not { } e || !NamesValid()) return;
            Placement = e.Composition?.Stamp() ?? new TileStamp(1, 1, [e.Id]);
            DialogResult = DialogResult.OK;
        };
        preview.Pixels = () => Selected is { } e ? Pixels(e) : new uint[256];
        preview.EditPixel = PaintComposition;
        Disposed += (_, _) => ClearThumbnails();
    }
    private bool NamesValid()
    {
        if (Compositions.All(c => !string.IsNullOrWhiteSpace(c.Name))) return true;
        MessageBox.Show(this, "Give every block and scene a name before applying.");
        return false;
    }
    private void ClearThumbnails() { foreach (var image in thumbnails.Values) image.Dispose(); thumbnails.Clear(); }
    private void RefreshEntries(int selected = 0)
    {
        if (atlas == null) return;
        brush.Maximum = System.Math.Max(0, atlas.Count - 1);
        ClearThumbnails(); entries.Items.Clear();
        if (Kind is "Blocks" or "Scenes")
        {
            int size = Kind == "Blocks" ? 2 : 16;
            foreach (var c in Compositions.Where(c => c.Tilemap == tilemap && c.Size == size)) entries.Items.Add(new Entry(entries.Items.Count, c.Name, c));
        }
        else
        {
            int count = Kind switch { "Palettes" => (atlas.Palette["colors"]!.AsArray().Count + 15) / 16, "Tilesets" => atlas.Tileset["tiles"]!.AsArray().Count, _ => atlas.Count };
            for (int id = 0; id < count; id++) entries.Items.Add(new Entry(id, Kind switch { "Palettes" => "Palette bank " + id, "Tilesets" => "8x8 tile " + id, _ => "16x16 map " + id }));
        }
        if (entries.Items.Count > 0) entries.SelectedIndex = System.Math.Clamp(selected, 0, entries.Items.Count - 1);
        else SelectEntry();
    }
    private void SelectEntry()
    {
        loading = true; resourceName.Text = Selected?.Composition?.Name ?? Selected?.Name ?? "";
        resourceName.ReadOnly = Selected?.Composition == null;
        bool composition = Kind is "Blocks" or "Scenes";
        add.Enabled = true; duplicate.Enabled = Selected != null;
        brush.Visible = composition; place.Enabled = Selected != null && Kind is "Tilemaps" or "Blocks" or "Scenes";
        edit.Enabled = Selected != null;
        int size = Selected?.Composition is { } c ? c.Size * 16 : Kind == "Palettes" ? 4 : Kind == "Tilesets" ? 8 : 16;
        preview.GridStep = composition ? 16 : 1;
        hint.Text = composition
            ? "Paint with the map ID beside the name. Middle-click a cell to pick its map. Right-click to erase."
            : "Double-click to edit. Ctrl+Z and Ctrl+Y undo and redo inside the tile editor.";
        preview.GridSize = size;
        int scale = System.Math.Max(1, LogicalToDeviceUnits(256) / size);
        preview.Size = new(size * scale, size * scale);
        preview.Invalidate(); loading = false;
    }
    private uint[] Pixels(Entry e)
    {
        if (e.Composition is { } c)
        {
            int side = c.Size * 16; var result = new uint[side * side];
            var maps = new Dictionary<int, uint[]>();
            for (int row = 0; row < c.Size; row++) for (int col = 0; col < c.Size; col++)
            {
                int map = c.Cells[row * c.Size + col]; if (map < 0 || map >= atlas.Count) continue;
                if (!maps.TryGetValue(map, out var pixels)) maps.Add(map, pixels = atlas.Pixels(map));
                for (int y = 0; y < 16; y++) Array.Copy(pixels, y * 16, result, (row * 16 + y) * side + col * 16, 16);
            }
            return result;
        }
        if (Kind == "Tilemaps") return atlas.Pixels(e.Id);
        uint ColorAt(int index)
        {
            var colors = atlas.Palette["colors"]!.AsArray(); if (index >= colors.Count) return 0;
            uint color = uint.Parse(colors[index]!.ToString().TrimStart('#'), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            return (color & 0xFF00FF00) | ((color & 255) << 16) | ((color >> 16) & 255);
        }
        if (Kind == "Palettes") return Enumerable.Range(0, 16).Select(i => i == 0 ? 0 : ColorAt(e.Id * 16 + i)).ToArray();
        var data = atlas.Tileset["tiles"]![e.Id]!["data"]!;
        return Enumerable.Range(0, 64).Select(i => data[i / 8]![i % 8]!.GetValue<int>()).Select(i => i == 0 ? 0 : ColorAt(i)).ToArray();
    }
    private void DrawEntry(object? sender, DrawItemEventArgs e)
    {
        e.DrawBackground(); if (e.Index < 0) return;
        var item = (Entry)entries.Items[e.Index];
        if (!thumbnails.TryGetValue(e.Index, out var bitmap))
        {
            uint[] pixels;
            try { pixels = Pixels(item); }
            catch (Exception error) when (ProjectDiagnostics.Recoverable(error)) { hint.Text = "Resource preview: " + error.Message; pixels = new uint[256]; }
            int side = (int)System.Math.Sqrt(pixels.Length);
            bitmap = new Bitmap(side, side);
            var data = bitmap.LockBits(new(0, 0, side, side), System.Drawing.Imaging.ImageLockMode.WriteOnly, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            try { System.Runtime.InteropServices.Marshal.Copy(pixels.Select(p => unchecked((int)p)).ToArray(), 0, data.Scan0, pixels.Length); } finally { bitmap.UnlockBits(data); }
            thumbnails.Add(e.Index, bitmap);
        }
        e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
        e.Graphics.DrawImage(bitmap, new Rectangle(e.Bounds.X + 2, e.Bounds.Y + 2, 40, 40));
        TextRenderer.DrawText(e.Graphics, item.Composition?.Name ?? item.Name, e.Font, new Rectangle(e.Bounds.X + 46, e.Bounds.Y, e.Bounds.Width - 46, e.Bounds.Height), e.ForeColor, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        e.DrawFocusRectangle();
    }
    private void PaintComposition(int x, int y, MouseButtons button)
    {
        if (Selected?.Composition is not { } c) return;
        if ((uint)x >= c.Size * 16 || (uint)y >= c.Size * 16) return;
        int index = y / 16 * c.Size + x / 16;
        if (button == MouseButtons.Middle)
        {
            if (c.Cells[index] >= 0 && c.Cells[index] < atlas.Count) brush.Value = c.Cells[index];
            return;
        }
        int map = button == MouseButtons.Right ? -1 : (int)brush.Value;
        if (map >= atlas.Count || c.Cells[index] == map) return;
        c.Cells[index] = map;
        if (thumbnails.Remove(entries.SelectedIndex, out var image)) image.Dispose();
        entries.Invalidate();
        preview.Invalidate();
    }

    private void EditEntry()
    {
        if (Selected is not { } entry) return;
        if (entry.Composition != null)
        {
            brush.Focus();
            return;
        }
        using var editor = new ResourceEditorForm(Assets, tilemap, entry.Id, ResourceKind);
        if (editor.ShowDialog(this) == DialogResult.OK) AcceptResource(editor);
    }

    private void AcceptResource(ResourceEditorForm editor) => RefreshAtlas(editor.Result, editor.Selection);

    private void RefreshAtlas(Dictionary<string, byte[]> changes, TileResourceEditor.Position selection)
    {
        foreach (var pair in changes) Assets[pair.Key] = pair.Value;
        if (changes.Count != 0) atlas = new(Assets, tilemap);
        int selected = ResourceKind switch
        {
            TileResourceKind.Palette => selection.Bank,
            TileResourceKind.Tile => selection.Tile,
            _ => selection.Map
        };
        RefreshEntries(selected);
    }

    private void NewComposition(bool clone)
    {
        if (Kind is not ("Blocks" or "Scenes"))
        {
            var editor = new TileResourceEditor(Assets, tilemap, ResourceKind, Selected?.Id ?? 0);
            bool added = ResourceKind switch
            {
                TileResourceKind.Palette => editor.AddBank(clone),
                TileResourceKind.Tile => editor.AddTile(clone),
                _ => editor.AddMap(clone)
            };
            if (!added)
            {
                MessageBox.Show(this, "This resource has reached the engine's current indexed atlas capacity.");
                return;
            }
            RefreshAtlas(editor.Changes(), editor.Selection);
            return;
        }
        int size = Kind == "Scenes" ? 16 : 2;
        var c = clone && Selected?.Composition is { } template ? LevelProject.Clone(template) : new TileComposition { Size = size, Cells = Enumerable.Repeat(-1, size * size).ToArray(), Tilemap = tilemap };
        c.Id = Guid.NewGuid(); c.Name = (size == 16 ? "Scene " : "Block ") + Compositions.Count;
        Compositions.Add(c); RefreshEntries(entries.Items.Count);
    }
}

partial class ResourceBrowserForm
{
    private bool nonActivatingSmoke;
    protected override bool ShowWithoutActivation => nonActivatingSmoke;
    internal void ShowForSmoke(Form owner)
    {
        nonActivatingSmoke = true; ShowInTaskbar = false; StartPosition = FormStartPosition.Manual; Location = new(-18000, -18000); Show(owner); Application.DoEvents();
    }
    internal void RunSmoke()
    {
        void Need(bool ok, string message) { if (!ok) throw new InvalidOperationException(message); }
        foreach (string type in new[] { "Palettes", "Tilesets", "Tilemaps", "Blocks", "Scenes" })
        {
            kind.SelectedItem = type; Need(entries.Items.Count > 0, "Missing browser resources: " + type);
            using var image = new Bitmap(Width, Height); DrawToBitmap(image, new(0, 0, Width, Height));
        }
        using (var image = new Bitmap(Width, Height)) { DrawToBitmap(image, new(0, 0, Width, Height)); image.Save(Path.Combine(Path.GetTempPath(), "xsharp-resource-browser.png")); }
        kind.SelectedItem = "Blocks"; NewComposition(false);
        PaintComposition(1, 1, MouseButtons.Left); Need(Selected!.Composition!.Cells[0] == (int)brush.Value, "Composition painting failed.");
        resourceName.Text = "Smoke block"; Need(Selected.Composition.Name == "Smoke block", "Composition rename failed.");
        typeof(Button).GetMethod("OnClick",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.Invoke(place,[EventArgs.Empty]); Need(Placement?.Width == 2, "Composition brush was not produced.");
        kind.SelectedItem = "Palettes"; int banks = entries.Items.Count; NewComposition(true); Need(entries.Items.Count == banks + 1, "Palette duplication failed.");
        ResourceEditorForm.RunSmoke(Assets, tilemap);
        kind.SelectedItem = "Tilemaps";
        NewComposition(true);
        int map = entries.SelectedIndex;
        Need(map > 0 && brush.Maximum == map, "A cloned map was not available as a composition brush.");
        using (var editor = new ResourceEditorForm(Assets, tilemap, map))
            AcceptResource(editor);
        Need(entries.SelectedIndex == map, "Applying a resource edit lost the browser selection.");
        kind.SelectedItem = "Scenes";
        NewComposition(false);
        brush.Value = map;
        PaintComposition(16, 32, MouseButtons.Left);
        brush.Value = 0;
        PaintComposition(16, 32, MouseButtons.Middle);
        Need(brush.Value == map && Selected!.Composition!.Cells[33] == map, "Scene sampling overwrote a painted cell.");
    }
}
