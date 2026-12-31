using XSharp.Engine.Demos;
using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

/// <summary>
/// X2 USA $984F normal entrance. Task zero owns the stage and READY.
/// The independent fade task in slot four yields with a two-visit delay.
/// The locked camera, empty object pools, no HDMA and resident command
/// pages are preconditions of this interval.
/// </summary>
internal sealed class X2ReadyAdmission
{
    private readonly X2GraphicsInterruptTiming timing;
    private readonly ushort cameraY;
    private readonly byte capacity;
    private byte life;
    private int fadeDelay, brightness;
    private bool allocated;
    private ushort nextPost;

    internal X2ObjectGraphicsLoader Loader { get; } = new();
    internal SnesNtscCpuClock Clock => timing.Clock;
    internal X2StageOpening Ready { get; private set; }
    internal bool PlayerRequested { get; private set; }
    internal bool PlayerDispatched { get; private set; }
    internal long Vector { get; private set; }
    internal ushort ReturnAddress { get; private set; }
    internal long Admission { get; private set; }
    internal long Lists { get; private set; }
    internal long Command { get; private set; }
    internal long Restored { get; private set; }
    internal long ClearPost { get; private set; }
    internal long RetryCycles { get; private set; }

    internal X2Cx4SpriteRecord? ReadySprite(ushort cameraX) => Ready.Enabled
        ? new(0x19, (byte)(Ready.Image | 0x80), 0x32, unchecked((ushort)(cameraY + 112)))
        {
            OwnerAddress = 0x1CF8,
            X = unchecked((ushort)(cameraX + 128))
        } : null;

    internal X2ReadyAdmission(X2PortAdmission incoming, ushort cameraY, byte life, byte capacity)
    {
        if (!incoming.Admitted)
            throw new InvalidOperationException("Enter READY at the first ordinary stage post.");
        if (life < 128 || capacity is 0 or > 127)
            throw new ArgumentOutOfRangeException(nameof(life));
        timing = new(incoming.Clock);
        Vector = incoming.LastVector;
        ReturnAddress = incoming.ReturnAddress;
        this.cameraY = cameraY;
        this.life = (byte) (life & 127);
        this.capacity = capacity;
    }

    /// <summary>Admit one scheduler post. The final call stops before
    /// dispatching the player at $CEA4, with the same physical clock.</summary>
    internal void Advance(ReadOnlySpan<byte> image)
    {
        if (PlayerRequested)
            throw new InvalidOperationException("Stage control has passed to the player.");
        if (allocated)
        {
            ReturnAddress = nextPost;
            X2PortAdmission.DeliverPost(timing, ReturnAddress);
            Vector = timing.LastEntry;
        }
        Admission = Clock.MasterCycles;
        // $8105 -> $8156, RTS, task dispatch and mode test at $96B0.
        const int restoreStage = 450 + 42 + 46 + 86;
        if (allocated && !Ready.HasReady)
        {
            // $98D6 spawn, $E52E, $08:CB42, $CE73 and $CF4F.
            timing.CompleteCheckpoint(restoreStage + 116 + 102 + 2082 + 16 + 438 + 98 + 596);
            PlayerRequested = true;
            return;
        }

        bool installing = !allocated;
        if (installing)
        {
            // $9851 falls through to the last empty display, then
            // $9868 allocates READY and launches the brightness task.
            timing.CompleteCheckpoint(restoreStage + 140 + 16 + 218 + 46);
            Ready = X2StageOpening.BeginReady();
            allocated = true;
        }
        else
        {
            var before = Ready;
            int small = X2SmallObjectWorkPlanner.ScanNormal([ReadyWork(before)]);
            // $DDDC first copies position and speed, subsequent passes
            // take all four stationary comparisons. Each issues an empty
            // strip update. $DEDC holds the background on both axes.
            int foreground = 250 + (before.Script == 0 ? 668 : 2410) + 1002 + 1654;
            const int background = 3308;
            timing.CompleteCheckpoint(restoreStage + 140 + 22 + 52 + small + foreground + background + 46);
            Ready = before.AdvanceReady();
        }

        // $D25A refreshes and clamps the life meter before the lists.
        timing.CompleteCheckpoint(X2SpriteCommandWorkPlanner.HudToLists(life, capacity));
        life = System.Math.Min(life, capacity);
        Lists = Clock.MasterCycles;
        Span<X2Cx4SpriteRecord> records = stackalloc X2Cx4SpriteRecord[1];
        if (ReadySprite(0) is { } ready)
            records[0] = ready;
        else
            records = records[..0];
        timing.CompleteCheckpoint(X2SpriteCommandWorkPlanner.ListsToCommandMasterCycles(false, records.Length));
        Command = Clock.MasterCycles;
        var work = X2Cx4SpriteWork.Measure(image, cameraY, 16, records);
        var result = X2SpriteCommandClock.Run(Clock, work, previousResident: true, commandResident: true);
        if (result.NmiCount != 0)
            throw new NotSupportedException("Display work crossed a second interrupt.");
        Restored = Clock.MasterCycles;
        RetryCycles += 78L * (result.PageReads + result.CommandReads - 2);

        // $D2AA..D309, $9868 or $98C7..98D5, JSR $815F.
        int stage = installing ? 886 : Ready.HasReady ? 96 : 200;
        timing.CompleteCheckpoint(634 + stage + 338);
        // $817E reaches slot one, three inactive slots, fade, then
        // the shortened walk from slot five to $812B.
        timing.CompleteCheckpoint(150 + 3 * 228 + FadeVisit(installing) + 196);
        ClearPost = Clock.MasterCycles;
        timing.CompleteCheckpoint(134 + 82);
        nextPost = X2PortAdmission.WaitForPost(timing);
    }

    /// <summary>Run the first player request on the same hardware clock.
    /// The stage owner supplies the persistent inventory and port mapper.</summary>
    internal X2SpawnDispatch DispatchPlayer(X2MainControllerWork input, ushort inventory, ReadOnlySpan<byte> bank06, byte equipment)
    {
        if (!PlayerRequested || PlayerDispatched)
            throw new InvalidOperationException("Expected one pending entrance dispatch.");
        var work = X2SpawnDispatch.Measure(input, inventory, bank06, equipment, queue: Loader.Queue);
        timing.CompleteCheckpoint(work.IntrinsicMasterCycles);
        PlayerDispatched = true;
        return work;
    }

    private int FadeVisit(bool installing)
    {
        if (!installing)
        {
            if (fadeDelay == 0) return 228;
            if (--fadeDelay != 0) return 282;
        }
        // $8145 fresh task -> $864D, or $8156 -> $8616 on resume.
        int work = installing ? 278 + 100 : 388 + 42 + 22;
        if (brightness == 15)
            return work + 84 + 66 + 226; // $8618..8157 retires the slot.
        ++brightness;
        fadeDelay = 2;
        return work + (brightness == 15 ? 218 : 208) + 328 + 150;
    }

    internal static int ReadyWork(X2StageOpening before)
    {
        // $01:EABF..EB0C and the same $08:C690 / $08:C673 / $00:D859
        // paths as X2SmallObjectWorkPlanner. READY is the only submission.
        if (before.Script == 0)
            return 636 + 1178;
        if (before.DisplayDelay != 0)
            return 186;
        if (before.Remaining == 1)
            return 182 + 202; // $DB5C release
        int low = (before.Script + 3) & 255;
        int animation = before.Ticks > 1 ? 232 : 806 + (low == 255 ? 12 : low == 254 ? 6 : 0);
        return 250 + animation + 842;
    }
}
