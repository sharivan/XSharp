using XSharp.Engine.Collision;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.AxeMax;

public enum AxeMaxTrunkState
{
    IDLE = 0,
    RISING = 1,
    THROWN = 2
}

public class AxeMaxTrunk : Sprite, IFSMEntity<AxeMaxTrunkState>
{
    #region StaticFields
    public static readonly Box IDLE_HITBOX = ((0, 0), (-13, -11), (13, 5));

    public static readonly FixedSingle SPEED = 768 / 256.0;
    #endregion

    #region Precache
    [Precache]
    internal static void Precache()
    {
        Engine.CallPrecacheAction<AxeMax>();
    }
    #endregion

    private EntityReference<AxeMaxTrunkBase> trunkBase;
    private EntityReference<AxeMaxTrunkHurtbox> hurtbox;
    private bool? initiallyStacked;

    [XSharp.Serialization.NamedSnapshotOnly]
    private bool waitingForLaunch;
    [field: XSharp.Serialization.NamedSnapshotOnly]
    internal bool Settling { get; private set; }
    private bool OriginalPile => TrunkBase?.AxeMax?.DeferPile == true;
    public override int ControllerPriority => OriginalPile ? AxeMaxTrunkBase.ProjectilePriority(this) : base.ControllerPriority;


    public AxeMaxTrunkBase TrunkBase
    {
        get => trunkBase;
        internal set => trunkBase = value;
    }

    public AxeMaxTrunkHurtbox Hurtbox => hurtbox;

    public AxeMaxTrunkState State
    {
        get => GetState<AxeMaxTrunkState>();
        set => SetState(value);
    }

    [field: XSharp.Serialization.NamedSnapshotOnly]
    internal byte DisplayQueue { get; private set; } = 4;

    private void SelectQueue(byte queue)
    {
        if (DisplayQueue == queue) return;
        DisplayQueue = queue;
        Engine.RefreshObjectOrder(this);
    }

    public int TrunkIndex
    {
        get;
        internal set;
    }

    public bool Rising => State == AxeMaxTrunkState.RISING;

    public bool Idle => State == AxeMaxTrunkState.IDLE;

    public bool Thrown => State == AxeMaxTrunkState.THROWN;

    public bool Ready => Idle && !Settling && TrunkIndex >= 0 &&
        PixelOrigin.Y == TrunkBase.GetTrunkPositionFromIndex(TrunkIndex).Y && (OriginalPile || Landed);

    public AxeMaxTrunk()
    {
    }

    protected override void OnCreate()
    {
        base.OnCreate();

        PaletteName = "axeMaxPalette";
        SpriteSheetName = "AxeMax";

        SetAnimationNames("TrunkIdle", "TrunkThrown");

        SetupStateArray<AxeMaxTrunkState>();
        RegisterState(AxeMaxTrunkState.IDLE, OnStartIdle, OnIdle, null, "TrunkIdle");
        RegisterState(AxeMaxTrunkState.RISING, OnRising, "TrunkIdle");
        RegisterState(AxeMaxTrunkState.THROWN, OnStartThrown, OnThrown, null, "TrunkThrown");

        hurtbox = Engine.Entities.Create<AxeMaxTrunkHurtbox>();
    }

    private void OnStartIdle(EntityState state, EntityState lastState)
    {
        CollisionData = CollisionData.SOLID;
        EnsureHurtbox();
        TrunkBase?.NotifyTrunkReady(this);
    }

    private void EnsureHurtbox()
    {
        if ((Hurtbox.Alive || Hurtbox.Spawning) && !Hurtbox.MarkedToRemove)
            return;
        Hurtbox.Origin = Origin;
        Hurtbox.Trunk = this;
        Hurtbox.Spawn();
    }

