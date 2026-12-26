using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using Vector = XSharp.Math.Fixed.Geometry.Vector;

namespace XSharp.Bosses.X3;

/// <summary>X3 event $53. One Advance per body update. Positive Y points down.</summary>
[XSharp.Serialization.Serializable]
public sealed class BlastHornetControl
{
    public enum Phase
    {
        Waiting, Loading, Delay, Descent, EntryPause, EntryPose, EntryRecovery, Fill,
        Rise, Orbit, DiveWindup, Dive, Pullback, Return,
        PrepareVolley, VolleyRelease, VolleyEnd,
        TrackerDelay, TrackerWindup, TrackerPose, Signal, Dispatch, BeeDelay, EndSignal, WaitForBees,
        Defeat, Fall, Explosions, Exit, Removed
    }

    public enum ShotKind { None, Volley, Bee, Tracker }

    /// <summary>Contact is a post-move terrain result. Damage is the resolved loss after the action.
    /// RandomByte is consumed only when UsedRandom is true. Child callbacks precede the body update.</summary>
    public readonly record struct Input(
        Vector Camera, Vector Player, int LogicCounter = 1, byte RandomByte = 0,
        int Level = 0, bool PlayerBusy = false, bool AlreadyCleared = false,
        bool Loading = false, bool EffectSlotFree = true, int FreeShots = 8,
        bool Contact = false, Vector? CorrectedOrigin = null, int Damage = 0,
        bool VolleyActive = false, bool TrackerFinished = false, int ReturnedBees = 0,
        bool DefeatComplete = false, Func<byte>? Draw = null);

    /// <summary>Projectile $21 requests. Volley arguments increment for each allocated slot.</summary>
    public readonly record struct ShotBatch(ShotKind Kind, Vector Origin, int Attempts, int Count, int FirstArgument);

    public readonly record struct Output(
        bool StartEncounter = false, bool SpawnEntryEffect = false, bool FillPulse = false,
        bool ReleasePlayer = false, bool UsedRandom = false, ShotBatch Shots = default, bool Remove = false);

    public Phase State { get; private set; }
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public Vector ReturnTarget { get; private set; }
    public bool FacingRight { get; private set; }
    public int Health { get; private set; }
    public int ContactDamage { get; private set; }
    public int Timer { get; private set; }
    public int OrbitIndex { get; private set; }
    public int BeesRemaining { get; private set; }
    public int Animation { get; private set; }
    public int AnimationAge { get; private set; }

    public BlastHornetGravityControl Gravity { get; private set; } = new();
    public int FlashTicks { get; private set; }
    public int Receiver { get; private set; } = 0x12;
    private int braking;
    private bool reverse, trackerFinished, beesReturned, landed;

    public BlastHornetControl(Vector placement) => Origin = placement;

    // $3F:B041. Only the control markers and loops are needed here.
    public bool ReleaseMarker => Animation switch
    {
        5 => AnimationAge is >= 23 and < 26,
        10 => AnimationAge is >= 4 and < 7,
        _ => false
    };

    public bool EndMarker => Animation switch
    {
        1 => AnimationAge >= 104,
        4 => AnimationAge == 3,
        5 => AnimationAge == 49,
        6 => AnimationAge >= 71,
        7 or 9 => AnimationAge >= 21,
        8 => AnimationAge >= 64,
        10 => AnimationAge >= 23,
        11 => AnimationAge >= 10,
        _ => false
    };

    private void Select(int animation)
    {
        Animation = animation;
        AnimationAge = 0;
    }

    private void TickAnimation()
    {
        int period = Animation switch
        {
            1 => 224, 4 => 4, 5 => 50, 6 => 87, 7 => 23, 8 => 66,
            9 => 51, 10 => 27, 11 => 12, _ => 0
        };
        if (period > 0 && ++AnimationAge == period)
            AnimationAge = Animation == 6 ? 71 : 0;
    }

