using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

/// <summary>Shared 8.8 movement. A snap replaces the pixel word and keeps the fraction.</summary>
[XSharp.Serialization.Serializable]
internal abstract class DRexMotion
{
    internal int X { get; private set; }
    internal int Y { get; private set; }
    internal int Horizontal { get; private protected set; }
    internal int Upward { get; private protected set; }
    internal int Ticks { get; private protected set; }
    internal int PixelsX => X >> 8;
    internal int PixelsY => Y >> 8;
    internal Vector Position => new(FixedSingle.FromSubpixels(X), FixedSingle.FromSubpixels(Y));
    internal Vector Speed => new(FixedSingle.FromSubpixels(Horizontal), FixedSingle.FromSubpixels(-Upward));

    protected void Set(Vector position) => (X, Y) = (position.X.RawValue >> 8, position.Y.RawValue >> 8);
    protected void MoveX() => X += Horizontal;
    protected void MoveY() => Y -= Upward;
    protected void SnapX(int pixel) => X = pixel * 256 + (X & 255);
    protected void SnapY(int pixel) => Y = pixel * 256 + (Y & 255);

    // $82:8174 updates speed and position before the two D-Rex
    // controllers limit the stored downward speed to six pixels.
    protected void Fall()
    {
        Upward -= 64;
        MoveY();
        if (Upward < -1536) Upward = -1536;
    }

    protected bool Rebound()
    {
        Upward = (ushort)-Upward >> 1;
        return Upward < 256;
    }
}

/// <summary>Group $A0. The action reads the current marker before advancing the script.</summary>
[XSharp.Serialization.Serializable]
internal struct DRexAnimation
{
    internal int Sequence { get; private set; }
    internal int Cell { get; private set; }
    internal int Remaining { get; private set; }
    private bool cleared;
    internal void ClearMarker() => cleared = true;
    internal readonly bool Last => !cleared && Remaining != 0 && Cell + 1 == Durations.Length;

    private readonly ReadOnlySpan<byte> Durations => Sequence switch
    {
        0 => [255, 5, 3, 6],
        1 => [8, 2, 2, 5, 3, 8, 3],
        2 or 3 => [1, 1, 1, 1],
        4 => [3, 3],
        5 => [4, 4],
        6 or 7 => [1, 1, 1, 2],
        8 => [8],
        9 or 10 => [6],
        _ => throw new InvalidOperationException()
    };

    internal readonly int Image => Remaining == 0 ? 0 : Sequence switch
    {
        0 => Cell == 3 ? 1 : Cell,
        1 => Cell is 0 or >= 5 ? 0 : 2 + Cell,
        2 => 7 + Cell,
        3 => 11 + Cell,
        4 => 15 + Cell,
        5 => 17 + Cell,
        6 or 7 => Cell < 3 ? 19 + Cell : Sequence == 6 ? 23 : 22,
        8 => 0,
        9 => 1,
        10 => 24,
        _ => throw new InvalidOperationException()
    };

    internal void Start(int sequence)
    {
        cleared = false;
        Sequence = sequence;
        Cell = 0;
        Remaining = Durations[0];
    }

    internal void Advance()
    {
        if (Remaining == 0 || --Remaining != 0) return;
        if (++Cell == Durations.Length)
            Cell = Sequence == 1 ? Cell - 1 : 0;
        Remaining = Durations[Cell];
    }
}
