using System.Buffers.Binary;
using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

/// <summary>
/// $00:8457 with a nonzero descriptor head and an already posted display.
/// Read the USA directory and block lengths once. No payload or device is
/// needed. A host supplies each control comparison and acknowledges the
/// intervening blocked NMIs. The initial selector and the returns between
/// calls require an uninterrupted descriptor walk.
/// </summary>
internal sealed class X2PortSelectionClock
{
    private readonly X2PortTransferWork[] transfers;
    private readonly X2PortInterruptClock cpu;
    private byte descriptor;
    private int current;
    private long returnedAt;

    public bool AwaitingNmi => cpu.AwaitingNmi;
    public bool Complete { get; private set; }
    public bool ReturnedTo(SnesNtscCpuClock clock) => Complete && ReferenceEquals(cpu.Timing.Clock, clock) &&
        clock.MasterCycles == returnedAt;
    public X2PortComparison Comparison => cpu.Comparison;
    public int Interrupts => cpu.Timing.Count;
    public long LastVector => cpu.Timing.LastEntry;
    internal X2BlockedNmiArrivals LastBlocked => cpu.LastBlocked;
    public long? LastReturn { get; private set; }
    public long TransferEntry => cpu.CallEntry;
    public long LastComparisonBranch => cpu.LastComparisonBranch;

    public X2PortSelectionClock(SnesNtscCpuClock clock, byte selector, ReadOnlySpan<byte> image)
    {
        ArgumentNullException.ThrowIfNull(clock);
        const int bank = 6 * 0x8000;
        if (image.Length < 10 * 0x8000)
            throw new ArgumentException("Missing X2 USA transfer directory.", nameof(image));
        descriptor = image[bank + 0x77 + selector];
        byte head = image[bank + 0x87 + descriptor];
        if (head == 0)
            throw new NotSupportedException("A zero head requires the caller's X and cached selector.");

        var sequence = new List<X2PortTransferWork>();
        byte index = descriptor;
        while (image[bank + 0x88 + index] != 0xFF)
        {
            byte id = image[bank + 0x88 + index];
            sequence.Add(ReadTransfer(id, image));
            index = unchecked((byte) (index + 1));
            if (index == descriptor)
                throw new InvalidDataException("No terminator in the X2 descriptor.");
        }
        sequence.Add(ReadTransfer(head, image));
        transfers = sequence.ToArray();

        int work = X2PortSelectorWork.StartNonzeroHead(selector, descriptor, longWrapper: true) +
            X2PortSelectorWork.Visit(descriptor, transfers.Length == 1);
        if (clock.AdvanceCpuWork(work).VBlankEdges != 0)
            throw new NotSupportedException("Interrupted selector before the first X2 port call.");
        cpu = new(clock, transfers[0]);
    }

    private static X2PortTransferWork ReadTransfer(byte id, ReadOnlySpan<byte> image)
    {
        const int directory = 9 * 0x8000;
        int entry = directory + 3 * id;
        if (id is 0 or >= 100)
            throw new InvalidDataException("Expected a nonzero X2 USA port selector.");
        int start = BinaryPrimitives.ReadUInt16LittleEndian(image[entry..]) & 0x7FFF;
        int cursor = directory + 0x8000 * image[entry + 2] + start;
        if (cursor < directory + 300)
            throw new InvalidDataException("Port transfer points into its directory.");
        List<ushort> lengths = [];
        while (cursor <= image.Length - 4)
        {
            ushort count = BinaryPrimitives.ReadUInt16LittleEndian(image[cursor..]);
            if (count == 0 && lengths.Count > 0)
                return new(id, (ushort) (start | 0x8000), lengths.ToArray());
            if (count == 0 || cursor > image.Length - 4 - count)
                break;
            cursor += 4 + count;
            lengths.Add(count);
        }
        throw new InvalidDataException("Invalid X2 transfer header or extent.");
    }

    public void Advance(bool acknowledged)
    {
        cpu.Advance(acknowledged);
        Continue();
    }

    public void ResumeInterrupt()
    {
        cpu.ResumeInterrupt();
        Continue();
    }

    private void Continue()
    {
        if (cpu.AwaitingNmi || cpu.Boundary != X2PortTransferPoll.Completed)
            return;
        if (cpu.CallerWork != 0)
            throw new NotSupportedException("Interrupted X2 descriptor return.");
        LastReturn = cpu.FinalReturn;
        if (++current == transfers.Length)
        {
            cpu.Timing.CompleteCheckpoint(X2PortSelectorWork.AfterLongWrapper);
            returnedAt = cpu.Timing.Clock.MasterCycles;
            Complete = true;
            return;
        }
        descriptor = unchecked((byte) (descriptor + 1));
        bool primary = current == transfers.Length - 1;
        cpu.ContinueSelection(transfers[current], primary, descriptor);
    }
}
