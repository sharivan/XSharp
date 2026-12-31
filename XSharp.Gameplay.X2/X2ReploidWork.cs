namespace XSharp.Gameplay.X2;

// $01:C2F6 samples the body's integer X before the action. $1F54
// indexes nine-byte regions in $06:E9D9 and $1F53 selects gravity.
// Costs below are relative to the short left-hand exit at $C306.
internal readonly record struct X2ReploidField(byte Offset, byte Applied)
{
    internal int Sample(ushort x, out byte gravity)
    {
        (int left, int right) = Offset switch
        {
            0 => (928, 1728),
            9 => (3616, 4128),
            18 => (3424, 4224),
            27 => (3872, 4064),
            _ => throw new ArgumentOutOfRangeException(nameof(Offset))
        };
        gravity = 64;
        if (x < left) return 0;
        if (x >= right) return 56;
        gravity = Applied switch
        {
            0 => 64,
            1 => 32,
            2 => 128,
            _ => throw new ArgumentOutOfRangeException(nameof(Applied))
        };
        return 166;
    }
}

/// <summary>Group $0D scripts and CPU work for Hanged Reploid and
/// its small slots. Body times include the trampoline. Small handlers
/// exclude it so that ScanNormal charges it only once.</summary>
public readonly partial record struct X2ReploidWork(int HandlerMasterCycles, X2PlayerAnimationState Animation,
    X2Cx4SpriteRecord? Sprite)
{
    /// <summary>
    /// Enemy $11, action 4 step 4. Use the camera before tracking and a
    /// live body waiting for the last landing marker. Includes $FCB3/RTS.
    /// </summary>
    public static X2ReploidWork Landing(ushort x, ushort y, bool right, bool wasVisible,
        ushort cameraX, ushort cameraY, X2PlayerAnimationState pose, ReadOnlySpan<byte> bank2F,
        X2PlayerDispatchState player, ReadOnlySpan<X2ArmFlightActor> weapons) =>
        PrepareHop(4, x, y, right, wasVisible, cameraX, cameraY, pose, bank2F, player, weapons, out _, out _);

    // $01:BFAE..C00B and $01:C043 dispatch on the incoming step and
    // marker. The last landing visit schedules the turn for the next call.
    internal static X2ReploidWork PrepareHop(byte step, ushort x, ushort y, bool right, bool wasVisible,
        ushort cameraX, ushort cameraY, X2PlayerAnimationState pose, ReadOnlySpan<byte> bank2F,
        X2PlayerDispatchState player, ReadOnlySpan<X2ArmFlightActor> weapons, out byte nextStep, out bool facingRight,
        X2ReploidField field = default, byte hop = 0, byte wait = 0)
    {
        nextStep = step;
        facingRight = right;
        int clocks = 754;
        switch (step)
        {
            case 4:
                if ((pose.Flags & 128) != 0)
                {
                    clocks += 52;
                    nextStep = 6;
                }
                break;
            case 6:
                // $BFCA compares unsigned integer X. Equality reverses the
                // initial negative speed and enables the horizontal flip.
                facingRight = (player.Motion.XRaw >> 8) >= x;
                clocks = 666 + 622 + (facingRight ? 190 : 0) + 62;
                pose = X2ActorAnimationWork.Set(bank2F, 0x0D, 4, ref clocks);
                clocks += 88;
                nextStep = 8;
                break;
            case 8:
                if ((pose.Flags & 128) != 0)
                {
                    // $C001 plays the positional jump cue and selects $0A.
                    // $C00C integrates the velocity on the following visit.
                    clocks += 68 + X2MainActorWorkPlanner.PositionedCue(x, (ushort)(player.Motion.XRaw >> 8));
                    nextStep = 10;
                }
                break;
            case 12:
                // $01:C043 waits for the landing marker before reading
                // +$33. Only the last hop ($0A) returns to the turn.
                clocks += 22;
                if ((pose.Flags & 128) == 0)
                    break;
                clocks += 96;
                if (wait != 0)
                    break;
                if (hop == 10)
                {
                    clocks += 76;
                    nextStep = 6;
                    break;
                }
                if (hop is not (0 or 5))
                    throw new NotSupportedException("Expected the next X2 Reploid hop.");
                clocks += 546 + (right ? 108 : 0);
                pose = X2ActorAnimationWork.Set(bank2F, 0x0D, 4, ref clocks);
                nextStep = 8;
                break;
            default:
                throw new NotSupportedException("Expected a stationary Reploid preparing a jump.");
        }
        clocks += field.Sample(x, out _);
        return Released(clocks, x, y, facingRight, wasVisible, cameraX, cameraY, pose, bank2F, player, weapons);
    }

    /// <summary>
    /// $01:F10C checks an unlinked $2B fragment at its old position and
    /// the new camera after incrementing +$10. An early exit clears the
    /// slot before motion or drawing. The caller removes the slot from
    /// subsequent scans. The $F7AE trampoline is charged by ScanNormal.
    /// </summary>
    public static int? FragmentRetirement(ushort x, ushort y, ushort cameraX, ushort cameraY)
    {
        // $D813 exits before reading Y when X is out of range.
        if (unchecked((ushort)(x - cameraX + 64)) >= 384)
            return 966 - 104;
        if (unchecked((ushort)(y - cameraY + 64)) >= 352)
            return 1114 - 104;
        return null;
    }

    /// <summary>
    /// Small actor $2B in ordinary flight. Position and velocities are
    /// post-motion. The counter at +$10 has already advanced. Return
    /// intrinsic clocks for ScanNormal, excluding the $F7AE trampoline.
    /// </summary>
    public static X2ReploidWork Fragment(ushort slot, byte counter, int xRaw, int yRaw, short vx, short vy,
        bool right, ushort cameraX, ushort cameraY, X2PlayerAnimationState pose, ReadOnlySpan<byte> bank2F)
    {
        if (slot is < 0x1818 or >= 0x1D18 || (slot - 0x1818) % 32 != 0)
            throw new ArgumentOutOfRangeException(nameof(slot));
        // $F10C checks the previous position against the updated camera.
        CheckLifetime(unchecked((ushort)((xRaw - vx) >> 8)), unchecked((ushort)((yRaw + vy) >> 8)),
            cameraX, cameraY);
        int clocks = 218 + 474 + 22 + 1214 + (vx < 0 ? 8 : 0) + (vy < 0 ? 40 : 0);
        clocks += 62;
        pose = X2ActorAnimationWork.Advance(pose, bank2F, ref clocks);

        // $F127 compares slot parity saved at initialization with the
        // incremented counter. Only mismatches reach the narrow window.
        bool odd = ((slot - 0x1818) & 32) != 0;
        if (odd == ((counter & 1) != 0))
            return new(clocks + (odd ? 156 : 162), pose, null);
        clocks += odd ? 128 : 112;
        var sprite = Submit(unchecked((ushort)(xRaw >> 8)), unchecked((ushort)(yRaw >> 8)),
            right, cameraX, cameraY, pose, ref clocks);
        return new(clocks, pose, sprite is { } draw ? draw with { OwnerAddress = slot } : null);
    }

    private static void CheckLifetime(ushort x, ushort y, ushort cameraX, ushort cameraY)
    {
        if (unchecked((ushort)(x - cameraX + 64)) >= 384 || unchecked((ushort)(y - cameraY + 64)) >= 352)
            throw new NotSupportedException("Reploid retirement requires the slot release path.");
    }

    private static X2Cx4SpriteRecord? Submit(ushort x, ushort y, bool right, ushort cameraX, ushort cameraY,
        X2PlayerAnimationState pose, ref int clocks)
    {
        bool outsideX = unchecked((ushort)(x - cameraX + 32)) >= 320;
        bool outsideY = unchecked((ushort)(y - cameraY + 16)) >= 256;
        clocks += 32 + (outsideX ? 294 : outsideY ? 458 : 842); // JML $00:D859
        return outsideX || outsideY ? null :
            new(0x0D, (byte)(pose.FrameFlags & 127), (byte)(right ? 64 : 0), y) { X = x };
    }
}
