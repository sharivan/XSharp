// Generated from X2 USA; animation table $2F:A7FA, sprite 05.
namespace XSharp.Engine.Entities.Enemies;

internal static class ScriverAnimationData
{
    private static readonly Dictionary<byte, X2AnimationScript> Scripts = new()
    {
        [0] = new(0xA812,
        [
            new(8, 0x80, 0),
        ], 0),
        [1] = new(0xA817,
        [
            new(40, 0x00, 0),
            new(4, 0x00, 3),
            new(17, 0x00, 1),
            new(4, 0x00, 3),
            new(4, 0x00, 2),
            new(4, 0x00, 1),
            new(14, 0x00, 2),
            new(1, 0x80, 2),
        ], 7),
        [2] = new(0xA831,
        [
            new(20, 0x00, 0),
            new(4, 0x00, 4),
            new(2, 0x00, 5),
            new(2, 0x00, 6),
            new(2, 0x00, 13),
            new(1, 0x00, 14),
            new(1, 0x80, 6),
        ], 6),
        [3] = new(0xA848,
        [
            new(2, 0x00, 5),
            new(2, 0x00, 6),
            new(2, 0x00, 13),
            new(2, 0x80, 14),
        ], 0),
        [4] = new(0xA856,
        [
            new(3, 0x00, 14),
            new(4, 0x00, 5),
            new(5, 0x00, 6),
            new(16, 0x00, 13),
            new(7, 0x00, 18),
            new(32, 0x00, 0),
            new(1, 0x80, 0),
        ], 6),
        [5] = new(0xA86D,
        [
            new(11, 0x00, 0),
            new(5, 0x00, 7),
            new(5, 0x00, 8),
            new(1, 0x40, 8),
            new(6, 0x00, 9),
            new(6, 0x80, 9),
        ], 5),
        [6] = new(0xA881,
        [
            new(5, 0x00, 7),
            new(11, 0x00, 0),
            new(11, 0x80, 0),
        ], 2),
        [7] = new(0xA88C, [new(8, 0x80, 10)], 0),
        [8] = new(0xA891, [new(8, 0x80, 11)], 0),
        [9] = new(0xA896, [new(8, 0x80, 12)], 0),
    };
    internal static X2AnimationScript Get(byte id)
    {
        return Scripts[id];
    }
}
