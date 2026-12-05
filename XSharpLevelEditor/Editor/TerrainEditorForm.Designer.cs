#nullable disable
namespace XSharp.Editor
{
    partial class TerrainEditorForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null) components.Dispose();
            }
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.terrainName = new System.Windows.Forms.TextBox();
            this.patterns = new System.Windows.Forms.DataGridView();
            this.accept = new System.Windows.Forms.Button();
            this.cancel = new System.Windows.Forms.Button();
            this.bottom = new System.Windows.Forms.FlowLayoutPanel();
            this.maskColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mapColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.previewColumn = new System.Windows.Forms.DataGridViewImageColumn();
            this.useColumn = new System.Windows.Forms.DataGridViewButtonColumn();
            this.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.patterns).BeginInit();
            this.bottom.SuspendLayout();
            this.terrainName.Dock = System.Windows.Forms.DockStyle.Top;
            this.patterns.Dock = System.Windows.Forms.DockStyle.Fill;
            this.patterns.AllowUserToAddRows = false;
            this.patterns.AllowUserToDeleteRows = false;
            this.patterns.RowHeadersVisible = false;
            this.patterns.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.maskColumn.HeaderText = "Neighbors";
            this.mapColumn.HeaderText = "Map ID";
            this.previewColumn.HeaderText = "Preview";
            this.useColumn.HeaderText = "";
            this.maskColumn.Name = "Mask";
            this.mapColumn.Name = "Map";
            this.previewColumn.Name = "Preview";
            this.useColumn.Name = "Use";
            this.maskColumn.ReadOnly = true;
            this.previewColumn.ReadOnly = true;
            this.previewColumn.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.useColumn.Text = "Use selected tile";
            this.useColumn.UseColumnTextForButtonValue = true;
            this.patterns.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.maskColumn, this.mapColumn, this.previewColumn, this.useColumn });
            this.patterns.RowTemplate.Height = 34;
            this.bottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bottom.Size = new System.Drawing.Size(560, 36);
            this.bottom.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.accept.Text = "Apply";
            this.cancel.Text = "Cancel";
            this.cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.bottom.Controls.AddRange(new System.Windows.Forms.Control[] { this.cancel, this.accept });
            this.Controls.Add(this.patterns);
            this.Controls.Add(this.terrainName);
            this.Controls.Add(this.bottom);
            this.CancelButton = this.cancel;
            this.ClientSize = new System.Drawing.Size(560, 710);
            this.MinimumSize = new System.Drawing.Size(500, 400);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Four-edge terrain patterns";
            ((System.ComponentModel.ISupportInitialize)this.patterns).EndInit();
            this.bottom.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        private System.Windows.Forms.TextBox terrainName;
        private System.Windows.Forms.DataGridView patterns;
        private System.Windows.Forms.Button accept;
        private System.Windows.Forms.Button cancel;
        private System.Windows.Forms.FlowLayoutPanel bottom;
        private System.Windows.Forms.DataGridViewTextBoxColumn maskColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn mapColumn;
        private System.Windows.Forms.DataGridViewImageColumn previewColumn;
        private System.Windows.Forms.DataGridViewButtonColumn useColumn;
    }
}
