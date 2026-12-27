using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.TurnCannon;

/// <summary>Stationary muzzle smoke. The small-effect pass runs after the cannon.</summary>
public sealed class TurnCannonSmoke : X1ExpandingSmoke
{
    public override bool InitializeInCurrentUpdate => true;
}

public class TurnCannonShot : Enemy
{
    #region Precache
    [Precache]
    new internal static void Precache()
    {
        Engine.CallPrecacheAction<TurnCannon>();
    }
    #endregion

    public TurnCannonShot()
    {
    }

    protected override void OnCreate()
    {
        base.OnCreate();

        SpawnFacedToPlayer = false;

        PaletteName = "TurnCannonPalette";
        SpriteSheetName = "TurnCannon";

        SetAnimationNames("Shot");
        InitialAnimationName = "Shot";
    }

    public override FixedSingle GetGravity()
    {
        return 0;
    }

    protected override Box GetHitbox()
    {
        return TurnCannon.SHOT_HITBOX;
    }

    private bool UsesProjectileSlot => CameraEventSlotAddress is >= 0x1428 and < 0x1628;

    private bool UsesDiagonalSlot => UsesProjectileSlot && Velocity.Y != 0;

    // $27 owns its on-foot check after movement. Keep the vehicle's own pass
    // and the horizontal projectile's earlier contact phase independent.
    public override bool OwnsPlayerCollisionPass => UsesDiagonalSlot && Engine.Player?.MountedVehicle == null;

    [XSharp.Serialization.NamedSnapshotOnly]
    private bool diagonalSubmitted;

    protected override bool AutomaticallyRetireOffscreen => !UsesProjectileSlot;

    protected override void DoPhysics()
    {
        if (!UsesProjectileSlot)
        {
            base.DoPhysics();
            return;
        }

        // The first projectile dispatch initializes the animation only.
        if (FrameCounter <= 1)
            return;
        // $83:AE65 decrements the initial $60 before each active dispatch.
        // The expiry dispatch has neither motion nor another hit opportunity.
        bool diagonal = UsesDiagonalSlot;
        if (diagonal && FrameCounter > 0x60)
        {
            Kill();
            return;
        }

        base.DoPhysics();
        if (diagonal && HitPlayerAfterDiagonalMove())
        {
            Kill();
            return;
        }
        if (Engine.Camera is not { } camera)
            return;

        // $82:806E uses integer coordinates, a 64-pixel margin on all sides
        // and an exclusive upper bound. This differs from sprite visibility.
        int dx = Origin.X.Floor() - camera.Left.Floor();
        int dy = Origin.Y.Floor() - camera.Top.Floor();
        if (KillOnOffscreen && (dx < -64 || dx >= camera.Width.Floor() + 64 || dy < -64 || dy >= camera.Height.Floor() + 64))
        {
            Kill();
            return;
        }

        // $82:80B4 produces +0E for the next dispatch, including re-entry
        // through the smaller draw rectangle while still in the live area.
        if (diagonal)
            diagonalSubmitted = dx >= -32 && dx < camera.Width.Floor() + 32 &&
                dy >= -16 && dy < camera.Height.Floor() + 16;
    }

    private bool HitPlayerAfterDiagonalMove()
    {
        // $83:AE6D calls $84:9B03 before submission. $84:9C0E includes
        // equality on both axes after discarding the two origins' fractions.
        if (!diagonalSubmitted || !CheckTouchingEntities || Health <= 0 || ContactDamage <= 0 ||
            Engine.Player is not { Alive: true, MarkedToRemove: false, CheckTouchingEntities: true,
                MountedVehicle: null, NoClip: false, PlayerSpawning: false } player ||
            !ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(player)) ||
            !XSharp.Gameplay.X2.X2BusterControl.Intersects(Hitbox, player.Hitbox))
            return false;

        var health = player.Health;
        Hurt(player, ContactDamage);
        return player.Health < health;
    }

    protected override void OnDeath()
    {
        if (UsesProjectileSlot)
        {
            var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8).Pool;
            pool.WriteRetainedWord(Index, 26, unchecked((ushort)(Velocity.X.RawValue >> 8)));
            // $87:9ABB and $83:A692 only write/integrate horizontal speed.
            if (UsesDiagonalSlot || Engine.CurrentGame != Content.OriginalGame.X1)
                pool.WriteRetainedWord(Index, 28, unchecked((ushort)(-Velocity.Y.RawValue >> 8)));
        }
        base.OnDeath();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        CheckCollisionWithWorld = false;
        diagonalSubmitted = false;
        ContactDamage = TurnCannon.SHOT_DAMAGE;
        HitResponse = HitResponse.IGNORE;
        Invincible = true;
    }
}