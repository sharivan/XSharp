using System.Buffers.Binary;
using XSharp.Engine.Demos;
using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

/// <summary>
/// X2 USA $984F normal entrance. Task zero owns the stage and READY.
/// The independent fade task in slot four yields with a two-visit delay.
/// The locked camera, empty object pools, no HDMA and resident command
/// pages are preconditions of this interval.
/// </summary>
internal sealed class X2ReadyAdmission : IX2ReadyAdmission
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
    public int FirstPost { get; }
    public int? InitialPostRelease { get; }
    public byte? TaskCounter { get; private set; }
    public X2StageOpening Ready { get; private set; }
    public bool PlayerRequested { get; private set; }
    internal X2SpawnDispatch? Spawn { get; private set; }
    internal bool PlayerDispatched => Spawn.HasValue;
    internal long Vector { get; private set; }
    internal ushort ReturnAddress { get; private set; }
    internal long Admission { get; private set; }
    internal long ControllerEntry { get; private set; }
    internal long PlayerCall { get; private set; }
    internal long PlayerReturn { get; private set; }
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

    // The transfer does not inspect the game pad. Determine the first
    // usable post before replay begins, then keep this same clock for READY.
    internal static IX2ReadyAdmission? Resume(BizHawkStart start)
    {
        if (start is not { Stage: 1, ReadyFrames: > 0, HealthCapacity: > 0 and <= 127 } ||
            start.InitialX2ControlBindings.Length != 6 || start.InitialX2ControlBindings.Span.Contains((byte)0) ||
            X2PortAdmission.Resume(start) is not { } incoming)
            return null;
        var ram = start.LowRam.Span;
        if (ram[0xD3] != 0 || ram[0x9FF] < 128 || !EmptyPools(ram))
            return null;
        try
        {
            while (!incoming.Admitted) incoming.Advance();
        }
        catch (NotSupportedException)
        {
            // An unreviewed timer edge can interrupt the receiver's idle
            // path. Keep the ordinary import and discard this partial clock.
            return null;
        }
        return new X2ReadyAdmission(incoming, (ushort)start.CameraY, ram[0x9FF], (byte)start.HealthCapacity);
    }

    private static bool EmptyPools(ReadOnlySpan<byte> ram)
    {
        for (int address = 0x0AE8; address < 0x0CC8; address += 32)
            if (ram[address] != 0) return false;
        for (int address = 0x0D18; address < 0x1518; address += 64)
            if (ram[address] != 0) return false;
        for (int address = 0x1518; address < 0x1818; address += 48)
            if (ram[address] != 0) return false;
        for (int address = 0x1818; address < 0x1D18; address += 32)
            if (ram[address] != 0) return false;
        return true;
    }

    void IX2ReadyAdmission.Advance() => Advance([]);

    internal X2ReadyAdmission(X2PortAdmission incoming, ushort cameraY, byte life, byte capacity)
    {
        if (!incoming.Admitted)
            throw new InvalidOperationException("Enter READY at the first ordinary stage post.");
        if (life < 128 || capacity is 0 or > 127)
            throw new ArgumentOutOfRangeException(nameof(life));
        FirstPost = incoming.Interrupts;
        InitialPostRelease = incoming.InitialPostRelease;
        TaskCounter = incoming.InitialTaskCounter;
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
        unchecked { TaskCounter++; } // $8105 INC $09CB, before restoring any task.
        // $8105 -> $8156, RTS, task dispatch and mode test at $96B0.
        const int restoreStage = 450 + 42 + 46 + 86;
        if (allocated && !Ready.HasReady)
        {
            // Resume accepts six enabled masks. Use the same $8105..CE75
            // dispatch and empty $0CC8 scan as subsequent player visits.
            timing.CompleteCheckpoint(X2NormalPlayerAdmission.FullyBoundDispatch);
            ControllerEntry = Clock.MasterCycles;
            timing.CompleteCheckpoint(X2MainActorWorkPlanner.NormalEntryMasterCycles);
            PlayerCall = Clock.MasterCycles;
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
        var work = image.IsEmpty && !records.IsEmpty
            ? X2Cx4SpriteWork.Ready(cameraY, records[0])
            : X2Cx4SpriteWork.Measure(image, cameraY, 16, records);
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

    // During the blocked transfer and READY, NMI samples the physical
    // pad but the mapped word at X+$36 does not change. $E52E sees the
    // pad at this admission and the previous mapped word from the save.
    IX2StageAdmission? IX2ReadyAdmission.DispatchPlayer(Engine.BaseEngine engine, BizHawkStart start, Engine.Keys pad)
    {
        var ram = start.LowRam.Span;
        var input = X2NormalPlayerAdmission.Decode(X2NormalPlayerAdmission.Pad(pad),
            BinaryPrimitives.ReadUInt16LittleEndian(ram[0xA0E..]),
            BinaryPrimitives.ReadUInt16LittleEndian(ram[0x9D6..]), start.InitialX2ControlBindings.Span);
        ushort inventory = 0;
        for (int slot = 1; slot <= 10; slot++)
            if ((ram[0x1FB9 + 2 * slot] & 0x40) != 0)
                inventory |= (ushort)(1 << slot);
        var spawn = DispatchPlayer(input, inventory, [], ram[0x1FD0]);
        return X2TeleportAdmission.Start(engine, start, this, input, inventory, spawn);
    }

    /// <summary>Run the first player request on the same hardware clock.
    /// The stage owner supplies the persistent inventory and port mapper.</summary>
    internal X2SpawnDispatch DispatchPlayer(X2MainControllerWork input, ushort inventory, ReadOnlySpan<byte> bank06, byte equipment)
    {
        if (!PlayerRequested || PlayerDispatched)
            throw new InvalidOperationException("Expected one pending entrance dispatch.");
        var work = X2SpawnDispatch.Measure(input, inventory, bank06, equipment, queue: Loader.Queue);
        timing.CompleteCheckpoint(work.IntrinsicMasterCycles);
        PlayerReturn = Clock.MasterCycles;
        Spawn = work;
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
