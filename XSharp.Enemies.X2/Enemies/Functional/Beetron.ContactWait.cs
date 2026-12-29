using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

public sealed partial class Beetron
{
    private EntityReference<X2BeetronCompanion>? firstCompanion;
    private EntityReference<X2BeetronCompanion>? secondCompanion;

    internal bool WaitingForContact { get; private set; }
    internal ushort? FirstLink => firstCompanion?.Target?.Slot;
    internal ushort? SecondLink => secondCompanion?.Target?.Slot;

    internal void PrepareContactWait(X2BeetronCompanion first, X2BeetronCompanion second)
    {
        firstCompanion = Engine.Entities.GetReferenceTo(first);
        secondCompanion = Engine.Entities.GetReferenceTo(second);
        WaitingForContact = true;
    }

    // $07:D10B..D16F. Setup retains a parent slot with HP $30 and two
    // linked slots. There is no active enemy body or camera culling yet.
    private void BeginContactWait()
    {
        Direction = Direction.RIGHT;
        Visible = Animating = CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        Invincible = true;
        ContactDamage = 0;
        Health = 48;
        Velocity = Vector.NULL_VECTOR;
    }

    // $06:C928 and C93C. The engine mirrors the left-facing offsets.
    // The small body uses a narrower sweep than its damage bounds.
    protected override Box GetHitbox() => WaitingForContact ? Box.EMPTY_BOX : ActiveBounds();
    protected override Box GetCollisionBox() => WaitingForContact ? Box.EMPTY_BOX :
        pose.Id == 7 || flightPhase == FlightPhase.Falling ? new(-26, -17, 52, 30) : new(-52, -11, 78, 22);
    protected override XSharp.Math.Fixed.FixedSingle GetCollisionBoxLegsHeight() => 8;

    private void AdvanceContactWait()
    {
        // $07:D112 attempts one allocation per dispatch. A full pool leaves
        // the first link and the allocation index intact for the next visit.
        if (secondCompanion is null)
        {
            var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
            if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<X2BeetronCompanion>(out var child)) return;
            var partner = child.Target;
            if (!pool.TryReserveUntilDeath(partner, out var slot))
                throw new InvalidOperationException("The checked Beetron partner slot became unavailable.");
            bool second = firstCompanion is not null;
            partner.Restore(this, second, false, second ? 2 : 16, slot.Address);
            partner.Origin = slot.ApplyFractions(PixelOrigin);
            partner.Spawn();
            if (second) secondCompanion = child;
            else firstCompanion = child;
            return;
        }

        // $07:D170 reads both resolved player side bits and the material.
        if (Engine.Player is not { Alive: true, MarkedToRemove: false } player ||
            !player.ResolvedWallContactWith(CollisionData.LAVA))
            return;

        // $07:D17F. Position the body and start tracking on the next visit.
        WaitingForContact = false;
        jetDirection = 1; // $07:D196 seeds the prior selector before the first comparison.
        Origin = (Origin.X, Engine.Camera.EventScroll.Y.Floor() - 32 + (Origin.Y - Origin.Y.Floor()));
        Velocity = Vector.NULL_VECTOR;
        Visible = Animating = CheckTouchingEntities = true;
        CheckCollisionWithWorld = true;
        Invincible = false;
        ContactDamage = SimulationProfile.Damage;
    }

    private void ReleaseSecondLink()
    {
        secondCompanion?.Target?.Kill();
        secondCompanion = null;
    }

    private void ReleaseLinks()
    {
        firstCompanion?.Target?.Kill();
        firstCompanion = null;
        ReleaseSecondLink();
    }

    protected override void OnDeath()
    {
        ReleaseLinks();
        WaitingForContact = false;
        ClearDeckContact();
        base.OnDeath();
    }
}

/// <summary>Type-1 partner of Beetron with an independent small-slot clock.</summary>
public sealed partial class X2BeetronCompanion : Sprite
{
    private EntityReference<Beetron>? owner;
    private bool alternating;
    private bool secondCell;
    [NamedSnapshotOnly] private ushort allocatedSlot;

    internal ushort Slot => CameraEventSlotAddress != 0 ? CameraEventSlotAddress : allocatedSlot;
    internal bool Tracking { get; private set; }
    internal int Remaining { get; private set; }
    internal int IdleCell => alternating ? secondCell ? 21 : 20 : 12;

    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + (Slot == 0 ? 0 : (Slot - 0x1818) / 32);
    protected override bool ContactsEnabledByDefault => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    internal void Restore(Beetron body, bool alternate, bool second, int remaining, ushort allocated = 0)
    {
        allocatedSlot = allocated;
        owner = Engine.Entities.GetReferenceTo(body);
        alternating = alternate;
        secondCell = second;
        Remaining = remaining;
    }

    partial void SetupCompanionArt();
    partial void AdvanceCompanionArt();

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        SetupCompanionArt();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (owner?.Target is not { Alive: true, MarkedToRemove: false } body)
        {
            Kill();
            return;
        }
        if (body.WaitingForContact)
        {
            if (--Remaining == 0)
            {
                Remaining = alternating ? 2 : 16;
                if (alternating) secondCell = !secondCell;
            }
            AdvanceCompanionArt();
            return;
        }

        // $07:D1A0..D1AC and $07:D5E0 synchronize integer coordinates.
        Tracking = true;
        Origin = body.PixelOrigin + (Origin - PixelOrigin);
        AdvanceCompanionArt();
    }
}
