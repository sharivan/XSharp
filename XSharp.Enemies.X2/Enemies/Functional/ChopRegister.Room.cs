using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

public sealed partial class ChopRegister
{
    [NamedSnapshotOnly] private Box savedLimits;
    [NamedSnapshotOnly] private Box room;
    [NamedSnapshotOnly] private EntityReference<Player>? lockedPlayer;

    private static NativeCameraBoundsController? SceneController() =>
        Engine.Entities.OfType<NativeCameraBoundsController>().FirstOrDefault(c =>
            c is not X3CameraBoundsController && c.Alive && !c.MarkedToRemove);

    private static void RequestRoom(NativeCameraBoundsController? controller, Box limits)
    {
        // The native controller consumes a scene owner's writes before the
        // camera pass, including when its effective bounds are still moving.
        if (controller?.TrySetSceneBounds(limits, out _) == true) return;
        Engine.SetCameraConstraints(limits.Center, Array.Empty<Vector>(),
            new CameraConstraintRequest(limits.Left, limits.Right, limits.Top, limits.Bottom, CameraConstraintEdges.All));
    }

    private void EnterRoom()
    {
        // $29:8041..8067 locks both scroll destinations and requests control
        // only after the opening X gate. The renderer's origin is top left.
        var controller = SceneController();
        savedLimits = controller?.RequestedSceneBounds ?? Engine.CameraConstraintsBox;
        var camera = Engine.Camera;
        if (savedLimits.Width >= camera.Width && savedLimits.Height >= camera.Height)
        {
            room = new(0xE00, 0x118, camera.Width, camera.Height);
            RequestRoom(controller, room);
        }
        if (Engine.Player is { InputLocked: false } player)
        {
            lockedPlayer = Engine.Entities.GetReferenceTo(player);
            player.InputLocked = true;
        }
    }

    private void ReleaseInput()
    {
        // $29:8160 and $29:816C straddle the same opening-to-combat change.
        if (lockedPlayer?.Target is { CrossingBossDoor: false, Dying: false } player)
            player.InputLocked = false;
        lockedPlayer = null;
    }

    private void ReleaseRoom()
    {
        ReleaseInput();
        if (room != Box.EMPTY_BOX)
        {
            var controller = SceneController();
            if ((controller?.RequestedSceneBounds ?? Engine.CameraConstraintsBox) == room)
            {
                // $29:83DF..83EE restores both Y limits and max X only on
                // successful completion. Abandonment restores the approach.
                var next = Motion is { Phase: ChopPhase.Dying, Timer: 0 }
                    ? new Box(room.Left, savedLimits.Top, savedLimits.Right - room.Left, savedLimits.Height)
                    : savedLimits;
                RequestRoom(controller, next);
            }
            room = Box.EMPTY_BOX;
        }
    }

    protected override void OnDeath()
    {
        ReleaseRoom();
        base.OnDeath();
    }
}
