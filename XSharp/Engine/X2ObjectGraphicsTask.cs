using XSharp.Engine.Content;

namespace XSharp.Engine;

/// <summary>Live state of X2 scheduler slot one ($0040). The timing host
/// owns the decoder, upload budget and the visits that release this task.</summary>
public interface IX2ObjectGraphicsTask
{
    void Request(int stage, int loadSet);
    bool IsActive(int stage);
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
                X2ObjectGraphicsRequested -= QueueX2ObjectGraphics;
            field = value;
            if (value != null)
                X2ObjectGraphicsRequested += QueueX2ObjectGraphics;
        }
    }

    private void QueueX2ObjectGraphics(int stage, int loadSet)
    {
        if (UseOriginalObjectSlots)
            X2ObjectGraphicsTask?.Request(stage, loadSet);
    }

    public bool X2ObjectGraphicsBusy => X2ObjectGraphicsTask is { } task && UseOriginalObjectSlots &&
        CurrentGame == OriginalGame.X2 && PlayerPhysics is MegaManX2PhysicsProfile && UpdatePlayerPhysicsBeforeActors &&
        task.IsActive(CurrentStage);
}
