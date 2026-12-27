using System;

namespace XSharp.Engine.Timing;

/// <summary>Estimated work concurrent with task $60 in the X1 highway.
/// Units are master clocks, independent of renderer and host performance.</summary>
public readonly record struct X1HighwayWork(int Columns, int PlayerParts, bool Charging, bool Falling,
    int Traffic, int Exhaust, int FullShots, int TileRequests)
{
    internal const int DispatchBudget = 267500;
    internal int AdditionalClocks { get; init; }

    // When both halves of the cars, riders and fragments are accounted
    // for individually, use the same pass for dispatch and decoding.
    public int? MainClocks { get; init; }

    // $80:B5FE compares 8-pixel columns of the foreground and half-speed background.
    public static int ChangedColumns(int previous, int current) =>
        ((previous >> 3) == (current >> 3) ? 0 : 1) + ((previous >> 4) == (current >> 4) ? 0 : 1);

    // Rates estimated from the decoder progress on adjacent sweeps. One
    // controller can consume time even when every OBJ is horizontally culled.
    internal int Available => MainClocks is int cost ? DispatchBudget - cost : System.Math.Max(0, DispatchBudget - 22500 * Columns - 2000 * PlayerParts
        - (Charging ? 20000 : 0) - (Falling ? 8000 : 0) - 31000 * Traffic - 6500 * Exhaust - 12000 * FullShots - AdditionalClocks);
}

/// <summary>One sample of graphics tasks $10 and $60. Uploads share $1F25
/// with player and projectile DMA. A delayed completion consumes video input
/// without starting a new stage dispatch.</summary>
public readonly record struct X1GraphicsSample(int Group, int Key, bool Busy, int Tiles);

