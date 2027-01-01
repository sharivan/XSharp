using XSharp.Engine;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

/// <summary>The first normal stage-one rectangle. The stage entity owns
/// its coordinates and world limits. $02:EB51 also retains the source
/// pointer at +4, replacing the integer X of the activation marker.</summary>
internal readonly record struct X2EntryCameraLock(int Left, int Top, int Right, int Bottom, int MinY, int MaxY)
{
    internal static X2EntryCameraLock? Read(BaseEngine engine, byte stage, X2GraphicsTrigger actor)
    {
        if (stage != 1 || actor is not { Id: 0, Packed: 0, Routine: 0, Linked: true }) return null;
        CameraLockTrigger? match = null;
        foreach (var region in engine.Entities.OfType<CameraLockTrigger>())
        {
            if (!region.CameraEntryOffset.HasValue || region.Origin.X != actor.X || region.Origin.Y != actor.Y)
                continue;
            if (match != null) return null;
            match = region;
        }
        if (match is not { MinimumX: null, MaximumX: null, MinimumY: { } low, MaximumY: { } high })
            return null;
        var box = match.Hitbox;
        // The native requests constrain the top left of the viewport.
        return new(box.Left.Floor(), box.Top.Floor(), box.Right.Floor(), box.Bottom.Floor(),
            low.Floor(), high.Floor() - Consts.SCREEN_HEIGHT);
    }

    internal X2GraphicsTriggerVisit Visit(X2GraphicsTrigger actor, X2TriggerView view)
    {
        if (view.Stage != 1 || actor is not { Id: 0, Packed: 0, Routine: 0 or 2, Linked: true })
            throw new NotSupportedException("Expected the first X2 entrance lock.");
        return X2GraphicsTriggerWorkPlanner.CameraLock(actor, view, 0xEF38, Left, Top, Right, Bottom, 2);
    }

    internal X2CameraLimits Apply(X2CameraLimits previous) => previous with { MinY = MinY, MaxY = MaxY };
}