    private void OnIdle(EntityState state, long frameCounter)
    {
        // $81:B20E writes four on the first resting visit, after the
        // visit that reaches the destination at $81:B22F.
        SelectQueue(4);
        var origin = PixelOrigin;
        var targetOrigin = TrunkBase.GetTrunkPositionFromIndex(TrunkIndex);
        if (Settling)
        {
            // $81:B286..B2B3. The lower resting height belongs to the
            // projectile. A departing sibling cannot support this log.
            Velocity = (0, Velocity.Y + FixedSingle.FromSubpixels(64));
            Origin += Velocity;
            if (PixelOrigin.Y >= targetOrigin.Y)
            {
                Origin += (0, targetOrigin.Y - PixelOrigin.Y);
                Settling = false;
            }
            return;
        }

        if (TrunkBase.Landed && (TrunkBase.AxeMax.Lumberjack == null || !TrunkBase.AxeMax.Lumberjack.Throwing) && origin.Y > targetOrigin.Y)
            State = AxeMaxTrunkState.RISING;
    }

    private void OnRising(EntityState state, long frameCounter)
    {
        if (Engine.UpdatePlayerPhysicsBeforeActors && FrameCounter == 0)
            return;
        SelectQueue(6); // $81:B221, with the first upward pixel.
        var origin = PixelOrigin;
        var targetOrigin = TrunkBase.GetTrunkPositionFromIndex(TrunkIndex);

        if (origin.Y > targetOrigin.Y)
            Origin += Vector.UP_VECTOR;
        if (Engine.UpdatePlayerPhysicsBeforeActors && Engine.Player is { Alive: true, NoClip: false,
                CheckCollisionWithSolidSprites: true, PlayerSpawning: false, Dying: false, MountedVehicle: null } player)
            player.Origin += RisingDisplacement(Origin, player.Origin, player.Hitbox);
        if (PixelOrigin.Y <= targetOrigin.Y)
            State = AxeMaxTrunkState.IDLE;
    }

    // Rev 1 $81:B2C8..B35C. The narrow $86:C0CE body supplies the
    // displacement. The second $86:C0D2 probe can only set a side bit.
    // Both use integer centers, leaving the two fractional bytes intact.
    internal static Vector RisingDisplacement(Vector log, Vector player, Box hitbox) =>
        ResolveBody(log, player, hitbox, out _);

    internal static Vector ResolveBody(Vector log, Vector player, Box hitbox, out Direction sides)
    {
        var receiver = new X3CapsuleCollisionControl.Rectangle(
            (short)(hitbox.Center.X.Floor() - player.X.Floor()), (short)(hitbox.Center.Y.Floor() - player.Y.Floor()),
            (byte)(hitbox.Width.Floor() / 2), (byte)(hitbox.Height.Floor() / 2));
        ushort x = (ushort)log.X.Floor(), y = (ushort)log.Y.Floor();
        ushort px = (ushort)player.X.Floor(), py = (ushort)player.Y.Floor();
        var narrow = X3CapsuleCollisionControl.Intersect(x, y, new(0, -4, 10, 7), px, py, receiver);
        sides = Direction.NONE;
        int dx = 0, dy = 0;
        if (narrow.Touching)
        {
            if (narrow.DepthX <= narrow.DepthY)
            {
                dx = narrow.SignedX;
                sides = dx < 0 ? Direction.RIGHT : Direction.LEFT;
            }
            else if (narrow.SignedY < 0)
            {
                dy = narrow.SignedY + 1;
                sides = Direction.DOWN;
            }
            else
                sides = Direction.UP; // $81:B2EE skips displacement below the log.
        }

        var wide = X3CapsuleCollisionControl.Intersect(x, y, new(0, 0, 13, 7),
            unchecked((ushort)(px + dx)), unchecked((ushort)(py + dy)), receiver);
        if (wide.Touching)
            sides |= wide.SignedX < 0 ? Direction.RIGHT : Direction.LEFT;
        return (dx, dy);
    }

