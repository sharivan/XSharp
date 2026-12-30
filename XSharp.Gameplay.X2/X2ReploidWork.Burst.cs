namespace XSharp.Gameplay.X2;

public readonly partial record struct X2ReploidWork
{
    // $01:C27B. Released body, no linked support and a row-zero roll
    // without an item. The caller advances the shared random generator.
    // $00:851E clamps the signed half-distance for sound $23.
    internal static int BeginBurst(ushort x, ushort playerX, ulong occupied, out int? flash)
    {
        int delta = unchecked((short)(x - playerX));
        int pan = delta switch { < -254 => 58, < 0 or >= 254 => 18, _ => 0 };
        flash = Reserve(ref occupied);
        return pan + (flash.HasValue ? 3448 + flash.Value * 174 : 9878);
    }

    // $01:C291. The counter starts at seven. Each of six attempts
    // starts searching at the lowest address. Even an exhausted pool
    // reaches the final decrement and $00:DB4B releases the enemy.
    internal static int EndBurst(bool linked, ulong occupied, out ulong allocated)
    {
        ulong before = occupied;
        int clocks = Retire(linked) + 170;
        for (int i = 0; i < 6; i++)
            clocks += Reserve(ref occupied) is int slot ? 894 + slot * 174 : 7232;
        allocated = occupied ^ before;
        return clocks;
    }

    private static int? Reserve(ref ulong occupied)
    {
        if (occupied >= (1UL << 40))
            throw new ArgumentOutOfRangeException(nameof(occupied));
        int slot = System.Numerics.BitOperations.TrailingZeroCount(~occupied);
        if (slot == 40) return null;
        occupied |= 1UL << slot;
        return slot;
    }

    // $01:F068. Both random velocity lookups run before setting group
    // $0D. The same visit initializes slot parity without submitting.
    internal static X2ReploidWork StartFragment(byte subtype, ReadOnlySpan<byte> bank2F)
    {
        byte id = subtype switch
        {
            0x94 => 12, 0x95 => 13, 0x96 => 14, 0x97 => 16, 0x98 => 17, 0x99 => 6,
            _ => throw new ArgumentOutOfRangeException(nameof(subtype))
        };
        int clocks = 2516;
        var state = X2ActorAnimationWork.Set(bank2F, 0x0D, id, ref clocks);
        return new(clocks, state, null);
    }

    // $01:E68F..E6BD. The flash tests the end marker after advancing.
    // Even when the last two cells match, the marker is not submitted.
    internal static X2ReploidWork VisitFlash(ushort x, ushort y, ushort cameraX, ushort cameraY,
        byte flags, X2PlayerAnimationState? current, ReadOnlySpan<byte> bank2F)
    {
        int clocks;
        X2PlayerAnimationState pose;
        if (current is { } previous)
        {
            clocks = 98 + 62;
            pose = X2ActorAnimationWork.Advance(previous, bank2F, ref clocks);
            if ((pose.Flags & 128) != 0)
                return new(clocks + 286, pose, null);
            clocks += 46;
        }
        else
        {
            clocks = 244 + 62;
            pose = X2ActorAnimationWork.Set(bank2F, 8, 5, ref clocks);
        }

        var record = Submit(x, y, false, cameraX, cameraY, pose, ref clocks);
        if (!record.HasValue)
            throw new NotSupportedException("The explosion needs the off-screen release path.");
        return new(clocks, pose, new X2Cx4SpriteRecord(8, (byte)(pose.FrameFlags & 127), flags, y));
    }
}
