using XSharp.Enemies.X2;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies;

public enum ScriverState
{
    IDLE = 0,
    JUMPING = 1,
    LANDING = 2,
    DRILLING = 3,
    END_DRILLING = 4
}

/// <summary>Read-only native controller diagnostics for replay comparison and editor inspection.</summary>
public readonly record struct ScriverOriginalState(byte Mode, byte Substate, byte IdleTimer, byte FacingClock,
    byte CanFace, bool FacingRight, bool DrillTipContact, ushort CollisionDefinition, short VelocityX, short VelocityY,
    byte AnimationRemaining, byte AnimationFlags, byte AnimationFrame, ushort AnimationScript);

/// <summary>
/// X2 Scriver content. The original controller owns simulation timing; the old FSM
/// remains available for loading legacy demos and explicit compatibility use.
/// </summary>
public class Scriver : Enemy, IFSMEntity<ScriverState>, XSharp.Enemies.X2.IX2PlacedEnemy
{
    // $07:9055 selects resistance row1; its Crystal Hunter column is01.
    public override bool CanBeCrystallized => true;
    #region StaticFields
    public static readonly Color[] SCRIVER_PALETTE =
    [
        Color.Transparent, // 0
        new Color(48, 40, 96, 255), // 1
        new Color(72, 64, 144, 255), // 2
        new Color(112, 104, 224, 255), // 3
        new Color(176, 168, 248, 255), // 4
        new Color(112, 64, 40, 255), // 5
        new Color(168, 104, 56, 255), // 6
        new Color(192, 152, 80, 255), // 7
        new Color(224, 216, 128, 255), // 8
        new Color(16, 128, 80, 255), // 9
        new Color(32, 160, 136, 255), // 10
        new Color(40, 240, 192, 255), // 11
        new Color(72, 80, 72, 255), // 12
        new Color(128, 136, 128, 255), // 13
        new Color(200, 208, 200, 255), // 14
        new Color(32, 32, 32, 255) // 15
    ];

    public static readonly FixedSingle SCRIVER_START_JUMP_OFFSET_X = 10;
    public static readonly FixedSingle SCRIVER_START_JUMP_OFFSET_Y = -6;
    public static readonly FixedSingle SCRIVER_JUMP_VELOCITY_X = 384 / 256.0;
    public static readonly FixedSingle SCRIVER_JUMP_VELOCITY_Y = -1280 / 256.0;
    public const int SCRIVER_HEALTH = 4;
    public static readonly FixedSingle SCRIVER_CONTACT_DAMAGE = 2;
    public static readonly Box SCRIVER_HITBOX = ((-2, 0), (-16, -12), (16, 12));
    public static readonly Box SCRIVER_DRILLING_HITBOX = ((8, 0), (-24, -12), (24, 12));
    public static readonly Box SCRIVER_COLLISION_BOX = ((-2, 0), (-9, -12), (9, 12));
    public static readonly FixedSingle SCRIVER_COLLISION_BOX_LEGS_HEIGHT = 6;
    #endregion

    #region Precache
    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<Items.SmallHealthRecover>();
        Engine.PrecacheEntityAssets<Items.BigHealthRecover>();
        var palette = Engine.PrecachePalette("scriverPalette", SCRIVER_PALETTE);
        var spriteSheet = Engine.CreateSpriteSheet("Scriver", true, true);

        spriteSheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource(typeof(Scriver).Assembly, "Sprites.Enemies.X2.scriver.png");
        spriteSheet.CurrentPalette = palette;

        var sequence = spriteSheet.AddFrameSquence("Idle");
        sequence.OriginOffset = -SCRIVER_HITBOX.Origin - SCRIVER_HITBOX.Mins;
        sequence.Hitbox = SCRIVER_HITBOX;
        sequence.AddFrame(-5, 6, 4, 4, 35, 30, 1, true);

        sequence = spriteSheet.AddFrameSquence("Jumping");
        sequence.OriginOffset = -SCRIVER_HITBOX.Origin - SCRIVER_HITBOX.Mins;
        sequence.Hitbox = SCRIVER_HITBOX;
        sequence.AddFrame(-3, 6, 40, 4, 37, 30, 5);
        sequence.AddFrame(-7, 6, 78, 4, 35, 30, 5);
        sequence.AddFrame(4, -3, 115, 4, 43, 30, 1, true);

        sequence = spriteSheet.AddFrameSquence("Landing");
        sequence.OriginOffset = -SCRIVER_HITBOX.Origin - SCRIVER_HITBOX.Mins;
        sequence.Hitbox = SCRIVER_HITBOX;
        sequence.AddFrame(-3, 6, 40, 4, 37, 30, 5);

