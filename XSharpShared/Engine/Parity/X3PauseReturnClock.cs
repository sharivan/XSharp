using System;
using System.Collections.Generic;
using System.IO;

namespace XSharp.Engine.Parity;

internal readonly record struct X3PauseDma(int At, int Halted, ushort Bytes);
internal readonly record struct X3PauseEvent(int Step, int Pc);
internal sealed record X3PauseSprites(ushort Camera, int Reserved, Cx4SpriteRecord[] Records);
internal sealed record X3PauseWork(int Service, X3PauseDma[] Transfers, byte[] Lines, int[] Task,
    X3PauseEvent[] Events, X3PauseSprites[] Commands, bool Active);
internal readonly record struct X3PausePoll(int DeviceCycles, int PageReads, int CommandReads);
internal sealed record X3PauseResult(int Stacked, int Vector, int Return, int Admission, int? Cleared,
    int Dma, int Hdma, int Requests, IReadOnlyList<X3PausePoll> Commands);

/// <summary>USA X3 scheduler from a suspended BEQ through the next active
/// main task. The input describes intrinsic CPU work at ordinary services,
/// direct channel 7 line counts and resident CX4 sprite commands. The
/// interrupt phase, busy reads and DMA stalls are calculated here.</summary>
internal sealed class X3PauseReturnClock
{
    private readonly SnesNtscCpuClock clock;
    private long origin;
    private int resume = 0x8103;
    private bool active;

    public long MasterCycles => clock.MasterCycles;
    public SnesNtscCpuClock ActiveClock =>
        active ? clock : throw new InvalidOperationException("The scheduler is still waiting.");
    public (int Pc, int CompletedAt)? InterruptedWait => active ? null : (resume, Elapsed);

    public X3PauseReturnClock(long master, int remaining)
    {
        clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(master);
        if (clock.Scanline != 225 || clock.HorizontalMasterCycles != 0 || remaining is not (14 or 16))
            throw new ArgumentException("Expected a saved scheduler BEQ at the start of VBlank.");
        origin = master;
        clock.AdvanceCpuWork(remaining);
    }

    private int Elapsed => checked((int)(clock.MasterCycles - origin));

    public X3PauseResult Advance(X3PauseWork work, ReadOnlySpan<byte> image)
    {
        if (active) throw new InvalidOperationException("The main task already resumed.");
        long lineZero = origin + 37 * 1364 - (clock.OddField ? 4 : 0);
        long next = lineZero + 225 * 1364;
        int stacked = resume;
        clock.AdvanceCpuWork(94);
        int vector = Elapsed;
        int dma = Service(work);
        int traceReturn = Elapsed;
        clock.AdvanceCpuWork(52); // RTI at $7E:2042
        // A suspended LDA leaves Z set at $8106. Take BEQ once before
        // re-reading the new post. The final untaken branch costs 16.
        clock.AdvanceCpuWork((stacked == 0x8106 ? 22 : 0) + 32 + 16);
        int admission = Elapsed;
        var scan = new Scan(clock, lineZero, work.Lines);
        var polls = new List<X3PausePoll>();
        int? cleared = null;
        int eventIndex = 0, pageReads = 0, device = 0;
        long ready = 0;
        for (int i = 0; i < work.Task.Length; i++)
        {
            scan.Step(work.Task[i]);
            if (eventIndex == work.Events.Length || work.Events[eventIndex].Step != i + 1) continue;
            switch (work.Events[eventIndex++].Pc)
            {
                case 0x7E26D4 when ready == 0 && pageReads == 0:
                    ready = Cx4DeviceTiming.Completion(clock, 0, false);
                    break;
                case 0x7E26D8 when ready != 0 && pageReads == 0:
                    pageReads = scan.ReadUntilReady(ready);
                    ready = 0;
                    break;
                case 0x7E26E1 when ready == 0 && pageReads != 0 && polls.Count < work.Commands.Length:
                    var command = work.Commands[polls.Count];
                    device = Cx4SpriteWork.Measure(image, command.Camera, command.Reserved, command.Records).DeviceCycles;
                    ready = Cx4DeviceTiming.Completion(clock, device, true);
                    break;
                case 0x7E26E5 when ready != 0 && pageReads != 0:
                    polls.Add(new(device, pageReads, scan.ReadUntilReady(ready)));
                    pageReads = 0;
                    ready = 0;
                    break;
                case 0x8131 when cleared == null:
                    cleared = Elapsed;
                    break;
                default:
                    throw new InvalidDataException("Invalid pause transfer or polling order.");
            }
        }
        if (ready != 0 || pageReads != 0 || polls.Count != work.Commands.Length ||
            eventIndex != work.Events.Length || work.Active == cleared.HasValue || clock.MasterCycles >= next)
            throw new InvalidDataException("Incomplete pause task or unsupported interrupt.");
        active = work.Active;
        if (!active)
        {
            resume = scan.NextInterrupt(next);
            origin = next;
        }
        return new(stacked, vector, traceReturn, admission, cleared, dma, scan.Total, scan.Requests, polls);
    }

