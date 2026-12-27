using XSharp.Enemies.Common;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;

namespace XSharp.Enemies.X2;

/// <summary>The two Tubamail handlers reserve one setup visit and defer release by one enemy pass.</summary>
[XSharp.Serialization.Serializable]
internal struct TubamailSlot
{
    internal int Priority { get; private set; }
    internal bool Releasing { get; private set; }

    internal static TubamailSlot Start(ContentEnemy actor)
    {
        var engine = Entity.Engine;
        if (!engine.UseOriginalObjectSlots || engine.CurrentGame != OriginalGame.X2)
            return default;

        var dispatcher = engine.Entities.OfType<X2ActorDispatcher>().FirstOrDefault();
        int priority = dispatcher?.LinkedEnemyPriority(actor) ?? 0;
        if (priority != 0)
            actor.Visible = false;
        return new TubamailSlot { Priority = priority };
    }

    internal bool Begin(ContentEnemy actor, bool setupOnRelease = false)
    {
        if (Priority == 0)
            return true;
        // $08:F7C7 and $F8E5 return without running the active routine.
        if (!setupOnRelease && actor.ControllerAge == 1)
            return false;

        // $08:F7C8 and $F8E6 test the old position before any movement.
        var camera = Entity.Engine.Camera.EventScroll;
        if (actor.KillOnOffscreen && X2ActorCulling.IsOutsideCamera(
            actor.Origin.X.Floor(), actor.Origin.Y.Floor(), camera.X.Floor(), camera.Y.Floor()))
        {
            actor.Visible = false;
            Releasing = true;
            return false;
        }
        return true;
    }

    internal readonly void Submit(ContentEnemy actor)
    {
        if (Priority == 0)
            return;
        var camera = Entity.Engine.Camera.EventScroll;
        actor.Visible = X2ActorCulling.IsInsideDrawWindow(
            actor.Origin.X.Floor(), actor.Origin.Y.Floor(), camera.X.Floor(), camera.Y.Floor());
    }
}
