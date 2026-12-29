using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Small effect $1E, selector $0D. The carrier releases it when it begins hovering.</summary>
public sealed class GansekiCarrierExhaust : Sprite
{
    protected override byte? OriginalObjectQueue => 6;
    public override byte? OriginalObjectPriority => 2;
    // $03:8DA0 submits the effects after the cargo on the same list.
    [XSharp.Serialization.NamedSnapshotOnly] private ushort effectSlot = 0x1818;
    protected override int? ObjectSubmissionIndex => effectSlot;

    private EntityReference<GansekiCarrier> owner;
    private int tick;
    private bool detached, retiring;

    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;

    [Precache]
    internal static void Precache() { }

    internal static bool Start(GansekiCarrier carrier)
    {
        var slots = Engine.UseOriginalObjectSlots
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
        if (slots is { Pool.HasFree: false } || Engine.Entities.Count >= Consts.MAX_ENTITIES ||
            !Engine.Entities.TryCreate<GansekiCarrierExhaust>(out var reference)) return false;
        var effect = reference.Target;
        effect.Origin = carrier.Origin.RoundToFloor();
        if (slots != null)
        {
            if (!slots.TryReserveUntilDeath(effect, out var slot))
                throw new InvalidOperationException("Ganseki Carrier exhaust slot changed during allocation.");
            effect.effectSlot = slot.Address;
            effect.Origin = slot.ApplyFractions(carrier.Origin);
        }
        effect.owner = Engine.Entities.GetReferenceTo(carrier);
        effect.Layer = carrier.Layer;
        effect.Spawn();
        return true;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = GansekiCarrier.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithSolidSprites = CheckCollisionWithWorld = CheckTouchingEntities = false;
        CanGoOutOfMapBounds = true;
        Visible = detached = retiring = false;
        tick = 0;
        if (owner?.Target is { } carrier) Direction = carrier.Direction;
        Pose();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (retiring)
        {
            Kill();
            return;
        }
        // $02:F763 tests the owner even after the exhaust has detached.
        if (owner?.Target is not { Alive: true, MarkedToRemove: false } carrier)
        {
            Visible = false;
            retiring = true;
            return;
        }

        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        // $3F:A3C7..A3DA, six two-tick poses followed by a -18 loop.
        tick = (tick + 1) % 12;
        Pose();
        if (detached)
            Origin += Velocity;
        else if (carrier.ExhaustDetached)
        {
            // $02:F7AF sets native Y to +0300. Motion starts on the next pass.
            detached = true;
            Velocity = (0, -3);
        }
        else
        {
            Origin = carrier.Origin.RoundToFloor() + (Origin - Origin.RoundToFloor());
            Direction = carrier.Direction;
        }
    }

    private void Pose()
    {
        SetCurrentAnimationByName("Original", 16 + tick / 2);
        Animating = false;
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
}
