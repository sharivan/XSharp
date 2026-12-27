using XSharp.Engine.Content;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

public enum ChimeraState
{
    Suspended, Falling, Opening, Empty, Boarding, Idle, Walking, Jumping, Landing, Dashing, Dismounting,
    Punch, AirPunch, DashPunch, Exploding, DashEnd, FrogHop, Swimming, Shooting,
    Drilling, DrillDash, DrillRelease, DrillRecovery
}

/// <summary>X3's hanger vehicle. The hanger requests release, but only the
/// vehicle dispatch commits ownership ($03:95FB).</summary>
public sealed partial class ChimeraRideArmor : Sprite, ILiftVehicle, ICameraShakeSource
{
    private const string Sheet = nameof(ChimeraRideArmor);
    private const int JumpSpeed = 0x553, DashSpeed = 0x400;
    private int WalkSpeed => Model == RideArmorModels.Frog ? 0x40 : 0x130;
    private EntityReference<Player> rider;
    private EntityReference<VerticalLift> lift;
    private EntitySet<Sprite> resolvedSolids = new();
    private Direction solidSides;
    private Keys held, pressed;
    private X3RideArmorMotion motion = new();
    private SteppedShakeControl landingShake = new();
    public bool CameraShakeActive => landingShake.Active;
    public Vector CameraShakeOffset => new(0, landingShake.Offset);
    public bool Flooded => motion.Flooded;
    private bool release, move, horizontalOnly;
    [XSharp.Serialization.NotSerializable] private bool advancedWithRider;
    [XSharp.Serialization.NamedSnapshotOnly] private bool swimFallPending;
    [XSharp.Serialization.NamedSnapshotOnly] private bool jumpFallPending;
    [XSharp.Serialization.NamedSnapshotOnly] private FixedSingle takeoffX;
    private int ticks, airShotTicks, dashShotTicks;
    private bool Ranged => Model is RideArmorModels.Hawk or RideArmorModels.Frog;
    private int dashRemaining, tapTimer;
    private bool buttonDash, dashMomentum;
    private Keys tapDirection;
    private int AirSpeed => dashMomentum ? DashSpeed : WalkSpeed;
    public ChimeraState Phase { get; private set; }
    public Player Rider => rider;
    public RideArmorModels Model { get; private set; } = RideArmorModels.Chimera;
    internal bool StationHeld { get; set; }

    internal void HoldForStation()
    {
        StationHeld = true;
        drillCharge = 0;
        drillRecoilX = null;
        airShotTicks = 0;
        Velocity = Vector.NULL_VECTOR;
        held = pressed = Keys.NONE;
        move = false;
        Enter(ChimeraState.Idle);
        ShowPose(RidePose.Idle);
    }

    internal void WalkToStation(int dx, int age)
    {
        Direction = dx > 0 ? Direction.RIGHT : Direction.LEFT;
        if (Phase != ChimeraState.Walking) Enter(ChimeraState.Walking);
        ShowPose(Model == RideArmorModels.Frog ? RidePose.Jump : RidePose.Walk, age);
        // $03:9F87 selects the direction before $03:A080 integrates the step.
        if (age > 0)
            Origin += (FixedSingle.FromSubpixels(Direction.GetHorizontalSignal() * WalkSpeed), 0);
        SynchronizeRider();
    }

