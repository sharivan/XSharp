using XSharp.Enemies.Common.Native;
using XSharp.Gameplay.X1;

namespace XSharp.Bosses.X1;

internal enum KuwangerPhase
{
    Admission, Arrival, Sweep, Descent, FinalSweep, Charge, Ready,
    StartDash, WindUp, Dash, Rest, StartThrow, Throw, ThrowRecovery,
    StartWarp, FadeOut, Warp, FadeIn, WarpRecovery,
    StartGrab, Reach, Hold, Toss, GrabRecovery, Hurt, Defeat, Gone
}

[Flags]
internal enum KuwangerEvent
{
    None = 0, LockPlayer = 1, UnlockPlayer = 2, ChargeHealth = 4,
    RequestTrail = 8, SpawnHorn = 16, GrabPlayer = 32, PinPlayer = 64,
    LiftPlayer = 128, CeilingHit = 256, CancelGrab = 512, Hit = 1024,
    StartDefeat = 2048, Retire = 4096, SkipClearedRoom = 8192
}

// Integer map coordinates. WallX is the resolved position on a horizontal collision,
// Damage is the result of the shared weapon receiver, and GrabBlocked covers both locks.
internal readonly record struct KuwangerInput(
    int PlayerX, int PlayerY, int CameraLeft, bool OddFrame = false,
    bool Grounded = false, bool AtCeiling = false, bool GrabBlocked = false,
    int? WallX = null, bool HornSlotFree = true, bool Cleared = false,
    bool Fortress = false, int Damage = 0, bool HitFromRight = false,
    bool ExtendedHurt = false, bool CanHitHidden = false, bool DefeatFinished = false);

/// <summary>X1 event 05, $87:8A7E. Body and horn run in separate object slots.
/// Body positions are integer pixels, stored velocities and horn coordinates use 1/256 pixel.
/// AnimationAge counts script advances and pauses while holding the player.</summary>
[XSharp.Serialization.Serializable]
internal sealed class BoomerKuwangerControl
{
    internal KuwangerPhase Phase { get; private set; } = KuwangerPhase.Admission;
    internal int X { get; private set; }
    internal int Y { get; private set; }
    internal int Horizontal { get; private set; }
    internal int Upward { get; private set; }
    internal int Health { get; private set; }
    internal int Timer { get; private set; } = 60;
    internal int Animation { get; private set; }
    internal int AnimationAge { get; private set; }
    internal bool FacingRight { get; private set; }
    internal int WarpTarget { get; private set; }
    internal int Repeats { get; private set; }
    internal int Flicker { get; private set; }
    internal bool Hidden { get; private set; }
    internal int Invulnerability { get; private set; }
    internal int PinX => X + (FacingRight ? 32 : -32);
    internal const int LiftPixels = 8, CeilingDamage = 4, ContactDamage = 4;
    internal bool HornAway { get; private set; }
    internal bool HornCaught => caught;
    internal bool CanTouch { get; private set; }
    internal int HornX { get; private set; }
    internal int HornY { get; private set; }
    internal int HornHorizontal { get; private set; }
    internal int HornUpward { get; private set; }
    internal int Outbound { get; private set; }
    internal byte Heading { get; private set; }
    private int anchor, segment, dashLength;
    private bool lifting, grabLatched, hornPending, caught;
    private KuwangerPhase interrupted;

    internal BoomerKuwangerControl(int spawnX, int spawnY)
    {
        X = spawnX;
        Y = spawnY;
    }

    internal BoomerKuwangerControl Snapshot() => (BoomerKuwangerControl) MemberwiseClone();

    internal void CancelCapture()
    {
        lifting = grabLatched = false;
        if (Phase == KuwangerPhase.Hold) Phase = KuwangerPhase.Toss;
    }

    // $87:8E24 writes only the two integer words of the allocated slot.
    internal void RetainHornFractions(int x, int y)
    {
        HornX = (HornX & ~255) | (x & 255);
        HornY = (HornY & ~255) | (y & 255);
    }

    internal void CancelHornLaunch()
    {
        if (hornPending) hornPending = HornAway = false;
    }

