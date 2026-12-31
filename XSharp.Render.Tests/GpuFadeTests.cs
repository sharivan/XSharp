using System.Runtime.InteropServices;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Graphics.Snes;
using XSharp.Math.Geometry;
using XSharp.Rendering;
using Xunit;
using Color = XSharp.Graphics.Color;

namespace XSharp.Render.Tests;

public partial class RenderTests
{
    [Theory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void SceneFadesAndNativeBrightnessNeverReadTheSceneBackToTheCpu(string driver)
    {
        WithDevice(driver, device =>
        {
            Assert.True(device.SupportsColorLookup);
            using var source = device.CreateTexture(32, 32, target: true);
            using var destination = device.CreateTexture(32, 32, target: true);
            var original = Enumerable.Range(0, 1024).Select(i =>
                new Color((byte)(i % 256), (byte)((i * 17) % 256), (byte)((i * 31) % 256)).ToBgra()).ToArray();
            var memory = source.LockRectangle(true);
            Marshal.Copy(original, 0, memory.DataPointer, original.Length);
            source.UnlockRectangle();
            source.PrepareSnesBrightness();
            device.SetTarget(destination);
            long reads = device.RenderTargetReadbackCount, converted = device.PixelConversionCount;
            for (int step = 0; step < 16; step++)
            {
                var fade = new FadingControl { FadingColor = new Color(17, 93, 221, 255),
                    FadingLevel = new Vector4(step / 15f, (15 - step) / 15f, step / 30f, 0) };
                device.Draw(source, Quad(Color.White), null, fade);
                var expected = original.Select(p => SdlRenderDevice.Fade(Color.FromBgra(p), fade).ToBgra()).ToArray();
                Assert.Equal(expected, device.ReadPixels(32, 32));
                device.DrawSnesBrightness(source, Quad(Color.White), step);
                var native = original.Select(p => unchecked((uint)p)).ToArray();
                SnesMasterBrightness.Apply(native, step);
                Assert.Equal(native.Select(p => unchecked((int)p)), device.ReadPixels(32, 32));
            }
            var floor = new FadingControl();
            floor.SetRgbMinimum(132);
            // Identical public strengths and colors, different lookup and upload keys.
            var normal = new FadingControl { FadingLevel = floor.FadingLevel, FadingColor = floor.FadingColor };
            foreach (var mode in new[] { normal, floor, normal })
            {
                device.Draw(source, Quad(Color.White), null, mode);
                var pixels = original.Select(p => FadingControl.Apply(Color.FromBgra(p), mode).ToBgra()).ToArray();
                Assert.Equal(pixels, device.ReadPixels(32, 32));
            }
            Assert.Equal(reads, device.RenderTargetReadbackCount);
            Assert.Equal(converted, device.PixelConversionCount);
            device.Draw(source, Quad(Color.White));
            Assert.Equal(original, device.ReadPixels(32, 32));
            device.SetTarget(null);
        });
    }

    [Theory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void LookupRestoresOrdinaryDrawingAndPreservesAlphaAndChangingPalettes(string driver)
    {
        WithDevice(driver, device =>
        {
            using var indexed = device.CreateTexture(1, 1, Format.L8);
            var memory = indexed.LockRectangle(true);
            Marshal.WriteByte(memory.DataPointer, 1); indexed.UnlockRectangle();
            using var colors = device.CreateTexture(256, 1);
            using var palette = new XSharp.Rendering.SdlPalette(colors, 0, "lookup-alpha", 2);
            using var reference = device.CreateTexture(1, 1);
            for (int i=0; i<8; i++)
            {
                var color = new Color((byte)(17+i*29), (byte)(93+i*11), (byte)(221-i*13), (byte)(31+i*29));
                palette.SetColor(colors, 1, color);
                var fade = new FadingControl { FadingColor = new Color(21, 122, 37, 245), FadingLevel = new Vector4(.25f, .5f, .75f, .5f) };
                device.Clear(Color.Transparent);
                device.Draw(indexed, Quad(Color.White), palette, fade);
                var actual = device.ReadPixels(32,32);
                memory = reference.LockRectangle(true);
                Marshal.WriteInt32(memory.DataPointer, SdlRenderDevice.Fade(color,fade).ToBgra()); reference.UnlockRectangle();
                device.Clear(Color.Transparent); device.Draw(reference, Quad(Color.White));
                Assert.Equal(device.ReadPixels(32,32), actual);
                device.Clear(Color.Transparent); device.Draw(indexed, Quad(Color.White), palette);
                memory = reference.LockRectangle(true);
                Marshal.WriteInt32(memory.DataPointer, color.ToBgra()); reference.UnlockRectangle();
                actual = device.ReadPixels(32,32);
                device.Clear(Color.Transparent); device.Draw(reference, Quad(Color.White));
                Assert.Equal(device.ReadPixels(32,32),actual);
            }
        });
    }
}
