using System.Buffers.Binary;

namespace XSharp.Gameplay.X2;

internal enum X2RisingDustPath : byte { Inactive, Initialize, Retire, OutsideX, OutsideY, Full, Submit }

internal readonly record struct X2RisingDustVisit(X2RisingDustPath Path, int YRaw, bool LoadFrame, int IntrinsicMasterCycles)
{
    internal bool Visible => Path is X2RisingDustPath.Submit or X2RisingDustPath.Full;
}

/// <summary>
/// $07:AB88 creates a small $10 effect with action $10 and preset $14.
/// $03:EACB consumes the preset. Later visits identify the active script
/// and mode, including the negative marker before the release visit.
/// </summary>
internal static class X2RisingDust
{
    internal const short Velocity = 0x100;
    private const byte Sheet = 0x17;

    internal static void Import(ReadOnlySpan<byte> slot, NativeAnimation animation)
    {
        if (slot.Length != 32 || slot[0] != 1 || slot[1] > 1 || slot[2] != 0x10 || slot[3] != 0 ||
            slot[10] != 0x10 || slot[11] != (slot[1] == 0 ? 0x14 : 0) || slot[17] != 0x34 ||
            BinaryPrimitives.ReadUInt16LittleEndian(slot[26..]) != 0 ||
            BinaryPrimitives.ReadInt16LittleEndian(slot[28..]) != Velocity)
            throw new NotSupportedException("Expected the X2 rising dust action and velocity.");

        if (slot[1] == 0)
        {
            // The old occupant's frame and priority have not been overwritten yet.
            animation.Set(Sheet, 0);
            return;
        }
        if (slot[18] != 0 || slot[22] != Sheet)
            throw new NotSupportedException("Expected the priority-zero X2 rising dust script.");

        var script = X2WaterVaporData.Get(0);
        ushort pointer = BinaryPrimitives.ReadUInt16LittleEndian(slot[20..]);
        int offset = pointer - script.Address;
        if (offset < 0 || offset % 3 != 0 || offset / 3 >= script.Entries.Length)
            throw new NotSupportedException("Unknown X2 rising dust animation entry.");
        var entry = script.Entries[offset / 3];
        if (slot[19] == 0 || slot[19] > entry.Duration || slot[15] != entry.Flags || slot[23] != (entry.Frame | 128))
            throw new InvalidDataException("Inconsistent X2 rising dust animation.");
        animation.Restore(Sheet, 0, pointer, slot[19]);
    }

    internal static X2RisingDustVisit Visit(NativeAnimation animation, bool initial, ushort x, int yRaw,
        ushort cameraX, ushort cameraY, bool priorityFull)
    {
        X2WallDustOriginalState before = initial ? default : new(animation.Remaining, animation.Flags,
            (byte) (animation.Frame | 128), animation.Address);
        bool load = false;
        X2RisingDustPath path;
        if (initial)
            path = X2RisingDustPath.Initialize;
        else if (animation.Marker)
            path = X2RisingDustPath.Retire;
        else
        {
            // $03:EBCB advances first. A newly reached marker still moves
            // and attempts submission on this visit. Fractions survive.
            load = animation.Advance();
            yRaw = (yRaw - Velocity) & 0xFFFFFF;
            if (unchecked((ushort) (x - cameraX + 32)) >= 320)
                path = X2RisingDustPath.OutsideX;
            else if (unchecked((ushort) ((yRaw >> 8) - cameraY + 16)) >= 256)
                path = X2RisingDustPath.OutsideY;
            else
                path = priorityFull ? X2RisingDustPath.Full : X2RisingDustPath.Submit;
        }
        int clocks = X2SmallObjectWorkPlanner.RisingDust(before, x - cameraX, (yRaw >> 8) - cameraY, priorityFull);
        return new(path, yRaw, load, clocks);
    }
}
