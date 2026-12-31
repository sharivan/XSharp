using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

public enum BitPhase
{
    AwaitRoom, Load, Drop, Land, Wait, Introduction, Fill, Throw, Recover, Repeat,
    Jump, Windup, Dash, Fall, Touchdown, Defeated, Farewell, Retreat, Explosion, Exit,
    CommitResult, ExitDelay
}
public enum BitAttack { None, Ring, Dash, Fireball }

/// <summary>X3 USA $07:8F43. Room-relative coordinates, positive Y down.</summary>
[XSharp.Serialization.Serializable]
public sealed class BitControl
{
    public const int Script = 0x3FC36B;
    public const int ScriptLength = 0xA8;
    private NativeSpriteAnimation animation = new();
    private int floor, throws, jumps, distance, speed;
    private bool fired, repeatVisit;
    public int FloorY => floor + 24;
    public int Cycle { get; private set; }
    public int Timer { get; private set; }
    public int Pose => animation.Frame;
    public BitPhase Phase { get; private set; }
    public bool Fighting => Phase is >= BitPhase.Throw and <= BitPhase.Touchdown;
    public bool Airborne => Phase is BitPhase.Jump or BitPhase.Windup or BitPhase.Dash or BitPhase.Fall ||
        Phase == BitPhase.Defeated && Timer == 0;
    public bool Right { get; private set; }
    public FixedSingle X { get; private set; } = 208;
    public FixedSingle Y { get; private set; } = -32;
    public FixedSingle SpeedY { get; private set; }
    public bool Destroyed { get; private set; }

    public static int Damage(int column)
    {
        ReadOnlySpan<byte> row = [1,1,16,2,8,4,1,1,1,3,1,1,0,3,128,5,1,1,1,1,1,0,5,128,1,2,3,2,1,2,128,3,2,3,2,1,1,0];
        return (uint)column < row.Length ? row[column] : 0;
    }

    public void Enter(int floorY, bool retry)
    {
        floor = floorY - 24;
        repeatVisit = retry;
        Phase = BitPhase.Load;
        Timer = 30;
    }

    public void Finish(bool destroyed)
    {
        Destroyed = destroyed;
        Timer = Airborne ? 0 : 30;
        Phase = BitPhase.Defeated;
        SpeedY = 0;
    }

    public BitAttack Advance(Vector target, int hp, Func<byte> random, Func<int, bool, int> read,
        bool speaking = false, OfficerRetreatInput? retreat = null)
    {
        bool end = (animation.Flags & 128) != 0;
        BitAttack attack = BitAttack.None;
        void Select(BitPhase phase, int selector)
        {
            Phase = phase;
            animation.Set(Script, selector, read);
        }
        void Leap()
        {
            Right = target.X > X;
            SpeedY = -7;
            Select(BitPhase.Jump, 7);
        }
        void BeginThrow()
        {
            fired = false;
            Select(BitPhase.Throw, 2);
        }

        switch (Phase)
        {
            case BitPhase.Load:
                if (--Timer == 0) Select(BitPhase.Drop, 4);
                break;
            case BitPhase.Drop:
                Y += 3;
                if (Y >= floor) { Y = floor; Select(BitPhase.Land, 6); }
                break;
            case BitPhase.Land:
                if (end) { Timer = 30; Select(BitPhase.Wait, 0); }
                break;
            case BitPhase.Wait:
                if (Timer > 0) { Timer--; break; }
                Phase = repeatVisit ? BitPhase.Fill : BitPhase.Introduction;
                if (repeatVisit) Timer = 120;
                break;
            case BitPhase.Introduction:
                if (!speaking) { Phase = BitPhase.Fill; Timer = 2; }
                break;
            case BitPhase.Fill:
                if (--Timer != 0) break;
                if (hp < 32) Timer = 2;
                else { Right = target.X > X; BeginThrow(); }
                break;
            case BitPhase.Throw:
                if (!fired && (animation.Flags & 64) != 0)
                {
                    attack = (Cycle & 1) == 0 ? BitAttack.Ring : BitAttack.Fireball;
                    fired = true;
                    throws++;
                }
                else if (end) Select(BitPhase.Recover, 3);
                break;
            case BitPhase.Recover:
                if (!end) break;
                if (hp < 16 && throws == 1)
                {
                    Timer = 40;
                    Select(BitPhase.Repeat, 0);
                }
                else
                {
                    jumps = (random() & 3) + 3;
                    Leap();
                }
                break;
            case BitPhase.Repeat:
                if (--Timer == 0) BeginThrow();
                break;
            case BitPhase.Jump:
            case BitPhase.Fall:
                SpeedY += FixedSingle.FromSubpixels(64);
                Y += SpeedY;
                if (Y >= floor)
                {
                    Y = floor;
                    SpeedY = 0;
                    Select(BitPhase.Touchdown, 6);
                    break;
                }
                if (Phase == BitPhase.Fall) break;
                if (end && Pose != 3) animation.Set(Script, 4, read);
                int dy = target.Y.Floor() - Y.Floor();
                if (SpeedY > 0 && dy is >= -24 and < 24)
                {
                    SpeedY = 0;
                    Select(BitPhase.Windup, 1);
                }
                break;
            case BitPhase.Windup:
                if (end)
                {
                    Right = target.X > X;
                    Select(BitPhase.Dash, 5);
                    attack = BitAttack.Dash;
                }
                break;
            case BitPhase.Dash:
                X += Right ? 4 : -4;
                if (X <= 16 || X >= 240)
                {
                    X = Right ? 240 : 16;
                    Select(BitPhase.Fall, 4);
                }
                break;
            case BitPhase.Touchdown:
                if (!end) break;
                if (--jumps > 0) Leap();
                else
                {
                    Cycle++;
                    throws = 0;
                    Right = target.X > X;
                    BeginThrow();
                }
                break;
            case BitPhase.Defeated:
                // $07:9325 always returns after the airborne path, including
                // the visit that first probes a solid pixel and installs six.
                if (Airborne || Y.Floor() < floor)
                {
                    SpeedY += FixedSingle.FromSubpixels(64);
                    Y += SpeedY;
                    if (Y.Floor() <= floor) break;
                    Y -= Y.Floor() - floor;
                    SpeedY = 0;
                    Timer = 30;
                    animation.Set(Script, 6, read);
                    break;
                }
                if (Timer == 30)
                {
                    // $07:9345 calls $02:E13F once, then falls into DEC $39.
                    Right = target.X.Floor() >= X.Floor();
                    animation.Set(Script, 0, read);
                }
                if (--Timer == 0) Phase = BitPhase.Farewell;
                break;
            case BitPhase.Farewell:
                if (!speaking) Phase = BitPhase.CommitResult;
                break;
            case BitPhase.CommitResult:
                Phase = Destroyed ? BitPhase.Explosion : BitPhase.Retreat;
                if (!Destroyed)
                {
                    // $05:A9B2 captures the current integer Y without moving.
                    floor = Y.Floor();
                    distance = speed = 1;
                    Timer = 0;
                }
                break;
            case BitPhase.Retreat:
                var next = OfficerRetreatInput.Advance(retreat, ++Timer, floor, ref speed, ref distance);
                Y += next.Y - Y.Floor();
                if (next.Leaving)
                {
                    Phase = BitPhase.ExitDelay;
                    Timer = speed;
                }
                break;
            case BitPhase.ExitDelay:
                Timer = (Timer - 1) & 255;
                if (Timer == 0) Phase = BitPhase.Exit;
                break;
        }
        if (animation.ScriptAddress != 0) animation.Advance(0x3F0000, read);
        return attack;
    }
}
