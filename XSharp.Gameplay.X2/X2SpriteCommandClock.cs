using System.Buffers.Binary;
using XSharp.Engine.Parity;
using static XSharp.Gameplay.X2.X2SpriteCommandBoundary;

namespace XSharp.Gameplay.X2;

public readonly record struct X2SpritePreparationResult(long IntrinsicMasterCycles, int HdmaLines, int HdmaMasterCycles,
    long? NmiEntry, long NmiDuration, bool ReplacedIdle, bool AwaitingSample);

public readonly record struct X2SpritePostMainResult(long EventScanEntry, long HudEntry, long ListsEntry,
    X2SpritePreparationResult Work)
{
    /// <summary>Arrival at $CF4E, immediately before RTS.</summary>
    public long PostMainEntry { get; init; }

    /// <summary>Only present for an interval beginning at $CF2F, $07:F6C9 or $F758.</summary>
    public X2SpriteSmallPoolResult? SmallObjects { get; init; }
}

public readonly record struct X2SpriteSmallPoolResult(long PostSmallEntry, IReadOnlyList<X2RisingDustTiming> Effects)
{
    /// <summary>Entry at $CF39 after the ordinary $1F29 gate.</summary>
    public long? PoolEntry { get; init; }

    public IReadOnlyList<X2PaletteGateTiming> PaletteVisits { get; init; } = Array.Empty<X2PaletteGateTiming>();
    public long? WeatherEntry { get; init; }

    /// <summary>Only present when the interval includes the weather handler.</summary>
    public X2WeatherTiming? Weather { get; init; }
}

public readonly record struct X2PaletteGateTiming(ushort Address, long HandlerEntry, long HandlerReturn);

public readonly record struct X2RisingDustTiming(ushort Address, long HandlerEntry, long? DrawEntry,
    long HandlerReturn, bool Submitted);

public readonly record struct X2SpriteCommandResult(long Masked, long PageSelected, int PageReads,
    long CommandStarted, int CommandReads, long Restored, int NmiCount, long LastNmiEntry);

/// <summary>
/// Normal X2 USA $7E:2680 call on the delayed-sync BSNESv115+ path.
/// Assumes an idle, unlocked device, command zero, NTSC noninterlace,
/// pending $09CE and shadow $B1. Only $7F5E bit six gates the CPU.
/// </summary>
public static class X2SpriteCommandClock
{
    /// <summary>
    /// Advance from $D36D to $7E:2680 on a known CPU clock with an occupied
    /// display post. Supply the published $C4 and indirect tables in low WRAM,
    /// and $E8..ED counts in physical order, excluding the player. The three
    /// fixed slots are empty. This isolated interval excludes the preceding
    /// HUD and the device call. AwaitingSample indicates an unresolved NMI
    /// at that boundary. A fresh command clock would lose that pending line.
    /// </summary>
    public static X2SpritePreparationResult PrepareLists(SnesNtscCpuClock clock, ReadOnlySpan<byte> memory,
        bool playerVisible, ReadOnlySpan<byte> priorityCounts)
    {
        ArgumentNullException.ThrowIfNull(clock);
        var (before, after) = QueueSizes(playerVisible, priorityCounts);
        var hdma = X2SpriteHdma.FromPublished(clock, memory);
        var timing = new X2GraphicsInterruptTiming(clock);
        new X2SpritePreparationClock(timing, hdma).Run(before, playerVisible, after, priorityCounts);
        return Report(timing, hdma);
    }

    /// <summary>
    /// Start at $CF4E, after PLP, with the display post still pending.
    /// Supply low WRAM at that boundary and six live $E8..ED counts, before
    /// the caller clears them. Camera crossings need the stage's bank 29.
    /// Supports the ordinary player HUD, empty auxiliary slots and the
    /// final pause rejection. Active HDMA requires empty scanned columns.
    /// Work covers the entire interval through arrival at $7E:2680.
    /// </summary>
    public static X2SpritePostMainResult PrepareFromMain(SnesNtscCpuClock clock, ReadOnlySpan<byte> memory,
        ReadOnlySpan<byte> priorityCounts, ReadOnlySpan<byte> bank29 = default) =>
        Prepare(clock, memory, priorityCounts, bank29, X2SpriteHdma.Origin.PostMain);

    /// <summary>
    /// Start at $CF3C after the ordinary small-object RTS with $09CE occupied.
    /// The sixteen trigger headers and three auxiliary headers must be clear.
    /// The camera may scan empty columns. The remaining inputs and command
    /// boundary match PrepareFromMain. Work includes both pool scans.
    /// </summary>
    public static X2SpritePostMainResult PrepareAfterSmallObjects(SnesNtscCpuClock clock, ReadOnlySpan<byte> memory,
        ReadOnlySpan<byte> priorityCounts, ReadOnlySpan<byte> bank29 = default) =>
        Prepare(clock, memory, priorityCounts, bank29, X2SpriteHdma.Origin.PostSmall);