    internal KuwangerEvent Advance(KuwangerInput input, Func<ushort> random,
        Func<KuwangerInput, KuwangerInput> resolveWeapons = null)
    {
        if (Phase == KuwangerPhase.Gone)
            return KuwangerEvent.None;
        if (Phase == KuwangerPhase.Defeat)
        {
            if (!input.DefeatFinished)
            {
                AnimationAge++;
                return KuwangerEvent.None;
            }
            Phase = KuwangerPhase.Gone;
            return KuwangerEvent.Retire;
        }
        if ((int) Phase <= (int) KuwangerPhase.Ready)
            return Enter(input);

        var events = Act(input, random);
        if (caught)
        {
            // $87:8C23 preserves the remaining animation counter on reattachment.
            caught = HornAway = false;
            // The four alternate scripts follow the same visible pose sequence
            // as their horned counterparts for the duration of each action.
            Animation = Animation switch
            {
                25 => 0, 26 => 13, 27 => 15, 28 => 19, _ => Animation
            };
        }
        // $87:8C40..8CAD. The receiver debits HP before the hurt guard. During immunity
        // row $05 ($86:EF9B) returns nonzero damage only for column $1B ($7F).
        if (resolveWeapons != null && (!Hidden || input.CanHitHidden))
            input = resolveWeapons(input);
        bool weaponHit = input.Damage > 0 && (!Hidden || input.CanHitHidden);
        if (weaponHit && (Invulnerability == 0 || input.Damage == 0x7F))
            Health = System.Math.Max(0, Health - input.Damage);
        if (weaponHit && Invulnerability == 0)
        {
            interrupted = Phase;
            Phase = KuwangerPhase.Hurt;
            FacingRight = input.HitFromRight;
            Hidden = false;
            Timer = input.ExtendedHurt ? 24 : 16;
            Invulnerability = 60;
            Select(input.ExtendedHurt ? 15 : 19);
            events |= KuwangerEvent.Hit;
            if (grabLatched && !lifting)
                events |= KuwangerEvent.CancelGrab;
        }
        if (Invulnerability != 0)
            Invulnerability--;
        if (Health == 0)
        {
            Phase = KuwangerPhase.Defeat;
            Select(15);
            return events | KuwangerEvent.StartDefeat;
        }
        if (lifting)
        {
            if (input.AtCeiling)
            {
                lifting = grabLatched = false;
                events |= KuwangerEvent.CeilingHit;
            }
            else
                events |= KuwangerEvent.LiftPlayer;
        }
        // $87:8CC9 checks body contact before decrementing the flicker counter.
        CanTouch = !Hidden && Flicker == 0;
        if (Flicker > 0)
            Flicker--;
        return events;
    }

    // $87:8A8B..8C19. The initial admission call also consumes a countdown tick.
    private KuwangerEvent Enter(KuwangerInput input)
    {
        switch (Phase)
        {
            case KuwangerPhase.Admission:
                if (Timer == 60 && input.Cleared && !input.Fortress)
                {
                    Phase = KuwangerPhase.Gone;
                    return KuwangerEvent.SkipClearedRoom | KuwangerEvent.Retire;
                }
                if (--Timer == 0)
                    Phase = KuwangerPhase.Arrival;
                return Timer == 59 ? KuwangerEvent.LockPlayer : KuwangerEvent.None;

            case KuwangerPhase.Arrival:
                X = anchor = input.CameraLeft + 16;
                Horizontal = 16 << 8;
                Upward = -Horizontal;
                Timer = segment = 7;
                FacingRight = true;
                Phase = KuwangerPhase.Sweep;
                Select(24);
                break;

            case KuwangerPhase.Sweep:
            case KuwangerPhase.Descent:
            case KuwangerPhase.FinalSweep:
                bool vertical = Phase == KuwangerPhase.Descent;
                if (vertical)
                    Y -= Upward >> 8;
                else
                    X += Horizontal >> 8;
                if (--Timer != 0)
                    break;
                if (--segment != 0)
                {
                    Timer = segment;
                    anchor += 16;
                    if (vertical)
                        Y = anchor;
                    else
                        X = anchor;
                    break;
                }
                if (vertical)
                    Y -= 16;
                else
                    X -= 16;
                if (Phase == KuwangerPhase.FinalSweep)
                {
                    Phase = KuwangerPhase.Charge;
                    break;
                }
                FacingRight = false;
                Phase = vertical ? KuwangerPhase.FinalSweep : KuwangerPhase.Descent;
                anchor = vertical ? X : Y;
                Timer = segment = vertical ? 7 : 9;
                break;

            case KuwangerPhase.Charge:
                if (AnimationAge < 48)
                    AnimationAge++;
                else if (input.OddFrame)
                {
                    if (++Health == 32)
                    {
                        Timer = 30;
                        Phase = KuwangerPhase.Ready;
                    }
                    return KuwangerEvent.ChargeHealth;
                }
                break;

            case KuwangerPhase.Ready:
                if (--Timer == 0)
                {
                    Phase = KuwangerPhase.StartDash;
                    return KuwangerEvent.UnlockPlayer;
                }
                break;
        }
        return KuwangerEvent.None;
    }

