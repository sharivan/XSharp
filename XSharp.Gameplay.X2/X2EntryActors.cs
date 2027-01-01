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
    private ushort retiringShields;
    private X2SteadyMagneticField? graphics;
    private int graphicsSlot = -1;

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

    internal void SyncFieldGraphics(X2SteadyMagneticField field)
    {
        if (field.GraphicsActive)
        {
            if (graphics != null && !ReferenceEquals(graphics, field))
                throw new NotSupportedException("Overlapping X2 field graphics tasks.");
            graphics = field;
            graphicsSlot = field.GraphicsSlot!.Value;
            Occupied |= (ushort)(1 << graphicsSlot);
        }
        else if (ReferenceEquals(graphics, field))
        {
            Occupied &= (ushort)~(1 << graphicsSlot);
            graphics = null;
            graphicsSlot = -1;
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
        ReadOnlySpan<X2ArmFlightActor> weapons = default, byte launch = 0, X2CrystalHunterTask? crystal = null)
    {
        linked = 0;
        // The settled crystal removes its captive before the enemy
        // scan. The retired body has no handler on this pass.
        if (crystal?.ReleasedBodySlot is int released)
        {
            if (Disk is not { Frozen: true, ShieldSlot: -1 } captive || captive.Placement.Slot != released)
                throw new NotSupportedException("Unexpected X2 crystal captive.");
            fractionX[released] = (byte)captive.XRaw;
            fractionY[released] = (byte)captive.YRaw;
            Occupied &= (ushort)~(1 << released);
            Disk = null;
        }
        // $0D18 posts cues in the same order as the enemy scan.
        int count = 0;
        for (int slot = 0; slot < bodies.Length; ++slot)
        {
            // $8FB6 clears a shield on the visit after $8FD8 rejected
            // its owner. An earlier shield saw the old mode first.
            ushort bit = (ushort)(1 << slot);
            if ((retiringShields & bit) != 0)
            {
                handlers[count++] = X2DiskBoyHopWork.Retire(false).ShieldMasterCycles;
                retiringShields ^= bit;
                Occupied ^= bit;
                continue;
            }
            if (slot == graphicsSlot && graphics is { } field)
            {
                handlers[count++] = field.VisitGraphics(Occupied, clock.CameraX, [], clock.Loader.Queue);
                SyncFieldGraphics(field);
                continue;
            }
            if (Disk is { } disk)
            {
                if (slot == disk.Placement.Slot)
                {
                    if (disk.Retiring)
                    {
                        handlers[count++] = X2DiskBoyHopWork.Retire(disk.Placement.PlacementAddress != 0).BodyMasterCycles;
                        fractionX[slot] = (byte)disk.XRaw;
                        fractionY[slot] = (byte)disk.YRaw;
                        Disk = null;
                        Occupied ^= bit;
                        continue;
                    }
                    handlers[count++] = disk.Visit(clock, Occupied, weapons, tile, floorState, launch, crystal);
                    if (disk.Landed) commands.Enqueue(9);
                    if (crystal is { Captured: false } && crystal.TargetSlot == slot) commands.Enqueue(0x20);
                    if (disk.ShieldSlot >= 0) Occupied |= (ushort)(1 << disk.ShieldSlot);
                    links[linked++] = disk.Placement.PlacementAddress;
                    continue;
                }
                if (slot == disk.ShieldSlot)
                {
                    if (disk.Frozen)
                    {
                        handlers[count++] = disk.RetireFrozenShield();
                        if (disk.ShieldSlot < 0)
                        {
                            fractionY[slot] = (byte)disk.ShieldYRaw;
                            Occupied ^= bit;
                        }
                        continue;
                    }
                    bool lost = disk.ShieldLost;
                    handlers[count++] = disk.VisitShield(clock, weapons, crystal, fractionY[slot]);
                    if (!lost && disk.ShieldLost) commands.Enqueue(0x3E);
                    if (disk.Retiring) retiringShields |= bit;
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
                // Capture sets the projectile's contact gate immediately.
                handlers[count++] = body.Visit(clock, tile, ref small, arm,
                    crystal?.Weapon is { } current ? [current] : weapons);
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
