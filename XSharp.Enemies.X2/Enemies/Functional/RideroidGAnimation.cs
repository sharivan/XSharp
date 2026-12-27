using XSharp.Engine.Entities.Enemies;

namespace XSharp.Enemies.X2;

/// <summary>Selected scripts from assembly $86, table $2F:D1E0. The entries address the
/// existing RideroidG sheet. Duration and action flags feed the shared X2 cursor.</summary>
[XSharp.Serialization.Serializable]
internal sealed class RideroidGAnimation : X2AnimationCursor
{
    private static readonly Dictionary<byte, X2AnimationScript> Scripts = new()
    {
        [0] = new(0xD224, [new(16, 0x80, 0)], 0),
        [1] = new(0xD229,
        [
            new(6, 0, 1), new(6, 0, 2), new(1, 0x1, 3), new(6, 0, 3),
            new(6, 0, 4), new(6, 0, 5), new(6, 0, 6), new(1, 0x2, 7),
            new(6, 0, 7), new(6, 0x80, 8)
        ], 0),
        [2] = new(0xD249,
        [
            new(3, 0x40, 9), new(3, 0x50, 10), new(6, 0x60, 11), new(3, 0, 10),
            new(3, 0, 9), new(48, 0x80, 0)
        ], 5),
        [3] = new(0xD25D, [new(16, 0x80, 12)], 0),
        [4] = new(0xD262,
        [
            new(3, 0, 13), new(3, 0, 0), new(4, 0, 14), new(4, 0, 15),
            new(32, 0x80, 0)
        ], 4),
        [5] = new(0xD273,
        [
            new(3, 0x40, 16), new(3, 0x50, 17), new(6, 0x60, 18), new(3, 0, 17),
            new(3, 0, 16), new(48, 0x80, 12)
        ], 5),
        [6] = new(0xD287, [new(8, 0, 0), new(8, 0, 19), new(48, 0x80, 20)], 2),
        [7] = new(0xD292, [new(16, 0, 20), new(4, 0, 19), new(48, 0x80, 0)], 2),
        [8] = new(0xD29D,
        [
            new(3, 0x40, 21), new(3, 0x50, 22), new(6, 0x60, 23), new(3, 0, 22),
            new(3, 0, 21), new(16, 0x80, 20)
        ], 5),
        [9] = new(0xD2B1,
        [
            new(8, 0, 26), new(8, 0, 25), new(12, 0, 24), new(1, 0x1, 0),
            new(48, 0x80, 0)
        ], 4),
        // The $1E fragments point to identical $86 assemblies, images 47..55.
        [20] = new(0xD351, [new(16, 0x80, 47)], 0),
        [21] = new(0xD356, [new(16, 0x80, 48)], 0),
        [22] = new(0xD35B, [new(16, 0x80, 49)], 0),
        [23] = new(0xD360, [new(16, 0x80, 50)], 0),
        [24] = new(0xD365, [new(16, 0x80, 51)], 0),
        [25] = new(0xD36A, [new(16, 0x80, 52)], 0),
        [26] = new(0xD36F, [new(16, 0x80, 53)], 0),
        [27] = new(0xD374, [new(16, 0x80, 54)], 0),
        [28] = new(0xD379, [new(16, 0x80, 55)], 0),
        [29] = new(0xD37E, [new(16, 0x80, 56)], 0),
        [30] = new(0xD383,
        [
            new(18, 0, 57), new(1, 0x40, 57), new(2, 0, 58), new(18, 0, 57),
            new(18, 0x80, 57)
        ], 4),
        [31] = new(0xD394, [new(16, 0x80, 59)], 0),
    };

    protected override X2AnimationScript Script(byte id) => Scripts[id];
}
