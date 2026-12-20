using XSharp.Math.Fixed;
using Vector = XSharp.Math.Fixed.Geometry.Vector;

namespace XSharp.Bosses.X3;

public enum VoltCatfishPhase
{
    WaitForRoom, WaitForTransition, Drop, Landing, Intro, Fill, IdleStart, Idle,
    JumpStart, JumpWindup, Jump, JumpLanding, SingleStart, SingleWindup, SingleRecovery,
    VolleyStart, FirstVolley, WaitForSecond, SecondVolley, WaitForPull, Pull, FinishVolley,
    ChargeStart, ChargeWindup, ChargeJump, ChargeLanding, ChargeDelay, ChargeWind,
    ChargePause, Pulsing, DashStart, Dash, StunStart, Stunned, Defeated, Skipped
}

public enum VoltCatfishProjectile { None, Single, FirstVolley, SecondVolley, Finisher, Pulse, ChargePair }

[Flags]
public enum VoltCatfishSignal { None = 0, First = 1, Second = 2, Finish = 4 }

/// <summary>Stage pixels, including the resolved integer origin on an axis with a terrain hit.
/// Damage and deflection are results of the external weapon resolver. RandomBit is the low bit
/// returned by the shared RNG, sampled only at jump recovery.</summary>
public readonly record struct VoltCatfishInput(Vector Camera, int PlayerX)
{
    public byte PlayerState { get; init; }
    public bool Rematch { get; init; }
    public bool AlreadyCleared { get; init; }
    public bool TransitionBusy { get; init; }
    public Func<Vector, Vector, bool, VoltCatfishTerrain.Contact>? Terrain { get; init; }
    public int? FloorY { get; init; }
    public int? WallX { get; init; }
    public bool RandomBit { get; init; }
    public VoltCatfishSignal Signals { get; init; }
    public byte FreeProjectileSlots { get; init; }
    public bool PullBlocked { get; init; }
    public byte Damage { get; init; }
    public bool Weakness { get; init; }
    public bool Deflected { get; init; }
}

/// <summary>X3 USA event $58, $13:EA67..F238. One update per Step. Position and stored
/// velocity use positive Y downward. AnimationAge counts script advances since selection.</summary>
[XSharp.Serialization.Serializable]
public sealed class VoltCatfishControl
{
    public const byte EventId = 0x58;
    public const byte ProjectileId = 0x27;

    public VoltCatfishPhase Phase { get; private set; }
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public bool FacingRight { get; private set; }
    public int Animation { get; private set; }
    public int AnimationAge { get; private set; }
    public byte Pose => CurrentFrame.Pose;
    public byte FrameTime { get; private set; }
    public bool Airborne => airborne;
    public int FlashTime => receiverTimer;
    public int Timer { get; private set; }
    public int Health { get; private set; }
    public int Receiver { get; private set; }
    public int ContactDamage { get; private set; }

    // Requests last for one update. A zero count still consumes the release marker.
    public VoltCatfishProjectile Projectile { get; private set; }
    public int ProjectileCount { get; private set; }
    public byte Sound { get; private set; }
    public byte HitSound { get; private set; }
    public bool LandingEffects { get; private set; }
    public bool ChargeEffect { get; private set; }
    public int PlayerDeltaX { get; private set; }
    public int ShakeTicks { get; private set; }

    private byte frameIndex;
    private int landings, groups, receiverTimer, savedReceiver;
    private bool airborne;
    private VoltCatfishSignal signals;

    public VoltCatfishControl() { }
    public VoltCatfishControl(Vector placement) => Origin = placement;

    public int ProjectileIndex(int index)
    {
        if ((uint) index >= ProjectileCount)
            throw new ArgumentOutOfRangeException(nameof(index));
        return Projectile switch
        {
            VoltCatfishProjectile.FirstVolley or VoltCatfishProjectile.SecondVolley => 2 - index,
            VoltCatfishProjectile.Finisher => 1 - index,
            _ => index
        };
    }

