using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

internal sealed class DeathRogumerCannonShot : Enemy
{
    internal DeathRogumerCannonShotMotion Motion = null!;
    private long initializedFrame;
    public override OriginalGame SoundGame => OriginalGame.X1;
    public override int ControllerPriority => 100;
    [Precache]
    internal static void Precache()
    {
    }
    internal static bool Emit(Vector origin, Direction facing)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 1)
            return false;
        var shot = Engine.Entities.Create<DeathRogumerCannonShot>().Target;
        shot.Origin = origin;
        shot.Direction = facing;
        shot.Motion = new(origin, facing);
        shot.Spawn();
        return true;
    }
    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = DeathRogumerCannon.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        InitializeHealth(2);
        ContactDamage = 2;
        HitResponse = HitResponse.IGNORE;
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        initializedFrame = Engine.FrameCounter;
        Sync();
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (initializedFrame == Engine.FrameCounter)
            return;
        Motion.Advance(HitPlayer, () => unchecked((ushort) (Motion.Origin.X.Floor() - Engine.Camera.Left.Floor() + 32)) < 320 &&
            unchecked((ushort) (Motion.Origin.Y.Floor() - Engine.Camera.Top.Floor() + 16)) < 256);
        Sync();
        if (Motion.RequestsExplosion)
            OnExplode();
        if (Motion.Finished)
            Kill();
    }
    private bool HitPlayer()
    {
        Sync();
        if (Engine.Player is not { Alive: true, NoClip: false } p || !Hitbox.RoundOriginToFloor().IsOverlaping(p.Hitbox.RoundOriginToFloor()))
            return false;
        Hurt(p, ContactDamage);
        return true;
    }
    private void Sync()
    {
        Origin = Motion.Origin;
        Direction = Motion.Facing;
        SetCurrentAnimationByName("Original", Motion.Animation.Frame);
        Animating = false;
    }
    protected override Box GetHitbox()
    {
        return new(-8, -5, 16, 10);
    }

    protected override void DoPhysics()
    {
    }
}
