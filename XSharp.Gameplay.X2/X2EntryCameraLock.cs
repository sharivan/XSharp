using XSharp.Engine;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

/// <summary>The normal stage-one rectangles. The stage entity owns
/// its coordinates and world limits. $02:EB51 also retains the source
/// pointer at +4, replacing the integer X of the activation marker.</summary>
internal readonly record struct X2EntryCameraLock(int Left, int Top, int Right, int Bottom, int? MinY, int? MaxY,
    int? MinX = null, int? MaxX = null)
{
    internal static X2EntryCameraLock? Read(BaseEngine engine, byte stage, X2GraphicsTrigger actor)
    {
        if (stage != 1 || actor is not { Id: 0, Packed: <= 3, Routine: 0, Linked: true }) return null;
        CameraLockTrigger? match = null;
        foreach (var region in engine.Entities.OfType<CameraLockTrigger>())
        {
            if (!region.CameraEntryOffset.HasValue || region.Origin.X != actor.X || region.Origin.Y != actor.Y)
                continue;
            if (match != null) return null;
            match = region;
        }
        if (match == null || match.MinimumX == null && match.MaximumX == null &&
            match.MinimumY == null && match.MaximumY == null)
            return null;
        var box = match.Hitbox;
        // The native requests constrain the top left of the viewport.
        return new(box.Left.Floor(), box.Top.Floor(), box.Right.Floor(), box.Bottom.Floor(),
            match.MinimumY?.Floor(), match.MaximumY?.Floor() - Consts.SCREEN_HEIGHT,
            match.MinimumX?.Floor(), match.MaximumX?.Floor() - Consts.SCREEN_WIDTH);
    }

    internal X2GraphicsTriggerVisit Visit(X2GraphicsTrigger actor, X2TriggerView view)
    {
        if (view.Stage != 1 || actor is not { Id: 0, Packed: <= 3, Routine: 0 or 2, Linked: true })
            throw new NotSupportedException("Expected an X2 entrance lock.");
        ReadOnlySpan<ushort> pointers = [0xEF38, 0xEF43, 0xEF4D, 0xEF58];
        int writes = (MinX.HasValue ? 1 : 0) + (MaxX.HasValue ? 1 : 0)
            + (MinY.HasValue ? 1 : 0) + (MaxY.HasValue ? 1 : 0);
        return X2GraphicsTriggerWorkPlanner.CameraLock(actor, view, pointers[actor.Packed], Left, Top, Right, Bottom, writes);
    }

    internal X2CameraLimits Apply(X2CameraLimits previous) => previous with
    {
        MinX = MinX ?? previous.MinX,
        MaxX = MaxX ?? previous.MaxX,
        MinY = MinY ?? previous.MinY,
        MaxY = MaxY ?? previous.MaxY
    };
}
