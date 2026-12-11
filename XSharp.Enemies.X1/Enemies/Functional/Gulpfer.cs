using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>X1 USA82:A33A. Native coupled fish/player controller; no generic capture or drops.</summary>
public sealed class Gulpfer : ContentEnemy, IX1GulpferServices, ICapturedPlayerWeaponReceiver
{
    public static EnemyDefinition Data { get; } = new(typeof(Gulpfer),new(EnemyMotion.Swim,Health:10,Damage:2),nativeAnimation:true)
    { PlacementParameters=(_,origin)=>new{Origin=origin} };
    public override EnemyDefinition Definition=>Data;
    public override bool UsesGenericController=>false;
    public X1GulpferControl OriginalControl { get; }=new();
    public override bool InitializeInCurrentUpdate=>true;
    protected override bool AutomaticallyRetireOffscreen=>false;
    protected override bool UseX1StandardBusterDamage=>true;
    private long initializedFrame;
    private bool finishingDeath;
    private int age;
    public override int ControllerAge=>age;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);Engine.PrecacheEntityAssets<GulpferBubble>();
    }
    protected override void OnCreate()
    {
        base.OnCreate();SpawnFacedToPlayer=false;SetAnimationNames("Idle","Move","Attack","Original");
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();CheckCollisionWithWorld=CheckCollisionWithSolidSprites=false;
        HitResponse=XSharp.Engine.Entities.Enemies.HitResponse.ACCEPT;age=0;finishingDeath=false;Animating=false;
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();initializedFrame=Engine.FrameCounter;OriginalControl.Initialize(Origin);Sync();
    }
    protected override void UpdateController()
    {
        age++;
        if(Engine.FrameCounter!=initializedFrame)OriginalControl.Advance(this);
        if(KillOnOffscreen && OriginalControl.Outside(Engine.Camera.Left.Floor(),Engine.Camera.Top.Floor(),Engine.Camera.Width.Floor(),Engine.Camera.Height.Floor()))
            OriginalControl.Retire(this);
        Sync();
        if(!OriginalControl.Alive)
        {
            if(OriginalControl.Dying){finishingDeath=true;Break();}else Kill();
        }
    }
    private void Sync()
    {
        Origin=OriginalControl.Origin;Velocity=OriginalControl.Velocity;Direction=OriginalControl.Right?Direction.RIGHT:Direction.LEFT;
        OriginalControl.UpdateViewport(Engine.Camera.Left.Floor(),Engine.Camera.Top.Floor(),Engine.Camera.Width.Floor(),Engine.Camera.Height.Floor());
        Visible=OriginalControl.Visible;Animating=false;SetCurrentAnimationByName("Original",OriginalControl.Animation.Frame);
        ContactDamage=OriginalControl.Dying || OriginalControl.Capturing?0:2;
        if(Health!=OriginalControl.Health)Health=OriginalControl.Health;
        UpdatePartition();
    }
    protected override Box GetHitbox()=>OriginalControl.Hitbox;
    public override FixedSingle GetGravity()=>0;
    protected override void DoPhysics() { }
    protected override bool OnTakeDamage(Sprite attacker,ref FixedSingle damage)
        =>!OriginalControl.Dying && base.OnTakeDamage(attacker,ref damage);
    protected override FixedSingle GetWeaponDamage(Sprite attacker,FixedSingle damage)
        =>attacker is INativeWeaponAttack{UsesOriginalWeaponDamage:true,WeaponGame:OriginalGame.X1,NativeWeaponIndex:<30} native
            ? X1GulpferData.Read(0x86EFD7+native.NativeWeaponIndex,true):base.GetWeaponDamage(attacker,damage);
    protected override void OnDamaged(Sprite attacker,FixedSingle damage)
    {
        base.OnDamaged(attacker,damage);OriginalControl.WeaponDamage(this,Health.Floor());
    }
    protected override bool OnBreak()
    {
        if(finishingDeath)return base.OnBreak();
        if(OriginalControl.Alive && !OriginalControl.Dying)OriginalControl.WeaponDamage(this,0);
        return false;
    }
    protected override void OnExplode() { } // Native script6/7 owns both art and its single cue23.
    protected override void DropItems() { } // No pickup helper in either original death path.
    protected override void OnDeath()
    {
        OriginalControl.Retire(this);base.OnDeath();
    }
    public bool ReceiveCapturedWeapon(Player player,Weapon weapon)
    {
        if(!OriginalControl.Swallowed || player.CaptureOwner!=this || OriginalControl.Dying)return false;
        // The native temporary receiver uses the request's weapon ID, even when
        // the visible projectile would still be in a harmless muzzle phase.
        if(weapon is INativeWeaponAttack{UsesOriginalWeaponDamage:true,WeaponGame:OriginalGame.X1,NativeWeaponIndex:<30})
            weapon.Hurt(this,1);
        else weapon.Hit(this);
        return true;
    }
    Vector IX1GulpferServices.PlayerOrigin=>Engine.Player?.Origin??Origin;
    Box IX1GulpferServices.PlayerHitbox=>Engine.Player?.Hitbox??Box.EMPTY_BOX;
    bool IX1GulpferServices.CanCapturePlayer=>Engine.Player?.CanBeCapturedBy(this)==true;
    bool IX1GulpferServices.OwnsPlayer=>Engine.Player?.CaptureOwner==this;
    bool IX1GulpferServices.JumpPressed=>Engine.Player?.PressedJump==true;
    bool IX1GulpferServices.HorizontalHeld=>Engine.Player is {} p && (p.Keys&(Keys.LEFT|Keys.RIGHT))!=0;
    bool IX1GulpferServices.CapturePlayer()=>Engine.Player?.TryCapture(this)==true;
    void IX1GulpferServices.SuctionPlayer(Vector delta)
    {
        if(Engine.Player is not {} p || p.NoClip || p.GodMode)return;
        Vector velocity=p.Velocity;
        if(p.CaptureOwner==this)p.SetCapturedPose(this,p.Origin+delta,false,false);else p.Origin+=delta;
        p.Velocity=(velocity.X,velocity.Y>0?0:velocity.Y);
    }
    void IX1GulpferServices.PlaceCapturedPlayer(Vector origin,bool swallowed)
        =>Engine.Player?.SetCapturedPose(this,origin,swallowed,swallowed && !OriginalControl.Dying);
    void IX1GulpferServices.ReleasePlayer()=>Engine.Player?.ReleaseCapture(this);
    void IX1GulpferServices.DamagePlayer(int damage)=>Engine.Player?.DamageCaptured(this,damage);
    void IX1GulpferServices.DeathSound()=>PlayNativeSound(0x23,"Gulpfer own death");
    byte IX1GulpferServices.NextRandom()=>unchecked((byte)Engine.RNG.NextValue());
    byte IX1GulpferServices.Terrain(ushort x,ushort y)=>ReadTerrain(x,y);
    internal static byte ReadTerrain(ushort x,ushort y)=>(byte)(Engine.World.ForegroundLayout.GetMapFrom(new Vector(x,y)+Consts.WORLD_OFFSET)?.CollisionData??0);
    void IX1GulpferServices.EmitBubble(bool rising,int horizontalOffset)
    {
        if(Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots?31:Consts.MAX_ENTITIES) is not {} slot)return;
        GulpferBubble bubble=Engine.Entities.Create<GulpferBubble>(new{Origin=OriginalControl.Origin.RoundToFloor()+
            (OriginalControl.Right?horizontalOffset:-horizontalOffset,0),Rising=rising,NativeSlot=slot,
            Owner=Engine.Entities.GetReferenceTo(this),Direction=OriginalControl.Right?Direction.RIGHT:Direction.LEFT});
        bubble.NativeSlot=slot;bubble.Spawn();
    }
}
