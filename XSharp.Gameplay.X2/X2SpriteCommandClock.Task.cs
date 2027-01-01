using System.Buffers.Binary;
using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

/// <summary>
/// A display interrupt before $812B. The continuation is a bank-zero PC
/// where the instruction has been identified. CameraColumn is the absolute
/// 32-pixel directory index when interrupted inside a column visit.
/// </summary>
public readonly record struct X2BlockedSpriteNmi(long Entry, long Duration, ushort? Continuation, int? CameraColumn);

public readonly record struct X2PostedSpriteTaskResult(X2SpritePostMainResult Preparation, X2Cx4SpriteWork Work,
    X2SpriteCommandResult Command, long CommandReturn, long SlotOneEntry, X2BlockedSpriteNmi? BlockedNmi);

public static partial class X2SpriteCommandClock
{
    /// <summary>
    /// From $CF49 on a posted task zero to the $810A test of slot one.
    /// Supply live WRAM before the copy, a headerless image for metadata,
    /// and the two command cache states. The CPU clock advances, inputs
    /// remain read-only. Supply a placement buffer to reserve new actors
    /// during the camera scan. The updated item bank only affects the next
    /// actor pass. Requires the ordinary HUD and no active HDMA.
    /// A blocked NMI here consumes a display before the scheduler can
    /// acknowledge $09CE. The remaining task scan is outside this interval.
    /// </summary>
    public static X2PostedSpriteTaskResult FinishPostedTask(SnesNtscCpuClock clock, ReadOnlySpan<byte> memory,
        ReadOnlySpan<byte> image, bool previousResident, bool commandResident,
        X2TriggerPlacementBuffer? placements = null) =>
        FinishTriggerReturn(clock, memory, image, previousResident, commandResident, placements, held: false);

    // The held path has already counted its trigger headers. From $CF49
    // it shares HUD, priority lists and the command return with normal play.
    internal static X2PostedSpriteTaskResult FinishTriggerReturn(SnesNtscCpuClock clock, ReadOnlySpan<byte> memory,
        ReadOnlySpan<byte> image, bool previousResident, bool commandResident,
        X2TriggerPlacementBuffer? placements, bool held)
    {
        ArgumentNullException.ThrowIfNull(clock);
        ValidateTriggerReturn(memory, held);
        if (memory[0x30] != 3 || memory[0xA0] != 0 || memory[0xC3] != 0xB1 || memory[0xC4] != 0 ||
            memory[0xD0] != 2 || memory[0xD1] != 4 || memory[0xD2] != 4 || memory[0x1F36] != 0 ||
            memory[0x1F69] != 0 || memory[0x1F6A] != 0 || memory[0x1F6C] != 0)
            throw new NotSupportedException("Expected ordinary X2 task zero and short command cleanup.");

        var counts = memory.Slice(0xE8, 6);
        var work = MeasureLists(memory, image, beforeCopy: true, reserved: 16);

        var timing = new X2GraphicsInterruptTiming(clock);
        var bank = image.Length >= 0x2A * 0x8000 ? image.Slice(0x29 * 0x8000, 0x8000) : default;
        var prepared = Prepare(timing, memory, counts, bank, X2SpriteHdma.Origin.PostTriggers, out var preparation,
            placements: placements);
        var command = RunPrepared(timing, work, previousResident, commandResident);
        long returned = clock.MasterCycles;
        preparation.ReturnToSlotOne(knownCleanup: true);
        return new(prepared, work, command, returned, clock.MasterCycles, preparation.Interruption);
    }

    // At $D36D the HUD has published its reservation and the armor copy
    // is complete. In contrast $CF49 must predict both for a normal task.
    internal static X2Cx4SpriteWork MeasurePublishedLists(ReadOnlySpan<byte> memory, ReadOnlySpan<byte> image)
    {
        if (memory.Length < 0x2000)
            throw new ArgumentException("Expected low X2 WRAM.", nameof(memory));
        return MeasureLists(memory, image, beforeCopy: false, reserved: memory[0xE4]);
    }

    private static X2Cx4SpriteWork MeasureLists(ReadOnlySpan<byte> memory, ReadOnlySpan<byte> image,
        bool beforeCopy, int reserved)
    {
        var armor = X2SpriteArmor.Read(memory, beforeCopy);
        bool visible = memory[0x9E6] != 0;
        var (before, after) = QueueSizes(visible, memory.Slice(0xE8, 6), armor);
        Span<X2Cx4SpriteRecord> records = stackalloc X2Cx4SpriteRecord[
            before + armor.RecordCount + (visible ? 1 : 0) + after];
        ReadQueues(memory, 0, records[..before]);
        armor.CopyTo(records[before..]);
        if (visible)
            records[before + armor.RecordCount] = Record(memory, X2SceneMemory.PlayerAddress);
        ReadQueues(memory, 3, records[^after..]);
        return X2Cx4SpriteWork.Measure(image, BinaryPrimitives.ReadUInt16LittleEndian(memory[0x1E60..]),
            reserved, records);
    }

    private static X2Cx4SpriteRecord Record(ReadOnlySpan<byte> memory, int address)
    {
        var slot = memory[address..];
        return new(slot[22], slot[23], slot[17], BinaryPrimitives.ReadUInt16LittleEndian(slot[8..]))
        {
            OwnerAddress = (ushort)address
        };
    }

    private static void ReadQueues(ReadOnlySpan<byte> memory, int first, Span<X2Cx4SpriteRecord> destination)
    {
        int output = 0;
        for (int queue = first; queue < first + 3; queue++)
        {
            for (int i = 0; i < memory[0xE8 + queue]; i++)
            {
                int offset = 0x700 + 64 * queue + 2 * i;
                int address = BinaryPrimitives.ReadUInt16LittleEndian(memory[offset..]);
                // The reader consumes each pointer even if the queued actor
                // has already cleared its draw gate or retired. Fixed slots
                // and the short trigger headers are not priority records.
                if (!IsQueuedSlot(address))
                    throw new NotSupportedException("Expected an X2 priority pointer to an actor slot.");
                destination[output++] = Record(memory, address);
            }
        }
    }

    private static bool IsQueuedSlot(int address)
    {
        foreach (var pool in X2SceneMemory.Pools)
            if (pool.Start >= 0xB48 && pool.Stride >= 0x18 && address >= pool.Start && address < pool.End)
                return (address - pool.Start) % pool.Stride == 0;
        return false;
    }
}
