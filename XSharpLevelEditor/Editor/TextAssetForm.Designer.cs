#nullable disable
namespace XSharp.Editor
{
    partial class TextAssetForm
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
            this.source = new System.Windows.Forms.TextBox();
            this.accept = new System.Windows.Forms.Button();
            this.cancel = new System.Windows.Forms.Button();
            this.bottom = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            this.bottom.SuspendLayout();
            this.source.Multiline = true;
            this.source.AcceptsTab = true;
            this.source.AcceptsReturn = true;
            this.source.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.source.WordWrap = false;
            this.source.Font = new System.Drawing.Font("Consolas", 10F);
            this.source.Dock = System.Windows.Forms.DockStyle.Fill;
            this.accept.Text = "Apply";
            this.cancel.Text = "Cancel";
            this.accept.Dock = System.Windows.Forms.DockStyle.Right;
            this.accept.Size = new System.Drawing.Size(100, 36);
            this.cancel.Dock = System.Windows.Forms.DockStyle.Right;
            this.cancel.Size = new System.Drawing.Size(100, 36);
            this.cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.bottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bottom.Size = new System.Drawing.Size(760, 36);
            this.bottom.Controls.Add(this.accept);
            this.bottom.Controls.Add(this.cancel);
            this.Controls.Add(this.source);
            this.Controls.Add(this.bottom);
            this.CancelButton = this.cancel;
            this.ClientSize = new System.Drawing.Size(760, 560);
            this.MinimumSize = new System.Drawing.Size(460, 280);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Edit text asset";
            this.bottom.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        private System.Windows.Forms.TextBox source;
        private System.Windows.Forms.Button accept;
        private System.Windows.Forms.Button cancel;
        private System.Windows.Forms.Panel bottom;
    }
}
