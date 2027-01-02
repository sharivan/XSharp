using System;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.HUD;
using GuardDog = XSharp.Engine.Entities.Enemies.Bosses.Velguarder.Velguarder;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.Consts;

namespace XSharp.Engine.Entities.Enemies.Bosses.Sigma;

public enum JediSigmaState
{
    PRE_INTRODUCING,
    INTRODUCING,
    IDLE,
    DEFENDING,
    ATTACKING,
    SLASHING,
    SHOOTING,
    SHOOTING_BEAM_SABER,
    POST_SHOOTING,
    WALL_JUMPING,
    DYING,
    WAITING,
    RETURNING,
    DIALOGUE
}

public class JediSigma : SigmaRoomBoss, IFSMEntity<JediSigmaState>
{
    protected override ReadOnlySpan<byte> Resistance =>
        [1, 1, 1, 1, 32, 1, 1, 1, 1, 1, 1, 1, 2, 1, 1, 1, 1, 1, 1, 1, 1, 3, 1, 1, 1, 1, 1, 1, 1, 1];

    #region StaticFields
    public static readonly Color[] PALETTE =
    [
        Color.Transparent,          // 0
        Color.FromBgra(0xFF202820), // 1
        Color.FromBgra(0xFF68A0F0), // 2
        Color.FromBgra(0xFF1858B0), // 3
        Color.FromBgra(0xFFF8F0D8), // 4
        Color.FromBgra(0xFFA0A0A0), // 5           
        Color.FromBgra(0xFF787878), // 6
        Color.FromBgra(0xFF48D048), // 7
        Color.FromBgra(0xFF109040), // 8
        Color.FromBgra(0xFF185020), // 9
        Color.FromBgra(0xFFF8B080), // A
        Color.FromBgra(0xFFB86048), // B
        Color.FromBgra(0xFFF03808), // C
        Color.FromBgra(0xFFB08038), // D
        Color.FromBgra(0xFF804820), // E
        Color.FromBgra(0xFF505050), // F
        Color.Transparent,          // 10
        Color.FromBgra(0xFF282828), // 11
        Color.FromBgra(0xFF504090), // 12
        Color.FromBgra(0xFF302060), // 13
        Color.FromBgra(0xFFF8F0D8), // 14
        Color.FromBgra(0xFFA0A0A0), // 15
        Color.FromBgra(0xFF787878), // 16
        Color.FromBgra(0xFFF03808), // 17
        Color.FromBgra(0xFFA83008), // 18
        Color.FromBgra(0xFF683010), // 19
        Color.FromBgra(0xFFF8B080), // 1A
        Color.FromBgra(0xFFB86048), // 1B
        Color.FromBgra(0xFF804020), // 1C
        Color.FromBgra(0xFF9870D8), // 1D
        Color.FromBgra(0xFFB88820), // 1E
        Color.FromBgra(0xFF282828)  // 1F
    ];

    public static readonly FixedSingle ATTACKING_SPEED = 1024 / 256.0;

    public static readonly FixedSingle CONTACT_DAMAGE = 10;
    public static readonly FixedSingle SLASH_DAMAGE = 14;
    public static readonly FixedSingle SHOT_DAMAGE = 8;

    public static readonly Box HITBOX = ((6, 4), (-13, -25), (13, 25));
    public static readonly Box ATTACKING_HITBOX = ((-14, 2), (-13, -24), (13, 24));
    public static readonly Box CAPE_HITBOX = ((0, 0), (-29, -24), (29, 24));
    public static readonly Box SLASH_HITBOX = ((0, 0), (-22, -25), (22, 25));
    public static readonly Box SHOT_HITBOX = ((0, 0), (-4, -4), (4, 4));
    public static readonly Box PRE_BEAM_SABER_HITBOX = ((0, 0), (-5, -14), (5, 14));
    public static readonly Box BEAM_SABER_HITBOX = ((0, 0), (-5, -27), (5, 27));
    public static readonly Box VERTICAL_PRE_BEAM_SABER_HITBOX = ((0, 0), (-6, -3), (6, 3));
    public static readonly Box VERTICAL_BEAM_SABER_HITBOX = ((0, 0), (-12, -3), (12, 3));
    public static readonly Box COLLISION_BOX = ((2, 4), (-24, -28), (24, 28));
    public static readonly FixedSingle COLLISION_BOX_LEGS_HEIGHT = 8;

