using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

/// <summary>A fortress room can take over before the next ordinary camera
/// pass. Preserve a queued destination when restoring the previous owner.</summary>
public static class X2FortressRoom
{
    private static NativeCameraBoundsController? Control =>
        BaseEngine.Engine.Entities.OfType<NativeCameraBoundsController>().FirstOrDefault(c =>
            c is not X3CameraBoundsController && c.Alive && !c.MarkedToRemove);

    public static Box Requested => Control?.RequestedSceneBounds ?? BaseEngine.Engine.CameraConstraintsBox;

    // A removed room owner cannot signal the end of its gauge. Keep the
    // lock if a door, a death sequence or another boss took ownership.
    internal static void CancelEntry(Boss owner)
    {
        var engine = BaseEngine.Engine;
        if (engine.BossIntroducing && engine.Boss == owner &&
            engine.Player is { Alive: true, Dying: false, CrossingBossDoor: false })
            engine.FinishBossEncounter(owner);
    }

    public static void SetRoom(Box bounds)
    {
        if (Control?.TrySetSceneBounds(bounds, out _) == true) return;
        BaseEngine.Engine.SetCameraConstraints(bounds.Center, Array.Empty<Vector>(),
            new CameraConstraintRequest(bounds.Left, bounds.Right, bounds.Top, bounds.Bottom, CameraConstraintEdges.All));
    }
}
