using System;
using System.Buffers.Binary;

namespace XSharp.Engine.Parity;

internal readonly record struct X3CameraStripWork(int CpuMasterCycles, int QueueBytes, byte[] Payloads);

/// <summary>
/// X3 USA ordinary $B87B/$B889 calls from the active camera pass. Read the
/// sampled current and previous coordinates. Exclude the caller's JSR, map
/// tracking, initial fills and forced secondary rows. The count includes
/// queue headers. Only the payload lengths are passed to the NMI consumer.
/// </summary>
internal static class X3CameraStripClock
{
    public static X3CameraStripWork FromOrdinaryScan(ReadOnlySpan<byte> memory)
    {
        if (memory.Length != 8192)
            throw new ArgumentException("Expected X3 low WRAM.", nameof(memory));
        if (memory[0x1F2B] != 0)
            return new(0, 0, []); // $DA08 can leave an older coordinate pair in place.
        return FromPlanes(memory.Slice(0x1E58, 64), memory.Slice(0x1E98, 64));
    }

    internal static X3CameraStripWork FromPlanes(ReadOnlySpan<byte> foreground, ReadOnlySpan<byte> background)
    {
        if (background[1] == 8)
            throw new NotSupportedException("Secondary mode eight can issue forced rows independently of scroll.");

        Span<byte> payloads = stackalloc byte[16];
        int count = 0;
        int cpu = Layer(foreground, payloads, ref count, 916);
        cpu += Layer(background, payloads, ref count, 894);
        int cursor = count * 4;
        foreach (byte length in payloads[..count])
            cursor += length;
        return new(cpu, cursor, payloads[..count].ToArray());
    }

    private static int Delta(ReadOnlySpan<byte> camera, int previous, int current)
    {
        int old = BinaryPrimitives.ReadUInt16LittleEndian(camera[previous..]) & 0xFFF8;
        int now = BinaryPrimitives.ReadUInt16LittleEndian(camera[current..]) & 0xFFF8;
        return unchecked((short)(old - now)); // N from CMP, including $8000.
    }

    private static int Layer(ReadOnlySpan<byte> camera, Span<byte> payloads, ref int count, int setup)
    {
        if (camera[0] == 0)
            return 0;
        int x = Delta(camera, 0x22, 5);
        int y = Delta(camera, 0x24, 8);
        // $B895..B8A8 includes the two comparisons and the register pulls.
        int clocks = setup + (x == 0 ? 302 : 296) + (y == 0 ? 302 : 296) + 134;
        if (x != 0)
        {
            // $B91B draws sixteen cells. Crossing a page changes the source
            // and wraps the output within the same two 64-byte columns.
            clocks += (x < 0 ? 434 : 390) + 1960 + 626 + 16 * 1548 + 134;
            if ((camera[8] & 0xF0) != 0)
                clocks += 444 + 626;
            payloads[count++] = 64;
            payloads[count++] = 64;
        }
        if (y != 0)
        {
            // $BA32..BB68 emits an upper and a lower record per segment.
            // The last starting column splits eighteen cells as 1, 16, 1.
            clocks += (y < 0 ? 434 : 390) + 1624 + 18 * 1572 + 234;
            int remaining = 18;
            int cells = 16 - (camera[5] >> 4);
            while (true)
            {
                payloads[count++] = (byte)(4 * cells);
                payloads[count++] = (byte)(4 * cells);
                clocks += 1206 - 6;
                remaining -= cells;
                if (remaining == 0)
                    break;
                clocks += 172 + (remaining >= 16 ? 778 : 700);
                cells = System.Math.Min(remaining, 16);
            }
        }
        return clocks;
    }
}
