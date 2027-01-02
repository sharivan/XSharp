using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

public enum VilePhase
{
    Arrival, Dialogue, Fill, Idle, Bombs, Ram, Impact, Brake, Shield, Pulse, Unshield,
    Wreck, Change, PilotFill, Jump, Climb, Fire, Fall, Landing, Pursue, Grab, Release, Defeated, Approach, BrakeKangaroo, Punch, Recover, Eject, Land, Reload, Retreat, Departure, Explosion, Exit
}

public enum VileAttack { None, Bomb, Pulse, Fireball, Bullet, Snare, Punch }
public readonly record struct VileStep(VileAttack Attack = VileAttack.None, int Index = 0,
    byte Sound = 0, bool Start = false, bool Shake = false, bool Strike = false);

/// <summary>X3 Doppler II. $05:AB30 reuses its slot for $05:A44C at $05:B00E.</summary>
[XSharp.Serialization.Serializable]
public sealed partial class VileMkIIControl
{
    public const int ArmorScript = 0x3FC073, PilotScript = 0x3FBEE2;
    private NativeSpriteAnimation animation = new(), rider = new();
    private int count, next, distance = 240, speed = 32;
    private bool fired, ramContact;
    private int wreckAge, whiteDistance = 31, paletteSteps;
    private bool whiteConfirmed;
    private FixedSingle vx, vy;
    private VileAttack airAttack;
    public VilePhase Phase { get; private set; }
    public int Timer { get; private set; }
    public int Fill { get; private set; }
    public int Pose => animation.Frame;
    public int Rider => rider.Frame;
    public bool Pilot { get; private set; }
    public bool Right { get; private set; }
    public int Facing => Right ? 1 : -1;
    // Stage 11 spans $1300..$14FF. The camera follows X across the
    // midpoint, which has no collision. Stage 9 is a single screen.
    internal int RoomWidth => Fortress ? 256 : 512;
    public FixedSingle X { get; private set; } = 192;
    public FixedSingle Y { get; private set; } = -88;
    public Vector Velocity => new(vx, vy);
    public bool Fighting => Phase is >= VilePhase.Idle and <= VilePhase.Unshield
        or >= VilePhase.Jump and < VilePhase.Defeated or >= VilePhase.Approach and <= VilePhase.Recover;
    public bool RamContact => ramContact && Phase is VilePhase.Ram or VilePhase.Impact or VilePhase.Brake;
    public bool Protected => Phase == VilePhase.Shield;
    public bool ShieldLit { get; private set; }
    public int WhiteSteps => Phase switch
    {
        VilePhase.Wreck => paletteSteps,
        VilePhase.Change => System.Math.Clamp((Timer - 30) / 8, 0, 31),
        _ => 0
    };
    public bool Holding => Phase == VilePhase.Grab && Timer > 0;

    public static int Damage(bool pilot, int index)
    {
        ReadOnlySpan<byte> armor = [1,2,16,3,8,4,1,1,2,1,1,1,0,1,2,2,1,3,1,1,1,0,1,3,1,2,3,1,1,2,128,3,2,1,2,1,1,0];
        ReadOnlySpan<byte> body = [1,1,16,2,8,4,1,1,1,128,2,2,0,1,128,128,1,1,1,5,5,0,1,128,1,2,3,128,2,2,128,3,2,1,2,1,1,0];
        return (uint)index >= body.Length ? 0 : pilot ? body[index] : armor[index];
    }

    public void BreakArmor(Func<int, bool, int> read, int stageDistance = 31, int spriteDistance = 31)
    {
        if (Pilot || !Fighting) return;
        if (Fortress)
        {
            Fill = 0;
            Phase = VilePhase.Eject;
            WreckPosition = new(X, Y);
            WreckTimer = 96;
            WreckRight = Right;
            X = X.Floor();
            vx = vy = 0;
            rider.Set(RiderScript, 17, read);
            return;
        }
        Fill = 0;
        vx = vy = 0;
        // $05:AF16 targets white in all 112 stage and 32 actor colors.
        // A range finishes only when its last component is already at 31.
        whiteDistance = System.Math.Clamp(System.Math.Max(stageDistance, spriteDistance), 0, 31);
        wreckAge = paletteSteps = 0;
        whiteConfirmed = ShieldLit = false;
        Select(VilePhase.Wreck, 0, read, 60);
    }

    public void Defeat() => Phase = VilePhase.Defeated;

