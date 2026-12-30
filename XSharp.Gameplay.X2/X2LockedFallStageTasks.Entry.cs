using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

internal readonly record struct X2LockedFallTail(X2NormalDisplayResult Display, long CameraEntry, long CameraReturn,
    bool PalettePending, byte PlayerPaletteRequests, int TileQueueBytes);

public sealed partial class X2LockedFallStageTasks
{
    [XSharp.Serialization.NamedSnapshotOnly] private readonly byte ownerSlot;

    /// <summary>
    /// $07:934F, after the actor selected its entry routine. The owner stages
    /// both requests before it reads $1F39. The timing of the blocked wait
    /// comes from the host's comparison outcomes. Skip it for a zero link.
    /// </summary>
    internal static X2PortSelectionClock? BeginGateRequest(SnesNtscCpuClock clock, byte link, ReadOnlySpan<byte> image)
    {
        ArgumentNullException.ThrowIfNull(clock);
        // Setup and JSL, $AD18 through RTL, then either BEQ or LDA and JSL.
        const int setup = 266 + 762;
        int work = setup + (link == 0 ? 110 : 182);
        if (clock.AdvanceCpuWork(work).VBlankEdges != 0)
            throw new NotSupportedException("Interrupted X2 gate setup before the port selection.");
        return link == 0 ? null : new(clock, 0x26, image);
    }

    /// <summary>$07:9377 JML to the palette service after the optional port selection.</summary>
    internal static void EnterGatePalette(SnesNtscCpuClock clock, X2PortSelectionClock? port)
    {
        ArgumentNullException.ThrowIfNull(clock);
        if (port != null && !port.ReturnedTo(clock))
            throw new InvalidOperationException("Expected the caller at the return from the X2 control-port command.");
        if (clock.AdvanceCpuWork(32).VBlankEdges != 0)
            throw new NotSupportedException("Interrupted X2 palette tail call.");
    }

    /// <summary>
    /// Resume the setup visit at $00:B1A8, after any control-port command
    /// and before the first slot-one visit. The actor has already registered
    /// both requests. Do not dispatch its update or the player again.
    /// </summary>
    internal static (X2LockedFallStageTasks Tasks, X2LockedFallTail Tail) ResumeGateRequest(
        X2NormalGameplayClock gameplay, ReadOnlySpan<byte> memory, ReadOnlySpan<byte> image,
        Func<ushort, ushort, byte> readTile, bool previousResident, bool commandResident)
    {
        var tasks = new X2LockedFallStageTasks(gameplay, memory, atPalette: true);
        if (gameplay.Loader.Phase != X2ObjectGraphicsPhase.Requested || Word(memory, 0x40) != 0x0101 ||
            !gameplay.Loader.DisplaySignalPending || memory[0x9CE] == 0)
            throw new InvalidOperationException("An unvisited X2 gate request is required.");
        const int p = XSharp.Engine.Parity.X2SceneMemory.PlayerAddress;
        var tail = tasks.FinishGateRequest(image, memory[0x1F1A], Word(memory, p + 0x22), Word(memory, p + 0x24),
            readTile, previousResident, commandResident);
        return (tasks, tail);
    }

    private X2LockedFallTail FinishGateRequest(ReadOnlySpan<byte> image, byte palette,
        ushort previousPlayerX, ushort previousPlayerY, Func<ushort, ushort, byte> readTile,
        bool previousResident, bool commandResident)
    {
        Faulted = true;
        int paletteWork = X2GraphicsTriggerWorkPlanner.PaletteCommand(image.Slice(6 * 0x8000, 0x8000),
            stage, palette);
        Gameplay.Loader.Queue.RequestPalette();
        // Return through the long-call trampoline, then $D1D0..D1DE.
        // Each later slot is inactive. The last BCC falls through.
        const int afterHandler = 42 + 32 + 16 + 22 + 14 + 24 + 24 + 22;
        int tail = afterHandler + (14 - ownerSlot) * 242 - 6 + 64 + 150;
        Gameplay.ResumeLockedContact(previousPlayerX, previousPlayerY, paletteWork + tail,
            floorState, skip, readTile);
        return FinishDisplay(image, null, previousResident, commandResident);
    }
}

public sealed partial class X2NormalGameplayClock
{
    /// <summary>After the setup handler, before the action request is consumed.</summary>
    internal void ResumeLockedContact(ushort priorX, ushort priorY, int throughActorScan,
        byte floorState, byte skip, Func<ushort, ushort, byte> readTile)
    {
        if (Phase != X2NormalGameplayPhase.Retained || !Loader.DisplaySignalPending ||
            lockedFall.ActionA3 != 0x9E || Player is not { Mode: 0x18, Substate: 0, Contacts2B: 0 } ||
            priorX != X || priorY != Y)
            throw new NotSupportedException("Expected a stationary X2 locked fall request.");
        Start(X2NormalGameplayPhase.Retained);
        previousX = priorX;
        previousY = priorY;
        Charge(throughActorScan);
        var contact = X2LatePlayerWorkPlanner.Measure(previousX, previousY, X, Y, Player.Motion.VelocityY,
            Player.Flags11, floorState, skip, Player.Descriptor20, readTile);
        if (contact.X != X || contact.Y != Y || contact.Contacts2B != 0)
            throw new NotSupportedException("Unexpected contact during the locked X2 request.");
        Charge(contact.IntrinsicMasterCycles);
        Charge(X2MainActorWorkPlanner.AfterLatePlayerMasterCycles);
        Phase = X2NormalGameplayPhase.Camera;
    }
}
