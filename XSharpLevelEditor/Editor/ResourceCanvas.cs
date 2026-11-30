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
        for (int y = 0; y < GridSize; y++)
            for (int x = 0; x < GridSize; x++)
            {
                uint value = pixels[y * GridSize + x];
                using var brush = new SolidBrush((value >> 24) == 0 ? ((x + y) % 2 == 0 ? Color.DarkGray : Color.Gray) : Color.FromArgb(unchecked((int) value)));
                e.Graphics.FillRectangle(brush, x * PixelSize, y * PixelSize, PixelSize, PixelSize);
                e.Graphics.DrawRectangle(Pens.DimGray, x * PixelSize, y * PixelSize, PixelSize, PixelSize);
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
