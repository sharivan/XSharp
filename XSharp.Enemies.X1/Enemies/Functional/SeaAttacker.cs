using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>X1 USA82:A189 body and four native animation programs. Source
/// placement bytes are decoded before construction into named settings.</summary>
public sealed class SeaAttacker : ContentEnemy
{
    public static EnemyDefinition Data { get; }=new(typeof(SeaAttacker),new(EnemyMotion.Swim,Health:2,Damage:2),nativeAnimation:true)
    {
        PlacementParameters=(source,origin)=>new {Origin=origin,ExtendedRise=(source&255)!=0}
    };
    public override EnemyDefinition Definition=>Data;
    public override bool UsesGenericController=>false;
    public bool ExtendedRise { get; set; }
    public SeaAttackerRiseBand RiseBand { get; set; }
    public SnesObjectSlot NativeSlot { get; set; }
    public X1SeaAttackerControl OriginalControl { get; }=new();
    private long initializedFrame;
    private int age;
    private bool fatalPending,finishingDestruction;
    public override int ControllerAge=>age;
    public override bool InitializeInCurrentUpdate=>true;
    protected override bool AutomaticallyRetireOffscreen=>false;
    protected override bool UseX1StandardBusterDamage=>true;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<SnesObjectPoolController>();
        Engine.PrecacheEntityAssets<SmallHealthRecover>();Engine.PrecacheEntityAssets<BigHealthRecover>();
        Engine.PrecacheEntityAssets<SmallAmmoRecover>();Engine.PrecacheEntityAssets<BigAmmoRecover>();Engine.PrecacheEntityAssets<LifeUp>();
    }
    protected override void OnCreate()
    {
        base.OnCreate();SpawnFacedToPlayer=false;
        SetAnimationNames("Idle","Move","Attack","Original");
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();CheckCollisionWithWorld=CheckCollisionWithSolidSprites=false;
        age=0;fatalPending=finishingDestruction=false;Animating=false;
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();initializedFrame=Engine.FrameCounter;
        if(NativeSlot.Address!=0)Origin=NativeSlot.ApplyFractions(Origin);
        OriginalControl.Initialize(Origin,unchecked((ushort)(Engine.Player?.Origin.X.Floor()??Origin.X.Floor())),ExtendedRise,RiseBand);
        OriginalControl.UpdateViewport(Engine.Camera.Left.Floor(),Engine.Camera.Top.Floor(),
            Engine.Camera.Width.Floor(),Engine.Camera.Height.Floor(),KillOnOffscreen);
        Sync();
        if(!OriginalControl.Alive)Kill();
    }
    protected override void UpdateController()
    {
        age++;
        if(Engine.FrameCounter!=initializedFrame)
            OriginalControl.Advance(unchecked((ushort)(Engine.Player?.Origin.X.Floor()??Origin.X.Floor())),
                Engine.Camera.Left.Floor(),Engine.Camera.Top.Floor(),Engine.Camera.Width.Floor(),Engine.Camera.Height.Floor(),KillOnOffscreen);
        Sync();
        if(!OriginalControl.Alive)
        {
            if(OriginalControl.Destruction) { finishingDestruction=true;Break(); }else Kill();
        }
    }
    private void Sync()
    {
        Origin=OriginalControl.Origin;Velocity=OriginalControl.Velocity;Direction=OriginalControl.Right?Direction.RIGHT:Direction.LEFT;
        Visible=OriginalControl.Visible;SetCurrentAnimationByName("Original",OriginalControl.Animation.Frame);Animating=false;UpdatePartition();
    }
    protected override Box GetHitbox()=>OriginalControl.Hitbox;
    public override FixedSingle GetGravity()=>0;
    protected override void DoPhysics() { }
    protected override FixedSingle GetWeaponDamage(Sprite attacker,FixedSingle damage)
        =>damage>0 && attacker is INativeWeaponAttack {UsesOriginalWeaponDamage:true,WeaponGame:OriginalGame.X1,NativeWeaponIndex:<30} hit
            ? XSharp.Engine.Players.X1EnemyDamageData.Standard[hit.NativeWeaponIndex] : base.GetWeaponDamage(attacker,damage);
    protected override void OnDamaged(Sprite attacker,FixedSingle damage)
    {
        base.OnDamaged(attacker,damage);
        if(Health==0 && OriginalControl.Alive) { fatalPending=true;OriginalControl.BeginDestruction();ContactDamage=0; }
    }
    protected override bool OnBreak()=>(!fatalPending || finishingDestruction) && base.OnBreak();
    protected override void DropItems()=>AmenhopperRuntime.Drop(Origin,1);
    protected override void OnDeath()
    {
        if(NativeSlot.Address!=0)SnesObjectPoolController.GetOrCreate(Engine,0x0E68,64,15).Pool.Release(Index,Origin);
        NativeSlot=default;base.OnDeath();
    }
}
