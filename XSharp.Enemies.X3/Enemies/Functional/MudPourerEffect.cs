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
    private bool alternate;
    private X2CrystalHunterFragmentControl fragment = new();

    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;

    [Precache]
    internal static void Precache() { }

    internal static void Emit(MudPourer body, Vector origin, Kind kind)
    {
        var pool = Engine.UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool : null;
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES || pool is { HasFree: false }) return;
        MudPourerEffect effect = Engine.Entities.Create<MudPourerEffect>();
        if (pool != null && !pool.TryAllocate(effect.Index, out effect.slot))
            throw new InvalidOperationException("Mud Pourer effect allocation changed.");
        effect.kind = kind;
        effect.owner = Engine.Entities.GetReferenceTo(body);
        effect.remaining = body.DripLifetime;
        effect.Origin = effect.slot.ApplyFractions(origin.RoundToFloor());
        effect.alternate = pool == null ? kind == Kind.RightSplash : ((effect.slot.Address - 0x1818) & 32) != 0;
        effect.Spawn();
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
        int cameraX = Engine.Camera.Left.Floor(), cameraY = Engine.Camera.Top.Floor();
        bool draw;
        if (kind is Kind.LeftSplash or Kind.RightSplash)
        {
            // $02:FD2B uses the same two velocity tables and acceleration as Crablaster debris.
            fragment.Step(cameraX, cameraY, alternate);
            if (!fragment.Alive)
            {
                Kill();
                return;
            }
            Origin = fragment.Origin;
            Velocity = fragment.Velocity;
            draw = fragment.Visible;
        }
        else
        {
            var body = owner.Target;
            if (body is not { Alive: true, MarkedToRemove: false } || kind == Kind.Puddle && !body.HasSpread)
            {
                Kill();
                return;
            }
            draw = true;
            if (kind != Kind.Puddle)
            {
                // $02:F6D9 checks the lifetime first and draws on even remaining counts.
                if (--remaining <= 0)
                {
                    Kill();
                    return;
                }
                draw = (remaining & 1) == 0;
                Velocity += (0, 0.25);
                Origin += Velocity;
                if ((uint) (Origin.X.Floor() - cameraX + 64) >= 384 || (uint) (Origin.Y.Floor() - cameraY + 64) >= 352)
                {
                    Kill();
                    return;
                }
            }
        }
        Visible = draw && (uint) (Origin.X.Floor() - cameraX + 32) < 320 &&
            (uint) (Origin.Y.Floor() - cameraY + 32) < 288;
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
