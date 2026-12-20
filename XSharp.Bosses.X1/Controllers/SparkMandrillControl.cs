namespace XSharp.Bosses.X1;

public enum SparkMandrillEncounter { PowerPlant, FortressRefight }
public enum SparkMandrillAction { Discharge, Climb, Dash, Leap, Recoil, Freeze }
public enum SparkMandrillState
{
    Admission, FadeIn, Reveal, FadeOut, ArrivalFall, ArrivalLand, Roar, FillHealth, Ready,
    DischargeStart, DischargeWindup, DischargeRelease,
    ClimbStart, ClimbRise, ClimbGrab, Traverse, Drop,
    DashStart, DashRun, DashBlocked, Impact,
    LeapStart, LeapWindup, LeapFlight, Land, Recovery,
    RecoilStart, Recoil, FreezeStart, FreezeFall, Frozen, Thaw, ThawRecovery,
    Defeat, Removed
}

/// <summary>Result of the host's terrain sweep. Corrected positions include the fractional byte.</summary>
public readonly record struct SparkMandrillContact(
    bool Wall = false, bool Floor = false, bool Ceiling = false, int? CorrectedX = null, int? CorrectedY = null);

/// <summary>PlayerX and terrain probes use integer pixels. Animation markers straddle the native
/// script advance. Only supply damage already accepted by the weapon and receiver services.</summary>
public readonly record struct SparkMandrillInput(int PlayerX)
{
    internal IMandrillFrame Frame { get; init; }
    internal byte Draw() => Frame?.Draw() ?? RandomSample;
    public bool StageCleared { get; init; }
    public bool OddFrame { get; init; }
    public bool PlayerDefeated { get; init; }
    public bool DefeatFinished { get; init; }
    public byte BeforeAdvance { get; init; }
    public byte AfterAdvance { get; init; }
    public byte RandomSample { get; init; }
    public byte AcceptedDamage { get; init; }
    public byte WeaponColumn { get; init; }
    public byte DischargeProbe { get; init; }
    public byte Ahead34 { get; init; }
    public byte Ahead50 { get; init; }
    public byte Ahead56 { get; init; }
    public byte FreeProjectileSlots { get; init; }
    public byte FreeEffectSlots { get; init; }
    public bool PlayerCanStagger { get; init; }
    public SparkMandrillContact Terrain { get; init; }
}

// Host services are supplied per update. They are never stored in a snapshot.
internal interface IMandrillFrame
{
    byte Draw();
    byte AdvanceAnimation(byte selector, bool restart);
    SparkMandrillContact Sweep();
    SparkMandrillInput CheckHits(in SparkMandrillInput input, in SparkMandrillStep step);
}

public record struct SparkMandrillStep
{
    public bool LockPlayer { get; internal set; }
    public bool UnlockPlayer { get; internal set; }
    public bool AdvancedAnimation { get; internal set; }
    public bool SelectedAnimation { get; internal set; }
    public bool UsedRandom { get; internal set; }
    public bool CheckPunchContact { get; internal set; }
    public bool CheckBodyContact { get; internal set; }
    public int HorizontalShake { get; internal set; }
    public int VerticalShake { get; internal set; }
    public int StaggerDuration { get; internal set; }
    public int SparkCount { get; internal set; }
    public int SparkOriginX { get; internal set; }
    public int SparkOriginY { get; internal set; }
    public int IceFragmentCount { get; internal set; }
}

/// <summary>X1 event 31, $88:9BE1. Positions use 1/256 pixel, with Y increasing downward.
/// Stored vertical velocity is positive upward. This controller has no actor, renderer or room owner.</summary>
[XSharp.Serialization.Serializable]
public sealed class SparkMandrillControl
{
    public SparkMandrillEncounter Encounter { get; private set; }
    public SparkMandrillState State { get; private set; }
    public SparkMandrillAction Action { get; private set; }
    public int X { get; private set; }
    public int Y { get; private set; }
    public short VelocityX { get; private set; }
    public short VelocityY { get; private set; }
    public bool FacingRight { get; private set; }
    public bool Airborne { get; private set; }
    public int Health { get; private set; }
    public int Timer { get; private set; }
    public int HitTimer { get; private set; }
    public int Brightness { get; private set; }
    public byte Animation { get; private set; }
    public const int ContactDamage = 6;
    public int ReceiverRow => HitTimer == 0 ? 10 : 5;

