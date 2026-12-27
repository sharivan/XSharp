using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Graphics;

namespace XSharp.Engine;

// The active level palettes are mutable. Replaying only the current program
// frames loses colors left behind by stopped, gated or overlapping writers.
internal sealed record LevelPaletteSnapshot(LevelPaletteSnapshot.Bank Foreground, LevelPaletteSnapshot.Bank Background,
    Dictionary<string, LevelPaletteSnapshot.Bank> MenuPalettes = null)
{
    internal const string Extension = "xsharp-level-palettes:v1";

    // A running X2 defeat restores the pre-effect colors even if an active
    // tile program has updated the live palette since the first flash.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int[] X2DefeatTiles { get; init; }

    internal sealed record Bank(string Name, int Count, int[] Colors, int[] CurrentPrograms)
    {
        internal static Bank Capture(BaseEngine engine, Palette palette, bool background)
        {
            if (palette?.Texture == null) return null;

            // Copy every addressable bank, including animated entries past Count.
            var colors = new Color[palette.Capacity];
            palette.CopyColors(colors);
            // A held program must not overwrite a later writer on the first tick.
            // A resource switch pending at save time must still force a rebind.
            int[] current = engine.Entities.OfType<PaletteAnimation>()
                .Where(animation => animation.IsPaletteCurrent(palette, background))
                .Select(animation => animation.Index).ToArray();
            return new(palette.Name, palette.Count, Array.ConvertAll(colors, color => color.ToBgra()), current);
        }

        internal void Check(BaseEngine engine, Palette palette)
        {
            if (palette?.Texture == null || Name != palette.Name || Colors == null ||
                Colors.Length != palette.Capacity || Count < 0 || Count > Colors.Length ||
                CurrentPrograms == null || CurrentPrograms.Length > engine.Entities.Items.Count ||
                CurrentPrograms.Any(id => (uint)id >= (uint)engine.Entities.Items.Count))
                throw new InvalidDataException("Level palette does not match the active resource state.");
        }

        internal void Apply(BaseEngine engine, Palette palette, bool background)
        {
            palette.RestoreLevelColors(Array.ConvertAll(Colors, Color.FromBgra), Count);
            foreach (int id in CurrentPrograms)
                if (engine.Entities[id] is PaletteAnimation animation)
                    animation.BindRestoredPalette(palette, background);
        }
    }

    internal static LevelPaletteSnapshot Capture(BaseEngine engine)
    {
        var foreground = Bank.Capture(engine, engine.ForegroundPalette, false);
        var background = ReferenceEquals(engine.ForegroundPalette, engine.BackgroundPalette)
            ? null : Bank.Capture(engine, engine.BackgroundPalette, true);
        // A palette can be shared by multiple layouts. Restoring it twice
        // would invalidate the first binding and rerun held animation frames.
        var menus = engine.MenuLayouts.Where(menu => menu.AnimationPalette?.Texture != null)
            .DistinctBy(menu => menu.AnimationPalette, ReferenceEqualityComparer.Instance)
            .ToDictionary(menu => menu.Name, menu => Bank.Capture(engine, menu.AnimationPalette, false));
        return foreground == null && background == null && menus.Count == 0 ? null
            : new(foreground, background, menus.Count == 0 ? null : menus)
            {
                X2DefeatTiles = engine.CaptureX2DefeatTiles()
            };
    }

    internal bool Matches(Palette foreground, Palette background)
    {
        if (ReferenceEquals(foreground, background)) background = null;
        return SameBank(Foreground, foreground) && SameBank(Background, background);

        static bool SameBank(Bank bank, Palette palette) =>
            bank == null ? palette?.Texture == null : palette?.Texture != null && bank.Name == palette.Name;
    }

    internal void Check(BaseEngine engine, Palette foreground, Palette background)
    {
        if (!Matches(foreground, background))
            throw new InvalidDataException("Level palette pair does not match the active resource state.");
        if (X2DefeatTiles != null && X2DefeatTiles.Length != 256)
            throw new InvalidDataException("Invalid X2 defeat palette snapshot.");
        Foreground?.Check(engine, foreground);
        Background?.Check(engine, background);
        if (MenuPalettes == null) return;
        var palettes = engine.MenuLayouts.ToDictionary(menu => menu.Name, menu => menu.AnimationPalette);
        var seen = new HashSet<Palette>(ReferenceEqualityComparer.Instance);
        foreach (var (name, bank) in MenuPalettes)
        {
            var palette = palettes.GetValueOrDefault(name);
            if (bank == null || palette == null || ReferenceEquals(palette, foreground) ||
                ReferenceEquals(palette, background) || !seen.Add(palette))
                throw new InvalidDataException("Menu palette does not match the active layout.");
            bank.Check(engine, palette);
        }
    }

    internal void Apply(BaseEngine engine)
    {
        if (!Matches(engine.ForegroundPalette, engine.BackgroundPalette))
            engine.RestoreInventoryPalette(this);
        Check(engine, engine.ForegroundPalette, engine.BackgroundPalette);
        Foreground?.Apply(engine, engine.ForegroundPalette, false);
        Background?.Apply(engine, engine.BackgroundPalette, true);
        if (MenuPalettes != null)
            foreach (var menu in engine.MenuLayouts)
                if (MenuPalettes.TryGetValue(menu.Name, out var bank))
                    bank.Apply(engine, menu.AnimationPalette, false);
    }

    internal string Serialize() => JsonSerializer.Serialize(this);

    internal static LevelPaletteSnapshot Read(string payload)
    {
        try
        {
            var state = JsonSerializer.Deserialize<LevelPaletteSnapshot>(payload);
            if (state?.Foreground == null && state?.Background == null && state?.MenuPalettes is not { Count: > 0 })
                throw new InvalidDataException("Missing level palettes.");
            return state;
        }
        catch (JsonException error)
        {
            throw new InvalidDataException("Invalid level palette snapshot.", error);
        }
    }
}
