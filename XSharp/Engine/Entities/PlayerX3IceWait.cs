using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public partial class Player
{
    // $04:D1CA posts $9E after the player pass. Only the wait owner
    // opts into $04:9379. Other grabs and scripted holds own their motion.
    private enum IceWait : byte { None, Request, Falling, Grounded, Released }
    [XSharp.Serialization.NamedSnapshotOnly] private IceWait iceWait;

    public void BeginIceWait(Entity owner) => BeginEncounterHold(owner, null, true);

    public Vector IceAttachmentOrigin(Entity owner) =>
        iceWait == IceWait.Falling && IsEncounterHeldBy(owner) && Landed ? RequestedPhysicsOrigin : Origin;

    private void AdvanceIceWait()
    {
        if (Engine.Paused || iceWait is IceWait.None or IceWait.Grounded) return;
        if (Landed)
        {
            // $04:9397 and $04:93AD keep the last fall speed. The
            // grounded pose is selected one visit after floor contact.
            iceWait = IceWait.Grounded;
            SetStandState(stop: false);
        }
        else if (iceWait == IceWait.Request)
        {
            // $04:9394 -> $04:AF67 initializes the air wait without
            // integrating. Gravity first runs on the following visit.
            iceWait = IceWait.Falling;
            armorAirDashControl?.Cancel();
            jumping = WallJumping = false;
            Velocity = Vector.NULL_VECTOR;
            SetState(PlayerState.FALL, 0);
        }
        else
        {
            ResetExternalVelocity();
            base.DoPhysics();
        }
    }
}
