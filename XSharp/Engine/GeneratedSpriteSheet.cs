using System.Runtime.InteropServices;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal void CreateGeneratedSpriteSheet(string name, int count, int size, System.Func<int, int, int, int> pixel)
    {
        int rows = (count + 7) / 8;
        var sheet = CreateSpriteSheet(name, true, true);
        var texture = CreateAtlasSource(size * 8, size * rows);
        sheet.CurrentTexture = texture;
        try
        {
            var rect = texture.LockRectangle();
            try
            {
                int[] pixels = new int[size * 8];
                for (int y = 0; y < size * rows; y++)
                {
                    for (int x = 0; x < pixels.Length; x++)
                        pixels[x] = pixel(y / size * 8 + x / size, x % size - size / 2, y % size - size / 2);
                    Marshal.Copy(pixels, 0, rect.DataPointer + y * rect.Pitch, pixels.Length);
                }
            }
            finally { texture.UnlockRectangle(); }
            var sequence = sheet.AddFrameSquence("Original");
            for (int i = 0; i < count; i++)
                sequence.AddFrame(i % 8 * size, i / 8 * size, size, size, 1, i == 0);
        }
        finally { sheet.ReleaseCurrentTexture(); }
    }
}
