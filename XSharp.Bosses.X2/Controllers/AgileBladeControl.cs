namespace XSharp.Bosses.X2;

/// <summary>Agile's independent blade, actor $18 in the projectile pass.
/// Animation and both contact checks advance on visits without a draw.</summary>
[XSharp.Serialization.Serializable]
public sealed class AgileBladeControl
{
    public readonly record struct Output(bool Scan = false, bool Submit = false, bool Retire = false);
    public readonly record struct Contact(int OffsetX, int OffsetY, int RadiusX, int RadiusY);

    // $06:E0CC. Facing right mirrors the offset before contact.
    private static readonly Contact[] Shapes =
    [
        new(12, 54, 5, 6), new(9, 48, 8, 10), new(7, 45, 8, 14), new(8, 40, 8, 18),
        new(8, 35, 8, 21), new(8, 31, 8, 25), new(8, 28, 8, 30), new(8, 23, 8, 33),
        new(8, 19, 8, 36), new(8, 16, 8, 41), new(8, 11, 8, 44), new(8, 8, 8, 49),
        new(8, 3, 8, 53), new(8, 0, 8, 56)
    ];

    public int X { get; private set; }
    public int Y { get; private set; }
    public int Horizontal { get; private set; }
    public bool FacingRight { get; private set; }
    public bool Low { get; private set; }
    public bool Initialized { get; private set; }
    public bool Moving { get; private set; }
    public int? Receiver { get; private set; }
    public X2HunterAnimation.Cursor Cursor { get; private set; }

    public Contact Shape
    {
        get
        {
            if (Receiver is not int index) return default;
            var value = Shapes[index];
            return FacingRight ? value with { OffsetX = -value.OffsetX } : value;
        }
    }

    public void Launch(int x, int y, bool right, bool low)
    {
        X = x;
        Y = y;
        FacingRight = right;
        Low = low;
    }

    public Output Advance(X2HunterAnimation bank, int frame, bool wasVisible)
    {
        if (!Initialized)
        {
            Initialized = true;
            X += FacingRight ? 42 : -42;
            Y -= Low ? 55 : 94;
            Horizontal = FacingRight ? 1024 : -1024;
            Cursor = bank.Select(Low ? 1 : 0);
            return new(Submit: true);
        }
        if (!wasVisible) return new(Retire: true);
        if (Moving) X += Horizontal >> 8;
        else
        {
            Moving = Cursor.Marker;
            Cursor = bank.Advance(Cursor);
        }
        Receiver = Cursor.Flags & 15;
        return new(Scan: true, Submit: (frame & 1) != 0);
    }
}