    // Assembly $AE at $3F:BA24. Selector 10 continues into 11, whose
    // relative branch repeats poses 19..34 without the initial hold.
    private readonly record struct Frame(byte Duration, byte Pose, byte Flags = 0);
    private sealed record Script(int RepeatFrom, Frame[] Frames);
    private static readonly Dictionary<int, Script> Scripts = new()
    {
        [0] = new(0, [new(8, 0), new(8, 1, 0x80)]),
        [2] = new(0, [new(8, 0), new(8, 4), new(4, 5), new(255, 6, 0x80)]),
        [3] = new(0, [new(6, 7), new(6, 7, 0x80)]),
        [4] = new(0, [new(8, 8), new(8, 9, 0x80)]),
        [5] = new(0, [new(255, 10, 0x80)]),
        [6] = new(0, [new(6, 11), new(6, 12), new(255, 13, 0x80)]),
        [7] = new(0, [new(4, 14), new(4, 15), new(8, 0, 0x80)]),
        [8] = new(0, [new(8, 4), new(4, 5, 0x40), new(60, 6, 0x80)]),
        [9] = new(0, [new(8, 16), new(6, 17, 0x40), new(255, 17, 0x80)]),
        [10] = new(1, [new(10, 18), new(2, 19), new(2, 20), new(2, 21), new(2, 22),
            new(2, 23), new(2, 24), new(2, 25), new(2, 26), new(2, 27), new(2, 28),
            new(2, 29), new(2, 30), new(2, 31), new(2, 32), new(2, 33), new(2, 34, 0x80)]),
        [12] = new(0, [new(12, 35), new(12, 35, 0x40), new(255, 36, 0x80)]),
        [14] = new(0, [new(60, 35), new(6, 37), new(6, 38), new(255, 39, 0x80)]),
        [15] = new(0, [new(2, 40), new(2, 41, 0x80)]),
        [16] = new(0, [new(30, 42, 0x80)]),
        [17] = new(0, [new(8, 9), new(255, 10, 0x80)])
    };

    private Frame CurrentFrame => Scripts[Animation].Frames[frameIndex];
    private bool EndMarker => (CurrentFrame.Flags & 0x80) != 0;
    private bool ReleaseMarker => (CurrentFrame.Flags & 0x40) != 0 && FrameTime == CurrentFrame.Duration;

    private void Select(int animation)
    {
        Animation = animation;
        AnimationAge = 0;
        frameIndex = 0;
        FrameTime = CurrentFrame.Duration;
    }

    public void Step(VoltCatfishInput input, Func<VoltCatfishContact.ResolvedHit?>? weapons = null,
        Func<bool>? nextRandom = null)
    {
        Sound = HitSound = 0;
        Projectile = VoltCatfishProjectile.None;
        ProjectileCount = PlayerDeltaX = ShakeTicks = 0;
        LandingEffects = ChargeEffect = false;

        switch (Phase)
        {
            case VoltCatfishPhase.Defeated:
            case VoltCatfishPhase.Skipped:
                return;
            case VoltCatfishPhase.WaitForRoom:
                if (!input.Rematch && input.AlreadyCleared)
                    Phase = VoltCatfishPhase.Skipped;
                else if (!input.Rematch || input.PlayerState == 0)
                    Phase = VoltCatfishPhase.WaitForTransition;
                return;
            case VoltCatfishPhase.WaitForTransition:
                if (input.TransitionBusy)
                    return;
                // $13:EB0D faces the player before writing the camera-relative origin.
                Face(input);
                // $13:EB12 writes only the integer words of the placement.
                Origin += (input.Camera.X.Floor() + 208 - Origin.X.Floor(),
                    input.Camera.Y.Floor() - 32 - Origin.Y.Floor());
                Velocity = (0, 3);
                Receiver = savedReceiver = 0x16;
                ContactDamage = 2;
                Select(4);
                Phase = VoltCatfishPhase.Drop;
                break;
            case VoltCatfishPhase.Drop:
                Origin += Velocity;
                if (Origin.Y.Floor() > input.Camera.Y.Floor() + 152 && ResolveTerrain(input).Grounded)
                {
                    Timer = 20;
                    Select(7);
                    Phase = VoltCatfishPhase.Landing;
                }
                break;
            case VoltCatfishPhase.Landing:
                if (Timer != 0)
                    Timer--;
                else
                {
                    Select(2);
                    Phase = VoltCatfishPhase.Intro;
                }
                break;
            case VoltCatfishPhase.Intro:
                if (EndMarker)
                {
                    Phase = VoltCatfishPhase.Fill;
                    Timer = 2;
                }
                break;
            case VoltCatfishPhase.Fill:
                if (--Timer == 0)
                {
                    Timer = 2;
                    if (Health < 32)
                    {
                        Health++;
                        Sound = 0x15;
                    }
                    else
                    {
                        Timer = 30;
                        Phase = VoltCatfishPhase.JumpStart;
                    }
                }
                break;
            default:
                // $13:EBEC updates the receiver, executes the body, then resolves hits.
                if (receiverTimer > 0 && --receiverTimer == 0)
                    Receiver = savedReceiver;
                signals |= input.Signals;
                Act(input, nextRandom);
                if (weapons?.Invoke() is { } hit)
                    input = input with { Damage = hit.Damage, Weakness = hit.Weakness, Deflected = hit.Reflected };
                ApplyHit(input);
                break;
        }
        // $04:B94A runs after decisions, including on an animation's selection tick.
        AnimationAge++;
        if (--FrameTime == 0)
        {
            frameIndex = EndMarker ? (byte) Scripts[Animation].RepeatFrom : (byte) (frameIndex + 1);
            FrameTime = CurrentFrame.Duration;
        }
    }

