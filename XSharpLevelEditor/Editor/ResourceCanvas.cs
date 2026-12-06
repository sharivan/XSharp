namespace XSharp.Editor;

internal sealed class ResourceCanvas : AcceleratedViewport
{
    internal Func<uint[]>? Pixels;
    internal int PixelSize = 16;
    internal int GridSize = 16;
    internal Action<int, int, MouseButtons>? EditPixel;
    private bool painting;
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
        graphics.DrawImage(bitmap, 0, 0, GridSize * PixelSize, GridSize * PixelSize);
        if (PixelSize >= 8)
        {
            for (int x = 0; x <= GridSize; x++) graphics.DrawLine(Pens.Gray, x * PixelSize, 0, x * PixelSize, GridSize * PixelSize);
            for (int y = 0; y <= GridSize; y++) graphics.DrawLine(Pens.Gray, 0, y * PixelSize, GridSize * PixelSize, y * PixelSize);
        }
    }
    protected override void Dispose(bool disposing)
    {
        if (disposing) { Surface.ClearImages(); bitmap?.Dispose(); bitmap = null; }
        base.Dispose(disposing);
    }
    private void PaintAt(MouseEventArgs e)
    {
        int x = e.X / PixelSize, y = e.Y / PixelSize;
        if (x >= 0 && y >= 0 && x < GridSize && y < GridSize)
        {
            EditPixel?.Invoke(x, y, e.Button);
            Invalidate();
        }
    }
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        painting = true;
        Capture = true;
        PaintAt(e);
    }
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (painting)
            PaintAt(e);
    }
    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        painting = false;
        Capture = false;
    }
    protected override void OnMouseCaptureChanged(EventArgs e)
    {
        base.OnMouseCaptureChanged(e);
        if (!Capture)
            painting = false;
    }
}