    private void OnStartThrown(EntityState state, EntityState lastState)
    {
        if (!Alive || MarkedToRemove)
            return;

        TrunkBase.ThrownTrunkCount++;
        if (OriginalPile)
        {
            // The enemy changed the phase after the projectile scan.
            // The first flight instruction belongs to the next visit.
            waitingForLaunch = true;
            TrunkIndex = -1;
            SetCurrentAnimationByName("TrunkIdle");
            return;
        }
        StartFlight();
    }

    private void StartFlight()
    {
        Velocity = (Direction == Direction.LEFT ? -SPEED : SPEED, 0);
        Hurtbox.ContactDamage = AxeMaxTrunkHurtbox.CONTACT_DAMAGE;
    }

    private void OnThrown(EntityState state, long frameCounter)
    {
        if (!waitingForLaunch) return;
        waitingForLaunch = false;
        SetCurrentAnimationByName("TrunkThrown");
        StartFlight();
    }

    internal void Settle()
    {
        if (!Idle) return;
        Settling = true;
        Velocity = Vector.NULL_VECTOR;
    }

    protected override void DoPhysics()
    {
        if (waitingForLaunch || OriginalPile && Idle) return;
        base.DoPhysics();
    }

    protected override Box GetHitbox()
    {
        return IDLE_HITBOX;
    }

    public override FixedSingle GetGravity()
    {
        return Idle ? base.GetGravity() : 0;
    }

    // Rev 1 $81:D0CA/D0E3 queue both original logs with +$0D = 4.
    // $81:D291 queues replacements one cell lower with +$0D = 2.
    // $81:B1EB reads each log's own mode at activation, regardless of
    // whether a sibling has already finished initializing the pile.
    internal void PrepareFormation(int index, bool initial)
    {
        TrunkIndex = index;
        initiallyStacked = initial;
        Origin = TrunkBase.GetTrunkPositionFromIndex(initial ? index : index - 1);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        CheckCollisionWithWorld = false;
        CheckCollisionWithSolidSprites = true;
        CanBeCarriedWhenLanded = false;
        CanBePushedHorizontally = false;
        CanBePushedVertically = false;
        AutoAdjustOnTheFloor = false;
        CollisionData = CollisionData.SOLID;

        DisplayQueue = 4;
        waitingForLaunch = Settling = false;
        if (Engine.CurrentGame != Content.OriginalGame.X1) SendToBack();

        if (initiallyStacked ?? TrunkBase.FirstRegenerating)
        {
            State = AxeMaxTrunkState.IDLE;
        }
        else
        {
            // Standalone logs still receive their destination as the spawn origin.
            if (!initiallyStacked.HasValue)
                Origin = (Origin.X, Origin.Y + 16);
            State = AxeMaxTrunkState.RISING;
            if (Engine.UpdatePlayerPhysicsBeforeActors)
                CollisionData = CollisionData.NONE;
        }

        // Projectile08 receives weapons while rising; reaching idle must not refill HP.
        EnsureHurtbox();

        // $81:B201 queues 7D on log initialization, including regenerated logs;
        // the later throwing state does not request this formation sound again.
        Engine.PlayNativeSound(XSharp.Engine.Content.OriginalGame.X1, 0x7D, "Axe Max log formation", GetType().FullName);
    }

    protected override void OnThink()
    {
        base.OnThink();

        if (TrunkIndex >= 0)
        {
            if (Ready)
                TrunkBase.readyTrunks.Set(TrunkIndex);
            else
                TrunkBase.readyTrunks.Reset(TrunkIndex);
        }
    }

    protected override void OnDeath()
    {
        Hurtbox.Trunk = null;
        Hurtbox.Kill();

        TrunkIndex = -1;
        TrunkBase?.NotifyTrunkDeath(this);

        AxeMaxTrunkBase.RetainProjectileVelocity(this);
        base.OnDeath();
    }

    public void Throw(Direction direction)
    {
        if (State == AxeMaxTrunkState.IDLE)
        {
            CheckCollisionWithSolidSprites = false;
            Direction = direction;
            State = AxeMaxTrunkState.THROWN;
        }
    }
}
