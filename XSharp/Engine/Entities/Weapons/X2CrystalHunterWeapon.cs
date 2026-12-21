using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
namespace XSharp.Engine.Entities.Weapons;

[NativeSoundGame(OriginalGame.X2)]
public sealed class X2CrystalHunterWeapon : Weapon,INativeWeaponAttack,IX2CrystalHunterTerrain,IPlayerUpdateObserver
{
    [Graphics.Precache] internal new static void Precache()=>Engine.PrecacheCrystalHunterArt();
    private X2CrystalHunterControl control=new();
    private EntityReference<Enemy> captured;
    private long initializedFrame;
    private FixedSingle playerStartX,requestedPlayerSpeed;
    public Player PlayerOwner {get=>(Player)Shooter;set=>Shooter=value;}
    [field: XSharp.Serialization.NotSerializable]
    internal bool StartingDash { get; set; }
    public bool Upward {get;set;}
    public bool LimitedCrystalLifetime {get;set;}
    public Direction InitialDirection {get;set;}
    public OriginalGame WeaponGame=>OriginalGame.X2;
    public byte NativeWeaponIndex=>7;
    public override WeaponAttackIdentity AttackIdentity=>new("crystal_hunter");
    public X2CrystalHunterControl.State OriginalState=>control.Snapshot;
    internal Enemy CapturedEnemy=>captured?.Target;
    public bool CountsAsOutgoing=>captured is null||control.Phase==CrystalHunterPhase.Capture;
    public override bool InitializeInCurrentUpdate=>true;
    protected override FixedSingle GetBaseDamage()=>1;
    protected override void OnCreate(){base.OnCreate();SpriteSheetName=BaseEngine.CrystalHunterSheet;SetAnimationNames("Original");}
    protected override void OnSpawn()
    {
        base.OnSpawn();initializedFrame=Engine.FrameCounter;DefaultDirection=Direction.LEFT;Direction=InitialDirection;Layer=PlayerOwner.Layer;
        KillOnOffscreen=false;CheckCollisionWithWorld=true;CheckCollisionWithSolidSprites=false;AutoAdjustOnTheFloor=false;
        Origin = PlayerOwner.X2DashGunOrigin(Origin, Direction, StartingDash);
        ReflectionSoundGame=OriginalGame.X2;captured=null;control.Begin(Origin,Direction==Direction.RIGHT,Upward);Sync();
    }
    protected override void OnPostSpawn(){base.OnPostSpawn();Sync();}
    public void BeforePlayerUpdate(Player player){if(player==PlayerOwner)playerStartX=player.Origin.X;}
    public void AfterPlayerMotion(Player player)
    {
        if(player==PlayerOwner)requestedPlayerSpeed=player.RequestedPhysicsOrigin.X-playerStartX;
    }
    protected override void OnThink()
    {
        base.OnThink();
        if(PlayerOwner==null||!PlayerOwner.Alive||PlayerOwner.Dying){Kill();return;}
        if(Engine.FrameCounter!=initializedFrame)
        {
            var speed=Engine.UpdatePlayerPhysicsBeforeActors?requestedPlayerSpeed:PlayerOwner.Velocity.X;
            // The host resolves a solid contact before the weapon dispatcher.
            // Retain the requested motion/sweep so that collision cannot erase
            // the native >=3 impact-speed check at the crystal's face.
            var playerBox=PlayerOwner.Hitbox;
            if(Engine.UpdatePlayerPhysicsBeforeActors)playerBox+=PlayerOwner.RequestedPhysicsOrigin-PlayerOwner.Origin;
            bool dash=PlayerOwner.Alive&&!PlayerOwner.Teleporting&&!PlayerOwner.CrossingBossDoor&&
                speed.Abs>=3&&X2BusterControl.Intersects(new Box((0,6),(-16,-15),(16,15))+Origin,playerBox);
            control.Step(this,Engine.Camera.Left.Floor(),Engine.Camera.Top.Floor(),dash);
            if(!control.ExplosionRequested&&control.SoundRequested is {} cue)Engine.PlayNativeSound(OriginalGame.X2,cue,"Crystal Hunter crystallization",GetType().FullName);
            if(control.ExplosionRequested)
            {
                Engine.EmitCrystalHunterShatter(this);
                captured?.Target?.Kill();captured=null;
            }
            if(!control.Alive){Kill();return;}
        }
        Sync();
    }
    private void Sync()
    {
        Origin=control.Origin;Velocity=control.Velocity;Damage=control.CanDamage?BaseDamage:0;Visible=control.Visible;
        CollisionData=control.Solid?CollisionData.SOLID:CollisionData.NONE;
        if(captured?.Target is {} body)body.Origin=Origin;
        PaletteName=BaseEngine.CrystalHunterSheet;SetCurrentAnimationByName("Original",control.Image);Animating=false;
    }
    public override bool CanHit(Enemy enemy)=>!enemy.IsCrystallized&&control.CanDamage&&X2BusterControl.Intersects(Hitbox,enemy.Hitbox);
    protected override void OnStartTouch(Entity entity){if(entity is Enemy enemy&&CanHit(enemy))Hit(enemy);}
    protected override void OnTouching(Entity entity){if(entity is Enemy enemy&&CanHit(enemy))Hit(enemy);}
    protected override void OnHit(Enemy enemy,FixedSingle damage)
    {
        if(!control.CanDamage)return;
        if(enemy.Invincible){Reflect();return;}
        if(enemy.CanBeCrystallized&&enemy.Health>damage)
        {
            base.OnHit(enemy,damage); // $08:DB0D queues the accepted-hit cue before capture/formation.
            captured=Engine.Entities.GetReferenceTo(enemy);enemy.BindCrystal(this);
            control.Capture(enemy.Origin,LimitedCrystalLifetime);Damage=0;
        }
        else {base.OnHit(enemy,damage);control.Retire();Damage=0;}
    }
    public override void Reflect(){control.Reflect();Damage=0;PlayReflectionSound();}
    protected override Box GetHitbox()=>control.Hitbox;
    protected override Box GetCollisionBox()=>control.Hitbox;
    protected override void DoPhysics() { }
    X2CrystalContact IX2CrystalHunterTerrain.Probe(Vector requested)
    {
        var collider=WorldCollider;
        Origin+=Move(collider,requested-Origin,true,false);
        return new(Origin,(byte)((collider.Landed?4:0)|(collider.BlockedLeft?2:0)|(collider.BlockedRight?1:0)));
    }
    protected override void OnDeath(){captured?.Target?.Kill();captured=null;control.Retire();base.OnDeath();}
}
