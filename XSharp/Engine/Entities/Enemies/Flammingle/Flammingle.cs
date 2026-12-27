using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.Flammingle;

public enum FlammingleState
{
    IDLE = 0,
    ATTACKING = 1,
    TURNING = 2,
    REACTING = 3
}

public class Flammingle : Enemy, IFSMEntity<FlammingleState>
{
    #region StaticFields
    public static readonly Color[] PALETTE =
    [
        Color.Transparent, // 0
        Color.FromBgra(0xFFF0F0F0), // 1
        Color.FromBgra(0xFF989898), // 2
        Color.FromBgra(0xFF505050), // 3
        Color.FromBgra(0xFF9890F0), // 4
        Color.FromBgra(0xFF8078D8), // 5           
        Color.FromBgra(0xFF6058B0), // 6
        Color.FromBgra(0xFF4038A0), // 7
        Color.FromBgra(0xFFF8C0F0), // 8
        Color.FromBgra(0xFFD880B8), // 9
        Color.FromBgra(0xFFB85088), // A
        Color.FromBgra(0xFFF0D888), // B
        Color.FromBgra(0xFFC09860), // C
        Color.FromBgra(0xFF986830), // D
        Color.FromBgra(0xFF68E8A8), // E
        Color.FromBgra(0xFF282828)  // F
    ];

    public const int HEALTH = 8;
    public static readonly FixedSingle CONTACT_DAMAGE = 3;
    public static readonly Box HITBOX = ((1,14),(-5,-22),(5,22));
    public static readonly Box IDLE_HITBOX = ((0,0),(-6,-36),(6,36));
    public static readonly FixedSingle ATTACK_DISTANCE_X = 104;
    public const int ATTACKING_FRAMES = 80, FRAME_TO_SHOOT = 38; // Legacy API; native script owns timing.
    public static readonly FixedSingle SHOT_OFFSET_X = 16, SHOT_OFFSET_Y = 16, SHOT_SPEED = 2;
    public static readonly Box SHOT_HITBOX = ((0,0),(-8,-8),(8,8));
    public const int SHOT_DAMAGE = 2;
    #endregion

    [Precache]
    new internal static void Precache()
    {
        var palette=Engine.PrecachePalette("flamminglePalette",PALETTE);
        var sheet=Engine.CreateSpriteSheet("Flammingle",true,true);
        sheet.CurrentTexture=Engine.CreateImageTextureFromEmbeddedResource("Sprites.Enemies.X1.Flammingle.png");
        sheet.CurrentPalette=palette;
        foreach(string name in new[]{"Idle","Attacking","Turning","Reaction","Shot"})
        {
            var sequence=sheet.AddFrameSquence(name);sequence.Hitbox=name=="Shot"?SHOT_HITBOX:IDLE_HITBOX;
            foreach(var frame in X1FlammingleArtData.Frames)
                sequence.AddFrame(frame.OriginX,frame.OriginY,frame.Left,frame.Top,frame.Width,frame.Height);
        }
        Engine.PrecacheEntityAssets<FlammingleShot>();Engine.PrecacheEntityAssets<SnesObjectPoolController>();
        sheet.ReleaseCurrentTexture();
    }
    private long initializedFrame;
    private bool deferFatalBreak,finishingDestruction;
    public X1FlammingleControl OriginalControl { get; private set; }=new();

