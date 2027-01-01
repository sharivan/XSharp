using System.Buffers.Binary;

namespace XSharp.Gameplay.X2;

/// <summary>Bank $2F animation timing for actors that do not post player tile transfers.</summary>
internal static class X2ActorAnimationWork
{
    public static X2PlayerAnimationState Set(ReadOnlySpan<byte> bank, byte sheet, byte id, ref int clocks)
    {
        // $08:C690 obtains the animation directory from $2F:A000.
        if (bank.IsEmpty)
        {
            int start = X2EntryActorAnimation.Start(sheet, id);
            clocks += 1178;
            return Entry(bank, start, ref clocks);
        }
        if (bank.Length != 0x8000)
            throw new ArgumentException("Supply the complete X2 script bank.", nameof(bank));
        int directory = 0x2000 + 3 * sheet;
        int table = BinaryPrimitives.ReadUInt16LittleEndian(bank[directory..]) - 0x8000;
        int pointer = table + 2 * id;
        if (bank[directory + 2] != 0x2F || table < 0 || pointer + 2 > bank.Length)
            throw new InvalidDataException("Invalid X2 actor animation table.");
        int offset = table + BinaryPrimitives.ReadUInt16LittleEndian(bank[pointer..]);
        clocks += 1178;
        return Entry(bank, offset, ref clocks);
    }

    public static X2PlayerAnimationState Advance(X2PlayerAnimationState state, ReadOnlySpan<byte> bank, ref int clocks)
    {
        // $08:C673. A negative script flag adds the signed jump stored
        // immediately after the three-byte entry to that word's address.
        int offset = state.ScriptAddress - 0x8000;
        int loop = 0;
        var cell = bank.IsEmpty ? X2EntryActorAnimation.Read(offset, out loop) : Read(bank, offset);
        if (state.Remaining == 0 || state.Remaining > cell.Remaining ||
            state.Flags != cell.Flags || state.FrameFlags != cell.FrameFlags)
            throw new InvalidDataException("Inconsistent X2 actor animation.");
        if (state.Remaining > 1)
        {
            clocks += 232;
            return state with { Remaining = (byte) (state.Remaining - 1) };
        }
        offset += 3;
        clocks += 806;
        if ((state.Flags & 128) != 0)
        {
            if (bank.IsEmpty) offset = loop;
            else
            {
                if (offset + 2 > bank.Length)
                    throw new InvalidDataException("Missing X2 actor animation jump.");
                offset += BinaryPrimitives.ReadInt16LittleEndian(bank[offset..]);
            }
            clocks += 108;
        }
        return Entry(bank, offset, ref clocks);
    }

    private static X2PlayerAnimationState Entry(ReadOnlySpan<byte> bank, int offset, ref int clocks)
    {
        var cell = bank.IsEmpty ? X2EntryActorAnimation.Read(offset, out _) : Read(bank, offset);
        int low = offset & 255;
        clocks += low == 255 ? 12 : low == 254 ? 6 : 0;
        return cell;
    }

    private static X2PlayerAnimationState Read(ReadOnlySpan<byte> bank, int offset)
    {
        if (offset < 0 || offset + 3 > bank.Length || bank[offset] == 0)
            throw new InvalidDataException("Invalid X2 actor animation target.");
        return new(bank[offset], bank[offset + 1], (byte) (bank[offset + 2] | 0x80), (ushort) (offset + 0x8000));
    }
}