    private void Face(VoltCatfishInput input) => FacingRight = input.PlayerX >= Origin.X.Floor();

    private void Fall()
    {
        Velocity += (0, FixedSingle.FromSubpixels(64));
        Origin += Velocity;
    }

    private (bool Grounded, bool Wall) ResolveTerrain(VoltCatfishInput input)
    {
        // $04:C0F7 corrects integer position words, retaining the subpixels.
        if (input.Terrain is { } terrain)
        {
            Vector movement = Phase == VoltCatfishPhase.Dash ? (Velocity.X, 0) : Velocity;
            var hit = terrain(Origin, movement, airborne);
            Origin = hit.Position;
            if (hit.Grounded)
                airborne = false;
            return (hit.Grounded, hit.Wall);
        }
        if (input.WallX is int x)
            Origin += (x - Origin.X.Floor(), 0);
        if (input.FloorY is int y)
        {
            Origin += (0, y - Origin.Y.Floor());
            airborne = false;
        }
        return (input.FloorY.HasValue, input.WallX.HasValue);
    }

    private void Act(VoltCatfishInput input, Func<bool>? nextRandom)
    {
        switch (Phase)
        {
            case VoltCatfishPhase.IdleStart:
                Timer = 60;
                Phase = VoltCatfishPhase.Idle;
                break;
            case VoltCatfishPhase.Idle:
                if (--Timer >= 0)
                    break;
                Timer = 255;
                if (input.PlayerState == 0x74)
                    Phase = VoltCatfishPhase.IdleStart;
                else
                {
                    signals = VoltCatfishSignal.None;
                    Phase = Health < 16 ? VoltCatfishPhase.ChargeStart : VoltCatfishPhase.JumpStart;
                }
                break;
            case VoltCatfishPhase.JumpStart:
                Face(input);
                Velocity = (FacingRight ? 2 : -2, -6);
                landings = 2;
                Select(4);
                Phase = VoltCatfishPhase.JumpWindup;
                break;
            case VoltCatfishPhase.JumpWindup:
                if (EndMarker)
                {
                    Fall(); // $13:ED12 performs the first step without a collision call.
                    Select(4);
                    Phase = VoltCatfishPhase.Jump;
                }
                break;
            case VoltCatfishPhase.Jump:
                airborne = true;
                Fall();
                var contact = ResolveTerrain(input);
                if (contact.Grounded)
                {
                    LandingEffects = true;
                    if (--landings == 0)
                    {
                        Select(7);
                        Phase = VoltCatfishPhase.JumpLanding;
                    }
                    else
                    {
                        Velocity = (Velocity.X, -3);
                        Select(6);
                    }
                }
                else if (contact.Wall)
                    Velocity = (0, Velocity.Y);
                break;
            case VoltCatfishPhase.JumpLanding:
                if (EndMarker)
                {
                    Face(input);
                    Select(0);
                    Phase = (nextRandom?.Invoke() ?? input.RandomBit)
                        ? VoltCatfishPhase.VolleyStart : VoltCatfishPhase.SingleStart;
                }
                break;
            case VoltCatfishPhase.SingleStart:
                Timer = 60;
                Select(8);
                Phase = VoltCatfishPhase.SingleWindup;
                break;
            case VoltCatfishPhase.SingleWindup:
                if (ReleaseMarker)
                {
                    Fire(input, VoltCatfishProjectile.Single, 1);
                    Phase = VoltCatfishPhase.SingleRecovery;
                }
                break;
            case VoltCatfishPhase.SingleRecovery:
                if (EndMarker)
                    Idle();
                break;
            case VoltCatfishPhase.StunStart:
                if (airborne)
                    Velocity = Vector.NULL_VECTOR;
                receiverTimer = 180;
                Timer = 60;
                Phase = VoltCatfishPhase.Stunned;
                break;
            case VoltCatfishPhase.Stunned:
                if (airborne)
                {
                    Fall();
                    ResolveTerrain(input);
                }
                else if (--Timer == 0)
                {
                    Timer = 60;
                    Idle();
                }
                break;
            case VoltCatfishPhase.VolleyStart:
            case VoltCatfishPhase.FirstVolley:
            case VoltCatfishPhase.WaitForSecond:
            case VoltCatfishPhase.SecondVolley:
            case VoltCatfishPhase.WaitForPull:
            case VoltCatfishPhase.Pull:
            case VoltCatfishPhase.FinishVolley:
                Volley(input);
                break;
            default:
                Charge(input);
                break;
        }
    }

