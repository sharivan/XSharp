using XSharp.Engine.Demos;
using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

/// <summary>Control and timer paths after a terminal $071D comparison.
/// All receiver times are relative to the initial CPU stop and use
/// the unrounded product of the two clock frequencies.</summary>
internal sealed class X2PortModeReceiver
{
    private const long C = X2PortState.CpuRate;
    private const long S = X2PortState.ReceiverRate;
    private const int TimerPeriod = 64 * 256;
    private readonly long origin;
    private readonly long initial;
    private readonly int firstPulse;
    private long phase, retainedHigh;
    private byte sequence;

    internal X2PortModeReceiver(long master, X2PortState state, int pulse, long terminal)
    {
        if (pulse is < 1 or > TimerPeriod) throw new ArgumentOutOfRangeException(nameof(pulse));
        origin = master;
        initial = state.ReceiverClock - state.CpuDebt(master) * S;
        firstPulse = pulse;
        phase = terminal;
    }

    internal long VisibleAt => checked(origin + phase / S + 1);
    internal long HighRewrite => checked(origin + retainedHigh / S + 1);

    private static long Sample(long first, long write, long period)
    {
        if (write <= first) return first;
        long skips = checked((write - first + period - 1) / period);
        return checked(first + skips * period);
    }

    internal static long FirstHeader(long high, long write) =>
        checked(Sample(high + 7 * C, write, 20 * C) + 73 * C);

    internal static long ReadMode(long echo, long write, long nextPulse)
    {
        // $0750..047B consumes 40 cycles. $02FC..046A takes 25.
        // A write between LDA and CMP retries the pair directly,
        // skipping the idle loop and its timer read.
        const int epilogue = 40, loop = 25, idle = loop + 21;
        long first = checked(echo + (2 * (epilogue + loop) + 7) * C);
        if (write <= first - 7 * C) throw new NotSupportedException("Mode before the idle loop.");
        long confirm = Sample(first + 8 * C, write, 2 * idle * C);
        long empty = (confirm - first - 8 * C) / (2 * idle * C);
        if (nextPulse <= 2 * (epilogue + empty * idle + 4) + 2)
            throw new NotSupportedException("Timer zero changed the receiver idle path.");
        long load = confirm - 8 * C;
        return write <= load ? load : checked(load + 24 * C);
    }

    private void Mode(long write, bool primary)
    {
        long elapsed = System.Math.DivRem(phase - initial, C, out long fraction);
        if (elapsed <= 0 || fraction != 0) throw new InvalidOperationException("Invalid receiver epoch.");
        // The terminal read drains timer zero 20 half cycles before the echo.
        long pulse = Sample(firstPulse, elapsed - 20, TimerPeriod);
        long accepted = ReadMode(phase, write, pulse - elapsed);
        // $056C with $C3 clear runs the eight mask tests and three clears.
        // $FA has a separate eight-cycle call before the reset.
        const int dispatch = 45, reset = 4036;
        phase = checked(accepted + (1 + 2 * (dispatch + (primary ? 8 : 0) + 8 + reset + 2 + 5)) * C);
        retainedHigh = checked(phase + 14 * C);
    }

    internal bool Compare(X2PortComparison check)
    {
        if (check.Poll == X2PortTransferPoll.Shadow)
            return true; // $8452 published 1 and the CPU-facing shadow was validated.
        if (check.Retries == 0)
        {
            if (check.Writes.Port0 is not long stamp || stamp < origin)
                throw new InvalidOperationException("A new comparison needs its port strobe.");
            long write = checked((stamp - origin) * S);
            switch (check.Poll)
            {
                case X2PortTransferPoll.Ready:
                    Mode(write, check.Selector == 0x12);
                    break;
                case X2PortTransferPoll.Header when check.BlockIndex == 0:
                    phase = FirstHeader(retainedHigh, write);
                    break;
                case X2PortTransferPoll.Data when check.ByteIndex == 0:
                    sequence = 0;
                    phase = checked(Sample(phase + 15 * C, write, 16 * C) + 49 * C);
                    break;
                case X2PortTransferPoll.Data:
                case X2PortTransferPoll.Header:
                    sequence = unchecked((byte)(sequence + 1));
                    int cost = check.Poll == X2PortTransferPoll.Data ? 65 : check.BlockLength == 0 ? 129 : 85;
                    phase = checked(X2ActivePortReceiver.NextRead(phase, write) + (cost + (sequence == 0 ? 4 : 0)) * C);
                    break;
                default:
                    throw new NotSupportedException("Unexpected port service.");
            }
        }
        // The old high byte is already $BB. The rewrite starts the first
        // header grid but does not gate the CPU's 16-bit readiness test.
        return checked((check.SampleAt - origin) * S) > phase;
    }
}

/// <summary>Resume a blocked $837B dependent, its remaining sibling and
/// the saved head. The caller advances one display interrupt per visit,
/// through the first normal scheduler admission at $8105.</summary>
public sealed class X2PortAdmission
{
    private readonly X2PendingPortBlock pending;
    private readonly long master;
    private readonly X2PortState state;
    private readonly int pulse;
    private X2PortModeReceiver? receiver;
    private int selection;
    private bool normal;
    private X2PortInterruptClock Cpu => pending.Processor;
    public SnesNtscCpuClock Clock => pending.Clock;
    public bool Admitted { get; private set; }
    public int Interrupts => Cpu.Timing.Count;
    internal int InitialPostRelease { get; private set; }
    internal byte InitialTaskCounter { get; private init; }
    public long LastVector => Cpu.Timing.LastEntry;
    internal X2BlockedNmiArrivals LastBlocked => Cpu.LastBlocked;
    internal long? ClearPost { get; private set; }
    public ushort ReturnAddress { get; private set; }
    public long UsableCycles => Cpu.Timing.Intrinsic + Cpu.InterruptWork + normalWork;
    private long normalWork;

