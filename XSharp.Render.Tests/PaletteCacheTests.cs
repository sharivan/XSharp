using System.Runtime.InteropServices;
using XSharp.Engine;
using XSharp.Graphics;
using XSharp.Rendering;
using XSharp.Math.Geometry;
using Xunit;
using Color = XSharp.Graphics.Color;

namespace XSharp.Render.Tests;

public partial class RenderTests
{
    [Theory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void ScenerySubtractionRefreshesOnLivePaletteWrites(string driver)
    {
        WithDevice(driver, device =>
        {
            using var texture = device.CreateTexture(256, 1);
            using var source = new SdlPalette(texture, 0, "map", 256);
            using var adjusted = device.CreateTexture(256, 1);
            using var destination = new SdlPalette(adjusted, 1, "adjusted", 256);
            var engine = new SceneryHost { BackgroundPalette = source };
            source.SetColors(0, [Color.Transparent, new Color(248, 80, 32, 127)]);
            Assert.Same(destination, engine.SubtractSceneryColors(destination, 8));
            Assert.Equal(Color.Transparent, destination.GetColor(0));
            Assert.Equal(new Color(189, 16, 0, 127), destination.GetColor(1));
            source.SetColor(texture, 1, new Color(8, 248, 0, 255));
            engine.SubtractSceneryColors(destination, 8);
            Assert.Equal(new Color(0, 189, 0, 255), destination.GetColor(1));
            Assert.Same(source, engine.SubtractSceneryColors(destination, 0));
            Assert.Equal(new Color(8, 248, 0, 255), source.GetColor(1));
        });
    }

    private sealed class SceneryHost : SdlEngine
    {
        protected override string RendererDriver => "direct3d11";
    }

    [Theory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void SceneryAddsToExistingColorAndRestoresTextureBlending(string driver)
    {
        WithDevice(driver, device =>
        {
            using var source = device.CreateTexture(1, 1, Format.L8);
            var memory = source.LockRectangle();
            Marshal.WriteByte(memory.DataPointer, 1);
            source.UnlockRectangle();
            using var colors = device.CreateTexture(256, 1);
            using var palette = new SdlPalette(colors, 0, "overlay", 256);
            palette.SetColor(colors, 1, new Color(24, 24, 24, 255));
            device.Clear(new Color(250, 64, 32, 255));
            device.Draw(source, Quad(Color.White), palette, additive: true);
            Assert.Equal(new Color(255, 88, 56, 255).ToBgra(), device.ReadPixels(32, 32)[0]);
            device.Draw(source, Quad(Color.White), palette);
            Assert.Equal(new Color(24, 24, 24, 255).ToBgra(), device.ReadPixels(32, 32)[0]);
            // Buffalo averages the three snow tones and black backdrop with the world.
            foreach (var tone in new Color[] { new(0, 0, 0, 128), new(82, 180, 230, 128), new(41, 98, 172, 128), new(230, 230, 255, 128) })
            {
                palette.SetColor(colors, 1, tone);
                device.Clear(new Color(16, 32, 48, 255));
                device.Draw(source, Quad(Color.White), palette);
                var color = Color.FromBgra(device.ReadPixels(32, 32)[0]);
                Assert.InRange((int)color.R, (tone.R + 16) / 2 - 1, (tone.R + 16) / 2 + 1);
                Assert.InRange((int)color.G, (tone.G + 32) / 2 - 1, (tone.G + 32) / 2 + 1);
                Assert.InRange((int)color.B, (tone.B + 48) / 2 - 1, (tone.B + 48) / 2 + 1);
            }
        });
    }

    [Theory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void IdenticalPaletteWritesDoNotInvalidateTheExpandedAtlas(string driver)
    {
        WithDevice(driver, device =>
        {
            using var source = device.CreateTexture(1, 1, Format.L8);
            var memory = source.LockRectangle(); Marshal.WriteByte(memory.DataPointer, 1); source.UnlockRectangle();
            using var colors = device.CreateTexture(256, 1);
            using var palette = new SdlPalette(colors, 0, "dirty", 256);
            palette.SetColor(colors, 1, Color.Red); long revision = palette.Revision;
            device.Clear(Color.Black); device.Draw(source, Quad(Color.White), palette);
            long converted = device.PixelConversionCount;
            for (int i = 0; i < 20; i++) palette.SetColor(colors, 1, Color.Red);
            // An inactive per-sprite fade is identical to drawing without a fade.
            var inactive = new FadingControl { FadingLevel = Vector4.Zero, FadingColor = Color.White };
            device.Draw(source, Quad(Color.White), palette, inactive);
            Assert.Equal(converted, device.PixelConversionCount);
            Assert.Equal(revision, palette.Revision);
            Assert.Equal(Color.Red.ToBgra(), device.ReadPixels(32, 32)[0]);
            palette.SetColor(colors, 1, Color.Blue); Assert.True(palette.Revision > revision);
            device.Draw(source, Quad(Color.White), palette);
            Assert.Equal(Color.Blue.ToBgra(), device.ReadPixels(32, 32)[0]);
        });
    }
    [Theory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void PaletteLookupPreservesAll256IndicesAndExactFadeRounding(string driver)
    {
        WithDevice(driver, device =>
        {
            using var source = device.CreateTexture(16, 16, Format.L8);
            var memory = source.LockRectangle();
            Marshal.Copy(Enumerable.Range(0, 256).Select(i => (byte)i).ToArray(), 0, memory.DataPointer, 256);
            source.UnlockRectangle();
            using var colors = device.CreateTexture(256, 1);
            using var palette = new SdlPalette(colors, 0, "all-indices", 256);
            for (int i = 0; i < 256; i++) palette.SetColor(colors, i, new Color((byte)i, (byte)(255 - i), (byte)(i ^ 85), (byte)255));
            var fade = new FadingControl { FadingColor = new Color(16, 32, 64, 255), FadingLevel = new Vector4(.25f, .5f, .75f, 0) };
            device.Clear(Color.Black); device.Draw(source, Quad(Color.White), palette, fade);
            var pixels = device.ReadPixels(32, 32);
            for (int i = 0; i < 256; i++)
            {
                var expected = new Color((byte)System.Math.Round(i * .75 + 4), (byte)System.Math.Round((255 - i) * .5 + 16),
                    (byte)System.Math.Round((i ^ 85) * .25 + 48), (byte)255);
                Assert.Equal(expected.ToBgra(), pixels[(i / 16 * 2) * 32 + i % 16 * 2]);
            }
        });
    }
}
