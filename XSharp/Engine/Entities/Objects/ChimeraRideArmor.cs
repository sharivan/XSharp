using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

public enum ChimeraState
{
    Suspended, Falling, Opening, Empty, Boarding, Idle, Walking, Jumping, Landing, Dashing, Dismounting
}

/// <summary>X3's hanger vehicle. The hanger requests release, but only the
/// vehicle dispatch commits ownership ($03:95FB).</summary>
public sealed class ChimeraRideArmor : Sprite, ILiftVehicle
{
    private const string Sheet = nameof(ChimeraRideArmor);
    private const int WalkSpeed = 0x130, JumpSpeed = 0x553;
    private EntityReference<Player> rider;
    private EntityReference<VerticalLift> lift;
    private Keys held, pressed;
    private bool release, move;
    private int ticks;
    public ChimeraState Phase { get; private set; }
    public Player Rider => rider;

    [Precache]
    internal static void Precache()
    {
        if (Engine.GetSpriteSheetByName(Sheet) == null)
            Engine.CreateGeneratedSpriteSheet(Sheet, 8, 64, VehiclePixel);
    }

    // Temporary industrial chassis. Poses distinguish open, occupied and moving vehicles.
    private static int VehiclePixel(int pose, int x, int y)
    {
        int dx = System.Math.Abs(x);
        const int steel = unchecked((int)0xFF637597), dark = unchecked((int)0xFF182139),
            trim = unchecked((int)0xFFF3AF33), glass = unchecked((int)0xFF62EDFF);
        if (pose == 0 && y < -20 && dx < 4) return steel;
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

    bool ILiftVehicle.AcceptsLiftContact => Phase != ChimeraState.Suspended;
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
        SynchronizeRider();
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

    protected override Vector IntegratePhysicsVelocity(bool landed, bool blockedUp) => Velocity;

    protected override void OnThink()
    {
        base.OnThink();
        move = false;
        if (Engine.Paused) return;
        if (Engine.Camera is { } camera && Phase != ChimeraState.Suspended)
        {
            var delta = Origin.RoundToFloor() - camera.LeftTop.RoundToFloor();
            if (delta.X < -128 || delta.X >= 384 || delta.Y < -96 || delta.Y >= 320)
            {
                Kill();
                return;
            }
        }
        UpdateVehicle();
        pressed = Keys.NONE;
    }

    private void UpdateVehicle()
    {
        int age = ticks++;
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
            case ChimeraState.Dismounting:
                Rider.DismountVehicle((0, -FixedSingle.FromSubpixels(JumpSpeed)));
                return;
        }

        if (Rider != null && held.HasUp() && pressed.HasJump())
        {
            Enter(ChimeraState.Dismounting);
            return;
        }
        int horizontal = held.HasLeft() ? -1 : held.HasRight() ? 1 : 0;
        int facing = Direction.GetHorizontalSignal();
        if (Phase == ChimeraState.Dashing)
        {
            if (age < 64 && held.HasDash() && horizontal != -facing && Landed &&
                !(facing < 0 ? BlockedLeft : BlockedRight))
            {
                Velocity = (FixedSingle.FromSubpixels(facing * 0x400), 0);
                ShowPose(5);
                move = true;
                return;
            }
            Velocity = Vector.NULL_VECTOR;
            Enter(ChimeraState.Idle);
            return;
        }

        if (horizontal != 0)
            Direction = horizontal < 0 ? Direction.LEFT : Direction.RIGHT;
        var vx = FixedSingle.FromSubpixels(horizontal * WalkSpeed);
        if (Phase == ChimeraState.Jumping)
        {
            ShowPose(age < 4 ? 3 : 7);
            if (BlockedUp || Velocity.Y >= 0)
            {
                Velocity = Vector.NULL_VECTOR;
                Enter(ChimeraState.Falling);
                return;
            }
            Velocity = (vx, age < 8 ? Velocity.Y : Velocity.Y + VehicleGravity);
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
            var limit = FixedSingle.FromSubpixels(0x580);
            Velocity = (vx, (Velocity.Y > limit ? limit : Velocity.Y) + VehicleGravity);
            ShowPose(Rider == null ? 0 : 7);
            move = true;
            return;
        }

        Velocity = Vector.NULL_VECTOR;
        if (Phase == ChimeraState.Falling)
        {
            Enter(Rider == null ? ChimeraState.Opening : ChimeraState.Landing);
            if (Rider != null) PlayCue(0x32);
            return;
        }
        if (pressed.HasDash())
        {
            Enter(ChimeraState.Dashing);
            PlayCue(0x30);
            return;
        }
        if (pressed.HasJump())
        {
            Velocity = (0, -FixedSingle.FromSubpixels(JumpSpeed));
            Enter(ChimeraState.Jumping);
            PlayCue(0x31);
            return;
        }
        if (horizontal != 0)
        {
            if (Phase != ChimeraState.Walking)
            {
                Enter(ChimeraState.Walking);
                return;
            }
            ShowPose(5 + (age / 8 & 1));
            Velocity = (vx, 0);
            move = true;
        }
        else if (Phase != ChimeraState.Landing || age >= 14)
        {
            ShowPose(3);
            if (Phase != ChimeraState.Idle) Enter(ChimeraState.Idle);
        }
        else ShowPose(age >= 3 ? 4 : 3);
    }

    private FixedSingle VehicleGravity => FixedSingle.FromSubpixels(Underwater ? 0x20 : 0x40);
    private void PlayCue(byte cue) => Engine.PlayNativeSound(OriginalGame.X3, cue, "Chimera", nameof(ChimeraRideArmor));
}
