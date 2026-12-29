using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

/// <summary>Receiver suspended at $071D. Only the control path of the
/// active block is represented. Keep fractional time through every retry.</summary>
internal sealed class X2ActivePortReceiver
{
    private const long C = X2PortState.CpuRate;
    private const long S = X2PortState.ReceiverRate;
    private byte sequence;
    private long phase;
    private readonly long origin;
    private bool started;

    internal X2ActivePortReceiver(X2PortState state, long master, int debt)
    {
        origin = master;
        sequence = state.Echo;
        phase = checked(state.ReceiverClock - debt * S);
    }

    internal static long NextRead(long acknowledgement, long write)
    {
        const long period = 16 * C;
        long first = checked(acknowledgement + 7 * C);
        if (write <= first) return first;
        long skipped = checked((write - first + period - 1) / period);
        return checked(first + skipped * period);
    }

    internal long VisibleAt => checked(origin + phase / S + 1);
    internal long Phase => phase;

    internal bool Compare(X2PortComparison comparison)
    {
        if (comparison.Retries == 0)
        {
            if (started)
            {
                if (comparison.Writes.Port0 is not long write || write < origin)
                    throw new InvalidOperationException("Missing port strobe for the next sequence.");
                phase = NextRead(phase, checked((write - origin) * S));
            }
            else if (comparison.Writes.Port0.HasValue)
                throw new InvalidOperationException("Expected the pending comparison at the saved CPU boundary.");

            sequence = unchecked((byte)(sequence + 1));
            int cost = comparison.Poll switch
            {
                X2PortTransferPoll.Data when comparison.Token == sequence => 65,
                X2PortTransferPoll.Header when started && comparison.BlockLength == 0 &&
                    comparison.Token != sequence => 129,
                _ => throw new NotSupportedException("The active receiver does not cover this request.")
            };
            phase = checked(phase + (cost + (sequence == 0 ? 4 : 0)) * C);
            started = true;
        }
        // A CPU write at a receiver read is visible. A CPU read at a
        // receiver write still sees the old sequence, hence strict >.
        return checked((comparison.SampleAt - origin) * S) > phase;
    }
}

/// <summary>Resumes an in-flight transfer after $83F9. Each visit runs
/// one blocked display service, then executes the interrupted uploader
/// until the next interrupt or the return to the selector. No callback
/// timings, comparison counts or transferred bytes are inputs.</summary>
public sealed class X2PendingPortBlock
{
    private readonly X2PortInterruptClock cpu;
    private readonly X2PortTransferWork transfer;
    private readonly X2ActivePortReceiver receiver;
    public SnesNtscCpuClock Clock { get; }
    public bool Complete => !cpu.AwaitingNmi && cpu.Boundary == X2PortTransferPoll.Completed;
    public int Interrupts { get; private set; }
    public ushort ReturnAddress => cpu.AwaitingNmi ? cpu.InterruptedAt : (ushort)0;
    public long? LastVector => cpu.LastVector;
    public long? ReturnInstruction => cpu.FinalReturn;
    public long CpuWork => transfer.IntrinsicMasterCycles + cpu.InterruptWork;
    public int WordsRemaining { get; private set; }
    public int BankCrossings => transfer.BankCrossings;
    internal X2PortInterruptClock Processor => cpu;
    internal long TerminalPhase => Complete ? receiver.Phase :
        throw new InvalidOperationException("No terminal echo yet.");

    private X2PendingPortBlock(long master, SnesNtscCpuClock clock, X2PortState registers, X2PortTransferWork transfer,
        X2PortInterruptClock cpu)
    {
        this.cpu = cpu;
        this.transfer = transfer;
        Clock = clock;
        WordsRemaining = registers.Remaining;
        receiver = new(registers, master, registers.CpuDebt(master));
    }

    public static X2PendingPortBlock? Resume(BizHawkStart start)
    {
        if (start is not { Game: OriginalGame.X2, InitialMasterCycles: long master, InitialX2Port: { } registers })
            return null;
        return Resume(master, registers, start.LowRam.Span);
    }

    internal static X2PendingPortBlock? Resume(long master, X2PortState registers, ReadOnlySpan<byte> ram)
    {
        // $09:80F9 is entry $53. Verify the selector, the active source
        // bank, the blocked post and the last block's physical cursor.
        if (ram.Length < 8192 || ram[0x9CE] != 0xFF || ram[0] != 0x53 || ram[2] != 0xF9 ||
            ram[0x12] is not (0x0B or 0x0C) || registers.CpuDebt(master) != 2) return null;
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(master);
        if (clock.Scanline != 225 || clock.HorizontalMasterCycles != 0) return null;
        var transfer = new X2PortTransferWork(ram[0], 0xF3A2, [4, 6, 5896]);
        var cpu = X2PortInterruptClock.ResumeLastBlock(clock, transfer, registers);
        if (cpu == null || !cpu.AwaitingNmi || transfer.BankCrossings != ram[0x12] - 0x0B)
            return null;
        return new(master, clock, registers, transfer, cpu);
    }

    public void Advance() => Advance(null);

    internal void Advance(Action<X2PortComparison, bool>? observe)
    {
        if (Complete) throw new InvalidOperationException("The pending transfer has already returned.");
        cpu.ResumeInterrupt();
        Interrupts++;
        while (!Complete && !cpu.AwaitingNmi)
        {
            var comparison = cpu.Comparison;
            bool ready = receiver.Compare(comparison);
            observe?.Invoke(comparison, ready);
            if (ready && comparison.Poll == X2PortTransferPoll.Data && transfer.HasPrefetch)
                WordsRemaining--;
            // The branch decision is made before a possible CMP preemption.
            // X2PortInterruptClock retains the chosen instruction across RTI.
            cpu.Advance(ready);
        }
    }
}