    private void Idle()
    {
        Select(0);
        Phase = VoltCatfishPhase.IdleStart;
    }

    private void Fire(VoltCatfishInput input, VoltCatfishProjectile projectile, int count)
    {
        // $13:EE10/EE47/EE7E request sound before trying the first allocation.
        Sound = projectile switch
        {
            VoltCatfishProjectile.FirstVolley => 0x3C,
            VoltCatfishProjectile.SecondVolley => 0x3D,
            VoltCatfishProjectile.Finisher => 0x3E,
            _ => 0
        };
        Projectile = projectile;
        ProjectileCount = System.Math.Min((int) input.FreeProjectileSlots, count);
        if (projectile is VoltCatfishProjectile.FirstVolley or VoltCatfishProjectile.SecondVolley or VoltCatfishProjectile.Finisher)
            Timer = (count - 1 - ProjectileCount) & 255;
    }

    private void Volley(VoltCatfishInput input)
    {
        switch (Phase)
        {
            case VoltCatfishPhase.VolleyStart:
                Face(input);
                if (FacingRight != ((Origin.X.Floor() & 128) == 0))
                {
                    Phase = VoltCatfishPhase.JumpStart;
                    break;
                }
                signals = VoltCatfishSignal.None;
                Select(9);
                Phase = VoltCatfishPhase.FirstVolley;
                break;
            case VoltCatfishPhase.FirstVolley:
                if (ReleaseMarker)
                    Fire(input, VoltCatfishProjectile.FirstVolley, 3);
                if (EndMarker)
                {
                    Select(0);
                    Phase = VoltCatfishPhase.WaitForSecond;
                }
                break;
            case VoltCatfishPhase.WaitForSecond:
                if ((signals & VoltCatfishSignal.First) != 0)
                {
                    Select(8);
                    Phase = VoltCatfishPhase.SecondVolley;
                }
                break;
            case VoltCatfishPhase.SecondVolley:
                if (ReleaseMarker)
                    Fire(input, VoltCatfishProjectile.SecondVolley, 3);
                if (EndMarker)
                {
                    Select(0);
                    Phase = VoltCatfishPhase.WaitForPull;
                }
                break;
            case VoltCatfishPhase.WaitForPull:
                if ((signals & VoltCatfishSignal.Second) != 0)
                {
                    Select(10);
                    Phase = VoltCatfishPhase.Pull;
                }
                break;
            case VoltCatfishPhase.Pull:
                if ((signals & VoltCatfishSignal.Finish) != 0)
                {
                    Fire(input, VoltCatfishProjectile.Finisher, 2);
                    Select(12);
                    Phase = VoltCatfishPhase.FinishVolley;
                }
                else if (!input.PullBlocked && FacingRight == ((input.PlayerX & 255) >= (Origin.X.Floor() & 255)))
                    PlayerDeltaX = FacingRight ? -1 : 1;
                break;
            case VoltCatfishPhase.FinishVolley:
                if (EndMarker)
                    Idle();
                break;
        }
    }

