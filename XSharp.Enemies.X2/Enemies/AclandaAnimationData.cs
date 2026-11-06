// Data transcribed from X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C.
// Sprite 0x98, animation table $2F:E5F6; no ROM is needed at runtime.
namespace XSharp.Engine.Entities.Enemies;

internal static class AclandaAnimationData
{
    private static readonly Dictionary<byte, X2AnimationScript> Scripts = new()
    {
        [0] = new(0xE626,
        [
            new(1, 0x80, 0),
        ], 0),
        [1] = new(0xE62B,
        [
            new(3, 0x00, 0),
            new(3, 0x00, 1),
            new(3, 0x00, 2),
            new(3, 0x00, 3),
            new(7, 0x00, 2),
            new(3, 0x00, 4),
            new(2, 0x00, 5),
            new(1, 0x00, 6),
            new(2, 0x00, 5),
            new(3, 0x00, 4),
            new(6, 0x00, 2),
            new(3, 0x00, 4),
            new(2, 0x00, 5),
            new(1, 0x00, 6),
            new(2, 0x00, 5),
            new(3, 0x00, 4),
            new(6, 0x00, 2),
            new(3, 0x00, 1),
            new(3, 0x00, 0),
            new(3, 0x00, 7),
            new(5, 0x80, 0),
        ], 0),
        [5] = new(0xE681,
        [
            new(3, 0x00, 0),
            new(3, 0x00, 13),
            new(3, 0x80, 14),
        ], 0),
        [6] = new(0xE68C,
        [
            new(1, 0x80, 14),
        ], 0),
        [11] = new(0xE6B1,
        [
            new(1, 0x80, 23),
        ], 0),
        [12] = new(0xE6B6,
        [
            new(1, 0x80, 24),
        ], 0),
        [13] = new(0xE6BB,
        [
            new(1, 0x00, 23),
            new(5, 0x00, 27),
            new(5, 0x00, 28),
            new(4, 0x00, 29),
            new(4, 0x00, 30),
            new(3, 0x00, 31),
            new(3, 0x00, 32),
            new(2, 0x00, 33),
            new(2, 0x00, 34),
            new(3, 0x00, 35),
            new(4, 0x00, 36),
            new(4, 0x00, 37),
            new(5, 0x00, 38),
            new(6, 0x00, 28),
            new(6, 0x80, 27),
        ], 0),
        [14] = new(0xE6EA,
        [
            new(2, 0x00, 23),
            new(2, 0x00, 25),
            new(2, 0x00, 23),
            new(2, 0x80, 25),
        ], 0),
        [15] = new(0xE6F8,
        [
            new(2, 0x00, 24),
            new(2, 0x00, 26),
            new(2, 0x00, 24),
            new(2, 0x80, 26),
        ], 0),
    };

    internal static X2AnimationScript Get(byte id) => Scripts[id];
}
