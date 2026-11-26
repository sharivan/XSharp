#nullable enable annotations
namespace XSharp.Editor;

partial class TerrainEditorForm
{
    private System.ComponentModel.IContainer? components;
    private TextBox terrainName = null!;
    private DataGridView patterns = null!;
    private Button accept = null!, cancel = null!;
    protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container(); terrainName = new TextBox(); patterns = new DataGridView(); accept = new Button(); cancel = new Button();
        SuspendLayout(); ClientSize = new Size(560, 710); MinimumSize = new Size(500, 400); StartPosition = FormStartPosition.CenterParent; Text = "Four-edge terrain patterns";
        terrainName.Dock = DockStyle.Top; patterns.Dock = DockStyle.Fill; patterns.AllowUserToAddRows = false; patterns.AllowUserToDeleteRows = false; patterns.RowHeadersVisible = false; patterns.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        patterns.Columns.Add(new DataGridViewTextBoxColumn { Name = "Mask", HeaderText = "Neighbors", ReadOnly = true }); patterns.Columns.Add(new DataGridViewTextBoxColumn { Name = "Map", HeaderText = "Map ID" });
        patterns.Columns.Add(new DataGridViewImageColumn { Name = "Preview", HeaderText = "Preview", ImageLayout = DataGridViewImageCellLayout.Zoom, ReadOnly = true }); patterns.Columns.Add(new DataGridViewButtonColumn { Name = "Use", HeaderText = "", Text = "Use selected tile", UseColumnTextForButtonValue = true }); patterns.RowTemplate.Height = 34;
        patterns.CellEndEdit += PatternEdited; patterns.CellContentClick += PatternClicked; patterns.DataError += (_, e) => { e.ThrowException = false; };
        var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 36, FlowDirection = FlowDirection.RightToLeft }; accept.Text = "Apply"; cancel.Text = "Cancel"; cancel.DialogResult = DialogResult.Cancel; accept.Click += AcceptClick; bottom.Controls.AddRange([cancel, accept]);
        Controls.Add(patterns); Controls.Add(terrainName); Controls.Add(bottom); CancelButton = cancel; ResumeLayout(true);
    }
}
