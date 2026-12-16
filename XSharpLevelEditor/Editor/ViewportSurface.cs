using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.ComponentModel;
using SharpDX.Mathematics.Interop;
using D2D = SharpDX.Direct2D1;
using DW = SharpDX.DirectWrite;

namespace XSharp.Editor;

/// <summary>Owns one hardware-only HWND target. Device loss releases target-bound caches; unsupported systems use GDI+.</summary>
internal sealed class ViewportSurface : IDisposable
{
    internal D2D.Factory? Factory;
    internal D2D.RenderTarget? Target;
    private DW.Factory? textFactory;
    private readonly Dictionary<Bitmap, D2D.Bitmap> images = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<int, D2D.SolidColorBrush> brushes = [];
    private readonly Dictionary<DashStyle, D2D.StrokeStyle> strokes = [];
    private readonly Dictionary<(string, float, FontStyle), DW.TextFormat> texts = [];
    private bool unavailable;
    private IntPtr window;
    private object? imageOwner;
    private int imageRevision;
    internal int Uploads { get; private set; }
    internal int HardwareFrames { get; private set; }
    internal string Backend => Target != null ? "Direct2D (hardware)" : "GDI+";
    internal string? FallbackReason { get; private set; }
    internal void Forget(Bitmap bitmap)
    {
        if (images.Remove(bitmap, out var source)) source.Dispose();
    }
    internal void UseImageSet(object owner, int revision)
    {
        if (ReferenceEquals(imageOwner, owner) && imageRevision == revision) return;
        ClearImages(); imageOwner = owner; imageRevision = revision;
    }
    internal static RawColor4 Color(Color c) => new(c.R / 255f, c.G / 255f, c.B / 255f, c.A / 255f);
    internal bool Paint(Control control, System.Drawing.Graphics fallback, Action<ViewportGraphics> draw, bool printing = false)
    {
        if (!printing && !unavailable && control.ClientSize.Width > 0 && control.ClientSize.Height > 0 && LicenseManager.UsageMode != LicenseUsageMode.Designtime
            && !string.Equals(Environment.GetEnvironmentVariable("XSHARP_EDITOR_RENDERER"), "gdi", StringComparison.OrdinalIgnoreCase))
        {
            try
            {
                if (Target == null || window != control.Handle)
                {
                    DisposeDevice(); Factory = new D2D.Factory(); textFactory = new DW.Factory(); window = control.Handle;
                    Target = new D2D.WindowRenderTarget(Factory,
                        new D2D.RenderTargetProperties(D2D.RenderTargetType.Hardware,
                            new D2D.PixelFormat(SharpDX.DXGI.Format.B8G8R8A8_UNorm, D2D.AlphaMode.Ignore), 96, 96, D2D.RenderTargetUsage.None, D2D.FeatureLevel.Level_DEFAULT),
                        new D2D.HwndRenderTargetProperties { Hwnd = window, PixelSize = new(control.ClientSize.Width, control.ClientSize.Height), PresentOptions = D2D.PresentOptions.Immediately });
                    Target.AntialiasMode = D2D.AntialiasMode.Aliased;
                }
                if (Target.PixelSize.Width != control.ClientSize.Width || Target.PixelSize.Height != control.ClientSize.Height) ((D2D.WindowRenderTarget)Target).Resize(new(control.ClientSize.Width, control.ClientSize.Height));
                Target.Transform = new(1, 0, 0, 1, 0, 0); Target.BeginDraw();
                var graphics = new ViewportGraphics(this);
                try { graphics.Clear(control.BackColor); draw(graphics); }
                finally { graphics.Finish(); }
                Target.EndDraw(); HardwareFrames++; return true;
            }
            catch (SharpDX.SharpDXException error)
            {
                bool lost = error.HResult == unchecked((int)0x8899000C); // D2DERR_RECREATE_TARGET
                DisposeDevice(); unavailable = !lost; FallbackReason = error.Message;
                if (lost) control.Invalidate();
            }
            catch (Exception error) when (error is DllNotFoundException or EntryPointNotFoundException)
            { DisposeDevice(); unavailable = true; FallbackReason = error.Message; }
        }
        var state = fallback.Save();
        fallback.InterpolationMode = InterpolationMode.NearestNeighbor; fallback.PixelOffsetMode = PixelOffsetMode.Half;
        var software = new ViewportGraphics(fallback);
        try { software.Clear(control.BackColor); draw(software); }
        finally { software.Finish(); fallback.Restore(state); }
        return false;
    }
    internal D2D.Bitmap Image(Bitmap bitmap)
    {
        if (images.TryGetValue(bitmap, out var cached)) return cached;
        // GDI images are straight-alpha ARGB. Direct2D expects premultiplied BGRA.
        using var upload = bitmap.Clone(new Rectangle(0, 0, bitmap.Width, bitmap.Height), PixelFormat.Format32bppPArgb);
        var data = upload.LockBits(new(0, 0, upload.Width, upload.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppPArgb);
        try { cached = new(Target!, new SharpDX.Size2(upload.Width, upload.Height), new SharpDX.DataPointer(data.Scan0, data.Stride * upload.Height), data.Stride,
            new D2D.BitmapProperties(new D2D.PixelFormat(SharpDX.DXGI.Format.B8G8R8A8_UNorm, D2D.AlphaMode.Premultiplied))); }
        finally { upload.UnlockBits(data); }
        images.Add(bitmap, cached); Uploads++; return cached;
    }
    internal D2D.SolidColorBrush Brush(Color color)
    {
        if (!brushes.TryGetValue(color.ToArgb(), out var brush)) brushes.Add(color.ToArgb(), brush = new(Target!, Color(color)));
        return brush;
    }
    internal D2D.StrokeStyle? Stroke(DashStyle style)
    {
        if (style == DashStyle.Solid) return null;
        if (!strokes.TryGetValue(style, out var stroke)) strokes.Add(style, stroke = new(Factory!, new D2D.StrokeStyleProperties { DashStyle = (D2D.DashStyle)(int)style }));
        return stroke;
    }
    internal DW.TextFormat Text(Font font)
    {
        var key = (font.FontFamily.Name, font.SizeInPoints, font.Style);
        if (!texts.TryGetValue(key, out var text)) texts.Add(key, text = new(textFactory!, key.Name,
            font.Bold ? DW.FontWeight.Bold : DW.FontWeight.Normal, font.Italic ? DW.FontStyle.Italic : DW.FontStyle.Normal, font.SizeInPoints * 96 / 72));
        return text;
    }
    internal void ClearImages() { foreach (var image in images.Values) image.Dispose(); images.Clear(); }
    internal void DisposeDevice()
    {
        ClearImages(); foreach (var b in brushes.Values) b.Dispose(); brushes.Clear();
        foreach (var s in strokes.Values) s.Dispose(); strokes.Clear(); foreach (var t in texts.Values) t.Dispose(); texts.Clear();
        Target?.Dispose(); Target = null; textFactory?.Dispose(); textFactory = null; Factory?.Dispose(); Factory = null;
    }
    public void Dispose() => DisposeDevice();
}
