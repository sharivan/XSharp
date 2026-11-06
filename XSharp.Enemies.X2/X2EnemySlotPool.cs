using System.Buffers.Binary;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Enemies.X2;

[Serializable]
internal readonly record struct X2EnemySlot(ushort Address, byte FractionX, byte FractionY)
{
    internal Vector ApplyFractions(Vector origin) => new(
        FixedSingle.FromPixelsAndSubPixels(origin.X.Floor(), FractionX),
        FixedSingle.FromPixelsAndSubPixels(origin.Y.Floor(), FractionY));
}

/// <summary>X2's first-free $0D18..10D7 big-object allocator, retaining unused slot bytes.</summary>
[Serializable]
internal sealed class X2EnemySlotPool
{
    internal const int Start = 0xD18, Stride = 64, Count = 15;
    private int startAddress, slotCount;
    private byte[] memory;
    private int[] owners;
    private bool imported;
    internal bool HasFree => Enumerable.Range(0, slotCount).Any(index => Word(index * Stride) == 0);

    internal X2EnemySlotPool() : this(Start, Count) { }
    internal X2EnemySlotPool(int startAddress, int slotCount)
    {
        this.startAddress = startAddress; this.slotCount = slotCount;
        memory = new byte[slotCount * Stride]; owners = Enumerable.Repeat(-1, slotCount).ToArray();
    }

    internal void ImportInitialState(ReadOnlySpan<byte> lowWram)
    {
        if (lowWram.Length != 8192) throw new ArgumentException("A complete initial low-WRAM record is required.", nameof(lowWram));
        if (imported) throw new InvalidOperationException("Initial pool state has already been imported.");
        if (owners.Any(owner => owner >= 0)) throw new InvalidOperationException("Import initial pool state before allocating content actors.");
        lowWram.Slice(startAddress, memory.Length).CopyTo(memory);
        for (int index = 0; index < slotCount; index++)
            owners[index] = Word(index * Stride) == 0 ? -1 : -2; // Reserved source actor awaiting a semantic port.
        imported = true;
    }

    internal bool TryAllocate(int owner, out X2EnemySlot slot)
    {
        if (owner < 0) throw new ArgumentOutOfRangeException(nameof(owner));
        if (owners.Contains(owner)) throw new InvalidOperationException("The actor already owns a native slot.");
        for (int index = 0; index < slotCount; index++)
        {
            int offset = index * Stride;
            if (Word(offset) != 0) continue;
            owners[index] = owner; memory[offset] = 1;
            slot = new((ushort)(startAddress + offset), memory[offset + 4], memory[offset + 7]);
            return true;
        }
        slot = default; return false;
    }

    internal void Release(int owner, Vector origin)
    {
        int index = Array.IndexOf(owners, owner);
        if (index < 0) return;
        int offset = index * Stride;
        memory[offset + 4] = (byte)(origin.X.RawValue >> 8);
        memory[offset + 7] = (byte)(origin.Y.RawValue >> 8);
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(offset + 5), unchecked((ushort)origin.X.Floor()));
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(offset + 8), unchecked((ushort)origin.Y.Floor()));
        memory.AsSpan(offset, 4).Clear(); memory.AsSpan(offset + 14, 2).Clear();
        owners[index] = -1;
    }

    private ushort Word(int offset) => BinaryPrimitives.ReadUInt16LittleEndian(memory.AsSpan(offset));
}
