using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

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

    protected override Box GetHitbox() => WaitingForContact ? Box.EMPTY_BOX : base.GetHitbox();
    protected override Box GetCollisionBox() => WaitingForContact ? Box.EMPTY_BOX : base.GetCollisionBox();

    private void AdvanceContactWait()
    {
        // $07:D170 reads both resolved player side bits and the material
        // byte. $33 and $3E share a collision flag in the managed engine.
        if (Engine.Player is not { Alive: true, MarkedToRemove: false } player ||
            !player.ResolvedWallContactWith(CollisionData.LAVA))
            return;

        // $07:D17F. Position the body and release the two links. The
        // existing standalone flight controller starts on the next visit.
        WaitingForContact = false;
        Origin = (Origin.X, Engine.Camera.EventScroll.Y.Floor() - 32 + (Origin.Y - Origin.Y.Floor()));
        Velocity = Vector.NULL_VECTOR;
        Visible = Animating = CheckTouchingEntities = true;
        CheckCollisionWithWorld = KillOnOffscreen = true;
        Invincible = false;
        ContactDamage = SimulationProfile.Damage;
    }

    protected override void OnDeath()
    {
        if (firstCompanion is not null || secondCompanion is not null)
        {
            firstCompanion?.Target?.Kill();
            secondCompanion?.Target?.Kill();
            firstCompanion = secondCompanion = null;
            WaitingForContact = false;
            KillOnOffscreen = true;
        }
        base.OnDeath();
    }
}

/// <summary>Type-1 partner of a Beetron imported during its two-link contact wait.</summary>
public sealed class X2BeetronCompanion : Entity
{
    private EntityReference<Beetron>? owner;
    private bool alternating;
    private bool secondCell;

    internal ushort Slot => CameraEventSlotAddress;
    internal bool Tracking { get; private set; }
    internal int Remaining { get; private set; }
    internal int IdleCell => alternating ? secondCell ? 21 : 20 : 12;

    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + (Slot - 0x1818) / 32;
    protected override bool ContactsEnabledByDefault => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    internal void Restore(Beetron body, bool alternate, bool second, int remaining)
    {
        owner = Engine.Entities.GetReferenceTo(body);
        alternating = alternate;
        secondCell = second;
        Remaining = remaining;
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
            return;
        }

        // $07:D1A0..D1AC and $07:D5E0 synchronize integer coordinates.
        // Only the pre-contact animation is currently decoded.
        Tracking = true;
        Origin = body.PixelOrigin + (Origin - PixelOrigin);
    }
}
