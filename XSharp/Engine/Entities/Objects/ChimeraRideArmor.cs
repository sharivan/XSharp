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
    private Keys held, pressed;
    private X3RideArmorMotion motion = new();
    private SteppedShakeControl landingShake = new();
    public bool CameraShakeActive => landingShake.Active;
    public Vector CameraShakeOffset => new(0, landingShake.Offset);
    public bool Flooded => motion.Flooded;
    private bool release, move, horizontalOnly;
    private int ticks, airShotTicks;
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
        airShotTicks = 0;
        Velocity = Vector.NULL_VECTOR;
        held = pressed = Keys.NONE;
        move = false;
        Enter(ChimeraState.Idle);
        ShowPose(3);
    }

    internal void WalkToStation(int dx, int age)
    {
        Direction = dx > 0 ? Direction.RIGHT : Direction.LEFT;
        if (Phase != ChimeraState.Walking) Enter(ChimeraState.Walking);
        ShowPose(5 + (age / 8 & 1));
        // $03:9F87 selects the direction before $03:A080 integrates the step.
        if (age > 0)
            Origin += (FixedSingle.FromSubpixels(Direction.GetHorizontalSignal() * WalkSpeed), 0);
        SynchronizeRider();
    }

    internal bool DeployAtStation(Player pilot, RideArmorModels model, Vector spawn)
    {
        if (Rider != pilot && !pilot.MountVehicle(this)) return false;
        rider = Engine.Entities.GetReferenceTo(pilot);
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
        if (Engine.GetSpriteSheetByName(Sheet) == null)
            Engine.CreateGeneratedSpriteSheet(Sheet, 13, 96, VehiclePixel);
    }

    // Temporary industrial chassis. Poses distinguish open, occupied and moving vehicles.
    private static int VehiclePixel(int pose, int x, int y)
    {
        int dx = System.Math.Abs(x);
        const int steel = unchecked((int)0xFF637597), dark = unchecked((int)0xFF182139),
            trim = unchecked((int)0xFFF3AF33), glass = unchecked((int)0xFF62EDFF);
        if (pose is 11 or 12)
        {
            int dy = System.Math.Abs(y - 8);
            if (x is >= -38 and < -16 && dy * 2 <= x + 38)
                return ((x + y + (pose - 11) * 3) & 7) < 3 ? glass : steel;
        }
        if (pose is >= 8 and <= 10)
        {
            int reach = pose == 8 ? 12 : pose == 9 ? 32 : 40;
            if (System.Math.Abs(x + reach) <= 6 && y is >= -4 and <= 9)
                return y is -4 or 9 ? dark : trim;
            if (x >= -reach && x < -12 && y is >= 0 and <= 5) return steel;
        }
        if (pose == 0 && y is >= -32 and < -20 && dx < 4) return steel;
        if (pose >= 3 && y is >= -28 and < -14 && dx < 10)
            return dx < 8 && y is >= -25 and < -18 ? glass : dark;
        int top = pose == 1 ? -5 : pose == 2 ? -10 : -17;
        if (y >= top && y < 9 && dx <= 15)
            return dx >= 14 || y == top || y == 8 ? dark : y < top + 4 || dx >= 10 ? trim : steel;
        if (dx is >= 16 and <= 21 && y >= top + 2 && y < 10) return y < 2 ? steel : dark;
        int foot = pose == 7 || pose == 5 && x < 0 || pose == 6 && x > 0 ? 24 : 32;
        if (y >= 9 && y < foot && dx is >= 3 and <= 13)
            return y >= foot - 3 ? dark : y >= foot - 9 ? trim : steel;
        return 0;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = Sheet;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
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
        KillOnOffscreen = CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Velocity = Vector.NULL_VECTOR;
        Enter(ChimeraState.Suspended);
        ShowPose(0);
    }

    public void RequestRelease()
    {
        if (Phase == ChimeraState.Suspended)
            release = true;
    }

    private void Enter(ChimeraState phase)
    {
        Phase = phase;
        if (phase is ChimeraState.Suspended or ChimeraState.Opening or ChimeraState.Dismounting or ChimeraState.Exploding)
            drillCharge = 0;
        if (phase is not (ChimeraState.Jumping or ChimeraState.Falling or ChimeraState.FrogHop))
            airShotTicks = 0;
        if (phase == ChimeraState.Falling) motion.BeginFall();
        if (phase is ChimeraState.Landing or ChimeraState.Idle or ChimeraState.DashEnd or ChimeraState.Opening)
            dashMomentum = false;
        ticks = 0;
    }

    private void ShowPose(int pose)
    {
        SetCurrentAnimationByName("Original", pose);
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
    private Direction LiftContact => lift?.Target?.GetVehicleContact(this) ?? Direction.NONE;
    public override bool Landed => Velocity.Y >= 0 && LiftContact == Direction.DOWN || base.Landed;
    public override bool BlockedUp => LiftContact == Direction.UP || base.BlockedUp;
    public override bool BlockedLeft => LiftContact == Direction.LEFT || base.BlockedLeft;
    public override bool BlockedRight => LiftContact == Direction.RIGHT || base.BlockedRight;

    public void ReadRiderInput(Player player, Keys input, Keys edge)
    {
        if (player != Rider) return;
        held = input;
        pressed = edge;
    }

    public void RiderDetached(Player player)
    {
        if (player != Rider) return;
        rider = null;
        held = pressed = Keys.NONE;
        Velocity = Vector.NULL_VECTOR;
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
        rider = Engine.Entities.GetReferenceTo(player);
        Enter(ChimeraState.Boarding);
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
        SynchronizeRider();
        InvisibleOnNextFrame = (DamageCooldown & 1) != 0 || Overheating && warningTicks == warningInterval;
        if (!StationHeld) ResolveCombat();
    }

    protected override void OnDeath()
    {
        Rider?.DismountVehicle((0, -FixedSingle.FromSubpixels(JumpSpeed)));
        base.OnDeath();
    }

    protected override void DoPhysics()
    {
        if (move) base.DoPhysics();
    }

    protected override Vector IntegratePhysicsVelocity(bool landed, bool blockedUp) =>
        horizontalOnly && Phase == ChimeraState.DrillRelease ? (FixedSingle.FromSubpixels(Direction.GetHorizontalSignal() * DashSpeed), 0) :
        horizontalOnly ? (Velocity.X, 0) : Velocity;

    protected override void OnThink()
    {
        base.OnThink();
        move = horizontalOnly = false;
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
            if (entity is X3RideArmorShot shot && shot.Shooter == this &&
                (shot.Alive || shot.Spawning) && !shot.MarkedToRemove)
                active++;
        if (!X3RideArmorShotControl.CanFire(active)) return false;
        for (int index = 1; index >= 0; index--)
        {
            // Launch sets the muzzle position. A configured Origin would be
            // restored over the offset by Entity.OnPostSpawn.
            if (!Engine.Entities.TryCreate<X3RideArmorShot>(out var created)) break;
            created.Target.Launch(this, index);
        }
        return true;
    }

    private void UpdateVehicle()
    {
        int age = ticks++;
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
                ShowPose(age < 8 ? 3 : age < 16 ? 4 : age < 24 ? 2 : 1);
                if (age >= 24) Enter(ChimeraState.Empty);
                return;
            case ChimeraState.Empty:
                if (age == 0) return;
                if (!Landed) Enter(ChimeraState.Falling);
                else TryBoard();
                return;
            case ChimeraState.Boarding:
                ShowPose(age < 8 ? 1 : age < 14 ? 2 : age < 18 ? 4 : 3);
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
                ShowPose(age < 4 || age >= 15 ? 3 : 4);
                if (age >= 17) Enter(ChimeraState.Idle);
                return;
            case ChimeraState.Punch:
            case ChimeraState.DashPunch:
            case ChimeraState.AirPunch:
                UpdatePunch();
                return;
            case ChimeraState.Dismounting:
                Rider.DismountVehicle((0, -FixedSingle.FromSubpixels(JumpSpeed)));
                return;
        }

        // $03:99EC advances selector 03, then $02:D7F3 integrates X only.
        // The Y impulse is stored until the first nonzero pose flag.
        if (Phase == ChimeraState.Jumping && Model != RideArmorModels.Frog && age < 8)
        {
            ShowPose(age < 4 ? 3 : 7);
            horizontalOnly = move = age > 0 && Velocity.X != 0;
            return;
        }

        if (Rider != null && held.HasUp() && pressed.HasJump())
        {
            Enter(ChimeraState.Dismounting);
            return;
        }
        int horizontal = held.HasLeft() ? -1 : held.HasRight() ? 1 : 0;
        if (Model == RideArmorModels.Frog && Phase is ChimeraState.Swimming or ChimeraState.FrogHop or ChimeraState.Jumping)
        {
            if (pressed.HasShot() && !busy)
            {
                if (Phase == ChimeraState.Swimming)
                {
                    if (age > 0) FirePair(); // $03:986D bypasses the air selector.
                }
                else if (age >= 8)
                {
                    if (FirePair()) airShotTicks = 18;
                    return;
                }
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
                FirePair();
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
                ShowPose(5);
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
            else if (FirePair()) airShotTicks = 18;
            return;
        }
        if (horizontal != 0)
            Direction = horizontal < 0 ? Direction.LEFT : Direction.RIGHT;
        var vx = FixedSingle.FromSubpixels(horizontal * AirSpeed);
        if (Phase == ChimeraState.Jumping)
        {
            ShowPose(7);
            if (BlockedUp || Velocity.Y >= 0 || X3RideArmorMotion.CutAscent(Model, held.HasJump()))
            {
                Velocity = Vector.NULL_VECTOR;
                Enter(ChimeraState.Falling);
                return;
            }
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
            ShowPose(Rider == null ? 0 : 7);
            move = true;
            return;
        }

        Velocity = Vector.NULL_VECTOR;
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
                ShowPose(age >= 3 ? 4 : 3);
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
            ShowPose(5 + (age / 8 & 1));
            Velocity = (vx, 0);
            move = true;
        }
        else if (Phase == ChimeraState.DashEnd && age < 20)
            ShowPose(age < 16 ? 5 : 4);
        else if (Phase != ChimeraState.Landing || age >= 14)
        {
            ShowPose(3);
            if (Phase != ChimeraState.Idle) Enter(ChimeraState.Idle);
        }
        else ShowPose(age >= 3 ? 4 : 3);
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
            ShowPose(swim ? 7 : 3);
            return;
        }
        ShowPose(swim || age >= 4 ? 7 : 3);
        // Selector 03 has two four-tick poses before flag 01. The swim
        // action bypasses this delay and integrates on its second dispatch.
        if (!swim && age < 8) return;
        if (Landed && Velocity.Y >= 0)
        {
            Enter(ChimeraState.Landing);
            Velocity = Vector.NULL_VECTOR;
            PlayCue(0x32);
            return;
        }
        var next = Velocity;
        if (BlockedUp && next.Y < 0) next = (next.X, 0);
        if (swim)
        {
            bool descending = next.Y >= 0;
            if (!motion.Swim(Direction.GetHorizontalSignal(), pressed.HasDash(), ref next))
            {
                Velocity = Vector.NULL_VECTOR;
                Enter(ChimeraState.Falling);
                return;
            }
            if (descending && next.Y < 0)
            {
                // $03:98C1 jumps back to impulse setup and returns before integration.
                Velocity = next;
                return;
            }
        }
        else
        {
            if (motion.Submerged && horizontal != 0)
                Direction = horizontal < 0 ? Direction.LEFT : Direction.RIGHT;
            next = (motion.Steer(next.X, horizontal), next.Y);
        }
        Velocity = (next.X, FallStep(next.Y));
        move = true;
    }

    private void UpdateSubmersion()
    {
        var sample = Origin.RoundToFloor() + (0, -16);
        int? surface = X3Water.Surface(Engine.CurrentStage, Engine.Camera?.Left.Floor() ?? 0,
            Engine.CurrentGame == OriginalGame.X3);
        bool wet = InDynamicWater(sample) || (surface.HasValue ? sample.Y >= surface.Value : Underwater);
        if (!motion.UpdateWater(Model, wet, Overheating)) return;
        // Short-circuit damage bypasses enemy contact cooldown and recoil.
        if (Health <= 8) BeginOverheat();
        Health = Health > 8 ? Health - 8 : 0;
    }

    private FixedSingle VehicleGravity => FixedSingle.FromSubpixels(motion.Submerged ? 0x20 : 0x40);
    private void PlayCue(byte cue) => Engine.PlayNativeSound(OriginalGame.X3, cue, "Chimera", nameof(ChimeraRideArmor));
}
