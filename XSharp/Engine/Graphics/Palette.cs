using System;

using XSharp.Graphics;
using XSharp.Serialization;

namespace XSharp.Engine.Graphics;

public abstract class Palette : IDisposable, ISerializable
{
    protected internal string name;

    public int Index
    {
        get;
        protected set;
    }

    public string Name
    {
        get => name;
        set => BaseEngine.Engine.UpdatePaletteName(this, value);
    }

    public ITexture Texture
    {
        get;
        protected set;
    }

    /// <summary>Original colors for a palette with fixed lighting already baked in.</summary>
    public Palette UnshadedSource { get; set; }

    public int Width => Texture.Width;

    public int Height => Texture.Height;

    public int Count
    {
        get;
        protected set;
    } = 0;

    public int Capacity => Width * Height;

    protected Palette()
    {
    }

    protected Palette(ISerializer serializer)
    {
        Deserialize(serializer);
    }

    public void Deserialize(ISerializer serializer)
    {
        name = serializer.ReadString();
        Index = serializer.ReadInt();

        Count = serializer.ReadInt();
        var colors = new Color[Count];
        for (int i = 0; i < Count; i++)
        {
            int raw = serializer.ReadInt();
            var color = new Color(raw);
            colors[i] = color;
        }

        BaseEngine.Engine.PrecachePalette(name, colors, Count);
    }

    protected abstract void SerializeContent(ISerializer serializer);

    public void Serialize(ISerializer serializer)
    {
        serializer.WriteString(name);
        serializer.WriteInt(Index);

        serializer.WriteInt(Count);
        SerializeContent(serializer);
    }

    public void Dispose()
    {
        Texture?.Dispose();
        GC.SuppressFinalize(this);
    }

    public int LookupColor(Color color)
    {
        return LookupColor(color, 0, 256);
    }

    public abstract int LookupColor(Color color, int start, int count);

    public abstract Color GetColor(int index);

    public virtual long ContentRevision { get; protected set; }

    public virtual void CopyColors(Span<Color> destination)
    {
        if (destination.Length > Capacity) throw new ArgumentOutOfRangeException(nameof(destination));
        for (int i = 0; i < destination.Length; i++) destination[i] = GetColor(i);
    }

    public abstract void SetColor(ITexture palette, int index, Color color);

    // A resource switch can return to this same object between two actor ticks.
    internal int LevelColorRevision { get; private set; }

    internal void RestoreLevelColors(ReadOnlySpan<Color> colors, int count)
    {
        SetColors(0, colors);
        Count = count;
        LevelColorRevision++;
    }

    public virtual void SetColors(int first, ReadOnlySpan<Color> colors)
    {
        if (first < 0 || first > Capacity - colors.Length) throw new ArgumentOutOfRangeException(nameof(first));
        for (int i = 0; i < colors.Length; i++) SetColor(Texture, first + i, colors[i]);
    }
}