/// <summary>X1 USA Rev 1 $80:B091..B2E9. The asset itself is already in
/// the engine cache. Only the scheduling effect of the work is modeled.</summary>
public readonly record struct X1HighwayGraphics(int Group, int Page, int Progress, int Upload, int PreviousTiles)
{
    // $86:ACEE, $86:F6F7, $86:F1B7. Counts can be regenerated with
    // tools/parity/audit_x1_arrival_decode.py. See highway-graphics.md.
    private sealed record Descriptor(int Key, int Groups, int Literals, int PrefixLiterals, int[] Transfers, int[] PollLiterals = null)
    {
        internal int Total => 1804 * Groups + 40 * Literals + 328 * (Groups / 32);
        internal int LastPoll => Total - 1804 * 31 - 40 * (Literals - PrefixLiterals);

        // $80:B2C6 checks the remaining count before decrementing it.
        // Each prefix includes the group which made that check.
        internal int NextPoll(int progress)
        {
            if (progress == 0 || PollLiterals == null)
                return 0;
            for (int i = 0; i < PollLiterals.Length; i++)
            {
                int groups = (Groups % 32) + 1 + 32 * i;
                int cost = 1804 * groups + 40 * PollLiterals[i] + 328 * (i + 1);
                if (cost >= progress)
                    return cost;
            }
            return 0;
        }
    }

    private static readonly Descriptor Tile1F = new(0x1F, 304, 1522, 1369, [64, 0, 12]);
    private static readonly Descriptor Tile30 = new(0x30, 440, 1892, 1713, [64, 0, 46]);
    private static readonly Descriptor Tile1E = new(0x1E, 192, 814, 708, [48]);
    private static readonly Descriptor Tile2F = new(0x2F, 316, 1313, 1192, [64, 0, 15]);
    private static readonly Descriptor Tile35 = new(0x35, 72, 319, 192, [18]);
    private static readonly Descriptor Tile1D = new(0x1D, 784, 3335, 3203, [64, 0, 64, 0, 64, 0, 4],
        [87, 259, 364, 506, 618, 794, 926, 1083, 1180, 1320, 1452, 1587, 1726, 1821, 1951, 2087,
         2227, 2376, 2504, 2646, 2810, 2924, 3071, 3203]);
    private static readonly Descriptor[][] Pages =
    [
        [], // Loading before READY uses a different clock.
        [Tile1F, Tile30],
        [Tile1F, Tile1E],
        [Tile1E, Tile30],
        [new(0x2D, 696, 3345, 3230, [64, 0, 64, 0, 46]), Tile2F, new(0x23, 252, 848, 700, [63])],
        [new(0x21, 172, 700, 565, [43]), new(0x22, 184, 782, 686, [46]), Tile1F, Tile2F, Tile35],
        [new(0x58, 64, 338, 179, [16]), Tile35, Tile1D],
        [Tile1D, new(0x26, 132, 565, 417, [33], [12, 126, 288, 417])]
    ];

    // X1 USA Rev 1 $86:ACEE uses a stage directory before the group
    // directory. $86:F6F7 supplies the compressed size and source and
    // $86:F1B7 the upload list. A zero-length upload is a real task visit.
    // See docs/parity/penguin-stage-cave/graphics.md for the extraction.
    private static readonly Descriptor Tile4A = new(0x4A, 164, 702, 542, [41]);
    private static readonly Descriptor Tile09 = new(0x09, 80, 282, 176, [20]);
    private static readonly Descriptor[][] PenguinPages =
    [
        [],
        [Tile4A, Tile09],
        [new(0x25, 128, 557, 416, [0]), new(0x92, 128, 657, 496, [0]),
            new(0x3C, 128, 346, 253, [0]), new(0x7C, 60, 304, 149, [0]), Tile4A, Tile1F, Tile09],
        [Tile4A, new(0x58, 64, 338, 179, [16]), new(0x02, 312, 1639, 1480, [32, 0, 32, 0, 14])],
        [new(0x5F, 208, 689, 573, [52]), new(0x49, 768, 3398, 3254, [64, 0, 64, 0, 64]),
            new(0x8B, 108, 540, 415, [27]), new(0x36, 48, 263, 101, [12])],
        [new(0x81, 176, 802, 699, [44]), new(0x85, 320, 1232, 1103, [64, 0, 16]),
            new(0x19, 44, 236, 69, [11])],
        [new(0x61, 1016, 4296, 4152, [64, 0, 64, 0, 64, 0, 62]),
            new(0x62, 232, 1016, 865, [45, 13])]
    ];

    // Stage 07 object requests with measured decoder and upload windows.
    // $86:ACEE resolves the keys. The final poll and transfer lists can be
    // reproduced by audit_x1_arrival_decode.queue(rom, 7, group).
    private static readonly Descriptor Tile08 = new(0x08, 92, 456, 288, [23]);
    private static readonly Descriptor Tile58 = new(0x58, 64, 338, 179, [16]);
    private static readonly Descriptor Tile6C = new(0x6C, 312, 1358, 1326, [62]);
    private static readonly Descriptor[][] KuwangerPages =
    [
        [],
        [Tile09, new(0x00, 424, 1955, 1821, [32, 0, 32, 0, 32, 0, 16]), Tile08,
            new(0x67, 112, 141, 109, [12]), new(0x68, 172, 484, 452, [27])],
        [], [],
        [Tile58, new(0x72, 176, 637, 546, [38, 6]), Tile08, Tile6C],
        [Tile58, new(0x63, 92, 383, 285, [23]), Tile08, Tile6C],
        [], [],
        [Tile09, new(0x19, 44, 236, 69, [11]), new(0x36, 48, 263, 101, [12]),
            new(0x93, 40, 193, 44, [10]), new(0x87, 120, 503, 378, [30])]
    ];

    // Older transfer snapshots belong to the highway, stage zero.
    public int Stage { get; init; }

    private static Descriptor[] Queue(int stage, int group) => stage switch
    {
        0 when group > 0 && group < Pages.Length => Pages[group],
        7 when group > 0 && group < KuwangerPages.Length => KuwangerPages[group],
        8 when group > 0 && group < PenguinPages.Length => PenguinPages[group],
        _ => []
    };

    public static X1HighwayGraphics Start(int group) => Start(0, group);
    public static X1HighwayGraphics Start(int stage, int group) =>
        Queue(stage, group).Length > 0 ? new(group, 0, 0, 0, 0) { Stage = stage } : default;
    public bool Active => Group != 0;

    // A main pass which was delayed by the decoder must finish before
    // task $60 continues. No new controller tick runs in that interval.
    public int SuspendedClocks { get; init; }
    internal const int ResumeBudget = 335000; // Full NTSC interval minus estimated NMI work.

    public X1GraphicsSample CompletedDecode() => Active && Upload == 1
        ? new(Group, Queue(Stage, Group)[Page].Key, false, 0) : default;

    public bool IsValid()
    {
        if (!Active)
            return this == default;
        var pages = Queue(Stage, Group);
        if (pages.Length == 0 || (uint)Page > pages.Length || (uint)PreviousTiles > 255)
            return false;
        if (Page == pages.Length)
            return Upload == 0 && Progress == 0 && SuspendedClocks == 0;
        var descriptor = pages[Page];
        if (SuspendedClocks != 0)
            return SuspendedClocks is > 0 and < ResumeBudget && Upload == 0 && Progress > 0 &&
                descriptor.NextPoll(Progress) == Progress;
        return (uint)Upload <= descriptor.Transfers.Length &&
            (Upload == 0 ? (uint)Progress < descriptor.LastPoll : Progress == 0);
    }

    public X1HighwayGraphics Advance(X1HighwayWork work, out X1GraphicsSample sample, out bool overrun)
    {
        sample = default;
        overrun = false;
        var pages = Queue(Stage, Group);
        if (!Active || Page == pages.Length)
            return default; // $80:B10B consumes the terminator after the final upload.

        var job = pages[Page];
        int tiles = work.TileRequests;
        if (Upload == 0)
        {
            bool resuming = SuspendedClocks != 0;
            int clocks = resuming ? ResumeBudget - SuspendedClocks
                : work.Available - 256 * PreviousTiles - (Progress == 0 ? 5000 : 0);
            if (!resuming && work.MainClocks.HasValue && Progress != 0)
            {
                int nextPoll = job.NextPoll(Progress);
                // The task already in flight keeps the CPU up to the next
                // poll. Do not charge those clocks twice if both tasks fit.
                if (nextPoll > Progress + clocks)
                {
                    sample = new(Group, job.Key, true, tiles);
                    return this with { Progress = nextPoll, PreviousTiles = tiles, SuspendedClocks = nextPoll - Progress - clocks };
                }
            }
            int done = Progress + System.Math.Max(0, clocks);
            // $80:B2C6 polls before decrement. The final 31 groups cannot
            // yield, even if the interval ends partway through the copy.
            bool decoding = done < job.LastPoll;
            overrun = !decoding && done < job.Total;
            sample = new(Group, job.Key, done < job.Total, tiles);
            return this with
            {
                Progress = decoding ? done : 0, Upload = decoding ? 0 : 1,
                PreviousTiles = tiles, SuspendedClocks = 0
            };
        }

        // $80:B18B checks before a transfer, not after adding its length.
        // An explicit $FF delay also waits for room before advancing.
        int next = Upload;
        if (tiles < 32)
        {
            tiles += job.Transfers[Upload - 1];
            next++;
        }
        sample = new(Group, job.Key, false, tiles);
        return next > job.Transfers.Length
            ? this with { Page = Page + 1, Upload = 0, PreviousTiles = tiles }
            : this with { Upload = next, PreviousTiles = tiles };
    }
}
