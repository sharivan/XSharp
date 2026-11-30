using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using XSharp.Engine;
using XSharp.Graphics;
using Color = XSharp.Graphics.Color;
using Matrix = XSharp.Math.Geometry.Matrix;
using RectangleF = XSharp.Math.Geometry.RectangleF;

namespace XSharp.Rendering;

internal sealed class SdlFont : IFont
{
    private readonly SdlEngine engine;
    private readonly System.Drawing.Font font;
    private readonly Bitmap measurementBitmap = new(1, 1);

    internal SdlFont(SdlEngine engine, FontDescription description)
    {
        this.engine = engine;
        var style = description.Italic ? FontStyle.Italic : FontStyle.Regular;
        if ((int) description.Weight >= 700)
            style |= FontStyle.Bold;
        font = new System.Drawing.Font(description.FaceName, System.Math.Max(1, System.Math.Abs(description.Height)), style, GraphicsUnit.Pixel);
    }

    public void PreloadText(string text)
    {
    }

    private static StringFormat Format(FontDrawFlags flags)
    {
        var format = (StringFormat) StringFormat.GenericTypographic.Clone();
        format.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;
        if (flags.HasFlag(FontDrawFlags.SingleLine) || !flags.HasFlag(FontDrawFlags.WordBreak))
            format.FormatFlags |= StringFormatFlags.NoWrap;
        if (flags.HasFlag(FontDrawFlags.RtlReading))
            format.FormatFlags |= StringFormatFlags.DirectionRightToLeft;
        return format;
    }

    public RectangleF MeasureText(string text, RectangleF rect, FontDrawFlags flags)
    {
        return MeasureText(text, rect, flags, out _);
    }

    public RectangleF MeasureText(string text, RectangleF rect, FontDrawFlags flags, out int textHeight)
    {
        using var graphics = System.Drawing.Graphics.FromImage(measurementBitmap);
        using var format = Format(flags);
        var size = graphics.MeasureString(text, font, new SizeF(rect.Width > 0 ? rect.Width : 100000, 100000), format);
        textHeight = (int) System.Math.Ceiling(size.Height);
        float left = rect.Left;
        float top = rect.Top;
        if (flags.HasFlag(FontDrawFlags.Right))
            left = rect.Right - size.Width;
        else if (flags.HasFlag(FontDrawFlags.Center))
            left += (rect.Width - size.Width) * 0.5f;
        if (flags.HasFlag(FontDrawFlags.Bottom))
            top = rect.Bottom - size.Height;
        else if (flags.HasFlag(FontDrawFlags.VerticalCenter))
            top += (rect.Height - size.Height) * 0.5f;
        return new RectangleF(left, top, size.Width, size.Height);
    }

    public int DrawText(string text, RectangleF rect, FontDrawFlags flags, Color color)
    {
        Draw(text, rect, flags, color, Matrix.Identity, null, out var dimensions);
        return (int) System.Math.Ceiling(dimensions.Height);
    }

    internal void Draw(string text, RectangleF rect, FontDrawFlags flags, Color color, Matrix transform, FadingControl fading, out RectangleF dimensions)
    {
        dimensions = MeasureText(text, rect, flags);
        if (text.Length == 0)
            return;
        int width = System.Math.Max(1, (int) System.Math.Ceiling(dimensions.Width));
        int height = System.Math.Max(1, (int) System.Math.Ceiling(dimensions.Height));
        using var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
        using (var graphics = System.Drawing.Graphics.FromImage(bitmap))
        using (var brush = new SolidBrush(System.Drawing.Color.FromArgb(color.A, color.R, color.G, color.B)))
        using (var format = Format(flags))
        {
            graphics.CompositingMode = CompositingMode.SourceCopy;
            graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            graphics.DrawString(text, font, brush, new System.Drawing.RectangleF(0, 0, width, height), format);
        }
        using var texture = engine.TextureFromBitmap(bitmap);
        engine.DrawQuad(texture, dimensions.Left, dimensions.Top, width, height, transform, null, fading, true);
    }

    public void Dispose()
    {
        font.Dispose();
        measurementBitmap.Dispose();
    }
}
