using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

/// <summary>
/// BSNESv115+ noninterlaced NTSC horizontal DMA during X2 sprite preparation.
/// Supports the paired indirect mode-two descriptors of $07:FE93 with
/// simultaneous runs of words. No row payload or next-field state is read.
/// </summary>
internal sealed class X2SpriteHdma
{
    internal enum Origin : byte { Lists, PostMain, PostTriggers, PostSmall, PostWeather, Weather, PostCamera }
    private const int RequestH = 1104;
    private const int VisibleLines = 224;
    private enum Transfer : byte { None, Words, Reload, End }
    private readonly Transfer[] transfers = new Transfer[VisibleLines];
    private int cyclesBeforeHalt = -1;

    internal int Lines { get; private set; }
    internal int MasterCycles { get; private set; }

    private X2SpriteHdma() { }

    internal static X2SpriteHdma? FromPublished(SnesNtscCpuClock clock, ReadOnlySpan<byte> memory,
        Origin origin = Origin.Lists)
    {
        if (memory.Length != X2SceneMemory.BytesPerFrame)
            throw new ArgumentException("Expected X2 low WRAM at sprite preparation.", nameof(memory));

        // $7E:2316 publishes the mask. A later weather visit can already
        // have cleared the descriptor request bits for the next NMI.
        if (memory[0xC4] == 0)
            return null;
        ReadOnlySpan<byte> channel5 = [0x42, 0x0D, 0x16, 9, 0, 0x7F];
        ReadOnlySpan<byte> channel4 = [0x42, 0x0F, 0x36, 9, 0, 0x7F];
        if (memory[0xC4] != 0x30 || !memory.Slice(0x8E0, 6).SequenceEqual(channel5) ||
            !memory.Slice(0x8E7, 6).SequenceEqual(channel4))
            throw new NotSupportedException("Expected the two published X2 weather channels.");

        // $07:FDDC builds three-byte indirect entries. The NMI copies
        // $0952..09A1 to $0902..0951. Only the published counts matter.
        var plan = new X2SpriteHdma();
        int line = 0;
        for (int offset = 0; ; offset += 3)
        {
            if (0x936 + offset >= 0x952)
                throw new NotSupportedException("Missing X2 weather HDMA terminator.");
            byte header = memory[0x916 + offset];
            if (header != memory[0x936 + offset])
                throw new NotSupportedException("The two X2 weather HDMA runs must reload together.");
            if (header == 0)
                break;
            int count = header & 127;
            if (header <= 0x80 || line + count > VisibleLines)
                throw new NotSupportedException("Expected repeated indirect words within the visible interval.");
            Array.Fill(plan.transfers, Transfer.Words, line, count);
            line += count;
            plan.transfers[line - 1] = Transfer.Reload;
        }
        if (line == 0)
            throw new NotSupportedException("Expected a nonempty pair of weather HDMA tables.");
        plan.transfers[line - 1] = Transfer.End;

        // The final two cycles of the preceding instruction determine
        // whether one more cycle must elapse before the CPU is halted.
        var (previous, last) = origin switch
        {
            Origin.Lists => (8, 8), // JSR $D36D
            Origin.PostMain => (6, 8), // $CF4D PLP
            Origin.PostTriggers => (8, 6), // $D07E RTS
            Origin.PostSmall => (8, 6), // $D02C RTS
            Origin.PostWeather => (8, 8), // $07:F6DD RTL
            Origin.Weather => (8, 8), // $00:F754 JSL
            Origin.PostCamera => (8, 6), // $00:DF08 RTS
            _ => throw new ArgumentOutOfRangeException(nameof(origin))
        };
        int sinceRequest = clock.HorizontalMasterCycles - RequestH;
        if (sinceRequest >= 0 && sinceRequest < previous + last && clock.Scanline < line)
            plan.cyclesBeforeHalt = sinceRequest < last ? 1 : 0;
        return plan;
    }

    internal void BeforeInstruction(SnesNtscCpuClock clock, ReadOnlySpan<byte> cycles, int duration)
    {
        int line = clock.Scanline;
        if (line == 0)
            throw new NotSupportedException("The next field requires a new HDMA setup.");
        if (line >= VisibleLines || transfers[line] == Transfer.None)
            return;
        int h = clock.HorizontalMasterCycles;
        if (h + duration < RequestH || (h >= RequestH && cyclesBeforeHalt < 0))
            return;

        // Crossing H=1104 requests HDMA. One more CPU bus or idle cycle
        // arms it, then the following cycle determines resume alignment.
        int offset = 0;
        foreach (byte cycle in cycles)
        {
            if (cyclesBeforeHalt == 0)
            {
                // Startup, one counter read per channel and two data bytes
                // each. Reload fetches two address words. On termination
                // the last channel only reads one indirect address byte.
                int phase = (int) ((clock.MasterCycles + offset) & 7);
                var dma = transfers[line] switch
                {
                    Transfer.Words => SnesDmaTiming.GetWork(phase, cycle, [2, 2]),
                    Transfer.Reload => SnesDmaTiming.GetWork(phase, cycle, [4, 4]),
                    Transfer.End => SnesDmaTiming.GetWork(phase, cycle, [4, 3]),
                    _ => throw new InvalidOperationException("Unexpected inactive HDMA request.")
                };

                // Debit only the extra time. Even the longest instruction
                // and reload fit between the refresh and the next scanline.
                // The caller still charges the entire CPU instruction once.
                clock.AdvanceCpuWork(dma.TotalMasterCycles);
                Lines++;
                MasterCycles += dma.TotalMasterCycles;
                cyclesBeforeHalt = -1;
                return;
            }
            if (cyclesBeforeHalt > 0)
                cyclesBeforeHalt--;
            if (h + offset < RequestH && h + offset + cycle >= RequestH)
                cyclesBeforeHalt = 1;
            offset += cycle;
        }
    }
}
