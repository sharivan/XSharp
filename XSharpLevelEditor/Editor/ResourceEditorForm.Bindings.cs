namespace XSharp.Editor;

partial class ResourceEditorForm
{
    private void InitializeBindings()
    {
        mapView.PixelSize = 16; mapView.GridSize = 16; tileView.PixelSize = 32; tileView.GridSize = 8; paletteView.GridSize = 4; paletteView.PixelSize = 32;
        mapId.ValueChanged += (_, _) => LoadMap();
        quadrant.SelectedIndexChanged += (_, _) => LoadCell();
        tileId.ValueChanged += (_, _) => ApplyCell();
        bank.ValueChanged += (_, _) => ApplyCell();
        collision.ValueChanged += (_, _) => { if (!updating) { preview.Maps[(int)mapId.Value]!["collision"] = (int)collision.Value; RefreshViews(); } };
        mirrored.CheckedChanged += (_, _) => ApplyCell();
        flipped.CheckedChanged += (_, _) => ApplyCell();
        priority.CheckedChanged += (_, _) => ApplyCell();
        addMap.Click += (_, _) => CloneMap();
        addTile.Click += (_, _) => AddTile();
    }
}
