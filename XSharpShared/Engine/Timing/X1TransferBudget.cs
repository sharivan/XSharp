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
    public static int IntroGraphicsTicks { get; } = CountIntroGraphicsTicks();

    private static int CountIntroGraphicsTicks()
    {
        // $80:B2EB. During forced blank the decoder can use the OBJ and
        // scroll portion of the active stage's budget as well.
        static int Decode(int groups, int literals) =>
            Periods(5000 + 1804 * groups + 40 * literals + 328 * (groups / 32), 320000);

        int ticks = 2 + Decode(512, 2200) + 1; // $9DFD, $9E00, key $0A, $9E45
        // $80:B091, group 0. Decode then DMA each graphics page in order.
        ticks += Decode(188, 753) + 1;  // $39
        ticks += Decode(256, 879) + 3;  // $3A
        ticks += Decode(272, 1075) + 3; // $3B
        ticks += Decode(304, 1522) + 3; // $1F
        ticks++; // group terminator
        return ticks + Periods(0x3600, 0x400) + 1; // $80:B436 stage data and terminator
    }

    // $86:B6D9, group 8. Number of 8-byte groups, set flag bits in the
    // whole stream / through the last yield check, upload ticks, final DMA tiles.
    private readonly record struct Page(int Groups, int Literals, int PrefixLiterals, int Upload, int DmaTiles);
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
            int fixedCost = 5000 + 256 * dma + 328 * (page.Groups / 32);
            int prefix = Periods(fixedCost + 1804 * (page.Groups - 31) + 40 * page.PrefixLiterals, budget);
            int total = Periods(fixedCost + 1804 * page.Groups + 40 * page.Literals, budget);
            updates += prefix;
            if (total > prefix)
                tails |= 1UL << (updates - 1);
            updates += page.Upload;
            dma = page.DmaTiles;
        }
        return (updates + 1, tails); // queue terminator
    }
}
