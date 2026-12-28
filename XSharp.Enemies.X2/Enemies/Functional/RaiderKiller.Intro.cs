using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

internal sealed partial class RaiderKiller
{
    private Box previous, room;
    private EntityReference<Player>? lockedPlayer;
    private EntityReference<TargetingScanner>? scanner;

    private static NativeCameraBoundsController? CameraControl =>
        Engine.Entities.OfType<NativeCameraBoundsController>().FirstOrDefault(c =>
            c is not X3CameraBoundsController && c.Alive && !c.MarkedToRemove);

    private static void RequestRoom(Box bounds)
    {
        if (CameraControl?.TrySetSceneBounds(bounds, out _) == true) return;
        Engine.SetCameraConstraints(bounds.Center, Array.Empty<Vector>(),
            new CameraConstraintRequest(bounds.Left, bounds.Right, bounds.Top, bounds.Bottom, CameraConstraintEdges.All));
    }

    private void ReleaseInput()
    {
        if (lockedPlayer?.Target is { CrossingBossDoor: false, Dying: false } player) player.InputLocked = false;
        lockedPlayer = null;
    }

    private void ReleaseRoom()
    {
        if (room == Box.EMPTY_BOX) return;
        if ((CameraControl?.RequestedSceneBounds ?? Engine.CameraConstraintsBox) == room)
            RequestRoom(finished ? new Box(room.Left, previous.Top, 0x1B00 + room.Width - room.Left, previous.Height) : previous);
        room = Box.EMPTY_BOX;
    }

    private void Introduce(Player player, byte clock)
    {
        switch (Phase)
        {
            case RaiderPhase.Enter:
                // $03:9EA3 runs once on camera admission. Camera X, not player
                // X, gates the delayed initialization on subsequent visits.
                previous = CameraControl?.RequestedSceneBounds ?? Engine.CameraConstraintsBox;
                if (previous.Width >= Engine.Camera.Width && previous.Height >= Engine.Camera.Height)
                {
                    room = new(0x1600, 0x510, Engine.Camera.Width, Engine.Camera.Height);
                    RequestRoom(room);
                }
                if (!player.InputLocked)
                {
                    lockedPlayer = Engine.Entities.GetReferenceTo(player);
                    player.InputLocked = true;
                }
                Phase = RaiderPhase.Camera;
                return;
            case RaiderPhase.Camera:
                if (Engine.Camera.Left.Floor() >= 0x1600)
                {
                    timer = 30;
                    Phase = RaiderPhase.Delay;
                }
                return;
            case RaiderPhase.Delay:
                if (--timer == 0)
                {
                    Health = 32;
                    ContactDamage = 4;
                    Phase = RaiderPhase.Window;
                }
                return;
            case RaiderPhase.Window:
                PlayNativeSound(0x79, "Raider Killer materialization", SoundContext);
                timer = 40;
                Phase = RaiderPhase.Expand;
                return;
            case RaiderPhase.Expand:
                if ((clock & 1) != 0 && --timer == 0)
                {
                    timer = 32;
                    Phase = RaiderPhase.Fade;
                }
                break;
            case RaiderPhase.Fade:
                if ((clock & 1) != 0 && --timer == 0) Phase = RaiderPhase.Scan;
                break;
            case RaiderPhase.Scan:
                if (Dispatcher.CompletedScans == 0) Phase = RaiderPhase.Release;
                else
                {
                    scanner = TargetingScanner.Introduce(this);
                    Phase = RaiderPhase.Wait;
                }
                break;
            case RaiderPhase.Wait:
                // $03:9FF5 also takes this path on failed allocation. Nothing
                // holds the acknowledgement flag in that case.
                if (scanner?.Target is { Acknowledged: false, MarkedToRemove: false }) break;
                scanner = null;
                timer = 32;
                PlayNativeSound(0x79, "Raider Killer scanner transfer", SoundContext);
                Phase = RaiderPhase.Brighten;
                break;
            case RaiderPhase.Brighten:
                if ((clock & 1) != 0 && --timer == 0) Phase = RaiderPhase.Transfer;
                break;
            case RaiderPhase.Transfer:
                SelectPalette(CompletedPasses + 1);
                timer = 32;
                Phase = RaiderPhase.Dim;
                break;
            case RaiderPhase.Dim:
                if ((clock & 1) != 0 && --timer == 0)
                {
                    CompletedPasses++;
                    Phase = CompletedPasses >= Dispatcher.CompletedScans ? RaiderPhase.Release : RaiderPhase.Scan;
                }
                break;
            case RaiderPhase.Release:
                ReleaseInput();
                CheckTouchingEntities = true;
                HitResponse = HitResponse.ACCEPT;
                Phase = RaiderPhase.Fight;
                break;
        }
        ShowPose(pose.Frame);
    }
}
