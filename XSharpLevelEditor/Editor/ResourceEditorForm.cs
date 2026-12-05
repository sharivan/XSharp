using System.Globalization;
using System.Text.Json.Nodes;
using XSharp.LevelEditing;

namespace XSharp.Editor;

internal partial class ResourceEditorForm : Form
{
    private readonly Dictionary<string, byte[]> assets;
    private readonly string tilemap;
    private TilemapPreview preview = null!;
    private bool updating;
    private int color = 1;
    private JsonNode Cell => preview.Maps[(int) mapId.Value]!["cells"]![quadrant.SelectedIndex / 2]![quadrant.SelectedIndex % 2]!;
    internal Dictionary<string, byte[]> Result
    {
        get
        {
            var map = ProjectStorage.ReadJsonAsset(assets[preview.Entry]);
            map["maps"] = preview.Maps.DeepClone();
            return new()
            {
                [preview.Entry] = Bytes(map),
                [preview.TilesetEntry] = Bytes(preview.Tileset),
                [preview.PaletteEntry] = Bytes(preview.Palette)
            };
        }
    }
    private static byte[] Bytes(JsonNode value)
    {
        return System.Text.Encoding.UTF8.GetBytes(value.ToJsonString(LevelProject.JsonOptions));
    }

    public ResourceEditorForm()
    {
        updating = true;
        InitializeComponent();
        if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime) InitializeBindings();
    }
    internal ResourceEditorForm(Dictionary<string, byte[]> source, string name, int selected)
    {
        assets = new(source);
        tilemap = name;
        preview = new(assets, name);
        InitializeComponent();
        if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime) InitializeBindings();
        updating = true;
        mapId.Maximum = preview.Count - 1;
        mapId.Value = System.Math.Clamp(selected, 0, preview.Count - 1);
        tileId.Maximum = preview.Tileset["tiles"]!.AsArray().Count - 1;
        bank.Maximum = (preview.Palette["colors"]!.AsArray().Count - 1) / 16;
        quadrant.SelectedIndex = 0;
        updating = false;
        mapView.Pixels = () => preview.Pixels((int) mapId.Value);
        mapView.EditPixel = (x, y, _) => quadrant.SelectedIndex = (y / 8) * 2 + x / 8;
        tileView.Pixels = () => { var pixels = new uint[64]; var data = preview.Tileset["tiles"]![(int) tileId.Value]!["data"]!; var palette = PalettePixels(); for (int y = 0; y < 8; y++) for (int x = 0; x < 8; x++) pixels[y * 8 + x] = palette[data[y]![x]!.GetValue<int>()]; return pixels; };
        tileView.EditPixel = (x, y, button) => { preview.Tileset["tiles"]![(int) tileId.Value]!["data"]![y]![x] = button == MouseButtons.Right ? 0 : color; RefreshViews(); };
        paletteView.Pixels = PalettePixels;
        paletteView.EditPixel = PickColor;
        LoadMap();
    }
    internal void SelectResource(string kind, int id)
    {
        updating = true;
        if (kind == "Tilesets") tileId.Value = System.Math.Clamp(id, 0, tileId.Maximum);
        if (kind == "Palettes") bank.Value = System.Math.Clamp(id, 0, bank.Maximum);
        updating = false;
        RefreshViews();
    }
    private uint[] PalettePixels()
    {
        var colors = preview.Palette["colors"]!.AsArray();
        var pixels = new uint[16];
        for (int i = 1; i < 16; i++)
        {
            int index = (int) bank.Value * 16 + i;
            if (index >= colors.Count)
                break;
            uint value = uint.Parse(colors[index]!.ToString().TrimStart('#'), NumberStyles.HexNumber);
            pixels[i] = (value & 0xFF00FF00) | ((value & 255) << 16) | ((value >> 16) & 255);
        }
        return pixels;
    }
    private void PickColor(int x, int y, MouseButtons button)
    {
        color = y * 4 + x;
        Text = $"Tile resources - color {color}";
        if (button != MouseButtons.Right || color == 0)
            return;
        using var dialog = new ColorDialog { Color = Color.FromArgb(unchecked((int) PalettePixels()[color])), FullOpen = true };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;
        uint argb = unchecked((uint) dialog.Color.ToArgb());
        uint packed = (argb & 0xFF00FF00) | ((argb & 255) << 16) | ((argb >> 16) & 255);
        preview.Palette["colors"]![(int) bank.Value * 16 + color] = "#" + packed.ToString("X8");
        RefreshViews();
    }
    private void LoadMap()
    {
        if (updating || preview == null)
            return;
        updating = true;
        collision.Value = preview.Collision((int) mapId.Value);
        updating = false;
        LoadCell();
    }
    private void LoadCell()
    {
        if (updating || quadrant.SelectedIndex < 0)
            return;
        updating = true;
        tileId.Value = Cell["tile"]!.GetValue<int>();
        bank.Value = Cell["palette"]!.GetValue<int>();
        mirrored.Checked = Cell["mirrored"]?.GetValue<bool>() ?? false;
        flipped.Checked = Cell["flipped"]?.GetValue<bool>() ?? false;
        priority.Checked = Cell["upLayer"]?.GetValue<bool>() ?? false;
        updating = false;
        RefreshViews();
    }
    private void ApplyCell()
    {
        if (updating || quadrant.SelectedIndex < 0)
            return;
        Cell["tile"] = (int) tileId.Value;
        Cell["palette"] = (int) bank.Value;
        Cell["mirrored"] = mirrored.Checked;
        Cell["flipped"] = flipped.Checked;
        Cell["upLayer"] = priority.Checked;
        RefreshViews();
    }
    private void RefreshViews()
    {
        mapView.Invalidate();
        tileView.Invalidate();
        paletteView.Invalidate();
    }
    private void CloneMap()
    {
        if (preview.Count >= 1024)
        {
            MessageBox.Show(this, "The engine supports at most 1024 maps per tilemap.");
            return;
        }
        var clone = preview.Maps[(int) mapId.Value]!.DeepClone();
        clone["id"] = preview.Count;
        preview.Maps.Add(clone);
        mapId.Maximum = preview.Count - 1;
        mapId.Value = preview.Count - 1;
    }
    private void AddTile()
    {
        var tiles = preview.Tileset["tiles"]!.AsArray();
        if (tiles.Count >= 1024)
        {
            MessageBox.Show(this, "The engine supports at most 1024 indexed tiles.");
            return;
        }
        var data = new JsonArray();
        for (int y = 0; y < 8; y++)
            data.Add(new JsonArray(Enumerable.Range(0, 8).Select(_ => JsonValue.Create(0)).ToArray()));
        tiles.Add(new JsonObject { ["id"] = tiles.Count, ["data"] = data });
        tileId.Maximum = tiles.Count - 1;
        tileId.Value = tiles.Count - 1;
    }
}