    public SparkMandrillControl() { }

    public SparkMandrillControl(SparkMandrillEncounter encounter, int x, int y, bool facingRight = false)
    {
        Encounter = encounter;
        X = x;
        Y = y;
        FacingRight = facingRight;
    }

    // All saved state consists of scalar values. The caller owns animation and random streams.
    public SparkMandrillControl Snapshot() => (SparkMandrillControl) MemberwiseClone();

    public SparkMandrillStep Advance(in SparkMandrillInput input)
    {
        SparkMandrillStep result = default;
        switch (State)
        {
            case SparkMandrillState.Admission:
                // $84:AAD3 skips cleared regular stages only. Refight placement 04 is not an AI option.
                if (Encounter == SparkMandrillEncounter.PowerPlant && input.StageCleared)
                {
                    State = SparkMandrillState.Removed;
                    break;
                }
                result.LockPlayer = true;
                Timer = 60;
                State = SparkMandrillState.FadeIn;
                goto case SparkMandrillState.FadeIn;
            case SparkMandrillState.FadeIn:
                if (--Timer != 0)
                    Brightness = System.Math.Min(31, Brightness + 1);
                else
                {
                    Airborne = true;
                    Select(6, SparkMandrillState.Reveal, ref result);
                }
                break;
            case SparkMandrillState.Reveal:
                if (AdvanceAnimation(input, ref result) != 0)
                    State = SparkMandrillState.FadeOut;
                break;
            case SparkMandrillState.FadeOut:
                if (EndMarker(input, ref result))
                {
                    Brightness = 0;
                    State = SparkMandrillState.ArrivalFall;
                }
                else if (Brightness > 0)
                    Brightness--;
                break;
            case SparkMandrillState.ArrivalFall:
                AdvanceAnimation(input, ref result);
                Fall(input, SparkMandrillState.ArrivalLand, ref result);
                break;
            case SparkMandrillState.ArrivalLand:
                if (EndMarker(input, ref result))
                    Select(4, SparkMandrillState.Roar, ref result);
                break;
            case SparkMandrillState.Roar:
                if (EndMarker(input, ref result))
                    State = SparkMandrillState.FillHealth;
                break;
            case SparkMandrillState.FillHealth:
                if (input.OddFrame && ++Health == 32)
                {
                    Timer = 30;
                    State = SparkMandrillState.Ready;
                }
                break;
            case SparkMandrillState.Ready:
                if (--Timer == 0)
                {
                    result.UnlockPlayer = result.UsedRandom = true;
                    Begin((SparkMandrillAction) (input.Draw() & 3));
                }
                break;
            case SparkMandrillState.Defeat:
                if (input.DefeatFinished)
                    State = SparkMandrillState.Removed;
                else
                    AdvanceAnimation(input, ref result);
                break;
            case SparkMandrillState.Removed:
                break;
            default:
                Act(input, ref result);
                ResolveHit(input.Frame?.CheckHits(input, result) ?? input, ref result);
                break;
        }
        return result;
    }

