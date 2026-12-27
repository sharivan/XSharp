using XSharp.Gameplay.X1;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.SnowShooter;

public enum SnowShooterState
{
    IDLE = 0,
    SHOOTING = 1
}

public class SnowShooter : Enemy, IFSMEntity<SnowShooterState>
{
    protected override bool UsesX1CommonResistance => true; // X1 USA87:DF11.
    #region StaticFields
    public static readonly Color[] PALETTE =
    [
        Color.Transparent,          // 0
        Color.FromBgra(0xFF8088C0), // 1
        Color.FromBgra(0xFF98A8D8), // 2
        Color.FromBgra(0xFFE0E0F8), // 3
        Color.FromBgra(0xFF188040), // 4
        Color.FromBgra(0xFF18B068), // 5           
        Color.FromBgra(0xFF70F080), // 6
        Color.FromBgra(0xFF185060), // 7
        Color.FromBgra(0xFFB86810), // 8
        Color.FromBgra(0xFFE89010), // 9
        Color.FromBgra(0xFFF8C810), // A
        Color.FromBgra(0xFFF8F8F8), // B
        Color.FromBgra(0xFFF870A0), // C
        Color.FromBgra(0xFFE01018), // D
        Color.FromBgra(0xFF801020), // E
        Color.FromBgra(0xFF183028)  // F
    ];

    public const int HEALTH = 8;
    public static readonly FixedSingle CONTACT_DAMAGE = 3;
    public static readonly Box HITBOX = ((0, 32), (-7, -17), (7, 17));

    public static readonly FixedSingle SHOT_SPEED = 1024 / 256.0;
    public static readonly FixedSingle SHOT_MAX_SPEED_Y = 614 / 256.0;
    public const int FRAMES_BETWEEN_SHOOTS = 90;
    public const int FRAMES_TO_SHOT = 48;
    public static readonly FixedSingle SHOT_DAMAGE = 2;
    public static readonly Box SHOT_HITBOX = ((0, -16), (-5, -5), (5, 5));

    public static readonly FixedSingle ATTACK_DISTANCE_X = 150;
    public static readonly RightTriangle LEFT_SHOT_SENSOR = new((-ATTACK_DISTANCE_X, 0), ATTACK_DISTANCE_X, ATTACK_DISTANCE_X);
    public static readonly RightTriangle RIGHT_SHOT_SENSOR = new((ATTACK_DISTANCE_X, 0), -ATTACK_DISTANCE_X, ATTACK_DISTANCE_X);
    #endregion

    #region Precache
    [Precache]
    new internal static void Precache()
    {
        Engine.PrecacheSound("Beam Pulse", @"X1\42 - MMX - Beam Pulse.wav");

        var palette = Engine.PrecachePalette("snowShooterPalette", PALETTE);
        var spriteSheet = Engine.CreateSpriteSheet("SnowShooter", true, true);

        spriteSheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource("Sprites.Enemies.X1.Snow Shooter.png");
        spriteSheet.CurrentPalette = palette;

        foreach (string name in new[] { "Idle", "Shooting", "Shot" })
        {
            var sequence=spriteSheet.AddFrameSquence(name);
            sequence.Hitbox=name=="Shot"?SHOT_HITBOX:HITBOX;
            foreach(int image in name=="Idle"?new[]{0}:name=="Shot"?new[]{10}:System.Linq.Enumerable.Range(0,10))
            {
                var frame=X1SnowShooterArtData.Frames[image];
                sequence.AddFrame(frame.OriginX,frame.OriginY,frame.Left,frame.Top,frame.Width,frame.Height);
            }
        }
        Engine.PrecacheEntityAssets<SnowShooterShot>();
        Engine.PrecacheEntityAssets<SnesObjectPoolController>();
        spriteSheet.ReleaseCurrentTexture();
    }
    #endregion

    public SnowShooterState State
    {
        get => GetState<SnowShooterState>();
        set { if(value==SnowShooterState.SHOOTING)OriginalControl.StartWindup();else OriginalControl.RestartIdleCycle();SetState(value); }
    }

    public SnowShooter()
    {
    }

    protected override void OnCreate()
    {
        base.OnCreate();

        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;

        PaletteName = "snowShooterPalette";
        SpriteSheetName = "SnowShooter";

        SetAnimationNames("Idle", "Shooting");

        SetupStateArray<SnowShooterState>();
        RegisterState(SnowShooterState.IDLE, OnOriginalThink, "Idle");
        RegisterState(SnowShooterState.SHOOTING, OnOriginalThink, "Shooting");
    }

