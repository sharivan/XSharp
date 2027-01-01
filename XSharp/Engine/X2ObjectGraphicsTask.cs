using XSharp.Engine.Content;

namespace XSharp.Engine;

/// <summary>Live state of X2 scheduler slot one ($0040). The timing host
/// owns the decoder, upload budget and the visits that release this task.</summary>
public interface IX2ObjectGraphicsTask
{
    void Request(int stage, int loadSet);

    // $00:B236 posts the independent palette flag. A host that only
    // implements slot-one activity has no palette queue to update.
    void RequestStagePalette(int stage, int selector) { }
    // Scenery $02/07 submits a direct transfer through the shared
    // graphics queue without waking slot one or using the decoder.
    void RequestMagneticPage(int stage, int page) { }
    bool IsActive(int stage);

    // $1F38 counts upload units independently of the slot-one owner.
    // Hosts without a queue continue to expose slot activity alone.
    bool HasPendingTransfers(int stage) => false;

    // A host that tracks completed writes can identify the last source
    // of a nine-bit OBJ tile. Offset is in bytes in the decoded resource.
    // A requested page or a partial overwrite cannot establish ownership.
    (byte Resource, int Offset)? ResidentTile(int stage, int tile) => null;
}

public abstract partial class BaseEngine
{
    /// <summary>
    /// Optional X2 timing task. Assigning it wires the existing streamed
    /// requests. The host advances the task after the main actors, and
    /// supplies its restored instance when resuming a saved clock.
    /// </summary>
    public IX2ObjectGraphicsTask? X2ObjectGraphicsTask
    {
        get;
        set
        {
            if (ReferenceEquals(field, value))
                return;
            if (field != null)
            {
                X2ObjectGraphicsRequested -= QueueX2ObjectGraphics;
                X2StagePaletteRequested -= QueueX2StagePalette;
            }
            field = value;
            if (value != null)
            {
                X2ObjectGraphicsRequested += QueueX2ObjectGraphics;
                X2StagePaletteRequested += QueueX2StagePalette;
            }
        }
    }

    private void QueueX2ObjectGraphics(int stage, int loadSet)
    {
        if (UseOriginalObjectSlots)
            X2ObjectGraphicsTask?.Request(stage, loadSet);
    }

    private void QueueX2StagePalette(int stage, int selector)
    {
        if (UseOriginalObjectSlots)
            X2ObjectGraphicsTask?.RequestStagePalette(stage, selector);
    }

    private bool UsesX2GraphicsTask => UseOriginalObjectSlots && CurrentGame == OriginalGame.X2 &&
        PlayerPhysics is MegaManX2PhysicsProfile && UpdatePlayerPhysicsBeforeActors;

    public bool X2ObjectGraphicsBusy => X2ObjectGraphicsTask is { } task && UsesX2GraphicsTask &&
        task.IsActive(CurrentStage);

    public bool X2GraphicsTransfersPending => X2ObjectGraphicsTask is { } task && UsesX2GraphicsTask &&
        task.HasPendingTransfers(CurrentStage);
}
