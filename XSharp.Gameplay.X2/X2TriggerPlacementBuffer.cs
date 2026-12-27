using System.Buffers.Binary;

namespace XSharp.Gameplay.X2;

/// <summary>
/// Scratch for one X2 camera search, after the current actor pass. The
/// mask includes inactive slots with a nonzero second header byte. New
/// links are immediately visible to the other columns in the same search.
/// </summary>
public sealed class X2TriggerPlacementBuffer(ushort occupiedSlots, ushort? occupiedEnemies = null)
{
    private List<X2GraphicsTrigger>? added;
    private List<X2ScriverTask>? enemies;

    public ushort? OccupiedEnemies { get; private set; } = occupiedEnemies;
    public IReadOnlyList<X2ScriverTask> AddedEnemies => enemies is null ? Array.Empty<X2ScriverTask>() : enemies;

    public ushort OccupiedSlots { get; private set; } = occupiedSlots;
    public IReadOnlyList<X2GraphicsTrigger> Added => added is null ? Array.Empty<X2GraphicsTrigger>() : added;

    internal void Release(byte slot)
    {
        // $DB4B clears the pool header and placement before $DC50.
        if (slot >= 16 || (OccupiedSlots & (1 << slot)) == 0)
            throw new InvalidOperationException("An X2 trigger retired from an unoccupied slot.");
        OccupiedSlots ^= (ushort) (1 << slot);
    }

    internal bool Owns(ushort address)
    {
        if (added != null)
            foreach (var actor in added)
                if (actor.PlacementAddress == address)
                    return true;
        if (enemies != null)
            foreach (var actor in enemies)
                if (actor.PlacementAddress == address)
                    return true;
        return false;
    }

    internal int Allocate(ReadOnlySpan<byte> bank, int pos, ushort address)
    {
        // $DD34..DD57 uses the low nibble for $DA70's allocation table.
        int type = bank[pos] & 15;
        if (type != 2 && (type != 3 || !OccupiedEnemies.HasValue))
            throw new NotSupportedException("This X2 camera event uses a different actor pool.");
        // $DACB and $DAE5 have the same word-header search, with
        // different bounds and strides for triggers and enemies.
        ushort occupied = type == 2 ? OccupiedSlots : OccupiedEnemies.GetValueOrDefault();
        int clocks = 512 + 68 + 46;
        for (byte slot = 0; slot < (type == 2 ? 16 : 15); slot++)
        {
            if ((occupied & (1 << slot)) != 0)
            {
                clocks += 174;
                continue;
            }
            byte id = bank[pos + 3];
            if (type == 2 && id is not (0 or 0x15 or 0x17 or 0x18 or 0x1A))
                throw new NotSupportedException("This X2 trigger needs another startup routine.");
            if (type == 3 && (id != 9 || bank[pos + 4] != 0))
                throw new NotSupportedException("This X2 enemy needs another startup routine.");
            // $DD57..DD98 links the placement and writes packed coordinates.
            // $02:EB1C initializes the lock or $01:FD39 establishes a
            // splitter side on the following actor pass.
            ushort x = (ushort) (BinaryPrimitives.ReadUInt16LittleEndian(bank[(pos + 5)..]) & 0x1FFF);
            ushort y = BinaryPrimitives.ReadUInt16LittleEndian(bank[(pos + 1)..]);
            occupied |= (ushort) (1 << slot);
            if (type == 3)
            {
                OccupiedEnemies = occupied;
                enemies ??= [];
                enemies.Add(new(slot, x, y, address));
            }
            else
            {
                OccupiedSlots = occupied;
                added ??= [];
                added.Add(new(id, bank[pos + 4], 0, 0, x, y, true, address, slot));
            }
            return clocks + 68 + 66 + 960 + 50;
        }
        // $DADE or $DAF8 falls through, $DD55 takes the opposite branch.
        return clocks + 82 + 50;
    }
}
