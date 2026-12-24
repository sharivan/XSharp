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
        base.DoPhysics();
        if (!KillOnOffscreen || Engine.Camera is not { } camera)
            return;

        // $82:806E uses integer coordinates, a 64-pixel margin on all sides
        // and an exclusive upper bound. This differs from sprite visibility.
        int dx = Origin.X.Floor() - camera.Left.Floor();
        int dy = Origin.Y.Floor() - camera.Top.Floor();
        if (dx < -64 || dx >= camera.Width.Floor() + 64 || dy < -64 || dy >= camera.Height.Floor() + 64)
            Kill();
    }

    protected override void OnDeath()
    {
        if (UsesProjectileSlot)
        {
            var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8).Pool;
            pool.WriteRetainedWord(Index, 26, unchecked((ushort)(Velocity.X.RawValue >> 8)));
            pool.WriteRetainedWord(Index, 28, unchecked((ushort)(-Velocity.Y.RawValue >> 8)));
        }
        base.OnDeath();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        CheckCollisionWithWorld = false;
        ContactDamage = TurnCannon.SHOT_DAMAGE;
        HitResponse = HitResponse.IGNORE;
        Invincible = true;
    }
}