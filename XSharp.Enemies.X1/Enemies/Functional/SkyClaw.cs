using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>X1 USA87:C387. Native patrol/dive, owned capture and independent blast/fragments.</summary>
public sealed class SkyClaw : ContentEnemy, IX1SkyClawServices, ICaptureActionPolicy
{
    public static EnemyDefinition Data { get; } = new(typeof(SkyClaw), new(EnemyMotion.Dive, Health:2, Damage:2), nativeAnimation:true)
    { PlacementParameters=(source,origin)=>new { Origin=origin, EmergesFromBelow=(source&128)!=0,
        CaptureTravelDirection=(source&1)!=0 ? SkyClawCaptureDirection.Left : SkyClawCaptureDirection.Right } };
    public override EnemyDefinition Definition=>Data;
    public override bool UsesGenericController=>false;
    public bool EmergesFromBelow { get; set; }
    public SkyClawCaptureDirection CaptureTravelDirection { get; set; }=SkyClawCaptureDirection.Right;
    /// <summary>Native initialization admits at most two concurrent bodies. Zero removes this content limit.</summary>
    public int ConcurrentLimit { get; set; }=2;
    public X1SkyClawControl OriginalControl { get; }=new();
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
        EnemyDefinition.Precache(Data); Engine.PrecacheEntityAssets<SkyClawFragment>(); Engine.PrecacheEntityAssets<SkyClawBlast>();
    }
    protected override void OnCreate()
    {
        base.OnCreate(); SpawnFacedToPlayer=false; SetAnimationNames("Idle","Move","Attack","Original");
    }
    protected override void OnSpawn()
    {
        base.OnSpawn(); age=0; finishingDeath=false; Animating=false;
        CheckCollisionWithWorld=CheckCollisionWithSolidSprites=false;
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn(); initializedFrame=Engine.FrameCounter;
        if(ConcurrentLimit>0 && Engine.Entities.OfType<SkyClaw>().Count(e=>e!=this && e.Alive && !e.MarkedToRemove)>=ConcurrentLimit)
        { Kill(); return; }
        OriginalControl.Initialize(Origin,EmergesFromBelow,CaptureTravelDirection==SkyClawCaptureDirection.Right); Sync();
    }
    protected override void UpdateController()
    {
        age++;
        if(KillOnOffscreen && OriginalControl.OutsideCamera(Engine.Camera.Left.Floor(),Engine.Camera.Top.Floor(),Engine.Camera.Width.Floor(),Engine.Camera.Height.Floor()))
        { OriginalControl.Retire(this); Kill(); return; }
        if(Engine.FrameCounter!=initializedFrame)OriginalControl.Advance(this);
        if(OriginalControl.Alive)Sync();
    }
    private void Sync()
    {
        Origin=OriginalControl.Origin; Velocity=OriginalControl.Velocity; Direction=Direction.LEFT;
        Visible=OriginalControl.VisibleInCamera(Engine.Camera.Left.Floor(),Engine.Camera.Top.Floor(),Engine.Camera.Width.Floor(),Engine.Camera.Height.Floor());
        ContactDamage=OriginalControl.DeathPending ? 0 : OriginalControl.ContactDamage;
        PaletteName=OriginalControl.Flash ? "flashingPalette" : Definition.Key;
        SetCurrentAnimationByName("Original",OriginalControl.Animation.Frame); Animating=false; UpdatePartition();
    }
    protected override Box GetHitbox()=>OriginalControl.Hitbox;
    protected override void OnContactDamage(Player player)
    {
        if(OriginalControl.ContactBox.RoundOriginToFloor().IsOverlaping(player.Hitbox.RoundOriginToFloor()))base.OnContactDamage(player);
    }
    protected override bool OnTakeDamage(Sprite attacker,ref FixedSingle damage)=>!OriginalControl.DeathPending && base.OnTakeDamage(attacker,ref damage);
    protected override FixedSingle GetWeaponDamage(Sprite attacker,FixedSingle damage)
        =>damage>0 && attacker is INativeWeaponAttack { UsesOriginalWeaponDamage:true,WeaponGame:OriginalGame.X1,NativeWeaponIndex:<30 } hit
            ? X1SkyClawData.Read(0x86EFD7+hit.NativeWeaponIndex,true) : base.GetWeaponDamage(attacker,damage);
    protected override void OnDamaged(Sprite attacker,FixedSingle damage)
    { base.OnDamaged(attacker,damage); if(Health==0){OriginalControl.WeaponDeath();ContactDamage=0;} }
    protected override bool OnBreak()
    { if(finishingDeath)return base.OnBreak(); OriginalControl.WeaponDeath();ContactDamage=0; return false; }
    protected override void OnExplode() { if(OriginalControl.OrdinaryExplosion)base.OnExplode(); }
    protected override void DropItems() { }
    protected override void OnBroke()
    {
        base.OnBroke();
        // Source allocates both halves before the six random chip choices. Child
        // initialization draws its two velocity values later, in small-pool order.
        for(int i=1;i>=0;i--)if(!EmitFragment(SkyClawFragmentKind.ClawHalf,i!=0))return;
        for(int i=0;i<6;i++)if(!EmitFragment(null,false))return;
    }
    private bool EmitFragment(SkyClawFragmentKind? kind,bool right)
    {
        if(Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is not {} slot)return false;
        kind ??= (Engine.RNG.NextValue()&1)==0 ? SkyClawFragmentKind.AmberChip : SkyClawFragmentKind.GrayChip;
        SkyClawFragment fragment=Engine.Entities.Create<SkyClawFragment>(new { Origin=Origin.RoundToFloor(),Kind=kind.Value,
            NativeSlot=slot,Facing=right ? Direction.RIGHT : Direction.LEFT }); fragment.Spawn(); return true;
    }
    protected override void OnDeath() { OriginalControl.Retire(this); base.OnDeath(); }
    public override FixedSingle GetGravity()=>0;
    protected override void DoPhysics() { }
    Vector IX1SkyClawServices.PlayerOrigin=>Engine.Player?.Origin??Origin;
    Box IX1SkyClawServices.PlayerHitbox=>Engine.Player?.Hitbox??Box.EMPTY_BOX;
    bool IX1SkyClawServices.CanCapturePlayer=>Engine.Player is {} p && p.CanBeCapturedBy(this) && !p.Invincible && !p.TakingDamage;
    bool IX1SkyClawServices.OwnsPlayer=>Engine.Player?.CaptureOwner==this;
    bool IX1SkyClawServices.PlayerAlive=>Engine.Player is { Alive:true,Dying:false } p && p.Health>0;
    bool IX1SkyClawServices.PlayerFacesRight=>Engine.Player?.Direction==Direction.RIGHT;
    bool IX1SkyClawServices.NewPlayerInput=>Engine.Player is {} p && (p.Keys&~p.LastKeys)!=Keys.NONE;
    bool IX1SkyClawServices.PlayerSideBlocked=>Engine.Player?.WorldCollider is {} c && (c.BlockedLeft || c.BlockedRight);
    private bool suspended;
    bool ICaptureActionPolicy.Suspended => suspended;
    bool ICaptureActionPolicy.AllowsPlayerActions => true;
    bool IX1SkyClawServices.CapturePlayer()
    {
        if (Engine.Player is not { } player || !player.TryCapture(this)) return false;
        // $87:C62E accepts the grab after X's dispatch. The first
        // placement at $87:C6B1 removes support on his next visit.
        suspended = false;
        return true;
    }
    void IX1SkyClawServices.PlaceCapturedPlayer(Vector origin,int frame)
    {
        if(Engine.Player is not {} p || p.CaptureOwner!=this)return;
        suspended = p.SetCapturedPose(this, origin, hidden: false, allowWeapons: true);
    }
    void IX1SkyClawServices.ReleasePlayer()
    {
        if(Engine.Player is not {} p || p.CaptureOwner!=this)return;
        p.ReleaseCapture(this,Vector.NULL_VECTOR);
        if(p.Alive && !p.Dying)p.State=PlayerState.FALL;
    }
    void IX1SkyClawServices.SpawnBlast()
    {
        if(Engine.Entities.Count>=Consts.MAX_ENTITIES)return;
        SkyClawBlast blast=Engine.Entities.Create<SkyClawBlast>(new { Origin=Origin.RoundToFloor() }); blast.Spawn();
    }
    void IX1SkyClawServices.Destroy(bool ordinaryExplosion) { finishingDeath=true; Break(); }
}
