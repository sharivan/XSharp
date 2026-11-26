#nullable enable annotations
namespace XSharp.Editor;

partial class ResourceEditorForm
{
    private System.ComponentModel.IContainer? components;
    private ResourceCanvas mapView = null!, tileView = null!, paletteView = null!;
    private NumericUpDown mapId = null!, tileId = null!, bank = null!, collision = null!;
    private ComboBox quadrant = null!;
    private CheckBox mirrored = null!, flipped = null!, priority = null!;
    private Button accept = null!, cancel = null!, addMap = null!, addTile = null!;
    protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container(); mapView = new ResourceCanvas(); tileView = new ResourceCanvas(); paletteView = new ResourceCanvas();
        mapId = new NumericUpDown(); tileId = new NumericUpDown(); bank = new NumericUpDown(); collision = new NumericUpDown(); quadrant = new ComboBox();
        mirrored = new CheckBox(); flipped = new CheckBox(); priority = new CheckBox(); accept = new Button(); cancel = new Button(); addMap = new Button(); addTile = new Button();
        SuspendLayout(); Text = "Tile resources"; ClientSize = new Size(710, 525); MinimumSize = new Size(726, 565); StartPosition = FormStartPosition.CenterParent;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 4, Padding = new Padding(12) };
        layout.ColumnStyles.Add(new(SizeType.Percent, 50)); layout.ColumnStyles.Add(new(SizeType.Percent, 50)); layout.RowStyles.Add(new(SizeType.Absolute, 36)); layout.RowStyles.Add(new(SizeType.Absolute, 268)); layout.RowStyles.Add(new(SizeType.Absolute, 146)); layout.RowStyles.Add(new(SizeType.Percent, 100));
        var maps = new FlowLayoutPanel { Dock = DockStyle.Fill }; maps.Controls.Add(new Label { Text = "16x16 map", Width = 85 }); mapId.Width = 70; maps.Controls.Add(mapId); addMap.Text = "Clone map"; addMap.AutoSize = true; maps.Controls.Add(addMap); layout.Controls.Add(maps, 0, 0);
        var tiles = new FlowLayoutPanel { Dock = DockStyle.Fill }; tiles.Controls.Add(new Label { Text = "8x8 tile", Width = 70 }); tileId.Width = 70; tiles.Controls.Add(tileId); addTile.Text = "New tile"; addTile.AutoSize = true; tiles.Controls.Add(addTile); layout.Controls.Add(tiles, 1, 0);
        mapView.PixelSize = 16; mapView.GridSize = 16; tileView.PixelSize = 32; tileView.GridSize = 8; mapView.Anchor = tileView.Anchor = AnchorStyles.Top | AnchorStyles.Left; layout.Controls.Add(mapView, 0, 1); layout.Controls.Add(tileView, 1, 1);
        var settings = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };
        quadrant.DropDownStyle = ComboBoxStyle.DropDownList; quadrant.Items.AddRange(["Top left", "Top right", "Bottom left", "Bottom right"]); quadrant.Width = 200;
        var values = new FlowLayoutPanel { Width = 320, Height = 32 }; values.Controls.Add(new Label { Text = "Bank", Width = 40 }); bank.Width = 55; bank.Maximum = 15; values.Controls.Add(bank); values.Controls.Add(new Label { Text = "Collision (hex)", Width = 100 }); collision.Width = 70; collision.Maximum = 255; collision.Hexadecimal = true; values.Controls.Add(collision);
        var flags = new FlowLayoutPanel { Width = 320, Height = 32 }; mirrored.Text = "Mirror"; flipped.Text = "Flip"; priority.Text = "Priority"; mirrored.Width = flipped.Width = priority.Width = 85; flags.Controls.AddRange([mirrored, flipped, priority]);
        settings.Controls.AddRange([quadrant, values, flags, new Label { Text = "Click map to choose a quadrant.\nPaint the 8x8 tile with the selected color.", AutoSize = true }]); layout.Controls.Add(settings, 0, 2);
        paletteView.GridSize = 4; paletteView.PixelSize = 32; paletteView.Width = paletteView.Height = 128; layout.Controls.Add(paletteView, 1, 2);
        var bottom = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft }; accept.Text = "Apply"; accept.DialogResult = DialogResult.OK; cancel.Text = "Cancel"; cancel.DialogResult = DialogResult.Cancel; bottom.Controls.AddRange([cancel, accept, new Label { Text = "Right-click a palette color to edit it.", AutoSize = true }]); layout.Controls.Add(bottom, 0, 3); layout.SetColumnSpan(bottom, 2);
        Controls.Add(layout); AcceptButton = accept; CancelButton = cancel;
        mapId.ValueChanged += (_, _) => LoadMap(); quadrant.SelectedIndexChanged += (_, _) => LoadCell(); tileId.ValueChanged += (_, _) => ApplyCell(); bank.ValueChanged += (_, _) => ApplyCell(); collision.ValueChanged += (_, _) => { if (!updating) { preview.Maps[(int)mapId.Value]!["collision"] = (int)collision.Value; RefreshViews(); } };
        mirrored.CheckedChanged += (_, _) => ApplyCell(); flipped.CheckedChanged += (_, _) => ApplyCell(); priority.CheckedChanged += (_, _) => ApplyCell();
        addMap.Click += (_, _) => CloneMap(); addTile.Click += (_, _) => AddTile(); ResumeLayout(true);
    }
}
