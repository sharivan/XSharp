using System.Buffers.Binary;

namespace XSharp.Gameplay.X2;

/// <summary>New $0D18 record before the next actor dispatch initializes it.</summary>
public readonly record struct X2PendingEnemy(byte Slot, byte Id, byte Subtype,
    ushort X, ushort Y, ushort PlacementAddress);

/// <summary>Item Tracer marker in a small $1818 slot, before its first pass.</summary>
public readonly record struct X2TracerPlacement(byte Slot, ushort X, ushort Y, ushort PlacementAddress);

/// <summary>Idle gravity observer in the small pool, distinct from the lightning actor.</summary>
public readonly record struct X2ObserverPlacement(byte Slot, ushort X, ushort Y, ushort PlacementAddress);

/// <summary>Palette selector in a small $1818 slot, before its first upload pass.</summary>
public readonly record struct X2PalettePlacement(byte Slot, byte Selector, ushort X, ushort Y, ushort PlacementAddress);

/// <summary>
/// Scratch for one X2 camera search, after the current actor pass. The
/// mask includes inactive slots with a nonzero second header byte. New
/// links are immediately visible to the other columns in the same search.
/// </summary>
public sealed class X2TriggerPlacementBuffer(ushort occupiedSlots, ushort? occupiedEnemies = null,
    bool queuePendingEnemies = false)
{
    internal X2CameraPlacementStream? Columns { get; init; }
    internal X2EntryCameraLock?[]? EntryLocks { get; init; }
    // The hatch can reserve the sleeping CF-0 during a vertical scan.
    // Existing claims are still live in the five-byte placement directory,
    // including records that do not have an active actor header.
    internal ReadOnlyMemory<byte> HatchLinks { get; init; }
    private readonly ushort[] smallLinks = [];

    /// <summary>Include the live $1818 slot headers and existing links.
    /// The original constructor leaves allocation in this pool disabled.</summary>
    public X2TriggerPlacementBuffer(ushort occupiedSlots, ushort? occupiedEnemies, bool queuePendingEnemies,
        ulong occupiedSmall, ReadOnlySpan<ushort> smallLinks = default)
        : this(occupiedSlots, occupiedEnemies, queuePendingEnemies)
    {
        if (occupiedSmall >= (1UL << 40))
            throw new ArgumentOutOfRangeException(nameof(occupiedSmall));
        if (smallLinks.Length > System.Numerics.BitOperations.PopCount(occupiedSmall))
            throw new ArgumentOutOfRangeException(nameof(smallLinks));
        OccupiedSmall = occupiedSmall;
        this.smallLinks = smallLinks.ToArray();
    }

    private List<X2GraphicsTrigger>? added;
    private List<X2ScriverTask>? enemies;
    private List<X2PendingEnemy>? pending;
    private List<X2TracerPlacement>? markers;
    private List<X2MagneticFieldTask>? fields;
    private List<X2PalettePlacement>? palettes;
    private List<X2ObserverPlacement>? observers;
    private byte[]? items;
    private List<Allocation>? allocations;

    // The instruction clock replays decisions, never the allocation itself.
    internal readonly record struct Allocation(int Hit, int Pool, int Skipped, bool Success);
    internal int AllocationCount => allocations?.Count ?? 0;
    internal Allocation Attempt(int index) => allocations![index];

    /// <summary>Updated $1518..1817 if an item needed a slot. The caller's input is unchanged.</summary>
    public ReadOnlySpan<byte> ItemSlots => items;

    public ushort? OccupiedEnemies { get; private set; } = occupiedEnemies;
    public IReadOnlyList<X2ScriverTask> AddedEnemies => enemies is null ? Array.Empty<X2ScriverTask>() : enemies;

    /// <summary>Opt-in admissions for the actor owner to initialize on
    /// its next pass. A Scriver-only workload still rejects these events.</summary>
    public IReadOnlyList<X2PendingEnemy> PendingEnemies => pending is null ? Array.Empty<X2PendingEnemy>() : pending;

    // The occupancy includes high-byte-only headers. Omitting this
    // input keeps the existing guard against unowned small allocations.
    public ulong? OccupiedSmall { get; private set; }
    public IReadOnlyList<X2TracerPlacement> Markers => markers is null ? Array.Empty<X2TracerPlacement>() : markers;

    public IReadOnlyList<X2PalettePlacement> Palettes => palettes is null ? Array.Empty<X2PalettePlacement>() : palettes;

    public IReadOnlyList<X2ObserverPlacement> Observers =>
        observers is null ? Array.Empty<X2ObserverPlacement>() : observers;

    public bool CollectMagneticFields { get; init; }
    public IReadOnlyList<X2MagneticFieldTask> Fields => fields is null ? Array.Empty<X2MagneticFieldTask>() : fields;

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
        if (!HatchLinks.IsEmpty && HatchLinks.Span[address - 0xFA02] != 0)
            return true;
        if (smallLinks.AsSpan().Contains(address))
            return true;
        if (added != null)
            foreach (var actor in added)
                if (actor.PlacementAddress == address)
                    return true;
        if (fields != null)
            foreach (var field in fields)
                if (field.PlacementAddress == address)
                    return true;
        if (markers != null)
            foreach (var marker in markers)
                if (marker.PlacementAddress == address)
                    return true;
        if (palettes != null)
            foreach (var palette in palettes)
                if (palette.PlacementAddress == address)
                    return true;
        if (observers != null)
            foreach (var observer in observers)
                if (observer.PlacementAddress == address)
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
            // $DD69 copies the heart mask as-is. The first $01:E345
            // visit checks ownership after the slot has been selected.
            bool gate = !HatchLinks.IsEmpty && bank[pos + 3] == 6 && bank[pos + 4] == 0x80;
            if (itemSlots.Length != 0x300 || !gate && (bank[pos + 3], bank[pos + 4]) is not ((4, 0x80) or (0x0B, _)))
                throw new NotSupportedException("Expected a supported X2 placement and all sixteen item slots.");
            items ??= itemSlots.ToArray();
        }
        else if (type == 1)
        {
            bool observer = queuePendingEnemies && bank[pos + 3] == 0x21 && bank[pos + 4] == 0;
            bool magnetic = CollectMagneticFields && bank[pos + 3] == 0x1B && bank[pos + 4] < 4;
            if (!OccupiedSmall.HasValue || !observer && !magnetic && (bank[pos + 3], bank[pos + 4]) is not ((0x3B, 0) or (0x33, 0x1E or 0x1F or 0x20)))
                throw new NotSupportedException("Expected a supported X2 small placement and its slot mask.");
        }
        else if (type != 2 && (type != 3 || !OccupiedEnemies.HasValue))
            throw new NotSupportedException("This X2 camera event uses a different actor pool.");
        // $DA7D, $DA97, $DACB and $DAE5 test both bytes of each header.
        ulong occupied = type switch
        {
            1 => OccupiedSmall.GetValueOrDefault(),
            2 => OccupiedSlots,
            _ => OccupiedEnemies.GetValueOrDefault()
        };
        int clocks = 512 + 68 + 46;
        int capacity = type switch { 1 => 40, 3 => 15, _ => 16 };
        for (byte slot = 0; slot < capacity; slot++)
        {
            if (type == 0 ? BinaryPrimitives.ReadUInt16LittleEndian(items.AsSpan(slot * 48)) != 0 :
                (occupied & (1UL << slot)) != 0)
            {
                clocks += 174;
                continue;
            }
            byte id = bank[pos + 3];
            if (type == 2 && id is not (0 or 0x0B or 0x15 or 0x17 or 0x18 or 0x1A))
                throw new NotSupportedException("This X2 trigger needs another startup routine.");
            bool deferred = queuePendingEnemies && id is 0x11 or 0x16 or 0x20 or 0x2B or 0x49;
            bool mechaniloid = !HatchLinks.IsEmpty && id == 0x0E;
            if (type == 3 && (bank[pos + 4] != 0 || id != 9 && !deferred && !mechaniloid))
                throw new NotSupportedException("This X2 enemy needs another startup routine.");
            // $DD57..DD98 links the placement and writes packed coordinates.
            // $02:EB1C initializes the lock or $01:FD39 establishes a
            // splitter side on the following actor pass.
            ushort x = (ushort) (BinaryPrimitives.ReadUInt16LittleEndian(bank[(pos + 5)..]) & 0x1FFF);
            ushort y = BinaryPrimitives.ReadUInt16LittleEndian(bank[(pos + 1)..]);
            occupied |= 1UL << slot;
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
            else if (type == 1)
            {
                OccupiedSmall = occupied;
                if (id == 0x1B)
                    (fields ??= []).Add(new(slot, bank[pos + 4], x, y, address));
                else if (id == 0x21)
                    (observers ??= []).Add(new(slot, x, y, address));
                else if (id == 0x33)
                    (palettes ??= []).Add(new(slot, bank[pos + 4], x, y, address));
                else
                    (markers ??= []).Add(new(slot, x, y, address));
            }
            else if (type == 3)
            {
                OccupiedEnemies = (ushort)occupied;
                if (id == 9)
                    (enemies ??= []).Add(new(slot, x, y, address));
                else
                    (pending ??= []).Add(new(slot, id, bank[pos + 4], x, y, address));
            }
            else
            {
                OccupiedSlots = (ushort)occupied;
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

/// <summary>
/// Small object $1B through its first range check. This work covers a
/// competing owner or an early exit, before gravity and debris start.
/// $29:D2DA posts the shared palette request. As for $33, the palette
/// bytes themselves are outside the scheduling model.
/// </summary>
[XSharp.Serialization.Serializable]
public sealed class X2MagneticFieldTask(byte slot, byte subtype, ushort x, ushort y, ushort placementAddress)
{
    public byte Slot { get; } = slot;
    public byte Subtype { get; } = subtype;
    public ushort X { get; } = x;
    public ushort Y { get; } = y;
    public ushort PlacementAddress { get; } = placementAddress;
    public bool Retired { get; private set; }
    public byte Routine { get; private set; }
    public byte Mode { get; private set; }
    public ushort Remaining { get; private set; }
    public byte EmissionDelay { get; private set; }

    /// <summary>Both masks include the owner. The returned cycles exclude
    /// $F75E/RTS, already charged by ScanNormal.</summary>
    public int Visit(ulong occupied, ulong fields, ushort playerX, ushort playerY,
        ReadOnlySpan<byte> bank06, X2GraphicsTransferQueue queue)
    {
        RequireLive(occupied, fields);
        if (bank06.Length != 0x8000 || Subtype >= 4)
            throw new ArgumentException("Expected X2 bank $06 and a stage-one field selector.");

        var table = bank06.Slice(0x69D9 + 9 * Subtype, 9);
        return Visit(occupied, fields, playerX, playerY, table[0],
            BinaryPrimitives.ReadUInt16LittleEndian(table[1..]), BinaryPrimitives.ReadUInt16LittleEndian(table[3..]),
            BinaryPrimitives.ReadUInt16LittleEndian(table[5..]), BinaryPrimitives.ReadUInt16LittleEndian(table[7..]),
            queue);
    }

    internal int VisitEntry(ulong occupied, ushort playerX, ushort playerY, XSharp.Math.Fixed.Geometry.Box bounds,
        X2GraphicsTransferQueue queue)
    {
        ulong bit = 1UL << Slot;
        RequireLive(occupied, bit);
        if (Subtype != 0)
            throw new NotSupportedException("Expected the steady X2 entrance field.");
        return Visit(occupied, bit, playerX, playerY, 0, bounds.Left.Floor(), bounds.Right.Floor(),
            bounds.Top.Floor(), bounds.Bottom.Floor(), queue);
    }

    private void RequireLive(ulong occupied, ulong fields)
    {
        if (Retired || Slot >= 40 || occupied >> 40 != 0 || (fields & ~occupied) != 0 ||
            (fields & (1UL << Slot)) == 0 || PlacementAddress == 0)
            throw new InvalidOperationException("Expected a linked magnetic field in the live small pool.");
    }

    private int Visit(ulong occupied, ulong fields, ushort playerX, ushort playerY, byte mode,
        int left, int right, int top, int bottom, X2GraphicsTransferQueue queue)
    {
        if (Routine == 0)
        {
            // $08:DEB4 always scans 40 words. D matches without incrementing Y.
            int others = System.Numerics.BitOperations.PopCount(occupied) - 1;
            int peers = System.Numerics.BitOperations.PopCount(fields) - 1;
            int work = 8376 + 128 * others;
            if (peers != 0)
            {
                Retired = true;
                return work + 192 * peers - 92; // $29:CFEE -> $00:DB4B
            }
            Routine = 2;
            Mode = mode;
            Remaining = 10;
            EmissionDelay = 1;
            return work;
        }

        // $29:D25A compares player coordinates, not the camera or the
        // placement position. Each short circuit skips the later reads.
        int exit = unchecked((ushort)(playerX + 192)) < left ? 2050 :
            unchecked((ushort)(playerX - 192)) >= right ? 2136 :
            playerY < top ? 2238 :
            playerY >= bottom ? 2300 :
            throw new NotSupportedException("An in-range X2 field requires the gravity and emission tasks.");
        queue.Video?.StageColors(0xD01A, 0xBA, 3);
        queue.RequestPalette();
        Routine = Mode = 0;
        Retired = true;
        return exit;
    }
}
