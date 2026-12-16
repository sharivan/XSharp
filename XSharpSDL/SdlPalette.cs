using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Serialization;
using Color = XSharp.Graphics.Color;

namespace XSharp.Rendering;

public sealed class SdlPalette : Palette
{
    public override long ContentRevision => Revision;
    internal long Revision => ((SdlTexture) Texture).Revision;

    public SdlPalette(SdlTexture texture, int index, string name, int count)
    {
        if (count < 0 || count > texture.Width * texture.Height || texture.Format != Format.A8R8G8B8)
            throw new ArgumentOutOfRangeException(nameof(count));
        Texture = texture;
        Index = index;
        this.name = name;
        Count = count;
    }

    protected override void SerializeContent(ISerializer serializer)
    {
        for (int i = 0; i < Count; i++)
            serializer.WriteInt(GetColor(i).ToBgra());
    }

    public override int LookupColor(Color color, int start, int count)
    {
        if (start < 0 || count < 0 || start > Capacity - count)
            throw new ArgumentOutOfRangeException(nameof(start));
        for (int i = start; i < start + count; i++)
        {
            if (GetColor(i) == color)
                return i;
        }
        return -1;
    }

    public override unsafe Color GetColor(int index)
    {
        if ((uint) index >= (uint) Capacity)
            throw new ArgumentOutOfRangeException(nameof(index));
        var texture = (SdlTexture) Texture;
        ObjectDisposedException.ThrowIf(texture.Pixels == IntPtr.Zero, this);
        return Color.FromBgra(((int*) texture.Pixels)[index]);
    }

    public override unsafe void SetColor(ITexture palette, int index, Color color)
    {
        if (palette is not SdlTexture texture || texture.Format != Format.A8R8G8B8)
            throw new ArgumentException("The palette requires an SDL color texture.", nameof(palette));
        if ((uint) index >= (uint) (texture.Width * texture.Height))
            throw new ArgumentOutOfRangeException(nameof(index));
        var rectangle = texture.LockRectangle();
        bool modified = false;
        try
        {
            int value = color.ToBgra();
            if (((int*) rectangle.DataPointer)[index] != value)
            {
                ((int*) rectangle.DataPointer)[index] = value;
                modified = true;
            }
        }
        finally
        {
            texture.UnlockRectangle(modified);
        }
    }

    public override unsafe void SetColors(int first, ReadOnlySpan<Color> colors)
    {
        if (first < 0 || first > Capacity - colors.Length) throw new ArgumentOutOfRangeException(nameof(first));
        var texture = (SdlTexture)Texture;
        var rectangle = texture.LockRectangle(); bool modified = false;
        try
        {
            for (int i = 0; i < colors.Length; i++)
            {
                int index = first + i;
                int* pixel = (int*)(rectangle.DataPointer + index / texture.Width * rectangle.Pitch) + index % texture.Width;
                int value = colors[i].ToBgra();
                if (*pixel != value) { *pixel = value; modified = true; }
            }
        }
        finally { texture.UnlockRectangle(modified); }
    }
}
