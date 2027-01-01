namespace XSharp.Gameplay.X2;

/// <summary>State of small slot $0F between the owner's early pass and
/// the later small-object scan. Only integer coordinates are written.</summary>
internal readonly record struct X2ReploidSupport(
    int Slot, ushort AnchorX, ushort AnchorY, ushort X, ushort Y, byte Timer, X2PlayerAnimationState Animation)
{
    internal ulong Mask => 1UL << Slot;

    internal X2ReploidSupport Follow(ushort bodyX) =>
        this with { X = Timer >= 5 ? bodyX : AnchorX };
}

public readonly partial record struct X2ReploidWork
{
    // $01:BDE2/BDED. Initialize the ordinary hanging body. There is no
    // animation tick, support request or draw before the next dispatch.
    internal static X2ReploidWork Initialize(ReadOnlySpan<byte> bank2F)
    {
        int clocks = 76 + 1026 + 62;
        var pose = X2ActorAnimationWork.Set(bank2F, 0x0D, 1, ref clocks);
        return new(X2MainActorWorkPlanner.LongHandler(clocks + 286), pose, null);
    }

    // $01:BE4F calls $00:DA97. An exhausted pool leaves the body in
    // action zero and does not restart the animation.
    internal static X2ReploidWork RequestSupport(ushort x, ushort y, ushort cameraX, ushort cameraY,
        X2PlayerAnimationState pose, ReadOnlySpan<byte> bank2F, ref ulong occupied, out X2ReploidSupport? support,
        X2ReploidField field = default)
    {
        if (occupied >= (1UL << 40))
            throw new ArgumentOutOfRangeException(nameof(occupied));
        int slot = System.Numerics.BitOperations.TrailingZeroCount(~occupied);
        int clocks = 574 + field.Sample(x, out _) + 62 + 46 + 174 * slot;
        if (slot == 40)
        {
            clocks += -6 + 82 + 86;
            support = null;
        }
        else
        {
            clocks += 68 + 66 + 760 + 62;
            pose = X2ActorAnimationWork.Set(bank2F, 0x0D, 1, ref clocks);
            clocks += 110;
            occupied |= 1UL << slot;
            ushort top = unchecked((ushort)(y - 20));
            support = new(slot, x, top, x, top, 0, default);
        }
        var work = TickBody(x, y, cameraX, cameraY, pose, bank2F, clocks, linkedSupport: support.HasValue);
        if (support.HasValue)
            support = work.KeepSupport(ref occupied, support.Value);
        return work;
    }

    // $01:C2AC clears the linked object during the early enemy pass.
    // The small-object pass must already see the slot as vacant.
    internal X2ReploidSupport? KeepSupport(ref ulong occupied, X2ReploidSupport support)
    {
        if (!Retiring)
            return support;
        occupied &= ~support.Mask;
        return null;
    }

    // $01:BE9A. The caller supplies the body's new integer X after sway
    // and the old timer. There are four weapon searches before $BF1A.
    internal static X2ReploidWork Hanging(ushort x, ushort y, ushort cameraX, ushort cameraY, bool visible,
        X2PlayerAnimationState pose, ReadOnlySpan<byte> bank2F, X2PlayerDispatchState player,
        ref X2ReploidSupport support, ref bool alerted, ReadOnlySpan<X2ArmFlightActor> weapons = default,
        X2ReploidField field = default, ushort? beforeSway = null)
    {
        if (support.Timer is 0 or > 8)
            throw new ArgumentOutOfRangeException(nameof(support));
        support = support.Follow(x);
        int dx = unchecked((short)((player.Motion.XRaw >> 8) - x));
        int clocks = 574 + 580 + (support.Timer < 5 ? 0 : 16) + (dx < 0 ? 32 : 0);
        clocks += field.Sample(beforeSway ?? x, out _);
        bool release = System.Math.Abs(dx) < 16;
        X2ContactBox? hit = null;
        if (release)
        {
            // $BF1F keeps the link for this small-object pass.
            clocks += 52 + 38 + 62;
            pose = X2ActorAnimationWork.Set(bank2F, 0x0D, 2, ref clocks);
            clocks += 76 + 42;
        }
        else
        {
            clocks += 114;
            if (System.Math.Abs(dx) < 64)
            {
                clocks += alerted ? 46 : 100 + 62;
                if (!alerted)
                {
                    pose = X2ActorAnimationWork.Set(bank2F, 0x0D, 2, ref clocks);
                    alerted = true;
                }
            }
            var supportBox = new X2ContactBox(x, y, 0, -34, 6, 15, false);
            clocks += supportBox.WeaponScan(visible, weapons, out bool detached, receiverHealth: 1);
            if (detached)
            {
                hit = supportBox;
                release = true;
                // $BEED takes the first hit to $BF1F before any of
                // the head, body or player checks. The link survives.
                clocks += 274 + 86 + 38 + 62;
                pose = X2ActorAnimationWork.Set(bank2F, 0x0D, 2, ref clocks);
                clocks += 76 + 42;
            }
            else
            {
                var head = new X2ContactBox(x, y, 0, -13, 5, 5, false);
                var trunk = new X2ContactBox(x, y, 0, 4, 5, 12, false);
                var contact = new X2ContactBox(x, y, 0, 0, 5, 16, false);
                clocks += 1418 + head.WeaponScan(visible, weapons, out _)
                    + trunk.WeaponScan(visible, weapons, out _) + contact.FlightMisses(visible, player, weapons);
            }
        }
        return TickBody(x, y, cameraX, cameraY, pose, bank2F, clocks, linkedSupport: true) with
        {
            ReleasedBody = release,
            Depleted = hit
        };
    }

    // $01:BF7E clears the linked small slot before testing the body.
    internal static X2ReploidWork Unlink(ushort x, ushort y, ushort cameraX, ushort cameraY, bool visible,
        X2PlayerAnimationState pose, ReadOnlySpan<byte> bank2F, X2PlayerDispatchState player,
        X2ReploidSupport support, ref ulong occupied, ReadOnlySpan<X2ArmFlightActor> weapons = default,
        X2ReploidField field = default)
    {
        if ((occupied & support.Mask) == 0)
            throw new InvalidOperationException("The Reploid lost its support before release.");
        occupied &= ~support.Mask;
        return Released(1356 + field.Sample(x, out _), x, y, false, visible, cameraX, cameraY, pose, bank2F, player, weapons);
    }

    internal bool Retiring { get; init; }
    internal bool ReleasedBody { get; init; }
    internal X2ContactBox? Depleted { get; init; }

    // $C270/C294 and $00:DB4B. A placement link adds the DB switch
    // and clearing the spawn flag in bank $7E.
    internal static int Retire(bool linked) => X2MainActorWorkPlanner.LongHandler(
        76 + 76 + 32 + 82 + (linked ? 170 : 22) + 202);

    // $01:BF8C probes before applying gravity. Unlike Disk Boy the
    // integer Y is still the value copied by this slot's early scan.
    internal static X2ReploidWork Fall(ushort x, int yRaw, short velocityY, ushort cameraX, ushort cameraY,
        bool visible, X2PlayerAnimationState pose, ReadOnlySpan<byte> bank2F, X2PlayerDispatchState player,
        Func<ushort, ushort, byte> readTile, out int nextYRaw, out short nextVelocity, out bool landed,
        ReadOnlySpan<X2ArmFlightActor> weapons = default, X2ReploidField field = default)
    {
        if ((uint)yRaw > 0xFFFFFF || velocityY > 0)
            throw new NotSupportedException("Expected the ordinary vertical Reploid fall.");
        var floor = X2ActorFloorWork.Measure(x, (ushort)(yRaw >> 8), 5, 16, false, true, velocityY == 0, 0, readTile);
        int clocks = 666 + field.Sample(x, out byte gravity) + 62 + floor.IntrinsicMasterCycles;
        landed = floor.Landed;
        if (landed)
        {
            clocks += 204 + 62;
            pose = X2ActorAnimationWork.Set(bank2F, 0x0D, 3, ref clocks);
            clocks += 88;
            nextVelocity = 0;
            nextYRaw = (floor.Y << 8) | (yRaw & 255);
        }
        else
        {
            clocks += 62 + 1064 + 42;
            // $00:D98D has no player terminal-speed clamp. A signed
            // wrap would switch to the upward integration path.
            if (velocityY - gravity < short.MinValue)
                throw new NotSupportedException("Reploid fall velocity wrapped into a rise.");
            nextVelocity = (short)(velocityY - gravity);
            nextYRaw = (yRaw - nextVelocity) & 0xFFFFFF;
        }
        return Released(clocks, x, (ushort)(nextYRaw >> 8), false, visible, cameraX, cameraY, pose, bank2F, player, weapons);
    }

    // $01:BF41 and $BF5E both use $06:C2FE. The player call runs
    // also after $BF50 queues the destruction of this actor.
    private static X2ReploidWork Released(int clocks, ushort x, ushort y, bool right, bool visible,
        ushort cameraX, ushort cameraY, X2PlayerAnimationState pose, ReadOnlySpan<byte> bank2F,
        X2PlayerDispatchState player, ReadOnlySpan<X2ArmFlightActor> weapons)
    {
        var contact = new X2ContactBox(x, y, 0, 0, 5, 16, right);
        clocks += 62 + 166 + contact.WeaponScan(visible, weapons, out bool depleted, receiverHealth: 8)
            + 178 + (depleted ? 92 : 0) + contact.PlayerMiss(visible, player) + 42;
        return TickBody(x, y, cameraX, cameraY, pose, bank2F, clocks, right) with
        {
            Depleted = depleted ? contact : null
        };
    }

    private static X2ReploidWork TickBody(ushort x, ushort y, ushort cameraX, ushort cameraY,
        X2PlayerAnimationState pose, ReadOnlySpan<byte> bank2F, int clocks, bool right = false, bool linkedSupport = false)
    {
        clocks += 62;
        pose = X2ActorAnimationWork.Advance(pose, bank2F, ref clocks);
        bool outsideX = unchecked((ushort)(x - cameraX + 64)) >= 384;
        if (outsideX || unchecked((ushort)(y - cameraY + 64)) >= 352)
        {
            // $D822 can skip the Y comparison at $D82E. Both exits
            // schedule $C294 for the next call without drawing.
            clocks += (outsideX ? 326 : 474) + 22 + 340 + (linkedSupport ? 124 : 0);
            return new(X2MainActorWorkPlanner.LongHandler(clocks), pose, null) { Retiring = true };
        }
        clocks += 474 + 16;
        var sprite = Submit(x, y, right, cameraX, cameraY, pose, ref clocks);
        return new(X2MainActorWorkPlanner.LongHandler(clocks), pose, sprite);
    }

    // $01:ECFB/ED28. The small scan charges its own $F726 trampoline.
    internal static X2ReploidWork VisitSupport(ref X2ReploidSupport support, ushort cameraX, ushort cameraY,
        ReadOnlySpan<byte> bank2F)
    {
        int clocks = 76;
        if (support.Timer == 0)
        {
            clocks += 290 + 62;
            var start = X2ActorAnimationWork.Set(bank2F, 0x0D, 0x12, ref clocks);
            support = support with { Timer = 8, Animation = start };
            return new(clocks + 136, start, null);
        }

        clocks += 450 + 44 + 22;
        byte timer = (byte)(support.Timer - 1);
        ushort y = unchecked((ushort)(support.Y - 4));
        if (timer == 0)
        {
            clocks += 138;
            timer = 8;
            y = support.AnchorY;
        }
        clocks += 22 + 62;
        var pose = X2ActorAnimationWork.Advance(support.Animation, bank2F, ref clocks);
        support = support with { Timer = timer, Y = y, Animation = pose };
        var sprite = Submit(support.X, y, false, cameraX, cameraY, pose, ref clocks);
        return new(clocks, pose, sprite?.InSmallSlot(support.Slot));
    }
}
