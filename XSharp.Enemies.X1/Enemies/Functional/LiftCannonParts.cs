using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies.Tombot;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>Regular58, HP4 and row1; its removal releases the native platform.</summary>
public sealed class LiftCannonGun : Enemy
{
    public EntityReference<LiftCannon> Owner {get;set;}
    public override bool InitializeInCurrentUpdate=>true;
    public override OriginalGame SoundGame=>OriginalGame.X1;
    protected override bool UseX1StandardBusterDamage=>true;
    protected override bool AutomaticallyRetireOffscreen=>false;
    [Precache] internal static void Precache(){ }
    protected override void OnCreate()
    {
        base.OnCreate();SpawnFacedToPlayer=false;MirrorAnimationFromDirection=false;
        SpriteSheetName=PaletteName=LiftCannon.Data.Key;SetAnimationNames("Original");InitialAnimationName="Original";
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();CheckCollisionWithWorld=CheckCollisionWithSolidSprites=false;Health=4;ContactDamage=3;
        SmallHealthDropOdd=SmallAmmoDropOdd=BigHealthDropOdd=BigAmmoDropOdd=LifeUpDropOdd=0;Animating=false;
    }
    protected override void OnPostSpawn(){base.OnPostSpawn();Sync();}
    protected override void OnThink(){base.OnThink();Sync();}
    protected override void OnPostThink(){base.OnPostThink();if(Alive && !MarkedToRemove)Sync();}
    private void Sync()
    {
        if(Owner?.Target is not {Alive:true,MarkedToRemove:false} parent){Kill();return;}
        Origin=parent.OriginalControl.HeadOrigin;SetCurrentAnimationByName("Original",parent.OriginalControl.HeadAnimation.Frame);Animating=false;
        Visible=!IsOffscreen(VectorKind.ORIGIN);
    }
    protected override Box GetHitbox()=>new(-14,-11,28,22);
    protected override void DoPhysics(){ }
    public override FixedSingle GetGravity()=>0;
    protected override FixedSingle GetWeaponDamage(Sprite attacker,FixedSingle damage)
        =>damage>0 && attacker is INativeWeaponAttack {UsesOriginalWeaponDamage:true,WeaponGame:OriginalGame.X1,NativeWeaponIndex:<30} hit
            ? X1LiftCannonData.Read(0x86EF7D+hit.NativeWeaponIndex,true):base.GetWeaponDamage(attacker,damage);
    protected override void DropItems(){ }
    protected override void OnDeath(){Owner?.Target?.OriginalControl.LoseHead();base.OnDeath();}
}

/// <summary>Regular5A. The first shaft is solid; the added lower image is decorative.</summary>
public sealed class LiftCannonColumn : Enemy
{
    public override OriginalGame SoundGame=>OriginalGame.X1;
    public EntityReference<LiftCannon> Owner {get;set;}
    public bool Decorative {get;set;}
    public override bool InitializeInCurrentUpdate=>true;
    protected override bool AutomaticallyRetireOffscreen=>false;
    [Precache] internal static void Precache(){ }
    protected override void OnCreate()
    {
        base.OnCreate();SpawnFacedToPlayer=false;MirrorAnimationFromDirection=false;
        SpriteSheetName=PaletteName=LiftCannon.Data.Key;SetAnimationNames("Original");InitialAnimationName="Original";
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();CheckCollisionWithWorld=CheckCollisionWithSolidSprites=false;CheckTouchingEntities=!Decorative;
        CollisionData=Decorative?CollisionData.NONE:CollisionData.SOLID;Animating=false;
        ContactDamage=0;Health=1;HitResponse=HitResponse.REFLECT;
    }
    protected override void OnPostSpawn(){base.OnPostSpawn();Sync();}
    protected override void OnThink(){base.OnThink();Sync();}
    protected override void OnPostThink(){base.OnPostThink();if(Alive && !MarkedToRemove)Sync();}
    private void Sync()
    {
        if(Owner?.Target is not {Alive:true,MarkedToRemove:false} parent){Kill();return;}
        SetCurrentAnimationByName("Original",7);Animating=false;
    }
    protected override Box GetHitbox()=>Decorative?Box.EMPTY_BOX:new(-15,-81,30,210);
    protected override void DoPhysics()
    {
        if(Owner?.Target is not {Alive:true,MarkedToRemove:false} parent)return;
        Velocity=parent.OriginalControl.ColumnOrigin+(0,Decorative?64:0)-Origin;
        base.DoPhysics();Velocity=parent.OriginalControl.Velocity;
    }
    public override FixedSingle GetGravity()=>0;
}

