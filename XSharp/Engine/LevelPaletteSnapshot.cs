using System;
using System.IO;
using System.Linq;
using System.Text.Json;

using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Graphics;

namespace XSharp.Engine;

// The active level palettes are mutable. Replaying only the current program
// frames loses colors left behind by stopped, gated or overlapping writers.
internal sealed record LevelPaletteSnapshot(LevelPaletteSnapshot.Bank Foreground, LevelPaletteSnapshot.Bank Background)
{
    internal const string Extension = "xsharp-level-palettes:v1";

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
        return foreground == null && background == null ? null : new(foreground, background);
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
        Foreground?.Check(engine, foreground);
        Background?.Check(engine, background);
    }

    internal void Apply(BaseEngine engine)
    {
        if (!Matches(engine.ForegroundPalette, engine.BackgroundPalette))
            engine.RestoreInventoryPalette(this);
        Check(engine, engine.ForegroundPalette, engine.BackgroundPalette);
        Foreground?.Apply(engine, engine.ForegroundPalette, false);
        Background?.Apply(engine, engine.BackgroundPalette, true);
    }

    internal string Serialize() => JsonSerializer.Serialize(this);

    internal static LevelPaletteSnapshot Read(string payload)
    {
        try
        {
            var state = JsonSerializer.Deserialize<LevelPaletteSnapshot>(payload);
            if (state?.Foreground == null && state?.Background == null)
                throw new InvalidDataException("Missing level palettes.");
            return state;
        }
        catch (JsonException error)
        {
            throw new InvalidDataException("Invalid level palette snapshot.", error);
        }
    }
}
