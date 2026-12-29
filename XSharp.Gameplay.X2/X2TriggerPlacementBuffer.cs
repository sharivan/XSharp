using System.Buffers.Binary;

namespace XSharp.Gameplay.X2;

/// <summary>New $0D18 record before the next actor dispatch initializes it.</summary>
public readonly record struct X2PendingEnemy(byte Slot, byte Id, byte Subtype,
    ushort X, ushort Y, ushort PlacementAddress);

/// <summary>
/// Scratch for one X2 camera search, after the current actor pass. The
/// mask includes inactive slots with a nonzero second header byte. New
/// links are immediately visible to the other columns in the same search.
/// </summary>
public sealed class X2TriggerPlacementBuffer(ushort occupiedSlots, ushort? occupiedEnemies = null,
    bool queuePendingEnemies = false)
{
    private List<X2GraphicsTrigger>? added;
    private List<X2ScriverTask>? enemies;
    private List<X2PendingEnemy>? pending;
    private byte[]? items;
    private List<Allocation>? allocations;

    // The instruction clock replays decisions, never the allocation itself.
    internal readonly record struct Allocation(int Hit, int Pool, int Skipped, bool Success);
    internal int AllocationCount => allocations?.Count ?? 0;
    internal Allocation Attempt(int index) => allocations![index];

    /// <summary>Updated $1518..1817 if a life needed a slot. The caller's input is unchanged.</summary>
    public ReadOnlySpan<byte> ItemSlots => items;

    public ushort? OccupiedEnemies { get; private set; } = occupiedEnemies;
    public IReadOnlyList<X2ScriverTask> AddedEnemies => enemies is null ? Array.Empty<X2ScriverTask>() : enemies;

    /// <summary>Opt-in admissions for the actor owner to initialize on
    /// its next pass. A Scriver-only workload still rejects these events.</summary>
    public IReadOnlyList<X2PendingEnemy> PendingEnemies => pending is null ? Array.Empty<X2PendingEnemy>() : pending;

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
        if (pending != null)
            foreach (var actor in pending)
                if (actor.PlacementAddress == address)
                    return true;
        if (enemies != null)
            foreach (var actor in enemies)
                if (actor.PlacementAddress == address)
                    return true;
        return false;
    }

    internal int Allocate(ReadOnlySpan<byte> bank, int pos, ushort address, int hit, ReadOnlySpan<byte> itemSlots)
    {
        // $DD34..DD57 uses the low nibble for $DA70's allocation table.
        int type = bank[pos] & 15;
        if (type == 0)
        {
            if (bank[pos + 3] != 4 || bank[pos + 4] != 0x80 || itemSlots.Length != 0x300)
                throw new NotSupportedException("Expected a placed X2 extra life and all sixteen item slots.");
            items ??= itemSlots.ToArray();
        }
        else if (type != 2 && (type != 3 || !OccupiedEnemies.HasValue))
            throw new NotSupportedException("This X2 camera event uses a different actor pool.");
        // $DA7D, $DACB and $DAE5 test both bytes of each header.
        ushort occupied = type == 2 ? OccupiedSlots : OccupiedEnemies.GetValueOrDefault();
        int clocks = 512 + 68 + 46;
        int capacity = type == 3 ? 15 : 16;
        for (byte slot = 0; slot < capacity; slot++)
        {
            if (type == 0 ? BinaryPrimitives.ReadUInt16LittleEndian(items.AsSpan(slot * 48)) != 0 :
                (occupied & (1 << slot)) != 0)
            {
                clocks += 174;
                continue;
            }
            byte id = bank[pos + 3];
            if (type == 2 && id is not (0 or 0x15 or 0x17 or 0x18 or 0x1A))
                throw new NotSupportedException("This X2 trigger needs another startup routine.");
            if (type == 3 && (bank[pos + 4] != 0 || id != 9 && !(queuePendingEnemies && id is 0x11 or 0x49)))
                throw new NotSupportedException("This X2 enemy needs another startup routine.");
            // $DD57..DD98 links the placement and writes packed coordinates.
            // $02:EB1C initializes the lock or $01:FD39 establishes a
            // splitter side on the following actor pass.
            ushort x = (ushort) (BinaryPrimitives.ReadUInt16LittleEndian(bank[(pos + 5)..]) & 0x1FFF);
            ushort y = BinaryPrimitives.ReadUInt16LittleEndian(bank[(pos + 1)..]);
            occupied |= (ushort) (1 << slot);
            if (type == 0)
            {
                // $DD66..DD92 writes only integer coordinates, selector,
                // subtype and link. The first visit still sees old motion.
                var item = items.AsSpan(slot * 48, 48);
                item[0] = 1;
                BinaryPrimitives.WriteUInt16LittleEndian(item[5..], x);
                bank.Slice(pos + 1, 4).CopyTo(item[8..]);
                BinaryPrimitives.WriteUInt16LittleEndian(item[12..], address);
            }
            else if (type == 3)
            {
                OccupiedEnemies = occupied;
                if (id == 9)
                    (enemies ??= []).Add(new(slot, x, y, address));
                else
                    (pending ??= []).Add(new(slot, id, bank[pos + 4], x, y, address));
            }
            else
            {
                OccupiedSlots = occupied;
                added ??= [];
                added.Add(new(id, bank[pos + 4], 0, 0, x, y, true, address, slot));
            }
            (allocations ??= []).Add(new(hit, type, slot, true));
            return clocks + 68 + 66 + 960 + 50;
        }
        // The last BCC falls through and $DD55 takes the opposite branch.
        (allocations ??= []).Add(new(hit, type, capacity, false));
        return clocks + 82 + 50;
    }
}
