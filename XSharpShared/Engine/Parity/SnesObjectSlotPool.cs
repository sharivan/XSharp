using System;
using System.Buffers.Binary;
using System.Linq;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Parity;

[Serializable]
public readonly record struct SnesObjectSlot(ushort Address, byte FractionX, byte FractionY)
{
    public Vector ApplyFractions(Vector origin)
    {
        return new(
        FixedSingle.FromPixelsAndSubPixels(origin.X.Floor(), FractionX),
        FixedSingle.FromPixelsAndSubPixels(origin.Y.Floor(), FractionY));
    }
}

/// <summary>First-free SNES object slots, preserving fractional coordinates and unused bytes across reuse.</summary>
[Serializable]
public sealed class SnesObjectSlotPool
{
    private int stride;
    private int startAddress, slotCount;
    private byte[] memory;
    private int[] owners;
    private bool imported;
    public int FreeCount => Enumerable.Range(0, slotCount).Count(index => Word(index * stride) == 0);
    public bool HasFree => Enumerable.Range(0, slotCount).Any(index => Word(index * stride) == 0);

    public SnesObjectSlotPool(int startAddress, int stride, int slotCount)
    {
        if (startAddress < 0 || startAddress >= 8192)
            throw new ArgumentOutOfRangeException(nameof(startAddress));
        if (stride < 16)
            throw new ArgumentOutOfRangeException(nameof(stride));
        if (slotCount <= 0 || (long) startAddress + (long) slotCount * stride > 8192)
            throw new ArgumentOutOfRangeException(nameof(slotCount));
        this.startAddress = startAddress;
        this.stride = stride;
        this.slotCount = slotCount;
        memory = new byte[slotCount * stride];
        owners = Enumerable.Repeat(-1, slotCount).ToArray();
    }

    public void ImportInitialState(ReadOnlySpan<byte> lowWram)
    {
        if (lowWram.Length != 8192)
            throw new ArgumentException("A complete initial low-WRAM record is required.", nameof(lowWram));
        if (imported)
            throw new InvalidOperationException("Initial pool state has already been imported.");
        if (owners.Any(owner => owner >= 0))
            throw new InvalidOperationException("Import initial pool state before allocating content actors.");
        lowWram.Slice(startAddress, memory.Length).CopyTo(memory);
        for (int index = 0; index < slotCount; index++)
            owners[index] = Word(index * stride) == 0 ? -1 : -2; // Reserved source actor awaiting a semantic port.
        imported = true;
    }

    // Partial movie imports cannot replace live owners or reserve slots
    // for source actors that have no corresponding live engine entity.
    internal void RestoreVacantRecords(ReadOnlySpan<byte> lowWram) => RestoreVacantRecords(lowWram, slotCount);

    internal void RestoreVacantRecords(ReadOnlySpan<byte> lowWram, int recordCount)
    {
        if (lowWram.Length != 8192)
            throw new ArgumentException("A complete initial low-WRAM record is required.", nameof(lowWram));
        if ((uint)recordCount > (uint)slotCount)
            throw new ArgumentOutOfRangeException(nameof(recordCount));
        for (int index = 0; index < recordCount; index++)
        {
            int offset = index * stride;
            var source = lowWram.Slice(startAddress + offset, stride);
            if (owners[index] == -1 && Word(offset) == 0 && BinaryPrimitives.ReadUInt16LittleEndian(source) == 0)
                source.CopyTo(memory.AsSpan(offset, stride));
        }
    }

    internal bool TryRestoreOwner(int owner, int address, ReadOnlySpan<byte> record)
    {
        int offset = address - startAddress;
        if (owner < 0 || offset < 0 || offset >= memory.Length || offset % stride != 0 ||
            record.Length != stride || BinaryPrimitives.ReadUInt16LittleEndian(record) == 0)
            throw new ArgumentException("Invalid native actor record.");
        if (owners.Contains(owner) || owners[offset / stride] != -1 || Word(offset) != 0)
            return false;
        record.CopyTo(memory.AsSpan(offset, stride));
        owners[offset / stride] = owner;
        return true;
    }

    /// <summary>Resolve the current managed owner at the start of a native slot.
    /// A reserved record without a live owner cannot be resolved.</summary>
    internal bool TryGetOwner(ushort address, out int owner)
    {
        int offset = address - startAddress;
        if ((uint)offset < (uint)memory.Length && offset % stride == 0 && owners[offset / stride] >= 0)
        {
            owner = owners[offset / stride];
            return true;
        }

        owner = -1;
        return false;
    }

    internal bool TryGetOwnedSlot(int owner, out SnesObjectSlot slot)
    {
        int index = owner >= 0 ? Array.IndexOf(owners, owner) : -1;
        if (index < 0)
        {
            slot = default;
            return false;
        }
        int offset = index * stride;
        slot = new((ushort) (startAddress + offset), memory[offset + 4], memory[offset + 7]);
        return true;
    }

    public bool TryAllocate(int owner, out SnesObjectSlot slot) =>
        TryAllocate(owner, 0, slotCount, out slot);

    internal bool IsActive(int index)
    {
        if ((uint) index >= (uint) slotCount)
            throw new ArgumentOutOfRangeException(nameof(index));
        return memory[index * stride] != 0;
    }

    internal bool IsVacant(int index)
    {
        if ((uint) index >= (uint) slotCount)
            throw new ArgumentOutOfRangeException(nameof(index));
        return Word(index * stride) == 0;
    }