    private void Select(int animation)
    {
        Animation = HornAway ? animation switch
        {
            0 => 25, 13 => 26, 19 => 28, 15 => 27, _ => animation
        } : animation;
        AnimationAge = 0;
    }

    private void Move(int? wallX) => X = wallX ?? X + (Horizontal >> 8);

    // $87:9113 and 9129 use different strict distances for choosing and confirming a grab.
    private bool CanGrab(KuwangerInput input, int limit)
    {
        int delta = input.PlayerX - X;
        return !HornAway && !grabLatched && !input.GrabBlocked && input.Grounded &&
            (delta >= 0) == FacingRight && System.Math.Abs(delta) < limit;
    }

    private KuwangerEvent Act(KuwangerInput input, Func<ushort> random)
    {
        int distance = System.Math.Abs(input.PlayerX - X);
        var events = KuwangerEvent.None;
        switch (Phase)
        {
            case KuwangerPhase.StartDash:
                FacingRight = input.PlayerX >= X;
                Select(13);
                Horizontal = FacingRight ? 1024 : -1024;
                dashLength = 0;
                Timer = (distance < 128) == ((random() & 15) < 6) ? (byte) ((distance >> 2) + 1) : 8;
                Phase = KuwangerPhase.WindUp;
                return events;

            case KuwangerPhase.WindUp:
                if (++AnimationAge == 6)
                {
                    Phase = KuwangerPhase.Dash;
                    events |= KuwangerEvent.RequestTrail;
                }
                break;

            case KuwangerPhase.Dash:
                dashLength++;
                Move(input.WallX);
                if (input.WallX.HasValue || --Timer == 0)
                {
                    Phase = KuwangerPhase.Rest;
                    Timer = 20;
                    Select(0);
                }
                break;

            case KuwangerPhase.Rest:
                FacingRight = input.PlayerX >= X;
                AnimationAge++;
                if (--Timer == 0)
                {
                    Phase = KuwangerPhase.StartDash;
                    if (!HornAway)
                    {
                        int roll = random() & 15;
                        Phase = Choose(roll, dashLength < 9 ? 8 : 4, dashLength < 9 ? 14 : 10);
                    }
                }
                break;

            case KuwangerPhase.StartThrow:
                FacingRight = input.PlayerX >= X;
                Select(21);
                Phase = KuwangerPhase.Throw;
                return events;

            case KuwangerPhase.Throw:
                FacingRight = input.PlayerX >= X;
                if (++AnimationAge == 38 && input.HornSlotFree)
                {
                    hornPending = HornAway = true;
                    HornX = X << 8;
                    HornY = (Y - 24) << 8;
                    events |= KuwangerEvent.SpawnHorn;
                }
                if (AnimationAge == 58)
                {
                    Phase = KuwangerPhase.ThrowRecovery;
                    Select(0);
                    Timer = 8;
                }
                return events;

            case KuwangerPhase.ThrowRecovery:
                AnimationAge++;
                if (--Timer == 0)
                    Phase = KuwangerPhase.StartDash;
                return events;

            case KuwangerPhase.StartWarp:
                int choice = random() & 3;
                int offset = choice switch { 0 => 28, 1 => 48, _ => 80 };
                WarpTarget = choice == 3
                    ? input.CameraLeft + (X >= input.PlayerX ? 32 : 224)
                    : input.PlayerX + ((ushort) (input.PlayerX - 128) >= input.CameraLeft ? -offset : offset);
                Horizontal = WarpTarget >= X ? 2048 : -2048;
                Select(20);
                Phase = KuwangerPhase.FadeOut;
                return events;

            case KuwangerPhase.FadeOut:
                if (AnimationAge < 8)
                {
                    if (++AnimationAge == 8)
                    {
                        Hidden = true;
                        Flicker = 20;
                    }
                }
                else if (Flicker == 0)
                {
                    Phase = KuwangerPhase.Warp;
                    Flicker = 2;
                }
                return events;

            case KuwangerPhase.Warp:
                Flicker = 2;
                Move(input.WallX);
                if (input.WallX.HasValue || System.Math.Abs(X - WarpTarget) < 5)
                {
                    X = input.WallX ?? WarpTarget;
                    Phase = KuwangerPhase.FadeIn;
                    Flicker = 20;
                }
                return events;

            case KuwangerPhase.FadeIn:
                FacingRight = input.PlayerX >= X;
                if (Flicker == 0)
                {
                    Select(0);
                    Hidden = false;
                    Phase = KuwangerPhase.WarpRecovery;
                    Timer = 8;
                }
                return events;

            case KuwangerPhase.WarpRecovery:
                FacingRight = input.PlayerX >= X;
                AnimationAge++;
                if (--Timer == 0)
                {
                    if (Repeats != 0)
                    {
                        Repeats--;
                        Phase = KuwangerPhase.StartWarp;
                        return events;
                    }
                    Phase = Choose(random() & 15, distance < 128 ? 0 : 5, distance < 128 ? 10 : 12);
                }
                break;

            case KuwangerPhase.StartGrab:
                Select(23);
                FacingRight = input.PlayerX >= X;
                Phase = KuwangerPhase.Reach;
                return events;

            case KuwangerPhase.Reach:
                if (++AnimationAge != 5)
                    return events;
                if (!CanGrab(input, 40))
                {
                    Phase = KuwangerPhase.Toss;
                    return events;
                }
                Phase = KuwangerPhase.Hold;
                grabLatched = true;
                Timer = 20;
                return KuwangerEvent.GrabPlayer | KuwangerEvent.PinPlayer;

            case KuwangerPhase.Hold:
                if (Timer > 0)
                    Timer--;
                else if (++AnimationAge == 19)
                {
                    lifting = true;
                    Phase = KuwangerPhase.Toss;
                }
                return KuwangerEvent.PinPlayer;

            case KuwangerPhase.Toss:
                if (++AnimationAge == 43)
                {
                    Select(0);
                    Timer = 30;
                    Phase = KuwangerPhase.GrabRecovery;
                }
                return events;

            case KuwangerPhase.GrabRecovery:
                AnimationAge++;
                if (--Timer == 0)
                    Phase = KuwangerPhase.StartDash;
                return events;

            case KuwangerPhase.Hurt:
                AnimationAge++;
                X = input.WallX ?? X + (FacingRight ? -2 : 2);
                if (--Timer != 0)
                    return events;
                if (!HornAway && (Repeats != 0 || Health < 17 && (random() & 15) < 6))
                {
                    if (Repeats == 0)
                        Repeats = 6 + (random() & 7);
                    Phase = KuwangerPhase.StartWarp;
                    return events;
                }
                Phase = interrupted switch
                {
                    KuwangerPhase.StartThrow or KuwangerPhase.Throw when !HornAway => KuwangerPhase.StartThrow,
                    KuwangerPhase.StartWarp or KuwangerPhase.FadeOut => KuwangerPhase.StartWarp,
                    _ => KuwangerPhase.StartDash
                };
                if (Phase == KuwangerPhase.StartDash)
                    Select(0);
                if (interrupted is KuwangerPhase.StartGrab or KuwangerPhase.Reach or KuwangerPhase.Hold
                    or KuwangerPhase.Toss or KuwangerPhase.GrabRecovery)
                    break;
                return events;
        }

        if (CanGrab(input, 32))
            Phase = KuwangerPhase.StartGrab;
        return events;
    }

