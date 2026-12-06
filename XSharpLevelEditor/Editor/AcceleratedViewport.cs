using System.ComponentModel;

namespace XSharp.Editor;

/// <summary>Unbuffered HWND presentation for graphics viewports; WM_PRINTCLIENT still uses GDI+ for printing/screenshots.</summary>
internal class AcceleratedViewport : Control
{
    internal readonly ViewportSurface Surface = new();
    private bool printing;
    protected AcceleratedViewport()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.Opaque | ControlStyles.ResizeRedraw, true);
    }
    protected override void OnPaint(PaintEventArgs e) => Surface.Paint(this, e.Graphics, DrawViewport, printing);
    private protected virtual void DrawViewport(ViewportGraphics graphics) { }
    protected override void WndProc(ref Message m)
    {
        bool old = printing; if (m.Msg == 0x318) printing = true;
        try { base.WndProc(ref m); } finally { printing = old; }
    }
    protected override void OnHandleDestroyed(EventArgs e) { Surface.DisposeDevice(); base.OnHandleDestroyed(e); }
    protected override void Dispose(bool disposing) { if (disposing) Surface.Dispose(); base.Dispose(disposing); }
}

/// <summary>Scrollable tile palette with the same GPU surface as the map viewport.</summary>
internal sealed class TilePalettePanel : Panel
{
    internal readonly ViewportSurface Surface = new();
    internal Action<ViewportGraphics>? Render;
    private bool printing;
    public TilePalettePanel() => SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.Opaque | ControlStyles.ResizeRedraw, true);
    protected override void OnPaint(PaintEventArgs e) => Surface.Paint(this, e.Graphics, g => Render?.Invoke(g), printing);
    protected override void WndProc(ref Message m)
    {
        bool old = printing; if (m.Msg == 0x318) printing = true;
        try { base.WndProc(ref m); } finally { printing = old; }
    }
    protected override void OnHandleDestroyed(EventArgs e) { Surface.DisposeDevice(); base.OnHandleDestroyed(e); }
    protected override void Dispose(bool disposing) { if (disposing) Surface.Dispose(); base.Dispose(disposing); }
}
