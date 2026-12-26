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
    private HighwayPalette[] flashPalettes;
    private int flashSteps;
    private HighwayLight highwayLight;
    private PowerPlantLight[] plantLights = [];
    private X3IntroPulse[] introPulses = [];
    internal ReadOnlySpan<PowerPlantLight> PowerPlantLights => plantLights;
    private HighwayPalette tileForeground, tileBackground;
    private HighwayPalette[] highwayPalettes;
    private int? highwayIntensity;
    internal Palette RenderForegroundPalette { get; private set; }

    private void PrepareHighwayLighting()
    {
        DisposeHighwayLighting();
        if (Entities.OfType<IStagePaletteFlash>().Any())
        {
            // $02:E219/$02:E232 cover CGRAM 16..127 and 192..223.
            flashPalettes = new HighwayPalette[4];
            for (int i = 0; i < flashPalettes.Length; i++)
                flashPalettes[i] = new HighwayPalette(CreatePalette(
                    CreateEmptyTexture(256, 1, Format.A8R8G8B8), -1, $"Stage flash {i}", 256), whiteStart: i < 2 ? 16 : 0);
        }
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
        if (CurrentGame == XSharp.Engine.Content.OriginalGame.X3 && CurrentStage == 0)
            introPulses = Entities.OfType<X3IntroPulse>().Where(pulse => !IsInterfaceEntity(pulse)).ToArray();
        if (plantLights.Length != 0 || introPulses.Length != 0)
        {
            HighwayPalette CreateLightPalette(string name) => new(CreatePalette(
                CreateEmptyTexture(256, 1, Format.A8R8G8B8), -1, name, 256), neutral: true);
            tileForeground = CreateLightPalette("Tile light foreground");
            tileBackground = CreateLightPalette("Tile light background");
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
        if (flashPalettes != null)
            foreach (var entry in flashPalettes) entry?.Target.Dispose();
        flashPalettes = null;
        flashSteps = 0;
        countdown = null;
        escapeForeground?.Target.Dispose();
        escapeBackground?.Target.Dispose();
        escapeForeground = escapeBackground = null;
        plantLights = [];
        introPulses = [];
        tileForeground?.Target.Dispose();
        tileBackground?.Target.Dispose();
        tileForeground = tileBackground = null;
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
        flashSteps = flashPalettes != null && Boss is IStagePaletteFlash flash ? flash.WhiteSteps : 0;
        if (flashSteps > 0)
        {
            if (ForegroundPalette != null) RenderForegroundPalette = flashPalettes[0].Apply(ForegroundPalette, flashSteps);
            if (BackgroundPalette != null) RenderBackgroundPalette = flashPalettes[1].Apply(BackgroundPalette, flashSteps);
        }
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
            if (ForegroundPalette != null) RenderForegroundPalette = tileForeground.Apply(ForegroundPalette, amount);
            if (BackgroundPalette != null) RenderBackgroundPalette = tileBackground.Apply(BackgroundPalette, amount);
            break;
        }
        // X3 $08:8104 writes CGADSUB $83. Only BG1 and BG2 subtract the fixed color.
        foreach (var pulse in introPulses)
        {
            var amount = pulse.Subtraction;
            if (amount == default) continue;
            if (ForegroundPalette != null) RenderForegroundPalette = tileForeground.Apply(ForegroundPalette, amount);
            if (BackgroundPalette != null) RenderBackgroundPalette = tileBackground.Apply(BackgroundPalette, amount);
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
        if (flashSteps > 0 && source != null && sprite.OriginalObjectPalette is 4 or 5)
            return flashPalettes[sprite.OriginalObjectPalette.Value - 2].Apply(source, flashSteps);
        if (!highwayIntensity.HasValue || source == null || sprite.OriginalObjectPalette is not byte bank ||
            bank < 4 || bank > 7)
            return source;

        // Legacy maps may provide a pre-darkened palette. Always start from
        // the unmodified colors, including when leaving the shaded region.
        return highwayPalettes[bank - 3].Apply(source.UnshadedSource ?? source, highwayIntensity.Value);
    }

    internal sealed class HighwayPalette(Palette target, bool neutral = false, CountdownData escape = null, int whiteStart = -1)
    {
        internal Palette Target { get; } = target;
        private readonly Color[] original = new Color[256];
        private Palette source;
        private long revision;
        private (int Red, int Green, int Blue) intensity;

        internal Palette Apply(Palette palette, int level) =>
            Apply(palette, (level, level, neutral ? level : level >> 1));

        internal Palette Apply(Palette palette, (int Red, int Green, int Blue) amount)
        {
            if (amount == default)
                return palette;

            if (source != palette || revision != palette.ContentRevision)
            {
                int length = System.Math.Min(original.Length, palette.Capacity);
                palette.CopyColors(original.AsSpan(0, length));
                original.AsSpan(length).Clear();
                source = palette;
                revision = palette.ContentRevision;
                intensity = default;
            }
            if (amount == intensity)
                return Target;

            Span<Color> colors = stackalloc Color[256];
            if (whiteStart >= 0)
            {
                original.CopyTo(colors);
                StagePaletteFlash.Apply(colors.Slice(whiteStart, whiteStart == 0 ? 16 : 112), amount.Red);
            }
            else if (escape != null)
            {
                original.CopyTo(colors);
                escape.Tint(colors, amount.Red);
            }
            else for (int i = 0; i < colors.Length; i++)
            {
                var color = original[i];
                if (color.A != 0)
                {
                    uint rgb = SnesTileRenderer.SubtractFixedColor((uint)color.ToBgra(), amount.Red, amount.Green, amount.Blue);
                    color = Color.FromBgra((rgb & 0xFFFFFF) | ((uint)color.A << 24));
                }
                colors[i] = color;
            }
            Target.SetColors(0, colors);
            intensity = amount;
            return Target;
        }
    }
}