    // $86:C5A3..C5E2 consists of four ordered groups of throw, warp and dash choices.
    private static KuwangerPhase Choose(int roll, int warpStart, int dashStart) =>
        roll < warpStart ? KuwangerPhase.StartThrow :
        roll < dashStart ? KuwangerPhase.StartWarp : KuwangerPhase.StartDash;

    // $83:AB58..AC69. The host calls this once per projectile slot update.
    // A catch signal is consumed after the owner's next action, not immediately.
    internal void AdvanceHorn(int playerX, int playerY)
    {
        if (!HornAway || caught)
            return;
        if (Health == 0)
        {
            HornAway = hornPending = false;
            return;
        }
        if (hornPending)
        {
            hornPending = false;
            Outbound = 40;
            Heading = NativeAim32.SelectX1((ushort) (HornX >> 8), (ushort) (HornY >> 8),
                (ushort) playerX, (ushort) playerY);
            SetHornSpeed();
            return;
        }
        bool returning = Outbound == 0;
        if (returning)
        {
            int aim = NativeAim32.SelectX1((ushort) (HornX >> 8), (ushort) (HornY >> 8),
                (ushort) X, (ushort) (Y - 16));
            int difference = aim - Heading;
            if (difference != 0)
                Heading = (byte) ((Heading + ((difference & 16) == 0 ? 1 : -1)) & 31);
            SetHornSpeed();
        }
        else
            Outbound--;
        HornX += HornHorizontal;
        HornY -= HornUpward;
        if (returning && System.Math.Abs((HornX >> 8) - X) < 6 && System.Math.Abs((HornY >> 8) + 16 - Y) < 6)
            caught = true;
    }

    private void SetHornSpeed()
    {
        // Existing X1 data helper doubles the same signed $86:EE37 vectors.
        HornHorizontal = X1SnowShooterData.Horizontal(Heading);
        HornUpward = X1SnowShooterData.Upward(Heading);
    }
}
