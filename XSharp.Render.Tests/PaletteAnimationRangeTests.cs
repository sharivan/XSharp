using System.Runtime.InteropServices;
using XSharp.Graphics;
using XSharp.Rendering;
using Xunit;
using Color = XSharp.Graphics.Color;

namespace XSharp.Render.Tests;

public partial class RenderTests
{
    [Theory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void AnimatedPaletteRangeUpdatesRenderedPixelsWithoutChangingNeighborBanks(string driver)
    {
        WithDevice(driver, device =>
        {
            using var texture = device.CreateTexture(2, 1, Format.L8);
            var memory = texture.LockRectangle(); Marshal.Copy(new byte[] { 49, 65 }, 0, memory.DataPointer, 2); texture.UnlockRectangle();
            using var colors = device.CreateTexture(256, 1);
            using var palette = new SdlPalette(colors, 0, "animated-range", 128);
            palette.SetColor(colors, 65, Color.Blue);
            long reads = device.RenderTargetReadbackCount;
            foreach (var color in new[] { Color.Red, Color.Green, Color.Yellow })
            {
                palette.SetColors(49, new[] { color, Color.White });
                device.Clear(Color.Black); device.Draw(texture, Quad(Color.White), palette);
                int[] pixels = device.ReadPixels(32, 32);
                Assert.Equal(color.ToBgra(), pixels[8 * 32 + 4]);
                Assert.Equal(Color.Blue.ToBgra(), pixels[8 * 32 + 28]);
            }
            Assert.Equal(reads, device.RenderTargetReadbackCount);
        });
    }
}
