using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 effects $15, $16 and $2B. None is a hostile projectile.</summary>
public sealed class MudPourerEffect : SpriteEffect
{
    internal enum Kind { LeftDrip, RightDrip, Puddle, LeftSplash, RightSplash }
    private Kind kind;
    private EntityReference<MudPourer> owner;
    private int remaining;
    private SnesObjectSlot slot;
    private bool alternate, releasing;
    private long initializedFrame;
    private X2CrystalHunterFragmentControl fragment = new();

    // $02:F702 removes the priority bits only from the puddle.
    protected override byte? OriginalObjectQueue => OriginalObjectPriority;
    public override byte? OriginalObjectPriority => kind == Kind.Puddle ? (byte)0 : (byte)2;
    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;

    [Precache]
    internal static void Precache() { }

    internal static EntityReference<MudPourerEffect> Emit(MudPourer body, Vector origin, Kind kind)
    {
        var pool = Engine.UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool : null;
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES || pool is { HasFree: false }) return null;
        MudPourerEffect effect = Engine.Entities.Create<MudPourerEffect>();
        if (pool != null && !pool.TryAllocate(effect.Index, out effect.slot))
            throw new InvalidOperationException("Mud Pourer effect allocation changed.");
        effect.kind = kind;
        effect.owner = Engine.Entities.GetReferenceTo(body);
        effect.remaining = body.DripLifetime;
        effect.Origin = effect.slot.ApplyFractions(origin.RoundToFloor());
        effect.alternate = pool == null ? kind == Kind.RightSplash : ((effect.slot.Address - 0x1818) & 32) != 0;
        effect.Spawn();
        return Engine.Entities.GetReferenceTo(effect);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = MudPourer.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initializedFrame = Engine.FrameCounter;
        CheckCollisionWithSolidSprites = KillOnOffscreen = false;
        DefaultDirection = Direction = Direction.LEFT;
        if (kind is Kind.LeftSplash or Kind.RightSplash)
            fragment.Begin(Origin, false, Engine.RNG.NextValue(), Engine.RNG.NextValue());
        SetCurrentAnimationByName("Original", kind switch
        {
            Kind.Puddle => 36,
            Kind.LeftDrip or Kind.LeftSplash => 37,
            _ => 38
        });
        Animating = Visible = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (initializedFrame == Engine.FrameCounter) return;
        if (releasing)
        {
            Kill();
            return;
        }
        bool draw;
        if (kind is Kind.LeftSplash or Kind.RightSplash)
        {
            // $02:FD2B uses the same two velocity tables and acceleration as Crablaster debris.
            var camera = Engine.WorldCameraLeftTop;
            fragment.Step(camera.X.Floor(), camera.Y.Floor(), alternate);
            if (!fragment.Alive)
            {
                Kill();
                return;
            }
            Origin = fragment.Origin;
            Velocity = fragment.Velocity;
            draw = fragment.Visible && X3ProjectileSlots.InDrawWindow(Origin);
        }
        else
        {
            var body = owner.Target;
            if (body is not { Alive: true, MarkedToRemove: false } || kind == Kind.Puddle && !body.HasSpread)
            {
                if (kind == Kind.Puddle) Kill();
                else RetireDrip();
                return;
            }
            draw = X3ProjectileSlots.InDrawWindow(Origin);
            if (kind != Kind.Puddle)
            {
                // $02:F6D9 checks the lifetime first and draws on even remaining counts.
                if (--remaining <= 0)
                {
                    RetireDrip();
                    return;
                }
                draw &= (remaining & 1) == 0;
                Velocity += (0, 0.25);
                Origin += Velocity;
                if (!X3ProjectileSlots.InDrawWindow(Origin, 64))
                {
                    RetireDrip();
                    return;
                }
            }
        }
        Visible = draw;
    }

    private void RetireDrip()
    {
        // $02:F6A5 selects mode 4. $02:F6F1 frees the effect record on its next pass.
        Visible = false;
        if (slot.Address == 0) Kill();
        else releasing = true;
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    protected override void OnDeath()
    {
        if (slot.Address != 0)
            SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool.Release(Index, Origin);
        slot = default;
        base.OnDeath();
    }
}