        sequence = spriteSheet.AddFrameSquence("Drilling");
        sequence.OriginOffset = -SCRIVER_DRILLING_HITBOX.Origin - SCRIVER_DRILLING_HITBOX.Mins;
        sequence.Hitbox = SCRIVER_DRILLING_HITBOX;
        sequence.AddFrame(-3, 1, 160, 36, 40, 25, 4);
        sequence.AddFrame(-3, 0, 160, 10, 48, 24, 2, true); // 0, 1
        sequence.AddFrame(-4, 1, 209, 9, 46, 25, 2); // 2, 3
        sequence.AddFrame(-4, 0, 256, 10, 48, 24, 2); // 4, 5
        sequence.AddFrame(-4, 1, 305, 9, 46, 25, 2); // 6, 7

        sequence = spriteSheet.AddFrameSquence("EndDrilling");
        sequence.OriginOffset = -SCRIVER_DRILLING_HITBOX.Origin - SCRIVER_DRILLING_HITBOX.Mins;
        sequence.Hitbox = SCRIVER_DRILLING_HITBOX;
        sequence.AddFrame(-4, 0, 256, 10, 48, 24, 14);
        sequence.AddFrame(-4, 0, 209, 37, 41, 24, 7);

        spriteSheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource(typeof(Scriver).Assembly, "Sprites.Enemies.X2.scriver-native.png");
        sequence = spriteSheet.AddFrameSquence("Original");
        foreach (var frame in ScriverSpriteFrames.Frames)
            sequence.AddFrame(frame.OriginX, frame.OriginY, frame.Left, frame.Top, frame.Width, frame.Height);

