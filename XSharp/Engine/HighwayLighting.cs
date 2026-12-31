using System;
using System.Linq;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Graphics;
using XSharp.Engine.World;
using XSharp.Graphics;
using XSharp.Graphics.Snes;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // Private render targets never enter the named palette table, save states
    // or asset packages. Keep the foreground separate from the four OBJ banks.
    private VileCountdown countdown;
    private HighwayPalette escapeForeground, escapeBackground;
    private Palette displayedFront, displayedBack;
    private long paletteWriteFrame = -1;
    private HighwayPalette[] flashPalettes;
    private StagePaletteFlashStep stageFlash;
    private HighwayPalette[] x2DefeatPalettes;
    private Palette defeatEffects;
    private bool usingDefeatEffects;
    private Sprite x2DefeatOwner;
    private Sprite[] roomDefeatSources = [];
    private int x2DefeatCount;
    private X2DefeatPalette? x2ActorTint;
    private HighwayLight highwayLight;
    private PowerPlantLight[] plantLights = [];
    private X3IntroPulse[] introPulses = [];
    internal ReadOnlySpan<PowerPlantLight> PowerPlantLights => plantLights;
    private HighwayPalette tileForeground, tileBackground, additiveBackground;
    private HighwayPalette[] highwayPalettes;
    private int? highwayIntensity;
    internal Palette RenderForegroundPalette { get; private set; }

    private void PrepareHighwayLighting()
    {
        DisposeHighwayLighting();
        if (SupportsSnesColorComposition && CurrentGame == XSharp.Engine.Content.OriginalGame.X3 &&
            customLevel?.NativePaletteWrites == true)
        {
            displayedFront = CreatePalette(CreateEmptyTexture(256, 1, Format.A8R8G8B8), -1, "Displayed foreground", 256);
            displayedBack = CreatePalette(CreateEmptyTexture(256, 1, Format.A8R8G8B8), -1, "Displayed background", 256);
        }
        roomDefeatSources = Entities.OfType<Sprite>().Where(sprite => sprite is IX3RoomDefeatSource).ToArray();
        if (roomDefeatSources.Length != 0 || Entities.OfType<Boss>().Any(boss => boss.UsesX2Defeat || boss.UsesX3Defeat))
        {
            // Both workers load selector $C8 into OBJ2. This fixed bank
            // remains independent of the animated tile and OBJ4-7 ramps.
            defeatEffects = CreatePalette(CreateEmptyTexture(256, 1, Format.A8R8G8B8), -1, "Defeat effects", 256);
            X2DefeatPalette.LoadEffectColors(defeatEffects);

            // Tile planes, four OBJ banks and the boss's combined atlas.
            x2DefeatPalettes = new HighwayPalette[7];
            for (int i = 0; i < x2DefeatPalettes.Length; i++)
                x2DefeatPalettes[i] = new HighwayPalette(CreatePalette(
                    CreateEmptyTexture(256, 1, Format.A8R8G8B8), -1, $"Boss defeat {i}", 256));
        }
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
        displayedFront?.Dispose();
        displayedBack?.Dispose();
        displayedFront = displayedBack = null;
        paletteWriteFrame = -1;
        if (x2DefeatPalettes != null)
            foreach (var entry in x2DefeatPalettes) entry?.Target.Dispose();
        x2DefeatPalettes = null;
        defeatEffects?.Dispose();
        defeatEffects = null;
        usingDefeatEffects = false;
        roomDefeatSources = [];
        x2DefeatOwner = null;
        x2ActorTint = default;
        if (flashPalettes != null)
            foreach (var entry in flashPalettes) entry?.Target.Dispose();
        flashPalettes = null;
        stageFlash = default;
        countdown = null;
        escapeForeground?.Target.Dispose();
        escapeBackground?.Target.Dispose();
        escapeForeground = escapeBackground = null;
        plantLights = [];
        introPulses = [];
        additiveBackground?.Target.Dispose();
        additiveBackground = null;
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

    // X3 $00:B67A writes to $0300 after this frame's video upload. Keep
    // the pre-write colors even if another selector reuses the same bank.
    // The logical palettes remain writable for scripts and animation clocks.
    internal void PreserveDisplayedMapColors(Palette front, Palette back)
    {
        if (displayedFront == null || paletteWriteFrame == FrameCounter) return;
        Span<Color> colors = stackalloc Color[256];
        front.CopyColors(colors);
        displayedFront.SetColors(0, colors);
        if (back != front) back.CopyColors(colors);
        displayedBack.SetColors(0, colors);
        paletteWriteFrame = FrameCounter;
    }

    private void BeginHighwayLighting()
    {
        // A redraw of a frozen stage does not advance the video upload.
        if (paletteWriteFrame == FrameCounter)
        {
            RenderForegroundPalette = displayedFront;
            RenderBackgroundPalette = displayedBack;
        }
        if (x2DefeatPalettes != null)
            BeginX2DefeatPalette();
        if (BackgroundPalette != null && Boss is IBackgroundScrollSource { ControlsBackground: true,
            BackgroundVisible: true } owner && owner.BackgroundAddition != default && BackgroundLayout.FindScroll() == owner)
        {
            additiveBackground ??= new HighwayPalette(CreatePalette(
                CreateEmptyTexture(256, 1, Format.A8R8G8B8), -1, "BG2 fixed color", 256), additive: true);
            RenderBackgroundPalette = additiveBackground.Apply(RenderBackgroundPalette ?? BackgroundPalette, owner.BackgroundAddition);
        }
        stageFlash = flashPalettes != null && Boss is IStagePaletteFlash flash ? flash.Flash : default;
        if (stageFlash.Active && stageFlash.Background)
        {
            if (ForegroundPalette != null) RenderForegroundPalette = flashPalettes[0].ApplyFlash(ForegroundPalette, stageFlash);
            if (BackgroundPalette != null) RenderBackgroundPalette = flashPalettes[1].ApplyFlash(BackgroundPalette, stageFlash);
        }
        if (countdown is { Alive: true, MarkedToRemove: false, PaletteSteps: > 0 })
        {
            if (ForegroundPalette != null) RenderForegroundPalette = escapeForeground.Apply(ForegroundPalette, countdown.PaletteSteps);
            if (BackgroundPalette != null) RenderBackgroundPalette = escapeBackground.Apply(BackgroundPalette, countdown.PaletteSteps);
        }
        int foreground = plantWindows.SubtractionFor(SnesColorLayer.Bg1);
        int background = plantWindows.SubtractionFor(SnesColorLayer.Bg2);
        if (foreground != 0 && ForegroundPalette != null)
            RenderForegroundPalette = tileForeground.Apply(ForegroundPalette, foreground);
        if (background != 0 && BackgroundPalette != null)
            RenderBackgroundPalette = tileBackground.Apply(BackgroundPalette, background);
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

    private static bool HasDefeatPalette(Boss boss)
    {
        if (boss == null || !(boss.UsesX2Defeat || boss.UsesX3Defeat)) return false;
        if (boss.Exploding) return true;
        // $05:926F lets Godkarmachine release its room on task count
        // 519. The final +1 still belongs to the release update.
        return boss.Alive && boss.UsesX3Defeat && boss.X3Defeat.ExitFromHide &&
            boss.ExplodingFrameCounter == boss.X3Defeat.ExitVisit;
    }

    // $00:96F6 can be requested by a room enemy even when the
    // stage boss exists but is outside the active camera section.
    private Sprite ActiveDefeatPalette(out int tick)
    {
        if (Boss is { X2FinalPaletteTick: int finalTick } final && final.Alive && !final.MarkedToRemove)
        {
            tick = finalTick;
            return final;
        }
        if (Boss is { } boss && HasDefeatPalette(boss))
        {
            tick = boss.DefeatPaletteTick;
            return boss;
        }
        foreach (var sprite in roomDefeatSources)
        {
            if (sprite.Alive && !sprite.MarkedToRemove &&
                sprite is IX3RoomDefeatSource { DefeatPaletteTick: int count })
            {
                tick = count;
                return sprite;
            }
        }
        tick = -1;
        return null;
    }

    internal int[] CaptureX2DefeatTiles()
    {
        if (x2DefeatOwner == null || x2DefeatOwner != ActiveDefeatPalette(out _))
            return null;
        var saved = new int[256];
        x2DefeatPalettes[0].SaveColors(saved.AsSpan(0, 128));
        x2DefeatPalettes[1].SaveColors(saved.AsSpan(128));
        return saved;
    }

    internal void RestoreX2DefeatTiles(LevelPaletteSnapshot snapshot)
    {
        if (snapshot?.X2DefeatTiles is not { } saved || x2DefeatPalettes == null ||
            ActiveDefeatPalette(out var count) is not { } boss)
            return;
        x2DefeatOwner = boss;
        x2DefeatCount = count;
        if (ForegroundPalette != null) x2DefeatPalettes[0].RestoreColors(ForegroundPalette, saved.AsSpan(0, 128));
        if (BackgroundPalette != null) x2DefeatPalettes[1].RestoreColors(BackgroundPalette, saved.AsSpan(128));
    }

    private void BeginX2DefeatPalette()
    {
        x2ActorTint = default;
        // X3 $00:96F6 uses the same CGRAM ranges and channel operations
        // as X2 $00:93A8. Snapshot only when the palette task actually starts.
        var boss = ActiveDefeatPalette(out var count);
        bool tintScene = boss != null && count >= 0;
        usingDefeatEffects = tintScene || Boss is { Alive: true, MarkedToRemove: false, X2FinalEffectColors: true };
        if (!tintScene || count > 520)
        {
            x2DefeatOwner = null;
            return;
        }

        if (boss != x2DefeatOwner || count < x2DefeatCount)
            foreach (var entry in x2DefeatPalettes) entry.ResetSnapshot();
        x2DefeatOwner = boss;
        x2DefeatCount = count;
        byte stable = boss is Boss { X2FinalPaletteTick: not null } ? (byte) 0xFF : (byte) 0;
        var (tiles, actors) = X2DefeatPalette.At(count, stable);
        x2ActorTint = actors;
        if (ForegroundPalette != null)
            RenderForegroundPalette = x2DefeatPalettes[0].ApplyDefeat(ForegroundPalette, tiles, 128);
        if (BackgroundPalette != null)
            RenderBackgroundPalette = x2DefeatPalettes[1].ApplyDefeat(BackgroundPalette, tiles, 128);
    }

    internal Palette WorldSpritePalette(Sprite sprite)
    {
        var source = sprite.Palette;
        if (usingDefeatEffects && sprite.OriginalObjectPalette == 2 && source != null)
            return defeatEffects;
        if (x2ActorTint is { } tint && source != null)
        {
            if (sprite == x2DefeatOwner)
            {
                // Kurageil moves a BG2 page as a sprite. It keeps the tile
                // colors while upper OBJ banks fade to black.
                if (x2DefeatOwner is Boss { UsesX3BackgroundPage: true })
                    tint = X2DefeatPalette.At(x2DefeatCount).Tiles;
                return x2DefeatPalettes[6].ApplyDefeat(source, tint, 256);
            }
            if (sprite.OriginalObjectPalette is byte obj && obj is >= 4 and <= 7)
                return x2DefeatPalettes[obj - 2].ApplyDefeat(source, tint, 16);
        }
        if (stageFlash.Active && source != null && stageFlash.IncludesObject(sprite.OriginalObjectPalette))
            return flashPalettes[sprite.OriginalObjectPalette.Value - 2].ApplyFlash(source, stageFlash);
        if (!highwayIntensity.HasValue || source == null || sprite.OriginalObjectPalette is not byte bank ||
            bank < 4 || bank > 7)
            return source;

        // Legacy maps may provide a pre-darkened palette. Always start from
        // the unmodified colors, including when leaving the shaded region.
        return highwayPalettes[bank - 3].Apply(source.UnshadedSource ?? source, highwayIntensity.Value);
    }

    internal sealed class HighwayPalette(Palette target, bool neutral = false, CountdownData escape = null, int whiteStart = -1, bool additive = false)
    {
        internal Palette Target { get; } = target;
        private readonly Color[] original = new Color[256];
        private Palette source;
        private long revision;
        private (int Red, int Green, int Blue) intensity;
        private X2DefeatPalette? lastDefeatTint;
        private StagePaletteFlashStep? lastStageFlash;

        internal void ResetSnapshot() => source = null;

        internal void SaveColors(Span<int> colors)
        {
            for (int i = 0; i < colors.Length; i++)
                colors[i] = original[i].ToBgra();
        }

        internal void RestoreColors(Palette palette, ReadOnlySpan<int> colors)
        {
            CopySource(palette);
            for (int i = 0; i < colors.Length; i++)
                original[i] = Color.FromBgra(colors[i]);
            revision = long.MinValue;
            lastDefeatTint = null;
        }

        internal Palette ApplyDefeat(Palette palette, X2DefeatPalette tint, int length)
        {
            // $00:93B7 saves the starting colors once. Animation revisions
            // during this defeat must not change the restoration baseline.
            if (source != palette)
            {
                CopySource(palette);
                lastDefeatTint = default;
            }
            if (tint == default && revision == palette.ContentRevision)
                return palette;
            if (tint != lastDefeatTint)
            {
                Span<Color> colors = stackalloc Color[256];
                original.CopyTo(colors);
                tint.Apply(colors[..length]);
                Target.SetColors(0, colors);
                lastDefeatTint = tint;
            }
            return Target;
        }

        private void CopySource(Palette palette)
        {
            int length = System.Math.Min(original.Length, palette.Capacity);
            palette.CopyColors(original.AsSpan(0, length));
            original.AsSpan(length).Clear();
            source = palette;
            revision = palette.ContentRevision;
        }

        internal static Color AddFixedColor(Color color, (int Red, int Green, int Blue) amount)
        {
            if (color.A == 0 || amount == default) return color;
            int r = System.Math.Min(31, (color.R >> 3) + amount.Red);
            int g = System.Math.Min(31, (color.G >> 3) + amount.Green);
            int b = System.Math.Min(31, (color.B >> 3) + amount.Blue);
            uint rgb = SnesTileRenderer.Color((ushort)(r | g << 5 | b << 10));
            return Color.FromBgra((rgb & 0xFFFFFF) | ((uint)color.A << 24));
        }

        internal Palette ApplyFlash(Palette palette, StagePaletteFlashStep step)
        {
            if (!step.Active || whiteStart != 0 && !step.Background)
                return palette;
            if (source != palette || revision != palette.ContentRevision)
            {
                CopySource(palette);
                lastStageFlash = null;
            }
            if (step == lastStageFlash) return Target;
            // $13:D59F saves BG5..7. $05:97C9 darkens all eight
            // palettes. The two later reveals start at BG1. An OBJ
            // bank always starts at its own first color.
            int first = whiteStart == 0 ? 0 : step.Direction switch
            {
                StagePaletteDirection.FromBlack => 80,
                StagePaletteDirection.ToBlack => 0,
                _ => 16
            };
            Span<Color> colors = stackalloc Color[256];
            original.CopyTo(colors);
            StagePaletteFlash.Apply(colors[first..(whiteStart == 0 ? 16 : 128)], step);
            Target.SetColors(0, colors);
            lastStageFlash = step;
            return Target;
        }

        internal Palette Apply(Palette palette, int level) =>
            Apply(palette, (level, level, neutral ? level : level >> 1));

        internal Palette Apply(Palette palette, (int Red, int Green, int Blue) amount)
        {
            if (whiteStart >= 0)
                return ApplyFlash(palette, new(amount.Red));
            if (amount == default)
                return palette;

            if (source != palette || revision != palette.ContentRevision)
            {
                CopySource(palette);
                intensity = default;
            }
            if (amount == intensity)
                return Target;

            Span<Color> colors = stackalloc Color[256];
            if (escape != null)
            {
                original.CopyTo(colors);
                escape.Tint(colors, amount.Red);
            }
            else for (int i = 0; i < colors.Length; i++)
            {
                var color = original[i];
                if (additive)
                    color = AddFixedColor(color, amount);
                else if (color.A != 0)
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
