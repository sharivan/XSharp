using System;
using System.Linq;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Graphics.Snes;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // Private render targets never enter the named palette table, save states
    // or asset packages. Keep the foreground separate from the four OBJ banks.
    private HighwayLight highwayLight;
    private HighwayPalette[] highwayPalettes;
    private int? highwayIntensity;
    internal Palette RenderForegroundPalette { get; private set; }

    private void PrepareHighwayLighting()
    {
        DisposeHighwayLighting();
        highwayLight = Entities.OfType<HighwayLight>().FirstOrDefault(light => !IsInterfaceEntity(light));
        if (highwayLight == null)
            return;

        highwayPalettes = new HighwayPalette[5];
        for (int i = 0; i < highwayPalettes.Length; i++)
        {
            var texture = CreateEmptyTexture(256, 1, Format.A8R8G8B8);
            highwayPalettes[i] = new HighwayPalette(CreatePalette(texture, -1, $"Highway light {i}", 256));
        }
    }

    private void DisposeHighwayLighting()
    {
        highwayLight = null;
        if (highwayPalettes == null)
            return;
        foreach (var entry in highwayPalettes)
            entry?.Target.Dispose();
        highwayPalettes = null;
    }

    internal void EndHighwayOpening() => highwayLight?.EndOpening();

    private void BeginHighwayLighting()
    {
        if (highwayLight is not { Enabled: true, Alive: true, MarkedToRemove: false } || IsInterfaceEntity(highwayLight))
            return;

        int level = highwayLight.Control.Level;
        highwayIntensity = level;
        if (level != 0 && ForegroundPalette != null)
            RenderForegroundPalette = highwayPalettes[0].Apply(ForegroundPalette, level);
    }

    internal Palette WorldSpritePalette(Sprite sprite)
    {
        var source = sprite.Palette;
        if (!highwayIntensity.HasValue || source == null || sprite.OriginalObjectPalette is not byte bank ||
            bank < 4 || bank > 7)
            return source;

        // Legacy maps may provide a pre-darkened palette. Always start from
        // the unmodified colors, including when leaving the shaded region.
        return highwayPalettes[bank - 3].Apply(source.UnshadedSource ?? source, highwayIntensity.Value);
    }

    internal sealed class HighwayPalette(Palette target, bool neutral = false)
    {
        internal Palette Target { get; } = target;
        private readonly Color[] original = new Color[256];
        private Palette source;
        private long revision;
        private int intensity;

        internal Palette Apply(Palette palette, int level)
        {
            if (level == 0)
                return palette;

            if (source != palette || revision != palette.ContentRevision)
            {
                int length = System.Math.Min(original.Length, palette.Capacity);
                palette.CopyColors(original.AsSpan(0, length));
                original.AsSpan(length).Clear();
                source = palette;
                revision = palette.ContentRevision;
                intensity = 0;
            }
            if (level == intensity)
                return Target;

            Span<Color> colors = stackalloc Color[256];
            for (int i = 0; i < colors.Length; i++)
            {
                var color = original[i];
                if (color.A != 0)
                {
                    uint rgb = SnesTileRenderer.SubtractFixedColor((uint)color.ToBgra(), level, level, neutral ? level : level >> 1);
                    color = Color.FromBgra((rgb & 0xFFFFFF) | ((uint)color.A << 24));
                }
                colors[i] = color;
            }
            Target.SetColors(0, colors);
            intensity = level;
            return Target;
        }
    }
}
