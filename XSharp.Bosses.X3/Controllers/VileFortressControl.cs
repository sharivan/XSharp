using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

public sealed partial class VileMkIIControl
{
    public const int KangarooScript = 0x3FD589, RiderScript = 0x3FBDC0;
    public bool Fortress { get; private set; }
    public bool Destroyed { get; private set; }
    public Vector WreckPosition { get; private set; }
    private const int ReloadDuration = 1 + 60 + 8 + 1;
    public int WreckTimer { get; private set; }
    [field: XSharp.Serialization.NamedSnapshotOnly]
    public bool WreckRight { get; private set; }
    public bool StandingPilot => Fortress && Phase == VilePhase.Reload && Timer < ReloadDuration;

    public static VileMkIIControl InFortress() => new() { Fortress = true, Y = -80, count = -1 };

    /// <summary>$05:AAD1. The three effects may fail independently. Always apply
    /// the six foreground cells, walking the tables at $06:EDC5 in reverse.</summary>
    public static void OpenFortressPassage(Vector room, Action<byte> sound, Action<Vector> burst,
        Action<Vector, int> writeMap)
    {
        sound(0x23);
        for (int row = 0; row < 3; row++)
            burst(room + (248, 48 + row * 16));
        for (int row = 2; row >= 0; row--)
            writeMap(room + (256, 32 + row * 16), 0x11C + row * 16);
        for (int row = 2; row >= 0; row--)
            writeMap(room + (240, 32 + row * 16), 0);
    }

    public static int VehicleFrame(int pose) => pose switch
    {
        0 => 0,
        >= 13 and <= 15 => pose - 12,
        >= 45 and <= 50 => pose - 41,
        _ => throw new InvalidDataException("Unexpected Kangaroo pose.")
    };

    // $05:A553 classifies the final weapon independently of the first life
    // bar. $05:A899 permits withdrawal only in the stage $09 fortress.
    public void FinishPilot(int column)
    {
        if (!Pilot || !Fighting) return;
        Destroyed = !Fortress || column is 0x0A or 0x13 or 0x0B or 0x14 or 0x1C;
        Phase = VilePhase.Retreat;
        Timer = 0;
        vx = vy = 0;
    }

    public void FinishExplosion()
    {
        if (Phase == VilePhase.Explosion) { Phase = VilePhase.Departure; Timer = 30; }
    }