    public static readonly FixedSingle CAPE_OFFSET_X = 32;
    public static readonly FixedSingle CAPE_OFFSET_Y = -1;
    public static readonly FixedSingle CAPE_SPEED_X = 1;
    public static readonly FixedSingle CAPE_SPEED_Y = -0.25;
    public static readonly FixedSingle SHOT_OFFSET_X = 0;
    public static readonly FixedSingle SHOT_OFFSET_Y = -20;
    public static readonly FixedSingle SLASH_OFFSET_X = 38;
    public static readonly FixedSingle SLASH_OFFSET_Y = -7;

    public static readonly FixedSingle PLAYER_WALK_OFFSET_X = 79;
    public static readonly FixedSingle SIGMA_PRE_INTRODUCING_OFFSET_X = 80;
    public static readonly FixedSingle PRE_INTRODUCING_STEP = 16;

    public const int FRAMES_TO_START_PRE_INTRODUCING = 14;
    public const int PRE_INTRODUCING_STEPS = 14;
    public const int FRAMES_TO_START_FILL_HP = 78 + 32;

    public const int PRE_ATTACK_FRAMES = 24;
    public const int DEFENDING_FRAMES = 7;
    public const int FRAME_TO_SHOT = 32;
    public const int POST_SHOT_FRAMES = 18;
    public const int FRAME_TO_SLASH = 8;
    public const int SLASH_FRAMES = 44;
    #endregion

