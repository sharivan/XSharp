using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Graphics;
using XSharp.Math.Geometry;
using XSharp.Rendering;
using Xunit;
using static SDL2.SDL;
using Color = XSharp.Graphics.Color;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace XSharp.Render.Tests;

public partial class RenderTests
{
    private sealed partial class FrameEngine : SdlEngine
    {
        protected override string RendererDriver => "direct3d11";
        private readonly BaseEngine previous = Engine;

        internal FrameEngine(SdlRenderDevice device)
        {
            typeof(SdlEngine).GetProperty(nameof(Device))!.SetValue(this, device);
            Engine = this;
        }

        internal void Detach()
        {
            Engine = previous;
        }

        internal void ReadColor(ITexture texture, int[] pixels)
        {
            ReadSnesColorPixels(texture, pixels);
        }
    }

    private static void WithDevice(string driver, Action<SdlRenderDevice> action)
    {
        Exception failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                using var form = new Form { ClientSize = new System.Drawing.Size(32, 32), ShowInTaskbar = false };
                using var device = new SdlRenderDevice(form.Handle, driver, false);
                Assert.Equal(driver, device.Driver);
                using var target = device.CreateTexture(32, 32, target: true);
                device.SetTarget(target);
                action(device);
            }
            catch (Exception error) { failure = error; }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(30)), "The native rendering test timed out.");
        if (failure != null)
            ExceptionDispatchInfo.Capture(failure).Throw();
    }

    private static SDL_Vertex[] Quad(Color color, bool mirrored = false)
    {
        return [
        SdlRenderDevice.Vertex(0,0, mirrored ? 1 : 0,0,color), SdlRenderDevice.Vertex(32,0, mirrored ? 0 : 1,0,color), SdlRenderDevice.Vertex(32,32, mirrored ? 0 : 1,1,color),
        SdlRenderDevice.Vertex(0,0, mirrored ? 1 : 0,0,color), SdlRenderDevice.Vertex(32,32, mirrored ? 0 : 1,1,color), SdlRenderDevice.Vertex(0,32, mirrored ? 1 : 0,1,color)
    ];
    }

    [Theory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void NativeDriversRenderGeometryAndReadBackExactColors(string driver)
    {
        WithDevice(driver, device =>
    {
        device.Clear(Color.Black);
        device.Draw(null, Quad(Color.Red));
        Assert.All(device.ReadPixels(32, 32), pixel => Assert.Equal(Color.Red.ToBgra(), pixel));
    });
    }

    [Theory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void SnesColorReadbackRetainsItsTargetAndWindowArithmetic(string driver)
    {
        WithDevice(driver, device =>
    {
        using var source = device.CreateTexture(32, 32, target: true);
        using var destination = device.CreateTexture(32, 32, target: true);
        device.SetTarget(source);
        device.Clear(new Color(8, 33, 16));
        device.SetTarget(destination);
        device.Clear(Color.Red);
        var engine = new FrameEngine(device);
        try
        {
            int[] pixels = new int[32 * 32];
            engine.ReadColor(source, pixels);
            Assert.All(pixels, p => Assert.Equal(unchecked((int) 0xFF082110), p));
            Assert.All(device.ReadPixels(32, 32), p => Assert.Equal(Color.Red.ToBgra(), p));
            byte[] bounds = new byte[448];
            for (int y = 0; y < 224; y++)
            {
                bounds[y * 2] = 120;
                bounds[y * 2 + 1] = 130;
            }
            var math = new XSharp.Graphics.Snes.SnesWindowColorFrame();
            math.Configure(0x13, 0x13, 0, 0, 0x20, 0, 0, 0x12, 0x7F, 8, 16, 31, bounds, bounds);
            math.Apply(pixels, 32, 32, XSharp.Graphics.Snes.SnesColorLayer.Bg1);
            Assert.Equal(unchecked((int) 0xFF4AA5FF), pixels[8]);
            Assert.Equal(unchecked((int) 0xFF082110), pixels[7]);
        }
        finally { engine.Detach(); device.SetTarget(null); }
    });
    }

    [Theory]
    [InlineData("direct3d11", false)]
    [InlineData("direct3d11", true)]
    [InlineData("opengl", false)]
    [InlineData("opengl", true)]
    public void IndexedTextureUsesPaletteAndSupportsMirroring(string driver, bool mirrored)
    {
        WithDevice(driver, device =>
    {
        using var texture = device.CreateTexture(2, 1, Format.L8);
        var data = texture.LockRectangle();
        Marshal.Copy(new byte[] { 1, 2 }, 0, data.DataPointer, 2);
        texture.UnlockRectangle();
        using var paletteTexture = device.CreateTexture(256, 1);
        using var palette = new SdlPalette(paletteTexture, 0, "test", 3);
        palette.SetColor(paletteTexture, 1, Color.Red);
        palette.SetColor(paletteTexture, 2, Color.Blue);
        device.Clear(Color.Black);
        device.Draw(texture, Quad(Color.White, mirrored), palette);
        int[] result = device.ReadPixels(32, 32);
        Assert.Equal((mirrored ? Color.Blue : Color.Red).ToBgra(), result[8 * 32 + 4]);
        Assert.Equal((mirrored ? Color.Red : Color.Blue).ToBgra(), result[8 * 32 + 28]);
        palette.SetColor(paletteTexture, 1, Color.Green);
        device.Draw(texture, Quad(Color.White), palette);
        Assert.Equal(Color.Green.ToBgra(), device.ReadPixels(32, 32)[8 * 32 + 4]);
    });
    }

    [Theory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void FadingPreservesSourceAlphaAndUpdatesCachedTextures(string driver)
    {
        WithDevice(driver, device =>
    {
        using var texture = device.CreateTexture(1, 1);
        var rectangle = texture.LockRectangle();
        Marshal.WriteInt32(rectangle.DataPointer, Color.Red.ToBgra());
        texture.UnlockRectangle();
        device.Clear(Color.Black);
        var fade = new FadingControl { FadingColor = Color.White, FadingLevel = new Vector4(1, 1, 1, 0) };
        device.Draw(texture, Quad(Color.White), null, fade);
        Assert.Equal(Color.White.ToBgra(), device.ReadPixels(32, 32)[0]);
        fade.FadingLevel = Vector4.Zero;
        device.Draw(texture, Quad(Color.White), null, fade);
        Assert.Equal(Color.Red.ToBgra(), device.ReadPixels(32, 32)[0]);
    });
    }

    [Theory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void RenderTargetCanBeSampledAndReadBack(string driver)
    {
        WithDevice(driver, device =>
    {
        using var first = device.CreateTexture(32, 32, target: true);
        using var second = device.CreateTexture(32, 32, target: true);
        device.SetTarget(first);
        device.Clear(Color.Blue);
        device.SetTarget(second);
        device.Clear(Color.Black);
        device.Draw(first, Quad(Color.White));
        Assert.Equal(Color.Blue.ToBgra(), device.ReadPixels(32, 32)[0]);
        var data = second.LockRectangle();
        Assert.Equal(Color.Blue.ToBgra(), Marshal.ReadInt32(data.DataPointer));
        second.UnlockRectangle();
        device.SetTarget(null);
    });
    }

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate uint GetGlError();

    [Theory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void ScaledStagePreservesEveryOpaqueSampleAcrossTargetChanges(string driver)
    {
        WithDevice(driver, device =>
        {
            const int width = 256, height = 224, scale = 4;
            using var source = device.CreateTexture(width, height);
            using var small = device.CreateTexture(width, height, target: true);
            using var large = device.CreateTexture(width * scale, height * scale, target: true);
            var engine = new FrameEngine(device);
            try
            {
                var error = driver == "opengl"
                    ? Marshal.GetDelegateForFunctionPointer<GetGlError>(SDL_GL_GetProcAddress("glGetError"))
                    : null;
                int[] input = new int[width * height];
                int[] native = new int[input.Length];
                int[] scaled = new int[input.Length * scale * scale];
                for (int frame = 0; frame < 6; frame++)
                {
                    // Distinguish stale frames and adjacent pixels, including the two quad triangles.
                    for (int i = 0; i < input.Length; i++)
                        input[i] = unchecked((int)0xFF000000) | frame << 16 | i;
                    var data = source.LockRectangle(true);
                    try { Marshal.Copy(input, 0, data.DataPointer, input.Length); }
                    finally { source.UnlockRectangle(); }

                    DrawAndCheck(source, small, native, 1);
                    DrawAndCheck(small, large, scaled, scale);

                    void DrawAndCheck(SdlTexture texture, SdlTexture target, int[] captured, int factor)
                    {
                        device.SetTarget(target);
                        device.Clear(Color.Transparent);
                        engine.DrawQuad(texture, 0, 0, target.Width, target.Height, Matrix.Identity, null, null);
                        // Cover both SDL's implicit flush and an explicitly checked submission.
                        bool flush = (frame & 1) != 0;
                        if (flush) SdlRenderDevice.Check(SDL_RenderFlush(device.Renderer));
                        uint drawError = error?.Invoke() ?? 0;
                        engine.ReadColor(target, captured);
                        uint captureError = error?.Invoke() ?? 0;
                        // Do not redraw or retry a bad sample. Both reads must pass independently.
                        int[] direct = device.ReadPixels(target.Width, target.Height);
                        uint readError = error?.Invoke() ?? 0;
                        Assert.True((drawError | captureError | readError) == 0,
                            $"GL errors at frame {frame}, {factor}x, flush={flush}: {drawError:X}/{captureError:X}/{readError:X}");
                        for (int i = 0; i < captured.Length; i++)
                        {
                            int x = i % target.Width, y = i / target.Width;
                            int expected = input[y / factor * width + x / factor];
                            if (captured[i] != expected || direct[i] != expected)
                                Assert.Fail($"{driver} frame {frame}, {factor}x, flush={flush}, ({x},{y}) expected {expected:X8}, " +
                                    $"engine {captured[i]:X8}, device {direct[i]:X8}.");
                        }
                    }
                }
            }
            finally { engine.Detach(); device.SetTarget(null); }
        });
    }

    [Theory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void TextureLocksEnforceOwnershipAndBounds(string driver)
    {
        WithDevice(driver, device =>
    {
        using var texture = device.CreateTexture(3, 2);
        Assert.Throws<InvalidOperationException>(() => texture.UnlockRectangle());
        var rectangle = texture.LockRectangle();
        Assert.Equal(12, rectangle.Pitch);
        Assert.Throws<InvalidOperationException>(() => texture.LockRectangle());
        Assert.Throws<InvalidOperationException>(() => device.Draw(texture, Quad(Color.White)));
        texture.UnlockRectangle();
        texture.Dispose();
        texture.Dispose();
        Assert.Throws<ObjectDisposedException>(() => texture.LockRectangle());
        Assert.Throws<NotSupportedException>(() => device.CreateTexture(1, 1, Format.R8G8B8));
    });
    }

    [Theory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void SpriteFramesCropPitchedColorImagesAndSurviveSourceRelease(string driver)
    {
        WithDevice(driver, device =>
    {
        var engine = new FrameEngine(device);
        try
        {
            using var source = device.CreateTexture(3, 2);
            var rectangle = source.LockRectangle();
            Marshal.Copy(new[] { Color.Black.ToBgra(), Color.Red.ToBgra(), Color.Blue.ToBgra(), Color.Black.ToBgra(), Color.Green.ToBgra(), Color.White.ToBgra() }, 0, rectangle.DataPointer, 6);
            source.UnlockRectangle();
            using var paletteTexture = device.CreateTexture(256, 1);
            using var palette = new SdlPalette(paletteTexture, 0, "frame", 5);
            palette.SetColor(paletteTexture, 1, Color.Red);
            palette.SetColor(paletteTexture, 2, Color.Blue);
            palette.SetColor(paletteTexture, 3, Color.Green);
            palette.SetColor(paletteTexture, 4, Color.White);
            using var sheet = new SdlSpriteSheet(source, true, true) { CurrentPalette = palette };
            var frame = sheet.AddFrame(1, 0, 2, 2);
            sheet.ReleaseCurrentTexture();
            Assert.Equal(Format.L8, frame.Texture.Format);
            Assert.Equal(2, frame.Texture.Width);
            Assert.Equal(2, frame.Texture.Height);
            device.Clear(Color.Black);
            device.Draw((SdlTexture) frame.Texture, Quad(Color.White), palette);
            int[] pixels = device.ReadPixels(32, 32);
            Assert.Equal(Color.Red.ToBgra(), pixels[4 * 32 + 4]);
            Assert.Equal(Color.Blue.ToBgra(), pixels[4 * 32 + 28]);
            Assert.Equal(Color.Green.ToBgra(), pixels[28 * 32 + 4]);
            Assert.Equal(Color.White.ToBgra(), pixels[28 * 32 + 28]);
        }
        finally
        {
            engine.Detach();
        }
    });
    }

    [Theory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void EmbeddedPlayerImagePreservesPaletteColorsThroughFrameCroppingAndNativeRendering(string driver)
    {
        WithDevice(driver, device =>
    {
        var engine = new FrameEngine(device);
        try
        {
            const string resource = "Sprites.X.X[small].png";
            using var source = engine.CreateImageTextureFromEmbeddedResource(resource);
            using var paletteTexture = device.CreateTexture(256, 1);
            using var palette = new SdlPalette(paletteTexture, 0, "player", Player.PALETTE.Length);
            for (int i = 0; i < Player.PALETTE.Length; i++)
                palette.SetColor(paletteTexture, i, Player.PALETTE[i]);
            using var sheet = new SdlSpriteSheet(source, true, true) { CurrentPalette = palette };
            var frame = sheet.AddFrame(226, 29, 30, 34);
            sheet.ReleaseCurrentTexture();
            device.Clear(Color.Blue);
            device.Draw((SdlTexture) frame.Texture, Quad(Color.White), palette);
            int[] rendered = device.ReadPixels(32, 32);
            using var stream = engine.OpenAssetForPrecache(resource);
            using var original = new System.Drawing.Bitmap(stream);
            for (int row = 0; row < 32; row++)
            {
                for (int col = 0; col < 32; col++)
                {
                    int x = 226 + (int) ((col + 0.5) * 30 / 32);
                    int y = 29 + (int) ((row + 0.5) * 34 / 32);
                    var pixel = original.GetPixel(x, y);
                    int expected = pixel.A == 0 ? Color.Blue.ToBgra() : pixel.ToArgb();
                    Assert.Equal(expected, rendered[row * 32 + col]);
                }
            }
        }
        finally
        {
            engine.Detach();
        }
    });
    }

    [Theory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void TransparentTexelsKeepUnderlyingPixels(string driver)
    {
        WithDevice(driver, device =>
    {
        using var texture = device.CreateTexture(2, 1);
        var rectangle = texture.LockRectangle();
        Marshal.Copy(new[] { Color.Transparent.ToBgra(), Color.Red.ToBgra() }, 0, rectangle.DataPointer, 2);
        texture.UnlockRectangle();
        device.Clear(Color.Blue);
        device.Draw(texture, Quad(Color.White));
        int[] pixels = device.ReadPixels(32, 32);
        Assert.Equal(Color.Blue.ToBgra(), pixels[4]);
        Assert.Equal(Color.Red.ToBgra(), pixels[28]);
    });
    }

    [Theory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void ForeignTexturesAreRejectedBeforeNativeDrawingAndDeviceDisposalIsIdempotent(string driver)
    {
        WithDevice(driver, first =>
    {
        using var form = new Form { ClientSize = new System.Drawing.Size(32, 32), ShowInTaskbar = false };
        using var second = new SdlRenderDevice(form.Handle, driver, false);
        using var texture = second.CreateTexture(1, 1);
        Assert.Throws<ArgumentException>(() => first.Draw(texture, Quad(Color.White)));
        second.Dispose();
        second.Dispose();
        first.Clear(Color.Green);
        Assert.Equal(Color.Green.ToBgra(), first.ReadPixels(32, 32)[0]);
        Assert.Throws<ObjectDisposedException>(() => second.Draw(null, Quad(Color.White)));
    });
    }

    [Theory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void NativeVSyncCanBeChangedWithoutRecreatingTheRenderer(string driver)
    {
        WithDevice(driver, device =>
        {
            IntPtr original=device.Renderer;
            Assert.False(device.VerticalSync);
            device.SetVerticalSync(true);Assert.True(device.VerticalSync);
            Assert.Equal(original,device.Renderer);
            device.SetVerticalSync(false);Assert.False(device.VerticalSync);
            Assert.Equal(original,device.Renderer);
            Assert.Equal(0,SDL_GetRendererInfo(device.Renderer,out var info));
            Assert.Equal(driver,Marshal.PtrToStringUTF8(info.name));
        });
    }

    [Fact]
    public void NativeStreamUsesAccessFlagsAndDoesNotOwnCallerMemory()
    {
        IntPtr pointer = Marshal.AllocHGlobal(16);
        try
        {
            using (var stream = new NativeDataStream(pointer, 16, false, true))
            {
                Assert.False(stream.CanRead);
                Assert.True(stream.CanWrite);
                stream.WriteRange(new[] { 10, 20, 30, 40 });
                Assert.Throws<NotSupportedException>(() => stream.Read<int>());
                Assert.Throws<NotSupportedException>(() => stream.Write(99));
            }
            using (var stream = new NativeDataStream(pointer, 16, true, false))
            {
                Assert.Equal(new[] { 10, 20, 30, 40 }, stream.ReadRange<int>(4));
                Assert.Throws<EndOfStreamException>(() => stream.Read<int>());
                Assert.Throws<NotSupportedException>(() => stream.Write(99));
            }
            Assert.Equal(10, Marshal.ReadInt32(pointer));
        }
        finally { Marshal.FreeHGlobal(pointer); }
    }
}
