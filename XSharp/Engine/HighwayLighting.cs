using System;
using System.Linq;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Graphics.Snes;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // Private render targets never enter the named palette table, save states
    // or asset packages. Keep the foreground separate from the four OBJ banks.
    private VileCountdown countdown;
    private HighwayPalette escapeForeground, escapeBackground;
    private HighwayLight highwayLight;
    private PowerPlantLight[] plantLights = [];
    internal ReadOnlySpan<PowerPlantLight> PowerPlantLights => plantLights;
    private HighwayPalette plantForeground, plantBackground;
    private HighwayPalette[] highwayPalettes;
    private int? highwayIntensity;
    internal Palette RenderForegroundPalette { get; private set; }

    private void PrepareHighwayLighting()
    {
        DisposeHighwayLighting();
        countdown = Entities.OfType<VileCountdown>().FirstOrDefault(digit => !digit.IsTens);
        if (countdown != null)
        {
            HighwayPalette CreateEscapePalette(string name) => new(CreatePalette(
                CreateEmptyTexture(256, 1, Format.A8R8G8B8), -1, name, 256), escape: VileTimerData);
            escapeForeground = CreateEscapePalette("Fortress foreground");
            escapeBackground = CreateEscapePalette("Fortress background");
        }
        highwayLight = Entities.OfType<HighwayLight>().FirstOrDefault(light => !IsInterfaceEntity(light));
        plantLights = Entities.OfType<PowerPlantLight>().Where(light => !IsInterfaceEntity(light)).ToArray();
        if (plantLights.Length != 0)
        {
            HighwayPalette CreateLightPalette(string name) => new(CreatePalette(
                CreateEmptyTexture(256, 1, Format.A8R8G8B8), -1, name, 256), neutral: true);
            plantForeground = CreateLightPalette("Power plant foreground");
            plantBackground = CreateLightPalette("Power plant background");
        }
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
        countdown = null;
        escapeForeground?.Target.Dispose();
        escapeBackground?.Target.Dispose();
        escapeForeground = escapeBackground = null;
        plantLights = [];
        plantForeground?.Target.Dispose();
        plantBackground?.Target.Dispose();
        plantForeground = plantBackground = null;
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
        if (countdown is { Alive: true, MarkedToRemove: false, PaletteSteps: > 0 })
        {
            if (ForegroundPalette != null) RenderForegroundPalette = escapeForeground.Apply(ForegroundPalette, countdown.PaletteSteps);
            if (BackgroundPalette != null) RenderBackgroundPalette = escapeBackground.Apply(BackgroundPalette, countdown.PaletteSteps);
        }
        // CGADSUB $AF subtracts the same five-bit value from all three
        // channels on the tile planes. OBJ palettes and the HUD are unaffected.
        foreach (var light in plantLights)
        {
            int amount = light.Subtraction;
            if (amount == 0) continue;
            if (ForegroundPalette != null) RenderForegroundPalette = plantForeground.Apply(ForegroundPalette, amount);
            if (BackgroundPalette != null) RenderBackgroundPalette = plantBackground.Apply(BackgroundPalette, amount);
            break;
        }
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

    internal sealed class HighwayPalette(Palette target, bool neutral = false, CountdownData escape = null)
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
            if (escape != null)
            {
                original.CopyTo(colors);
                escape.Tint(colors, level);
            }
            else for (int i = 0; i < colors.Length; i++)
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
