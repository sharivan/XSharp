using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using SharpDX.Mathematics.Interop;
using D2D = SharpDX.Direct2D1;

namespace XSharp.Editor;

/// <summary>Small editor drawing vocabulary shared by hardware Direct2D and GDI+ printing/fallback.</summary>
internal sealed class ViewportGraphics
{
    private readonly System.Drawing.Graphics? software;
    private readonly ViewportSurface? surface;
    private readonly Matrix transform = new();
    private int clips;
    internal ViewportGraphics(System.Drawing.Graphics graphics) { software = graphics; }
    internal ViewportGraphics(ViewportSurface surface) { this.surface = surface; }
    private D2D.RenderTarget Target => surface!.Target!;
    internal sealed record State(object? Software, Matrix Matrix, int Clips);
    internal State Save() => new(software?.Save(), transform.Clone(), clips);
    internal void Restore(State state)
    {
        if (software != null) software.Restore((GraphicsState)state.Software!);
        else { while (clips > state.Clips) { Target.PopAxisAlignedClip(); clips--; } }
        transform.Reset(); transform.Multiply(state.Matrix); state.Matrix.Dispose(); ApplyTransform();
    }
    private void ApplyTransform()
    {
        if (surface == null) return;
        var m = transform.Elements;
        Target.Transform = new(m[0], m[1], m[2], m[3], m[4], m[5]);
    }
    internal void TranslateTransform(float x, float y) { software?.TranslateTransform(x, y); transform.Translate(x, y); ApplyTransform(); }
    internal void ScaleTransform(float x, float y) { software?.ScaleTransform(x, y); transform.Scale(x, y); ApplyTransform(); }
    internal void RotateTransform(float degrees) { software?.RotateTransform(degrees); transform.Rotate(degrees); ApplyTransform(); }
    internal void SetClip(RectangleF rect, CombineMode mode)
    {
        if (mode != CombineMode.Intersect) throw new NotSupportedException("Viewport clips must intersect.");
        if (software != null) software.SetClip(rect, mode);
        else { Target.PushAxisAlignedClip(Rect(rect), D2D.AntialiasMode.Aliased); clips++; }
    }
    private static RawRectangleF Rect(RectangleF r) => new(r.Left, r.Top, r.Right, r.Bottom);
    private static Color BrushColor(Brush brush) => ((SolidBrush)brush).Color;
    internal void Clear(Color color) { if (software != null) software.Clear(color); else Target.Clear(ViewportSurface.Color(color)); }
    internal void DrawImage(Bitmap bitmap, float x, float y, float width, float height, float opacity = 1)
    {
        if (software != null)
        {
            if (opacity == 1) software.DrawImage(bitmap, x, y, width, height);
            else
            {
                using var attributes = new ImageAttributes(); attributes.SetColorMatrix(new ColorMatrix { Matrix33 = opacity });
                software.DrawImage(bitmap, new Rectangle((int)x, (int)y, (int)width, (int)height), 0, 0, bitmap.Width, bitmap.Height, GraphicsUnit.Pixel, attributes);
            }
        }
        else Target.DrawBitmap(surface!.Image(bitmap), new RawRectangleF(x, y, x + width, y + height), opacity, D2D.BitmapInterpolationMode.NearestNeighbor);
    }
    internal void FillRectangle(Brush brush, RectangleF r) => FillRectangle(brush, r.X, r.Y, r.Width, r.Height);
    internal void FillRectangle(Brush brush, float x, float y, float width, float height)
    {
        if (software != null) software.FillRectangle(brush, x, y, width, height);
        else Target.FillRectangle(new(x, y, x + width, y + height), surface!.Brush(BrushColor(brush)));
    }
    internal void DrawRectangle(Pen pen, float x, float y, float width, float height)
    {
        if (software != null) software.DrawRectangle(pen, x, y, width, height);
        else Target.DrawRectangle(new(x, y, x + width, y + height), surface!.Brush(pen.Color), pen.Width, surface.Stroke(pen.DashStyle));
    }
    internal void DrawLine(Pen pen, PointF a, PointF b) => DrawLine(pen, a.X, a.Y, b.X, b.Y);
    internal void DrawLine(Pen pen, float x1, float y1, float x2, float y2)
    {
        if (software != null) { software.DrawLine(pen, x1, y1, x2, y2); return; }
        var brush = surface!.Brush(pen.Color);
        Target.DrawLine(new(x1, y1), new(x2, y2), brush, pen.Width, surface.Stroke(pen.DashStyle));
        if (pen.EndCap != LineCap.Custom || pen.CustomEndCap is not AdjustableArrowCap arrow) return;
        float length = MathF.Sqrt((x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1));
        if (length <= 0) return;
        float dx = (x2 - x1) / length * pen.Width, dy = (y2 - y1) / length * pen.Width;
        using var path = new D2D.PathGeometry(surface.Factory!);
        using (var sink = path.Open())
        {
            sink.BeginFigure(new(x2, y2), D2D.FigureBegin.Filled);
            sink.AddLine(new(x2 - dx * arrow.Height - dy * arrow.Width / 2, y2 - dy * arrow.Height + dx * arrow.Width / 2));
            sink.AddLine(new(x2 - dx * arrow.Height + dy * arrow.Width / 2, y2 - dy * arrow.Height - dx * arrow.Width / 2));
            sink.EndFigure(D2D.FigureEnd.Closed); sink.Close();
        }
        Target.FillGeometry(path, brush);
    }
    internal void DrawEllipse(Pen pen, float x, float y, float width, float height)
    {
        if (software != null) software.DrawEllipse(pen, x, y, width, height);
        else Target.DrawEllipse(new(new(x + width / 2, y + height / 2), width / 2, height / 2), surface!.Brush(pen.Color), pen.Width, surface.Stroke(pen.DashStyle));
    }
    internal void DrawArc(Pen pen, float x, float y, float width, float height, float start, float sweep)
    {
        if (software != null) { software.DrawArc(pen, x, y, width, height, start, sweep); return; }
        // Relationship self-loops use a short sampled ellipse; preserve the arrow at its end.
        int count = System.Math.Max(2, (int)System.Math.Ceiling(System.Math.Abs(sweep) / 8));
        PointF Point(float angle) => new(x + width / 2 + MathF.Cos(angle * MathF.PI / 180) * width / 2, y + height / 2 + MathF.Sin(angle * MathF.PI / 180) * height / 2);
        using var line = new Pen(pen.Color, pen.Width);
        for (int i = 1; i <= count; i++) DrawLine(i == count ? pen : line, Point(start + sweep * (i - 1) / count), Point(start + sweep * i / count));
    }
    internal void DrawString(string text, Font font, Brush brush, float x, float y)
    {
        if (software != null) software.DrawString(text, font, brush, x, y);
        else Target.DrawText(text, surface!.Text(font), new(x, y, x + 8192, y + 1024), surface.Brush(BrushColor(brush)));
    }
    internal void Finish() { if (surface != null) while (clips-- > 0) Target.PopAxisAlignedClip(); transform.Dispose(); }
}
