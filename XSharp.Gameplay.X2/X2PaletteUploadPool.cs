namespace XSharp.Gameplay.X2;

/// <summary>Palette actors within the normal 40-slot small pool.
/// Keep links from camera admission through the duplicate check.
/// Accepted owners may remain outside their activation rectangle.</summary>
internal sealed class X2PaletteUploadPool
{
    private readonly record struct Entry(ushort Link, byte Selector, X2PaletteUploadTask? Task);
    private readonly Entry?[] entries = new Entry?[40];

    internal ushort[] Links => entries.Where(e => e is { Link: not 0 }).Select(e => e!.Value.Link).ToArray();

    internal void Resume(byte slot, ushort link, X2PaletteUploadTask task)
    {
        if (entries[slot].HasValue) throw new InvalidOperationException("Occupied X2 palette slot.");
        entries[slot] = new(link, task.Selector, task);
    }

    internal void Admit(X2PalettePlacement placement, ref ulong occupied)
    {
        byte slot = placement.Slot;
        if (entries[slot].HasValue || (occupied & (1UL << slot)) != 0)
            throw new InvalidOperationException("Occupied X2 palette slot.");
        entries[slot] = new(placement.PlacementAddress, placement.Selector, null);
        occupied |= 1UL << slot;
    }

    internal int Visit(X2GraphicsTransferQueue queue, ReadOnlySpan<byte> bank05, ReadOnlySpan<byte> bank06,
        byte stage, ushort playerX, ushort playerY, byte health, ulong before, ref ulong occupied, Span<int> handlers)
    {
        int count = 0;
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i] is not { } entry) continue;
            if (entry.Task is { } task)
            {
                handlers[count++] = task.Visit(queue, bank05, bank06, stage, playerX, playerY,
                    health).IntrinsicMasterCycles;
                continue;
            }
            // $F1C6 reads surviving earlier headers and untouched later
            // headers. Include deferred siblings admitted in the same scan.
            ulong lower = (1UL << i) - 1;
            ulong live = (occupied & lower) | (before & ~lower);
            ulong matches = 0;
            for (int j = 0; j < entries.Length; j++)
                if (entries[j]?.Selector == entry.Selector) matches |= 1UL << j;
            var setup = X2SmallObjectWorkPlanner.StartPalette(i, live, matches, entry.Link != 0);
            handlers[count++] = setup.IntrinsicMasterCycles;
            if (setup.Retired)
            {
                entries[i] = null;
                occupied &= ~(1UL << i);
            }
            else
                entries[i] = entry with { Task = new(entry.Selector) };
        }
        return count;
    }
}
