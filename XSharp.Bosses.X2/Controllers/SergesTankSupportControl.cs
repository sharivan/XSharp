using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

public enum SergesTankSupportState { Approach, Ready, UpperArc, LowerArc, Hold, Falling, Retired }

/// <summary>Family zero $17, not type 3 $62. Each platform has its own
/// signed speed, fractional location, acceleration and integer reversal gate.</summary>
[XSharp.Serialization.Serializable]
public sealed class SergesTankSupportControl
{
    public int Index { get; }
    public SergesTankSupportState State { get; private set; }
    public int X256 { get; private set; }
    public int Y256 { get; private set; }
    public int SpeedY { get; private set; }
    public Vector Position => new(FixedSingle.FromSubpixels(X256), FixedSingle.FromSubpixels(Y256));
    public int Age { get; private set; }
    public int Target => 2720 + Index * 32;
    private int Speed => Index < 2 ? 364 : 516;
    private int Gravity => Index < 2 ? 4 : 8;

    public SergesTankSupportControl(int index, Vector fractions = default)
    {
        if ((uint)index >= 4) throw new ArgumentOutOfRangeException(nameof(index));
        Index = index;
        X256 = (Target + 128) * 256 + ((fractions.X.RawValue >> 8) & 255);
        Y256 = 384 * 256 + ((fractions.Y.RawValue >> 8) & 255);
    }

    public void Advance(int hullX, int signal, bool pilotPresent)
    {
        if (State == SergesTankSupportState.Retired) return;
        Age++;
        switch (State)
        {
            case SergesTankSupportState.Approach:
                X256 -= 256;
                if (X256 >> 8 == Target) State = SergesTankSupportState.Ready;
                return;
            case SergesTankSupportState.Falling:
                Y256 += SpeedY += 64;
                if (Y256 >> 8 >= 438) State = SergesTankSupportState.Retired;
                return;
            case SergesTankSupportState.Ready:
                if (signal == 2) BeginArc((Index & 1) != 0);
                break;
            default:
                if (!pilotPresent) State = SergesTankSupportState.Hold;
                if (State is SergesTankSupportState.UpperArc or SergesTankSupportState.LowerArc)
                {
                    bool upper = State == SergesTankSupportState.UpperArc;
                    SpeedY += upper ? Gravity : -Gravity;
                    Y256 += SpeedY;
                    if (upper == (Y256 >> 8 > 384)) BeginArc(!upper);
                }
                break;
        }
        if (hullX - 56 < Target)
        {
            State = SergesTankSupportState.Falling;
            SpeedY = 0;
        }
    }

    private void BeginArc(bool upper)
    {
        State = upper ? SergesTankSupportState.UpperArc : SergesTankSupportState.LowerArc;
        SpeedY = upper ? -Speed : Speed;
        Y256 = 384 * 256 + (Y256 & 255);
    }
}
