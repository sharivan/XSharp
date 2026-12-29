namespace XSharp.Gameplay.X2;

/// <summary>The next CPU comparison in the X2 USA $837B service.</summary>
public enum X2PortTransferPoll : byte
{
    Shadow, Ready, Header, Data, Completed
}

/// <summary>
/// CPU scheduling of $00:837B..8456. Only header lengths and the source cursor
/// are needed. This task has no access to payloads or receiving-device state.
/// The host supplies the outcome of each actual comparison. Immediate success
/// at every comparison gives a lower bound, never a receiver timing model.
/// </summary>
public sealed partial class X2PortTransferWork
{
    private readonly ushort[] blockSizes;
    private int block;
    private int remaining;
    private int cursor;

    public X2PortTransferPoll Boundary { get; private set; }
    public int EntryMasterCycles { get; }
    public long IntrinsicMasterCycles { get; private set; }
    public int BytesSent { get; private set; }
    public int BankCrossings => cursor >> 15;
    public int SourceAddress => 0x8000 | (cursor & 0x7FFF);

    // $83F9 has decremented X but has not reached the next $83DF.
    // Validate the source and protocol cursor against the descriptor,
    // then admit exactly one prefetch into the existing comparison loop.
    internal bool ResumeLastBlock(ushort count, ushort offset, byte echo, int debt)
    {
        if (Boundary != X2PortTransferPoll.Shadow || blockSizes.Length == 0 ||
            count == 0 || count >= blockSizes[^1] || debt is < 0 or > 12) return false;
        int sent = blockSizes[^1] - count;
        int earlier = 0;
        foreach (var length in blockSizes.AsSpan(0, blockSizes.Length - 1)) earlier += length;
        int next = cursor + blockSizes.Length * 4 + earlier + sent;
        if ((next & 0x7FFF) != offset || unchecked((byte)(sent - 2)) != echo) return false;
        cursor = next;
        block = blockSizes.Length - 1;
        BytesSent = earlier + sent;
        remaining = count;
        Boundary = X2PortTransferPoll.Data;
        IntrinsicMasterCycles = 22 - debt + 124 + AdvanceSource(1);
        return true;
    }

    /// <param name="selector">Only selector zero skips clearing and the shadow comparison.</param>
    /// <param name="firstHeader">Bank-local ROM address in $8000..FFFF.</param>
    /// <param name="blockSizes">Nonempty block lengths. The terminal header is implicit.</param>
    public X2PortTransferWork(byte selector, ushort firstHeader, ReadOnlySpan<ushort> blockSizes)
    {
        if (firstHeader < 0x8000)
            throw new ArgumentOutOfRangeException(nameof(firstHeader));
        if (blockSizes.Contains((ushort) 0))
            throw new ArgumentException("The terminal header must be omitted.", nameof(blockSizes));
        this.selector = selector;
        this.blockSizes = blockSizes.ToArray();
        cursor = firstHeader & 0x7FFF;
        // $837B..83A0 takes 434. A nonzero selector also clears 32 queue
        // bytes and two cursors, then samples the shadow once before $83B6.
        Boundary = selector == 0 ? X2PortTransferPoll.Ready : X2PortTransferPoll.Shadow;
        EntryMasterCycles = 434 + (selector == 0 ? 68 : 2506);
        IntrinsicMasterCycles = EntryMasterCycles;
    }

    /// <summary>
    /// Reviewed USA framing from native-port-transfers/x2.json. Includes only the
    /// $837B call body. The $11 nonzero-head selector has no dependent requests.
    /// </summary>
    public static X2PortTransferWork ForBootstrapService(X2BootstrapService service) => service switch
    {
        X2BootstrapService.Transfer00 => new(0, 0x812C, [20, 2783]),
        X2BootstrapService.Transfer01 => new(1, 0x8C2C, [7054]),
        X2BootstrapService.Transfer02 => new(2, 0xA7C3, [168, 252, 23824]),
        X2BootstrapService.Selector11 => new(0x11, 0x8688, [356]),
        _ => throw new ArgumentOutOfRangeException(nameof(service))
    };

    /// <summary>Charge the pending comparison through the next comparison or final RTS.</summary>
    public int Advance(bool acknowledged)
    {
        if (Boundary == X2PortTransferPoll.Completed)
            throw new InvalidOperationException("The port transfer has already returned.");

        int work;
        if (!acknowledged)
        {
            // CMP/BNE. The $83C5 word mismatch also resends the saved mode.
            work = Boundary == X2PortTransferPoll.Ready ? 180 : 52;
        }
        else
        {
            switch (Boundary)
            {
                case X2PortTransferPoll.Shadow:
                    Boundary = X2PortTransferPoll.Ready;
                    work = 146;
                    break;
                case X2PortTransferPoll.Ready:
                    work = 112 + Header();
                    break;
                case X2PortTransferPoll.Header when block == blockSizes.Length:
                    Boundary = X2PortTransferPoll.Completed;
                    work = 182; // Zero count still requires the final echo.
                    break;
                case X2PortTransferPoll.Header:
                    remaining = blockSizes[block];
                    // $83D0 reads the first byte without waiting for a previous sequence.
                    work = 68 + 142 + AdvanceSource(1) + Write();
                    break;
                case X2PortTransferPoll.Data when remaining != 0:
                    work = 46 + 14 + Write(); // $83EB..83F0, then send the prefetched byte.
                    break;
                default:
                    // $83FB..8402. Carry from the comparison advances the previous
                    // sequence by four. An exact wrap repeats ADC and its test.
                    int retry = (blockSizes[block++] & 255) == 253 ? 38 : 0;
                    work = 46 + 32 + retry + Header();
                    break;
            }
        }
        PrepareWrites(acknowledged);
        IntrinsicMasterCycles += work;
        return work;
    }

    private int Header()
    {
        Boundary = X2PortTransferPoll.Header;
        return 670 + AdvanceSource(4); // $8404..8444, including the terminal destination.
    }

    private int Write()
    {
        Boundary = X2PortTransferPoll.Data;
        BytesSent++;
        if (--remaining == 0)
            return 110; // $83F9 falls through to the final echo check.
        return 116 + 124 + AdvanceSource(1); // Taken branch and $83DF..83EA prefetch.
    }

    private int AdvanceSource(int bytes)
    {
        int bank = BankCrossings;
        cursor = checked(cursor + bytes);
        return (BankCrossings - bank) * 56; // LDY #0 and INC $12 replace the taken BPL.
    }
}

/// <summary>
/// Nonzero-head $8465 path. The caller owns the outer JSR/JSL. Visit each
/// dependent before the terminal byte, then run the primary transfer.
/// </summary>
public static class X2PortSelectorWork
{
    public const int AfterDependent = 64; // $8498..849A, restoring the saved index
    public const int AfterLongWrapper = 108; // $8462..8464

    /// <summary>From $8465 (or $8457) through the call to $848B.</summary>
    public static int StartNonzeroHead(byte selector, byte descriptorOffset, bool longWrapper = false) =>
        198 + (selector >= 0x89 ? 6 : 0) + (descriptorOffset >= 0x79 ? 6 : 0) + (longWrapper ? 196 : 0);

    /// <summary>From $848B up to the dependent or primary $837B entry.</summary>
    public static int Visit(byte currentIndex, bool terminal) =>
        (terminal ? 220 : 148) + (currentIndex >= 0x78 ? 6 : 0);
}
