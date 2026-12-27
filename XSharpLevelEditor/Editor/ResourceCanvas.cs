namespace XSharp.Editor;

internal sealed class ResourceCanvas : AcceleratedViewport
{
    internal Func<uint[]>? Pixels;
    private int PixelSize => System.Math.Max(1, System.Math.Min(ClientSize.Width, ClientSize.Height) / GridSize);
    internal int GridSize = 16;
    internal Action<int, int, MouseButtons>? EditPixel;
    internal Action? StrokeEnded;
    internal bool AllowDrag = true;
    internal int GridStep = 1;
    internal Rectangle Highlight;
    private MouseButtons painting;
    private Point? lastCell;
    private Bitmap? bitmap;
    private uint[]? previousPixels;
    public ResourceCanvas()
    {
        Width = Height = 256;
        BackColor = Color.DimGray;
    }
    private protected override void DrawViewport(ViewportGraphics graphics)
    {
        var pixels = Pixels?.Invoke();
        if (pixels == null)
            return;
        if (pixels.Length != GridSize * GridSize) return;
        if (bitmap == null || bitmap.Width != GridSize || previousPixels == null || !pixels.AsSpan().SequenceEqual(previousPixels))
        {
            Surface.ClearImages(); bitmap?.Dispose();
            bitmap = new Bitmap(GridSize, GridSize, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            var data = bitmap.LockBits(new(0, 0, GridSize, GridSize), System.Drawing.Imaging.ImageLockMode.WriteOnly, bitmap.PixelFormat);
            try { System.Runtime.InteropServices.Marshal.Copy(pixels.Select(p => unchecked((int)p)).ToArray(), 0, data.Scan0, pixels.Length); }
            finally { bitmap.UnlockBits(data); }
            previousPixels = (uint[])pixels.Clone();
        }
        int scale = PixelSize;
        graphics.DrawImage(bitmap, 0, 0, GridSize * scale, GridSize * scale);
        if (scale * GridStep >= 8)
        {
            for (int x = 0; x <= GridSize; x += GridStep)
                graphics.DrawLine(Pens.Gray, x * scale, 0, x * scale, GridSize * scale);
            for (int y = 0; y <= GridSize; y += GridStep)
                graphics.DrawLine(Pens.Gray, 0, y * scale, GridSize * scale, y * scale);
        }
        if (!Highlight.IsEmpty && scale >= 8)
        {
            int x = Highlight.X * scale, y = Highlight.Y * scale;
            int w = Highlight.Width * scale, h = Highlight.Height * scale;
            graphics.DrawRectangle(Pens.Black, x + 1, y + 1, w - 3, h - 3);
            graphics.DrawRectangle(Pens.White, x + 2, y + 2, w - 5, h - 5);
            graphics.DrawRectangle(Pens.Black, x + 3, y + 3, w - 7, h - 7);
        }
    }
    protected override void Dispose(bool disposing)
    {
        if (disposing) { Surface.ClearImages(); bitmap?.Dispose(); bitmap = null; }
        base.Dispose(disposing);
    }
    internal bool TryPick(Point point, out Point pixel)
    {
        pixel = default;
        // Integer division would otherwise truncate a negative coordinate to the first pixel.
        if (!ClientRectangle.Contains(point)) return false;
        int scale = PixelSize;
        pixel = new(point.X / scale, point.Y / scale);
        return pixel.X < GridSize && pixel.Y < GridSize;
    }

    private void PaintAt(Point point, MouseButtons button)
    {
        if (!TryPick(point, out var pixel))
        {
            lastCell = null;
            return;
        }
        var cell = new Point(pixel.X / GridStep, pixel.Y / GridStep);
        if (lastCell == cell) return;
        if (lastCell is Point from && button != MouseButtons.Middle)
        {
            // Consecutive mouse events can be several indexed pixels or composition cells apart.
            int dx = cell.X - from.X, dy = cell.Y - from.Y;
            int steps = System.Math.Max(System.Math.Abs(dx), System.Math.Abs(dy));
            for (int i = 1; i < steps; i++)
            {
                int x = from.X + (int)System.Math.Round((double)i * dx / steps);
                int y = from.Y + (int)System.Math.Round((double)i * dy / steps);
                EditPixel?.Invoke(x * GridStep, y * GridStep, button);
            }
        }
        lastCell = cell;
        EditPixel?.Invoke(pixel.X, pixel.Y, button);
        Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (EditPixel == null || e.Button is not (MouseButtons.Left or MouseButtons.Right or MouseButtons.Middle)) return;
        if (painting != MouseButtons.None) return;
        lastCell = null;
        if (AllowDrag)
        {
            painting = e.Button;
            Capture = true;
        }
        PaintAt(e.Location, e.Button);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if ((painting & e.Button) != MouseButtons.None)
            PaintAt(e.Location, painting);
    }

    private void FinishStroke()
    {
        if (painting == MouseButtons.None) return;
        painting = MouseButtons.None;
        lastCell = null;
        StrokeEnded?.Invoke();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (painting != e.Button) return;
        FinishStroke();
        Capture = false;
    }

    protected override void OnMouseCaptureChanged(EventArgs e)
    {
        base.OnMouseCaptureChanged(e);
        if (!Capture) FinishStroke();
    }
}
