// Data transcribed from X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C.
// Sprite 0x98, animation table $2F:E5F6; no ROM is needed at runtime.
namespace XSharp.Engine.Entities.Enemies;

internal readonly record struct AclandaAnimationEntry(byte Duration, byte Flags, byte Frame);
internal sealed record AclandaAnimationScript(ushort Address, AclandaAnimationEntry[] Entries, int LoopEntry);

internal static class AclandaAnimationData
{
    private static readonly Dictionary<byte, AclandaAnimationScript> Scripts = new()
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
    };

    internal static AclandaAnimationScript Get(byte id) => Scripts[id];
}
