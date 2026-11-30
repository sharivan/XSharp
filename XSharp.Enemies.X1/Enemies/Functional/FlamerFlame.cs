using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

internal sealed class FlamerFlame : Enemy
{
    internal EntityReference<Flamer> Owner;
    internal FlamerFlameMotion Motion;
    public override OriginalGame SoundGame => OriginalGame.X1;
    public override int ControllerPriority => 100 + (Motion?.Part ?? 0);
    [Precache]
    internal static void Precache()
    {
    } // Body prepares the shared sheet, palette and scripts.
    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Flamer.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        InitializeHealth(1);
        ContactDamage = 2;
        HitResponse = HitResponse.IGNORE;
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        Sync();
        Visible = false; // Source initialization does not draw a link yet.
    }
    protected override void OnThink()
    {
        base.OnThink();
        var body = Owner?.Target;
        Motion.Advance(body?.Motion, body is { Alive: true, MarkedToRemove: false } && body.Health > 0,
            (part, distance, facing) => body is { Alive: true, MarkedToRemove: false } && body.Emit(part, distance, facing));
        Sync();
        Visible = true;
        if (Motion.Finished)
        {
            Kill();
            return;
        }
        if (Motion.ContactActive && Engine.Player is { Alive: true, NoClip: false } player &&
            Hitbox.RoundOriginToFloor().IsOverlaping(player.Hitbox.RoundOriginToFloor()))
            Hurt(player, ContactDamage);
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
        return new(-5, -5, 10, 10);
    }

    protected override void DoPhysics()
    {
    }
    protected override void DropItems()
    {
    }
}