    #region Precache
    [Precache]
    new internal static void Precache()
    {
        Engine.PrecacheEntityAssets<X1BossSmoke>();
        Engine.PrecacheNativeMusic(OriginalGame.X1, 0x2E, 0x1E, 0x23, 0x2A, 0x2F, 0x2B);
        // The fortress actor package owns the X1 text directory.
        if (Engine.Content.GetDefaultActorType(OriginalGame.X1, 0x33) is { } fortress &&
            Engine.AssetExistsForPrecache("Capsules/X1/ArmorCapsuleDialogueX1.json"))
        {
            Engine.PrecacheEntityAssets<X1CapsuleDialogueHUD>();
            X1CapsuleDialogueHUD.PrepareFortressMessages(fortress.Assembly);
        }
        Engine.PrecacheSound("Sigma Stage", @"OST\X1\27 - Sigma Intro 2.mp3");
        Engine.PrecacheSound("Jedi Sigma Battle", @"OST\X1\28 - Sigma Battle.mp3");
        Engine.PrecacheSound("Wolf Sigma Intro", @"OST\X1\29 - Stigma Defeated.mp3");
        Engine.PrecacheSound("Wolf Sigma Battle", @"OST\X1\30 - Sigma Battle 2.mp3");
        Engine.PrecacheSound("Jedi Sigma Slash", @"X1\108 - MMX - Sigma Teleport.wav");

        var palette = Engine.PrecachePalette("JediSigmaPalette", PALETTE);
        var spriteSheet = Engine.CreateSpriteSheet("JediSigma", true, true);

        spriteSheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource("Sprites.Enemies.Bosses.X1.Sigma.png");
        spriteSheet.CurrentPalette = palette;

        var sequence = spriteSheet.AddFrameSquence("PreIntroducing");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(13, 7, 6, 15, 58, 60, 1, true);

        sequence = spriteSheet.AddFrameSquence("Introducing");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(8, 7, 72, 15, 45, 60, 4);
        sequence.AddFrame(7, 7, 123, 15, 45, 60, 4);
        sequence.AddFrame(8, 7, 72, 15, 45, 60, 20);
        sequence.AddFrame(7, 7, 303, 15, 38, 60, 22);
        sequence.AddFrame(15, 2, 357, 20, 50, 55, 20);
        sequence.AddFrame(19, 2, 413, 20, 54, 55, 4);
        sequence.AddFrame(23, 2, 473, 20, 58, 55, 4); // total of 78 frames
        sequence.AddFrame(40, 7, 537, 15, 75, 61, 1, true); // hp start to fill after 32 frames from here

        sequence = spriteSheet.AddFrameSquence("Idle");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(40, 7, 537, 15, 75, 61, 1, true);

        sequence = spriteSheet.AddFrameSquence("Defending");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(16, 2, 865, 20, 48, 55, 1, true);

        sequence = spriteSheet.AddFrameSquence("Attacking");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(13, 2, 13, 100, 71, 55, 4);
        sequence.OriginOffset = -ATTACKING_HITBOX.Origin - ATTACKING_HITBOX.Mins;
        sequence.Hitbox = ATTACKING_HITBOX;
        sequence.AddFrame(3, 1, 92, 100, 59, 52, 1, true);

        sequence = spriteSheet.AddFrameSquence("WallJumping");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(12, 13, 159, 97, 41, 57, 5);
        sequence.AddFrame(10, 13, 206, 97, 41, 57, 5); // total of 10 frames

        sequence = spriteSheet.AddFrameSquence("Shooting");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(40, 7, 537, 15, 75, 61, 32);
        sequence.AddFrame(39, 10, 618, 12, 75, 63, 4, true); // shot spawn here
        sequence.AddFrame(40, 8, 699, 14, 75, 61, 8); // total of 44 frames, loop of 12 frames

        sequence = spriteSheet.AddFrameSquence("PostShooting");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(39, 10, 618, 12, 75, 63, 18);

        sequence = spriteSheet.AddFrameSquence("PreAttack");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(39, 10, 618, 12, 75, 63, 4);
        sequence.AddFrame(40, 7, 780, 15, 75, 60, 8);
        sequence.AddFrame(40, 7, 537, 15, 75, 61, 12); // total of 24 frames

        sequence = spriteSheet.AddFrameSquence("Slashing");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(15, 10, 13, 100, 71, 55, 1);
        sequence.AddFrame(8, 10, 273, 100, 64, 52, 5);
        sequence.AddFrame(19, 27, 345, 83, 64, 72, 5); // slash effect spawn at second frame from here with the slash hitbox
        sequence.AddFrame(18, 27, 415, 83, 63, 72, 33); // slash hitbox unspawn after 14 frames from here, total of 44 frames

        sequence = spriteSheet.AddFrameSquence("Dying");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(16, 8, 811, 97, 47, 61, 1, true);

        sequence = spriteSheet.AddFrameSquence("Cape");
        sequence.OriginOffset = -CAPE_HITBOX.Origin - CAPE_HITBOX.Mins;
        sequence.Hitbox = CAPE_HITBOX;
        sequence.AddFrame(0, 0, 176, 25, 58, 48, 1, true);

        sequence = spriteSheet.AddFrameSquence("Slash");
        sequence.OriginOffset = -SLASH_HITBOX.Origin - SLASH_HITBOX.Mins;
        sequence.Hitbox = SLASH_HITBOX;
        sequence.AddFrame(0, 0, 486, 91, 79, 50, 1, true);

        sequence = spriteSheet.AddFrameSquence("Shot");
        sequence.OriginOffset = -SHOT_HITBOX.Origin - SHOT_HITBOX.Mins;
        sequence.Hitbox = SHOT_HITBOX;
        sequence.AddFrame(4, 4, 745, 127, 16, 16, 1);
        sequence.AddFrame(2, 2, 765, 129, 12, 12, 1);
        sequence.AddFrame(0, 0, 781, 131, 8, 8, 1, true);

        sequence = spriteSheet.AddFrameSquence("BeamSaber");
        sequence.OriginOffset = -PRE_BEAM_SABER_HITBOX.Origin - PRE_BEAM_SABER_HITBOX.Mins;
        sequence.Hitbox = PRE_BEAM_SABER_HITBOX;
        sequence.AddFrame(0, 2, 479, 190, 28, 32, 4);
        sequence.OriginOffset = -BEAM_SABER_HITBOX.Origin - BEAM_SABER_HITBOX.Mins;
        sequence.Hitbox = BEAM_SABER_HITBOX;
        sequence.AddFrame(0, 4, 446, 173, 17, 62, 1, true);

        sequence = spriteSheet.AddFrameSquence("VerticalBeamSaber");
        sequence.OriginOffset = -VERTICAL_PRE_BEAM_SABER_HITBOX.Origin - VERTICAL_PRE_BEAM_SABER_HITBOX.Mins;
        sequence.Hitbox = VERTICAL_PRE_BEAM_SABER_HITBOX;
        sequence.AddFrame(2, 9, 411, 219, 16, 15, 4);
        sequence.OriginOffset = -VERTICAL_BEAM_SABER_HITBOX.Origin - VERTICAL_BEAM_SABER_HITBOX.Mins;
        sequence.Hitbox = VERTICAL_BEAM_SABER_HITBOX;
        sequence.AddFrame(4, 5, 404, 199, 30, 11, 1, true);

        spriteSheet.ReleaseCurrentTexture();
    }
    #endregion

