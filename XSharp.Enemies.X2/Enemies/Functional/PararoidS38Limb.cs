using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Type-15 contact limbs, upper guard and feet linked to the chassis.</summary>
internal sealed class PararoidS38Limb : Enemy
{
    internal EntityReference<PararoidS38Components> Components { get; set; } = null!;
    internal PararoidS38ComponentMotion Motion { get; set; } = null!;
    protected override byte? OriginalObjectQueue => 4;
    protected override int? ObjectSubmissionIndex => PararoidS38Components.SubmissionIndex(Motion?.Subtype);
    private bool Guard => Motion?.Subtype is 0 or 10;
    public override bool OwnsWeaponCollisionPass => true;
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
        // Only $04:8BBE and $04:8FFE scan weapons after touching X.
        // The two other arms execute contact alone.
        HitResponse = Guard ? HitResponse.REFLECT : HitResponse.IGNORE;
        ContactDamage = 2;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        Sync();
        Visible = PararoidS38.RequestsDraw(Origin);
    }

    internal void SetContactEnabled(bool enabled)
    {
        CheckTouchingEntities = enabled;
        ContactDamage = enabled ? 2 : 0;
        HitResponse = enabled && Guard ? HitResponse.REFLECT : HitResponse.IGNORE;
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

    // $06:C3FD, C411, C407 and C41B. Sprite mirrors the offsets.
    protected override Box GetHitbox()
    {
        if (Motion == null || ContactDamage <= 0) return Box.EMPTY_BOX;
        return Motion.Subtype switch
        {
            0 => new(-21, -36, 32, 16),
            6 => new(15, -3, 14, 18),
            8 => new(-26, -11, 42, 50),
            10 => new(-4, 11, 18, 28),
            _ => Box.EMPTY_BOX
        };
    }

    protected override void DoPhysics()
    {
    }
}
