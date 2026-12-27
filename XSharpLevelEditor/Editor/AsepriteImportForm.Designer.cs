#nullable disable
namespace XSharp.Editor
{
    partial class AsepriteImportForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                previewSheet?.Dispose();
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            layout = new TableLayoutPanel();
            instructions = new Label();
            sourceLabel = new Label();
            sourcePath = new TextBox();
            browseSource = new Button();
            imageLabel = new Label();
            imagePath = new TextBox();
            browseImage = new Button();
            outputLabel = new Label();
            outputPath = new TextBox();
            browseOutput = new Button();
            attach = new CheckBox();
            placeSprite = new CheckBox();
            optionsPanel = new FlowLayoutPanel();
            customPivot = new CheckBox();
            xLabel = new Label();
            pivotX = new NumericUpDown();
            yLabel = new Label();
            pivotY = new NumericUpDown();
            columnsLabel = new Label();
            columns = new NumericUpDown();
            autoLabel = new Label();
            previewLayout = new TableLayoutPanel();
            previewBox = new PictureBox();
            tagControls = new TableLayoutPanel();
            tagLabel = new Label();
            tagList = new ComboBox();
            play = new Button();
            details = new TextBox();
            frameInfo = new Label();
            playback = new FlowLayoutPanel();
            previousFrame = new Button();
            nextFrame = new Button();
            showPivot = new CheckBox();
            footer = new TableLayoutPanel();
            status = new Label();
            preview = new Button();
            import = new Button();
            cancel = new Button();
            timer = new System.Windows.Forms.Timer(components);
            layout.SuspendLayout();
            optionsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pivotX).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pivotY).BeginInit();
            ((System.ComponentModel.ISupportInitialize)columns).BeginInit();
            previewLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)previewBox).BeginInit();
            tagControls.SuspendLayout();
            playback.SuspendLayout();
            footer.SuspendLayout();
            SuspendLayout();
            //
            // layout
            //
            layout.ColumnCount = 3;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            layout.Controls.Add(instructions, 0, 0);
            layout.Controls.Add(sourceLabel, 0, 1);
            layout.Controls.Add(sourcePath, 1, 1);
            layout.Controls.Add(browseSource, 2, 1);
            layout.Controls.Add(imageLabel, 0, 2);
            layout.Controls.Add(imagePath, 1, 2);
            layout.Controls.Add(browseImage, 2, 2);
            layout.Controls.Add(outputLabel, 0, 3);
            layout.Controls.Add(outputPath, 1, 3);
            layout.Controls.Add(browseOutput, 2, 3);
            layout.Controls.Add(attach, 1, 4);
            layout.Controls.Add(placeSprite, 2, 4);
            layout.Controls.Add(optionsPanel, 0, 5);
            layout.Controls.Add(previewLayout, 0, 6);
            layout.Controls.Add(footer, 0, 7);
            layout.Dock = DockStyle.Fill;
            layout.Name = "layout";
            layout.Padding = new Padding(12);
            layout.RowCount = 8;
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.TabIndex = 0;
            //
            // instructions
            //
            instructions.AutoSize = true;
            layout.SetColumnSpan(instructions, 3);
            instructions.Margin = new Padding(3, 3, 3, 10);
            instructions.Name = "instructions";
            instructions.Text = "Choose one Aseprite sprite or an exported JSON timeline. Leave the PNG override blank to use the original sheet.";
            //
            // source file
            //
            sourceLabel.Anchor = AnchorStyles.Left;
            sourceLabel.AutoSize = true;
            sourceLabel.Name = "sourceLabel";
            sourceLabel.TabIndex = 0;
            sourceLabel.Text = "&Source";
            sourcePath.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            sourcePath.Name = "sourcePath";
            sourcePath.PlaceholderText = "Drop or browse for an .ase, .aseprite or .json file";
            sourcePath.TabIndex = 1;
            browseSource.AutoSize = true;
            browseSource.Name = "browseSource";
            browseSource.Size = new Size(96, 28);
            browseSource.TabIndex = 2;
            browseSource.Text = "Browse...";
            browseSource.UseVisualStyleBackColor = true;
            //
            // image file
            //
            imageLabel.Anchor = AnchorStyles.Left;
            imageLabel.AutoSize = true;
            imageLabel.Name = "imageLabel";
            imageLabel.TabIndex = 3;
            imageLabel.Text = "&PNG override";
            imagePath.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            imagePath.Enabled = false;
            imagePath.Name = "imagePath";
            imagePath.PlaceholderText = "Use the PNG named in the JSON export";
            imagePath.TabIndex = 4;
            browseImage.AutoSize = true;
            browseImage.Enabled = false;
            browseImage.Name = "browseImage";
            browseImage.Size = new Size(96, 28);
            browseImage.TabIndex = 5;
            browseImage.Text = "Browse...";
            browseImage.UseVisualStyleBackColor = true;
            //
            // output file
            //
            outputLabel.Anchor = AnchorStyles.Left;
            outputLabel.AutoSize = true;
            outputLabel.Name = "outputLabel";
            outputLabel.TabIndex = 6;
            outputLabel.Text = "Save &as";
            outputPath.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            outputPath.Name = "outputPath";
            outputPath.PlaceholderText = "Choose a new .xanim name";
            outputPath.TabIndex = 7;
            browseOutput.AutoSize = true;
            browseOutput.Name = "browseOutput";
            browseOutput.Size = new Size(96, 28);
            browseOutput.TabIndex = 8;
            browseOutput.Text = "Browse...";
            browseOutput.UseVisualStyleBackColor = true;
            //
            // attach
            //
            attach.AutoEllipsis = true;
            attach.Dock = DockStyle.Fill;
            attach.Enabled = false;
            attach.Name = "attach";
            attach.TabIndex = 9;
            attach.Text = "Open a project first to add the new files as project assets";
            attach.UseMnemonic = false;
            attach.UseVisualStyleBackColor = true;
            //
            // placeSprite
            //
            placeSprite.AccessibleDescription = "Place a sprite at the center of the visible map using the preview tag, or the first tag if no preview is selected.";
            placeSprite.Anchor = AnchorStyles.Left;
            placeSprite.AutoSize = true;
            placeSprite.Enabled = false;
            placeSprite.Name = "placeSprite";
            placeSprite.TabIndex = 10;
            placeSprite.Text = "Place sp&rite";
            placeSprite.UseVisualStyleBackColor = true;
            //
            // optionsPanel
            //
            optionsPanel.AutoSize = true;
            layout.SetColumnSpan(optionsPanel, 3);
            optionsPanel.Controls.Add(customPivot);
            optionsPanel.Controls.Add(xLabel);
            optionsPanel.Controls.Add(pivotX);
            optionsPanel.Controls.Add(yLabel);
            optionsPanel.Controls.Add(pivotY);
            optionsPanel.Controls.Add(columnsLabel);
            optionsPanel.Controls.Add(columns);
            optionsPanel.Controls.Add(autoLabel);
            optionsPanel.Dock = DockStyle.Fill;
            optionsPanel.Margin = new Padding(0, 6, 0, 8);
            optionsPanel.Name = "optionsPanel";
            optionsPanel.TabIndex = 11;
            customPivot.Anchor = AnchorStyles.Left;
            customPivot.AutoSize = true;
            customPivot.Name = "customPivot";
            customPivot.TabIndex = 0;
            customPivot.Text = "Set pivot for all &frames";
            customPivot.UseVisualStyleBackColor = true;
            xLabel.Anchor = AnchorStyles.Left;
            xLabel.AutoSize = true;
            xLabel.Margin = new Padding(10, 3, 0, 3);
            xLabel.Name = "xLabel";
            xLabel.TabIndex = 1;
            xLabel.Text = "X";
            pivotX.Enabled = false;
            pivotX.Maximum = 32767;
            pivotX.Minimum = -32768;
            pivotX.Name = "pivotX";
            pivotX.Size = new Size(76, 23);
            pivotX.TabIndex = 2;
            yLabel.Anchor = AnchorStyles.Left;
            yLabel.AutoSize = true;
            yLabel.Margin = new Padding(10, 3, 0, 3);
            yLabel.Name = "yLabel";
            yLabel.TabIndex = 3;
            yLabel.Text = "Y";
            pivotY.Enabled = false;
            pivotY.Maximum = 32767;
            pivotY.Minimum = -32768;
            pivotY.Name = "pivotY";
            pivotY.Size = new Size(76, 23);
            pivotY.TabIndex = 4;
            columnsLabel.Anchor = AnchorStyles.Left;
            columnsLabel.AutoSize = true;
            columnsLabel.Margin = new Padding(20, 3, 0, 3);
            columnsLabel.Name = "columnsLabel";
            columnsLabel.TabIndex = 5;
            columnsLabel.Text = "&Columns";
            columns.Maximum = 65535;
            columns.Name = "columns";
            columns.Size = new Size(76, 23);
            columns.TabIndex = 6;
            autoLabel.Anchor = AnchorStyles.Left;
            autoLabel.AutoSize = true;
            autoLabel.Name = "autoLabel";
            autoLabel.Text = "0 = automatic";
            //
            // previewLayout
            //
            previewLayout.ColumnCount = 2;
            layout.SetColumnSpan(previewLayout, 3);
            previewLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            previewLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            previewLayout.Controls.Add(previewBox, 0, 0);
            previewLayout.Controls.Add(tagControls, 1, 0);
            previewLayout.Controls.Add(details, 1, 1);
            previewLayout.Controls.Add(frameInfo, 0, 2);
            previewLayout.Controls.Add(playback, 1, 2);
            previewLayout.Dock = DockStyle.Fill;
            previewLayout.Margin = new Padding(0);
            previewLayout.Name = "previewLayout";
            previewLayout.RowCount = 3;
            previewLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            previewLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            previewLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            previewLayout.TabIndex = 12;
            previewBox.BackColor = SystemColors.ControlLight;
            previewBox.BorderStyle = BorderStyle.FixedSingle;
            previewBox.Dock = DockStyle.Fill;
            previewBox.Name = "previewBox";
            previewLayout.SetRowSpan(previewBox, 2);
            previewBox.TabStop = false;
            //
            // tagControls
            //
            tagControls.AutoSize = true;
            tagControls.ColumnCount = 3;
            tagControls.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tagControls.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tagControls.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tagControls.Controls.Add(tagLabel, 0, 0);
            tagControls.Controls.Add(tagList, 1, 0);
            tagControls.Controls.Add(play, 2, 0);
            tagControls.Dock = DockStyle.Fill;
            tagControls.Margin = new Padding(0);
            tagControls.Name = "tagControls";
            tagControls.RowCount = 1;
            tagControls.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tagControls.TabIndex = 0;
            tagLabel.Anchor = AnchorStyles.Left;
            tagLabel.AutoSize = true;
            tagLabel.Name = "tagLabel";
            tagLabel.Text = "&Tag";
            tagList.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tagList.DropDownStyle = ComboBoxStyle.DropDownList;
            tagList.Enabled = false;
            tagList.Name = "tagList";
            tagList.TabIndex = 1;
            play.AutoSize = true;
            play.Enabled = false;
            play.Name = "play";
            play.Size = new Size(82, 28);
            play.TabIndex = 2;
            play.Text = "Play";
            play.UseVisualStyleBackColor = true;
            //
            // details
            //
            details.BackColor = SystemColors.Window;
            details.Dock = DockStyle.Fill;
            details.Multiline = true;
            details.Name = "details";
            details.ReadOnly = true;
            details.ScrollBars = ScrollBars.Vertical;
            details.TabIndex = 1;
            frameInfo.Anchor = AnchorStyles.Left;
            frameInfo.AutoSize = true;
            frameInfo.Name = "frameInfo";
            //
            // playback
            //
            playback.AutoSize = true;
            playback.Controls.Add(previousFrame);
            playback.Controls.Add(nextFrame);
            playback.Controls.Add(showPivot);
            playback.Dock = DockStyle.Fill;
            playback.Margin = new Padding(0);
            playback.Name = "playback";
            playback.TabIndex = 2;
            previousFrame.AccessibleName = "Previous frame";
            previousFrame.AutoSize = true;
            previousFrame.Enabled = false;
            previousFrame.Name = "previousFrame";
            previousFrame.Size = new Size(86, 28);
            previousFrame.TabIndex = 0;
            previousFrame.Text = "Previous";
            previousFrame.UseVisualStyleBackColor = true;
            nextFrame.AccessibleName = "Next frame";
            nextFrame.AutoSize = true;
            nextFrame.Enabled = false;
            nextFrame.Name = "nextFrame";
            nextFrame.Size = new Size(78, 28);
            nextFrame.TabIndex = 1;
            nextFrame.Text = "Next";
            nextFrame.UseVisualStyleBackColor = true;
            showPivot.Anchor = AnchorStyles.Left;
            showPivot.AutoSize = true;
            showPivot.Enabled = false;
            showPivot.Name = "showPivot";
            showPivot.TabIndex = 2;
            showPivot.Text = "Show pivot";
            showPivot.UseVisualStyleBackColor = true;
            //
            // footer
            //
            footer.AutoSize = true;
            footer.ColumnCount = 4;
            layout.SetColumnSpan(footer, 3);
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            footer.Controls.Add(status, 0, 0);
            footer.Controls.Add(preview, 1, 0);
            footer.Controls.Add(import, 2, 0);
            footer.Controls.Add(cancel, 3, 0);
            footer.Dock = DockStyle.Fill;
            footer.Margin = new Padding(0, 8, 0, 0);
            footer.Name = "footer";
            footer.RowCount = 1;
            footer.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            footer.TabIndex = 13;
            status.Anchor = AnchorStyles.Left;
            status.AutoSize = true;
            status.Name = "status";
            preview.AutoSize = true;
            preview.Name = "preview";
            preview.Size = new Size(96, 32);
            preview.TabIndex = 0;
            preview.Text = "Pre&view";
            preview.UseVisualStyleBackColor = true;
            import.AutoSize = true;
            import.Name = "import";
            import.Size = new Size(96, 32);
            import.TabIndex = 1;
            import.Text = "&Import";
            import.UseVisualStyleBackColor = true;
            cancel.AutoSize = true;
            cancel.DialogResult = DialogResult.Cancel;
            cancel.Name = "cancel";
            cancel.Size = new Size(96, 32);
            cancel.TabIndex = 2;
            cancel.Text = "Cancel";
            cancel.UseVisualStyleBackColor = true;
            timer.Interval = 16;
            //
            // AsepriteImportForm
            //
            AcceptButton = import;
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = cancel;
            ClientSize = new Size(760, 520);
            Controls.Add(layout);
            MinimumSize = new Size(680, 480);
            Name = "AsepriteImportForm";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Import Aseprite Animation";
            layout.ResumeLayout(false);
            layout.PerformLayout();
            optionsPanel.ResumeLayout(false);
            optionsPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pivotX).EndInit();
            ((System.ComponentModel.ISupportInitialize)pivotY).EndInit();
            ((System.ComponentModel.ISupportInitialize)columns).EndInit();
            previewLayout.ResumeLayout(false);
            previewLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)previewBox).EndInit();
            tagControls.ResumeLayout(false);
            tagControls.PerformLayout();
            playback.ResumeLayout(false);
            playback.PerformLayout();
            footer.ResumeLayout(false);
            footer.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private TableLayoutPanel layout;
        private Label instructions;
        private Label sourceLabel;
        private TextBox sourcePath;
        private Button browseSource;
        private Label imageLabel;
        private TextBox imagePath;
        private Button browseImage;
        private Label outputLabel;
        private TextBox outputPath;
        private Button browseOutput;
        private CheckBox attach;
        private CheckBox placeSprite;
        private FlowLayoutPanel optionsPanel;
        private CheckBox customPivot;
        private Label xLabel;
        private NumericUpDown pivotX;
        private Label yLabel;
        private NumericUpDown pivotY;
        private Label columnsLabel;
        private NumericUpDown columns;
        private Label autoLabel;
        private TableLayoutPanel previewLayout;
        private PictureBox previewBox;
        private TableLayoutPanel tagControls;
        private Label tagLabel;
        private ComboBox tagList;
        private Button play;
        private TextBox details;
        private Label frameInfo;
        private FlowLayoutPanel playback;
        private Button previousFrame;
        private Button nextFrame;
        private CheckBox showPivot;
        private TableLayoutPanel footer;
        private Label status;
        private Button preview;
        private Button import;
        private Button cancel;
        private System.Windows.Forms.Timer timer;
    }
}