    internal bool DeployAtStation(Player pilot, RideArmorModels model, Vector spawn)
    {
        if (Rider != pilot && !pilot.MountVehicle(this)) return false;
        AttachPilot(pilot);
        Model = model;
        motion.Reset();
        Origin = spawn;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = true;
        Health = 32;
        DamageCooldown = recoil = warningInterval = warningTicks = dashRemaining = tapTimer = 0;
        HoldForStation();
        SynchronizeRider();
        return true;
    }

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<X3RideArmorShot>();
        Engine.PrecacheEntityAssets<X3KangarooDrill>();
        Engine.PrecacheEntityAssets<Effects.X3RideArmorFragment>();
        if (Engine.GetSpriteSheetByName(Sheet) == null)
            Engine.PrecacheRideArmorArt();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = Sheet;
        SetAnimationNames("Chimera", "Kangaroo", "Hawk", "Frog");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        resolvedSolids.Clear();
        solidSides = Direction.NONE;
        Direction = Direction.LEFT;
        Health = 32;
        StationHeld = false;
        landingShake = new();
        Model = RideArmorModels.Chimera;
        motion.Reset();
        tapTimer = 0;
        tapDirection = Keys.NONE;
        buttonDash = dashMomentum = false;
        DamageCooldown = recoil = warningInterval = warningTicks = dashRemaining = 0;
        drillRecoilX = null;
        KillOnOffscreen = CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Velocity = Vector.NULL_VECTOR;
        Enter(ChimeraState.Suspended);
        ShowPose(RidePose.Fall);
    }

    public void RequestRelease()
    {
        if (Phase == ChimeraState.Suspended)
            release = true;
    }

    private void Enter(ChimeraState phase)
    {
        SelectPunch(phase);
        // $03:989C queues fall without touching the active stroke's registers.
        swimFallPending = phase == ChimeraState.Falling && Phase == ChimeraState.Swimming;
        jumpFallPending = phase == ChimeraState.Falling && Phase == ChimeraState.Jumping &&
            Model == RideArmorModels.Kangaroo && !Flooded;
        Phase = phase;
        if (phase is ChimeraState.Suspended or ChimeraState.Opening or ChimeraState.Dismounting or ChimeraState.Exploding)
            drillCharge = 0;
        if (phase is not (ChimeraState.Jumping or ChimeraState.Falling or ChimeraState.FrogHop))
            airShotTicks = 0;
        if (phase != ChimeraState.Dashing) dashShotTicks = 0;
        if (phase == ChimeraState.Falling && !swimFallPending) motion.BeginFall();
        if (phase is ChimeraState.Landing or ChimeraState.Idle or ChimeraState.DashEnd or ChimeraState.Opening)
            dashMomentum = false;
        ticks = 0;
    }

    private void ShowPose(RidePose selector, int age = 0)
    {
        string name = Model switch
        {
            RideArmorModels.Kangaroo => "Kangaroo",
            RideArmorModels.Hawk => "Hawk",
            RideArmorModels.Frog => "Frog",
            _ => "Chimera"
        };
        SelectPilotPose(selector, age);
        // $03:9CE0 repeats the boarding request, then advances the body
        // on that same dispatch. The pilot gets its own advance at $04:A009.
        int bodyAge = selector == RidePose.Board ? age + 1 : age;
        int image = RideArmorArt.Image(Engine.RideArmorScripts, selector, bodyAge);
        SetCurrentAnimationByName(name, image);
        Animating = false;
    }

    // $06:B503 / B50D. The empty sensor is separate from the terrain box.
    private bool Open => Phase is ChimeraState.Suspended or ChimeraState.Empty;
    protected override Box GetHitbox() => Open ? new(-6, -6, 32, 12) : new(-15, -34, 30, 66);
    protected override Box GetCollisionBox() => Open ? new(-15, -14, 30, 46) : new(-15, -34, 30, 66);
    protected override FixedSingle GetCollisionBoxHeadHeight() => 10;
    protected override FixedSingle GetCollisionBoxLegsHeight() => 10;

    bool ILiftVehicle.AcceptsLiftContact => Phase is not (ChimeraState.Suspended or ChimeraState.Exploding);
    void ILiftVehicle.OnLiftContact(VerticalLift source)
    {
        lift = Engine.Entities.GetReferenceTo(source);
        SynchronizeRider();
    }
    // Object controllers can run on either side of the armor's update.
    // Keep their results for exactly one vehicle physics pass, including
    // zero-depth contacts, without sweeping the same geometry twice.
    public void ApplySolidContact(Sprite source, Direction side, int dx, int dy)
    {
        resolvedSolids.Add(source);
        solidSides |= side;
        if (dx == 0 && dy == 0) return;
        Origin += (dx, dy);
        SynchronizeRider();
    }

    internal override void AddIgnoredSolidSprites(EntitySet<Sprite> solids) => solids.UnionWith(resolvedSolids);

    private bool HasContact(Direction side) =>
        (solidSides & side) != 0 || lift?.Target?.GetVehicleContact(this) == side;
    public override bool Landed => Velocity.Y >= 0 && HasContact(Direction.DOWN) || base.Landed;
    public override bool BlockedUp => HasContact(Direction.UP) || base.BlockedUp;
    public override bool BlockedLeft => HasContact(Direction.LEFT) || base.BlockedLeft;
    public override bool BlockedRight => HasContact(Direction.RIGHT) || base.BlockedRight;

    public void ReadRiderInput(Player player, Keys input, Keys edge)
    {
        if (player != Rider) return;
        held = input;
        pressed = edge;
        // $00:DA3B precedes the player. Only a pending exit or the final
        // warning needs its vehicle pass here, before $04:845C moves X.
        bool releasing = Phase == ChimeraState.Dismounting && recoil == 0;
        bool ejecting = warningInterval == 1 && warningTicks == 1;
        if ((releasing || ejecting) && !StationHeld && !Engine.Paused && !Engine.FreezingSprites && !player.Freezed)
        {
            advancedWithRider = true;
            AdvanceController();
        }
    }

    private void LaunchRider(Player player)
    {
        // $03:A211..A227 compares +$34, not the current signed X velocity.
        // Only positive $130 gives X walk speed. Dash and hop give dash
        // speed even with VX zero. A swim uses the previous stride word.
        bool fast = dashMomentum || Model == RideArmorModels.Frog && motion.FastFrogExit;
        player.DismountVehicle((0, -FixedSingle.FromSubpixels(JumpSpeed)), FixedSingle.FromSubpixels(fast ? 0x375 : 0x178));
    }

    public void RiderDetached(Player player)
    {
        if (player != Rider) return;
        rider = null;
        held = pressed = Keys.NONE;
        Velocity = Vector.NULL_VECTOR;
        // Let the queued action finish the chassis handoff exactly once.
        if (Phase != ChimeraState.Dismounting)
            Enter(ChimeraState.Opening);
    }

    private void TryBoard()
    {
        if (Overheating || DamageCooldown > 0) return;
        if (Engine.Player is not { Alive: true } player || player.Health <= 0) return;
        var sensor = Hitbox.RoundOriginToFloor();
        var body = player.Hitbox.RoundOriginToFloor();
        if (body.Right < sensor.Left || body.Left > sensor.Right ||
            body.Bottom < sensor.Top || body.Top > sensor.Bottom || !player.MountVehicle(this))
            return;
        AttachPilot(player);
        Enter(ChimeraState.Boarding);
        SelectPilotPose(RidePose.Board);
        SynchronizeRider();
    }

    private void SynchronizeRider()
    {
        if (Rider is not { } player) return;
        player.Origin = Origin.RoundToFloor() + (player.Origin - player.Origin.RoundToFloor());
        player.Direction = Direction;
    }

    protected override void OnPostThink()
    {
        base.OnPostThink();
        if (!Alive || MarkedToRemove || Engine.Paused) return;
        resolvedSolids.Clear();
        solidSides = Direction.NONE;
        SynchronizeRider();
        InvisibleOnNextFrame = (DamageCooldown & 1) != 0 || Overheating && warningTicks == warningInterval + 1;
        if (!StationHeld) ResolveCombat();
    }

    protected override void OnDeath()
    {
        ReleasePunch();
        Rider?.DismountVehicle((0, -FixedSingle.FromSubpixels(JumpSpeed)));
        base.OnDeath();
    }

    protected override void DoPhysics()
    {
        if (!move) return;
        base.DoPhysics();
        // $03:A5BC: the final zero-X kick has already been integrated.
        // Restore the stored speed only, retaining the integrated Y speed.
        if (recoil == 0 && drillRecoilX is { } resume)
        {
            Velocity = (resume, Velocity.Y);
            drillRecoilX = null;
        }
    }

    protected override Vector IntegratePhysicsVelocity(bool landed, bool blockedUp) =>
        // Terrain is resolved once after both takeoff movements. Keep the steered speed separate.
        takeoffX != 0 ? (horizontalOnly ? (takeoffX, 0) : (takeoffX + Velocity.X, Velocity.Y)) :
        horizontalOnly && Phase == ChimeraState.DrillRelease ? (FixedSingle.FromSubpixels(Direction.GetHorizontalSignal() * DashSpeed), 0) :
        horizontalOnly ? (Velocity.X, 0) : Velocity;

    protected override bool OnPreThink()
    {
        advancedWithRider = false;
        return base.OnPreThink();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (advancedWithRider)
        {
            advancedWithRider = false;
            return;
        }
        AdvanceController();
    }

    private void AdvanceController()
    {
        move = horizontalOnly = false;
        takeoffX = 0;
        if (Engine.Paused) return;
        if (StationHeld)
        {
            landingShake.Advance();
            return;
        }
        if (Engine.Camera is { } camera && Phase != ChimeraState.Suspended)
        {
            var delta = Origin.RoundToFloor() - camera.LeftTop.RoundToFloor();
            if (delta.X < -128 || delta.X >= 384 || delta.Y < -96 || delta.Y >= 320)
            {
                Kill();
                return;
            }
        }
        if (DamageCooldown > 0) DamageCooldown--;
        if (Phase is not (ChimeraState.Suspended or ChimeraState.Exploding))
        {
            UpdateSubmersion();
            if (Flooded)
            {
                // $03:A25C remains available even when steering is disabled.
                held &= Keys.UP;
                pressed &= Keys.JUMP;
                if (!held.HasUp()) pressed = Keys.NONE;
            }
        }
        drillDashRequested = false;
        if (Model == RideArmorModels.Kangaroo && Rider != null && !Flooded && recoil == 0)
            drillCharge = ChargeStep(drillCharge, held.HasShot());
        if (recoil != 0)
            UpdateRecoil();
        else
        {
            if (!Flooded && Rider != null && Phase != ChimeraState.Dismounting)
                CheckDashCommand();
            UpdateVehicle();
        }
        // $00:E348 consumes the first countdown tick before presentation.
        landingShake.Advance();
        if (Overheating) UpdateWarning();
        UpdatePunchSlot();
        AdvancePilot();
        pressed = Keys.NONE;
    }

    // $03:A3B2 then $03:A419 run before the action dispatcher. The
    // second edge must match the first, even when the other key intervenes.
    private void CheckDashCommand()
    {
        Keys edge = pressed & (Keys.LEFT | Keys.RIGHT);
        bool doubleTap = tapTimer > 0 && (edge & tapDirection) != 0;
        if (tapTimer > 0)
            tapTimer--;
        else if (edge != Keys.NONE)
        {
            tapTimer = 12;
            tapDirection = edge;
        }
        if ((!doubleTap && !pressed.HasDash()) ||
            Phase is not (ChimeraState.Idle or ChimeraState.Walking or ChimeraState.Landing or ChimeraState.Drilling))
            return;
        if (Phase == ChimeraState.Drilling)
        {
            if (ticks == 0) return;
            buttonDash = !doubleTap;
            drillDashRequested = true;
            return;
        }
        if (Model == RideArmorModels.Frog)
        {
            if (Phase == ChimeraState.Walking) return; // action 1E is outside $03:A401
            if (motion.Submerged)
            {
                Enter(ChimeraState.Swimming);
                Velocity = motion.StartSwim(Direction.GetHorizontalSignal());
            }
            else BeginJump();
            return;
        }
        buttonDash = !doubleTap;
        dashMomentum = true;
        dashRemaining = 64;
        Enter(ChimeraState.Dashing);
        PlayCue(0x30);
    }

    private bool ContinueDash(int facing) => buttonDash
        ? held.HasDash() && !(facing < 0 ? held.HasRight() : held.HasLeft())
        : facing < 0 ? held.HasLeft() : held.HasRight();

    private void BeginJump()
    {
        // $03:A289 only queues the action. $03:99BB arms it on its first dispatch.
        if (Model == RideArmorModels.Kangaroo)
        {
            Enter(ChimeraState.Jumping);
            return;
        }
        Velocity = Model == RideArmorModels.Frog
            ? motion.Leap(Direction.GetHorizontalSignal(), false)
            : (dashMomentum ? Velocity.X : 0, -FixedSingle.FromSubpixels(JumpSpeed));
        Enter(ChimeraState.Jumping);
        PlayCue(0x31);
    }

    // $03:A2F7 checks the live count once, before either allocation.
    private bool FirePair()
    {
        int active = 0;
        foreach (var entity in Engine.Entities)
            if (entity is X3RideArmorShot shot && shot.Launcher == this &&
                (shot.Alive || shot.Spawning) && !shot.MarkedToRemove)
                active++;
        if (!X3RideArmorShotControl.CanFire(active)) return false;
        // $03:A301 checks each allocation independently, after admitting the animation.
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES) return true;
        var slots = Engine.X3WeaponPool();
        for (int index = 1; index >= 0; index--)
        {
            // Launch sets the muzzle position. A configured Origin would be
            // restored over the offset by Entity.OnPostSpawn.
            if (slots is { Pool.HasFree: false } || !Engine.Entities.TryCreate<X3RideArmorShot>(out var created)) break;
            created.Target.Launch(this, index, slots);
        }
        return true;
    }

    // $03:A389. Left wins a tie and always clears Z. Right sets the facing bit,
    // but TSB leaves Z set when that bit was previously clear.
    private int TurnKangaroo()
    {
        if (held.HasLeft())
        {
            Direction = Direction.LEFT;
            return -1;
        }
        if (!held.HasRight()) return 0;
        bool alreadyRight = Direction == Direction.RIGHT;
        Direction = Direction.RIGHT;
        return alreadyRight ? 1 : 0;
    }

    private void UpdateKangarooGround(int age)
    {
        bool landing = Phase == ChimeraState.Landing;
        // $03:9A92 forces support on entry. The terminal marker is tested
        // before support and buttons on the visit after the last advance.
        if (landing && age >= 14)
        {
            Enter(ChimeraState.Idle);
            return;
        }
        if (!(landing && age == 0) && !Landed)
        {
            Velocity = Vector.NULL_VECTOR;
            Enter(ChimeraState.Falling);
            return;
        }
        if (landing && pressed.HasShot())
        {
            Enter(ChimeraState.Punch);
            return;
        }

        int direction = TurnKangaroo();
        // $03:96D0 and $03:9734 use opposite branches on the same turn result.
        if (Phase == ChimeraState.Idle && direction != 0)
        {
            Enter(ChimeraState.Walking);
            return;
        }
        if (Phase == ChimeraState.Walking && direction == 0)
        {
            Enter(ChimeraState.Idle);
            return;
        }
        if (!landing && pressed.HasJump())
        {
            BeginJump();
            return;
        }
        if (pressed.HasShot())
        {
            Enter(ChimeraState.Punch);
            return;
        }
        if (direction != 0)
        {
            Velocity = (FixedSingle.FromSubpixels(direction * WalkSpeed), Velocity.Y);
            horizontalOnly = move = true;
        }
        if (landing || Phase == ChimeraState.Walking)
            ShowPose(landing ? RidePose.Land : RidePose.Walk, age + 1);
    }

    private void UpdateVehicle()
    {
        if (Phase == ChimeraState.Dismounting)
        {
            // $03:9D40..9D50 checks support before detaching clears VY.
            // Begin opening immediately on the floor. In air keep the old
            // pose until the next $03:9D79 dispatch starts the empty fall.
            bool supported = Rider != null && Landed;
            if (Rider is { } pilot) LaunchRider(pilot);
            Enter(supported ? ChimeraState.Opening : ChimeraState.Falling);
            if (!supported) return;
        }

        int age = ticks++;
        bool kangaroo = Model == RideArmorModels.Kangaroo && Rider != null && !Flooded;
        // $03:968D, $03:976F and $03:9A68 run only if the ground action
        // dispatches. A swim accepted by the dash check bypasses these.
        if (age == 0 && Model == RideArmorModels.Frog && Phase is ChimeraState.Idle or ChimeraState.Walking or ChimeraState.Landing)
            motion.BeginFrogGround(Phase == ChimeraState.Walking);
        if (jumpFallPending)
        {
            // $03:9D8C clears the previous impulse only on the first fall visit.
            jumpFallPending = false;
            Velocity = Vector.NULL_VECTOR;
        }
        if (kangaroo && age == 0)
        {
            if (Phase == ChimeraState.Idle) ShowPose(RidePose.Idle);
            else if (Phase == ChimeraState.Walking) ShowPose(RidePose.Walk);
            else if (Phase == ChimeraState.Landing) ShowPose(RidePose.Land);
        }
        if (swimFallPending)
        {
            // $03:9D85-$03:9D98 initializes ordinary fall on its first dispatch.
            swimFallPending = false;
            Velocity = Vector.NULL_VECTOR;
            motion.BeginFall();
            ShowPose(RidePose.Fall);
        }
        // $03:9A6E runs on first dispatch of the occupied landing action.
        if (Phase == ChimeraState.Landing && age == 0) landingShake.Begin(10, 2, 1);
        bool busy = airShotTicks > 0;
        if (busy) airShotTicks--;
        if (drillCharge == 61 && !Flooded && Phase is ChimeraState.Idle or ChimeraState.Walking)
        {
            Velocity = Vector.NULL_VECTOR;
            Enter(ChimeraState.Drilling);
            return;
        }
        switch (Phase)
        {
            case ChimeraState.Suspended:
                if (!release) return;
                if (Engine.GameManager?.Context is { } context)
                    context.RideArmors |= RideArmorModels.Chimera;
                CheckCollisionWithWorld = CheckCollisionWithSolidSprites = true;
                Enter(ChimeraState.Falling);
                return;
            case ChimeraState.Opening:
                // $03:9D52 selects the row, then $03:9D74 advances it on
                // this same visit. The terminal flag is tested next time.
                ShowPose(RidePose.Open, age + 1);
                if (age >= 24) Enter(ChimeraState.Empty);
                return;
            case ChimeraState.Empty:
                if (age == 0) return;
                if (!Landed) Enter(ChimeraState.Falling);
                else TryBoard();
                return;
            case ChimeraState.Boarding:
                ShowPose(RidePose.Board, age);
                if (age >= 19) Enter(ChimeraState.Idle);
                return;
            case ChimeraState.Exploding:
                UpdateExplosion();
                return;
            case ChimeraState.Drilling:
            case ChimeraState.DrillDash:
            case ChimeraState.DrillRelease:
            case ChimeraState.DrillRecovery:
                UpdateDrill();
                return;
            case ChimeraState.Shooting:
                // Selector $10 reaches its terminal flag after 2+2+1+10+2 ticks.
                ShowPose(RidePose.Shoot, age);
                if (age >= 17) Enter(ChimeraState.Idle);
                return;
            case ChimeraState.Punch:
            case ChimeraState.DashPunch:
            case ChimeraState.AirPunch:
                UpdatePunch();
                return;
        }

        // $03:99EC advances selector 03, then $02:D7F3 integrates X only.
        // The Y impulse is stored until the first nonzero pose flag.
        if (Phase == ChimeraState.Jumping && Model != RideArmorModels.Frog && age < 8)
        {
            if (age == 0 && Model == RideArmorModels.Kangaroo)
            {
                Velocity = (dashMomentum ? Velocity.X : 0, -FixedSingle.FromSubpixels(JumpSpeed));
                PlayCue(0x31);
            }
            ShowPose(RidePose.Jump, age);
            horizontalOnly = move = age > 0 && Velocity.X != 0;
            return;
        }

        if (kangaroo && Phase == ChimeraState.Jumping)
        {
            // $03:99F0 integrates old X even when the marker opens step four.
            // A Shot or dismount skips only the second integration at $03:9A59.
            if (age == 8)
            {
                ShowPose(RidePose.Jump, age);
                takeoffX = Velocity.X;
                horizontalOnly = move = takeoffX != 0;
            }
            if (!busy && pressed.HasShot())
            {
                Enter(ChimeraState.AirPunch);
                return;
            }
        }
        // Frog actions $20/$22 also wait for selector 03's launch marker.
        bool preparingFrog = Model == RideArmorModels.Frog &&
            (age < 8 && Phase is (ChimeraState.FrogHop or ChimeraState.Jumping) ||
             age == 0 && Phase == ChimeraState.Swimming);
        // $03:986D..987B launches the swim volley before testing Up + Jump.
        // A full pool still reaches the exit test without selecting an air pose.
        if (Phase == ChimeraState.Swimming && age > 0 && !busy && pressed.HasShot())
            FirePair();
        if (Rider != null && !preparingFrog && held.HasUp() && pressed.HasJump())
        {
            if (!kangaroo && age == 8 && Phase is (ChimeraState.FrogHop or ChimeraState.Jumping))
                ShowPose(RidePose.Jump, age);
            Enter(ChimeraState.Dismounting);
            return;
        }
        if (kangaroo && Phase is ChimeraState.Idle or ChimeraState.Walking or ChimeraState.Landing)
        {
            UpdateKangarooGround(age);
            return;
        }
        int horizontal = held.HasLeft() ? -1 : held.HasRight() ? 1 : 0;
        if (Model == RideArmorModels.Frog && Phase is ChimeraState.Swimming or ChimeraState.FrogHop or ChimeraState.Jumping)
        {
            if (Phase != ChimeraState.Swimming && age >= 8 && !busy && pressed.HasShot())
            {
                if (FirePair()) BeginAirShot();
                return;
            }
            UpdateFrogLeap(age, horizontal);
            return;
        }
        int facing = Direction.GetHorizontalSignal();
        if (Phase == ChimeraState.Dashing)
        {
            if (pressed.HasJump())
            {
                BeginJump();
                return;
            }
            if (pressed.HasShot())
            {
                if (!Ranged)
                {
                    Enter(ChimeraState.DashPunch);
                    return;
                }
                if (FirePair()) dashShotTicks = 19;
            }
            if (!Landed)
            {
                Velocity = Vector.NULL_VECTOR;
                Enter(ChimeraState.Falling);
                return;
            }
            if (dashRemaining-- >= 0 && ContinueDash(facing) && !BlockedLeft && !BlockedRight)
            {
                Velocity = (FixedSingle.FromSubpixels(facing * DashSpeed), 0);
                if (dashShotTicks > 0) ShowPose(RidePose.DashShot, 19 - dashShotTicks--);
                else ShowPose(RidePose.Dash, age);
                move = true;
                return;
            }
            Velocity = Vector.NULL_VECTOR;
            Enter(ChimeraState.DashEnd);
            return;
        }

        if (!busy && Rider != null && pressed.HasShot() &&
            (Phase == ChimeraState.Jumping && age >= 8 || Phase == ChimeraState.Falling && !Landed))
        {
            if (!Ranged) Enter(ChimeraState.AirPunch);
            else if (FirePair()) BeginAirShot();
            return;
        }
        if (kangaroo && Phase is ChimeraState.Jumping or ChimeraState.Falling)
            horizontal = Phase == ChimeraState.Falling && Landed ? 0 : TurnKangaroo();
        else if (horizontal != 0)
            Direction = horizontal < 0 ? Direction.LEFT : Direction.RIGHT;
        var vx = FixedSingle.FromSubpixels(horizontal * AirSpeed);
        if (Phase == ChimeraState.Jumping)
        {
            ShowAirPose();
            // $03:9A40 tests the old sign after steering. Zero still receives gravity.
            if (BlockedUp || (kangaroo ? Velocity.Y > 0 : Velocity.Y >= 0) ||
                X3RideArmorMotion.CutAscent(Model, held.HasJump()))
            {
                Velocity = kangaroo ? (vx, Velocity.Y) : Vector.NULL_VECTOR;
                Enter(ChimeraState.Falling);
                return;
            }
            horizontalOnly = false;
            Velocity = (vx, Velocity.Y + VehicleGravity);
            move = true;
            return;
        }
        if (!Landed)
        {
            if (Phase != ChimeraState.Falling)
            {
                Enter(ChimeraState.Falling);
                Velocity = Vector.NULL_VECTOR;
                return;
            }
            Velocity = (vx, FallStep(motion.FallImpulse(Model, Rider != null && held.HasJump(), Velocity.Y)));
            ShowAirPose();
            move = true;
            return;
        }

        if (!kangaroo || Phase != ChimeraState.Falling) Velocity = Vector.NULL_VECTOR;
        if (Phase == ChimeraState.Falling)
        {
            Enter(Rider == null ? ChimeraState.Opening : ChimeraState.Landing);
            if (Rider != null) PlayCue(0x32);
            else landingShake.Begin(10, 2, 1); // $03:9DD1, unmanned touchdown
            return;
        }
        if (pressed.HasJump())
        {
            BeginJump();
            return;
        }
        if (pressed.HasShot() && (Phase is ChimeraState.Landing or ChimeraState.DashEnd ||
            Phase == ChimeraState.Idle && horizontal == 0 || Phase == ChimeraState.Walking && horizontal != 0))
        {
            if (!Ranged) Enter(ChimeraState.Punch);
            else if (FirePair()) Enter(ChimeraState.Shooting);
            return;
        }
        if (horizontal != 0)
        {
            if (Phase == ChimeraState.Landing && Model == RideArmorModels.Frog && age < 14)
            {
                ShowPose(RidePose.Land, age);
                Velocity = (vx, 0);
                move = true;
                return;
            }
            if (Phase != ChimeraState.Walking)
            {
                Enter(ChimeraState.Walking);
                return;
            }
            if (Model == RideArmorModels.Frog && age == 4)
            {
                // The fifth short ground step changes action. Launch is on the next dispatch.
                Enter(ChimeraState.FrogHop);
            }
            ShowPose(RidePose.Walk, age);
            Velocity = (vx, 0);
            move = true;
        }
        else if (Phase == ChimeraState.DashEnd && age < 20)
            ShowPose(RidePose.DashEnd, age);
        else if (Phase != ChimeraState.Landing || age >= 14)
        {
            ShowPose(RidePose.Idle);
            if (Phase != ChimeraState.Idle) Enter(ChimeraState.Idle);
        }
        else ShowPose(RidePose.Land, age);
    }

    private void BeginAirShot()
    {
        airShotTicks = 18;
        ShowAirPose();
    }

    private void ShowAirPose()
    {
        if (airShotTicks > 0) ShowPose(RidePose.AirShot, 18 - airShotTicks);
        else ShowPose(RidePose.Fall);
    }

    private void UpdateFrogLeap(int age, int horizontal)
    {
        bool swim = Phase == ChimeraState.Swimming;
        if (age == 0)
        {
            if (Phase == ChimeraState.FrogHop)
            {
                Velocity = motion.Leap(Direction.GetHorizontalSignal(), true);
                PlayCue(0x31);
            }
            ShowPose(swim ? RidePose.Swim : RidePose.Jump);
            return;
        }
        var next = Velocity;
        if (swim)
        {
            // $03:988B checks the ceiling before the support bit, even
            // when both contacts are set. The sign test sees the cleared Y.
            if (BlockedUp) next = (next.X, 0);
            else if (Landed || HasContact(Direction.DOWN))
            {
                Enter(ChimeraState.Landing);
                PlayCue(0x32);
                return;
            }
            bool descending = next.Y > 0;
            if (!motion.Swim(Direction.GetHorizontalSignal(), pressed.HasDash(), ref next))
            {
                Enter(ChimeraState.Falling);
                return;
            }
            if (descending && next.Y < 0)
            {
                // $03:98C1 skips both integration and the script advance.
                ticks--;
                Velocity = next;
                return;
            }
            ShowPose(RidePose.Swim, age);
            Velocity = (next.X, next.Y + VehicleGravity);
        }
        else
        {
            // Selector 03 has two four-tick poses before flag 01.
            if (age < 8)
            {
                ShowPose(RidePose.Jump, age);
                return;
            }
            ShowAirPose();
            if (Landed && next.Y >= 0)
            {
                Enter(ChimeraState.Landing);
                Velocity = Vector.NULL_VECTOR;
                PlayCue(0x32);
                return;
            }
            if (BlockedUp && next.Y < 0) next = (next.X, 0);
            if (motion.Submerged && horizontal != 0)
                Direction = horizontal < 0 ? Direction.LEFT : Direction.RIGHT;
            Velocity = (motion.Steer(next.X, horizontal), FallStep(next.Y));
        }
        move = true;
    }

    private void UpdateSubmersion()
    {
        var sample = Origin.RoundToFloor() + (0, -16);
        bool wet = InDynamicWater(sample) || (Engine.UsesX3WaterReference
            ? sample.Y.Floor() >= Engine.CurrentX3WaterReference : Underwater);
        if (!motion.UpdateWater(Model, wet, Overheating)) return;
        // Short-circuit damage bypasses enemy contact cooldown and recoil.
        if (Health <= 8) BeginOverheat();
        Health = Health > 8 ? Health - 8 : 0;
    }

    // $03:985A samples gravity only on the wet launch or a wet renewal.
    // Crossing the surface cannot change it until the next action runs.
    private FixedSingle VehicleGravity => FixedSingle.FromSubpixels(
        motion.Submerged || Phase == ChimeraState.Swimming || swimFallPending ? 0x20 : 0x40);
    private void PlayCue(byte cue) => Engine.PlayNativeSound(OriginalGame.X3, cue, "Chimera", nameof(ChimeraRideArmor));
}
