using System;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Levels;

/// <summary>X1 $87:FCFC and $87:FD05. An unsuccessful request leaves the
/// byte counter at zero. The next decrement wraps to 255.</summary>
[XSharp.Serialization.Serializable]
public sealed class ElectricDischargeControl
{
    public byte Remaining { get; private set; }

    public void Reset() => Remaining = 1;

    public bool Advance(byte interval, Func<bool> emit)
    {
        Remaining = unchecked((byte)(Remaining - 1));
        if (Remaining != 0 || !emit()) return false;
        Remaining = interval;
        return true;
    }
}

/// <summary>Motion and selector zero of X1 actor $45, independent of rendering.</summary>
[XSharp.Serialization.Serializable]
public sealed class ElectricArcControl
{
    private Vector start;
    private byte phase;
    private bool horizontal;
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public byte Delay { get; private set; }
    public int Image => phase switch { < 2 => 0, 3 or 4 => 2, _ => 1 };

    public void Initialize(Vector position, Direction direction, byte delay)
    {
        Origin = start = position;
        Delay = delay;
        phase = 0;
        horizontal = direction is Direction.LEFT or Direction.RIGHT;
        Velocity = direction switch
        {
            Direction.LEFT => new(-3, 0),
            Direction.RIGHT => new(3, 0),
            Direction.DOWN => new(0, 3),
            Direction.UP => new(0, -3),
            _ => throw new ArgumentOutOfRangeException(nameof(direction))
        };
    }

    public bool Advance()
    {
        if (Delay != 0)
            Delay--;
        else
            Origin += Velocity;
        phase = (byte)((phase + 1) % 6);
        int distance = horizontal ? Origin.X.Floor() - start.X.Floor() : Origin.Y.Floor() - start.Y.Floor();
        return System.Math.Abs(distance) < 320;
    }
}
