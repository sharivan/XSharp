using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Type-15/06 and /08 contact-only pieces, following two history entries behind the chassis.</summary>
internal sealed class PararoidS38Limb : Enemy
{
    internal EntityReference<PararoidS38Components> Components { get; set; } = null!;
    internal PararoidS38ComponentMotion Motion { get; set; } = null!;
    public override OriginalGame SoundGame => OriginalGame.X2;
    public override int ControllerPriority => (Components?.Target?.Chassis?.Target?.Body?.Target?.ControllerPriority ?? 0) + 1;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = PararoidS38Part.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Health = 255;
        Invincible = true;
        // These routines call contact helper D752, but never the weapon helper D79A.
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 2;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        Sync();
    }

    internal void SetContactEnabled(bool enabled)
    {
        CheckTouchingEntities = enabled;
        ContactDamage = enabled ? 2 : 0;
    }

    internal void Sync()
    {
        Origin = Motion.Origin;
        SetCurrentAnimationByName("Original", Motion.Animation.Frame);
        Animating = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Components?.Target is not { Alive: true, MarkedToRemove: false })
            Kill();
    }

    // $06:C411 and C407 are native center/half-size contact records.
    protected override Box GetHitbox()
    {
        return Motion == null || ContactDamage <= 0 ? Box.EMPTY_BOX : Motion.Subtype == 6
        ? new(15, -3, 14, 18) : new(-26, -11, 42, 50);
    }

    protected override void DoPhysics()
    {
    }
}