    private void Act(in SparkMandrillInput input, ref SparkMandrillStep result)
    {
        switch (State)
        {
            // $88:9E38. Both sparks share one integer anchor. Allocation is left first.
            case SparkMandrillState.DischargeStart:
                Face(input.PlayerX);
                if (input.DischargeProbe >= 0x34)
                    FacingRight = !FacingRight;
                Select(9, SparkMandrillState.DischargeWindup, ref result);
                break;
            case SparkMandrillState.DischargeWindup:
                if (AdvanceAnimation(input, ref result) == 0)
                    break;
                State = SparkMandrillState.DischargeRelease;
                result.VerticalShake = 10;
                result.SparkCount = System.Math.Min(2, (int) input.FreeProjectileSlots);
                result.SparkOriginX = (X >> 8) + (FacingRight ? 26 : -26);
                result.SparkOriginY = (Y >> 8) + 24;
                break;
            case SparkMandrillState.DischargeRelease:
            case SparkMandrillState.Land:
                if (EndMarker(input, ref result))
                    Recover(ref result);
                break;

            // $88:9F24. The apex, not ceiling contact, selects the grabbing script.
            case SparkMandrillState.ClimbStart:
                Face(input.PlayerX);
                VelocityX = 0;
                VelocityY = 0x6C3;
                Airborne = true;
                Select(2, SparkMandrillState.ClimbRise, ref result);
                break;
            case SparkMandrillState.ClimbRise:
                if (EndMarker(input, ref result))
                {
                    GravityStep();
                    if (VelocityY < 0)
                    {
                        Select(7, SparkMandrillState.ClimbGrab, ref result);
                        result.VerticalShake = 10;
                    }
                }
                break;
            case SparkMandrillState.ClimbGrab:
                if (EndMarker(input, ref result))
                    Select(8, SparkMandrillState.Traverse, ref result);
                break;
            case SparkMandrillState.Traverse:
                // The stride uses the old marker. The terrain pass uses the new pose.
                if ((input.BeforeAdvance & 0x80) != 0)
                    X = (X + ((FacingRight ? 28 : -28) << 8)) & 0xFFFFFF;
                AdvanceAnimation(input, ref result);
                if (Sweep(input).Wall || FacingRight != (input.PlayerX >= (X >> 8)))
                {
                    VelocityX = VelocityY = 0;
                    Select(7, SparkMandrillState.Drop, ref result);
                }
                break;
            case SparkMandrillState.Drop:
            case SparkMandrillState.LeapFlight:
                Fall(input, SparkMandrillState.Land, ref result);
                break;

            // $88:A059. Test three offsets before committing to the four-pixel rush.
            case SparkMandrillState.DashStart:
                Face(input.PlayerX);
                if (input.Ahead34 >= 0x34 || input.Ahead50 >= 0x34 || input.Ahead56 >= 0x34)
                    Select(16, SparkMandrillState.DashBlocked, ref result);
                else
                {
                    VelocityX = (short) (FacingRight ? 0x400 : -0x400);
                    Select(10, SparkMandrillState.DashRun, ref result);
                }
                break;
            case SparkMandrillState.DashRun:
                if (EndMarker(input, ref result))
                {
                    X = (X + VelocityX) & 0xFFFFFF;
                    if (Sweep(input).Wall)
                    {
                        Select(11, SparkMandrillState.Impact, ref result);
                        Impact(ref result);
                    }
                }
                result.CheckPunchContact = true;
                break;
            case SparkMandrillState.DashBlocked:
                if (AdvanceAnimation(input, ref result) != 0)
                    Impact(ref result);
                break;
            case SparkMandrillState.Impact:
                result.CheckPunchContact = true;
                AdvanceAnimation(input, ref result);
                if (--Timer == 0)
                    Recover(ref result);
                else if (input.PlayerCanStagger)
                    result.StaggerDuration = 32;
                break;

            // $88:A16E. The horizontal word is four times the signed integer separation.
            case SparkMandrillState.LeapStart:
                Face(input.PlayerX);
                VelocityX = unchecked((short) ((input.PlayerX - (X >> 8)) * 4));
                VelocityY = 0x70D;
                Select(2, SparkMandrillState.LeapWindup, ref result);
                break;
            case SparkMandrillState.LeapWindup:
                if (EndMarker(input, ref result))
                {
                    Airborne = true;
                    State = SparkMandrillState.LeapFlight;
                }
                break;
            case SparkMandrillState.Recovery:
                Face(input.PlayerX);
                AdvanceAnimation(input, ref result);
                if (--Timer == 0)
                    Choose(input.Draw(), ref result);
                break;

            // $88:A20B initializes, decelerates and moves in the same update.
            case SparkMandrillState.RecoilStart:
                VelocityX = (short) (FacingRight ? -0x400 : 0x400);
                VelocityY = 0;
                Timer = 32;
                Select(1, SparkMandrillState.Recoil, ref result);
                goto case SparkMandrillState.Recoil;
            case SparkMandrillState.Recoil:
                AdvanceAnimation(input, ref result);
                VelocityX += (short) (FacingRight ? 0x20 : -0x20);
                X = (X + VelocityX) & 0xFFFFFF;
                Sweep(input);
                if (--Timer == 0)
                    Choose(input.Draw(), ref result);
                break;

            // $88:A25E. The fall counts against the hold, but zero cannot bypass landing.
            case SparkMandrillState.FreezeStart:
                Timer = 60;
                if (Airborne)
                {
                    VelocityX = VelocityY = 0;
                    Select(18, SparkMandrillState.FreezeFall, ref result);
                }
                else
                    State = SparkMandrillState.Frozen;
                break;
            case SparkMandrillState.FreezeFall:
                GravityStep();
                if (Sweep(input).Floor)
                {
                    Airborne = false;
                    State = SparkMandrillState.Frozen;
                    result.VerticalShake = 30;
                }
                if (Timer > 0)
                    Timer--;
                break;
            case SparkMandrillState.Frozen:
                if (Timer > 0)
                    Timer--;
                else
                    Select(18, SparkMandrillState.Thaw, ref result);
                break;
            case SparkMandrillState.Thaw:
                if (EndMarker(input, ref result))
                {
                    Timer = 30;
                    State = SparkMandrillState.ThawRecovery;
                    result.IceFragmentCount = System.Math.Min(16, (int) input.FreeEffectSlots);
                }
                break;
            case SparkMandrillState.ThawRecovery:
                if (--Timer == 0)
                    Choose(input.Draw(), ref result);
                break;
        }
    }