    private EntityReference<Trigger> trigger;
    private EntityReference<JediSigmaDoor> door;
    private EntityReference<JediSigmaCape> cape;

    private int introducingCounter;
    private EntityReference<GuardDog> dog;
    private int remaining;
    private bool returning;
    private EntityReference<X1CapsuleDialogueHUD> panel;
    private int releaseDelay;
    private bool firstAttack;

    public Trigger Trigger => trigger;

    public JediSigmaDoor Door => door;

    public JediSigmaCape Cape => cape;

    public JediSigmaState State
    {
        get => GetState<JediSigmaState>();
        set => SetState(value);
    }

    public JediSigma()
    {
    }

    protected override void OnCreate()
    {
        base.OnCreate();

        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = true;

        PaletteName = "JediSigmaPalette";
        SpriteSheetName = "JediSigma";

        SetAnimationNames(
            "PreIntroducing",
            "Introducing",
            "Idle",
            "Defending",
            "PreAttack",
            "Attacking",
            "WallJumping",
            "Shooting",
            "PostShooting",
            "Slashing",
            "Dying"
        );

        SetupStateArray<JediSigmaState>();
        RegisterState(JediSigmaState.PRE_INTRODUCING, OnStartPreIntroducing, OnPreIntroducing, null, "PreIntroducing");
        RegisterState(JediSigmaState.INTRODUCING, OnStartIntroducing, OnIntroducing, null, "Introducing");
        RegisterState(JediSigmaState.IDLE, OnStartIdle, OnIdle, null, "Idle");
        RegisterState(JediSigmaState.DEFENDING, OnDefending, "Defending");
        RegisterState(JediSigmaState.ATTACKING, OnStartAttacking, OnAttacking, null, "Attacking");
        RegisterState(JediSigmaState.SLASHING, OnStartSlashing, OnSlashing, null, "Slashing");
        RegisterState(JediSigmaState.SHOOTING, OnShooting, "Shooting");
        RegisterState(JediSigmaState.SHOOTING_BEAM_SABER, OnSlashing, "Slashing");
        RegisterState(JediSigmaState.POST_SHOOTING, OnPostShooting, "PostShooting");
        RegisterState(JediSigmaState.WALL_JUMPING, OnWallJumping, "WallJumping");
        RegisterState(JediSigmaState.DYING, "Dying");
        RegisterState(JediSigmaState.WAITING, OnWaiting, "PreIntroducing");
        RegisterState(JediSigmaState.RETURNING, OnReturning, "PreIntroducing");
        RegisterState(JediSigmaState.DIALOGUE, OnDialogue, "PreIntroducing");
    }

    protected override void OnCreated()
    {
        base.OnCreated();

        trigger = Engine.Entities.Create<Trigger>(new
        {
            Origin,
            Hitbox = (Origin, (-32, -10), (32, 4)),
            KillOnOffscreen = false
        });

        Trigger.TriggerEvent += OnTrigger;

        door = Engine.Entities.Create<JediSigmaDoor>(new
        {
            Origin = (Origin.X, Origin.Y + 31 + 8),
        });

        Door.sigma = this;

        cape = Engine.Entities.Create<JediSigmaCape>();
        Cape.sigma = this;

        Trigger.Spawn();
        Door.Spawn();
    }

