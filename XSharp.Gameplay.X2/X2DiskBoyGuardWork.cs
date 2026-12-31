namespace XSharp.Gameplay.X2;

/// <summary>$05:8C1F and $8E83. The shield uses a separate enemy slot
/// and priority queue. Timing includes the long-call trampolines.</summary>
internal readonly partial record struct X2DiskBoyGuardWork(
    int HandlerMasterCycles, X2PlayerAnimationState Animation, X2Cx4SpriteRecord? Sprite)
{
    // $8C1F through $8D65 for an intact shield with the wait in progress.
    internal const int WaitingClocks = 1008;

    // $05:8C53 uses $00:DAE5 from the start of the normal actor pool.
    // A full pool changes the owner to routine 4 without installing a pose.
    internal static X2DiskBoyGuardWork Initialize(ReadOnlySpan<byte> bank2F, ushort occupied, out int shieldSlot)
    {
        if ((occupied & 0x8000) != 0)
            throw new ArgumentOutOfRangeException(nameof(occupied));
        int slot = System.Numerics.BitOperations.TrailingZeroCount(~(uint)occupied);
        shieldSlot = slot == 15 ? -1 : slot;
        if (shieldSlot < 0)
            return new(X2MainActorWorkPlanner.LongHandler(1526 + 174 * slot), default, null);

        int clocks = 2756 + 174 * slot;
        var pose = X2ActorAnimationWork.Set(bank2F, 0x7D, 0, ref clocks);
        return new(X2MainActorWorkPlanner.LongHandler(clocks), pose, null);
    }

    internal static X2DiskBoyGuardWork InitializeShield(ReadOnlySpan<byte> bank2F)
    {
        int clocks = 684;
        var pose = X2ActorAnimationWork.Set(bank2F, 0x7D, 9, ref clocks);
        return new(X2MainActorWorkPlanner.LongHandler(clocks), pose, null);
    }

    // $8CBF dispatches the selected wait again immediately. With an
    // intact shield it takes one tick off the timer, leaving 59.
    internal static X2DiskBoyGuardWork Guard(ushort x, ushort y, bool right, bool visible,
        ushort cameraX, ushort cameraY, byte previousTimer, X2PlayerAnimationState pose,
        ReadOnlySpan<byte> bank2F, X2PlayerDispatchState player, ReadOnlySpan<X2ArmFlightActor> weapons)
    {
        if (unchecked((ushort)(x - cameraX + 64)) >= 384 ||
            unchecked((ushort)(y - cameraY + 64)) >= 352)
            throw new NotSupportedException("Disk Boy left the active window.");
        int clocks = WaitingClocks;
        if (previousTimer == 0)
        {
            int dx = unchecked((short)((player.Motion.XRaw >> 8) - x));
            if (System.Math.Abs(dx) < 128)
                throw new NotSupportedException("Disk Boy needs a random attack selection.");
            clocks += dx < 0 ? 922 : 890;
            pose = X2ActorAnimationWork.Set(bank2F, 0x7D, 8, ref clocks);
        }
        else if (previousTimer == 1)
            throw new NotSupportedException("Disk Boy needs another action.");
        var body = new X2ContactBox(x, y, -1, 2, 9, 16, right);
        clocks += body.FlightMisses(visible, player, weapons) + 22;
        return Submit(clocks, pose, x, y, right, cameraX, cameraY);
    }

    // $8D65 may expire into $8CC7 during the same owner visit. Supply the
    // band selected by the existing controller when its single draw chose
    // the hop. $8DFA loads velocity and pose, without invoking $D98D yet.
    internal static X2DiskBoyGuardWork StartHop(ushort x, ushort y, bool right, bool visible,
        ushort cameraX, ushort cameraY, byte previousTimer, byte band, ReadOnlySpan<byte> bank2F,
        X2PlayerDispatchState player, ReadOnlySpan<X2ArmFlightActor> weapons)
    {
        int dx = unchecked((short)((player.Motion.XRaw >> 8) - x));
        if (previousTimer > 1 || band is < 1 or > 3 || System.Math.Abs(dx) >= 128 ||
            unchecked((ushort)(x - cameraX + 64)) >= 384 || unchecked((ushort)(y - cameraY + 64)) >= 352)
            throw new NotSupportedException("Expected a nearby Disk Boy choosing a hop.");

        int clocks = 640 + (previousTimer == 1 ? 428 : 0);
        // $8CF7 selects one of three branches. Only the left side
        // takes the two's complement before comparing the distance.
        clocks += (band switch { 1 => 1296, 2 => 1388, _ => 1356 }) - (dx < 0 ? 0 : 32);
        clocks += 630;
        var pose = X2ActorAnimationWork.Set(bank2F, 0x7D, 3, ref clocks);
        var body = new X2ContactBox(x, y, -1, 2, 9, 16, right);
        clocks += body.FlightMisses(visible, player, weapons) + 22;
        return Submit(clocks, pose, x, y, right, cameraX, cameraY);
    }

    // $8ECC..8EFE and $8FBA. The intact shield follows the owner.
    // The incoming visibility is bit 0 of +$0E. A hop hides the shield
    // without clearing this bit, so a returning shield may test receivers.
    // $06:D5E1 offsets the receiver, not the animation origin.
    internal static X2DiskBoyGuardWork Follow(ushort x, ushort y, bool right, bool visible,
        ushort cameraX, ushort cameraY, X2PlayerAnimationState pose, X2PlayerDispatchState player,
        ReadOnlySpan<X2ArmFlightActor> weapons)
    {
        var shield = new X2ContactBox(x, y, -15, 1, 5, 13, right);
        int clocks = 1254 + shield.FlightMisses(visible, player, weapons) + 22 + 42;
        return Submit(clocks, pose, x, y, right, cameraX, cameraY);
    }

    internal static X2DiskBoyGuardWork Submit(int clocks, X2PlayerAnimationState pose, ushort x, ushort y,
        bool right, ushort cameraX, ushort cameraY)
    {
        bool outsideX = unchecked((ushort)(x - cameraX + 32)) >= 320;
        bool outsideY = unchecked((ushort)(y - cameraY + 16)) >= 256;
        clocks += 32 + (outsideX ? 294 : outsideY ? 458 : 842);
        return new(X2MainActorWorkPlanner.LongHandler(clocks), pose, outsideX || outsideY ? null :
            new(0x7D, (byte)(pose.FrameFlags & 127), (byte)(right ? 64 : 0), y) { X = x });
    }
}