    /// <summary>
    /// Start at the weather handler's return to $F758. Supply the live
    /// $0000..1FFF state including the current $E8..ED lengths, before
    /// any later small objects run. The unique weather owner identifies
    /// the cursor. Later slots may be inactive or rising preset $14 dust.
    /// This read-only calculation leaves the supplied actor state alone.
    /// </summary>
    public static X2SpritePostMainResult PrepareAfterWeather(SnesNtscCpuClock clock, ReadOnlySpan<byte> memory,
        ReadOnlySpan<byte> bank29 = default) =>
        PrepareWeatherPool(clock, memory, null, bank29);

    /// <summary>
    /// Start at $07:F6C9, before an outgoing selector-two fade or a
    /// clear-weather load. Supply low WRAM at that instant, including the
    /// current logic counter, player, RNG, effects and prior queue counts.
    /// Upper WRAM must establish the positive refresh budget and the busy
    /// gate or head code used by this visit. The same published channels
    /// continue through the preparation interval. Memory remains read-only.
    /// </summary>
    public static X2SpritePostMainResult PrepareFromWeather(SnesNtscCpuClock clock, ReadOnlySpan<byte> memory,
        X2WeatherQueueInput queue, ReadOnlySpan<byte> bank29 = default) =>
        PrepareWeatherPool(clock, memory, queue, bank29);

    /// <summary>
    /// Begin at $CF2F after the normal camera RTS. Supply $E8..ED as
    /// they stand before the small-object scan. The weather inputs match
    /// PrepareFromWeather. Earlier slots may contain rising particles or
    /// routine-four palette actors outside their bank 06 activation bounds.
    /// Only a camera crossing needs bank 29. No input memory is modified.
    /// </summary>
    public static X2SpritePostMainResult PrepareAfterCamera(SnesNtscCpuClock clock, ReadOnlySpan<byte> memory,
        X2WeatherQueueInput queue, ReadOnlySpan<byte> bank06 = default, ReadOnlySpan<byte> bank29 = default) =>
        PrepareWeatherPool(clock, memory, queue, bank29, afterCamera: true, bank06: bank06);

    private static X2SpritePostMainResult PrepareWeatherPool(SnesNtscCpuClock clock, ReadOnlySpan<byte> memory,
        X2WeatherQueueInput? queue, ReadOnlySpan<byte> bank29, bool afterCamera = false,
        ReadOnlySpan<byte> bank06 = default)
    {
        ArgumentNullException.ThrowIfNull(clock);
        if (memory.Length != X2SceneMemory.BytesPerFrame)
            throw new ArgumentException("Expected X2 low WRAM at the small-pool boundary.", nameof(memory));
        Span<byte> counts = stackalloc byte[6];
        memory.Slice(0xE8, counts.Length).CopyTo(counts);
        QueueSizes(memory[0x9E6] != 0, counts);
        var pool = X2SpritePreparationClock.PlanWeatherPool(memory, counts, queue, afterCamera, bank06);
        var origin = afterCamera ? X2SpriteHdma.Origin.PostCamera :
            queue.HasValue ? X2SpriteHdma.Origin.Weather : X2SpriteHdma.Origin.PostWeather;
        return Prepare(clock, memory, counts, bank29, origin, pool);
    }