    internal void TakeHit(int health)
    {
        Health = System.Math.Max(0, health);
        if (Health == 0)
        {
            State = Phase.Defeat;
            Select(8);
        }
        else
        {
            Receiver = 1;
            FlashTicks = 60;
        }
    }

    internal BlastHornetGravityControl.Result AdvanceGravity(int clock, bool fieldActive, bool chargedFlag,
        Func<Vector, Vector?> floor)
    {
        var result = Gravity.Advance(Origin, Velocity, Health, clock, fieldActive, floor, chargedFlag);
        Origin = result.Position;
        Velocity = result.Velocity;
        Health = result.Health;
        FlashTicks = Gravity.FlashTicks;
        if (result.StartPose) Select(8);
        switch (result.Transition)
        {
            case BlastHornetGravityControl.Transition.Defeat:
                TakeHit(0);
                TickAnimation();
                break;
            case BlastHornetGravityControl.Transition.Resume:
                State = Phase.Pullback;
                Select(4);
                break;
            default:
                if (result.TickAnimation) TickAnimation();
                break;
        }
        return result;
    }

    public Output Advance(Input input, Action? resolveContacts = null)
    {
        switch (State)
        {
            case Phase.Waiting:
                if (input.Level != 12 && input.AlreadyCleared)
                    return Remove();
                if (input.Level == 12 && input.PlayerBusy)
                    return default;
                State = Phase.Loading;
                return new(StartEncounter: true);

            case Phase.Loading:
                if (input.Loading)
                    return default;
                // $39:9CCC samples the facing before assigning the camera-relative position.
                Face(input.Player);
                Origin = input.Camera.RoundToFloor() + (208, -32) + (Origin - Origin.RoundToFloor());
                Velocity = (0, 6);
                ContactDamage = 3;
                Timer = 60;
                State = Phase.Delay;
                Select(4);
                return new(SpawnEntryEffect: input.EffectSlotFree);

            case Phase.Removed:
                return default;
            case Phase.Exit:
                return Remove();
            case Phase.Defeat:
                Velocity = Vector.NULL_VECTOR;
                Timer = 30;
                State = Phase.Fall;
                return default;
            case Phase.Fall:
            case Phase.Explosions:
                AdvanceDefeat(input);
                return default;
        }

        bool fighting = (int) State >= (int) Phase.Rise;
        if (fighting && FlashTicks > 0 && --FlashTicks == 0) Receiver = 0x12;
        Output result = fighting ? AdvanceFight(input) : AdvanceEntry();
        if (fighting)
        {
            resolveContacts?.Invoke();
            if (input.Damage > 0) TakeHit(Health - input.Damage);
        }

        // $39:9D30 and $39:9DF6 both test the incoming marker before $04:B94A.
        TickAnimation();
        return result;
    }

    private Output AdvanceEntry()
    {
        switch (State)
        {
            case Phase.Delay:
                if (--Timer == 0)
                {
                    Timer = 18;
                    braking = 44;
                    State = Phase.Descent;
                }
                break;
            case Phase.Descent:
                if (Timer > 0)
                {
                    Timer--;
                    Origin += Velocity;
                }
                else if (--braking != 0)
                {
                    Velocity -= (0, FixedSingle.FromSubpixels(64));
                    Origin += Velocity;
                }
                else
                {
                    Timer = 20;
                    State = Phase.EntryPause;
                }
                break;
            case Phase.EntryPause:
                if (Timer > 0)
                    Timer--;
                else
                {
                    State = Phase.EntryPose;
                    Select(1);
                }
                break;
            case Phase.EntryPose when EndMarker:
                State = Phase.EntryRecovery;
                Select(7);
                break;
            case Phase.EntryRecovery when EndMarker:
                State = Phase.Fill;
                Timer = 2;
                Select(4);
                break;
            case Phase.Fill:
                if (--Timer != 0)
                    break;
                if (Health < 32)
                {
                    Health++;
                    Timer = 2;
                    return new(FillPulse: true);
                }

                Timer = 30;
                State = Phase.Rise;
                return new(ReleasePlayer: true);
        }
        return default;
    }

