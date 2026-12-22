using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Small effect 05, assembly 16, selector 1. The rotor has its own script cursor.</summary>
public sealed class HelitRotor : Sprite
{
    private EntityReference<Helit> owner;
    private NativeSpriteAnimation script = new();
    private bool retiring;

    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;

    [Precache]
    internal static void Precache() { }

    internal static void Attach(Helit body)
    {
        var pool = Engine.UseOriginalObjectSlots
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES || pool is { Pool.HasFree: false } ||
            !Engine.Entities.TryCreate<HelitRotor>(out var reference)) return;
        var rotor = reference.Target;
        rotor.Origin = body.Origin.RoundToFloor();
        if (pool != null)
        {
            if (!pool.TryReserveUntilDeath(rotor, out var slot))
                throw new InvalidOperationException("Helit rotor allocation changed.");
            rotor.Origin = slot.ApplyFractions(body.Origin);
        }
        rotor.owner = Engine.Entities.GetReferenceTo(body);
        rotor.Layer = body.Layer;
        rotor.Direction = body.Direction;
        rotor.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Helit.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithSolidSprites = CheckCollisionWithWorld = KillOnOffscreen = CheckTouchingEntities = false;
        CanGoOutOfMapBounds = true;
        retiring = false;
        var data = Helit.Data.Art.OriginalAnimation;
        script.Set(data.Table, 1, data.Read);
        Submit();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (retiring || owner?.Target is not { Alive: true, MarkedToRemove: false } body)
        {
            Kill();
            return;
        }

        // $02:F09B copies only the integer coordinates. Owner mode 4 still
        // submits this last pose before $02:D928 releases the effect.
        Origin = body.Origin.RoundToFloor() + (Origin - Origin.RoundToFloor());
        retiring = body.Retiring;
        var data = Helit.Data.Art.OriginalAnimation;
        script.Advance(data.Table & 0xFF0000, data.Read);
        Submit();
    }

    private void Submit()
    {
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        SetCurrentAnimationByName("Original", script.Frame);
        Animating = false;
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
}
