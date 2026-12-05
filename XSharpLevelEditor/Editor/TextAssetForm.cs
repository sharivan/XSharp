namespace XSharp.Editor;

internal partial class TextAssetForm : Form
{
    private readonly Action<string>? validate;
    public string SourceText => source.Text;
    public TextAssetForm()
    {
        InitializeComponent();
        if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime) InitializeBindings();
    }
    public TextAssetForm(string title, string text, Action<string>? validate = null)
        : this() { Text = title; source.Text = text; this.validate = validate; }
    private void ApplyClick(object? sender, EventArgs e)
    {
        try
        {
            validate?.Invoke(source.Text);
            DialogResult = DialogResult.OK;
        }
        catch (Exception error) { MessageBox.Show(this, error.Message, "Invalid source", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }
}
