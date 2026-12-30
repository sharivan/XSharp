using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Enemies.TurnCannon;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

public enum HoverPlatformState
{
    MOVING = 0,
    TURNING = 1
}

public class HoverPlatform : Sprite, IFSMEntity<HoverPlatformState>, IControllable
{
    #region StaticFields
    public static readonly Box HITBOX = ((0, 0), (-16, -11), (16, 11));
    public static readonly Box COLLISION_BOX = ((0, 0), (-16, -4), (16, 4));
    public static readonly FixedSingle SPEED = 384 / 256.0;
    public const int FRAMES_TO_MOVE_AFTER_TURNING = 66;
    #endregion

    #region Precache
    [Precache]
    internal static void Precache()
    {
        Engine.CallPrecacheAction<TurnCannon>();
        PrecacheDeck();
    }

    internal const string Sheet = "HoverPlatform";

    internal static void PrecacheDeck()
    {
        if (Engine.GetSpriteSheetByName(Sheet) != null) return;
        var spriteSheet = Engine.CreateSpriteSheet(Sheet, true, true);
        spriteSheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource("Sprites.Objects.Hover Platform.png");

        var sequence = spriteSheet.AddFrameSquence("Moving");
        sequence.OriginOffset = -HITBOX.Origin - HITBOX.Mins;
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(0, 0, 4, 13, 32, 22, 2, true);
        sequence.AddFrame(0, 0, 54, 14, 32, 22, 1);
        sequence.AddFrame(0, 0, 104, 13, 32, 22, 2);
        sequence.AddFrame(0, 0, 154, 14, 32, 22, 1);

        spriteSheet.ReleaseCurrentTexture();
    }
    #endregion

    private EntityReference<TurnCannon> turnCannon;

    public HoverPlatformState State
    {
        get => GetState<HoverPlatformState>();
        set => SetState(value);
    }

    public bool HasTurnCannon
    {
        get;
        set;
    } = false;

    public bool Paused
    {
        get;
        set;
    } = false;

    public TurnCannon TurnCannon => turnCannon;

    public HoverPlatform()
    {
    }

