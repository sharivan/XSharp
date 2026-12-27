using System.Buffers.Binary;

namespace XSharp.Gameplay.X2;

/// <summary>
/// Scratch for one X2 camera search, after the current actor pass. The
/// mask includes inactive slots with a nonzero second header byte. New
/// links are immediately visible to the other columns in the same search.
/// </summary>
public sealed class X2TriggerPlacementBuffer(ushort occupiedSlots)
{
    private List<X2GraphicsTrigger>? added;

    public ushort OccupiedSlots { get; private set; } = occupiedSlots;
    public IReadOnlyList<X2GraphicsTrigger> Added => added is null ? Array.Empty<X2GraphicsTrigger>() : added;

    internal bool Owns(ushort address)
    {
        if (added != null)
            foreach (var actor in added)
                if (actor.PlacementAddress == address)
                    return true;
        return false;
    }

    internal int Allocate(ReadOnlySpan<byte> bank, int pos, ushort address)
    {
        // $DD34..DD57 uses the low nibble for $DA70's allocation table.
        if ((bank[pos] & 15) != 2)
            throw new NotSupportedException("This X2 camera event uses a different actor pool.");
        int clocks = 512 + 68 + 46;
        for (byte slot = 0; slot < 16; slot++)
        {
            // $DACB scans $1D18..1E17 in 16-byte steps using a word load.
            if ((OccupiedSlots & (1 << slot)) != 0)
            {
                clocks += 174;
                continue;
            }
            byte id = bank[pos + 3];
            if (id is not (0x15 or 0x17 or 0x18 or 0x1A))
                throw new NotSupportedException("This X2 trigger needs another startup routine.");
            // $DD57..DD98 links the placement and writes packed coordinates.
            // $01:FD39 establishes the side on the following actor pass.
            ushort x = (ushort) (BinaryPrimitives.ReadUInt16LittleEndian(bank[(pos + 5)..]) & 0x1FFF);
            ushort y = BinaryPrimitives.ReadUInt16LittleEndian(bank[(pos + 1)..]);
            OccupiedSlots |= (ushort) (1 << slot);
            added ??= [];
            added.Add(new(id, bank[pos + 4], 0, 0, x, y, true, address, slot));
            return clocks + 68 + 66 + 960 + 50;
        }
        // $DADE falls through, $DD55 takes the opposite branch.
        return clocks + 82 + 50;
    }
}
