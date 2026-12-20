using System.Linq;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Triggers;

/// <summary>Continue movement in a different camera column without changing the checkpoint.</summary>
[Entity("trigger_scene_transfer")]
public sealed class SceneTransferTrigger : PlayerCrossingTrigger
{
    [Property] public Vector Destination { get; set; }
    [Property] public SplitterTriggerDirection Crossing { get; set; } = SplitterTriggerDirection.FORWARD;
    [Property] public bool LockColumn { get; set; } = true;

    protected override void OnSplitterTriggerEvent(Entity target, SplitterTriggerDirection side)
    {
        if (target is not Player player) return;
        if (side != Crossing)
        {
            base.OnSplitterTriggerEvent(target, side);
            return;
        }
        var camera = Engine.Camera;
        Vector delta = Destination - camera.LeftTop;
        var bounds = Engine.CameraConstraintsBox;
        if (LockColumn)
        {
            Engine.ClearConstraints();
            Engine.CameraConstraintsOrigin = Destination;
            Engine.CameraConstraintsBox = new Box(Destination.X, bounds.Top, camera.Width, bounds.Height);
        }

        // SetOrigin bypasses the focus guard without interrupting camera tracking.
        camera.SetOrigin(camera.Origin + delta, false);
        camera.LastOrigin = camera.Origin;
        Relocate(player, delta);
        foreach (var entity in Engine.Entities)
            if (entity is Weapon { Alive: true, MarkedToRemove: false, Parent: null } shot && shot.Shooter == player && !Engine.IsInterfaceEntity(shot))
                Relocate(shot, delta);

        foreach (var scanner in Engine.Entities.OfType<CameraEventSpawner>())
            if (!Engine.IsInterfaceEntity(scanner)) scanner.RestartScan();
        base.OnSplitterTriggerEvent(target, side);
    }

    private static void Relocate(Entity entity, Vector delta)
    {
        entity.Origin += delta;
        entity.LastOrigin = entity.Origin;
    }
}