    internal void RestoreIdleBody(X1FlammingleControl control, int health)
    {
        OriginalControl = control;
        Health = health;
        Sync();
        LastOrigin = Origin;
    }
    public FlammingleState State
    {
        get=>GetState<FlammingleState>();
        set
        {
            if(value==FlammingleState.ATTACKING)OriginalControl.StartAttack();
            else if(value==FlammingleState.TURNING)OriginalControl.StartTurning();
            SetState(value);
        }
    }
    // Native X1 bodies remain allocated while hidden. The flame has its own culling.
    protected override bool AutomaticallyRetireOffscreen => !UseX1CameraEventSlot;
    public override bool OwnsWeaponCollisionPass => SpawnOnCameraColumn && Engine.UpdatePlayerPhysicsBeforeActors;
    protected override bool UseX1StandardBusterDamage=>true;
    protected override void OnCreate()
    {
        base.OnCreate();DefaultDirection=Direction.LEFT;SpawnFacedToPlayer=false;
        PaletteName="flamminglePalette";SpriteSheetName="Flammingle";
        SetAnimationNames("Idle","Attacking","Turning","Reaction");SetupStateArray<FlammingleState>();
        RegisterState(FlammingleState.IDLE,OnOriginalThink,"Idle");
        RegisterState(FlammingleState.ATTACKING,OnOriginalThink,"Attacking");
        RegisterState(FlammingleState.TURNING,OnOriginalThink,"Turning");
        RegisterState(FlammingleState.REACTING,OnOriginalThink,"Reaction");
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();Health=HEALTH;ContactDamage=CONTACT_DAMAGE;
        CheckCollisionWithWorld=CheckCollisionWithSolidSprites=false;Animating=false;
        deferFatalBreak=finishingDestruction=false;SetState(FlammingleState.IDLE);
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();initializedFrame=Engine.FrameCounter;OriginalControl.Initialize(Origin);
        OriginalControl.UpdateViewport(Engine.Camera.Left.Floor(),Engine.Camera.Top.Floor(),Engine.Camera.Width.Floor(),Engine.Camera.Height.Floor());Sync();
    }
    private void OnOriginalThink(EntityState state,long frameCounter)
    {
        if(Engine.FrameCounter!=initializedFrame)
            OriginalControl.Advance(Engine.Player?.Hitbox.RoundOriginToFloor()??Box.EMPTY_BOX,Emit);
        OriginalControl.UpdateViewport(Engine.Camera.Left.Floor(),Engine.Camera.Top.Floor(),Engine.Camera.Width.Floor(),Engine.Camera.Height.Floor());Sync();
        if (OwnsWeaponCollisionPass && OriginalControl.Alive && !OriginalControl.Destruction)
            CheckOriginalWeapons();
        if(!OriginalControl.Alive)
        {
            if(OriginalControl.Destruction) { finishingDestruction=true;Break(); }
            return;
        }
    }
    private void Sync()
    {
        Origin=OriginalControl.Origin;Velocity=Vector.NULL_VECTOR;Direction=OriginalControl.Right?Direction.RIGHT:Direction.LEFT;
        var state=OriginalControl.Phase switch {2=>FlammingleState.ATTACKING,4=>FlammingleState.TURNING,6=>FlammingleState.REACTING,_=>FlammingleState.IDLE};
        SetState(state);SetCurrentAnimationByName(state switch {FlammingleState.ATTACKING=>"Attacking",FlammingleState.TURNING=>"Turning",FlammingleState.REACTING=>"Reaction",_=>"Idle"},OriginalControl.Animation.Frame);
        Animating=false;Visible=OriginalControl.Visible;ContactDamage=Visible && Health>0?CONTACT_DAMAGE:0;UpdatePartition();
    }
    private void Emit(X1FlammingleEmission emission)
    {
        if(Engine.Entities.Count>=Consts.MAX_ENTITIES)return;
        var pool=Engine.UseOriginalObjectSlots?SnesObjectPoolController.GetOrCreate(Engine,0x1428,64,8).Pool:null;
        if(pool is {HasFree:false})return;
        FlammingleShot shot=Engine.Entities.Create<FlammingleShot>(new{Shooter=this,Origin=emission.Origin,Direction=emission.Right?Direction.RIGHT:Direction.LEFT,Layer});
        if(pool!=null)
        {
            if(!pool.TryAllocate(shot.Index,out var slot))throw new System.InvalidOperationException("Flammingle projectile allocation changed.");
            shot.NativeSlot=slot;
        }
        shot.Spawn();
    }
    public override int HitboxPartCount=>Alive?2:1;
    public override Box GetHitboxPart(int index)
    {
        if(!Alive)return base.GetHitboxPart(index);
        // $81:C09A/C0B9 (Rev 1) tests the animated head before the base.
        // This order controls the retained contact when both regions overlap.
        Box box=index switch {0=>OriginalControl.LocalHeadBox,1=>OriginalControl.LocalBaseBox,_=>throw new System.ArgumentOutOfRangeException(nameof(index))};
        box+=Origin;if(Direction!=DefaultDirection)box=box.Mirror(Origin);
        if(UpsideDown)box=box.Flip(Origin);
        if(Rotation!=NinetyRotation.ANGLE_0)box=box.Rotate(Origin,Rotation);
        return box;
    }
    protected override Box GetHitbox()=>OriginalControl.LocalHitbox;
    public override FixedSingle GetGravity()=>0;
    protected override void DoPhysics() { }
    protected override bool OnTakeDamage(Sprite attacker,ref FixedSingle damage)
    {
        // Native weapon implementations with their own broad-box pass still
        // reject the empty space between the moving head and fixed base.
        if(Alive && attacker is Weapons.Weapon && !IntersectsHitboxes(attacker))return false;
        return base.OnTakeDamage(attacker,ref damage);
    }
    protected override FixedSingle GetWeaponDamage(Sprite attacker,FixedSingle damage)
    {
        if(damage>0 && attacker is INativeWeaponAttack {UsesOriginalWeaponDamage:true,WeaponGame:Content.OriginalGame.X1,NativeWeaponIndex:<30} attack)
            return Players.X1EnemyDamageData.Standard[attack.NativeWeaponIndex];
        return base.GetWeaponDamage(attacker,damage);
    }
    protected override void OnDamaged(Sprite attacker,FixedSingle damage)
    {
        base.OnDamaged(attacker,damage);
        if(Health==0 && OriginalControl.Alive) { OriginalControl.BeginDestruction();deferFatalBreak=true;ContactDamage=0; }
    }
    protected override bool OnBreak()=>(!deferFatalBreak || finishingDestruction) && base.OnBreak();
    protected override void DropItems() { } // The native body calls the drop helper before its explosion.
    protected override void OnExplode()
    {
        // $81:C1A6 selects row zero before either death-effect offset is drawn.
        Engine.DropOriginalX1Item(Origin, 0);
        base.OnExplode();
        var locations=OriginalControl.DeathEffects(()=>Engine.RNG.NextAccumulatorValue());
        foreach(var p in new[]{locations.Above,locations.Below})
            if(Engine.Entities.Count<Consts.MAX_ENTITIES)
                Engine.CreateExplosionEffect(p,Effects.ExplosionEffectSound.NONE,Content.OriginalGame.X1);
    }
}
