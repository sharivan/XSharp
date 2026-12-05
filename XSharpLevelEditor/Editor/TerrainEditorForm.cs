using XSharp.LevelEditing;

namespace XSharp.Editor;

internal partial class TerrainEditorForm : Form
{
    private readonly MapImages images;
    private readonly int selected;
    internal TerrainSet Result
    {
        get;
    }
    public TerrainEditorForm()
    {
        InitializeComponent();
        if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime) InitializeBindings();
    }
    internal TerrainEditorForm(TerrainSet terrain, MapImages images, int selected)
    {
        Result = LevelProject.Clone(terrain);
        this.images = images;
        this.selected = selected;
        InitializeComponent();
        if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime) InitializeBindings();
        terrainName.Text = Result.Name;
        for (int mask = 0; mask < 16; mask++)
        {
            string neighbors = mask == 0 ? "Isolated" : string.Join(" ", new[] { (1, "N"), (2, "E"), (4, "S"), (8, "W") }.Where(p => (mask & p.Item1) != 0).Select(p => p.Item2));
            int map = Result.Tiles.GetValueOrDefault(mask, Result.Tiles.GetValueOrDefault(15));
            patterns.Rows.Add($"{mask:D2}: {neighbors}", map, images.Get(terrain.Tilemap, map));
        }
    }
    private void SetPattern(int row, int map)
    {
        if (map < 0 || map >= images.Preview(Result.Tilemap).Count)
            throw new InvalidDataException("Map ID is outside this tilemap.");
        Result.Tiles[row] = map;
        patterns.Rows[row].Cells[1].Value = map;
        patterns.Rows[row].Cells[2].Value = images.Get(Result.Tilemap, map);
    }
    private void PatternEdited(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != 1)
            return;
        try
        {
            SetPattern(e.RowIndex, Convert.ToInt32(patterns.Rows[e.RowIndex].Cells[1].Value));
        }
        catch (Exception error) { MessageBox.Show(this, error.Message); patterns.Rows[e.RowIndex].Cells[1].Value = Result.Tiles.GetValueOrDefault(e.RowIndex, Result.Tiles.GetValueOrDefault(15)); }
    }
    private void PatternClicked(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && e.ColumnIndex == 3 && selected >= 0)
            SetPattern(e.RowIndex, selected);
    }
    private void AcceptClick(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(terrainName.Text))
        {
            MessageBox.Show(this, "A terrain name is required.");
            return;
        }
        Result.Name = terrainName.Text.Trim();
        DialogResult = DialogResult.OK;
    }
}