    private void Charge(VoltCatfishInput input)
    {
        switch (Phase)
        {
            case VoltCatfishPhase.ChargeStart:
                FacingRight = (Origin.X.Floor() & 128) == 0;
                int distance = input.Camera.X.Floor() + 128 - Origin.X.Floor();
                Velocity = (FixedSingle.FromSubpixels((short) (distance * 5)), -7);
                Select(3);
                Phase = VoltCatfishPhase.ChargeWindup;
                break;
            case VoltCatfishPhase.ChargeWindup:
                if (!EndMarker)
                    break;
                Select(4);
                Phase = VoltCatfishPhase.ChargeJump;
                goto case VoltCatfishPhase.ChargeJump;
            case VoltCatfishPhase.ChargeJump:
                airborne = true;
                if (Animation == 4 && Velocity.Y > 0)
                    Select(5);
                Fall();
                if (ResolveTerrain(input).Grounded)
                {
                    ShakeTicks = 10;
                    Select(7);
                    Phase = VoltCatfishPhase.ChargeLanding;
                }
                break;
            case VoltCatfishPhase.ChargeLanding:
                if (EndMarker)
                {
                    ChargeEffect = true;
                    Sound = 0x74;
                    Timer = 20;
                    Select(12);
                    Phase = VoltCatfishPhase.ChargeDelay;
                }
                break;
            case VoltCatfishPhase.ChargeDelay:
                if (--Timer == 0)
                {
                    Sound = 0x70;
                    Receiver = savedReceiver = 0x0D;
                    Select(14);
                    Phase = VoltCatfishPhase.ChargeWind;
                }
                break;
            case VoltCatfishPhase.ChargeWind:
                if (EndMarker)
                {
                    Timer = 20;
                    Fire(input, VoltCatfishProjectile.ChargePair, 2);
                    Phase = VoltCatfishPhase.ChargePause;
                }
                break;
            case VoltCatfishPhase.ChargePause:
                if (--Timer == 0)
                {
                    Sound = 0x71;
                    groups = 8;
                    Timer = ShakeTicks = 40;
                    Select(15);
                    Phase = VoltCatfishPhase.Pulsing;
                }
                break;
            case VoltCatfishPhase.Pulsing:
                // $13:EFD0 tests zero before decrement. Each group has 40 ticks and a boundary tick.
                if (Timer == 0)
                {
                    Sound = 0x48;
                    Timer = 40;
                    if (--groups == 0)
                        Phase = VoltCatfishPhase.DashStart;
                    else
                        ShakeTicks = 40;
                }
                else if ((--Timer & 15) == 0)
                    Fire(input, VoltCatfishProjectile.Pulse, 1);
                break;
            case VoltCatfishPhase.DashStart:
                Face(input);
                Velocity = (FacingRight ? 3 : -3, Velocity.Y);
                ContactDamage = 6;
                Select(17);
                Phase = VoltCatfishPhase.Dash;
                break;
            case VoltCatfishPhase.Dash:
                Origin += (Velocity.X, 0);
                if (ResolveTerrain(input).Wall)
                {
                    ContactDamage = 2;
                    Receiver = savedReceiver = 0x16;
                    Idle();
                }
                break;
        }
    }

    private void ApplyHit(VoltCatfishInput input)
    {
        // $13:EC14..EC63. A deflected weakness ($0E or $17) has a separate two-point path.
        int damage = input.Deflected ? (input.Weakness ? 2 : 0) : input.Damage;
        if (damage == 0)
            return;
        Health = System.Math.Max(0, Health - damage);
        if (Health == 0)
        {
            Select(16);
            Phase = VoltCatfishPhase.Defeated;
            return;
        }
        if (input.Weakness)
        {
            Timer = 60;
            Select(16);
            Phase = VoltCatfishPhase.StunStart;
        }
        HitSound = 0x21;
        receiverTimer = 60;
        Receiver = 1;
    }
}
