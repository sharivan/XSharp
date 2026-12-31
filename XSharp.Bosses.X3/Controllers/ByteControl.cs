using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

public enum BytePhase
{
    AwaitRoom, Load, Drop, Land, Wait, Introduction, Fill,
    Throw, Recover, AimMagnet, Windup, Rush, Impact, AimRush, Uppercut, Turn, CheckRange, Punch,
    Defeated, Farewell, Retreat, Explosion, Exit,
    CommitResult, ExitDelay
}

public enum ByteAction { None, Magnet, Wall, Lift, Slam }

/// <summary>X3 USA $3C:C444. The controller works relative to the current room.</summary>
[XSharp.Serialization.Serializable]
public sealed class ByteControl
{
    public const int Script = 0x3FC413;
    public const int ScriptLength = 0x114;
    private NativeSpriteAnimation animation = new();
    private bool retry, fired;
    private int floor, step, distance;
    public BytePhase Phase { get; private set; }
    public bool Right { get; private set; }
    public bool Fighting => Phase is >= BytePhase.Throw and <= BytePhase.Punch;
    public bool Destroyed { get; private set; }
    public int Timer { get; private set; }
    public int Pose => animation.Frame;
    public int X { get; private set; } = 192;
    public int Y { get; private set; } = -32;
    public int VelocityX => Phase == BytePhase.Rush ? Right ? 4 : -4 : 0;

    public static int Damage(int column)
    {
        ReadOnlySpan<byte> row = [1, 1, 16, 2, 8, 4, 1, 1, 1, 1, 1, 2, 0, 1, 2, 1, 1, 1, 1,
            1, 5, 0, 1, 5, 1, 2, 3, 1, 2, 2, 128, 3, 2, 1, 2, 1, 1, 0];
        return (uint)column < row.Length ? row[column] : 0;
    }

    // $05:B4E0 compares the unsigned low byte to three distance thresholds.
    public static int Repulsion(bool rightWall, int playerX, long clock)
    {
        int distance = (rightWall ? 240 - playerX : playerX - 16) & 255;
        int mask = distance < 30 ? 0 : distance < 50 ? 1 : 3;
        return distance >= 72 || (clock & mask) != 0 ? 0 : rightWall ? -1 : 1;
    }

    public void Enter(int floorY, bool repeat)
    {
        floor = floorY - 40;
        retry = repeat;
        Phase = BytePhase.Load;
        Timer = 30;
    }

    public void Finish(bool destroyed, Func<int, bool, int> read = null)
    {
        Destroyed = destroyed;
        Phase = BytePhase.Defeated;
        Timer = 0;
        if (read != null)
        {
            animation.Set(Script, 0, read);
            animation.Advance(0x3F0000, read);
        }
    }

    public ByteAction Advance(Vector target, int hp, bool contact, bool speaking,
        Func<int, bool, int> read, OfficerRetreatInput? retreat = null)
    {
        bool end = (animation.Flags & 128) != 0;
        bool marker = (animation.Flags & 64) != 0 && !fired;
        var action = ByteAction.None;
        void Select(BytePhase phase, int selector)
        {
            Phase = phase;
            animation.Set(Script, selector, read);
            fired = false;
        }

        switch (Phase)
        {
            case BytePhase.Load:
                if (--Timer == 0) Select(BytePhase.Drop, 0);
                break;
            case BytePhase.Drop:
                Y += 3;
                if (Y >= floor)
                {
                    Y = floor;
                    Select(BytePhase.Land, 0);
                }
                break;
            case BytePhase.Land:
                if (end) { Timer = 30; Select(BytePhase.Wait, 0); }
                break;
            case BytePhase.Wait:
                if (Timer > 0) { Timer--; break; }
                Phase = retry ? BytePhase.Fill : BytePhase.Introduction;
                if (retry) Timer = 120;
                break;
            case BytePhase.Introduction:
                if (!speaking) { Phase = BytePhase.Fill; Timer = 2; }
                break;
            case BytePhase.Fill:
                if (--Timer != 0) break;
                if (hp < 32) Timer = 2;
                else Select(BytePhase.Throw, 14);
                break;
            case BytePhase.Throw:
                if (marker) { fired = true; action = ByteAction.Magnet; }
                if (end) Select(BytePhase.Recover, 15);
                break;
            case BytePhase.Recover:
                if (end) { Timer = 60; Select(BytePhase.AimRush, 0); }
                break;
            case BytePhase.AimMagnet:
            case BytePhase.AimRush:
                Right = target.X > X;
                if (--Timer == 0)
                {
                    if (Phase == BytePhase.AimMagnet) Select(BytePhase.Throw, 14);
                    else Select(BytePhase.Windup, 1);
                }
                break;
            case BytePhase.Windup:
                if (!end) break;
                Select(BytePhase.Rush, 2);
                goto case BytePhase.Rush;
            case BytePhase.Rush:
                X += VelocityX;
                if (contact)
                {
                    Right = target.X > X;
                    Select(BytePhase.Uppercut, 3);
                }
                else if (X <= 28 || X >= 228)
                {
                    // $06:EA5C terrain box is offset by four away from the facing side.
                    X = Right ? 228 : 28;
                    Timer = 60;
                    Phase = BytePhase.Impact;
                    action = ByteAction.Wall;
                }
                break;
            case BytePhase.Impact:
                if (--Timer == 0) { Timer = 60; Select(BytePhase.AimMagnet, 0); }
                break;
            case BytePhase.Uppercut:
                if (marker) { fired = true; action = ByteAction.Lift; }
                if (end) { Timer = 10; Select(BytePhase.Turn, 5); }
                break;
            case BytePhase.Turn:
                Right = target.X > X;
                if (--Timer == 0) Phase = BytePhase.CheckRange;
                break;
            case BytePhase.CheckRange:
                Right = target.X > X;
                int dx = target.X.Floor() - X, dy = target.Y.Floor() - Y;
                if (dx is >= -56 and < 56 && dy is >= -64 and < 64)
                    Select(BytePhase.Punch, 6);
                else { Timer = 120; Phase = BytePhase.AimRush; }
                break;
            case BytePhase.Punch:
                if (marker) { fired = true; action = ByteAction.Slam; }
                if (end) { Timer = 60; Select(BytePhase.AimRush, 0); }
                break;
            case BytePhase.Defeated:
                // $3C:C894 branches around DEC $39. Bit falls through it.
                if (Timer == 0)
                {
                    Right = target.X.Floor() >= X;
                    animation.Set(Script, 0, read);
                    Timer = 30;
                }
                else if (--Timer == 0) Phase = BytePhase.Farewell;
                break;
            case BytePhase.Farewell:
                if (!speaking) Phase = BytePhase.CommitResult;
                break;
            case BytePhase.CommitResult:
                Phase = Destroyed ? BytePhase.Explosion : BytePhase.Retreat;
                if (!Destroyed)
                {
                    // $05:A9B2 captures the current integer Y without moving.
                    floor = Y;
                    distance = step = 1;
                    Timer = 0;
                }
                break;
            case BytePhase.Retreat:
                var next = OfficerRetreatInput.Advance(retreat, ++Timer, floor, ref step, ref distance);
                Y = next.Y;
                if (next.Leaving)
                {
                    Phase = BytePhase.ExitDelay;
                    Timer = step;
                }
                break;
            case BytePhase.ExitDelay:
                Timer = (Timer - 1) & 255;
                if (Timer == 0) Phase = BytePhase.Exit;
                break;
        }
        if (animation.ScriptAddress != 0) animation.Advance(0x3F0000, read);
        return action;
    }
}
