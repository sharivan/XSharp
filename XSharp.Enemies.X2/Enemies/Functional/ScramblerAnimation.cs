using XSharp.Engine.Entities.Enemies;

namespace XSharp.Enemies.X2;

/// <summary>$06:A35F selects group 06. $2F:A8AB selectors 0..4 drive the body and rotor.</summary>
[XSharp.Serialization.Serializable]
internal sealed class ScramblerAnimation : X2AnimationCursor
{
    private static readonly X2AnimationScript[] Scripts =
    [
        new(0xA8BF, [new(16, 0x80, 0)], 0),
        new(0xA8C4, [new(8, 0, 1), new(8, 0, 2), new(4, 0, 3), new(32, 0x80, 4)], 3),
        new(0xA8D2, [new(32, 0, 4), new(6, 0, 2), new(8, 0, 1), new(16, 0x80, 0)], 3),
        new(0xA8E0,
        [
            new(4, 0, 5), new(4, 0, 6), new(4, 0, 7), new(4, 0, 8), new(4, 0, 9),
            new(4, 0, 10), new(4, 0, 11), new(4, 0, 10), new(4, 0, 9), new(4, 0, 8),
            new(4, 0, 7), new(3, 0, 6), new(1, 0x80, 6)
        ], 0),
        new(0xA909, [new(1, 0, 16), new(1, 0, 15), new(1, 0, 14), new(1, 0, 13), new(1, 0x80, 12)], 0)
    ];

    protected override X2AnimationScript Script(byte id) => Scripts[id];
}
