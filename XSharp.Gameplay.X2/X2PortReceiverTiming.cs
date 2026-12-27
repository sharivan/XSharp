using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

/// <summary>
/// Master clocks of the writes for the current comparison. Port0 is the
/// mode, token or sequence strobe. A null stamp means no write to that
/// register belongs to the current submission. No transferred data is read.
/// </summary>
public readonly record struct X2PortWrites(long? Port0, long? Port1, long? Port2, long? Port3);

/// <summary>
/// First master clock at which the expected reply is stable at the CPU
/// interface. The $83C5 word comparison requires both times separately.
/// </summary>
public readonly record struct X2PortVisibility(long LowAt, long? HighAt = null);

/// <summary>
/// Structural context at $83B6, $83C5, $8447, $83EB or $83FB. Indices
/// are zero based. A terminal header has length zero. Header and data
/// tokens are protocol counters and never contain the adjacent opaque byte.
/// SampleAt is the $2142 strobe for Shadow and $2140 for the other polls.
/// </summary>
public readonly record struct X2PortComparison(byte Selector, X2PortTransferPoll Poll,
    int? BlockIndex, int? BlockLength, int? ByteIndex, byte? Token, long Retries,
    X2PortWrites Writes, long SampleAt, long? HighSampleAt)
{
    /// <summary>Convert host-supplied visibility delays from the current $2140 write to absolute clocks.</summary>
    public X2PortVisibility AfterWrite(long lowDelay, long? highDelay = null)
    {
        if (Writes.Port0 is not long origin)
            throw new InvalidOperationException("This comparison has no preceding $2140 write.");
        if (lowDelay < 0)
            throw new ArgumentOutOfRangeException(nameof(lowDelay));
        if (highDelay is < 0)
            throw new ArgumentOutOfRangeException(nameof(highDelay));
        return new(checked(origin + lowDelay), checked(origin + highDelay));
    }

    /// <summary>The first operand can already have missed while the high byte is still to be read.</summary>
    public bool Acknowledged(X2PortVisibility visibility)
    {
        if (visibility.LowAt < 0 || visibility.HighAt is < 0)
            throw new ArgumentOutOfRangeException(nameof(visibility));
        if (visibility.HighAt.HasValue != HighSampleAt.HasValue)
            throw new ArgumentException("Supply two visibility times only at the readiness word.", nameof(visibility));
        return visibility.LowAt <= SampleAt &&
            (!HighSampleAt.HasValue || visibility.HighAt.GetValueOrDefault() <= HighSampleAt.Value);
    }
}

/// <summary>The transfer owner keeps CPU time, field service and the pending comparison.</summary>
public interface IX2PortTransferOwner
{
    X2PortComparison? PortComparison { get; }
    void AdvancePort(bool acknowledged);
}

/// <summary>Supply receiver-side latch times on the owner's live clock. Null means unknown.</summary>
public delegate X2PortVisibility? X2PortReceiver(X2PortComparison comparison);

public static class X2PortReceiverTiming
{
    /// <summary>
    /// Resolve exactly one comparison. False leaves the same comparison
    /// pending for an unavailable receiver. True includes a consumed retry.
    /// The receiver must not advance the owner or its clock.
    /// </summary>
    public static bool TryAdvancePort(this IX2PortTransferOwner owner, X2PortReceiver receiver)
    {
        ArgumentNullException.ThrowIfNull(owner);
        ArgumentNullException.ThrowIfNull(receiver);
        if (owner.PortComparison is not { } check)
            throw new InvalidOperationException("No X2 port comparison is pending.");
        var visibility = receiver(check);
        if (owner.PortComparison != check)
            throw new InvalidOperationException("The receiver changed the pending X2 comparison.");
        if (!visibility.HasValue)
            return false;
        owner.AdvancePort(check.Acknowledged(visibility.Value));
        return true;
    }
}

public sealed partial class X2PortTransferWork
{
    private readonly byte selector;
    private int nextWrite = -1;
    private X2PortWrites writes;
    private long retries;

