namespace XSharp.Editor;

internal sealed class ResourceCanvas : Control
{
    internal Func<uint[]>? Pixels;
    internal int PixelSize = 16;
    internal int GridSize = 16;
    internal Action<int, int, MouseButtons>? EditPixel;
    private bool painting;
    public ResourceCanvas()
    {
        DoubleBuffered = true;
        Width = Height = 256;
        BackColor = Color.DimGray;
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var pixels = Pixels?.Invoke();
        if (pixels == null)
            return;
        if (pixels.Length != GridSize * GridSize) return;
        using var bitmap = new Bitmap(GridSize, GridSize, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
        var data = bitmap.LockBits(new(0, 0, GridSize, GridSize), System.Drawing.Imaging.ImageLockMode.WriteOnly, bitmap.PixelFormat);
        try { System.Runtime.InteropServices.Marshal.Copy(pixels.Select(p => unchecked((int)p)).ToArray(), 0, data.Scan0, pixels.Length); }
        finally { bitmap.UnlockBits(data); }
        e.Graphics.Clear(Color.DimGray);
        e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
        e.Graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
        e.Graphics.DrawImage(bitmap, new Rectangle(0, 0, GridSize * PixelSize, GridSize * PixelSize));
        if (PixelSize >= 8)
        {
            for (int x = 0; x <= GridSize; x++) e.Graphics.DrawLine(Pens.Gray, x * PixelSize, 0, x * PixelSize, GridSize * PixelSize);
            for (int y = 0; y <= GridSize; y++) e.Graphics.DrawLine(Pens.Gray, 0, y * PixelSize, GridSize * PixelSize, y * PixelSize);
        }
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
