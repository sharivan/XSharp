#nullable disable

namespace XSharp.Editor;

partial class RenameEntityForm
{
    private System.ComponentModel.IContainer components;
    private TableLayoutPanel body;
    private Label currentLabel;
    private TextBox oldName;
    private Label newLabel;
    private TextBox newName;
    private Label summary;
    private DataGridView references;
    private DataGridViewTextBoxColumn sourceColumn;
    private DataGridViewTextBoxColumn kindColumn;
    private DataGridViewTextBoxColumn memberColumn;
    private DataGridViewTextBoxColumn valueColumn;
    private Label details;
    private Label status;
    private FlowLayoutPanel commands;
    private Button accept;
    private Button cancel;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        body = new TableLayoutPanel();
        currentLabel = new Label();
        oldName = new TextBox();
        newLabel = new Label();
        newName = new TextBox();
        summary = new Label();
        references = new DataGridView();
        sourceColumn = new DataGridViewTextBoxColumn();
        kindColumn = new DataGridViewTextBoxColumn();
        memberColumn = new DataGridViewTextBoxColumn();
        valueColumn = new DataGridViewTextBoxColumn();
        details = new Label();
        status = new Label();
        commands = new FlowLayoutPanel();
        accept = new Button();
        cancel = new Button();
        body.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)references).BeginInit();
        commands.SuspendLayout();
        SuspendLayout();
        //
        // body
        //
        body.ColumnCount = 2;
        body.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        body.RowCount = 7;
        body.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        body.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        body.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        body.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        body.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        body.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        body.Controls.Add(currentLabel, 0, 0);
        body.Controls.Add(oldName, 1, 0);
        body.Controls.Add(newLabel, 0, 1);
        body.Controls.Add(newName, 1, 1);
        body.Controls.Add(summary, 0, 2);
        body.Controls.Add(references, 0, 3);
        body.Controls.Add(details, 0, 4);
        body.Controls.Add(status, 0, 5);
        body.Controls.Add(commands, 0, 6);
        body.SetColumnSpan(summary, 2);
        body.SetColumnSpan(references, 2);
        body.SetColumnSpan(details, 2);
        body.SetColumnSpan(status, 2);
        body.SetColumnSpan(commands, 2);
        body.Dock = DockStyle.Fill;
        body.Name = "body";
        body.Padding = new Padding(12);
        body.TabIndex = 0;
        //
        // Target names
        //
        currentLabel.Anchor = AnchorStyles.Left;
        currentLabel.AutoSize = true;
        currentLabel.Name = "currentLabel";
        currentLabel.TabIndex = 0;
        currentLabel.Text = "Current target name";
        oldName.AccessibleName = "Current target name";
        oldName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        oldName.Name = "oldName";
        oldName.ReadOnly = true;
        oldName.TabIndex = 1;
        oldName.TabStop = false;
        newLabel.Anchor = AnchorStyles.Left;
        newLabel.AutoSize = true;
        newLabel.Name = "newLabel";
        newLabel.TabIndex = 2;
        newLabel.Text = "&New target name";
        newName.AccessibleName = "New target name";
        newName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        newName.Name = "newName";
        newName.TabIndex = 3;
        //
        // Reference preview
        //
        summary.AutoSize = true;
        summary.Dock = DockStyle.Fill;
        summary.Margin = new Padding(3, 12, 3, 5);
        summary.Name = "summary";
        summary.TabIndex = 4;
        summary.Text = "Exact references";
        summary.UseMnemonic = false;
        references.AccessibleName = "Exact references to update";
        references.AllowUserToAddRows = false;
        references.AllowUserToDeleteRows = false;
        references.AllowUserToResizeRows = false;
        references.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        references.BackgroundColor = SystemColors.Window;
        references.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        references.Columns.AddRange(new DataGridViewColumn[] { sourceColumn, kindColumn, memberColumn, valueColumn });
        references.Dock = DockStyle.Fill;
        references.MultiSelect = false;
        references.Name = "references";
        references.ReadOnly = true;
        references.RowHeadersVisible = false;
        references.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        references.TabIndex = 5;
        references.VirtualMode = true;
        sourceColumn.FillWeight = 30F;
        sourceColumn.HeaderText = "Placement";
        sourceColumn.Name = "sourceColumn";
        sourceColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        kindColumn.FillWeight = 21F;
        kindColumn.HeaderText = "Reference";
        kindColumn.Name = "kindColumn";
        kindColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        memberColumn.FillWeight = 28F;
        memberColumn.HeaderText = "Property or connection";
        memberColumn.Name = "memberColumn";
        memberColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        valueColumn.FillWeight = 21F;
        valueColumn.HeaderText = "Current value";
        valueColumn.Name = "valueColumn";
        valueColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // Guidance and validation
        //
        details.AutoSize = true;
        details.Dock = DockStyle.Fill;
        details.Margin = new Padding(3, 7, 3, 4);
        details.Name = "details";
        details.TabIndex = 6;
        details.UseMnemonic = false;
        status.AutoSize = true;
        status.Dock = DockStyle.Fill;
        status.Margin = new Padding(3, 5, 3, 9);
        status.Name = "status";
        status.TabIndex = 7;
        status.UseMnemonic = false;
        //
        // commands
        //
        commands.AutoSize = true;
        commands.Controls.Add(cancel);
        commands.Controls.Add(accept);
        commands.Dock = DockStyle.Fill;
        commands.FlowDirection = FlowDirection.RightToLeft;
        commands.Margin = new Padding(0);
        commands.Name = "commands";
        commands.TabIndex = 8;
        commands.WrapContents = false;
        accept.AutoSize = true;
        accept.DialogResult = DialogResult.OK;
        accept.Enabled = false;
        accept.MinimumSize = new Size(180, 30);
        accept.Name = "accept";
        accept.TabIndex = 0;
        accept.Text = "&Rename and update references";
        accept.UseVisualStyleBackColor = true;
        cancel.AutoSize = true;
        cancel.DialogResult = DialogResult.Cancel;
        cancel.MinimumSize = new Size(90, 30);
        cancel.Name = "cancel";
        cancel.TabIndex = 1;
        cancel.Text = "Cancel";
        cancel.UseVisualStyleBackColor = true;
        //
        // RenameEntityForm
        //
        AcceptButton = accept;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = cancel;
        ClientSize = new Size(720, 425);
        Controls.Add(body);
        MinimizeBox = false;
        MinimumSize = new Size(560, 360);
        Name = "RenameEntityForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Rename and update references";
        body.ResumeLayout(false);
        body.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)references).EndInit();
        commands.ResumeLayout(false);
        commands.PerformLayout();
        ResumeLayout(false);
    }
}
