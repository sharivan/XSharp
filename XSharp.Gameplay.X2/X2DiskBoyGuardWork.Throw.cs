namespace XSharp.Gameplay.X2;

internal readonly partial record struct X2DiskBoyGuardWork
{
    // $8CC7 may follow the final timer decrement in the same pass.
    // The chooser has already consumed the one random word for the band.
    internal static X2DiskBoyGuardWork StartThrow(ushort x, ushort y, bool right, bool visible,
        ushort cameraX, ushort cameraY, byte previousTimer, byte band, ReadOnlySpan<byte> bank2F,
        X2PlayerDispatchState player, ReadOnlySpan<X2ArmFlightActor> weapons)
    {
        int dx = unchecked((short)((player.Motion.XRaw >> 8) - x));
        if (previousTimer > 1 || band is < 1 or > 3 || System.Math.Abs(dx) >= 128)
            throw new NotSupportedException("Expected a nearby Disk Boy choosing a throw.");

        int clocks = 640 + (previousTimer == 1 ? 428 : 0);
        clocks += (band switch { 1 => 1264, 2 => 1356, _ => 1346 }) - (dx < 0 ? 0 : 32);
        clocks += 410;
        var pose = X2ActorAnimationWork.Set(bank2F, 0x7D, 1, ref clocks);
        return SubmitThrow(x, y, right, visible, cameraX, cameraY, player, weapons, clocks, pose);
    }

    // $8DC4 reads the flag just written by $C673. The final marker
    // selects the shield wait immediately and decrements the new timer.
    // The positive marker plays the cue even when the pool is full.
    internal static X2DiskBoyGuardWork Throw(ushort x, ushort y, bool right, bool visible,
        ushort cameraX, ushort cameraY, X2PlayerAnimationState previous, ReadOnlySpan<byte> bank2F,
        X2PlayerDispatchState player, ReadOnlySpan<X2ArmFlightActor> weapons, byte occupied, out int? slot)
    {
        slot = null;
        int clocks = 640;
        var pose = X2ActorAnimationWork.Advance(previous, bank2F, ref clocks);
        if ((pose.Flags & 128) != 0)
        {
            clocks += 144 + 318 + 498 + 138;
            pose = X2ActorAnimationWork.Set(bank2F, 0x7D, 8, ref clocks);
        }
        else
        {
            clocks += 138 + 232;
            if (pose.Flags != 0)
            {
                int first = System.Numerics.BitOperations.TrailingZeroCount(~(uint)occupied);
                clocks += X2MainActorWorkPlanner.PositionedCue(x, (ushort)(player.Motion.XRaw >> 8));
                // $00:DB1C tests both header bytes of each 64-byte slot.
                // $8E65 writes the owner link only on success.
                clocks += 174 * first + (first < 8 ? 860 : 260);
                if (first < 8) slot = first;
            }
        }

        return SubmitThrow(x, y, right, visible, cameraX, cameraY, player, weapons, clocks, pose);
    }

    private static X2DiskBoyGuardWork SubmitThrow(ushort x, ushort y, bool right, bool visible,
        ushort cameraX, ushort cameraY, X2PlayerDispatchState player, ReadOnlySpan<X2ArmFlightActor> weapons,
        int clocks, X2PlayerAnimationState pose)
    {
        if (X2DiskBoyHopWork.BeginRetirement(x, y, cameraX, cameraY) != null)
            throw new NotSupportedException("Disk Boy left the active window.");
        var body = new X2ContactBox(x, y, -1, 2, 9, 16, right);
        clocks += body.FlightMisses(visible, player, weapons) + 22;
        return Submit(clocks, pose, x, y, right, cameraX, cameraY);
    }
}
