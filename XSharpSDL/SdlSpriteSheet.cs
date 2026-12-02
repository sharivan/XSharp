using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Color = XSharp.Graphics.Color;

namespace XSharp.Rendering;

internal sealed class SdlSpriteSheet : SpriteSheet
{
    internal SdlSpriteSheet(bool disposeTexture, bool precache) : base(disposeTexture, precache) { }
    internal SdlSpriteSheet(ITexture texture, bool disposeTexture, bool precache) : base(texture, disposeTexture, precache) { }
    internal SdlSpriteSheet(string path, bool precache) : base(path, precache) { }

    public override unsafe Frame AddFrame(Box boundingBox, Box hitbox)
    {
        // Cropping every frame also supports sheets whose source texture is released after precaching.
        int left = (int) boundingBox.Left;
        int top = (int) boundingBox.Top;
        int width = (int) boundingBox.Width;
        int height = (int) boundingBox.Height;
        if (left < 0 || top < 0 || width <= 0 || height <= 0 || left > CurrentTexture.Width - width || top > CurrentTexture.Height - height)
            throw new ArgumentOutOfRangeException(nameof(boundingBox));
        var engine = (SdlEngine) BaseEngine.Engine;
        var format = CurrentPalette != null ? Format.L8 : CurrentTexture.Format;
        var texture = engine.Device.CreateTexture(width, height, format);
        bool success = false;
        try
        {
            var source = CurrentTexture.LockRectangle();
            try
            {
                var dest = texture.LockRectangle();
                try
                {
                    int sourcePixelSize = CurrentTexture.Format == Format.L8 ? 1 : 4;
                    int destPixelSize = format == Format.L8 ? 1 : 4;
                    for (int y = 0; y < height; y++)
                    {
                        var sourceRow = (byte*) source.DataPointer + (top + y) * source.Pitch + left * sourcePixelSize;
                        var destRow = (byte*) dest.DataPointer + y * dest.Pitch;
                        if (CurrentPalette == null || sourcePixelSize == 1)
                        {
                            new ReadOnlySpan<byte>(sourceRow, width * destPixelSize).CopyTo(new Span<byte>(destRow, width * destPixelSize));
                        }
                        else
                        {
                            for (int x = 0; x < width; x++)
                            {
                                var color = Color.FromBgra(((int*) sourceRow)[x]);
                                int index = CurrentPalette.LookupColor(color, 0, CurrentPalette.Count);
                                destRow[x] = (byte) System.Math.Max(0, index);
                            }
                        }
                    }
                }
                finally { texture.UnlockRectangle(); }
            }
            finally { CurrentTexture.UnlockRectangle(); }
            var frame = CreateFrame(frames.Count, boundingBox - boundingBox.Origin, hitbox, texture, true);
            frames.Add(frame);
            success = true;
            return frame;
        }
        finally
        {
            if (!success)
                texture.Dispose();
        }
    }
}
