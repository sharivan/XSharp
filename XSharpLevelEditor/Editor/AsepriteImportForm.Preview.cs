using System.Diagnostics;
using System.Drawing.Drawing2D;
using XSharp.Engine.Graphics;
using XSharp.LevelEditing;

namespace XSharp.Editor;

internal partial class AsepriteImportForm
{
    private readonly Stopwatch clock = new();
    private Bitmap? previewSheet;
    private SpriteAnimationManifest? manifest;
    private IReadOnlyList<SpriteAnimationSequence> sequences = [];
    private IReadOnlyList<string> warnings = [];
    private int frameIndex = -1, firstTick, currentTick;

    private void BindPreview()
    {
        previewBox.Paint += PaintPreview;
        showPivot.CheckedChanged += (_, _) => previewBox.Invalidate();
        timer.Tick += (_, _) => UpdateFrame();
        previousFrame.Click += (_, _) => StepFrame(-1);
        nextFrame.Click += (_, _) => StepFrame(1);
        tagList.SelectedIndexChanged += (_, _) => SelectTag();
        play.Click += (_, _) =>
        {
            if (clock.IsRunning)
            {
                clock.Stop();
                timer.Stop();
                play.Text = "Play";
            }
            else
            {
                clock.Start();
                timer.Start();
                play.Text = "Pause";
                UpdateFrame();
            }
        };
    }

    private void ResetPreview()
    {
        timer.Stop();
        clock.Reset();
        frameIndex = -1;
        previewSheet?.Dispose();
        previewSheet = null;
        manifest = null;
        sequences = [];
        warnings = [];
        tagList.Items.Clear();
        tagList.Enabled = play.Enabled = showPivot.Enabled = false;
        previousFrame.Enabled = nextFrame.Enabled = false;
        play.Text = "Play";
        details.ForeColor = SystemColors.WindowText;
        details.Text = "Preview a tag before importing. The default pivot follows the sprite's slice keys or the center of the frame.";
        frameInfo.Text = "";
        if (!busy) status.Text = "Import creates a new .xanim and PNG.";
        previewBox.Invalidate();
    }

    private void DisplayPreview(AsepriteConversion conversion)
    {
        ResetPreview();
        manifest = conversion.Manifest;
        warnings = conversion.Warnings;
        sequences = manifest.BuildSequences();
        using var source = new MemoryStream(conversion.Png, writable: false);
        using var decoded = new Bitmap(source);
        previewSheet = new Bitmap(decoded);
        tagList.BeginUpdate();
        try { tagList.Items.AddRange(sequences.Select(s => s.Name).ToArray()); }
        finally { tagList.EndUpdate(); }
        tagList.Enabled = play.Enabled = showPivot.Enabled = true;
        tagList.SelectedIndex = 0;
    }

    private void SelectTag()
    {
        if (manifest == null || previewSheet == null || tagList.SelectedIndex < 0) return;
        var tag = manifest.Tags[tagList.SelectedIndex];
        string repeat = tag.Repeat == 0 ? "continuous" : $"passes: {tag.Repeat}";
        details.ForeColor = SystemColors.WindowText;
        details.Text = $"{manifest.Frames.Count} frames, {manifest.Width} × {manifest.Height} px each\r\n" +
            $"PNG sheet: {previewSheet.Width} × {previewSheet.Height} px\r\n" +
            $"Frames {tag.From + 1}–{tag.To + 1}, {tag.Direction}, {repeat}";
        if (warnings.Count != 0) details.AppendText("\r\n\r\n" + string.Join("\r\n", warnings));
        previousFrame.Enabled = nextFrame.Enabled = tag.From < tag.To;
        firstTick = 0;
        clock.Reset();
        UpdateFrame();
        play.Text = "Pause";
        clock.Start();
        timer.Start();
    }

    // A frame can occupy many ticks. Step to the start of the next distinct pose in tag order.
    private void StepFrame(int direction)
    {
        if (manifest == null || tagList.SelectedIndex < 0) return;
        var sequence = sequences[tagList.SelectedIndex];
        var frames = sequence.FrameIndices;
        clock.Reset();
        timer.Stop();
        play.Text = "Play";
        firstTick = currentTick;
        int next = currentTick;
        for (int i = 0; i < frames.Count; i++)
        {
            next += direction;
            if (next < 0 || next >= frames.Count)
            {
                if (sequence.LoopFromFrame < 0) return;
                next = next < 0 ? frames.Count - 1 : sequence.LoopFromFrame;
            }
            if (frames[next] == frameIndex) continue;
            while (next > 0 && frames[next - 1] == frames[next]) next--;
            firstTick = next;
            UpdateFrame();
            return;
        }
    }

    // Sampling the runtime sequence keeps the preview in step after a late WinForms timer tick.
    private void UpdateFrame()
    {
        if (manifest == null || tagList.SelectedIndex < 0) return;
        var sequence = sequences[tagList.SelectedIndex];
        long tick = firstTick + clock.ElapsedMilliseconds * SpriteAnimationManifest.TicksPerSecond / 1000;
        int count = sequence.FrameIndices.Count;
        if (tick >= count)
        {
            int loop = sequence.LoopFromFrame;
            if (loop < 0)
            {
                timer.Stop();
                clock.Reset();
                firstTick = 0;
                play.Text = "Replay";
                tick = count - 1;
            }
            else tick = loop + (tick - loop) % (count - loop);
        }

        currentTick = (int)tick;
        int index = sequence.FrameIndices[currentTick];
        if (index == frameIndex) return;
        frameIndex = index;
        var frame = manifest.Frames[index];
        frameInfo.Text = $"Frame {index + 1}  ·  {frame.DurationMs} ms  ·  Pivot ({frame.PivotX}, {frame.PivotY})";
        previewBox.Invalidate();
    }

    private void PaintPreview(object? sender, PaintEventArgs e)
    {
        var area = previewBox.ClientRectangle;
        if (manifest == null || previewSheet == null || frameIndex < 0)
        {
            TextRenderer.DrawText(e.Graphics, "Animation preview", Font, area, SystemColors.GrayText,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }

        using var checker = new HatchBrush(HatchStyle.LargeCheckerBoard, Color.FromArgb(72, 76, 82), Color.FromArgb(58, 61, 66));
        e.Graphics.FillRectangle(checker, area);
        var frame = manifest.Frames[frameIndex];
        double zoom = System.Math.Min((double)area.Width / manifest.Width, (double)area.Height / manifest.Height);
        if (zoom >= 1) zoom = System.Math.Floor(zoom);
        int width = System.Math.Max(1, (int)(manifest.Width * zoom));
        int height = System.Math.Max(1, (int)(manifest.Height * zoom));
        var target = new Rectangle((area.Width - width) / 2, (area.Height - height) / 2, width, height);
        e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
        e.Graphics.DrawImage(previewSheet, target, frame.X, frame.Y, manifest.Width, manifest.Height, GraphicsUnit.Pixel);
        if (showPivot.Checked)
        {
            int x = target.X + (int)(frame.PivotX * zoom), y = target.Y + (int)(frame.PivotY * zoom);
            e.Graphics.DrawLine(Pens.Gold, x - 6, y, x + 6, y);
            e.Graphics.DrawLine(Pens.Gold, x, y - 6, x, y + 6);
        }
    }
}