        spriteSheet.ReleaseCurrentTexture();
    }
    #endregion

    private bool jumping;
    private int jumpCounter;
    private ScriverControl control = new();
    private bool nativeMotion;
    private bool checkingOriginalWeapons;

    public bool UseOriginalControl { get; set; } = true;
    public bool FacesRight { get; set; }
    public bool WaitForProximity
    {
        get; set;
    }
    public ushort PlacementX
    {
        get; private set;
    }
    public ushort PlacementY
    {
        get; private set;
    }
    Sprite XSharp.Enemies.X2.IX2PlacedEnemy.Actor => this;
    bool XSharp.Enemies.X2.IX2PlacedEnemy.UsesNativeStreaming => UseOriginalControl;
    public ushort NativeSlotAddress
    {
        get; private set;
    }
    public override int ControllerPriority => !UseOriginalControl || NativeSlotAddress == 0 ? 0 :
        (NativeSlotAddress - 0xD18) / 64;
    void XSharp.Enemies.X2.IX2PlacedEnemy.AssignNativeSlot(SnesObjectSlot slot)
    {
        NativeSlotAddress = slot.Address;
        // Camera admission writes integer Y and X only ($00:DD69..6F, $DD81..88).
        if (slot.Address != 0) Origin = slot.ApplyFractions(Origin);
    }

    public byte OriginalMode => (byte) control.Mode;
    public byte OriginalSubstate => control.Substate;
    public ScriverOriginalState OriginalState => new((byte) control.Mode, control.Substate, control.IdleTimer,
        control.FacingClock, control.CanFace, control.FacingRight, control.DrillTipContact, control.CollisionDefinition,
        control.VelocityX, control.VelocityY, control.Animation.Remaining, control.Animation.Flags,
        control.Animation.Frame, control.Animation.ScriptAddress);

    protected override bool HasProximityPlacement => base.HasProximityPlacement || UseOriginalControl;

    public override bool IsInSpawnArea(VectorKind kind)
    {
        return !UseOriginalControl && base.IsInSpawnArea(kind);
    }

    public override void Place(bool respawnable = true, Direction spawnOnlyOnDirection = Direction.BOTH)
    {
        PlacementX = (ushort) Origin.X.Floor();
        PlacementY = (ushort) Origin.Y.Floor();
        base.Place(respawnable, spawnOnlyOnDirection);
        if (UseOriginalControl)
            SpawnOnNear = XSharp.Enemies.X2.X2ActorDispatcher.SharesCameraScan(Engine);
    }

    public ScriverState State
    {
        get => GetState<ScriverState>();
        set => SetState(value);
    }

    public Scriver()
    {
    }

    protected override void OnCreate()
    {
        base.OnCreate();

        SpriteSheetName = "Scriver";
        PaletteName = "scriverPalette";
        SpawnFacedToPlayer = false;

        SetAnimationNames("Idle", "Jumping", "Landing", "Drilling", "EndDrilling", "Original");

        SetupStateArray<ScriverState>();
        RegisterState(ScriverState.IDLE, OnIdle, "Idle");
        RegisterState(ScriverState.JUMPING, OnJumping, "Jumping");
        RegisterState(ScriverState.LANDING, OnLanding, "Landing");
        RegisterState(ScriverState.DRILLING, OnDrilling, "Drilling");
        RegisterState(ScriverState.END_DRILLING, OnEndDrilling, "EndDrilling");
    }

    private void OnIdle(EntityState state, long frameCounter)
    {
        if (Landed && Engine.Player != null)
        {
            if (frameCounter >= 12)
            {
                FaceToPlayer();

                if ((Engine.Player.Origin.X - Origin.X).Abs <= 50 && (Engine.Player.Origin.Y - Origin.Y).Abs <= 24)
                    State = ScriverState.DRILLING;
            }

            if (frameCounter >= 40 && State != ScriverState.DRILLING)
            {
                State = ScriverState.JUMPING;
                jumpCounter = 0;
            }
        }
    }

    private void OnJumping(EntityState state, long frameCounter)
    {
        if (frameCounter < 10)
        {
            Velocity = Vector.NULL_VECTOR;
        }
        else if (frameCounter == 10)
        {
            Velocity = (Direction == Direction.RIGHT ? SCRIVER_START_JUMP_OFFSET_X : -SCRIVER_START_JUMP_OFFSET_X, SCRIVER_START_JUMP_OFFSET_Y);
            jumping = true;
        }
        else if (frameCounter == 11)
        {
            Velocity = (Direction == Direction.RIGHT ? SCRIVER_JUMP_VELOCITY_X : -SCRIVER_JUMP_VELOCITY_X, SCRIVER_JUMP_VELOCITY_Y);
        }
        else
        {
            if (jumping && Landed)
            {
                jumpCounter++;
                jumping = false;
                Velocity = Vector.NULL_VECTOR;
                State = ScriverState.LANDING;
            }
            else if (!jumping || Velocity.Y < 0 && (BlockedLeft || BlockedRight || BlockedUp))
            {
                Velocity = Vector.NULL_VECTOR;
            }
        }
    }

    private void OnLanding(EntityState state, long frameCounter)
    {
        if (frameCounter >= 12)
            State = jumpCounter >= 2 ? ScriverState.IDLE : ScriverState.JUMPING;
    }

    private void OnDrilling(EntityState state, long frameCounter)
    {
        long frame = (frameCounter - 4) % 8;
        if (frame == 6 && (Engine.Player.Origin.X - Origin.X).Abs > 50)
            State = ScriverState.END_DRILLING;
        else
            FaceToPlayer();
    }

    private void OnEndDrilling(EntityState state, long frameCounter)
    {
        if (frameCounter >= 21)
            State = ScriverState.IDLE;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        jumping = false;
        jumpCounter = 0;
        KillOnOffscreen = !UseOriginalControl;

        Health = SCRIVER_HEALTH;
        ContactDamage = SCRIVER_CONTACT_DAMAGE;
        CollisionData = CollisionData.NONE;

        NothingDropOdd = 950; // 95%
        SmallHealthDropOdd = 30; // 3%
        BigHealthDropOdd = 15; // 1.5%
        SmallAmmoDropOdd = 0;
        BigAmmoDropOdd = 0;
        LifeUpDropOdd = 5; // 0.5%

        if (UseOriginalControl)
        {
            DefaultDirection = Direction.LEFT;
            Direction = FacesRight ? Direction.RIGHT : Direction.LEFT;
            // $07:907F/$9081 clear both fractions on the first dispatch.
            if (NativeSlotAddress != 0) Origin = Origin.RoundToFloor();
            control.Reset((ushort) Origin.X.Floor(), FacesRight, WaitForProximity);
            nativeMotion = false;
            OriginalDropKind = 0;
            Animating = false;
            Velocity = Vector.NULL_VECTOR;
            SyncOriginalControl();
        }
        else
            State = ScriverState.IDLE;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (!UseOriginalControl || FrameCounter == 0)
            return; // $9051 initializes without running $92F5.
        var player = Engine.Player;
        bool checkCameraBounds = control.ChecksCameraBounds;
        int playerX = player?.Origin.X.Floor() ?? 0, playerY = (player?.Origin.Y.Floor() ?? -1) + 1;
        var action = control.Step(Origin.X.Floor(), Origin.Y.Floor(), playerX, playerY,
            player != null && player.Alive, TouchesPlayer);
        Origin += new Vector(action.OffsetX, action.OffsetY);
        nativeMotion = action.Move;
        SyncOriginalControl();
        DoPhysics();
        // The native state routine culls after motion, before common facing,
        // damage and rendering. Camera still contains the preceding update.
        if (checkCameraBounds && XSharp.Enemies.X2.X2ActorCulling.IsOutsideCamera(
            Origin.X.Floor(), Origin.Y.Floor(), Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor()))
        {
            Kill();
            return;
        }
        // $08:D79A tests the updated actor against already dispatched weapons.
        // Automatic weapon touch callbacks occur earlier in the engine update.
        checkingOriginalWeapons = true;
        try
        {
            foreach (var weapon in Engine.Entities.OfType<Weapon>())
                if (weapon.Alive && !weapon.MarkedToRemove && weapon.Shooter == player && weapon.Damage > 0 &&
                    weapon.CanHit(this))
                {
                    weapon.Hit(this);
                    break;
                }
        }
        finally { checkingOriginalWeapons = false; }

        bool TouchesPlayer(ushort definition)
        {
            if (player == null)
                return false;
            int cx = definition == 0xC14D ? -24 : -31;
            if (control.FacingRight)
                cx = -cx;
            int cy = definition == 0xC14D ? -6 : 0;
            int halfWidth = definition == 0xC14D ? 24 : 1, halfHeight = definition == 0xC14D ? 18 : 3;
            var box = player.Hitbox.RoundOriginToFloor();
            return System.Math.Abs(Origin.X.Floor() + cx - box.Center.X.Floor()) < halfWidth + box.Width.Floor() / 2 &&
                System.Math.Abs(Origin.Y.Floor() + cy - box.Center.Y.Floor() - 1) < halfHeight + box.Height.Floor() / 2;
        }
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X2CommonDamage.Resolve(X2CommonDamage.ClassOne, attacker, damage) ?? base.GetWeaponDamage(attacker, damage);

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (UseOriginalControl && attacker is Weapon && !checkingOriginalWeapons)
            return false;
        return base.OnTakeDamage(attacker, ref damage);
    }

    protected override void OnBroke()
    {
        if (!UseOriginalControl)
        {
            base.OnBroke();
            return;
        }
        var dispatcher = Engine.Entities.OfType<XSharp.Enemies.X2.X2ActorDispatcher>().Single();
        dispatcher.SpawnExplosion(Origin);
        dispatcher.QueueScriverFragments(Origin, Direction);
        OriginalDropKind = XSharp.Enemies.X2.X2RowFourDrop.Spawn(Engine, Origin);
    }

    public byte OriginalDropKind
    {
        get; private set;
    }

    protected override void OnDeath()
    {
        if (UseOriginalControl)
            Engine.Entities.OfType<XSharp.Enemies.X2.X2ActorDispatcher>().Single().ReleaseEnemySlot(this);
        base.OnDeath();
    }

    private void SyncOriginalControl()
    {
        Direction = control.FacingRight ? Direction.RIGHT : Direction.LEFT;
        Velocity = new Vector(FixedSingle.FromSubpixels(control.VelocityX), FixedSingle.FromSubpixels(-control.VelocityY));
        SetCurrentAnimationByName("Original", control.Animation.Frame);
        Animating = false;
    }

    protected override void DoPhysics()
    {
        if (!UseOriginalControl)
        {
            base.DoPhysics();
            return;
        }
        if (!nativeMotion)
            return;
        nativeMotion = false;
        var motion = XSharp.Enemies.X2.X2ActorMotion.Step(Origin, control.VelocityX, control.VelocityY,
            control.FacingRight, control.FollowFloor, (x, y) =>
                (byte) (Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE));
        Origin = motion.Origin;
        control.CompleteMotion(Origin.X.Floor(), Engine.Player?.Origin.X.Floor() ?? 0,
            motion.VelocityX, motion.VelocityY, motion.Contacts);
        SyncOriginalControl();
    }

    protected override FixedSingle GetCollisionBoxLegsHeight()
    {
        return SCRIVER_COLLISION_BOX_LEGS_HEIGHT;
    }

    protected override Box GetCollisionBox()
    {
        return SCRIVER_COLLISION_BOX;
    }

    protected override Box GetHitbox()
    {
        return UseOriginalControl ? (control.CollisionDefinition == 0xC157 ? SCRIVER_DRILLING_HITBOX : SCRIVER_HITBOX).Mirror(Vector.NULL_VECTOR) :
            State == ScriverState.DRILLING ? SCRIVER_DRILLING_HITBOX : SCRIVER_HITBOX;
    }
}