    internal ReadOnlySpan<byte> VacantRecord(int index) =>
        IsVacant(index) ? memory.AsSpan(index * stride, stride) : ReadOnlySpan<byte>.Empty;

    internal bool TryAllocateAt(int owner, int index, out SnesObjectSlot slot)
    {
        if ((uint) index >= (uint) slotCount)
            throw new ArgumentOutOfRangeException(nameof(index));
        return TryAllocate(owner, index, index + 1, out slot);
    }

    private bool TryAllocate(int owner, int first, int end, out SnesObjectSlot slot)
    {
        if (owner < 0)
            throw new ArgumentOutOfRangeException(nameof(owner));
        if (owners.Contains(owner))
            throw new InvalidOperationException("The actor already owns a native slot.");
        for (int index = first; index < end; index++)
        {
            int offset = index * stride;
            if (Word(offset) != 0)
                continue;
            owners[index] = owner;
            memory[offset] = 1;
            slot = new((ushort) (startAddress + offset), memory[offset + 4], memory[offset + 7]);
            return true;
        }
        slot = default;
        return false;
    }

    // An in-place form change keeps the whole live record, including fields
    // that the normal release / first-free allocation cycle clears.
    internal bool TryTransferOwner(int owner, int successor)
    {
        if (owner < 0 || successor < 0 || owners.Contains(successor)) return false;
        int index = Array.IndexOf(owners, owner);
        if (index < 0) return false;
        owners[index] = successor;
        return true;
    }

    public void Release(int owner, Vector origin) => Release(owner, origin, 0);

    internal void Release(int owner, Vector origin, byte displayAfterClear)
    {
        int index = owner >= 0 ? Array.IndexOf(owners, owner) : -1;
        if (index < 0)
            return;
        int offset = index * stride;
        memory[offset + 4] = (byte) (origin.X.RawValue >> 8);
        memory[offset + 7] = (byte) (origin.Y.RawValue >> 8);
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(offset + 5), unchecked((ushort) origin.X.Floor()));
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(offset + 8), unchecked((ushort) origin.Y.Floor()));
        Vacate(index);
        memory[offset + 14] = displayAfterClear;
    }

    // Type-2 camera records replace the position with controller words.
    // The dispatcher clears the same lifecycle bytes on either path.
    internal void ReleaseController(int owner)
    {
        int index = owner >= 0 ? Array.IndexOf(owners, owner) : -1;
        if (index >= 0)
            Vacate(index);
    }

    private void Vacate(int index)
    {
        int offset = index * stride;
        memory.AsSpan(offset, 4).Clear();
        memory.AsSpan(offset + 14, 2).Clear();
        owners[index] = -1;
    }

    /// <summary>Read retained object data for an owned slot. This is not a live CPU-object mirror.</summary>
    public byte ReadRetainedByte(int owner, int offset)
    {
        return memory[FieldOffset(owner, offset, 1)];
    }

    public ushort ReadRetainedWord(int owner, int offset)
    {
        return Word(FieldOffset(owner, offset, 2));
    }

    /// <summary>Record fields left by a controller for the next native allocation.
    /// The first four lifecycle bytes remain allocator-owned; Release clears them.</summary>
    public void WriteRetainedByte(int owner, int offset, byte value)
    {
        int at = WritableFieldOffset(owner, offset, 1);
        memory[at] = value;
    }
    public void WriteRetainedWord(int owner, int offset, ushort value)
    {
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(WritableFieldOffset(owner, offset, 2)), value);
    }

    // $03:EC4D addresses the slot saved at allocation, even if that slot
    // has since been released or assigned to a different controller.
    internal void DecrementRetainedCounter(ushort address, int offset)
    {
        int start = address - startAddress;
        if (start < 0 || start >= memory.Length || start % stride != 0)
            throw new ArgumentOutOfRangeException(nameof(address));
        if (offset < 4 || offset >= stride)
            throw new ArgumentOutOfRangeException(nameof(offset));
        memory[start + offset] = unchecked((byte) (memory[start + offset] - 1));
    }

    // X3 $01:84D0 addresses +$33 from a 32-byte record. Only a
    // following vacant row can accept a retained field through this API.
    internal bool TryWriteNextVacantByte(int owner, int offset, byte value)
    {
        if (owner < 0 || offset is < 4 or 14 or 15 || offset >= stride) return false;
        int next = Array.IndexOf(owners, owner) + 1;
        if (next == 0 || next >= slotCount || !IsVacant(next)) return false;
        memory[next * stride + offset] = value;
        return true;
    }

    private int FieldOffset(int owner, int offset, int length)
    {
        if (owner < 0)
            throw new ArgumentOutOfRangeException(nameof(owner));
        if (offset < 0 || offset > stride - length)
            throw new ArgumentOutOfRangeException(nameof(offset));
        int index = Array.IndexOf(owners, owner);
        if (index < 0)
            throw new InvalidOperationException("The actor does not own a native slot.");
        return index * stride + offset;
    }
    private int WritableFieldOffset(int owner, int offset, int length)
    {
        int at = FieldOffset(owner, offset, length);
        if (offset < 4)
            throw new ArgumentOutOfRangeException(nameof(offset), "Lifecycle bytes belong to the slot allocator.");
        return at;
    }

    private ushort Word(int offset)
    {
        return BinaryPrimitives.ReadUInt16LittleEndian(memory.AsSpan(offset));
    }
}
