using System;
using System.Collections.Generic;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Parity;

/// <summary>
/// Content allocation with optional SNES slot limits and stale fractions.
/// Ordinary engine content has no original-hardware capacity restriction.
/// The allocation policy is captured at construction and restored with snapshots.
/// </summary>
[Serializable]
public sealed class ContentObjectSlotPool
{
    private SnesObjectSlotPool native;
    private List<int> owners = [];
    public bool UsesNativeSlots => native != null;
    public int FreeCount => native?.FreeCount ?? int.MaxValue;
    public bool HasFree => native == null || native.HasFree;

    public ContentObjectSlotPool(int startAddress, int stride, int capacity, bool useNativeSlots)
    {
        // Validate the declared native geometry even when its limits are disabled.
        var pool = new SnesObjectSlotPool(startAddress, stride, capacity);
        if (useNativeSlots)
            native = pool;
    }

    /// <summary>Resolve a native link after a slot may have changed hands.
    /// Unrestricted content has no native slot addresses.</summary>
    public bool TryGetOwner(ushort address, out int owner)
    {
        owner = -1;
        return native != null && native.TryGetOwner(address, out owner);
    }

    public bool TryGetOwnedSlot(int owner, out SnesObjectSlot slot)
    {
        slot = default;
        return native != null && native.TryGetOwnedSlot(owner, out slot);
    }

    public bool TryAllocate(int owner, out SnesObjectSlot slot)
    {
        if (native != null)
            return native.TryAllocate(owner, out slot);
        if (owner < 0)
            throw new ArgumentOutOfRangeException(nameof(owner));
        if (owners.Contains(owner))
            throw new InvalidOperationException("The actor already owns a content allocation.");
        owners.Add(owner);
        // Address zero explicitly means no original slot identity or recycled fractions.
        slot = default;
        return true;
    }

    // Some effect slots also have logical occupants managed by the engine.
    // Reserve the precise index chosen after checking both sets of owners.
    public bool IsVacant(int index) => NativeMemory.IsVacant(index);

    /// <summary>The actor dispatcher reads the activity byte alone.
    /// Allocation checks the entire opening word through IsVacant.</summary>
    public bool IsActive(int index) => NativeMemory.IsActive(index);

    /// <summary>Inspect residual bytes before reuse. A live slot has no vacant record.</summary>
    public ReadOnlySpan<byte> VacantRecord(int index) => NativeMemory.VacantRecord(index);

    public bool TryAllocateAt(int owner, int index, out SnesObjectSlot slot) =>
        NativeMemory.TryAllocateAt(owner, index, out slot);

    /// <summary>Hand a live native record to a replacement without making the slot vacant.</summary>
    public bool TryTransferOwner(int owner, int successor) =>
        native != null && native.TryTransferOwner(owner, successor);

    public void Release(int owner, Vector origin) => Release(owner, origin, 0);

    /// <summary>Some handlers run the display check after clearing their
    /// slot. Complete both writes while the owner can still be identified.</summary>
    public void Release(int owner, Vector origin, byte displayAfterClear)
    {
        if (native != null)
            native.Release(owner, origin, displayAfterClear);
        else
            owners.Remove(owner);
    }

    /// <summary>Release a controller whose payload no longer stores an object position.</summary>
    public void ReleaseController(int owner)
    {
        if (native != null)
            native.ReleaseController(owner);
        else
            owners.Remove(owner);
    }

    public void ImportInitialState(ReadOnlySpan<byte> lowWram)
    {
        if (native == null)
            throw new InvalidOperationException("Source slot import requires original object-slot compatibility.");
        native.ImportInitialState(lowWram);
    }

    /// <summary>Seed recycled bytes only where both sides have a vacant slot at movie start.</summary>
    public void RestoreVacantRecords(ReadOnlySpan<byte> lowWram) => NativeMemory.RestoreVacantRecords(lowWram);

    /// <summary>Seed only the leading records saved by a temporary overlay.</summary>
    public void RestoreVacantRecords(ReadOnlySpan<byte> lowWram, int recordCount) =>
        NativeMemory.RestoreVacantRecords(lowWram, recordCount);

    public bool TryRestoreOwner(int owner, int address, ReadOnlySpan<byte> record) =>
        NativeMemory.TryRestoreOwner(owner, address, record);

    // Ordinary content has fresh objects without native slot identities/reuse.
    // Controllers must opt into these retained fields only in compatibility mode.
    private SnesObjectSlotPool NativeMemory => native ?? throw new InvalidOperationException("Retained native fields require original object-slot compatibility.");
    public byte ReadRetainedByte(int owner, int offset)
    {
        return NativeMemory.ReadRetainedByte(owner, offset);
    }

    public ushort ReadRetainedWord(int owner, int offset)
    {
        return NativeMemory.ReadRetainedWord(owner, offset);
    }

    /// <summary>Balance a child record against its saved native parent address after retirement or reuse.</summary>
    public void DecrementRetainedCounter(ushort address, int offset) =>
        NativeMemory.DecrementRetainedCounter(address, offset);

    /// <summary>Write one retained byte of the immediately following vacant record.
    /// Never crosses the pool, changes lifecycle state or overwrites another actor.</summary>
    public bool TryWriteNextVacantByte(int owner, int offset, byte value) =>
        native != null && native.TryWriteNextVacantByte(owner, offset, value);

    public void WriteRetainedByte(int owner, int offset, byte value)
    {
        NativeMemory.WriteRetainedByte(owner, offset, value);
    }

    public void WriteRetainedWord(int owner, int offset, ushort value)
    {
        NativeMemory.WriteRetainedWord(owner, offset, value);
    }
}
