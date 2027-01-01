using System;
using System.Buffers.Binary;

namespace XSharp.Engine.Parity;

/// <summary>
/// X3 bank-zero family selection inside an admitted $D957 record.
/// Include the caller-side JSL and RTS, excluding the actor body and
/// its RTL. The table is read from the authorized bank by the caller.
/// </summary>
internal readonly record struct X3ActorWrapperClock(byte Pool, byte Family)
{
    // Non-empty dispatch including JSL and RTS. The family selects
    // the address, the pool alone selects the wrapper instructions.
    public int ActiveCpuMasterCycles => Pool switch
    {
        1 => 186 + 42 + 62,
        < 5 => 360 + 42 + 62,
        < 8 => 42 + 62,
        _ => throw new ArgumentOutOfRangeException(nameof(Pool))
    };

    public (ushort Stub, int Entry) Dispatch(ReadOnlySpan<byte> bank, out int clocks)
    {
        // Same pool order as X3ActorSweepClock. The first five wrappers
        // clear +0E. All but $0B48 also save the integer origin at +22/24.
        // The late passes already did the index work in the sweep.
        ReadOnlySpan<int> tables = [0xF7A8, 0xF8A4, 0xF8D8, 0xF49B, 0xFA2F, 0xF527, 0xF6CF, 0xF6C8];
        if (Pool >= tables.Length)
            throw new ArgumentOutOfRangeException(nameof(Pool));
        if (bank.Length != 0x8000)
            throw new ArgumentException("Expected the upper half of X3 bank zero.", nameof(bank));

        clocks = ActiveCpuMasterCycles - 62;
        // Eight-bit ASL and TAX discard the top bit of the family.
        int slot = tables[Pool] - 0x8000 + ((Family << 1) & 255);
        ushort stub = BinaryPrimitives.ReadUInt16LittleEndian(bank[slot..]);
        int index = stub - 0x8000;
        if (index >= 0 && bank[index] == 0x60) return (stub, 0);
        if (index < 0 || index + 4 >= bank.Length || bank[index] != 0x22 || bank[index + 4] != 0x60)
            throw new ArgumentException("Unsupported X3 actor dispatch stub.", nameof(bank));

        clocks += 62; // JSL
        int entry = bank[index + 1] | bank[index + 2] << 8 | bank[index + 3] << 16;
        return (stub, entry);
    }
}