    private void OnTrigger(BaseTrigger source, Entity activator)
    {
        // $88:C3CB admits the crossing only once X is above the shaft.
        if (activator is not Player player || player.NoClip || player.Dying || player.CrossingBossDoor ||
            player.Origin.Y.Floor() >= Origin.Y.Floor() + 16)
            return;
        Trigger.Enabled = false;

        Engine.StartFadingOST(0, 90, Engine.StopOST);

        Engine.Camera.NoConstraints = true;
        Engine.Camera.FocusOn = null;
        player.StartBossDoorCrossing();
        Engine.KillAllAliveEnemiesAndWeapons();

        ChargingEffect chargingEffect = player.ChargingEffect;
        if (chargingEffect != null)
            Engine.FreezeSprites(player, Door, chargingEffect);
        else
            Engine.FreezeSprites(player, Door);

        player.Animating = false;
        player.InputLocked = true;

        var topLeft = Origin - (128, 176);
        Engine.Camera.MoveToOrigin(topLeft + (128, 128), (0, CAMERA_BOOS_DOOR_CROSSING_SMOOTH_SPEED));
        Engine.CameraConstraintsOrigin = topLeft;
        Engine.CameraConstraintsBox = new Box(topLeft, Vector.NULL_VECTOR, SCREEN_SIZE);
        Door.BeginCrossing();
    }

    internal void OnDoorClosed()
    {
        var player = Engine.Player;
        player.Animating = true;
        player.StopBossDoorCrossing();
        player.Blinking = false;
        Engine.UnfreezeSprites();
        Engine.Camera.NoConstraints = false;
        Engine.Camera.FocusOn = player;
    }

    internal void OnPlayerWalkingEnd()
    {
        Engine.Player.Direction = Direction.RIGHT;
        if (!returning) Engine.StartSigmaBossBattle();
    }

    public override FixedSingle GetGravity() => 0;

    // The final room is sealed and flat. Keep the launch, wall and
    // conversion coordinates independent of the foreground hatch tiles.
    protected override void DoPhysics() { }

    private void OnStartPreIntroducing(EntityState state, EntityState lastState)
    {
        introducingCounter = 12;
        Visible = false;
        Origin = (208, -18);
        Direction = Direction.LEFT;
    }

    private void OnPreIntroducing(EntityState state, long frameCounter)
    {
        if (!returning && frameCounter < 16) return;
        if (Origin.Y < 174)
        {
            Origin += (0, 16);
            Visible = true;
        }
        else if (--introducingCounter > 0)
            Origin -= (0, introducingCounter * 16);
        else
        {
            // $88:C515 / C611. Both entrances hold the last descent pose.
            State = JediSigmaState.DIALOGUE;
            X1CapsuleDialogueHUD.TryOpenFortressMessage((byte)(returning ? 0x13 : 0x12), out panel);
            return;
        }

        if (dog?.Target is { } companion)
        {
            companion.Visible = true;
            companion.Origin = Origin + (-16, 17);
        }
    }

    private void OnDialogue(EntityState state, long frameCounter)
    {
        if (panel?.Target is { Alive: true, MarkedToRemove: false }) return;
        panel = null;
        State = returning ? JediSigmaState.INTRODUCING : JediSigmaState.WAITING;
    }

    private void OnReturning(EntityState state, long frameCounter)
    {
        // $88:C59F. The return walk runs concurrently with both waits.
        if (frameCounter == 119 && ENABLE_OST && !Engine.PlayNativeMusic(OriginalGame.X1, 0x23))
            Engine.PlaySigmaBossIntroOST();
        if (frameCounter >= 139) State = JediSigmaState.PRE_INTRODUCING;
    }

    private void OnWaiting(EntityState state, long frameCounter)
    {
        if (frameCounter < 14) Origin -= (0, 16);
        if (frameCounter == 14)
        {
            Visible = false;
            dog.Target.BeginHowl();
        }
    }

    internal void ResumeAfterVelguarder()
    {
        dog = null;
        returning = true;
        Engine.SelectSigmaPhase(this);
        Door.BeginApproach();
        // The parent is already waiting, so use a separate countdown.
        State = JediSigmaState.RETURNING;
    }

    private void OnStartIntroducing(EntityState state, EntityState lastState)
    {
        Visible = true;
        Cape.Spawn();
    }

    private void OnIntroducing(EntityState state, long frameCounter)
    {
        if (releaseDelay > 0 && --releaseDelay == 0)
        {
            OnStartBattle();
            return;
        }
        if (frameCounter != FRAMES_TO_START_FILL_HP) return;
        Cape.Kill();
        cape = null;
        StartHealthFilling();
    }

