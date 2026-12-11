using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>X1 USA87:E7D4: solid native platform, with separately destructible gun58 and column5A.</summary>
public sealed class LiftCannon : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(LiftCannon),new(EnemyMotion.Lift,
        Defense:EnemyDefense.Armored,Health:1,Damage:0,Solid:true),nativeAnimation:true)
    {PlacementParameters=(_,origin)=>new{Origin=origin}};
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController=>false;
    public override bool InitializeInCurrentUpdate=>true;
    protected override bool AutomaticallyRetireOffscreen=>false;
    public X1LiftCannonControl OriginalControl {get;}=new();
    private long initializedFrame;
    private int age;
    public override int ControllerAge=>age;
    private EntityReference<LiftCannonGun> gun;
    private EntityReference<LiftCannonColumn> column,extension;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<LiftCannonGun>();Engine.PrecacheEntityAssets<LiftCannonColumn>();
        Engine.PrecacheEntityAssets<LiftCannonShot>();Engine.PrecacheEntityAssets<LiftCannonSmoke>();
    }
    protected override void OnCreate()
    {
        base.OnCreate();SpawnFacedToPlayer=false;MirrorAnimationFromDirection=false;
        SetAnimationNames("Idle","Move","Attack","Original");
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();age=0;CheckCollisionWithWorld=CheckCollisionWithSolidSprites=false;Animating=false;
        CollisionData=CollisionData.SOLID;ContactDamage=0;HitResponse=XSharp.Engine.Entities.Enemies.HitResponse.REFLECT;
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();OriginalControl.Initialize(Origin);initializedFrame=Engine.FrameCounter;
        SetCurrentAnimationByName("Original",8);Animating=false;
        var owner=Engine.Entities.GetReferenceTo(this);
        if(!Engine.Entities.TryCreate<LiftCannonGun>(out gun,new{Owner=owner,Origin=OriginalControl.HeadOrigin})) {Kill();return;}
        gun.Target.Spawn();
        if(!Engine.Entities.TryCreate<LiftCannonColumn>(out column,new{Owner=owner,Origin=OriginalControl.ColumnOrigin})) {Kill();return;}
        column.Target.Spawn();
    }
    protected override void UpdateController()
    {
        age++;
        if(Engine.FrameCounter!=initializedFrame)
            OriginalControl.Advance((ushort)(Engine.Player?.Origin.Y.Floor()??Origin.Y.Floor()),HasPlayerContact(),ReadTerrain,EmitShot,EmitSmoke);
        if(KillOnOffscreen && OriginalControl.OutsideCamera(Engine.Camera.Left.Floor(),Engine.Camera.Top.Floor(),Engine.Camera.Width.Floor(),Engine.Camera.Height.Floor())){Kill();return;}
        if(OriginalControl.SecondaryColumn && extension is null &&
            Engine.Entities.TryCreate<LiftCannonColumn>(out extension,new{Owner=Engine.Entities.GetReferenceTo(this),Decorative=true,Origin=OriginalControl.ColumnOrigin+(0,64)}))extension.Target.Spawn();
        Velocity=OriginalControl.Origin-Origin;
        SetCurrentAnimationByName("Original",OriginalControl.PlatformAnimation.Frame);Animating=false;
    }
    protected override void DoPhysics()
    {
        // Commit the controller's displacement through the existing solid-sprite
        // path, preserving rider jump velocity and the calibrated support rules.
        base.DoPhysics();Velocity=OriginalControl.Velocity;
    }
    protected override Box GetHitbox()=>new(-17,-6,34,12);
    protected override Box GetCollisionBox()=>GetHitbox();
    public override FixedSingle GetGravity()=>0;
    protected override void DropItems(){ }
    protected override void OnDeath()
    {
        OriginalControl.Retire();gun?.Target?.Kill();column?.Target?.Kill();extension?.Target?.Kill();base.OnDeath();
    }
    private bool HasPlayerContact()
    {
        if(Engine.Player is not {Alive:true,NoClip:false} p || p.Dying)return false;
        // Source2C tests any side contact in phases0A/0E, not only a rider.
        // Carry and jump eligibility stay in the engine's solid-sprite physics.
        var box=p.Hitbox;var platform=Hitbox;
        return box.Right>=platform.Left-1 && box.Left<=platform.Right+1 &&
            box.Bottom>=platform.Top-1 && box.Top<=platform.Bottom+1;
    }
    private static byte ReadTerrain(X1TerrainSample p)=>(byte)(Engine.World.ForegroundLayout.GetMapFrom(new Vector(p.X,p.Y)+Consts.WORLD_OFFSET)?.CollisionData??0);
    private bool EmitShot(X1LiftCannonEmission e)
    {
        if(Engine.Entities.Count>=Consts.MAX_ENTITIES)return false;
        var pool=Engine.UseOriginalObjectSlots?SnesObjectPoolController.GetOrCreate(Engine,0x1428,64,8).Pool:null;
        if(pool is {HasFree:false})return false;
        if(!Engine.Entities.TryCreate<LiftCannonShot>(out var shot,new{Origin=e.Origin,LaunchVelocity=e.Velocity,Diagonal=e.Diagonal}))return false;
        if(pool!=null)
        {
            if(!pool.TryAllocate(shot.Target.Index,out var slot))throw new InvalidOperationException("Lift Cannon projectile admission changed.");
            shot.Target.NativeSlot=slot;
        }
        shot.Target.Spawn();return true;
    }
    private bool EmitSmoke(Vector origin)
    {
        if(Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots?31:Consts.MAX_ENTITIES) is not {} slot)return false;
        LiftCannonSmoke effect=Engine.Entities.Create<LiftCannonSmoke>(new{Origin=origin,NativeSlot=slot});effect.Spawn();return true;
    }
}