    private void CheckTurnCannon()
    {
        if (!HasTurnCannon && turnCannon is not null)
        {
            TurnCannon?.Kill();
            turnCannon = null;
        }
        else if (HasTurnCannon && turnCannon is null)
        {
            if (NativeMotion && !EnemySlots.Pool.HasFree)
                return;
            turnCannon = Engine.Entities.Create<TurnCannon>(new
            {
                Parent = this
            });
            TurnCannon.Origin = Origin - (0, 17);
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();

        SpriteSheetName = Sheet;
        KillOnOffscreen = true;
        MirrorAnimationFromDirection = false;

        SetAnimationNames("Moving");

        SetupStateArray<HoverPlatformState>();
        RegisterState(HoverPlatformState.MOVING, OnMoving, "Moving");
        RegisterState(HoverPlatformState.TURNING, OnTurning, "Moving");

        if (!UseX1CameraEventSlot)
            CheckTurnCannon();
    }

    private void OnMoving(EntityState state, long frameCounter)
    {
        if (NativeMotion)
        {
            pausedAtDispatch = Paused;
            Velocity = (SPEED * Direction.GetHorizontalSignal(), 0);
            return;
        }
        if (Direction == Direction.LEFT && BlockedLeft || Direction == Direction.RIGHT && BlockedRight)
        {
            Velocity = Vector.NULL_VECTOR;
            State = HoverPlatformState.TURNING;
        }
        else
        {
            Velocity = Paused ? Vector.NULL_VECTOR : (SPEED * Direction.GetHorizontalSignal(), 0);
        }
    }

    private void OnTurning(EntityState state, long frameCounter)
    {
        if (NativeMotion)
        {
            pausedAtDispatch = true;
            if (frameCounter >= 63)
                State = HoverPlatformState.MOVING;
            return;
        }
        Velocity = Vector.NULL_VECTOR;

        if (frameCounter >= FRAMES_TO_MOVE_AFTER_TURNING)
        {
            Direction = Direction.Oposite();
            State = HoverPlatformState.MOVING;
        }
    }

    public void Pause()
    {
        Paused = true;
    }

    public void Resume()
    {
        Paused = false;
    }

    protected override Box GetHitbox()
    {
        return HITBOX;
    }

    public override FixedSingle GetGravity()
    {
        return 0;
    }

    public override void Spawn()
    {
        base.Spawn();
        if (NativeMotion && Spawning)
            Velocity = EnemySlots.RetainedVelocity(this);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        CheckCollisionWithWorld = true;
        CollisionData = CollisionData.SOLID;

        CheckTurnCannon();
        if (NativeMotion)
        {
            pausedAtDispatch = Paused = false;
            X1ObjectSlotResources.Initialize(this);
            if (TurnCannon is { } cannon && EnemySlots.TryReserveUntilDeath(cannon, out var child))
            {
                cannon.CameraEventSlotAddress = child.Address;
                cannon.Origin = child.ApplyFractions(PixelOrigin - (0, 17));
                cannon.DefaultDirection = Direction.Oposite();
                cannon.Spawn();
            }
        }
        else
            TurnCannon?.Spawn();

        State = HoverPlatformState.MOVING;
    }

    private bool NativeMotion => CameraEventSlotAddress != 0 && UseX1CameraEventSlot;

    [XSharp.Serialization.NamedSnapshotOnly]
    private bool pausedAtDispatch;

    private SnesObjectPoolController EnemySlots => SnesObjectPoolController.GetOrCreate(Engine, 0x0E68, 64, 15);

    protected override void DoPhysics()
    {
        if (!NativeMotion)
        {
            base.DoPhysics();
            return;
        }

        // $87:97B0 initializes the speed. Translation first runs on the
        // following call to $87:97F7, before the cannon can pause its base.
        if (FrameCounter <= 1 || pausedAtDispatch)
            return;

        var pool = EnemySlots.Pool;
        var before = PixelOrigin;
        var player = Engine.Player;
        var playerBefore = player?.Origin;
        var wanted = Origin.X + Velocity.X;
        int pixels = wanted.Floor() - before.X.Floor();
        var velocity = Velocity;
        Velocity = (pixels, 0);
        base.DoPhysics();

        // $84:91BE resolves integer wall contact and leaves the low byte.
        bool blocked = PixelOrigin.X != wanted.Floor();
        Origin = (PixelOrigin.X + (wanted - wanted.Floor()), Origin.Y);
        Velocity = velocity;

        // $84:AB81 tests the *previous* support bit before clearing it.
        // A just-allocated record can still hold the preceding owner's bit.
        // Use whole pixels only and never carry a rider twice.
        if (FrameCounter == 2 && pool.TryGetOwnedSlot(Index, out var slot) && slot.Address == CameraEventSlotAddress &&
            pool.ReadRetainedByte(Index, 0x2C) != 0)
        {
            pool.WriteRetainedByte(Index, 0x2C, 0);
            if (player is { Alive: true, Dying: false, NoClip: false } && player.Origin == playerBefore && !player.HasFloorContact)
                player.Origin += PixelOrigin - before;
        }

        // $87:9849..98BD immediately reverses a mounted platform. Only
        // an empty platform enters the timed turn state.
        if (blocked || DefaultDirection == Direction.LEFT && (PixelOrigin.X - ProximitySpawnOrigin.X).Abs >= 48)
        {
            Direction = Direction.Oposite();
            Velocity = (SPEED * Direction.GetHorizontalSignal(), 0);
            if (TurnCannon is { Alive: true } mounted)
                X1ObjectSlotResources.SetMountedFacing(mounted, Direction);
            else
                State = HoverPlatformState.TURNING;
        }

        if (TurnCannon is { Alive: true } cannon && pool.TryGetOwnedSlot(cannon.Index, out var mount))
        {
            cannon.Origin = mount.ApplyFractions(PixelOrigin - (0, 17));
            cannon.Direction = Direction.Oposite();
        }
    }

    protected override void OnDeath()
    {
        TurnCannon?.Kill();
        turnCannon = null;

        base.OnDeath();
    }
}