namespace XSharp.ConsoleUI;

partial class DeveloperConsoleForm
{
    private System.ComponentModel.IContainer components;
    private RichTextBox output;
    private TextBox command;
    private Button submit;
    private Button dock;
    private ListBox suggestions;
    private Panel bottom;
    protected override void Dispose(bool disposing)
    {
        if (disposing) { DetachConsole(); components?.Dispose(); }
        base.Dispose(disposing);
    }
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        AutoScaleMode = AutoScaleMode.Dpi; ClientSize = new Size(644, 370); MinimumSize = new Size(380, 220);
        output = new RichTextBox(); command = new TextBox(); submit = new Button(); dock = new Button(); suggestions = new ListBox(); bottom = new Panel();
        SuspendLayout(); bottom.SuspendLayout();
        bottom.Size = new Size(644, 42);
        output.BackColor = Color.FromArgb(27, 29, 32); output.ForeColor = Color.Gainsboro;
        output.BorderStyle = BorderStyle.FixedSingle; output.Dock = DockStyle.Fill;
        output.Font = new Font("Consolas", 10F); output.ReadOnly = true; output.DetectUrls = false;
        output.HideSelection = false; output.WordWrap = false; output.ScrollBars = RichTextBoxScrollBars.Both;
        command.BackColor = Color.FromArgb(42, 45, 49); command.ForeColor = Color.WhiteSmoke;
        command.Font = new Font("Consolas", 10F); command.BorderStyle = BorderStyle.FixedSingle;
        command.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        command.Location = new Point(8, 8); command.Size = new Size(476, 25); command.MaxLength = 16384;
        command.KeyDown += CommandKeyDown; command.TextChanged += CommandTextChanged;
        submit.Text = "Submit"; submit.Location = new Point(492, 6); submit.Size = new Size(68, 28);
        submit.Anchor = AnchorStyles.Top | AnchorStyles.Right; submit.Click += SubmitClick;
        dock.Text = "Undock"; dock.Location = new Point(566, 6); dock.Size = new Size(70, 28);
        dock.Anchor = AnchorStyles.Top | AnchorStyles.Right; dock.Click += DockClick;
        bottom.Dock = DockStyle.Bottom; bottom.Height = 42; bottom.BackColor = Color.FromArgb(35, 38, 42);
        bottom.Controls.Add(command); bottom.Controls.Add(submit); bottom.Controls.Add(dock);
        suggestions.BackColor = Color.FromArgb(42, 45, 49); suggestions.ForeColor = Color.Gainsboro;
        suggestions.Font = command.Font; suggestions.Dock = DockStyle.Bottom; suggestions.Height = 100;
        suggestions.Visible = false; suggestions.DoubleClick += SuggestionDoubleClick;
        BackColor = Color.FromArgb(27, 29, 32); ForeColor = Color.Gainsboro;
        Controls.Add(output); Controls.Add(suggestions); Controls.Add(bottom);
        FormBorderStyle = FormBorderStyle.SizableToolWindow; ShowInTaskbar = false;
        KeyPreview = true; Text = "Console"; Name = "DeveloperConsoleForm";
        FormClosing += ConsoleFormClosing; KeyDown += ConsoleKeyDown; Activated += ConsoleActivated; Deactivate += ConsoleDeactivated;
        bottom.ResumeLayout(false); bottom.PerformLayout(); ResumeLayout(false);
    }
}