    // $88:9D6E. Weapon reactions apply after dispatch, so a punch that hit a wall
    // on this update is already in its impact phase and cannot enter recoil.
    private void ResolveHit(in SparkMandrillInput input, ref SparkMandrillStep result)
    {
        if (!input.PlayerDefeated && input.AcceptedDamage != 0)
        {
            Health = System.Math.Max(0, Health - input.AcceptedDamage);
            if (Health == 0)
            {
                Face(input.PlayerX);
                Select(17, SparkMandrillState.Defeat, ref result);
                return;
            }
            HitTimer = 60;
            if (State == SparkMandrillState.DashRun && input.WeaponColumn is >= 1 and <= 3)
                Begin(SparkMandrillAction.Recoil);
            else if ((input.WeaponColumn is 0x0E or 0x17) && Action != SparkMandrillAction.Freeze)
                Begin(SparkMandrillAction.Freeze);
        }
        if (HitTimer > 0)
            HitTimer--;
        result.CheckBodyContact = true;
    }

    private void Fall(in SparkMandrillInput input, SparkMandrillState landed, ref SparkMandrillStep result)
    {
        GravityStep();
        if (!Sweep(input).Floor)
            return;
        Airborne = false;
        Select(5, landed, ref result);
        result.VerticalShake = 30;
    }

    private SparkMandrillContact Sweep(in SparkMandrillInput input)
    {
        var terrain = input.Frame?.Sweep() ?? input.Terrain;
        X = terrain.CorrectedX ?? X;
        Y = terrain.CorrectedY ?? Y;
        return terrain;
    }

    private void GravityStep()
    {
        VelocityY = unchecked((short) (VelocityY - 0x40));
        X = (X + VelocityX) & 0xFFFFFF;
        Y = (Y - VelocityY) & 0xFFFFFF;
    }

    private void Face(int playerX) => FacingRight = playerX >= (X >> 8);

    private void Select(byte animation, SparkMandrillState state, ref SparkMandrillStep result)
    {
        Animation = animation;
        State = state;
        result.SelectedAnimation = true;
    }

    private byte AdvanceAnimation(in SparkMandrillInput input, ref SparkMandrillStep result)
    {
        result.AdvancedAnimation = true;
        return input.Frame?.AdvanceAnimation(Animation, result.SelectedAnimation) ?? input.AfterAdvance;
    }

    private bool EndMarker(in SparkMandrillInput input, ref SparkMandrillStep result) =>
        (AdvanceAnimation(input, ref result) & 0x80) != 0;

