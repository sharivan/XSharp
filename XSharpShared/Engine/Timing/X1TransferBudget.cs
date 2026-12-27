using System;

namespace XSharp.Engine.Timing;

/// <summary>Calibrated USA Rev 1 task budgets for the X1 carrier encounter.
/// The return from a blocking call can precede the next stage dispatch.</summary>
public readonly record struct X1TransferBudget(int UploadTicks, int HeldTicks)
{
    // $80:86C6, $80:87B0. Units are bytes per video period including
    // acknowledgements. See docs/parity/x1-intro/music-clock.md.
    private const int BytesPerPeriod = 599, BankSetup = 164, SequenceSetup = 158;

    public static X1TransferBudget ForIntroMusic(byte command) => command switch
    {
        // Sequence bytes followed by the lengths of the preceding banks.
        0x11 => Music(1964, [4673, 1775, 1981]),
        0x23 => Music(228, [3710, 803, 64]),
        0x24 => Music(400, [3710, 803]),
        0x25 => Music(494, [4673, 1775, 1981]),
        0x26 => Music(658, [803]),
        _ => default
    };

    private static X1TransferBudget Music(int sequence, ReadOnlySpan<int> banks)
    {
        int cost = sequence + SequenceSetup;
        foreach (int length in banks)
            cost += BankSetup + length;
        return new(Periods(cost - BankSetup, BytesPerPeriod), Periods(cost, BytesPerPeriod));
    }

    private static int Periods(int work, int budget) => (work + budget - 1) / budget;

    // $80:9976, $9D9E. The checkpoint load resumes at $9DFD in the
    // blank-screen decoder. This costs more than an instantaneous asset
    // lookup even though XSharp already owns the decoded stage data.
    private static readonly (int Ticks, ulong Continuations) IntroGraphics = CountIntroGraphicsTicks();
    public static int IntroGraphicsTicks => IntroGraphics.Ticks;
    public static bool IntroGraphicsContinuesTask(int elapsed) =>
        (uint)elapsed < IntroGraphicsTicks && (IntroGraphics.Continuations & (1UL << elapsed)) != 0;

    private static (int, ulong) CountIntroGraphicsTicks()
    {
        // $80:B2EB, then $80:B091 group 0. The common page submits two
        // $0800-byte transfers before the first object page starts.
        ReadOnlySpan<Page> pages =
        [
            new(512, 2200, 2085, 1, 128), // $0A, then the $9E45 yield
            new(188, 753, 658, 1, 47),    // $39
            new(256, 879, 770, 3, 10),    // $3A
            new(272, 1075, 958, 3, 4),    // $3B
            new(304, 1522, 1369, 3, 12)   // $1F
        ];
        int ticks = 2, dma = 0; // $9DFD and $9E00
        ulong continuations = 0;
        foreach (var page in pages)
        {
            // Forced blank has no active stage pass. The caller waits for
            // the complete decode, including the last non-yielding slice.
            var (prefix, total) = page.PeriodCounts(dma, X1HighwayGraphics.ResumeBudget);
            if (total > prefix)
                continuations |= 1UL << (ticks + prefix);
            ticks += total + page.Upload;
            dma = page.DmaTiles;
        }
        ticks++; // group terminator
        return (ticks + Periods(0x3600, 0x400) + 1, continuations); // $80:B436 stage data and terminator
    }

    // Number of 8-byte groups, set flag bits in the whole stream and
    // through the last yield check, upload ticks and final DMA tiles.
    private readonly record struct Page(int Groups, int Literals, int PrefixLiterals, int Upload, int DmaTiles)
    {
        internal (int Prefix, int Total) PeriodCounts(int dma, int budget)
        {
            // $80:B2C6 tests before decrementing. The final 31 groups cannot yield.
            int fixedCost = 5000 + 256 * dma + 328 * (Groups / 32);
            int prefix = Periods(fixedCost + 1804 * (Groups - 31) + 40 * PrefixLiterals, budget);
            int total = Periods(fixedCost + 1804 * Groups + 40 * Literals, budget);
            return (prefix, total);
        }
    }

    // $86:B6D9, group 8.
    private static readonly Page[] ArrivalPages =
    [
        new(84, 480, 303, 1, 0),       // $6F
        new(64, 284, 140, 1, 0),       // $70
        new(164, 984, 801, 1, 0),      // $71
        new(768, 3398, 3254, 5, 64),   // $49
        new(248, 1154, 1005, 1, 62),   // $50
        new(132, 565, 417, 1, 33),     // $26
        new(1056, 5175, 5019, 1, 0)    // $51
    ];

    private static readonly (int Updates, ulong Tails) Arrival = BuildArrival();
    public static int ArrivalUpdates => Arrival.Updates;
    public static bool ArrivalOverruns(int elapsedUpdates) =>
        (uint)elapsedUpdates < Arrival.Updates && (Arrival.Tails & (1UL << elapsedUpdates)) != 0;

    private static (int, ulong) BuildArrival()
    {
        // $80:B2C6 tests the remaining count before decrementing. Once it
        // reaches 32, the last 31 groups run without another scheduler poll.
        // Only a video boundary crossed in that tail costs a stage update.
        const int budget = 267500;
        int updates = 0, dma = 0;
        ulong tails = 0;
        foreach (var page in ArrivalPages)
        {
            var (prefix, total) = page.PeriodCounts(dma, budget);
            updates += prefix;
            if (total > prefix)
                tails |= 1UL << (updates - 1);
            updates += page.Upload;
            dma = page.DmaTiles;
        }
        return (updates + 1, tails); // queue terminator
    }
}