    private void OnStartIdle(EntityState state, EntityState lastState)
    {
        Velocity = Vector.NULL_VECTOR;
        FaceToPlayer();
    }

    private void OnIdle(EntityState state, long frameCounter)
    {
        if (firstAttack)
        {
            firstAttack = false;
            State = JediSigmaState.ATTACKING;
        }
        else if (frameCounter >= 30)
            ChooseAction();
    }

    private void ChooseAction()
    {
        FaceToPlayer();
        var target = Engine.Player.Origin;
        if (target.X < 64)
        {
            State = JediSigmaState.WALL_JUMPING;
            return;
        }
        // $86:D7A9. The weights depend on height and horizontal distance.
        bool near = (target.X - Origin.X).Abs < 80;
        (int approach, int wall) = (near, target.Y > 168) switch
        {
            (true, true) => (2, 6),
            (true, false) => (7, 9),
            (false, true) => (6, 1),
            _ => (5, 9)
        };
        int roll = Engine.RNG.NextValue(16);
        State = roll < approach ? JediSigmaState.ATTACKING :
            roll < approach + wall ? JediSigmaState.WALL_JUMPING : JediSigmaState.SHOOTING;
    }

    private void Recover()
    {
        Velocity = Vector.NULL_VECTOR;
        State = Engine.RNG.NextValue(16) < 6 ? JediSigmaState.IDLE : JediSigmaState.DEFENDING;
    }

    private void OnDefending(EntityState state, long frameCounter)
    {
        if (frameCounter >= 59) ChooseAction();
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (State == JediSigmaState.DEFENDING && attacker is Weapons.Weapon shot &&
            (shot.Origin.X - Origin.X) * Direction.GetHorizontalSignal() >= -16)
        {
            shot.Reflect();
            damage = 0;
            return false;
        }
        return base.OnTakeDamage(attacker, ref damage);
    }

    private void OnStartAttacking(EntityState state, EntityState lastState)
    {
        FaceToPlayer();
        Velocity = Vector.NULL_VECTOR;
        remaining = ((Engine.Player.Origin.X - Origin.X).Abs.Floor() + 48) / 4;
    }

    internal static bool InSlashRange(int forward, int dy, bool dash) =>
        forward is >= 5 and <= 43 && dy >= -36 && dy <= (dash ? 28 : 40);

    private void OnAttacking(EntityState state, long frameCounter)
    {
        if (frameCounter < 17) return;
        int sign = Direction.GetHorizontalSignal();
        Velocity = (ATTACKING_SPEED * sign, 0);
        Origin = ((Origin.X + Velocity.X).Clamp(24, 232), 175);
        var player = Engine.Player;
        int dx = (player.Origin.X.Floor() - Origin.X.Floor()) * sign;
        int dy = player.Origin.Y.Floor() - Origin.Y.Floor();
        if (InSlashRange(dx, dy, player.Dashing))
            State = JediSigmaState.SLASHING;
        else if (--remaining <= 0 || Origin.X <= 24 || Origin.X >= 232)
            Recover();
    }

    private void OnStartSlashing(EntityState state, EntityState lastState) => Velocity = Vector.NULL_VECTOR;

    private void OnSlashing(EntityState state, long frameCounter)
    {
        if (frameCounter == 5)
        {
            var slash = Engine.Entities.Create<JediSigmaSlash>().Target;
            slash.OwnerBoss = this;
            slash.Direction = Direction;
            slash.Origin = Origin + (SLASH_OFFSET_X * Direction.GetHorizontalSignal(), SLASH_OFFSET_Y);
            slash.Spawn();
        }
        if (frameCounter >= 42) Recover();
    }

    private void OnShooting(EntityState state, long frameCounter)
    {
        // The firing action issues five $2D requests. $86:EE37 supplies signed 8.8 rates.
        if (frameCounter == 0) FaceToPlayer();
        if (frameCounter is >= 31 and <= 79 && (frameCounter - 31) % 12 == 0)
        {
            (int vx, int vy) = ((frameCounter - 31) / 12) switch
            {
                0 => (1228, 1636), 1 => (1444, 1444), 2 => (1636, 1228),
                3 => (1828, 912), _ => (1984, 496)
            };
            Launch("JediSigma", "Shot", Origin + (0, -20), vx * Direction.GetHorizontalSignal(), vy,
                3, 64, 8, 4, "JediSigmaPalette");
        }
        if (frameCounter >= 82) State = JediSigmaState.POST_SHOOTING;
    }

