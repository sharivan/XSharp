using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
namespace XSharp.Engine.Entities.Weapons;

/// <summary>Presentation on an attached enemy's mode 06 visit.</summary>
public interface IX2CrystalHunterCaptive
{
    void RefreshCrystalPose();
}

[NativeSoundGame(OriginalGame.X2)]
public sealed class X2CrystalHunterWeapon : X2SpecialWeapon,INativeWeaponAttack,IX2CrystalHunterTerrain,IPlayerUpdateObserver,IPlayerSolidContactSource
{
    [Graphics.Precache] internal new static void Precache()=>Engine.PrecacheCrystalHunterArt();
    private X2CrystalHunterControl control=new();
    private EntityReference<Enemy> captured;
    private long initializedFrame;
    private Direction contact;
    [XSharp.Serialization.NamedSnapshotOnly] private Direction wall;
    [XSharp.Serialization.NamedSnapshotOnly] private Vector? pendingImpact;
    private FixedSingle playerStartX,requestedPlayerSpeed;
    public bool Upward {get;set;}
    public bool LimitedCrystalLifetime {get;set;}
    public Direction InitialDirection {get;set;}
    public OriginalGame WeaponGame=>OriginalGame.X2;
    public byte NativeWeaponIndex=>7;
    // $08:B87E clears +$12 when reserving the weapon. $01:8D1C
    // keeps that list through flight, attachment and the settled block.
    protected override int? ObjectSubmissionIndex => SnesObjectPoolController.X2WeaponSubmissionIndex(this);
    protected override byte? OriginalObjectQueue => ObjectSubmissionIndex.HasValue
        ? (byte)0 : base.OriginalObjectQueue;
    public override WeaponAttackIdentity AttackIdentity=>new("crystal_hunter");
    public X2CrystalHunterControl.State OriginalState=>control.Snapshot;
    internal Enemy CapturedEnemy=>captured?.Target;
    internal bool CaptureStarted => control.CaptureStarted;
    internal bool ImpactPending => pendingImpact.HasValue;
    internal bool ReceiverExcluded => !control.CanDamage;
    internal byte OriginalAnimationFlags => control.AnimationFlags;
    public bool CountsAsOutgoing=>captured is null||control.Phase==CrystalHunterPhase.Capture;
    public override bool InitializeInCurrentUpdate=>true;
    protected override FixedSingle GetBaseDamage()=>1;
    protected override void OnCreate(){base.OnCreate();SpriteSheetName=BaseEngine.CrystalHunterSheet;SetAnimationNames("Original");}
    protected override void OnSpawn()
    {
        base.OnSpawn();initializedFrame=Engine.FrameCounter;DefaultDirection=Direction.LEFT;Direction=InitialDirection;Layer=PlayerOwner.Layer;
        KillOnOffscreen=false;CheckCollisionWithWorld=true;CheckCollisionWithSolidSprites=false;AutoAdjustOnTheFloor=false;
        Origin = LaunchOrigin(Direction);
        pendingImpact = null;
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
        contact = wall = Direction.NONE;
        bool wasSolid = control.Solid;
        var previousPhase = control.Phase;
        if(PlayerOwner==null||!PlayerOwner.Alive||PlayerOwner.Dying){Kill();return;}
        if(Engine.FrameCounter!=initializedFrame)
        {
            // $01:8DAE calls $08:E167 on the next weapon pass. A full effect
            // pool still retires the shot. The target can already have moved.
            if (pendingImpact is { } point)
            {
                pendingImpact = null;
                control.Retire();
                Damage = 0;
                foreach (var actor in Engine.Entities)
                {
                    if (actor is IX2WeaponImpactEmitter emitter && actor.Alive && !actor.MarkedToRemove &&
                        ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(actor)))
                    {
                        emitter.SpawnImpact(WeaponSlot.Address, point);
                        break;
                    }
                }
                Kill();
                return;
            }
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
        // $01:8FA0 copies integer coordinates during free vertical motion.
        // Floor correction while forming does not reposition the captive.
        if (previousPhase is CrystalHunterPhase.Falling or CrystalHunterPhase.Bounce &&
            control.Phase == previousPhase && captured?.Target is { } body)
            body.Origin = Origin.RoundToFloor() + (body.Origin - body.Origin.RoundToFloor());
        if (control.CaptureStarted && captured?.Target is IX2CrystalHunterCaptive captive)
            captive.RefreshCrystalPose();
        if (wasSolid && control.Solid && UsesCrystalContact(PlayerOwner))
        {
            var player = PlayerOwner;
            var hit = X2CrystalHunterCollision.PlayerContact(player.Origin.X.Floor() - Origin.X.Floor(),
                player.Origin.Y.Floor() - Origin.Y.Floor(), player.Dashing, out wall);
            contact = hit.Side;
            if (hit.X != 0 || hit.Y != 0)
                player.ApplyX2CrystalContact(new Vector(hit.X, hit.Y));
        }
    }

