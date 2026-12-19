using XSharp.Enemies.Common.Native;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

public enum RightodWeather
{
    Clear, Dormant, Rain
}

internal enum RightodPhase
{
    Seed, Waiting, Opening, Hunting, Falling, Folding, Resting, Leaving,
    Latching, Attached, Releasing, Thrown, Recovering, Cooling
}

/// <summary>X2 USA $02:C161..C63F. The host supplies the weather, target overlap and floor contact.</summary>
[XSharp.Serialization.Serializable]
internal sealed class RightodMotion
{
    internal RightodPhase Phase { get; private set; }
    internal bool Charged { get; private set; }
    internal bool Attached => Phase is RightodPhase.Latching or RightodPhase.Attached;
    internal bool Moving { get; private set; }
    internal bool SweepsFloor => Phase is RightodPhase.Falling or RightodPhase.Thrown;
    internal Vector Velocity { get; private set; }
    internal int Age { get; private set; }
    private int aimClock, struggleClock, inputs, delay;
    private bool started;
    private enum Change { None, Charge, Discharge, Changing }
    private Change change;

    internal void Step(Vector origin, Vector? target, RightodWeather weather,
        bool canAttach = false, bool struggled = false, bool facingRight = false)
    {
        Age++;
        Moving = false;
        switch (Phase)
        {
            case RightodPhase.Seed:
                Charged = false;
                Set(0x19);
                Phase = RightodPhase.Waiting;
                break;
            case RightodPhase.Waiting:
                if (weather != RightodWeather.Dormant)
                    Phase = RightodPhase.Opening;
                break;
            case RightodPhase.Opening:
                if (AdvanceFrame())
                {
                    Set(0x12);
                    aimClock = 1;
                    Phase = RightodPhase.Hunting;
                }
                break;
            case RightodPhase.Hunting:
                if (change == Change.None && OutsideCorridor(origin))
                {
                    Phase = RightodPhase.Leaving;
                    started = false;
                    break;
                }
                UpdateForm(weather, attached: false);
                if (canAttach && target.HasValue)
                {
                    change = Change.None;
                    Phase = RightodPhase.Latching;
                    struggleClock = 128;
                    inputs = 0;
                    started = false;
                    break;
                }
                if (--aimClock == 0)
                {
                    aimClock = 15;
                    Velocity = target is { } point ? Aim(origin, point) : Vector.NULL_VECTOR;
                }
                Moving = true;
                break;
            case RightodPhase.Leaving:
                if (!started)
                {
                    started = true;
                    Velocity = (0, -2);
                    break;
                }
                AdvanceFrame();
                Moving = true;
                break;
            case RightodPhase.Latching:
            case RightodPhase.Attached:
                if (!target.HasValue)
                {
                    Phase = RightodPhase.Releasing;
                    break;
                }
                if (Phase == RightodPhase.Latching)
                {
                    if (!started)
                    {
                        Set(Charged ? 0x1C : 0x13);
                        started = true;
                    }
                    else if (AdvanceFrame())
                        Phase = RightodPhase.Attached;
                }
                else if (change == Change.None && OutsideCorridor(origin))
                    Phase = RightodPhase.Releasing;
                else
                    UpdateForm(weather, attached: true);
                // $02:C5B9 restarts the window without testing input on the expiry update.
                if (--struggleClock == 0)
                {
                    struggleClock = 128;
                    inputs = 0;
                }
                else if (struggled && ++inputs == 20)
                    Phase = RightodPhase.Releasing;
                break;
            case RightodPhase.Releasing:
                change = Change.None;
                delay = 16;
                Velocity = (FixedSingle.FromSubpixels(facingRight ? -361 : 361), FixedSingle.FromSubpixels(-361));
                Set(Charged ? 0x1D : 0x15);
                Phase = RightodPhase.Thrown;
                Moving = true;
                break;
            case RightodPhase.Thrown:
                if (delay == 0 || --delay == 0)
                    ApplyGravity();
                AdvanceFrame(holdEnd: true);
                Moving = true;
                break;
            case RightodPhase.Falling:
                if (!started)
                {
                    started = true;
                    Velocity = (0, -4);
                    Set(0x12);
                    break;
                }
                ApplyGravity();
                Moving = true;
                break;
            case RightodPhase.Folding:
                if (!started)
                {
                    started = true;
                    Set(0x14);
                }
                else if (AdvanceFrame())
                    Phase = RightodPhase.Resting;
                break;
            case RightodPhase.Recovering:
                Recover();
                break;
            case RightodPhase.Cooling:
                if (--delay == 0)
                    Phase = RightodPhase.Resting;
                break;
            case RightodPhase.Resting:
                if (weather != RightodWeather.Dormant)
                    Phase = RightodPhase.Seed;
                break;
        }
    }

    internal void Land()
    {
        if (!SweepsFloor)
            return;
        Phase = Phase == RightodPhase.Thrown ? RightodPhase.Recovering : RightodPhase.Folding;
        Moving = started = false;
        Velocity = Vector.NULL_VECTOR;
    }

    private void Recover()
    {
        if (!started)
        {
            started = true;
            if (Charged)
                Set(0x1A);
        }
        else if (animation.Id == 0x15 || (animation.Id == 0x1A && animation.EndMarker))
            Set(0x14);
        else if (AdvanceFrame() && animation.Id == 0x14)
        {
            delay = 60;
            Phase = RightodPhase.Cooling;
        }
    }

    private void ApplyGravity() => Velocity = (Velocity.X, Velocity.Y + FixedSingle.FromSubpixels(64));

