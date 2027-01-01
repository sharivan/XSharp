using System;

namespace XSharp.Engine.Parity;

/// <summary>
/// Direct mode zero on channels 7 and 6, writing WH0 and WH1. An ordinary
/// NMI installs the requested pointers and copies the shadow at $0952 to
/// $0902. During that display the producer can already be changing both.
/// </summary>
internal sealed class X3DialogueWindow
{
    // $7E:2166..218A replaces an untaken channel. $231B..232B wraps MVN.
    internal const int Setup = 2 * 392;
    internal const int Copy = 110 + 80 * 52;
    private readonly byte[] lines = new byte[225];

    private X3DialogueWindow() { }

    public static X3DialogueWindow? Prepare(ReadOnlySpan<byte> state)
    {
        if (state.Length != 8192)
            throw new ArgumentException("Expected X3 low WRAM.", nameof(state));
        if (state[0x8D1] == 0 && state[0x8D8] == 0)
            return null;
        if (!state[0x8D1..0x8DB].SequenceEqual<byte>([1, 0, 0x26, 2, 9, 0, 0, 1, 0, 0x27]) ||
            state[0x8DB] is not (9 or 11) || !state[0x8DC..0x8DF].SequenceEqual<byte>([9, 0, 0]))
            throw new NotSupportedException("Expected two direct dialogue window tables.");
        var program = new X3DialogueWindow();
        int first = state[0x8DB] - 2;
        program.Add(state.Slice(0x952, first));
        program.Add(state.Slice(0x952 + first, 24));
        return program;
    }

    private void Add(ReadOnlySpan<byte> counts)
    {
        // Zero ends the stream, even at the middle run of a closed window.
        // Each channel reloads on every live line, transferring only on
        // the first line of a run. The channels share one setup per line.
        int y = 0;
        for (int i = 0; i < counts.Length; i += 2)
        {
            int span = counts[i];
            if (span == 0) return;
            if (span >= 128)
                throw new NotSupportedException("Repeating HDMA needs a different data stride.");
            int end = System.Math.Min(lines.Length, y + span);
            lines[y] += 8;
            while (y < end) lines[y++] += 8;
            if (y == lines.Length) return;
        }
        throw new NotSupportedException("Unterminated dialogue window table.");
    }

    public enum Addressing { Ordinary, DirectIndexed, ModifyAbsolute, IndirectIndexed }

    public sealed class Scan
    {
        private readonly SnesNtscCpuClock clock;
        private readonly long lineZero;
        private readonly byte[] lines;
        private long request;
        private int line = -1;
        private bool pending;

        public bool Finished => request == long.MaxValue;
        public int Total { get; private set; }
        public int Requests => line + 1;

        public Scan(X3DialogueWindow program, SnesNtscCpuClock clock)
        {
            if (!clock.HasAbsoluteOrigin || clock.Scanline < 225)
                throw new NotSupportedException("The dialogue handler must return before line zero.");
            this.clock = clock;
            lines = program.lines;
            lineZero = clock.MasterCycles - clock.HorizontalMasterCycles + (262 - clock.Scanline) * 1364 -
                (clock.OddField && clock.Scanline <= 240 ? 4 : 0);
            request = lineZero + 12 + (lineZero & 7);
        }

        public void Actors(int cycles, ReadOnlySpan<byte> bus)
        {
            int remaining = cycles;
            foreach (byte width in bus)
            {
                if (width is not (6 or 8) || width > remaining)
                    throw new ArgumentException("Invalid actor bus width or excess work.", nameof(bus));
                remaining -= width;
                Cycle(width);
            }
            if (remaining != 0)
                throw new ArgumentException("Missing actor bus steps during dialogue.", nameof(bus));
        }

        private void Cycle(int width)
        {
            if (clock.MasterCycles >= request)
            {
                if (!pending)
                    pending = true; // One more CPU bus cycle before the halt.
                else
                {
                    int cost = line < 0 ? 24 : 8 + lines[line];
                    int used = 8 - (int)(clock.MasterCycles & 7) + cost;
                    int stall = used + width - used % width;
                    clock.AdvanceCpuWork(stall);
                    Total += stall;
                    pending = false;
                    line++;
                    request = line == lines.Length || lines[line] == 0 ?
                        long.MaxValue : lineZero + 1364 * line + 1104;
                }
            }
            if (clock.AdvanceCpuWork(width).VBlankEdges != 0)
                throw new NotSupportedException("Unexpected interrupt inside a window bus step.");
        }

        // CPU bus widths on the ordinary stationary camera, meters, sprite
        // builder, masked command and scheduler. Pushes, indexed direct page
        // accesses and absolute read-modify-writes have different idle slots.
        public void Instruction(int cycles, int last = 8, int stack = 0, Addressing mode = Addressing.Ordinary)
        {
            ReadOnlySpan<byte> steps = cycles switch
            {
                14 => [8, 6],
                20 => [8, 6, 6],
                22 when stack < 0 => [8, 6, 8],
                22 => [8, 8, 6],
                28 => [8, 6, 6, 8],
                30 when stack < 0 => [8, 6, 8, 8],
                30 when last == 6 => [8, 8, 8, 6],
                30 => [8, 8, 6, 8],
                36 => [8, 6, 6, 8, 8],
                38 when last == 6 => [8, 8, 8, 8, 6],
                38 when mode == Addressing.DirectIndexed => [8, 8, 6, 8, 8],
                38 => [8, 8, 8, 6, 8],
                42 => [8, 6, 6, 8, 8, 6],
                44 when stack == 3 => [8, 6, 6, 8, 8, 8],
                44 => [8, 8, 6, 8, 6, 8],
                46 when mode == Addressing.IndirectIndexed => [8, 8, 6, 8, 8, 8],
                46 when mode == Addressing.ModifyAbsolute => [8, 8, 8, 8, 6, 8],
                46 => [8, 8, 8, 6, 8, 8],
                54 => [8, 8, 8, 8, 6, 8, 8],
                62 => [8, 8, 8, 8, 6, 8, 8, 8],
                16 or 24 or 32 or 40 or 48 or 56 => [],
                _ => throw new NotSupportedException("Unknown dialogue instruction.")
            };
            if (steps.IsEmpty)
                for (int i = 0; i < cycles; i += 8)
                    Cycle(8);
            else
                foreach (byte width in steps)
                    Cycle(width);
        }
    }
}