    private VileStep AdvanceFortress(Vector player, Func<int, bool, int> read, bool speaking, bool introductionSeen)
    {
        if (animation.ScriptAddress == 0)
        {
            // $07:94D2 follows the player lock. The first $9534 countdown
            // belongs to the next visit, once the pair is in place.
            SetPair(VilePhase.Arrival, 0, 30);
            return default;
        }
        var step = default(VileStep);
        int delta = player.X.Floor() - X.Floor();
        bool inRange = delta is >= -48 and < 48;
        bool end = (animation.Flags & 128) != 0;
        if (WreckTimer > 0) WreckTimer--;
        switch (Phase)
        {
            case VilePhase.Arrival:
                if (Timer > 0) { Timer--; break; }
                // $953B selects the oscillator without moving this visit.
                if (count < 0) { count = 0; break; }
                // $07:94CC uses Y + 160 with the same oscillation as $05:98CA.
                if ((++count & 7) == 0) speed >>= 1;
                if ((count & 1) != 0) distance -= speed;
                Y = 160 + ((count & 1) == 0 ? -distance : distance);
                if (distance < 4 && (count & 1) == 0)
                {
                    Y = 160;
                    // $07:9551. Reentry bypasses $1A and the $1F3F poll.
                    Phase = introductionSeen ? VilePhase.Fill : VilePhase.Dialogue;
                    if (introductionSeen) Timer = 120;
                }
                break;
            case VilePhase.Dialogue:
                if (!speaking) { Phase = VilePhase.Fill; Timer = 2; }
                break;
            case VilePhase.Fill:
                if (--Timer != 0) break;
                Timer = 2;
                if (Fill < 32) { Fill++; step = new(Sound: 0x15); }
                else { Phase = VilePhase.Idle; step = new(Start: true); }
                break;
            case VilePhase.Idle:
                // $07:9624 deliberately uses different initial subpixel velocities.
                Right = delta >= 0;
                vx = FixedSingle.FromSubpixels(Right ? 40 : -64);
                SetPair(VilePhase.Approach, 6);
                step = new(Sound: 0x31);
                break;
            case VilePhase.Approach:
                if (!inRange)
                {
                    X += vx;
                    if (Right ? vx < 6 : vx >= -6) vx += FixedSingle.FromSubpixels(64 * Facing);
                    if (X > 48 && X < 208) break;
                    X = Right ? 208 : 48;
                }
                vx = 0;
                SetPair(VilePhase.BrakeKangaroo, 7);
                break;
            case VilePhase.BrakeKangaroo:
                if (end) Punch();
                break;
            case VilePhase.Punch:
                if (!fired) { fired = true; step = new(VileAttack.Punch); }
                if (end) SetPair(VilePhase.Recover, 0, 60);
                break;
            case VilePhase.Recover:
                if (--Timer == 0)
                {
                    if (inRange) { Right = delta >= 0; Punch(); }
                    else Phase = VilePhase.Idle;
                }
                break;
            case VilePhase.Eject:
                // $05:A398 faces the player and loads the launch speeds
                // without moving. $05:A3C3 starts integration one visit later.
                if (WreckTimer == 95)
                {
                    Right = delta >= 0;
                    vx = Right ? -1 : 1;
                    vy = -6;
                    break;
                }
                // $04:C0F7 resolves the ejected rider against the two inner
                // wall faces and the floor, retaining horizontal velocity.
                X = FixedSingle.Max(34, FixedSingle.Min(221, X + vx));
                vy += FixedSingle.FromSubpixels(64);
                Y += vy;
                if (Y >= 166 && vy >= 0)
                {
                    Y = 167;
                    vx = vy = 0;
                    Phase = VilePhase.Land;
                    rider.Set(RiderScript, 18, read);
                }
                break;
            case VilePhase.Land:
                // The final landing cell is submitted before the switch
                // to the standing pilot. A 60-visit wait precedes the
                // eight visits of resource job $07 and the slot handoff.
                if ((rider.Flags & 128) != 0)
                {
                    Phase = VilePhase.Reload;
                    Timer = ReloadDuration;
                }
                break;
            case VilePhase.Reload:
                if (--Timer == 0)
                {
                    Pilot = true;
                    Right = delta >= 0;
                    Select(VilePhase.PilotFill, 0, read, 2);
                    return step;
                }
                break;
            case VilePhase.Retreat:
                // $05:A8C6 waits for ground, then selects pose zero and
                // seeds +$39. $05:A922 first decrements on the next visit.
                if (Timer == 0)
                {
                    if (Y < 168)
                    {
                        vy += FixedSingle.FromSubpixels(64);
                        Y = FixedSingle.Min(168, Y + vy);
                        if (Y < 168) break;
                        vy = 0;
                    }
                    Right = player.X.Floor() >= X.Floor(); // $02:E13F compares integer words.
                    Timer = 30;
                    break;
                }
                if (--Timer == 0)
                {
                    Phase = VilePhase.Departure;
                    Timer = Destroyed ? 0 : 79; // $05:A918 immediately decrements 80.
                    distance = speed = 1;
                    count = 0;
                }
                break;
            case VilePhase.Departure:
                if (Destroyed)
                {
                    if (Timer == 0)
                    {
                        if (!speaking) Phase = VilePhase.Explosion;
                    }
                    else if (--Timer == 0) Phase = VilePhase.Exit;
                    break;
                }
                if (Timer > 0) { Timer--; break; }
                if ((++count & 7) == 0) speed *= 2;
                if ((count & 1) != 0) distance += speed;
                Y = 168 + ((count & 1) == 0 ? -distance : distance);
                if (Y < -48) Phase = VilePhase.Exit;
                break;
            case VilePhase.Explosion:
            case VilePhase.Exit:
                return default;
        }
        if (!Pilot)
        {
            if (Phase < VilePhase.Eject) animation.Advance(0x3F0000, read);
            rider.Advance(0x3F0000, read);
        }
        return step;

        void Punch()
        {
            SetPair(VilePhase.Punch, 2);
            fired = false;
            step = new(Sound: 0x34);
        }

        void SetPair(VilePhase phase, int selector, int delay = 0)
        {
            Phase = phase;
            Timer = delay;
            animation.Set(KangarooScript, selector, read);
            rider.Set(RiderScript, selector, read);
        }
    }
}