    private void UpdateForm(RightodWeather weather, bool attached)
    {
        switch (change)
        {
            case Change.None:
                if (!attached)
                    AdvanceFrame();
                if (Charged && weather != RightodWeather.Rain)
                    change = Change.Discharge;
                else if (!Charged && weather == RightodWeather.Rain)
                    change = Change.Charge;
                else if (!Charged && weather == RightodWeather.Dormant)
                {
                    Phase = attached ? RightodPhase.Releasing : RightodPhase.Falling;
                    started = false;
                }
                break;
            case Change.Charge:
            case Change.Discharge:
                Set(change == Change.Charge ? (attached ? 0x0D : 0x16) : (attached ? 0x1A : 0x1B));
                change = Change.Changing;
                break;
            case Change.Changing:
                if (AdvanceFrame())
                {
                    Charged = !Charged;
                    change = Change.None;
                    if (!attached)
                        Set(Charged ? 0x0C : 0x12);
                }
                break;
        }
    }

    private static bool OutsideCorridor(Vector origin) => (ushort) origin.X.Floor() is < 0xB88 or >= 0x12F0;

    private static Vector Aim(Vector origin, Vector target)
    {
        int code = NativeAim32.Select((ushort) origin.X.Floor(), (ushort) origin.Y.Floor(),
            (ushort) target.X.Floor(), (ushort) target.Y.Floor(), Octant);
        return (Speed(code), -Speed(code + 8));

        // Fold the X2 $06:B04F octants and $06:F324 signed velocity circle.
        static byte Octant(int index)
        {
            int angle = index & 7;
            if ((index & 8) != 0)
                angle = 8 - angle;
            if ((index & 16) != 0)
                angle = 16 - angle;
            return (byte) (((index & 32) != 0 ? -angle : angle) & 31);
        }

        static FixedSingle Speed(int angle)
        {
            ReadOnlySpan<int> quarter = [0, 99, 195, 284, 361, 425, 472, 501, 512];
            int n = angle & 15;
            int component = quarter[n > 8 ? 16 - n : n];
            if ((angle & 16) != 0)
                component = -component;
            // $02:C59A subtracts an arithmetic quarter, including negative odd words.
            return FixedSingle.FromSubpixels(component - (component >> 2));
        }
    }

    private RightodAnimation animation = new();
    internal int Frame => animation.Frame;
    private void Set(int script) => animation.Set((byte) script);
    private bool AdvanceFrame(bool holdEnd = false)
    {
        if (!holdEnd || !animation.EndMarker)
            animation.Advance();
        return animation.EndMarker;
    }
}

/// <summary>X2 family $2D at $2F:B78D. AdvanceFrame observes the marker as soon as it loads.</summary>
[XSharp.Serialization.Serializable]
internal sealed class RightodAnimation : X2AnimationCursor
{
    internal RightodAnimation()
    {
        Set(0x19);
    }

    protected override X2AnimationScript Script(byte id) => Scripts[id];

    private static readonly Dictionary<byte, X2AnimationScript> Scripts = new()
    {
        [0x0C] = new(0xB83B, [new(2, 0, 22), new(2, 0, 23), new(2, 0x80, 24)], 0),
        [0x0D] = new(0xB846,
        [
            new(32, 0, 25), new(2, 0, 26), new(4, 0, 25), new(4, 0, 27),
            new(4, 0, 28), new(6, 0, 29), new(48, 0x80, 30)
        ], 0),
        [0x12] = new(0xB8C8, [new(2, 0, 55), new(2, 0, 54), new(2, 0x80, 55)], 0),
        [0x13] = new(0xB8D3, [new(32, 0, 53), new(2, 0, 56), new(3, 0, 57), new(32, 0x80, 56)], 0),
        [0x14] = new(0xB8E1,
        [
            new(32, 0, 59), new(3, 0, 58), new(2, 0, 60), new(2, 0, 58), new(48, 0x80, 60)
        ], 0),
        [0x15] = new(0xB8F2, [new(32, 0, 56), new(3, 0, 57), new(3, 0, 56), new(32, 0x80, 53)], 0),
        [0x16] = new(0xB900,
        [
            new(2, 0, 61), new(2, 0, 62), new(2, 0, 63), new(2, 0, 64), new(2, 0, 65), new(2, 0, 66),
            new(2, 0, 67), new(2, 0, 68), new(2, 0, 69), new(2, 0, 70), new(2, 0, 71), new(2, 0, 72),
            new(2, 0, 73), new(2, 0, 74), new(2, 0, 75), new(2, 0, 73), new(2, 0, 74), new(2, 0x80, 75)
        ], 0),
        [0x19] = new(0xB960,
        [
            new(48, 0, 60), new(2, 0, 58), new(2, 0, 60), new(3, 0, 58), new(32, 0x80, 59)
        ], 0),
        [0x1A] = new(0xB971,
        [
            new(48, 0, 30), new(6, 0, 29), new(4, 0, 28), new(4, 0, 27),
            new(4, 0, 25), new(2, 0, 26), new(32, 0x80, 25)
        ], 0),
        [0x1B] = new(0xB988,
        [
            new(2, 0, 75), new(2, 0, 74), new(2, 0, 73), new(2, 0, 75), new(2, 0, 74), new(2, 0, 73),
            new(2, 0, 72), new(2, 0, 71), new(2, 0, 70), new(2, 0, 69), new(2, 0, 68), new(2, 0, 67),
            new(2, 0, 66), new(2, 0, 65), new(2, 0, 64), new(2, 0, 63), new(2, 0, 62), new(2, 0x80, 61)
        ], 0),
        [0x1C] = new(0xB9C0, [new(32, 0, 76), new(3, 0, 77), new(32, 0x80, 77)], 0),
        [0x1D] = new(0xB9CB, [new(32, 0, 77), new(3, 0, 77), new(32, 0x80, 76)], 0)
    };
}
