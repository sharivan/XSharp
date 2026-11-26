#nullable enable annotations
namespace XSharp.Editor;

partial class MusicPickerForm
{
    private System.ComponentModel.IContainer? components;
    private TextBox root = null!, search = null!;
    private ComboBox kind = null!, folders = null!;
    private ListView tracks = null!;
    private Label details = null!, status = null!, position = null!;
    private Button refresh = null!, play = null!, stop = null!, accept = null!, cancel = null!;
    private CheckBox loopPreview = null!;
    private TrackBar volume = null!;
    private System.Windows.Forms.Timer timer = null!;
    protected override void Dispose(bool disposing) { if (disposing) { ReleasePreview(); components?.Dispose(); } base.Dispose(disposing); }
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container(); root = new TextBox(); search = new TextBox(); kind = new ComboBox(); folders = new ComboBox(); tracks = new ListView();
        details = new Label(); status = new Label(); position = new Label(); refresh = new Button(); play = new Button(); stop = new Button(); accept = new Button(); cancel = new Button(); loopPreview = new CheckBox(); volume = new TrackBar(); timer = new System.Windows.Forms.Timer(components);
        SuspendLayout(); Text = "Choose level music"; ClientSize = new Size(940, 610); MinimumSize = new Size(700, 460); StartPosition = FormStartPosition.CenterParent;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10), ColumnCount = 1, RowCount = 6 };
        foreach (var height in new[] { 32, 36, -1, 62, 52, 44 }) layout.RowStyles.Add(height < 0 ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.Absolute, height));
        root.ReadOnly = true; root.TabStop = false; root.Dock = DockStyle.Fill; root.AccessibleName = "Sound assets folder"; layout.Controls.Add(root, 0, 0);
        var filters = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4 }; filters.ColumnStyles.Add(new(SizeType.Percent, 45)); filters.ColumnStyles.Add(new(SizeType.Absolute, 115)); filters.ColumnStyles.Add(new(SizeType.Percent, 55)); filters.ColumnStyles.Add(new(SizeType.Absolute, 80));
        search.Dock = kind.Dock = folders.Dock = DockStyle.Fill; search.PlaceholderText = "Search name or path..."; search.AccessibleName = "Search audio assets"; kind.DropDownStyle = folders.DropDownStyle = ComboBoxStyle.DropDownList; kind.AccessibleName = "Audio category"; folders.AccessibleName = "Audio folder";
        search.TextChanged += (_, _) => FilterTracks(); kind.SelectedIndexChanged += (_, _) => FilterTracks(); folders.SelectedIndexChanged += (_, _) => FilterTracks(); refresh.Text = "Refresh"; refresh.Click += async (_, _) => await LoadLibrary();
        filters.Controls.Add(search, 0, 0); filters.Controls.Add(kind, 1, 0); filters.Controls.Add(folders, 2, 0); filters.Controls.Add(refresh, 3, 0); layout.Controls.Add(filters, 0, 1);
        tracks.Dock = DockStyle.Fill; tracks.View = View.Details; tracks.FullRowSelect = true; tracks.MultiSelect = false; tracks.HideSelection = false; tracks.AccessibleName = "Available audio assets";
        tracks.Columns.Add("Name", 240); tracks.Columns.Add("Folder", 375); tracks.Columns.Add("Format", 65); tracks.Columns.Add("Duration", 90); tracks.Columns.Add("Loop", 50);
        tracks.SelectedIndexChanged += SelectedChanged; tracks.DoubleClick += PreviewClick; layout.Controls.Add(tracks, 0, 2);
        details.Dock = DockStyle.Fill; details.AutoEllipsis = true; details.Padding = new Padding(0, 6, 0, 0); layout.Controls.Add(details, 0, 3);
        var previewBar = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false }; play.Text = "Preview"; play.Enabled = false; play.Click += PreviewClick; stop.Text = "Stop"; stop.Click += (_, _) => { StopPreview(); status.Text = "Preview stopped."; };
        loopPreview.Text = "Manifest loop"; loopPreview.Checked = true; loopPreview.AutoSize = true; loopPreview.CheckedChanged += (_, _) => StopPreview();
        volume.Minimum = 0; volume.Maximum = 100; volume.Value = 50; volume.TickFrequency = 25; volume.Width = 145; volume.AccessibleName = "Preview volume"; volume.ValueChanged += (_, _) => preview.Volume = volume.Value / 100f;
        position.AutoSize = true; position.Text = "Stopped"; previewBar.Controls.AddRange([play, stop, loopPreview, new Label { Text = "Volume", AutoSize = true, Padding = new Padding(8, 5, 0, 0) }, volume, position]); layout.Controls.Add(previewBar, 0, 4);
        var bottom = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3 }; bottom.ColumnStyles.Add(new(SizeType.Percent, 100)); bottom.ColumnStyles.Add(new(SizeType.Absolute, 115)); bottom.ColumnStyles.Add(new(SizeType.Absolute, 85));
        status.Dock = DockStyle.Fill; status.AutoEllipsis = true; accept.Text = "Use selected"; accept.Enabled = false; accept.Dock = DockStyle.Fill; accept.Click += AcceptClick; cancel.Text = "Cancel"; cancel.DialogResult = DialogResult.Cancel; cancel.Dock = DockStyle.Fill;
        bottom.Controls.Add(status, 0, 0); bottom.Controls.Add(accept, 1, 0); bottom.Controls.Add(cancel, 2, 0); layout.Controls.Add(bottom, 0, 5);
        timer.Interval = 150; timer.Tick += UpdatePosition; timer.Start(); Controls.Add(layout); CancelButton = cancel; AcceptButton = accept; ResumeLayout(false);
    }
}
