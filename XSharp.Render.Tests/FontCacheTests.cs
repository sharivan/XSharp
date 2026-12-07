using System.Drawing.Drawing2D;
using System.Drawing.Text;
using XSharp.Engine;
using XSharp.Graphics;
using XSharp.Math.Geometry;
using XSharp.Rendering;
using Xunit;
using Color = XSharp.Graphics.Color;
using RectangleF = XSharp.Math.Geometry.RectangleF;
using Matrix = XSharp.Math.Geometry.Matrix;

namespace XSharp.Render.Tests;

public partial class RenderTests
{
    private sealed partial class FrameEngine
    {
        internal IFont MakeFont() => CreateFont(new FontDescription { FaceName = "Arial", Height = 12 });
    }

    [Theory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void DynamicTextReusesPrecachedTexturesAndPreservesRasterizationAfterEviction(string driver)
    {
        WithDevice(driver, device =>
        {
            var engine = new FrameEngine(device);
            try
            {
                using var font = engine.MakeFont();
                long allocations = device.TextureCreationCount;
                var bounds = new RectangleF(0, 0, 32, 32);
                const string text = "X:12";
                device.Clear(Color.Black);
                font.DrawText(text, bounds, FontDrawFlags.Top | FontDrawFlags.Left, Color.White);
                var baseline = device.ReadPixels(32, 32);
                for (int i = 0; i < 24; i++)
                {
                    device.Clear(Color.Black);
                    font.DrawText("X:" + i, bounds, FontDrawFlags.Top | FontDrawFlags.Left, Color.White);
                }
                device.Clear(Color.Black);
                font.DrawText(text, bounds, FontDrawFlags.Top | FontDrawFlags.Left, Color.White);
                Assert.Equal(baseline, device.ReadPixels(32, 32));
                Assert.Equal(allocations, device.TextureCreationCount);

                // Independent reference to the previous exact-size GDI+ raster
                // path, including antialiasing, alpha and SDL linear sampling.
                var measured = font.MeasureText(text, bounds, FontDrawFlags.Top | FontDrawFlags.Left);
                int width = (int)System.Math.Ceiling(measured.Width), height = (int)System.Math.Ceiling(measured.Height);
                using var bitmap = new System.Drawing.Bitmap(width, height);
                using (var graphics = System.Drawing.Graphics.FromImage(bitmap))
                using (var nativeFont = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel))
                using (var format = (System.Drawing.StringFormat)System.Drawing.StringFormat.GenericTypographic.Clone())
                {
                    format.FormatFlags |= System.Drawing.StringFormatFlags.MeasureTrailingSpaces | System.Drawing.StringFormatFlags.NoWrap;
                    graphics.CompositingMode = CompositingMode.SourceCopy;
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                    graphics.DrawString(text, nativeFont, System.Drawing.Brushes.White, new System.Drawing.RectangleF(0, 0, width, height), format);
                }
                using var reference = engine.TextureFromBitmap(bitmap);
                device.Clear(Color.Black);
                engine.DrawQuad(reference, 0, 0, width, height, Matrix.Identity, null, null, true);
                Assert.Equal(baseline, device.ReadPixels(32, 32));
            }
            finally { engine.Detach(); }
        });
    }
}
