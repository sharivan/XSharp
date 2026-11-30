using System;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

/// <summary>Original id02 at $01:8963. Target placement/activation belongs to the
/// level; this controller needs neither a ROM nor a graphics/audio device.</summary>
[Serializable]
public sealed class X2ItemTracerControl
{
    public readonly record struct State(bool Alive, byte Routine, byte Phase, byte Timer, bool Right, bool Hidden, bool DrawReady,
        bool InBounds, Vector Origin, Vector Velocity, Vector Target, byte Selector, ushort Script, byte Remaining);
    private NativeAnimation animation = new();
    private bool right, hidden, inBounds, drawReady;
    private byte routine, phase, timer, selector;
    private int x, y, tx, ty;
    private short vx, vy;
    public bool Alive
    {
        get; private set;
    }
    public bool Visible => Alive && drawReady && !hidden;
    public byte Image => animation.Frame;
    public byte Flags => animation.Flags;
    public byte? SoundRequested
    {
        get; private set;
    }
    public Vector Origin => new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
    public Vector Velocity => new(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(vy));
    public State Snapshot => Alive ? new(true, routine, phase, timer, right, hidden, drawReady, inBounds, Origin, Velocity, new(tx, ty), selector, animation.Address, animation.Remaining) : default;
    public void Initialize(Vector player, bool facingRight)
    {
        Alive = inBounds = true;
        right = facingRight;
        hidden = drawReady = false;
        routine = 2;
        phase = selector = 0;
        timer = 60;
        x = player.X.Floor() << 8;
        y = (player.Y.Floor() - 16) << 8;
        vx = (short) (right ? 512 : -512);
        vy = 0;
        tx = ty = 0;
        animation.Set(0x93, 0);
        SoundRequested = null;
    }
    /// <param name="firstTarget">First active native actor3B, in slot order.
    /// The native routine copies its position once, rather than following it.</param>
    public void Step(Vector? firstTarget, int cameraX, int cameraY)
    {
        SoundRequested = null;
        if (!Alive)
            return;
        if (routine == 4)
        {
            Alive = false;
            return;
        }
        if (!inBounds)
        {
            routine = 4;
            return;
        }
        switch (phase)
        {
            case 0:
                x = Wrap(x + vx);
                if (timer != 0)
                    timer--;
                else if (firstTarget is { } target)
                {
                    tx = target.X.Floor();
                    ty = target.Y.Floor();
                    phase = 2;
                }
                break;
            case 2:
                short dx = unchecked((short) (tx - (x >> 8))), dy = unchecked((short) (ty - (y >> 8)));
                int length = Length(dx, dy);
                if (length < 12)
                {
                    phase = 4;
                    timer = 120;
                    selector = 1;
                    animation.Set(0x93, 1);
                }
                else
                {
                    // CX4 command0D divides by the integer command15 length.
                    // Rounding after a floating-point normalization loses subpixels.
                    vx = unchecked((short) (dx * 1024 / length));
                    vy = unchecked((short) (dy * 1024 / length));
                    x = Wrap(x + vx);
                    y = Wrap(y + vy);
                }
                break;
            case 4:
                if (--timer == 0)
                {
                    phase = 6;
                    timer = 60;
                }
                if ((timer & 15) == 0)
                    SoundRequested = 0x59;
                break;
            case 6:
                if (--timer == 0)
                    routine = 4;
                hidden = !hidden;
                break;
        }
        animation.Advance();
        inBounds = unchecked((ushort) ((x >> 8) - cameraX + 32)) < 320 && unchecked((ushort) ((y >> 8) - cameraY + 16)) < 256;
        drawReady = inBounds;
    }
    private static int Length(short x, short y)
    {
        long square = (long) x * x + (long) y * y;
        int root = (int) System.Math.Sqrt(square);
        while ((long) (root + 1) * (root + 1) <= square)
            root++;
        while ((long) root * root > square)
            root--;
        return root;
    }
    private static int Wrap(int value)
    {
        return (value << 8) >> 8;
    }

    public void Restore(State value)
    {
        if (!value.Alive)
        {
            if (value != default)
                throw new ArgumentException("Invalid inactive Item Tracer state.");
            Alive = false;
            SoundRequested = null;
            return;
        }
        if (value.Routine is not (2 or 4) || value.Phase is not (0 or 2 or 4 or 6) || value.Selector != (value.Phase < 4 ? 0 : 1) ||
            value.Timer > (value.Phase == 4 ? 120 : 60) || value.Remaining == 0)
            throw new ArgumentException("Invalid Item Tracer state.");
        var clock = new NativeAnimation();
        clock.Restore(0x93, value.Selector, value.Script, value.Remaining);
        if (value.Remaining > X2ItemTracerData.Get(value.Selector).Entries[(value.Script - X2ItemTracerData.Get(value.Selector).Address) / 3].Duration)
            throw new ArgumentException("Invalid Item Tracer countdown.");
        Alive = true;
        routine = value.Routine;
        phase = value.Phase;
        timer = value.Timer;
        right = value.Right;
        hidden = value.Hidden;
        drawReady = value.DrawReady;
        inBounds = value.InBounds;
        x = value.Origin.X.RawValue >> 8;
        y = value.Origin.Y.RawValue >> 8;
        vx = (short) (value.Velocity.X.RawValue >> 8);
        vy = (short) (value.Velocity.Y.RawValue >> 8);
        tx = value.Target.X.Floor();
        ty = value.Target.Y.Floor();
        selector = value.Selector;
        animation = clock;
        SoundRequested = null;
    }
}
