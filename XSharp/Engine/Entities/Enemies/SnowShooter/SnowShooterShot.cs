using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.SnowShooter;

/// <summary>Original enemy-projectile23, not another body instance.</summary>
public class SnowShooterShot : Enemy
{
    [Precache]
    new internal static void Precache() => Engine.CallPrecacheAction<SnowShooter>();
    private long initializedFrame;
    public SnesObjectSlot NativeSlot { get; set; }
    public X1SnowShooterShotControl OriginalControl { get; } = new();
    // $87:DFCD runs after the projectile sweep. The allocated $23
    // keeps its requested coordinates until $87:8968 runs next update.
    public override bool InitializeInCurrentUpdate =>
        NativeSlot.Address == 0 || Engine.CurrentGame != OriginalGame.X1;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override void OnCreate()
    {
        base.OnCreate();SpawnFacedToPlayer=false;DefaultDirection=Direction.LEFT;
        PaletteName="snowShooterPalette";SpriteSheetName="SnowShooter";
        SetAnimationNames("Shot");InitialAnimationName="Shot";
    }
    protected override Box GetHitbox() => SnowShooter.SHOT_HITBOX;
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }
    protected override void OnSpawn()
    {
        base.OnSpawn();CheckCollisionWithWorld=CheckCollisionWithSolidSprites=false;
        Health=2;ContactDamage=SnowShooter.SHOT_DAMAGE;HitResponse=HitResponse.IGNORE;Invincible=true;
        Animating=false;
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        // Final init parameters follow Sprite.OnSpawn's velocity reset. Native
        // recycled slots retain fractions after the authored integer origin.
        if(NativeSlot.Address!=0)Origin=NativeSlot.ApplyFractions(Origin);
        initializedFrame=Engine.FrameCounter;
        OriginalControl.Initialize(Origin,Velocity,Engine.Camera.Left.Floor(),Engine.Camera.Top.Floor(),Engine.Camera.Width.Floor(),Engine.Camera.Height.Floor());
        Sync();
        if(!PlayNativeSound(0x34,"Snow Shooter projectile launch"))Engine.PlaySound(5,"Beam Pulse");
    }
    private void Sync() { Origin=OriginalControl.Origin;Velocity=OriginalControl.Velocity;Visible=OriginalControl.Visible;Animating=false; }
    protected override void OnThink()
    {
        base.OnThink();if(Engine.Paused)return;
        if(Engine.FrameCounter!=initializedFrame)OriginalControl.Advance(Engine.Camera.Left.Floor(),Engine.Camera.Top.Floor(),Engine.Camera.Width.Floor(),Engine.Camera.Height.Floor(),KillOnOffscreen);
        Sync();
        if(!OriginalControl.Alive)Kill();
    }
    protected override void OnDeath()
    {
        if (NativeSlot.Address != 0)
        {
            var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8).Pool;
            if (Alive && pool.TryGetOwnedSlot(Index, out var slot) && slot.Address == NativeSlot.Address)
                pool.WriteRetainedByte(Index, 0x12, 6);
            pool.Release(Index, Origin);
            if (CameraEventSlotAddress == NativeSlot.Address)
                CameraEventSlotAddress = 0;
        }
        NativeSlot = default;
        base.OnDeath();
    }
}