    private X2PortAdmission(X2PendingPortBlock block, long clock, X2PortState registers, int firstPulse)
    {
        pending = block;
        master = clock;
        state = registers;
        pulse = firstPulse;
        ReturnAddress = block.ReturnAddress;
    }

    public static X2PortAdmission? Resume(BizHawkStart start)
    {
        if (start is not { InitialX2Port: { } registers, InitialMasterCycles: long clock,
                InitialX2ReceiverPulse: int pulse } || start.Game != Engine.Content.OriginalGame.X2)
            return null;
        return Resume(clock, registers, pulse, start.LowRam.Span);
    }

    internal static X2PortAdmission? Resume(long clock, X2PortState registers, int firstPulse, ReadOnlySpan<byte> ram)
    {
        // $8498 pulls the descriptor index and advances to $06:8088,Y.
        // The next byte is the last dependency of the stacked head.
        // $8475 returns to $963E with no other posted jobs.
        if (firstPulse is < 1 or > 16384 || ram.Length < 8192 ||
            ram[0x10] != 0 || ram[0x11] != 0x80 ||
            !ram[0x136..].StartsWith<byte>([0x97, 0x84, 41, 0x74, 0x84, 0x12, 0x3D, 0x96]) ||
            ram[0xA0] != 0 || ram[0xA1] != 0 || ram[0xA3] != 0)
            return null;
        for (int slot = 1; slot <= 6; slot++)
            if (ram[0x20 + slot * 0x20] != 0) return null;
        var pending = X2PendingPortBlock.Resume(clock, registers, ram);
        return pending == null ? null : new(pending, clock, registers, firstPulse) { InitialTaskCounter = ram[0x9CB] };
    }

    public void Advance() => Advance(null);

    internal void Advance(Action<X2PortComparison, bool, long, long>? observe)
    {
        if (Admitted) throw new InvalidOperationException("The pending scheduler pass is already admitted.");
        if (normal)
        {
            Admit();
            return;
        }
        if (receiver == null)
        {
            pending.Advance(observe == null ? null : (comparison, success) => observe(comparison, success, 0, 0));
            if (!pending.Complete)
            {
                ReturnAddress = pending.ReturnAddress;
                return;
            }
            receiver = new(master, state, pulse, pending.TerminalPhase);
        }
        else Cpu.ResumeInterrupt();

        while (!Cpu.AwaitingNmi)
        {
            if (Cpu.Boundary == X2PortTransferPoll.Completed)
            {
                // USA $09:8000 directory and header lengths only.
                if (selection == 0)
                    Cpu.ContinueSelection(new(0x5A, 0xB51D, [12, 548]), primary: false);
                else if (selection == 1)
                    Cpu.ContinueSelection(new(0x12, 0x87F4, [1934]), primary: true);
                else
                {
                    Suspend();
                    return;
                }
                selection++;
                continue;
            }
            var comparison = Cpu.Comparison;
            bool ready = receiver.Compare(comparison);
            observe?.Invoke(comparison, ready, receiver.VisibleAt, receiver.HighRewrite);
            Cpu.Advance(ready);
        }
        ReturnAddress = Cpu.InterruptedAt;
    }

    private void Suspend()
    {
        var timing = Cpu.Timing;
        // $963E JSR $815F, save slot zero, walk the six empty records.
        const int suspend = 46 + 22 * 3 + 22 + 22 + 24 + 22 + 24 + 38 + 14 + 38 + 22;
        const int next = 22 + 14 + 14 + 16 + 14 + 16;
        const int inactive = 16 + 16 + 22 + 30 + 16 + 16 + 16 + next;
        const int resetStack = 32 + 30 + 16 + 16 + 16 + 24 + 22 + 24 + 14 + 22;
        timing.CompleteCheckpoint(suspend + next + 5 * inactive + 22);
        ClearPost = Clock.MasterCycles;
        timing.CompleteCheckpoint(resetStack);
        // $812B clears the pending signal before the next interrupt posts again.
        InitialPostRelease = Interrupts;
        ReturnAddress = WaitForPost(timing);
        normal = true;
    }

    internal static ushort WaitForPost(X2GraphicsInterruptTiming timing)
    {
        // $8100 LDA samples before its last 8 clocks. The taken BEQ
        // samples before its last 6. Neither branch reads the next post.
        while (true)
        {
            if (timing.Instruction(32))
                return 0x8103;
            if (timing.Instruction(22, 6))
                return 0x8100;
        }
    }

    private void Admit()
    {
        normalWork = DeliverPost(Cpu.Timing, ReturnAddress);
        Admitted = true;
    }

    internal static long DeliverPost(X2GraphicsInterruptTiming timing, ushort interrupted)
    {
        timing.Enter();
        var work = X2NormalNmiWorkPlanner.Run(timing.Clock, [], []);
        timing.Return(work);
        long cycles = 94 + work.CpuMasterCycles + work.DmaMasterCycles + X2NormalNmiWorkPlanner.ReturnFromInterruptMasterCycles;
        // RTI restores Z. A preempted load still branches on the old zero.
        timing.CompleteCheckpoint((interrupted == 0x8103 ? 22 : 0) + 32 + 16);
        return cycles;
    }
}
