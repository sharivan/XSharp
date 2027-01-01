namespace XSharp.Gameplay.X2;

/// <summary>The $0D18 pool visited after the player and before terrain.
/// A retiring body keeps its header and placement through the next
/// dispatch. The linked support has already left the small pool.</summary>
internal sealed class X2EntryActors
{
    private readonly X2EntryReploid?[] bodies = new X2EntryReploid?[15];
    private readonly byte[] fractionX = new byte[15], fractionY = new byte[15];
    private readonly ushort[] links = new ushort[15];
    private int linked;

    internal X2EntryBurst? Burst { get; private set; }
    internal X2EntryDiskBoy? Disk { get; private set; }
    internal ushort Occupied { get; private set; }
    internal ReadOnlySpan<ushort> Links => links.AsSpan(0, linked);
    internal X2EntryReploid? this[int slot] => bodies[slot];

    internal X2EntryActors(ReadOnlySpan<byte> ram)
    {
        for (int i = 0; i < bodies.Length; ++i)
        {
            int address = 0x0D18 + 64 * i;
            // $DAE5 skips a low-byte-only vacancy. $DD57 retains the
            // fractional bytes on later reuse of the same header.
            if (ram[address + 1] != 0) Occupied |= (ushort)(1 << i);
            fractionX[i] = ram[address + 4];
            fractionY[i] = ram[address + 7];
        }
    }

    internal void Place(X2PendingEnemy placement)
    {
        int slot = placement.Slot;
        if (placement.Subtype != 0 || (Occupied & 1 << slot) != 0)
            throw new NotSupportedException("Expected an ordinary X2 enemy in a free slot.");
        if (placement.Id == 0x11)
            bodies[slot] = new(placement, fractionX[slot], fractionY[slot]);
        else if (placement.Id == 0x49 && Disk == null)
            Disk = new(placement, fractionX[slot], fractionY[slot]);
        else throw new NotSupportedException("Unsupported X2 entrance enemy.");
        Occupied |= (ushort)(1 << slot);
    }

    internal int Visit(X2NormalGameplayClock clock, Func<ushort, ushort, byte> tile, ref ulong small,
        Span<int> handlers, Queue<byte> commands, byte floorState, X2AirborneBusterTask? arm = null,
        ReadOnlySpan<X2ArmFlightActor> weapons = default, byte launch = 0)
    {
        linked = 0;
        // $0D18 posts cues in the same order as the enemy scan.
        int count = 0;
        for (int slot = 0; slot < bodies.Length; ++slot)
        {
            if (Disk is { } disk)
            {
                if (slot == disk.Placement.Slot)
                {
                    handlers[count++] = disk.Visit(clock, Occupied, weapons, tile, floorState, launch);
                    if (disk.Landed) commands.Enqueue(9);
                    Occupied |= (ushort)(1 << disk.ShieldSlot);
                    links[linked++] = disk.Placement.PlacementAddress;
                    continue;
                }
                if (slot == disk.ShieldSlot)
                {
                    handlers[count++] = disk.VisitShield(clock, weapons);
                    continue;
                }
            }
            if (bodies[slot] is not { } body) continue;
            if (body.Retiring)
            {
                handlers[count++] = body.Exploding
                    ? Burst!.ReleaseBody(ref small) : X2ReploidWork.Retire(true);
                fractionX[slot] = (byte)body.XRaw;
                fractionY[slot] = (byte)body.YRaw;
                bodies[slot] = null;
                Occupied ^= (ushort)(1 << slot);
                continue;
            }
            if (body.Exploding)
            {
                if (Burst is { Finished: false })
                    throw new NotSupportedException("Overlapping X2 Reploid bursts.");
                Burst = new(clock, body, ref small, out int cost);
                handlers[count++] = cost;
                body.BeginBurst();
                commands.Enqueue(0x23);
            }
            else
            {
                handlers[count++] = body.Visit(clock, tile, ref small, arm, weapons);
                if (body.Cue != 0) commands.Enqueue(body.Cue);
            }
            links[linked++] = body.Placement.PlacementAddress;
        }
        return count;
    }

    internal int VisitSupports(X2NormalGameplayClock clock, Span<int> handlers,
        Span<X2Cx4SpriteRecord> behind, out int draws)
    {
        // Bodies submitted before camera tracking. Supports run against
        // the new camera in $1818 slot order and share list $EB.
        draws = 0;
        Span<byte> owner = stackalloc byte[40];
        owner.Clear();
        for (int slot = 0; slot < bodies.Length; ++slot)
        {
            if (bodies[slot] is not { } body) continue;
            if (body.Body is { } sprite) behind[draws++] = sprite;
            if (body.Support is { } support) owner[support.Slot] = (byte)(slot + 1);
        }
        int count = 0;
        foreach (byte index in owner)
        {
            if (index == 0) continue;
            var work = bodies[index - 1]!.VisitSupport(clock);
            handlers[count++] = work.HandlerMasterCycles;
            if (work.Sprite is { } sprite) behind[draws++] = sprite;
        }
        return count;
    }
}