/// <summary>Source hostile13/27, using only the copied bullet image6 and selector5.</summary>
public sealed class LiftCannonShot : Enemy
{
    public Vector LaunchVelocity {get;set;}
    public bool Diagonal {get;set;}
    public SnesObjectSlot NativeSlot {get;set;}
    public X1LiftCannonShotControl OriginalControl {get;}=new();
    private long initializedFrame;
    public override bool InitializeInCurrentUpdate=>true;
    protected override bool AutomaticallyRetireOffscreen=>false;
    [Precache] internal static void Precache(){ }
    protected override void OnCreate()
    {
        base.OnCreate();SpawnFacedToPlayer=false;MirrorAnimationFromDirection=false;
        SpriteSheetName=PaletteName=LiftCannon.Data.Key;SetAnimationNames("Original");InitialAnimationName="Original";
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();CheckCollisionWithWorld=CheckCollisionWithSolidSprites=false;Health=2;ContactDamage=2;
        HitResponse=HitResponse.IGNORE;Invincible=true;Animating=false;
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();if(NativeSlot.Address!=0)Origin=NativeSlot.ApplyFractions(Origin);initializedFrame=Engine.FrameCounter;
        OriginalControl.Initialize(Origin,LaunchVelocity,Diagonal,Engine.Camera.Left.Floor(),Engine.Camera.Top.Floor(),Engine.Camera.Width.Floor(),Engine.Camera.Height.Floor());Sync();
    }
    protected override void OnThink()
    {
        base.OnThink();if(Engine.FrameCounter!=initializedFrame)OriginalControl.Advance(Engine.Camera.Left.Floor(),Engine.Camera.Top.Floor(),Engine.Camera.Width.Floor(),Engine.Camera.Height.Floor(),KillOnOffscreen);
        Sync();if(!OriginalControl.Alive)Kill();
    }
    private void Sync(){Origin=OriginalControl.Origin;Velocity=OriginalControl.Velocity;Visible=OriginalControl.Visible;SetCurrentAnimationByName("Original",6);Animating=false;}
    protected override Box GetHitbox()=>new(-5,-5,10,10);
    protected override void DoPhysics(){ }
    public override FixedSingle GetGravity()=>0;
    protected override void OnContactDamage(Player player){base.OnContactDamage(player);Kill();}
    protected override void OnDeath()
    {
        if(NativeSlot.Address!=0)SnesObjectPoolController.GetOrCreate(Engine,0x1428,64,8).Pool.Release(Index,Origin);
        NativeSlot=default;base.OnDeath();
    }
}

/// <summary>Small09 subtype0. Reuses the already extracted sprite17 smoke art,
/// while retaining its own stationary source lifetime instead of Tombot motion.</summary>
public sealed class LiftCannonSmoke : SpriteEffect,IX1SmallPoolEffect
{
    public int NativeSlot {get;set;}
    private XSharp.Enemies.Common.Native.NativeSpriteAnimation animation=new();
    private long initializedFrame;
    public override bool InitializeInCurrentUpdate=>true;
    protected override bool AutomaticallyRetireOffscreen=>false;
    [Precache] internal static void Precache()=>Engine.PrecacheEntityAssets<TombotTakeoffDust>();
    protected override void OnCreate(){base.OnCreate();SpriteSheetName="TombotDust";SetAnimationNames("Expand");InitialAnimationName="Expand";}
    protected override Box GetHitbox()=>Box.EMPTY_BOX;
    protected override void DoPhysics(){ }
    protected override void OnSpawn(){base.OnSpawn();CheckTouchingEntities=CheckCollisionWithWorld=CheckCollisionWithSolidSprites=false;HasGravity=false;Animating=false;}
    protected override void OnPostSpawn(){base.OnPostSpawn();initializedFrame=Engine.FrameCounter;animation.Set(X1LiftCannonData.SmokeTable,0,X1LiftCannonData.Read);Advance();}
    protected override void OnThink(){base.OnThink();if(Engine.FrameCounter!=initializedFrame)Advance();}
    private void Advance()
    {
        animation.Advance(0xAF0000,X1LiftCannonData.Read);
        if((animation.Flags&128)!=0 && animation.Remaining==1){Kill();return;}
        SetCurrentAnimationByName("Expand",animation.Frame==31?5:animation.Frame-3);Animating=false;Visible=!IsOffscreen(VectorKind.ORIGIN);
    }
}
