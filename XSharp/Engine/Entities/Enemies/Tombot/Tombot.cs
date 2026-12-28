using XSharp.Gameplay.X1;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.Tombot;

public enum TombotState
{
    LIFT_OFF = 0,
    CHASING = 1,
    TURNING = 2,
    LEAVING = 3
}

public class Tombot : Enemy, IFSMEntity<TombotState>
{
    protected override bool UsesX1CommonResistance => true; // X1 USA83:E4AA.
    #region StaticFields
    public static readonly Color[] PALETTE =
    [
        Color.Transparent,          // 0
        Color.FromBgra(0xFF283090), // 1
        Color.FromBgra(0xFF4858D8), // 2
        Color.FromBgra(0xFF88A8F0), // 3
        Color.FromBgra(0xFFB85020), // 4
        Color.FromBgra(0xFFF0A040), // 5           
        Color.FromBgra(0xFFF8E888), // 6
        Color.FromBgra(0xFF982830), // 7
        Color.FromBgra(0xFFD85050), // 8
        Color.FromBgra(0xFFE08090), // 9
        Color.FromBgra(0xFF585050), // A
        Color.FromBgra(0xFF989090), // B
        Color.FromBgra(0xFFE0D8D8), // C
        Color.FromBgra(0xFF801808), // D
        Color.FromBgra(0xFFF03808), // E
        Color.FromBgra(0xFF282830)  // F
    ];

    public const int HEALTH = 1;
    public static readonly FixedSingle CONTACT_DAMAGE = 2;

    public static readonly FixedSingle LIFT_OFF_SPEED_Y = 1;
    public static readonly FixedSingle LIFT_OFF_ACCELERATION_X = 16 / 256.0;
    public static readonly FixedSingle LIFT_OFF_DECELERATION_X = 24 / 256.0;
    public const int LIFT_OFF_FRAMES_TO_START_DECELERATION = 48;
    public static readonly FixedSingle LIFT_OFF_TERMINAL_SPEED_X = 2;
    public const int LIFT_OFF_FRAMES = 64;
    public static readonly FixedSingle CHASING_SPEED = 1;
    public const int FRAMES_TO_UPDATE_CHASING_SPEED = 32;
    public static readonly FixedSingle CHASING_MAX_DISTANCE_FROM_SPAWN = 298;
    public const int TURNING_FRAMES = 11;
    public static readonly FixedSingle LEAVING_SPEED = 1;

    public static readonly Box HITBOX = ((0, 0), (-12, -7), (12, 7));
    public static readonly Box COLLISION_BOX = ((0, 0), (-7, -12), (7, 12));
    public static readonly FixedSingle COLLISION_BOX_LEGS_HEIGHT = 10;

    public static readonly FixedSingle LOAD_ORIGIN_OFFSET_Y = 9;
    public static readonly Box LOAD_HITBOX = ((0, 0), (-9, -5), (9, 5));
    #endregion

    public bool ImmediateTakeoff { get; set; }
    [field: XSharp.Serialization.NamedSnapshotOnly]
    public bool LowPriorityTakeoff { get; set; }
    public X1TombotControl OriginalControl { get; } = new();
    private long initializedFrame;
    internal EntityReference<Igloo> igloo = null;
    public Igloo Igloo => igloo;
    public TombotState State { get => GetState<TombotState>(); set => SetState(value); }
    // $80:D50C scans upward. A lower slot waits for the next sweep.
    public override bool InitializeInCurrentUpdate =>
        Igloo == null || CameraEventSlotAddress > Igloo.CameraEventSlotAddress;
    protected override bool AutomaticallyRetireOffscreen => false;

