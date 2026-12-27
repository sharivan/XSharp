using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>Native enemy4A: own group25 blast with three-point contact only on flagged frames.</summary>
public sealed partial class SkyClawBlast : ContentEnemy
{
    public static EnemyDefinition Data { get; }=new(typeof(SkyClawBlast),new(EnemyMotion.Stationary,Health:3,Damage:3),nativeAnimation:true);
    public override EnemyDefinition Definition=>Data;
    public override bool UsesGenericController=>false;
    public X1SkyClawBlastControl OriginalControl { get; private set; }=new();
    public override bool InitializeInCurrentUpdate=>true;
    protected override bool AutomaticallyRetireOffscreen=>false;
    private long initializedFrame;
    [Precache]
    internal static void Precache()=>EnemyDefinition.Precache(Data);
    protected override void OnCreate() { base.OnCreate();SpawnFacedToPlayer=false;SetAnimationNames("Idle","Move","Attack","Original"); }
    protected override void OnSpawn()
    {
        base.OnSpawn();CheckCollisionWithWorld=CheckCollisionWithSolidSprites=false;
        HitResponse=XSharp.Engine.Entities.Enemies.HitResponse.IGNORE;Invincible=true;Animating=false;ContactDamage=0;
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        initializedFrame = Engine.FrameCounter;
        if (importedVisibility is bool submitted)
        {
            importedVisibility = null;
            Sync();
            Visible = submitted;
            return;
        }
        OriginalControl.Initialize();
        if (InsideRetirementWindow()) PlayNativeSound(0x23, "Sky Claw deferred blast");
        Sync();
        // $87:C746 returns before $82:80B4 on the initialization visit.
        if (CameraEventSlotAddress != 0) Visible = false;
    }
    protected override bool OnPreThink()
    {
        // $87:C747 checks contact before advancing the script. Entity.DoFrame
        // dispatches both new and sustained overlaps before UpdateController.
        bool submitted = CameraEventSlotAddress == 0 || Visible;
        ContactDamage = submitted && Engine.FrameCounter != initializedFrame && OriginalControl.Damaging ? 3 : 0;
        return base.OnPreThink();
    }
    protected override void OnStartTouch(Entity entity)
    {
        if(ContactDamage>0 && entity is Player player)OnContactDamage(player);
        base.OnStartTouch(entity);
    }
    protected override void UpdateController()
    {
        if(Engine.FrameCounter!=initializedFrame)OriginalControl.Advance();
        Sync();if(!OriginalControl.Alive)Kill();
    }
    private void Sync()
    {
        int dx=Origin.X.Floor()-Engine.Camera.Left.Floor(),dy=Origin.Y.Floor()-Engine.Camera.Top.Floor();
        Visible=OriginalControl.Alive && (ushort)(dx+32)<Engine.Camera.Width.Floor()+64 && (ushort)(dy+16)<Engine.Camera.Height.Floor()+32;
        SetCurrentAnimationByName("Original",OriginalControl.Animation.Frame);Animating=false;
    }
    private bool InsideRetirementWindow()=> (ushort)(Origin.X.Floor()-Engine.Camera.Left.Floor()+64)<Engine.Camera.Width.Floor()+128 &&
        (ushort)(Origin.Y.Floor()-Engine.Camera.Top.Floor()+64)<Engine.Camera.Height.Floor()+128;
    protected override Box GetHitbox()=>new(-20,-20,40,40);
    public override FixedSingle GetGravity()=>0;
    protected override void DoPhysics() { }
    protected override void OnExplode() { }
    protected override void DropItems() { }
}
