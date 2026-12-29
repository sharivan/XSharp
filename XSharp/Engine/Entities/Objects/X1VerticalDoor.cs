using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

/// <summary>X1 type 0, selector 07. BossDoor owns the panels and scroll.
/// This placement owns the matching record in the shared item bank.</summary>
internal sealed class X1VerticalDoor : Entity, IX1StageObject
{
    internal enum DoorPhase : byte { Pending, Contact = 2, Opening = 4, Crossing = 6, Closing = 8 }

    internal byte Parameter { get; set; }
    internal ushort EventLink { get; set; }
    internal DoorPhase Phase { get; private set; }
    internal bool AdmitsContact => Alive && !MarkedToRemove && !Engine.FreezingSprites && Phase == DoorPhase.Contact;
    internal void ResumeContact() => Phase = DoorPhase.Contact;
    public override int ControllerPriority => 1;
    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    [Precache] internal static void Precache() { }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Phase = DoorPhase.Pending;
        // $80:DD73 writes the placement words only. Fractions and the last
        // integer coordinates belong to the previous occupant until dispatch.
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1628, 48, 16).Pool;
        pool.WriteRetainedWord(Index, 5, (ushort)Origin.X.Floor());
        pool.WriteRetainedWord(Index, 8, (ushort)Origin.Y.Floor());
        pool.WriteRetainedWord(Index, 10, (ushort)(7 | Parameter << 8));
        pool.WriteRetainedWord(Index, 12, EventLink);
    }

    protected override void OnThink()
    {
        base.OnThink();
        // $80:D329 enters the restricted pass at $D34E. Frozen doors
        // never copy the shifted panel position to the previous words.
        if (Engine.FreezingSprites || Phase >= DoorPhase.Opening)
            return;
        if (Phase == DoorPhase.Pending)
        {
            // $80:D344, then $81:E6CF. Contact starts on the next dispatch.
            var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1628, 48, 16).Pool;
            pool.WriteRetainedWord(Index, 0x22, (ushort)Origin.X.Floor());
            pool.WriteRetainedWord(Index, 0x24, (ushort)Origin.Y.Floor());
            // $81:E6E3 survives retirement. The following item may
            // inherit this queue without making another assignment.
            pool.WriteRetainedByte(Index, 0x12, 4);
            pool.WriteRetainedWord(Index, 0x1A, (ushort)Origin.X.Floor());
            Phase = DoorPhase.Contact;
        }
        // $82:806E compares the integer coordinates with the camera.
        var camera = Engine.WorldCameraLeftTop;
        if (unchecked((ushort)(Origin.X.Floor() - camera.X.Floor() + 64)) >= 384 ||
            unchecked((ushort)(Origin.Y.Floor() - camera.Y.Floor() + 64)) >= 352)
            RetireForProximity();
    }

    internal void EnterPanelState(BossDoorState state, int entrySpeed = 0)
    {
        if (!Alive || MarkedToRemove) return;
        switch (state)
        {
            case BossDoorState.OPENING:
                // $81:E71E remembers the incoming horizontal speed before
                // the item reset.
                var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1628, 48, 16).Pool;
                pool.WriteRetainedWord(Index, 0x1C, unchecked((ushort)entrySpeed));
                // $84:A26F clears the entire bank. $81:E759 restores this
                // one door in place without releasing its event reservation.
                foreach (var actor in Engine.Entities)
                    if (actor != this && (actor.Alive || actor.Spawning) && !actor.MarkedToRemove &&
                        !Engine.IsInterfaceEntity(actor) && pool.TryGetOwnedSlot(actor.Index, out _))
                        actor.Kill();
                Phase = DoorPhase.Opening;
                break;
            case BossDoorState.OPEN:
                Phase = DoorPhase.Crossing;
                break;
            case BossDoorState.CLOSING:
                Origin += (16, 0);
                Phase = DoorPhase.Closing;
                break;
            case BossDoorState.READY when Phase == DoorPhase.Closing:
                // $81:E821 moves the live position out of the window before
                // $82:8387 clears the status and returns the address.
                Origin += (1024, 0);
                Kill();
                break;
        }
    }
}