    private static X2SpritePostMainResult Prepare(SnesNtscCpuClock clock, ReadOnlySpan<byte> memory,
        ReadOnlySpan<byte> priorityCounts, ReadOnlySpan<byte> bank29, X2SpriteHdma.Origin origin,
        X2SmallPoolPlan? pool = null)
    {
        ArgumentNullException.ThrowIfNull(clock);
        var hdma = X2SpriteHdma.FromPublished(clock, memory, origin);
        bool afterSmall = origin == X2SpriteHdma.Origin.PostSmall || pool.HasValue;
        if (afterSmall)
            X2SpritePreparationClock.ValidatePostSmall(memory);
        if (memory[0x1F22] != 0 || memory[0x1F23] != 4 || Word(memory, 0x1F1F) != 0)
            throw new NotSupportedException("Expected the ordinary X2 player HUD.");
        if (memory[0x1F4F] != 0 || (memory[0xA56] & 1) != 0 || (memory[0xA13] & 0x10) != 0)
            throw new NotSupportedException("Expected the ordinary X2 pause check with no mapped edge.");
        if (memory[0xAE8] != 0 || memory[0xB08] != 0 || memory[0xB28] != 0)
            throw new NotSupportedException("Expected the three X2 auxiliary slots to be empty.");

        bool playerVisible = memory[0x9E6] != 0;
        var (before, after) = QueueSizes(playerVisible, priorityCounts);
        var timing = new X2GraphicsInterruptTiming(clock);
        var preparation = new X2SpritePreparationClock(timing, hdma);
        var (postMain, events, hud, lists) = preparation.BeforeLists(
            Word(memory, 0x1E7A), Word(memory, 0x1E7C), Word(memory, 0x1E5D), Word(memory, 0x1E60),
            memory[0x9FF], memory[0x1FD1], bank29, memory[0x1FAD], afterSmall: afterSmall, pool: pool);
        preparation.Run(before, playerVisible, after, priorityCounts);
        return new(events, hud, lists, Report(timing, hdma))
        {
            PostMainEntry = postMain,
            SmallObjects = preparation.SmallObjects
        };

        static ushort Word(ReadOnlySpan<byte> data, int address) =>
            BinaryPrimitives.ReadUInt16LittleEndian(data[address..]);
    }

    private static (int Before, int After) QueueSizes(bool playerVisible, ReadOnlySpan<byte> priorityCounts)
    {
        if (priorityCounts.Length != 6)
            throw new ArgumentException("Expected six X2 priority counts.", nameof(priorityCounts));
        foreach (byte count in priorityCounts)
            if (count > 32)
                throw new ArgumentException("An X2 priority queue holds at most 32 slots.", nameof(priorityCounts));
        int before = priorityCounts[0] + priorityCounts[1] + priorityCounts[2];
        int after = priorityCounts[3] + priorityCounts[4] + priorityCounts[5];
        if (before + after + (playerVisible ? 1 : 0) > 64)
            throw new ArgumentException("The X2 record buffer holds at most 64 slots.", nameof(priorityCounts));
        return (before, after);
    }

    private static X2SpritePreparationResult Report(X2GraphicsInterruptTiming timing, X2SpriteHdma? hdma) =>
        new(timing.Intrinsic, hdma?.Lines ?? 0, hdma?.MasterCycles ?? 0,
            timing.Count == 0 ? null : timing.LastEntry, timing.LastHandler.ElapsedMasterCycles,
            timing.ReplacedIdle, timing.AwaitingSample);

    /// <summary>
    /// Start just after JSL and return at $D2AA. The $7F48 cache check uses
    /// the preceding program bank. The later $7F4F write starts page zero.
    /// The caller supplies the residency at each operation and owns the
    /// surrounding PrepareNormal and ReturnToSlotOneMasterCycles work.
    /// No HDMA may occur inside the command call.
    /// </summary>
    public static X2SpriteCommandResult Run(SnesNtscCpuClock clock, X2Cx4SpriteWork work,
        bool previousResident, bool commandResident) =>
        RunPrepared(new(clock), work, previousResident, commandResident);