    private Output AdvanceFight(Input input)
    {
        switch (State)
        {
            case Phase.Rise:
                int y = Origin.Y.Floor() & 255;
                Origin += (0, y < 2 ? 254 : -2);
                if (Origin.Y.Floor() <= input.Camera.Y.Floor() + 88)
                    State = Phase.Orbit;
                break;

            case Phase.Orbit:
                Face(input.Player);
                Fly(input.LogicCounter, false);
                if (OrbitIndex is 16 or 144)
                {
                    if (((input.Draw?.Invoke() ?? input.RandomByte) & 15) != 0)
                    {
                        State = Phase.DiveWindup;
                        Select(6);
                    }
                    return new(UsedRandom: true);
                }
                break;

            case Phase.DiveWindup when EndMarker:
                Face(input.Player);
                Velocity = AimVelocity(input.Player, 2);
                ContactDamage = 8;
                State = Phase.Dive;
                break;
            case Phase.Dive:
                Origin += Velocity;
                if (input.Contact)
                {
                    Origin = input.CorrectedOrigin ?? Origin;
                    ContactDamage = 3;
                    State = Phase.Pullback;
                    Select(7);
                }
                break;
            case Phase.Pullback when EndMarker:
                Select(4);
                OrbitIndex = ((input.Draw?.Invoke() ?? input.RandomByte) & 128) + 16;
                // $39:9F1C uses the table Y directly. Only ordinary flight adds eight.
                ReturnTarget = PathPoint(OrbitIndex, 0);
                Velocity = AimVelocity(ReturnTarget, 1);
                FacingRight = Velocity.X >= 0;
                State = Phase.Return;
                return new(UsedRandom: true);
            case Phase.Return:
                ReturnToPath(input);
                break;

            case Phase.PrepareVolley:
                State = Phase.VolleyRelease;
                Select(5);
                break;
            case Phase.VolleyRelease when ReleaseMarker:
                int first = (Aim(input.Player) - 2) & 31;
                // $39:A013..A01D decrements $39 for all five attempts,
                // even when the shot pool has no remaining slots.
                Timer = 0;
                State = Phase.VolleyEnd;
                return Shoot(input, ShotKind.Volley, 32, -15, 5, first);
            case Phase.VolleyEnd when EndMarker:
                Select(4);
                State = Phase.Orbit;
                break;

            case Phase.TrackerDelay:
            case Phase.TrackerWindup:
            case Phase.TrackerPose:
            case Phase.Signal:
            case Phase.Dispatch:
            case Phase.BeeDelay:
            case Phase.EndSignal:
            case Phase.WaitForBees:
                return AdvanceTracker(input);
        }
        return default;
    }

    private void ReturnToPath(Input input)
    {
        Origin += Velocity;
        // $39:9F98 tests each target-minus-position independently in [-2, 1].
        Vector delta = ReturnTarget - Origin.RoundToFloor();
        Velocity = new Vector(InWindow(delta.X) ? 0 : Velocity.X, InWindow(delta.Y) ? 0 : Velocity.Y);
        if (Velocity != Vector.NULL_VECTOR)
            return;

        reverse = !reverse;
        if (!input.VolleyActive)
            Face(input.Player);
        State = Health < 20 ? Phase.TrackerDelay : input.VolleyActive ? Phase.Orbit : Phase.PrepareVolley;

        static bool InWindow(FixedSingle distance) => distance >= -2 && distance < 2;
    }

