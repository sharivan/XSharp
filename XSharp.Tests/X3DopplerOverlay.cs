using System.Security.Cryptography;
using XSharp.Graphics;
using Xunit;

namespace XSharp.Tests;

// Hash the 5-bit components and a coverage byte, including transparent
// texels. This matches the OBJ and BG3 planes before the HUD is applied.
internal static class X3DopplerOverlay
{
    internal static void AppendPixels(IncrementalHash digest, byte[] image, ITexture? texture)
    {
        Array.Clear(image);
        if (texture != null)
        {
            var data = Assert.IsType<LevelReaderTests.MemoryTexture>(texture);
            Assert.Equal(image.Length, data.Width * data.Height * 4);
            for (int y = 0; y < data.Height; y++)
            for (int x = 0; x < data.Width; x++)
            {
                int src = y * data.Pitch + x * 4;
                if (data.Bytes[src + 3] == 0) continue;
                int dst = (y * data.Width + x) * 4;
                image[dst] = (byte)(data.Bytes[src + 2] >> 3);
                image[dst + 1] = (byte)(data.Bytes[src + 1] >> 3);
                image[dst + 2] = (byte)(data.Bytes[src] >> 3);
                image[dst + 3] = 1;
            }
        }
        digest.AppendData(image);
    }
}
