using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X2;

/// <summary>One linked $33 placement. The camera search assigns the
/// slot, the next small-object pass arms the task, and only a following
/// pass can request its first transfer.</summary>
internal sealed class X2EntryPalette
{
    private readonly ushort firstInstruction;
    private readonly byte colors;
    private readonly Box gate;
    private readonly byte[] durations;
    private readonly byte destination;
    private bool armed;

    internal X2PalettePlacement Placement { get; }
    internal X2PaletteUploadTask Task { get; }
    internal ulong Occupied => 1UL << Placement.Slot;

    internal static X2EntryPalette? Read(BaseEngine engine, byte stage, X2PalettePlacement placement)
    {
        if (stage != 1 || placement.Selector != 0x20) return null;
        PaletteAnimation? match = null;
        foreach (var actor in engine.Entities.OfType<PaletteAnimation>())
        {
            if (actor.Origin.X != placement.X || actor.Origin.Y != placement.Y ||
                actor.Program != "animations/palette-20.json") continue;
            if (match != null) return null;
            match = actor;
        }
        if (match is not { GateByCamera: false, InitializeImmediately: false, InitialDelay: 0, HorizontalStep: 0 } ||
            !engine.CurrentLevelPackage.Entries.TryGetValue(match.Program, out var program) ||
            program.Deserialize<PaletteAnimationData>() is not { } data)
            return null;
        return new(placement, match.ActivationBounds, data);
    }

    internal X2EntryPalette(X2PalettePlacement placement, Box gate, PaletteAnimationData data)
    {
        bool field = placement.Selector == 0x1C;
        firstInstruction = field ? (ushort)0x80F0 : (ushort)0x8128;
        colors = field ? (byte)3 : (byte)4;
        if (!field && placement.Selector != 0x20 || placement.Slot >= 40 ||
            data.LoopFrame != 0 || data.Frames.Length != (field ? 4 : 6) || data.FirstColor is < 0 or > 127 ||
            data.Frames.Any(f => f.Duration is < 1 or > 255 || f.Colors.Length != colors))
            throw new NotSupportedException("Expected the X2 entrance palette program.");
        Task = new(placement.Selector);
        Placement = placement;
        this.gate = gate;
        durations = data.Frames.Select(frame => (byte)frame.Duration).ToArray();
        destination = (byte)(data.FirstColor * 2);
    }

    internal X2PaletteGate Gate(ushort x, ushort y, byte health)
    {
        if ((health & 127) == 0) return X2PaletteGate.NoHealth;
        if (x < gate.Left) return X2PaletteGate.BelowX;
        if (x >= gate.Right) return X2PaletteGate.AboveX;
        if (y < gate.Top) return X2PaletteGate.BelowY;
        if (y >= gate.Bottom) return X2PaletteGate.AboveY;
        return X2PaletteGate.Open;
    }

    internal X2PaletteFrame Next(ushort instruction)
    {
        // $05:80EE and $05:8126. The latter reuses two earlier
        // rows. Addresses retain the indexed page-crossing costs only.
        ReadOnlySpan<ushort> sources = Placement.Selector == 0x1C
            ? [0xE9F4, 0xE9FA, 0xEA00, 0xEA06]
            : [0xEA46, 0xEA4E, 0xEA56, 0xEA5E, 0xEA56, 0xEA4E];
        int index = instruction == 0 ? 0 : 1 + (instruction - firstInstruction) / 3;
        bool loop = index == durations.Length;
        if (loop) index = 0;
        return new((ushort)(firstInstruction + index * 3), sources[index], durations[index], destination, colors, loop);
    }

    internal int Visit(X2GraphicsTransferQueue queue, ushort x, ushort y, byte health)
    {
        if (armed) return Task.Visit(queue, this, x, y, health).IntrinsicMasterCycles;
        armed = true;
        return X2SmallObjectWorkPlanner.StartPalette(Placement.Slot, Occupied, linked: true).IntrinsicMasterCycles;
    }
}
