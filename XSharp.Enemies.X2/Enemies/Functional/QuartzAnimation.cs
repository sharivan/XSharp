using XSharp.Engine.Entities.Enemies;

namespace XSharp.Enemies.X2;

// Group $63 at $2F:BC9E. The hit reaction switches back on entry to
// its end marker. No continuation pointer after that marker is consumed.
[XSharp.Serialization.Serializable]
internal sealed class QuartzAnimation : X2AnimationCursor
{
    private static readonly X2AnimationScript[] Scripts =
    [
        new(0xBCC6, [new(14, 0, 0), new(10, 0, 1), new(10, 0, 2), new(10, 128, 1)], 0),
        new(0xBCD4,
        [
            new(1, 0, 0), new(2, 0, 1), new(4, 0, 2), new(4, 0, 3), new(3, 0, 2), new(3, 0, 3),
            new(3, 0, 2), new(3, 0, 3), new(4, 0, 2), new(4, 0, 3), new(5, 128, 1)
        ], 0),
        new(0xBCFA, [new(4, 0, 0), new(4, 0, 4), new(4, 0, 5), new(4, 128, 6)], 0),
        Static(0xBD08, 15),
        new(0xBD0D, [new(3, 0, 8), new(4, 128, 9)], 0),
        Static(0xBD15, 8), Static(0xBD1A, 10), Static(0xBD1F, 11), Static(0xBD24, 12),
        Static(0xBD29, 13), Static(0xBD2E, 14), Static(0xBD33, 24), Static(0xBD38, 23),
        Static(0xBD3D, 22), Static(0xBD42, 21), Static(0xBD47, 16), Static(0xBD4C, 17),
        Static(0xBD51, 18), Static(0xBD56, 19), Static(0xBD5B, 20)
    ];

    private static X2AnimationScript Static(ushort address, byte frame) => new(address, [new(16, 128, frame)], 0);
    protected override X2AnimationScript Script(byte id) => Scripts[id];
}
