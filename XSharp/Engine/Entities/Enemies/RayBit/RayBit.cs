using XSharp.Gameplay.X1;
using System.Linq;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.RayBit;

public enum RayBitState
{
    IDLE = 0,
    JUMPING = 1,
    FALLING = 2,
    SHOOTING = 3
}

public class RayBit : Enemy, IFSMEntity<RayBitState>
{
    protected override bool UsesX1CommonResistance => true; // X1 USA87:D65F.
    #region StaticFields
    public static readonly Color[] RAYBIT_PALETTE =
    [
        Color.Transparent,
        Color.FromBgra(0xFF208050),
        Color.FromBgra(0xFF38A060),
        Color.FromBgra(0xFF70E070),
        Color.FromBgra(0xFF982840),
        Color.FromBgra(0xFFB83060),
        Color.FromBgra(0xFFE83858),
        Color.FromBgra(0xFF402010),
        Color.FromBgra(0xFFA86848),
        Color.FromBgra(0xFFE0A058),
        Color.FromBgra(0xFFF0D070),
        Color.FromBgra(0xFFF8F8F8),
        Color.FromBgra(0xFFB0C0E8),
        Color.FromBgra(0xFF8890E8),
        Color.FromBgra(0xFF7058C0),
        Color.FromBgra(0xFF402028)
    ];

    public static readonly FixedSingle HP = 4;
    public static readonly FixedSingle CONTACT_DAMAGE = 4;

    public static readonly Box HITBOX = ((0, -1), (-12, -11), (12, 11));
    public static readonly Box COLLISION_BOX = ((0, -1), (-12, -11), (12, 11));
    public static readonly FixedSingle COLLISION_BOX_LEGS_HEIGHT = 13;

    public static readonly FixedSingle JUMPING_SPEED_X = 384 / 256.0;
    public static readonly FixedSingle JUMPING_SPEED_Y = -960 / 256.0;

    public static readonly FixedSingle SHOT_OFFSET_ORIGIN_X = 11;
    public static readonly FixedSingle SHOT_OFFSET_ORIGIN_Y = -21;
    #endregion

