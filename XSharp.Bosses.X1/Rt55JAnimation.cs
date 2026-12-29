namespace XSharp.Bosses.X1;

// Group $16, USA 1.0. The second throw starts inside the windup. The
// link selectors do the same on their first circuit of the chain loop.
[XSharp.Serialization.Serializable]
internal sealed class Rt55JAnimation
{
    internal enum Pose { Idle, Cast, Jump, Fall, Land, Claw, Link, Ball, Throw }
    private readonly record struct Cell(byte Duration, byte Image, byte Marker = 0);
    private readonly record struct Run(ushort Cursor, byte Restart, Cell[] Cells);

    private static readonly Run[] scripts =
    [
        new(0xADAE, 0, [new(6, 0), new(6, 1), new(6, 2), new(6, 3, 128)]),
        new(0xADBC, 10, [new(32, 0, 1), new(7, 4, 2), new(11, 5, 3), new(3, 4, 4), new(2, 6, 5),
            new(1, 6), new(3, 7), new(3, 8), new(3, 7), new(20, 8), new(20, 8, 128)]),
        new(0xADDF, 4, [new(16, 0), new(5, 9), new(5, 10), new(5, 11), new(3, 12, 128)]),
        new(0xADF0, 0, [new(16, 13, 128)]),
        new(0xADF5, 7, [new(1, 0), new(2, 0), new(3, 9), new(3, 10), new(4, 11), new(4, 10), new(3, 9), new(32, 0, 128)]),
        new(0xAE0F, 0, [new(3, 14), new(3, 15), new(3, 16), new(3, 17, 128)]),
        new(0xAE1D, 0, [new(3, 21), new(3, 20), new(3, 19), new(2, 18, 128)]),
        new(0xAE2B, 0, [new(2, 16, 128)])
    ];

    private int run, cell;
    internal byte Remaining { get; private set; }
    internal ushort Cursor => (ushort)(scripts[run].Cursor + cell * 3);
    internal byte Image => scripts[run].Cells[cell].Image;
    internal byte Marker => scripts[run].Cells[cell].Marker;

    internal void Set(Pose pose, int offset = 0)
    {
        run = (int)(pose == Pose.Throw ? Pose.Cast : pose);
        cell = pose == Pose.Throw ? 1 : offset;
        Remaining = scripts[run].Cells[cell].Duration;
    }

    internal void Tick()
    {
        if (--Remaining != 0)
            return;
        var script = scripts[run];
        cell = Marker >= 128 ? script.Restart : cell + 1;
        Remaining = script.Cells[cell].Duration;
    }
}
