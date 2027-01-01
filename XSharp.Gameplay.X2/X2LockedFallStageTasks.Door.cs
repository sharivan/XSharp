using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

public sealed partial class X2LockedFallStageTasks
{
    /// <summary>
    /// Resume the closing hatch at $01:DDCF after the movement restore request.
    /// Return the enemy pass entry clock and stop before the gate's $07:934F.
    /// Only vacant items after this door and vacant enemies before the gate
    /// can be skipped without invoking another live controller.
    /// </summary>
    internal static long ReleaseGateDoor(SnesNtscCpuClock clock, Span<byte> memory, int itemSlot)
    {
        ArgumentNullException.ThrowIfNull(clock);
        if (memory.Length != X2SceneMemory.BytesPerFrame)
            throw new ArgumentException("Expected 8 KiB of initial X2 work RAM.", nameof(memory));
        if ((uint)itemSlot >= 16)
            throw new ArgumentOutOfRangeException(nameof(itemSlot));

        var door = memory.Slice(0x1518 + itemSlot * 48, 48);
        if (door[0] != 0xFF || door[1] != 8 || door[10] != 6 || door[11] != 0x80)
            throw new NotSupportedException("Expected an X2 closing hatch.");
        for (int i = itemSlot + 1; i < 16; i++)
            if (memory[0x1518 + i * 48] != 0)
                throw new NotSupportedException("Another item must run before the enemy pass.");

        int owner = 0;
        while (owner < 15 && memory[0xD18 + owner * 64] == 0)
            owner++;
        if (owner == 15)
            throw new NotSupportedException("Missing gate owner.");
        var gate = memory.Slice(0xD18 + owner * 64, 64);
        if (gate[0] != 1 || gate[1] != 0 || gate[10] != 14 || gate[11] != 0)
            throw new NotSupportedException("The first active enemy is not an entering gate.");

        // $08:DCDD checks the low seven health bits before player +$A5.
        // Paths include JSL and RTL. $01:DDD3 clears six holds, copies
        // saved Y speed and retires three words through $00:DB5C.
        bool alive = (memory[0x9FF] & 127) != 0;
        bool keepAction = (memory[0xA7D] & 16) != 0;
        int release = !alive ? 176 : keepAction ? 302 : 408;
        const int retire = 6 * 32 + 122 + 264 + 42 + 44 + 42;
        const int resumeItems = 22 + 32 + 22;
        const int vacant = 242;
        const int endItems = 48 + 22 + 14 + 24 + 24 + 16 + 22 + 42 + 22;
        int itemTail = retire + resumeItems + (15 - itemSlot) * vacant + endItems;
        if (clock.AdvanceCpuWork(release + itemTail).VBlankEdges != 0)
            throw new NotSupportedException("Interrupted X2 hatch release.");
        long enemies = clock.MasterCycles;
        // $00:CEE4 through $D211, its position save and $07:9329/$933C
        // selectors. The two pools have different strides but every direct
        // page is unaligned in both, hence the same vacant visit cost.
        const int firstGate = 100 + 174 + 422 + 2 * (30 + 46);
        if (clock.AdvanceCpuWork(firstGate + owner * vacant).VBlankEdges != 0)
            throw new NotSupportedException("Interrupted X2 gate dispatch.");

        if (alive && keepAction)
            memory[0xA7D] |= 0x20;
        else if (alive)
        {
            memory[0xA7B] = 0x9E;
            memory[0xA7D] &= 0x7F;
            memory[0xA46] = 0x80;
            memory[0xA08] = 0;
        }
        memory[0x1F25..0x1F2B].Clear();
        door[28..30].CopyTo(memory[0x9F4..]);
        door[..4].Clear();
        door[14..16].Clear();
        gate[5..7].CopyTo(gate[0x22..]);
        gate[8..10].CopyTo(gate[0x24..]);
        gate[14] &= 127;
        return enemies;
    }
}