    private void Impact(ref SparkMandrillStep result)
    {
        State = SparkMandrillState.Impact;
        Timer = 30;
        result.HorizontalShake = 30;
    }

    private void Recover(ref SparkMandrillStep result)
    {
        Timer = 32;
        Select(0, SparkMandrillState.Recovery, ref result);
    }

    private void Begin(SparkMandrillAction action)
    {
        Action = action;
        State = action switch
        {
            SparkMandrillAction.Discharge => SparkMandrillState.DischargeStart,
            SparkMandrillAction.Climb => SparkMandrillState.ClimbStart,
            SparkMandrillAction.Dash => SparkMandrillState.DashStart,
            SparkMandrillAction.Leap => SparkMandrillState.LeapStart,
            SparkMandrillAction.Recoil => SparkMandrillState.RecoilStart,
            SparkMandrillAction.Freeze => SparkMandrillState.FreezeStart,
            _ => throw new ArgumentOutOfRangeException(nameof(action))
        };
    }

    private void Choose(byte sample, ref SparkMandrillStep result)
    {
        result.UsedRandom = true;
        Begin(NextAction(Action, sample));
    }

    // $88:A362 subtracts the row at $86:CFDB in descending action order.
    internal static SparkMandrillAction NextAction(SparkMandrillAction previous, byte sample)
    {
        var (leap, dash, climb) = previous switch
        {
            SparkMandrillAction.Discharge => (6, 12, 28),
            SparkMandrillAction.Climb => (6, 22, 26),
            SparkMandrillAction.Dash => (16, 20, 26),
            SparkMandrillAction.Leap => (4, 10, 16),
            _ => (8, 16, 24)
        };
        int choice = sample & 31;
        return choice < leap ? SparkMandrillAction.Leap
            : choice < dash ? SparkMandrillAction.Dash
            : choice < climb ? SparkMandrillAction.Climb
            : SparkMandrillAction.Discharge;
    }
}

public enum SparkMandrillSparkState { Created, Horizontal, Vertical, Retired }

/// <summary>X1 enemy projectile 28, $88:803C. Slot fractions belong to the allocator.
/// Each live movement update returns true only if contact and animation should run.</summary>
[XSharp.Serialization.Serializable]
public sealed class SparkMandrillSparkControl
{
    public SparkMandrillSparkState State { get; private set; }
    public int X { get; private set; }
    public int Y { get; private set; }
    public int VelocityX { get; private set; }
    public int VelocityY { get; private set; }
    public int Lifetime { get; private set; }
    public const int ContactDamage = 4;
    public const int Animation = 12;
    private bool right;

    public SparkMandrillSparkControl() { }

    public SparkMandrillSparkControl(int x, int y, bool travelsRight)
    {
        X = x;
        Y = y;
        right = travelsRight;
    }

    public bool Advance(bool ownerAlive, SparkMandrillContact terrain = default,
        byte eightBelow = 0, byte eightRight = 0)
    {
        if (State == SparkMandrillSparkState.Retired || !ownerAlive)
        {
            State = SparkMandrillSparkState.Retired;
            return false;
        }
        if (State == SparkMandrillSparkState.Created)
        {
            State = SparkMandrillSparkState.Horizontal;
            VelocityX = right ? 0x400 : -0x400;
            Lifetime = 120;
            return false;
        }

        bool horizontal = State == SparkMandrillSparkState.Horizontal;
        X = terrain.CorrectedX ?? ((X + (horizontal ? VelocityX : 0)) & 0xFFFFFF);
        Y = terrain.CorrectedY ?? ((Y - (horizontal ? 0 : VelocityY)) & 0xFFFFFF);
        if (horizontal && terrain.Wall)
        {
            State = SparkMandrillSparkState.Vertical;
            VelocityY = eightBelow >= 0x34 ? 0x400 : -0x400;
        }
        else if (!horizontal && (terrain.Floor || terrain.Ceiling))
        {
            State = SparkMandrillSparkState.Horizontal;
            VelocityX = eightRight >= 0x34 ? -0x400 : 0x400;
        }

        if (--Lifetime != 0)
            return true;
        State = SparkMandrillSparkState.Retired;
        return false;
    }
}
