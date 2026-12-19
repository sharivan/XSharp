namespace XSharp.Enemies.X2;

// X2 assembly 1C ($2F:B1D1). All selectors used here hold the final pose
// except the two retreat loops. The controller reads flags before advancing.
[XSharp.Serialization.Serializable]
internal sealed class CroakerHopperPose
{
    private readonly record struct Cel(int Frame, int Duration, bool Marker = false);
    private static readonly Cel[][] Poses =
    [
        [new(20, 16), new(4, 16), new(4, 1)], // resting body
        [new(0, 2)],                          // mounted companion
        [new(0, 3), new(1, 3), new(2, 37)],  // companion in flight
        [new(1, 3), new(0, 35), new(0, 2)],  // rejoining
        [new(3, 3), new(5, 3), new(7, 3, true), new(8, 3), new(9, 3), new(10, 3), new(11, 3),
            new(10, 3), new(12, 3), new(10, 3), new(11, 3), new(10, 3), new(12, 3), new(10, 3)],
        [new(10, 3), new(8, 3), new(7, 3), new(5, 2), new(3, 3), new(6, 37), new(3, 2)],
        [new(3, 3), new(5, 3), new(13, 3, true), new(14, 19)],
        [new(13, 2), new(5, 2), new(3, 2), new(5, 2), new(3, 3), new(3, 2)],
        Volley(3, 5, 6, 15, 16, 17, 18),
        [new(19, 16)],
        Volley(20, 21, 22, 23, 24, 25, 26),
        Retreat(3, 5, 6, 15, 16, 17),
        Retreat(20, 21, 22, 23, 24, 25)
    ];

    private static Cel[] Volley(int idle, int crouch, int ready, int lift, int open, int aim, int release) =>
    [
        new(idle, 37), new(crouch, 2), new(ready, 4), new(lift, 4), new(open, 4), new(aim, 32),
        new(release, 1, true), new(release, 3), new(aim, 32), new(open, 4), new(lift, 4),
        new(crouch, 4), new(idle, 2), new(crouch, 2)
    ];

    private static Cel[] Retreat(int idle, int crouch, int ready, int lift, int open, int aim) =>
        [new(idle, 37), new(crouch, 8), new(ready, 16), new(lift, 16), new(open, 16), new(aim, 16), new(open, 16)];

    private int selector, index, remaining;
    internal int Frame => Poses[selector][index].Frame;
    internal bool Marker => Poses[selector][index].Marker;
    internal bool End => index == Poses[selector].Length - 1;

    internal void Set(int value)
    {
        selector = value;
        index = 0;
        remaining = Poses[selector][0].Duration;
    }

    internal void Advance()
    {
        if (--remaining != 0)
            return;
        if (!End)
            index++;
        else if (selector is 11 or 12)
            index -= 2;
        remaining = Poses[selector][index].Duration;
    }
}