    private void OnPostShooting(EntityState state, long frameCounter)
    {
        if (frameCounter >= 17) Recover();
    }

    private void OnWallJumping(EntityState state, long frameCounter)
    {
        if (frameCounter == 0)
        {
            Direction = Origin.X < 128 ? Direction.RIGHT : Direction.LEFT;
            Velocity = (Direction.GetHorizontalSignal() * 5, -8);
        }
        Velocity += (0, FixedSingle.FromSubpixels(80));
        Origin += Velocity;
        if (Origin.X < 24 || Origin.X > 232)
        {
            Direction = Origin.X < 24 ? Direction.RIGHT : Direction.LEFT;
            Origin = (Origin.X < 24 ? 24 : 232, Origin.Y);
            Velocity = (-Velocity.X, Velocity.Y);
        }
        if (Origin.Y >= 175 && Velocity.Y > 0)
        {
            Origin = (Origin.X, 175);
            Recover();
        }
    }

    // $88:CA36 runs the same $84:A66D sequence as the stage bosses.
    // At step $14 the room worker can install the next body under the fade.
    protected internal override bool UseX1DefeatSequence => true;

    protected override void OnX1DefeatBody(bool holding, bool submit)
    {
        if (holding || ExplodingFrameCounter != 316) return;
        var wolf = Engine.CreateBoss<WolfSigma>((128, 62)).Target;
        Engine.SelectSigmaPhase(wolf);
        wolf.Spawn();
    }

    // The shared explosion releases the room to the next form, not stage clear.
    protected override void NotifyDefeated() { }

    protected override void OnPlayBossBattleOST()
    {
        if (ENABLE_OST && !Engine.PlayNativeMusic(OriginalGame.X1, 0x2A))
            Engine.PlayJediSigmaBatleOST();
    }

    protected override Box GetHitbox()
    {
        return HITBOX;
    }

    protected override Box GetCollisionBox()
    {
        return COLLISION_BOX;
    }

    protected override FixedSingle GetCollisionBoxLegsHeight()
    {
        return COLLISION_BOX_LEGS_HEIGHT;
    }

    // The event's (128,176) is the hatch trigger, not an entrance pose.
    protected override bool RestorePropertyOnSpawn(string name) =>
        name != nameof(Origin) && base.RestorePropertyOnSpawn(name);

    protected override void OnSpawn()
    {
        base.OnSpawn();

        CanGoOutOfMapBounds = true;
        CheckCollisionWithWorld = false;
        CheckCollisionWithSolidSprites = false;
        ContactDamage = 0;
        HitResponse = HitResponse.IGNORE;
        LockPlayerOnDefeat = false;
        InvincibilityFrames = 60;
        returning = false;
        panel = null;
        releaseDelay = 0;
        if (ENABLE_OST && !Engine.PlayNativeMusic(OriginalGame.X1, 0x2E))
            Engine.PlayBossIntroOST();
        dog = Engine.Entities.Create<GuardDog>();
        dog.Target.Handler = this;
        dog.Target.Origin = (192, -1);
        dog.Target.Visible = false;
        Engine.SelectSigmaPhase(dog.Target);
        dog.Target.Spawn();
        Visible = false;

        Velocity = Vector.NULL_VECTOR;
        State = JediSigmaState.PRE_INTRODUCING;

        firstAttack = true;
    }

    protected override void OnDeath()
    {
        Door?.Kill();

        base.OnDeath();
    }

    protected override void OnHealthFilled() => releaseDelay = 30;

    protected override void OnStartBattle()
    {
        base.OnStartBattle();

        ContactDamage = CONTACT_DAMAGE;
        State = JediSigmaState.IDLE;
    }

    protected override void OnDying()
    {
        HoldForTransition();
        Engine.Player.Blinking = false;
        State = JediSigmaState.DYING;
    }
}
