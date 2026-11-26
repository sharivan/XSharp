#nullable enable annotations
namespace XSharp.Editor;

partial class TextAssetForm
{
    private System.ComponentModel.IContainer? components;
    private TextBox source = null!;
    private Button accept = null!;
    private Button cancel = null!;
    protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container(); source = new TextBox(); accept = new Button(); cancel = new Button();
        SuspendLayout(); source.Multiline = true; source.AcceptsTab = true; source.AcceptsReturn = true; source.ScrollBars = ScrollBars.Both; source.WordWrap = false; source.Dock = DockStyle.Fill; source.Font = new Font("Consolas", 10);
        accept.Text = "Apply"; accept.Dock = DockStyle.Right; accept.Width = 100; accept.Click += ApplyClick;
        cancel.Text = "Cancel"; cancel.DialogResult = DialogResult.Cancel; cancel.Dock = DockStyle.Right; cancel.Width = 100;
        var bottom = new Panel { Dock = DockStyle.Bottom, Height = 36 }; bottom.Controls.Add(accept); bottom.Controls.Add(cancel);
        Controls.Add(source); Controls.Add(bottom); ClientSize = new Size(760, 560); MinimumSize = new Size(460, 280); StartPosition = FormStartPosition.CenterParent; CancelButton = cancel;
        ResumeLayout(false);
    }
}
