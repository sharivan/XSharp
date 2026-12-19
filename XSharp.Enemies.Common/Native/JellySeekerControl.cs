using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.Common.Native;

public enum JellySeekerPhase
{
    Choosing, Moving, Preparing, Discharging
}

/// <summary>X2 USA $2A:C5ED..C733 body decisions and animation-gated discharge.
/// The host supplies native tables, a target and RNG; no renderer, audio device or ROM is retained.
/// The separately allocated companion and native combat/debris services remain host concerns.</summary>
[XSharp.Serialization.Serializable]
public sealed class JellySeekerControl
{
    public JellySeekerPhase Phase
    {
        get; private set;
    }
    public Vector Origin
    {
        get; private set;
    }
    public Vector Home
    {
        get; private set;
    }
    public Vector Velocity => Phase == JellySeekerPhase.Moving
        ? new(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy)) : Vector.NULL_VECTOR;
    public NativeSpriteAnimation Animation { get; private set; } = new();
    public byte Remaining
    {
        get; private set;
    }
    private short vx, vy;
    private bool previousDecisionWasMove;

    public void Initialize(Vector origin, int animationTable, Func<int, bool, int> read)
    {
        Origin = Home = origin;
        vx = vy = 0;
        Remaining = 0;
        Phase = JellySeekerPhase.Choosing;
        previousDecisionWasMove = false;
        Animation = new();
        Animation.Set(animationTable, 0, read);
    }

    /// <returns>74 on a native discharge animation marker, otherwise null.
    /// Marker 80 is intentionally not consumed: it is an end/loop flag lasting one update.</returns>
    public byte? Step(Vector target, Func<ushort> nextRandom, int animationTable, Func<int, bool, int> read)
    {
        void Set(int selector) => Animation.Set(animationTable, selector, read);
        void Advance() => Animation.Advance(animationTable & 0xFF0000, read);
        switch (Phase)
        {
            case JellySeekerPhase.Choosing:
                bool near = NativeDistance(Origin.X, target.X) < 32;
                if (OutsideHome() || (nextRandom() & 15) >= (near ? 6 : 12))
                {
                    Phase = JellySeekerPhase.Preparing;
                    previousDecisionWasMove = false;
                    Set(4);
                    break;
                }
                int aim = NativeAim32.Select((ushort) Origin.X.Floor(), (ushort) Origin.Y.Floor(),
                    (ushort) target.X.Floor(), (ushort) target.Y.Floor(), i => (byte) read(0x06B04F + i, true));
                // $2A:C723 preserves bit 15 while shifting: arithmetic right shift, including negative odd words.
                vx = (short) ((short) read(0x06F324 + aim * 4, false) >> (near ? 3 : 1));
                vy = (short) ((short) read(0x06F326 + aim * 4, false) >> (near ? 3 : 1));
                Remaining = 20;
                Phase = JellySeekerPhase.Moving;
                if (previousDecisionWasMove)
                    Advance();
                else
                    Set(3); // $2A:C66A selects the body swim script on entry.
                previousDecisionWasMove = true;
                break;
            case JellySeekerPhase.Moving:
                Advance();
                if (OutsideHome())
                {
                    Phase = JellySeekerPhase.Choosing;
                    break;
                }
                Origin += Velocity;
                if (--Remaining == 0)
                    Phase = JellySeekerPhase.Choosing;
                break;
            case JellySeekerPhase.Preparing:
                Advance();
                if ((Animation.Flags & 0x80) != 0)
                {
                    Phase = JellySeekerPhase.Discharging;
                    Remaining = 180;
                    Set(2);
                }
                break;
            case JellySeekerPhase.Discharging:
                Advance();
                byte? command = Animation.Flags != 0 ? (byte) 0x74 : null;
                // $2A:C6EF restores the body hitbox but leaves the final discharge frame in place.
                if (--Remaining == 0)
                    Phase = JellySeekerPhase.Choosing;
                return command;
        }
        return null;
    }

    private bool OutsideHome()
    {
        return NativeDistance(Origin.X, Home.X) >= 128 || NativeDistance(Origin.Y, Home.Y) >= 100;
    }

    private static ushort NativeDistance(FixedSingle a, FixedSingle b)
    {
        short delta = unchecked((short) (a.Floor() - b.Floor()));
        return unchecked((ushort) (delta < 0 ? -delta : delta));
    }
}
