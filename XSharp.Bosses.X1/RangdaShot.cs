using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

public sealed class RangdaShot : Enemy, IX1HostileProjectile
{
    private Vector launch;
    // $88:8008 clears +$12, placing the shot ahead of X.
    protected override byte? OriginalObjectQueue => 0;
    public override byte? OriginalObjectPriority => 2;
    public override OriginalGame SoundGame => OriginalGame.X1;

    // $88:B17E -> $88:8000. Shots share the projectile bank, not the eye slots.
    internal static void Fire(Vector source, Vector velocity)
    {
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8);
        if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<RangdaShot>(out var reference)) return;
        var shot = reference.Target;
        if (!pool.TryAdmitX1Actor(shot, source))
            throw new InvalidOperationException("Lost Rangda shot slot.");
        shot.launch = velocity;
        shot.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SpriteSheetName = "Rangda";
        SetAnimationNames("Shot");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        InitializeHealth(2);
        ContactDamage = 2;
        HitResponse = HitResponse.IGNORE;
        Velocity = launch;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
    }

    protected override Box GetHitbox() => new(Vector.NULL_VECTOR, (-2, -2), (2, 2));
    protected override void DoPhysics() { }
    protected override void OnThink()
    {
        base.OnThink();
        Origin += Velocity;
        if (IsOffscreen(BoxKind.HITBOX) || !Engine.BossBattle) Kill();
    }
}