    [Precache]
    new internal static void Precache()
    {
        var palette=Engine.PrecachePalette("rayBitPalette",RAYBIT_PALETTE);
        var sheet=Engine.CreateSpriteSheet("RayBit",true,true);
        sheet.CurrentTexture=Engine.CreateImageTextureFromEmbeddedResource("Sprites.Enemies.X1.RayBit.png");
        sheet.CurrentPalette=palette;
        foreach(string name in new[]{"Idle","PreJumping","Jumping","Falling","Shooting","Shot"})
        {
            var seq=sheet.AddFrameSquence(name);seq.Hitbox=name=="Shot"?RayBitShot.HITBOX:HITBOX;
            foreach(var frame in X1RayBitArtData.Frames)
                seq.AddFrame(frame.OriginX,frame.OriginY,frame.Left,frame.Top,frame.Width,frame.Height);
        }
        Engine.PrecacheEntityAssets<RayBitShot>();Engine.PrecacheEntityAssets<SnesObjectPoolController>();
        sheet.ReleaseCurrentTexture();
    }
    private long initializedFrame;
    public X1RayBitControl OriginalControl { get; } = new();
    public RayBitState State
    {
        get=>GetState<RayBitState>();
        set { if(value==RayBitState.SHOOTING)OriginalControl.StartShooting();SetState(value); }
    }
    protected override bool AutomaticallyRetireOffscreen=>false;
    protected override void OnCreate()
    {
        base.OnCreate();DefaultDirection=Direction.LEFT;SpawnFacedToPlayer=false;
        PaletteName="rayBitPalette";SpriteSheetName="RayBit";
        SetAnimationNames("Idle","PreJumping","Jumping","Falling","Shooting");SetupStateArray<RayBitState>();
        RegisterState(RayBitState.IDLE,OnOriginalThink,"Idle");
        RegisterState(RayBitState.JUMPING,OnOriginalThink,"Jumping");
        RegisterState(RayBitState.FALLING,OnOriginalThink,"Falling");
        RegisterState(RayBitState.SHOOTING,OnOriginalThink,"Shooting");
    }
    private void OnOriginalThink(EntityState state,long frameCounter)
    {
        if(Engine.FrameCounter!=initializedFrame)OriginalControl.Advance(Engine.Player?.Origin??Origin,
            p=>(byte)(Engine.World.ForegroundLayout.GetMapFrom(new Vector(p.X,p.Y)+Consts.WORLD_OFFSET)?.CollisionData??0),
            ()=>Engine.RNG.NextAccumulatorValue(),Emit);
        Sync();
        if (OwnsWeaponCollisionPass)
            CheckOriginalWeapons();
        if (!Alive || MarkedToRemove)
            return;
        OriginalControl.UpdateViewport(Engine.Camera.Left.Floor(),Engine.Camera.Top.Floor(),Engine.Camera.Width.Floor(),Engine.Camera.Height.Floor(),KillOnOffscreen);
        Visible = OriginalControl.Visible;
        if(!OriginalControl.Alive)RetireForProximity();
    }
    private void Sync()
    {
        Origin=OriginalControl.Origin;Velocity=OriginalControl.Velocity;Direction=OriginalControl.Right?Direction.RIGHT:Direction.LEFT;
        SetState(OriginalControl.Phase==6?RayBitState.SHOOTING:OriginalControl.Phase==4?
            OriginalControl.Upward<0?RayBitState.FALLING:RayBitState.JUMPING:RayBitState.IDLE);
        string name=State switch { RayBitState.SHOOTING=>"Shooting",RayBitState.JUMPING=>"Jumping",RayBitState.FALLING=>"Falling",_=>"Idle" };
        SetCurrentAnimationByName(name,OriginalControl.Animation.Frame);Animating=false;Visible=OriginalControl.Visible;
    }
    private void Emit(X1RayBitEmission emission)
    {
        if(Engine.Entities.Count>=Consts.MAX_ENTITIES)return;
        var pool=Engine.UseOriginalObjectSlots?SnesObjectPoolController.GetOrCreate(Engine,0x1428,64,8).Pool:null;
        if(pool is {HasFree:false} || Engine.Entities.Count>=Consts.MAX_ENTITIES)return;
        RayBitShot shot=Engine.Entities.Create<RayBitShot>(new{Shooter=this,Origin=emission.Origin,Direction=emission.Right?Direction.RIGHT:Direction.LEFT,Layer});
        if(pool!=null)
        {
            if(!pool.TryAllocate(shot.Index,out var slot))throw new System.InvalidOperationException("Ray Bit projectile allocation changed.");
            shot.NativeSlot=slot;
        }
        shot.Spawn();
    }
    protected override Box GetHitbox()=>HITBOX;
    protected override Box GetCollisionBox()=>COLLISION_BOX;
    protected override FixedSingle GetCollisionBoxLegsHeight()=>COLLISION_BOX_LEGS_HEIGHT;
    public override FixedSingle GetGravity()=>FixedSingle.FromSubpixels(OriginalControl.Gravity);
    protected override void DoPhysics() { }
    protected override void OnSpawn()
    {
        base.OnSpawn();Health=HP;ContactDamage=CONTACT_DAMAGE;
        CheckCollisionWithWorld=CheckCollisionWithSolidSprites=false;SetState(RayBitState.IDLE);Animating=false;
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();initializedFrame=Engine.FrameCounter;
        OriginalControl.Initialize(Origin,Engine.Player?.Origin??Origin);
        OriginalControl.UpdateViewport(Engine.Camera.Left.Floor(),Engine.Camera.Top.Floor(),Engine.Camera.Width.Floor(),Engine.Camera.Height.Floor(),false);
        Sync();
    }
    // $87:D620..D625 calls the shared drop helper with argument1.
    protected override void DropItems() => Engine.DropOriginalX1Item(Origin, 1);
    // $87:D607..D625 checks completed player shots after the native controller.
    public override bool OwnsWeaponCollisionPass => Engine?.UpdatePlayerPhysicsBeforeActors == true;

    private void CheckOriginalWeapons()
    {
        foreach (var shot in Engine.Entities.OfType<Weapon>().ToArray())
        {
            if (!shot.Alive || shot.MarkedToRemove || shot.Shooter != Engine.Player || !shot.CanHit(this))
                continue;
            var health = Health;
            shot.Hit(this);
            if (Health != health || MarkedToRemove || IsCrystallized)
                break;
        }
    }
}