    private void Select(VilePhase phase, int selector, Func<int, bool, int> read, int timer = 0)
    {
        Phase = phase;
        Timer = timer;
        fired = false;
        animation.Set(Pilot ? PilotScript : ArmorScript, selector, read);
        if (!Pilot) rider.Set(ArmorScript, 12 + selector, read);
    }

    public VileStep Advance(Vector player, Func<byte> random, Func<int, bool, int> read,
        bool speaking = false, bool snared = false, bool canGrab = false,
        byte? taskClock = null, byte logicClock = 0, bool fortressIntroductionSeen = false)
    {
        if (Phase == VilePhase.Defeated) return default;
        if (Fortress && !Pilot || Phase is VilePhase.Retreat or VilePhase.Departure or VilePhase.Explosion or VilePhase.Exit)
            return AdvanceFortress(player, read, speaking, fortressIntroductionSeen);
        if (animation.ScriptAddress == 0) Select(VilePhase.Arrival, 0, read, 30);
        var step = default(VileStep);
        bool end = (animation.Flags & 128) != 0;
        bool trigger = (animation.Flags & 64) != 0 && !fired;
        switch (Phase)
        {
            case VilePhase.Arrival:
                if (Timer > 0) { Timer--; break; }
                if ((++count & 7) == 0) speed >>= 1;
                if ((count & 1) != 0) distance -= speed;
                Y = 152 + ((count & 1) == 0 ? -distance : distance);
                if (distance < 4 && (count & 1) == 0) { Y = 152; Phase = VilePhase.Dialogue; }
                break;
            case VilePhase.Dialogue:
                if (!speaking) { Phase = VilePhase.Fill; Timer = 2; }
                break;
            case VilePhase.Fill:
            case VilePhase.PilotFill:
                if (--Timer != 0) break;
                Timer = 2;
                if (Fill < 32) { Fill++; step = new(Sound: 0x15); }
                else
                {
                    step = new(Start: true);
                    if (Pilot) Jump();
                    else Rest(30, 0);
                }
                break;
            case VilePhase.Idle:
                if (--Timer != 0) break;
                Face();
                if (Pilot)
                {
                    if (snared && !Fortress && next == 0)
                    {
                        vx = Facing * 4;
                        Select(VilePhase.Pursue, 9, read);
                    }
                    else if (next == 0) Jump();
                    else
                    {
                        airAttack = next == 6 ? VileAttack.Snare : VileAttack.Bullet;
                        Select(VilePhase.Climb, 5, read);
                    }
                    break;
                }
                // $05:AEB3. The previous attack constrains the next draw.
                int roll = random();
                int action = next switch { 1 => 1 + (roll & 1), 2 => (roll & 1) * 3, _ => roll & 3 };
                if (action == 0)
                {
                    count = 3;
                    Select(VilePhase.Bombs, 1, read);
                }
                else if (action == 3)
                {
                    count = random() & 3;
                    Select(VilePhase.Shield, 5, read, count switch { 0 => 180, 1 => 140, 2 => 100, _ => 80 });
                }
                else
                {
                    ramContact = false;
                    Select(VilePhase.Ram, 3, read);
                    step = new(Sound: 0x31);
                }
                break;
            case VilePhase.Bombs:
                if (trigger)
                {
                    fired = true;
                    step = new(VileAttack.Bomb, --count, 0x58);
                }
                if (end)
                {
                    if (count > 0) Select(VilePhase.Bombs, 1, read);
                    else { next = 1; Select(VilePhase.Brake, 2, read); }
                }
                break;
            case VilePhase.Ram:
                // $05:AD92 probes stage geometry ahead of the armor. The extra
                // $2E contact area is armed only after the wind-up script ends.
                if (end) ramContact = true;
                if (vx > -4 && vx < 4) vx += FixedSingle.FromSubpixels(Facing * 32);
                X += vx;
                if (ramContact && (Right ? X >= RoomWidth - 44 : X <= 44))
                {
                    X = Right ? RoomWidth - 44 : 44;
                    vx = 0;
                    Phase = VilePhase.Impact;
                    Timer = 50;
                    step = new(Sound: 0x49, Shake: true);
                }
                break;
            case VilePhase.Impact:
                if (--Timer == 0) { next = 0; Select(VilePhase.Brake, 4, read); }
                break;
            case VilePhase.Brake:
                if (end) Rest(next == 1 ? 120 : 48, next);
                break;
            case VilePhase.Shield:
                // $05:AE51 reads $09CC bit one, then clears the flag on exit.
                ShieldLit = (logicClock & 2) != 0;
                if (--Timer == 0)
                {
                    ShieldLit = false;
                    Select(VilePhase.Pulse, 7, read);
                }
                break;
            case VilePhase.Pulse:
                if (trigger) { fired = true; step = new(VileAttack.Pulse, count, 4); }
                if (end) Select(VilePhase.Unshield, 6, read);
                break;
            case VilePhase.Unshield:
                if (end) Rest(60, 1);
                break;
            case VilePhase.Wreck:
                wreckAge++;
                if (Timer > 0)
                    Timer--;
                else if (whiteConfirmed)
                {
                    Y += 16;
                    Pilot = true;
                    Select(VilePhase.Change, 0, read, 256 + 30);
                }
                else if (((taskClock ?? wreckAge) & 7) == 0)
                {
                    // $05:AF61 checks the completion bits before $02:E1FD.
                    if (paletteSteps == whiteDistance) whiteConfirmed = true;
                    else paletteSteps++;
                }
                break;
            case VilePhase.Change:
                if (--Timer == 0) { Phase = VilePhase.PilotFill; Timer = 2; }
                break;
            case VilePhase.Jump:
                if (end)
                {
                    vx = Facing * 3;
                    vy = -7;
                    Select(VilePhase.Fire, 3, read);
                }
                break;
            case VilePhase.Climb:
                if (end)
                {
                    Y -= 2;
                    if (Y <= 64)
                    {
                        count = 6;
                        Select(VilePhase.Fire, airAttack == VileAttack.Bullet ? 7 : 6, read);
                    }
                }
                break;
            case VilePhase.Fire:
                if (airAttack == VileAttack.Fireball) MovePilot();
                if (airAttack == VileAttack.Fireball ? end : trigger)
                {
                    fired = true;
                    step = new(airAttack, Sound: airAttack switch
                    {
                        VileAttack.Fireball => 0x58, VileAttack.Snare => 0x5A, _ => 0x70
                    });
                }
                if (end)
                {
                    if (airAttack == VileAttack.Bullet && --count > 0) Select(VilePhase.Fire, 7, read);
                    else Select(VilePhase.Fall, airAttack == VileAttack.Fireball ? 4 : 2, read);
                }
                break;
            case VilePhase.Fall:
                MovePilot();
                if (Y >= 168)
                {
                    vx = vy = 0;
                    Y = 168;
                    Select(VilePhase.Landing, 8, read);
                }
                break;
            case VilePhase.Landing:
                if (!end) break;
                Face();
                if (airAttack == VileAttack.Fireball) Rest(30, Fortress || (random() & 1) == 0 ? 2 : 6);
                else if (snared)
                {
                    vx = Facing * 4;
                    Select(VilePhase.Pursue, 9, read);
                }
                else Rest(30, 0);
                break;
            case VilePhase.Pursue:
                X += vx;
                // $05:A7EE and $05:A7F6 use signed half-open ranges.
                if (canGrab && player.X.Floor() - X.Floor() is >= -32 and < 32 &&
                    player.Y.Floor() - Y.Floor() is >= -24 and < 24)
                {
                    vx = 0;
                    Select(VilePhase.Grab, 10, read);
                }
                else if (X <= 34 || X >= RoomWidth - 34) { X = Right ? RoomWidth - 34 : 34; Rest(30, 0); }
                break;
            case VilePhase.Grab:
                if (Timer == 0 && end) { Timer = 60; step = new(Strike: true); }
                else if (Timer > 0 && --Timer == 0)
                {
                    step = new(Strike: true);
                    Select(VilePhase.Release, 11, read);
                }
                break;
            case VilePhase.Release:
                if (end) Rest(30, 0);
                break;
        }
        animation.Advance(0x3F0000, read);
        if (!Pilot) rider.Advance(0x3F0000, read);
        return step;

        void Face() => Right = player.X >= X;
        void Jump()
        {
            Face();
            airAttack = VileAttack.Fireball;
            Select(VilePhase.Jump, 2, read);
        }
        void Rest(int time, int action)
        {
            ramContact = false;
            vx = vy = 0;
            next = action;
            Select(VilePhase.Idle, 0, read, time);
        }
        void MovePilot()
        {
            X += vx;
            if (X < 34 || X > RoomWidth - 34) { X = X < 34 ? 34 : RoomWidth - 34; vx = 0; }
            vy += FixedSingle.FromSubpixels(64);
            Y += vy;
        }
    }
}
