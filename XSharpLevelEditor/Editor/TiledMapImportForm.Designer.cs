#nullable disable

namespace XSharp.Editor;

partial class TiledMapImportForm
{
    private System.ComponentModel.IContainer components;
    private TableLayoutPanel body;
    private Label instructions;
    private Label mapLabel;
    private TextBox source;
    private Button browseMap;
    private Label projectLabel;
    private TextBox destination;
    private Button browseProject;
    private Label gameLabel;
    private ComboBox game;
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
        instructions = new Label();
        mapLabel = new Label();
        source = new TextBox();
        browseMap = new Button();
        projectLabel = new Label();
        destination = new TextBox();
        browseProject = new Button();
        gameLabel = new Label();
        game = new ComboBox();
        status = new Label();
        commands = new FlowLayoutPanel();
        accept = new Button();
        cancel = new Button();
        body.SuspendLayout();
        commands.SuspendLayout();
        SuspendLayout();
        //
        // body
        //
        body.ColumnCount = 3;
        body.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        body.RowCount = 6;
        body.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        body.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        body.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        body.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        body.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        body.Controls.Add(instructions, 0, 0);
        body.Controls.Add(mapLabel, 0, 1);
        body.Controls.Add(source, 1, 1);
        body.Controls.Add(browseMap, 2, 1);
        body.Controls.Add(projectLabel, 0, 2);
        body.Controls.Add(destination, 1, 2);
        body.Controls.Add(browseProject, 2, 2);
        body.Controls.Add(gameLabel, 0, 3);
        body.Controls.Add(game, 1, 3);
        body.Controls.Add(status, 0, 4);
        body.Controls.Add(commands, 0, 5);
        body.SetColumnSpan(instructions, 3);
        body.SetColumnSpan(status, 3);
        body.SetColumnSpan(commands, 3);
        body.Dock = DockStyle.Fill;
        body.Name = "body";
        body.Padding = new Padding(12);
        body.TabIndex = 0;
        //
        // Map and destination
        //
        instructions.AutoSize = true;
        instructions.Dock = DockStyle.Fill;
        instructions.Margin = new Padding(3, 3, 3, 12);
        instructions.Name = "instructions";
        instructions.TabIndex = 0;
        instructions.Text = "Choose an orthogonal Tiled map (.tmj, .json or .tmx). Keep PNG tilesheets in the map folder or its subfolders.";
        mapLabel.Anchor = AnchorStyles.Left;
        mapLabel.AutoSize = true;
        mapLabel.Name = "mapLabel";
        mapLabel.TabIndex = 1;
        mapLabel.Text = "&Map file";
        source.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        source.Name = "source";
        source.TabIndex = 2;
        browseMap.AccessibleName = "Browse for a Tiled map";
        browseMap.Name = "browseMap";
        browseMap.Size = new Size(92, 28);
        browseMap.TabIndex = 3;
        browseMap.Text = "Browse...";
        browseMap.UseVisualStyleBackColor = true;
        projectLabel.Anchor = AnchorStyles.Left;
        projectLabel.AutoSize = true;
        projectLabel.Name = "projectLabel";
        projectLabel.TabIndex = 4;
        projectLabel.Text = "&New project";
        destination.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        destination.Name = "destination";
        destination.TabIndex = 5;
        browseProject.AccessibleName = "Choose a new project path";
        browseProject.Name = "browseProject";
        browseProject.Size = new Size(92, 28);
        browseProject.TabIndex = 6;
        browseProject.Text = "Browse...";
        browseProject.UseVisualStyleBackColor = true;
        //
        // Game and status
        //
        gameLabel.Anchor = AnchorStyles.Left;
        gameLabel.AutoSize = true;
        gameLabel.Name = "gameLabel";
        gameLabel.TabIndex = 7;
        gameLabel.Text = "Target &game";
        game.Anchor = AnchorStyles.Left;
        game.DropDownStyle = ComboBoxStyle.DropDownList;
        game.Items.AddRange(new object[] { "X1", "X2", "X3" });
        game.Name = "game";
        game.Size = new Size(110, 23);
        game.TabIndex = 8;
        status.AutoEllipsis = true;
        status.Dock = DockStyle.Fill;
        status.Margin = new Padding(3, 12, 3, 3);
        status.Name = "status";
        status.TabIndex = 9;
        status.UseMnemonic = false;
        //
        // Commands
        //
        commands.AutoSize = true;
        commands.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        commands.Controls.Add(cancel);
        commands.Controls.Add(accept);
        commands.Dock = DockStyle.Fill;
        commands.FlowDirection = FlowDirection.RightToLeft;
        commands.Margin = new Padding(0);
        commands.Name = "commands";
        commands.TabIndex = 10;
        commands.WrapContents = false;
        accept.Name = "accept";
        accept.Size = new Size(100, 30);
        accept.TabIndex = 0;
        accept.Text = "&Import";
        accept.UseVisualStyleBackColor = true;
        cancel.DialogResult = DialogResult.Cancel;
        cancel.Name = "cancel";
        cancel.Size = new Size(92, 30);
        cancel.TabIndex = 1;
        cancel.Text = "Cancel";
        cancel.UseVisualStyleBackColor = true;
        //
        // TiledMapImportForm
        //
        AcceptButton = accept;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = cancel;
        ClientSize = new Size(666, 256);
        Controls.Add(body);
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(574, 296);
        Name = "TiledMapImportForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Import Tiled map";
        commands.ResumeLayout(false);
        body.ResumeLayout(false);
        body.PerformLayout();
        ResumeLayout(false);
    }
}