    // A transition on JSL's last cycle is still pending at $7E:2680.
    // Keep that line but report only NMIs accepted during this call.
    internal static X2SpriteCommandResult RunPrepared(X2GraphicsInterruptTiming timing, X2Cx4SpriteWork work,
        bool previousResident, bool commandResident)
    {
        if (work.DeviceCycles <= 0)
            throw new ArgumentException("Supply measured command-zero work.", nameof(work));
        var clock = timing.Clock;
        int priorInterrupts = timing.Count;
        long mask = 0, page = 0, command = 0, restore = 0, ready = 0;
        int pageReads = 0, commandReads = 0;
        X2SpriteCommandBoundary state = Entry;
        byte? gate = null;

        void Interrupt()
        {
            timing.Enter();
            timing.Return(X2BlockedNmiWorkPlanner.Run(clock));
        }

        void Charge(int cycles, int last = 8, bool implied = false)
        {
            if (timing.Instruction(cycles, last, implied))
                Interrupt();
        }

        long Write(int cycles, bool? enable = null, int? deviceCycles = null)
        {
            bool take = timing.Instruction(cycles, last: enable.HasValue ? 6 : 8, writeEnable: enable);
            long stamp = clock.MasterCycles;
            if (deviceCycles is int ticks)
                ready = Completion(clock, ticks, state == PageRead && timing.Count == priorInterrupts);
            if (take)
                Interrupt();
            return stamp;
        }

        while (state != Complete)
        {
            var step = X2SpriteCommandWorkPlanner.Advance(state, gate);
            long before = timing.Intrinsic;
            gate = null;
            switch (step.Next)
            {
                case IdleRead:
                case PageRead:
                case CommandRead:
                    if (state == Entry)
                    {
                        Charge(30, 6); // BRL
                        Charge(22); // PHA
                    }
                    else if (state == step.Next)
                    {
                        Charge(16);
                        Charge(22, 6); // AND and taken BNE
                    }
                    if (timing.ReadStatus(out long sample))
                        Interrupt();
                    if (step.Next == PageRead)
                        pageReads++;
                    if (step.Next == CommandRead)
                        commandReads++;
                    gate = sample < ready ? (byte) 0x40 : (byte) 0;
                    break;
                case InterruptsMasked:
                    Charge(16);
                    Charge(16);
                    Charge(40);
                    Charge(16);
                    mask = Write(38, enable: false);
                    break;
                case PageSelected:
                    Charge(28);
                    Charge(40);
                    Charge(16);
                    Charge(40);
                    Charge(14, 6, implied: true);
                    page = Write(40, deviceCycles: previousResident ? 0 : CacheFill);
                    break;
                case CommandStarted:
                    Charge(16);
                    Charge(16);
                    Charge(14, 6, implied: true);
                    command = Write(40, deviceCycles: work.DeviceCycles + (commandResident ? 0 : CacheFill));
                    break;
                case InterruptsRestored:
                    Charge(16);
                    Charge(16);
                    Charge(40);
                    restore = Write(30, enable: true);
                    break;
                case Complete:
                    Charge(44); // RTL, with a final bank pull
                    break;
                default:
                    throw new InvalidOperationException("Unexpected sprite command boundary.");
            }
            if (timing.Intrinsic - before != step.IntrinsicMasterCycles)
                throw new InvalidOperationException("Instruction work disagrees with the command boundary.");
            state = step.Next;
        }
        int count = timing.Count - priorInterrupts;
        return new(mask, page, pageReads, command, commandReads, restore, count, count == 0 ? 0 : timing.LastEntry);
    }

    private const int CacheFill = 256 * (1 + 4); // One wait per program word.

    private static long Completion(SnesNtscCpuClock clock, int deviceCycles, bool followsPageRead)
    {
        // The core defers coprocessor synchronization to scanline boundaries.
        // An idle device first observes a host write on the next synchronization
        // and may consume the clocks accumulated since the preceding one.
        const long cpuHz = 21_477_272;
        const long deviceHz = 20_000_000;
        long origin = clock.MasterCycles - clock.HorizontalMasterCycles;
        int line = clock.Scanline;
        bool odd = clock.OddField;
        // $26B8..$26C4. From the last successful LDA's start to the
        // command write takes 40 + 16 + 16 + 14 + 40. Its strobe is at +36.
        // After the line edge that strobe is at H=0..76. No refresh or
        // interrupt intervenes between it and the write on this path.
        const int pageReadToWrite = 126;
        int h = clock.HorizontalMasterCycles;
        bool knownPoll = followsPageRead && h is >= 90 and <= 166 && (h & 1) == 0;
        int firstOverrun = knownPoll ? PollOverrun(pageReadToWrite - h) : 0;
        long elapsed = 0;
        for (int lines = 1; ; lines++)
        {
            elapsed += odd && line == 240 ? 1360 : 1364;
            if (++line == 262)
            {
                odd = !odd;
                line = 0;
            }

            // The core debits the entire CPU step before ticking the
            // counters. For a masked command wait both crossings are
            // in known loops. Refresh stalls the CPU but not the device.
            long earliest = elapsed - 6, latest = elapsed + 6;
            if (knownPoll)
            {
                long intrinsic = elapsed - 40L * lines - h;
                earliest = latest = elapsed + PollOverrun(intrinsic) - firstOverrun;
            }

            // With unknown divider phase the device can have received
            // either floor or ceiling of the debit at the frequency ratio.
            long maximum = (latest * deviceHz + cpuHz - 1) / cpuHz;
            if (maximum <= deviceCycles)
                continue;
            long minimum = earliest * deviceHz / cpuHz;
            if (minimum <= deviceCycles)
                throw new NotSupportedException("Device retirement needs the exact coprocessor phase at this edge.");
            return origin + elapsed;
        }
    }

    // Both $7F5E loops execute a 40-clock long LDA, 16-clock AND and
    // 22-clock taken BNE. The nine eight-clock reads split into two
    // four-clock steps each. The last six clocks are a single idle.
    // A negative offset is in the iteration before the successful LDA.
    private static int PollOverrun(long offset)
    {
        int phase = (int) (offset % 78);
        if (phase < 0) phase += 78;
        return phase <= 72 ? (4 - phase % 4) % 4 : 78 - phase;
    }
}