    private Output AdvanceTracker(Input input)
    {
        Face(input.Player);
        Fly(input.LogicCounter, true);
        trackerFinished |= input.TrackerFinished;
        if (input.ReturnedBees > 0 && BeesRemaining < 4)
        {
            BeesRemaining = System.Math.Min(4, BeesRemaining + input.ReturnedBees);
            beesReturned = BeesRemaining == 4;
        }

        switch (State)
        {
            case Phase.TrackerDelay:
                Timer = (Timer - 1) & 255;
                if (Timer != 0)
                    break;
                BeesRemaining = 4;
                trackerFinished = beesReturned = false;
                Timer = 40;
                State = Phase.TrackerWindup;
                return Shoot(input, ShotKind.Tracker, 8, -24, 1, 0);
            case Phase.TrackerWindup:
                if (--Timer == 0)
                {
                    Select(9);
                    State = Phase.TrackerPose;
                }
                break;
            case Phase.TrackerPose when EndMarker:
                Select(10);
                State = Phase.Signal;
                break;
            case Phase.Signal when ReleaseMarker:
                State = Phase.Dispatch;
                break;
            case Phase.Dispatch:
                // $39:A091 checks the tracker flags before comparing raw
                // capacity against $04. All bees returned is $84, not $04.
                if (trackerFinished && (beesReturned || BeesRemaining != 4))
                {
                    Select(11);
                    State = Phase.EndSignal;
                    break;
                }
                // $39:A09F returns in dispatch while all four bees are out.
                if (BeesRemaining == 0)
                    break;
                State = Phase.BeeDelay;
                if (input.FreeShots > 0)
                    BeesRemaining--;
                return Shoot(input, ShotKind.Bee, 16, 20, 1, 0x80 | BeesRemaining);
            case Phase.BeeDelay when EndMarker:
                State = Phase.Signal;
                break;
            case Phase.EndSignal when EndMarker:
                Select(4);
                State = Phase.WaitForBees;
                break;
            case Phase.WaitForBees when beesReturned:
                Timer = 30;
                State = Phase.TrackerDelay;
                break;
        }
        return default;
    }

    private Output Shoot(Input input, ShotKind kind, int dx, int dy, int attempts, int first)
    {
        Vector position = Origin.RoundToFloor() + (FacingRight ? dx : -dx, dy);
        int count = System.Math.Clamp(input.FreeShots, 0, attempts);
        return new(Shots: new ShotBatch(kind, position, attempts, count, first));
    }

    private void AdvanceDefeat(Input input)
    {
        if (!landed)
        {
            Velocity += (0, FixedSingle.FromSubpixels(64));
            Origin += Velocity;
            // $39:A120 skips the countdown until the landing update.
            if (!input.Contact)
                return;
            landed = true;
            Origin = input.CorrectedOrigin ?? Origin;
        }
        if (Timer > 0)
            Timer--;
        else
            State = input.DefeatComplete ? Phase.Exit : Phase.Explosions;
    }

    private Output Remove()
    {
        State = Phase.Removed;
        return new(Remove: true);
    }

    private void Face(Vector player) => FacingRight = player.X.Floor() >= Origin.X.Floor();

    private void Fly(int clock, bool tracking)
    {
        int step = (tracking || reverse) && (clock & 1) == 0 ? 2 : 1;
        OrbitIndex = (OrbitIndex + (!tracking && reverse ? -step : step)) & 255;
        Origin = PathPoint(OrbitIndex, 8) + (Origin - Origin.RoundToFloor());
    }

    private Vector PathPoint(int index, int yOffset) =>
        new((Origin.X.Floor() & ~255) + PathX[index], (Origin.Y.Floor() & ~255) + PathY[index & 127] + yOffset);

    // $04:D308/D323 with X3 octants at $06:B42C and components at $06:E18E.
    private int Aim(Vector target) => Aim(Origin, target);

    public static int Aim(Vector origin, Vector target) => NativeAim32.Select(
        (ushort) origin.X.Floor(), (ushort) origin.Y.Floor(), (ushort) target.X.Floor(), (ushort) target.Y.Floor(),
        static index => Octants[index]);

    private Vector AimVelocity(Vector target, int scale) => VelocityFor(Aim(target)) * scale;

    public static Vector VelocityFor(int angle) =>
        new(FixedSingle.FromSubpixels(Component(angle)), FixedSingle.FromSubpixels(-Component(angle + 8)));