    private int Service(X3PauseWork work)
    {
        if (work.Service <= 0 || (work.Service & 1) != 0)
            throw new InvalidDataException("Invalid pause service work.");
        int previous = 0, dma = 0;
        Span<ushort> bytes = stackalloc ushort[1];
        foreach (var transfer in work.Transfers)
        {
            if (transfer.At <= previous || transfer.At > work.Service || (transfer.At & 1) != 0 ||
                transfer.Bytes == 0 ||
                transfer.Halted is not (6 or 8)) throw new InvalidDataException("Unsupported pause DMA.");
            clock.AdvanceCpuWork(transfer.At - previous);
            previous = transfer.At;
            bytes[0] = transfer.Bytes;
            int stall = SnesDmaTiming.GetWork((int)(clock.MasterCycles & 7), transfer.Halted, bytes).TotalMasterCycles;
            clock.AdvanceCpuWork(stall);
            dma += stall;
        }
        clock.AdvanceCpuWork(work.Service - previous);
        return dma;
    }

    private sealed class Scan
    {
        private readonly SnesNtscCpuClock clock;
        private readonly long lineZero;
        private readonly byte[] runs;
        private long request;
        private int index, left;
        private bool pending;
        public int Total { get; private set; }
        public int Requests { get; private set; }

        public Scan(SnesNtscCpuClock clock, long lineZero, byte[] runs)
        {
            this.clock = clock;
            this.lineZero = lineZero;
            this.runs = runs;
            request = runs.Length == 0 ? long.MaxValue : lineZero + 12 + (lineZero & 7);
        }

        public void Step(int cycle)
        {
            // The exporter keeps unreviewed instructions indivisible.
            // They are safe only when no HDMA edge can intersect them.
            if (cycle < 0)
            {
                if ((cycle & 1) != 0 || cycle == int.MinValue) throw new InvalidDataException("Invalid CPU work.");
                clock.AdvanceCpuWork(-cycle);
                if (clock.MasterCycles > request)
                    throw new NotSupportedException("Need the bus steps for an instruction crossing HDMA.");
                return;
            }
            if (cycle is not (6 or 8)) throw new InvalidDataException("Invalid CPU cycle.");
            if (clock.MasterCycles >= request)
            {
                if (pending) Halt(cycle);
                else pending = true;
            }
            clock.AdvanceCpuWork(cycle);
        }

        private void Halt(int cycle)
        {
            // Setup then one request per visible scanline. In direct
            // non-repeat mode only the first line of each run transfers.
            int cost = 16;
            if (Requests != 0)
            {
                if (left == 0)
                {
                    if (index == runs.Length || runs[index] is 0 or >= 128)
                        throw new InvalidDataException("Expected a non-repeat channel 7 line count.");
                    left = runs[index++];
                    cost += 16;
                }
                left--;
            }
            int used = 8 - (int)(clock.MasterCycles & 7) + cost;
            int stall = used + cycle - used % cycle;
            clock.AdvanceCpuWork(stall);
            Total += stall;
            request = Requests == 225 ? long.MaxValue : lineZero + Requests * 1364 + 1104;
            Requests++;
            pending = false;
        }

        public int ReadUntilReady(long ready)
        {
            // The long LDA strobes four clocks before retirement. Each
            // failed poll appends AND, taken BNE and the next long LDA.
            int count = 1;
            while (clock.MasterCycles - 4 < ready)
            {
                if (++count > 512) throw new NotSupportedException("Unbounded CX4 wait.");
                Step(8); Step(8);
                Step(8); Step(8); Step(6);
                Step(8); Step(8); Step(8); Step(8); Step(8);
            }
            return count;
        }

        public int NextInterrupt(long next)
        {
            // $8103 LDA $09CE and $8106 BEQ. The CPU samples before
            // each instruction's last bus cycle, six clocks after H0.
            while (true)
            {
                Step(8); Step(8); Step(8);
                bool load = clock.MasterCycles >= next + 6;
                Step(8);
                if (load) return 0x8106;
                Step(8); Step(8);
                bool branch = clock.MasterCycles >= next + 6;
                Step(6);
                if (branch) return 0x8103;
            }
        }
    }
}
