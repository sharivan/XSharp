using XSharp.Engine.Entities.Enemies;

namespace XSharp.Enemies.X2;

// X2 native-animation-graph, group $3D at $2F:C4D9. Action-specific
// scripts publish their positive and end markers on entry to the pose.
[XSharp.Serialization.Serializable]
internal sealed class RaiderAnimation : X2AnimationCursor
{
    private static readonly Dictionary<byte, X2AnimationScript> Scripts = new()
    {
        [0] = new(0xC50B, [new(16, 128, 0)], 0),
        [1] = new(0xC510, [new(16, 0, 0), new(7, 0, 1), new(1, 128, 1)], 0),
        [2] = new(0xC51B, [new(16, 128, 2)], 0),
        [3] = new(0xC520, [new(16, 128, 3)], 0),
        [4] = new(0xC525,
        [
            new(5, 0, 0), new(7, 0, 1), new(16, 0, 0), new(1, 128, 0),
        ], 0),
        [5] = new(0xC533,
        [
            new(3, 0, 3), new(4, 0, 4), new(1, 1, 5), new(7, 0, 5), new(5, 0, 4),
            new(4, 0, 3), new(1, 128, 3),
        ], 0),
        [7] = new(0xC54A,
        [
            new(15, 0, 0), new(7, 0, 6), new(3, 0, 7), new(3, 0, 8), new(2, 0, 9),
            new(3, 0, 10), new(1, 1, 11), new(7, 0, 11), new(4, 0, 10), new(4, 0, 9),
            new(4, 0, 8), new(5, 128, 7),
        ], 0),
        [8] = new(0xC570,
        [
            new(15, 0, 0), new(7, 0, 6), new(3, 0, 7), new(3, 0, 12), new(2, 0, 13),
            new(3, 0, 14), new(1, 1, 15), new(7, 0, 15), new(4, 0, 14), new(4, 0, 13),
            new(4, 0, 12), new(5, 128, 7),
        ], 0),
        [9] = new(0xC596,
        [
            new(16, 0, 0), new(4, 0, 16), new(7, 0, 17), new(5, 0, 18), new(4, 0, 19),
            new(3, 0, 20), new(3, 0, 21), new(4, 0, 22), new(1, 1, 23), new(4, 0, 23),
            new(4, 0, 22), new(16, 0, 21), new(4, 0, 20), new(3, 0, 19), new(4, 0, 18),
            new(4, 0, 17), new(6, 0, 16), new(16, 0, 0), new(16, 128, 0),
        ], 0),
        [11] = new(0xC5D1,
        [
            new(5, 0, 24), new(3, 0, 25), new(3, 0, 26), new(1, 128, 26),
        ], 0),
        [12] = new(0xC5DF, [new(3, 0, 25), new(3, 128, 26)], 0),
        [13] = new(0xC5E7,
        [
            new(2, 0, 27), new(3, 0, 28), new(2, 0, 29), new(3, 0, 30), new(2, 0, 31),
            new(1, 128, 31),
        ], 0),
        [14] = new(0xC5FB, [new(1, 128, 32)], 0),
        [15] = new(0xC600, [new(1, 128, 33)], 0),
        [16] = new(0xC605, [new(1, 128, 34)], 0),
        [17] = new(0xC60A, [new(2, 0, 35), new(3, 0, 36), new(3, 128, 36)], 0),
    };

    protected override X2AnimationScript Script(byte id) => Scripts[id];
}
