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
    public void FadedTextMatchesTheFullCanvasReferenceAcrossWideAndNarrowEvictions(string driver)
    {
        WithDevice(driver, device =>
        {
            var engine = new FrameEngine(device);
            try
            {
                using var font = engine.MakeFont();
                var bounds = new RectangleF(0, 0, 32, 32);
                for (int tick = 0; tick < 7; tick++)
                {
                    string text = tick % 2 == 0 ? "MMMMMMMMMMMM" + tick : "I" + tick;
                    var fade = new FadingControl { FadingColor = new Color(16,32,64,0),
                        FadingLevel = new Vector4(.25f,.5f,.75f,.1f*tick) };
                    device.Clear(Color.Black);
                    engine.DrawText(text,font,bounds,FontDrawFlags.Top|FontDrawFlags.Left,Matrix.Identity,Color.White,fade);
                    var actual = device.ReadPixels(32,32);
                    var measured=font.MeasureText(text,bounds,FontDrawFlags.Top|FontDrawFlags.Left);
                    int width=(int)System.Math.Ceiling(measured.Width),height=(int)System.Math.Ceiling(measured.Height);
                    using var bitmap=new System.Drawing.Bitmap(4096,128);
                    using(var graphics=System.Drawing.Graphics.FromImage(bitmap))
                    using(var nativeFont=new System.Drawing.Font("Arial",12,System.Drawing.FontStyle.Regular,System.Drawing.GraphicsUnit.Pixel))
                    using(var format=(System.Drawing.StringFormat)System.Drawing.StringFormat.GenericTypographic.Clone())
                    {
                        format.FormatFlags|=System.Drawing.StringFormatFlags.MeasureTrailingSpaces|System.Drawing.StringFormatFlags.NoWrap;
                        graphics.CompositingMode=CompositingMode.SourceCopy;
                        graphics.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
                        graphics.DrawString(text,nativeFont,System.Drawing.Brushes.White,new System.Drawing.RectangleF(0,0,width,height),format);
                    }
                    using var reference=engine.TextureFromBitmap(bitmap);
                    device.Clear(Color.Black);
                    engine.DrawQuad(reference,measured.Left,measured.Top,width,height,Matrix.Identity,null,fade,true,width/4096f,height/128f);
                    Assert.Equal(device.ReadPixels(32,32),actual);
                }
            }
            finally { engine.Detach(); }
        });
    }

    [Theory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void FadingShortTextDoesNotConvertTheWholePreallocatedCanvas(string driver)
    {
        WithDevice(driver, device =>
        {
            var engine = new FrameEngine(device);
            try
            {
                using var font = engine.MakeFont();
                var bounds = new RectangleF(0, 0, 32, 32);
                const string text = "X:12";
                var measured = font.MeasureText(text, bounds, FontDrawFlags.Left | FontDrawFlags.Top);
                long maximumPixels = ((long)System.Math.Ceiling(measured.Width) + 1) * ((long)System.Math.Ceiling(measured.Height) + 1);
                long before = device.PixelConversionCount;
                for (int tick = 0; tick < 8; tick++)
                {
                    var fade = new FadingControl { FadingColor = Color.Transparent,
                        FadingLevel = new Vector4(0, 0, 0, tick / 8f) };
                    device.Clear(Color.Black);
                    engine.DrawText(text, font, bounds, FontDrawFlags.Left | FontDrawFlags.Top, Matrix.Identity, Color.White, fade);
                }
                Assert.InRange(device.PixelConversionCount - before, 1, maximumPixels * 8);
            }
            finally { engine.Detach(); }
        });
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