    private bool UsesCrystalContact(Player player) => player == PlayerOwner &&
        player is { Alive: true, MarkedToRemove: false, CheckCollisionWithSolidSprites: true, NoClip: false,
            Dying: false, IsCaptured: false, PlayerSpawning: false, MountedVehicle: null, Physics: MegaManX2PhysicsProfile };

    public PlayerSolidContact GetPlayerSolidContact(Player player) =>
        control.Solid && UsesCrystalContact(player) ? new(contact, wall) : default;

    public void AddResolvedSolids(Player player, EntitySet<Sprite> solids)
    {
        if (control.Solid && UsesCrystalContact(player))
            solids.Add(this);
    }

    private void Sync()
    {
        Origin=control.Origin;Velocity=control.Velocity;Damage=control.CanDamage?BaseDamage:0;Visible=control.Visible;
        CollisionData=control.Solid?CollisionData.SOLID:CollisionData.NONE;
        PaletteName=BaseEngine.CrystalHunterSheet;SetCurrentAnimationByName("Original",control.Image);Animating=false;
    }
    public override bool CanHit(Enemy enemy)=>!enemy.IsCrystallized&&control.CanDamage&&X2BusterControl.Intersects(Hitbox,enemy.Hitbox);
    protected override void OnStartTouch(Entity entity){if(entity is Enemy enemy&&CanHit(enemy))Hit(enemy);}
    protected override void OnTouching(Entity entity){if(entity is Enemy enemy&&CanHit(enemy))Hit(enemy);}
    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        if (!control.CanDamage) return;
        if (enemy.Invincible)
        {
            Reflect();
            return;
        }

        base.OnHit(enemy, damage);
        // $08:DAAF replaces the receiver, even if an earlier body was
        // defeated. $08:DB28 leaves the weapon available for another hit.
        pendingImpact = null;
        if (enemy.CanBeCrystallized && enemy.Health > damage)
        {
            captured = Engine.Entities.GetReferenceTo(enemy);
            enemy.BindCrystal(this);
            control.Capture(enemy.Origin, LimitedCrystalLifetime);
        }
        else if (damage > 0 && enemy.Health <= damage)
        {
            pendingImpact = X2BusterControl.ContactPoint(enemy.Hitbox, Hitbox, Origin);
            control.ScheduleImpact();
            return;
        }
        else
            control.Retire();
        Damage = 0;
    }

    public override void Reflect()
    {
        pendingImpact = null;
        control.Reflect();
        Damage = 0;
        PlayReflectionSound();
    }

    protected override Box GetHitbox()=>control.Hitbox;
    protected override Box GetCollisionBox()=>control.Hitbox;
    protected override void DoPhysics() { }
    X2CrystalContact IX2CrystalHunterTerrain.Probe(Vector requested)
    {
        return X2CrystalHunterCollision.Terrain(requested, control.Velocity.Y < 0, MaterialAt);
    }

    private CollisionData MaterialAt(int x, int y)
    {
        var layout = Engine.World.ForegroundLayout;
        var point = new Vector(x, y) + Consts.WORLD_OFFSET;
        if (point.X < 0 || point.Y < 0 || point.X >= layout.Width || point.Y >= layout.Height)
            return CollisionData.NONE;
        return layout.GetMapFrom(point)?.CollisionData ?? CollisionData.NONE;
    }
    protected override void OnDeath(){captured?.Target?.Kill();captured=null;control.Retire();base.OnDeath();}
}