    // Advance already owns every intrinsic cycle. Split that same work
    // before each STA for the clocked owners. CPU-only callers can continue
    // to use the original summary without running a receiver or clock.
    private void PrepareWrites(bool acknowledged)
    {
        retries = acknowledged ? 0 : checked(retries + 1);
        if (!acknowledged && Boundary != X2PortTransferPoll.Ready)
            return; // Shadow, header and data retries do not resubmit.

        writes = default;
        nextWrite = Boundary switch
        {
            X2PortTransferPoll.Ready or X2PortTransferPoll.Data => 0,
            X2PortTransferPoll.Header => 3,
            _ => -1
        };
    }

    // Intrinsic work from the start of this STA to the next CMP opcode.
    // A cursor exactly at the bank base after reading a header or a
    // prefetch means that its last byte took the longer carry path.
    private int WorkFromWrite => Boundary switch
    {
        X2PortTransferPoll.Ready => 30 + 22 + 24, // $83BD, REP, LDA
        X2PortTransferPoll.Header => nextWrite switch
        {
            3 => 30 + 244 + (SourceAddress == 0x8000 ? 56 : 0), // $8429
            2 => 30 + 158, // $8435
            1 => 30 + 74,  // $843E
            _ => 30        // $8444
        },
        X2PortTransferPoll.Data => 36 + (remaining == 0 ? 52 :
            58 + 124 + (SourceAddress == 0x8000 ? 56 : 0)), // $83F3 through $83EB or $83FB
        _ => throw new InvalidOperationException("Unexpected X2 port write.")
    };

    internal bool RunUntilVBlank(SnesNtscCpuClock clock, ref int work)
    {
        while (nextWrite >= 0)
        {
            int tail = WorkFromWrite;
            int prefix = work - tail;
            if (prefix < 0)
                throw new InvalidOperationException("A port write fell outside its CPU interval.");
            bool reached = X2OpeningWorkClock.RunUntilVBlank(clock, ref prefix);
            work = prefix + tail;
            if (!reached)
                return false; // Resume this instruction after the owner's display service.

            RecordWrite(clock);
        }
        return X2OpeningWorkClock.RunUntilVBlank(clock, ref work);
    }

    internal bool HasPrefetch => remaining != 0;

    internal void RecordWrite(SnesNtscCpuClock clock)
    {
        if (nextWrite < 0)
            throw new InvalidOperationException("No CPU port write is pending.");
        long stamp = At(clock, 30);
        if (Boundary == X2PortTransferPoll.Data)
        {
            // One 16-bit store. The interrupt cannot split its two bus cycles.
            writes = new(stamp, At(clock, 36), null, null);
            nextWrite = -1;
        }
        else
        {
            writes = nextWrite switch
            {
                3 => writes with { Port3 = stamp },
                2 => writes with { Port2 = stamp },
                1 => writes with { Port1 = stamp },
                _ => writes with { Port0 = stamp }
            };
            nextWrite--;
        }
    }

    internal X2PortComparison CompareAt(SnesNtscCpuClock clock)
    {
        if (Boundary == X2PortTransferPoll.Completed || nextWrite >= 0)
            throw new InvalidOperationException("The CPU has not reached a port comparison.");
        int? index = null, length = null, position = null;
        byte? token = null;
        if (Boundary is X2PortTransferPoll.Header or X2PortTransferPoll.Data)
        {
            index = block;
            length = block == blockSizes.Length ? 0 : blockSizes[block];
            if (Boundary == X2PortTransferPoll.Data)
            {
                position = length - remaining - 1;
                token = unchecked((byte) position.Value);
            }
            else if (block == 0)
                token = 0xCC;
            else
            {
                int next = (blockSizes[block - 1] + 3) & 255;
                token = (byte) (next == 0 ? 4 : next); // $8400 repeats after a zero wrap.
            }
        }
        // Three slow opcode/operand fetches then a six-clock I/O read.
        // The read strobe is four clocks before the end of its bus cycle.
        return new(selector, Boundary, index, length, position, token, retries, writes,
            At(clock, 26), Boundary == X2PortTransferPoll.Ready ? At(clock, 32) : null);
    }

    // A single CMP or STA spans at most one refresh. A line crossing
    // cannot reach another refresh within the remaining instruction.
    private static long At(SnesNtscCpuClock clock, int cycles)
    {
        int untilRefresh = clock.RefreshPosition - clock.HorizontalMasterCycles;
        return checked(clock.MasterCycles + cycles +
            (untilRefresh > 0 && untilRefresh <= cycles ? 40 : 0));
    }
}