    private long initializedFrame;
    public X1SnowShooterControl OriginalControl { get; } = new();
    // X1 Rev 1 $87:DE93 dispatches the body before $84:9B43 checks shots.
    public override bool OwnsWeaponCollisionPass => SpawnOnCameraColumn && Engine.UpdatePlayerPhysicsBeforeActors;
    protected override bool AutomaticallyRetireOffscreen => false;
    private void OnOriginalThink(EntityState state,long frameCounter)
    {
        if(Engine.FrameCounter!=initializedFrame)OriginalControl.Advance(Engine.Player?.Origin??Origin,Emit);
        OriginalControl.UpdateViewport(Engine.Camera.Left.Floor(),Engine.Camera.Top.Floor(),Engine.Camera.Width.Floor(),Engine.Camera.Height.Floor(),KillOnOffscreen);
        Direction=OriginalControl.Right?Direction.RIGHT:Direction.LEFT;
        SetState(OriginalControl.Phase==4?SnowShooterState.SHOOTING:SnowShooterState.IDLE);
        SetCurrentAnimationByName(State==SnowShooterState.SHOOTING?"Shooting":"Idle",State==SnowShooterState.SHOOTING?OriginalControl.Animation.Frame:0);
        Animating=false;Visible=OriginalControl.Visible;Velocity=Vector.NULL_VECTOR;
        if (!OriginalControl.Alive)
            RetireForProximity();
        else if (OwnsWeaponCollisionPass)
            CheckOriginalWeapons();
    }
    private void Emit(X1SnowShooterEmission emission)
    {
        if(Engine.Entities.Count>=Consts.MAX_ENTITIES)return;
        var pool=Engine.UseOriginalObjectSlots?SnesObjectPoolController.GetOrCreate(Engine,0x1428,64,8).Pool:null;
        if(pool is { HasFree:false } || Engine.Entities.Count>=Consts.MAX_ENTITIES)return;
        var direction = emission.Right ? Direction.RIGHT : Direction.LEFT;
        SnowShooterShot shot=Engine.Entities.Create<SnowShooterShot>(new { Origin=emission.Origin,
            Velocity=new Vector(FixedSingle.FromSubpixels(emission.Horizontal),FixedSingle.FromSubpixels(-emission.Upward)),
            Direction=direction,Layer });
        if(pool!=null)
        {
            if(!pool.TryAllocate(shot.Index,out var slot))throw new System.InvalidOperationException("Snow Shooter projectile allocation changed.");
            shot.NativeSlot=slot;shot.Origin=slot.ApplyFractions(emission.Origin);
        }
        shot.Spawn();
        if (!shot.InitializeInCurrentUpdate)
        {
            // The emitter already wrote +$11. Spawn resets the direction,
            // but the projectile has not yet initialized or submitted a pose.
            shot.CameraEventSlotAddress = shot.NativeSlot.Address;
            shot.Direction = direction;
            shot.Visible = false;
        }
    }
    protected override void DoPhysics() { }
    protected override void OnBroke()
    {
        Origin+=(0,32); //87:DEAA..DEBA centers the native explosion and drop at the body.
        base.OnBroke();
    }

    // The explosion precedes the row-one item roll at $87:DEBA.
    protected override void DropItems() => Engine.DropOriginalX1Item(Origin, 1);

    public override FixedSingle GetGravity()
    {
        return 0;
    }

    protected override Box GetHitbox()
    {
        return HITBOX;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        Health = HEALTH;
        ContactDamage = CONTACT_DAMAGE;

        NothingDropOdd = 9000; // 90%
        SmallHealthDropOdd = 300; // 3%
        BigHealthDropOdd = 100; // 1%
        SmallAmmoDropOdd = 400; // 4%
        BigAmmoDropOdd = 175; // 1.75%
        LifeUpDropOdd = 25; // 0.25%

        CheckCollisionWithWorld=CheckCollisionWithSolidSprites=false;
        SetState(SnowShooterState.IDLE);Animating=false;
    }

    protected override void OnPostSpawn()
    {
        // Entity restores authored placement/properties in its post-spawn callback.
        base.OnPostSpawn();
        var state=State;
        initializedFrame=Engine.FrameCounter;
        OriginalControl.Initialize(Origin,Engine.Player?.Origin??Origin);
        Direction=OriginalControl.Right?Direction.RIGHT:Direction.LEFT;
        if(state==SnowShooterState.SHOOTING)OriginalControl.StartWindup();
        SetState(state);Animating=false;
    }
}
