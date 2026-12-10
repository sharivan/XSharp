using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.Flammingle;

public class FlammingleShot : Enemy
{
    private EntityReference<Flammingle> shooter;
    public Flammingle Shooter { get=>shooter;set=>shooter=value; }
    public SnesObjectSlot NativeSlot { get; set; }
    public X1FlammingleShotControl OriginalControl { get; }=new();
    private long initializedFrame;
    private ushort parentX;
    private bool fatalPending,finishingDestruction,exploded;
    public override bool InitializeInCurrentUpdate=>true;
    protected override bool AutomaticallyRetireOffscreen=>false;
    protected override bool UseX1StandardBusterDamage=>true;
    [Precache]
    new internal static void Precache()=>Engine.CallPrecacheAction<Flammingle>();
    protected override void OnCreate()
    {
        base.OnCreate();SpawnFacedToPlayer=false;DefaultDirection=Direction.LEFT;
        PaletteName="flamminglePalette";SpriteSheetName="Flammingle";
        SetAnimationNames("Shot");InitialAnimationName="Shot";
    }
    public override FixedSingle GetGravity()=>0;
    protected override void DoPhysics() { }
    protected override Box GetHitbox()=>Flammingle.SHOT_HITBOX;
    protected override void OnSpawn()
    {
        base.OnSpawn();CheckCollisionWithWorld=CheckCollisionWithSolidSprites=CheckTouchingEntities=false;
        Health=4;ContactDamage=0;HitResponse=HitResponse.ACCEPT;Invincible=false;Animating=false;
        fatalPending=finishingDestruction=exploded=false;
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();if(NativeSlot.Address!=0)Origin=NativeSlot.ApplyFractions(Origin);
        initializedFrame=Engine.FrameCounter;parentX=(ushort)(Shooter?.Origin.X.Floor()??Origin.X.Floor());
        OriginalControl.Initialize(Origin,Direction==Direction.RIGHT);
        OriginalControl.UpdateViewport(Engine.Camera.Left.Floor(),Engine.Camera.Top.Floor(),Engine.Camera.Width.Floor(),Engine.Camera.Height.Floor());Sync();
    }
    protected override void OnThink()
    {
        base.OnThink();if(Engine.Paused)return;
        if(Shooter is {} owner)parentX=(ushort)owner.Origin.X.Floor();
        if(Engine.FrameCounter!=initializedFrame)
            OriginalControl.Advance(Engine.Player?.Origin??Origin,parentX,Engine.Camera.Left.Floor(),Engine.Camera.Top.Floor(),Engine.Camera.Width.Floor(),Engine.Camera.Height.Floor(),KillOnOffscreen);
        Sync();
        if(!OriginalControl.Alive)
        {
            if(fatalPending) { finishingDestruction=true;Break(); }else Kill();
            return;
        }
        if(OriginalControl.ContactEnabled && Engine.Player is {Alive:true} player && IntersectsHitboxes(player))OnContactDamage(player);
    }
    private void Sync()
    {
        Origin=OriginalControl.Origin;Velocity=OriginalControl.Velocity;Visible=OriginalControl.Visible;
        ContactDamage=OriginalControl.ContactEnabled?Flammingle.SHOT_DAMAGE:0;
        SetCurrentAnimationByName("Shot",OriginalControl.Animation.Frame);Animating=false;
    }
    protected override void OnHurt(Sprite victim,FixedSingle damage)
    {
        base.OnHurt(victim,damage);
        if(victim is Player && damage>0 && OriginalControl.Phase==2)
        {
            Shooter?.OriginalControl.NotifyProjectileOutcome();OriginalControl.Retire();ContactDamage=0;
        }
    }
    protected override void OnDamaged(Sprite attacker,FixedSingle damage)
    {
        base.OnDamaged(attacker,damage);
        if(Health==0 && OriginalControl.Phase==2)
        {
            fatalPending=true;OnExplode();Shooter?.OriginalControl.NotifyProjectileOutcome();
            OriginalControl.Retire();ContactDamage=0;
        }
    }
    protected override bool OnBreak()=>(!fatalPending || finishingDestruction) && base.OnBreak();
    protected override void DropItems() { }
    protected override void OnExplode()
    {
        if(exploded)return;exploded=true;base.OnExplode();
    }
    protected override FixedSingle GetWeaponDamage(Sprite attacker,FixedSingle damage)
    {
        if(damage>0 && attacker is INativeWeaponAttack {UsesOriginalWeaponDamage:true,WeaponGame:Content.OriginalGame.X1,NativeWeaponIndex:<30} attack)
            return Players.X1EnemyDamageData.Standard[attack.NativeWeaponIndex];
        return base.GetWeaponDamage(attacker,damage);
    }
    protected override void OnDeath()
    {
        if(NativeSlot.Address!=0)SnesObjectPoolController.GetOrCreate(Engine,0x1428,64,8).Pool.Release(Index,Origin);
        NativeSlot=default;base.OnDeath();
    }
}
