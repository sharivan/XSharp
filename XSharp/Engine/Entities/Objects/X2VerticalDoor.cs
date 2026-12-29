using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

/// <summary>X2 type 0, $07 and $11. The transient controller shares $1518 with health
/// pickups. The closed panels and their trigger belong to the level.</summary>
internal sealed partial class X2VerticalDoor : Entity
{
    internal enum DoorPhase { Pending, Contact, Opening, Crossing, Closing, Inactive }

    internal bool StartsBossBattle { get; set; }
    internal bool KeepsSlotOffscreen { get; set; }
    internal DoorPhase Phase { get; private set; }
    internal bool AdmitsContact => Alive && !MarkedToRemove && !Engine.FreezingSprites && Phase == DoorPhase.Contact;
    internal void ResumeContact()
    {
        if (AdmitHunter()) Phase = DoorPhase.Contact;
        else Kill();
    }

    // Run the postcheck after the trigger. $01:DF90 initializes the contact
    // descriptor on the first dispatch and only tests it on the next one.
    public override int ControllerPriority => 1;
    protected override bool ContactsEnabledByDefault => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    [Precache] internal static void Precache() { }

    protected override bool RestorePropertyOnSpawn(string name) =>
        !(name == nameof(Origin) && CameraEventSlotAddress != 0) && base.RestorePropertyOnSpawn(name);

    internal static SnesObjectPoolController StageObjects(BaseEngine engine) =>
        SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16);

    internal bool TryReserve(Vector position)
    {
        if (!StageObjects(Engine).TryReserveUntilDeath(this, out var slot))
            return false;
        Phase = DoorPhase.Pending;
        CameraEventSlotAddress = slot.Address;
        Origin = slot.ApplyFractions(position);
        return true;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FreezingSprites && Phase is DoorPhase.Pending or DoorPhase.Contact or DoorPhase.Inactive) return;
        if (Phase == DoorPhase.Pending)
        {
            // $01:DF83 selects $0A. The common postcheck at $01:DF52
            // releases a rejected record during that same visit.
            if (!AdmitHunter())
            {
                Kill();
                return;
            }
            // $01:DFB6 uses the old horizontal velocity word to remember the
            // original column. Leave the vertical word for the next occupant.
            StageObjects(Engine).Pool.WriteRetainedWord(Index, 26, (ushort)Origin.X.Floor());
            Phase = DoorPhase.Contact;
        }
        CheckCamera();
    }

    private void CheckCamera()
    {
        // $01:DF54 tests the entire parameter before $00:D813. The camera
        // scroll and scan of newly exposed columns both follow this pass.
        if (KeepsSlotOffscreen) return;
        int dx = Origin.X.Floor() - Engine.Camera.Left.Floor();
        int dy = Origin.Y.Floor() - Engine.Camera.Top.Floor();
        if (dx is < -64 or >= 320 || dy is < -64 or >= 288)
            RetireForProximity();
    }

    internal void EnterPanelState(BossDoorState state)
    {
        if (!Alive || MarkedToRemove) return;
        switch (state)
        {
            case BossDoorState.OPENING:
                Phase = DoorPhase.Opening;
                break;
            case BossDoorState.OPEN:
                Phase = DoorPhase.Crossing;
                break;
            case BossDoorState.CLOSING:
                // $01:E108. The camera reached the destination column.
                Origin += (16, 0);
                Phase = DoorPhase.Closing;
                break;
            case BossDoorState.READY when Phase == DoorPhase.Closing:
                // $01:E159..E18E. Normal completion consumes the marker.
                // Stage 4 keeps an inactive controller subject to the camera.
                Origin += (1024, 0);
                if (Engine.CurrentStage == 4)
                {
                    Phase = DoorPhase.Inactive;
                    CheckCamera();
                }
                else
                    Kill();
                break;
        }
    }
}