    [Precache]
    new internal static void Precache()
    {
        var palette=Engine.PrecachePalette("tombotPalette",PALETTE);
        var sheet=Engine.CreateSpriteSheet("Tombot",true,true);
        sheet.CurrentTexture=Engine.CreateImageTextureFromEmbeddedResource("Sprites.Enemies.X1.Tombot.png");
        sheet.CurrentPalette=palette;
        foreach(string name in new[]{"LiftOff","Chasing","Turning","Load"})
        {
            var sequence=sheet.AddFrameSquence(name);sequence.Hitbox=name=="Load"?LOAD_HITBOX:HITBOX;
            foreach(var frame in X1TombotArtData.Frames)
                sequence.AddFrame(frame.OriginX,frame.OriginY,frame.Left,frame.Top,frame.Width,frame.Height);
        }
        Engine.PrecacheEntityAssets<TombotLoad>();
        Engine.PrecacheEntityAssets<TombotTakeoffDust>();
        sheet.ReleaseCurrentTexture();
    }
    protected override void OnCreate()
    {
        base.OnCreate();DefaultDirection=Direction.LEFT;SpawnFacedToPlayer=false;
        PaletteName="tombotPalette";SpriteSheetName="Tombot";
        SetAnimationNames("LiftOff","Chasing","Turning");SetupStateArray<TombotState>();
        RegisterState(TombotState.LIFT_OFF,OnOriginalThink,"LiftOff");
        RegisterState(TombotState.CHASING,OnOriginalThink,"Chasing");
        RegisterState(TombotState.TURNING,OnOriginalThink,"Turning");
        RegisterState(TombotState.LEAVING,OnOriginalThink,"Chasing");
    }
    private void OnOriginalThink(EntityState state,long frameCounter)
    {
        // $83:E7C9 staggers retargeting by (direct page >> 5) + $0B9C.
        // A manually created enemy can lack a native camera event slot.
        int slot = CameraEventSlotAddress != 0 ? CameraEventSlotAddress : 0x0E68 + Index * 64;
        long clock = Engine.Player is { } player ? player.X1LogicCounter : Engine.FrameCounter;
        if (Engine.FrameCounter != initializedFrame)
            OriginalControl.Advance(Engine.Player?.Origin ?? Origin, clock, slot >> 5, Emit);
        OriginalControl.UpdateViewport(Engine.Camera.Left.Floor(),Engine.Camera.Top.Floor(),Engine.Camera.Width.Floor(),Engine.Camera.Height.Floor(),KillOnOffscreen);
        Sync();if(!OriginalControl.Alive)RetireForProximity();
    }
    private void Sync()
    {
        Origin=OriginalControl.Origin;Velocity=OriginalControl.Velocity;
        Direction=OriginalControl.Right?Direction.RIGHT:Direction.LEFT;
        SetState(OriginalControl.Phase switch { 6=>TombotState.CHASING,8=>TombotState.TURNING,10=>TombotState.LEAVING,_=>TombotState.LIFT_OFF });
        SetCurrentAnimationByName(State switch { TombotState.CHASING or TombotState.LEAVING=>"Chasing",TombotState.TURNING=>"Turning",_=>"LiftOff" },OriginalControl.Animation.Frame);
        Animating=false;Visible=OriginalControl.Visible;
    }
    private void Emit(X1TombotEmission emission)
    {
        // $83:E5E6 raises the body before either allocation, even if both fail.
        if (emission.Kind == X1TombotEffectKind.FrontFragment)
        {
            var mode = Engine.CurrentLevelPackage?.ActorLayer ?? SpriteLayerMode.Automatic;
            Layer = GetConfigurationValue(nameof(Layer), SpriteLayers.Resolve(mode, 1));
            Engine.RefreshObjectOrder(this);
        }
        if (Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is not int slot)
            return;
        // $83:E6D7 and $E785 copy the unflashed attributes from the body.
        byte attributes = (byte)((0x29 | Layer << 4) | (emission.Right ? 0x40 : 0));
        if (emission.Kind == X1TombotEffectKind.TakeoffDust)
        {
            TombotTakeoffDust dust = Engine.Entities.Create<TombotTakeoffDust>(new { Layer });
            dust.Origin = emission.Origin;
            dust.NativeSlot = slot;
            dust.SourceAttributes = attributes;
            Engine.RetainX1SmallEffectPosition(dust, slot);
            dust.Spawn();
        }
        else
        {
            TombotLoad piece = Engine.Entities.Create<TombotLoad>(new
            {
                Fragment = emission.Kind,
                Direction = emission.Right ? Direction.RIGHT : Direction.LEFT,
                Layer
            });
            piece.Origin = emission.Origin;
            piece.NativeSlot = slot;
            piece.SourceAttributes = attributes;
            Engine.RetainX1SmallEffectPosition(piece, slot);
            piece.Spawn();
        }
    }
    public override FixedSingle GetGravity() => 0;
    protected override Box GetHitbox() => HITBOX;
    protected override void DoPhysics() { }
    protected override void OnSpawn()
    {
        base.OnSpawn();CheckCollisionWithWorld=CheckCollisionWithSolidSprites=false;
        // $83:E45C uses subtype bit 1 independently of the immediate launch bit.
        Layer = GetConfigurationValue(nameof(Layer), LowPriorityTakeoff ? 0 : 1);
        Health=HEALTH;ContactDamage=CONTACT_DAMAGE;
        NothingDropOdd=9000;SmallHealthDropOdd=300;BigHealthDropOdd=100;
        SmallAmmoDropOdd=400;BigAmmoDropOdd=175;LifeUpDropOdd=25;
        SetState(TombotState.LIFT_OFF);Animating=false;
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();initializedFrame=Engine.FrameCounter;
        OriginalControl.Initialize(Origin,Engine.Player?.Origin??Origin,Direction==Direction.RIGHT,ImmediateTakeoff);
        // A generator child in a later slot joins this enemy sweep. The
        // initialization dispatcher also exits via $83:E437..E43F.
        bool generated = Igloo != null && CameraEventSlotAddress != 0;
        OriginalControl.UpdateViewport(Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor(),
            Engine.Camera.Width.Floor(), Engine.Camera.Height.Floor(), generated && KillOnOffscreen);
        Sync();
        if (!OriginalControl.Alive)
            RetireForProximity();
    }
    protected override FixedSingle LegacyHealthScale => 0.5;
}