    private static int Component(int angle)
    {
        ReadOnlySpan<int> quarter = [0, 124, 228, 307, 361, 409, 457, 496, 512];
        int step = angle & 15;
        int value = quarter[step > 8 ? 16 - step : step];
        return (angle & 16) == 0 ? value : -value;
    }

    private static ReadOnlySpan<byte> Octants =>
    [
        0, 1, 2, 3, 4, 0, 0, 0, 8, 7, 6, 5, 4, 0, 0, 0,
        16, 15, 14, 13, 12, 0, 0, 0, 8, 9, 10, 11, 12, 0, 0, 0,
        0, 31, 30, 29, 28, 0, 0, 0, 24, 25, 26, 27, 28, 0, 0, 0,
        16, 17, 18, 19, 20, 0, 0, 0, 24, 23, 22, 21, 20, 0, 0, 0
    ];

    // Integer coordinate paths indexed by $39:A160. X uses the whole byte,
    // Y repeats after 128 entries. The tables include asymmetric steps.
    private static ReadOnlySpan<byte> PathX =>
    [
        208, 208, 208, 208, 208, 207, 207, 206, 206, 205, 204, 203, 202, 201, 200, 198,
        197, 196, 194, 193, 192, 190, 188, 187, 185, 183, 182, 180, 178, 176, 174, 172,
        170, 168, 166, 164, 162, 160, 158, 156, 155, 153, 151, 149, 147, 146, 144, 143,
        141, 140, 138, 137, 135, 134, 133, 132, 131, 130, 129, 128, 127, 127, 126, 126,
        125, 125, 124, 124, 123, 123, 122, 122, 121, 120, 119, 119, 118, 116, 115, 114,
        113, 111, 110, 109, 107, 106, 104, 103, 102, 100, 98, 96, 94, 92, 91, 89,
        87, 85, 83, 81, 79, 77, 77, 73, 71, 69, 67, 66, 64, 62, 61, 59,
        57, 56, 55, 53, 52, 51, 49, 48, 47, 46, 45, 44, 43, 43, 42, 42,
        41, 41, 41, 41, 41, 42, 42, 43, 43, 44, 45, 46, 47, 48, 49, 51,
        52, 53, 55, 56, 57, 59, 61, 62, 64, 66, 67, 69, 71, 73, 75, 77,
        79, 81, 83, 85, 87, 89, 91, 92, 94, 96, 98, 100, 102, 103, 105, 106,
        108, 109, 111, 112, 114, 115, 116, 117, 118, 119, 120, 121, 122, 122, 123, 123,
        124, 124, 125, 125, 126, 126, 127, 127, 128, 129, 130, 130, 131, 133, 134, 135,
        136, 138, 139, 140, 142, 143, 145, 147, 148, 150, 152, 153, 155, 157, 159, 161,
        163, 165, 167, 169, 171, 173, 175, 177, 179, 181, 182, 184, 186, 188, 189, 191,
        192, 194, 195, 197, 198, 199, 200, 202, 203, 204, 205, 205, 206, 207, 207, 208
    ];

    private static ReadOnlySpan<byte> PathY =>
    [
        79, 77, 75, 73, 71, 69, 67, 65, 63, 61, 59, 57, 56, 54, 52, 51,
        49, 48, 46, 45, 44, 42, 41, 40, 39, 38, 37, 36, 35, 35, 34, 34,
        33, 33, 33, 33, 33, 34, 34, 35, 35, 36, 37, 38, 39, 40, 41, 42,
        44, 45, 46, 48, 49, 51, 52, 54, 56, 57, 59, 61, 63, 65, 67, 69,
        71, 72, 74, 76, 78, 80, 82, 84, 86, 88, 90, 91, 93, 95, 96, 98,
        100, 101, 102, 104, 105, 107, 108, 109, 111, 112, 113, 113, 114, 115, 115, 116,
        116, 116, 116, 116, 116, 116, 115, 115, 114, 113, 113, 112, 111, 110, 108, 107,
        106, 105, 103, 102, 100, 99, 97, 96, 94, 92, 90, 89, 87, 85, 83, 81
    ];
}
