using XSharp.Enemies.Common;
using XSharp.Engine.Entities;

namespace XSharp.Enemies.X3;

/// <summary>X3 projectile 12, $3A:F980. Contact lasts 64 moves, then only the blinking tail remains.</summary>
public sealed class WalkBlasterShot : EnemyShot
{
    private int moves;
    private bool retiring;

    protected override bool AutomaticallyRetireOffscreen => false;
    protected override void DoPhysics() { }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        moves = 0;
        retiring = false;
        Animating = false;
    }

    protected override bool OnPreThink()
    {
        if (!base.OnPreThink() || Engine.Paused || MarkedToRemove) return false;
        if (!X3ProjectileSlots.BeginPass(this, CameraEventSlotAddress, retiring))
        {
            CheckTouchingEntities = false;
            return false;
        }

        // $3A:F9EC moves before checking the player. It ignores the contact result.
        PlaceWithoutCollision(Origin + Velocity);
        moves++;
        if (moves <= 64)
        {
            if ((CameraEventSlotAddress != 0 || KillOnOffscreen) && !X3ProjectileSlots.InDrawWindow(Origin))
            {
                X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
                return false;
            }
            if (moves == 1 && CameraEventSlotAddress != 0) CheckTouchingEntities = true;
        }
        else
        {
            // $3A:FA16 moves even on unsubmitted frames and releases on the last move.
            int remaining = 96 - moves;
            Visible = remaining > 0 && (remaining & (remaining >= 16 ? 3 : 7)) == 0 &&
                X3ProjectileSlots.InDrawWindow(Origin);
            if (remaining == 0)
            {
                Kill();
                return false;
            }
        }
        return true;
    }

    protected override void OnStartTouch(Entity entity)
    {
        base.OnStartTouch(entity);
        if (entity is Player player) OnContactDamage(player);
    }

    protected override void OnContactDamage(Player player) => Hurt(player, ContactDamage);

    protected override void OnThink()
    {
        base.OnThink();
        // The extracted Shot sequence stores six entries for each image.
        SetCurrentAnimationByName("Shot", (moves / 2 & 1) * 6);
        Animating = false;
        if (moves == 64)
        {
            ContactDamage = 0;
            CheckTouchingEntities = false;
        }
    }
}
