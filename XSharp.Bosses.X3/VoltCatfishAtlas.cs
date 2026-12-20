using XSharp.Engine;
using XSharp.Graphics;

namespace XSharp.Bosses.X3;

internal static class VoltCatfishAtlas
{
    internal const string Sheet = "X3.VoltCatfish";
    internal const string ShotPalette = Sheet + ".Shot";
    internal static string Charged(long tick) => (tick & 2) == 0 ? Sheet + ".Blue" : Sheet + ".Gold";

    // Resource $01FE populates OBJ rows 4..7, starting at $8C:F1E8.
    // The atlas colors are indices into row 4. Select the other three at draw time.
    internal static void Precache(BaseEngine engine)
    {
        X3DynamicBossAtlas.Precache(engine, Sheet, "VoltCatfish", VoltCatfishControl.EventId,
            0xCD, 0x1FE, 0xAE, 43, 52);
        engine.PrecachePalette(ShotPalette, Decode([
            0x3190, 0x739C, 0x7310, 0x7208, 0x7184, 0x7100, 0x7080, 0x6110,
            0x508C, 0x4008, 0x4008, 0x5294, 0x318C, 0x6AB8, 0x65D4, 0x1084 ]));
        engine.PrecachePalette(Charged(0), Decode([
            0x35AF, 0x7378, 0x72F4, 0x724E, 0x6969, 0x71CB, 0x7270, 0x7378,
            0x72F4, 0x7270, 0x71EB, 0x7167, 0x739C, 0x72F4, 0x71CB, 0x70C3 ]));
        engine.PrecachePalette(Charged(2), Decode([
            0x35AF, 0x4F5A, 0x46B7, 0x4214, 0x3CEC, 0x414E, 0x5D94, 0x66FA,
            0x66D2, 0x5E4E, 0x55C9, 0x4D25, 0x739C, 0x66D2, 0x55C9, 0x40A3 ]));
    }

    private static Color[] Decode(ReadOnlySpan<ushort> words)
    {
        var colors = new Color[16];
        for (int i = 1; i < colors.Length; i++)
        {
            int word = words[i];
            colors[i] = new Color((word & 31) << 3, ((word >> 5) & 31) << 3, ((word >> 10) & 31) << 3);
        }
        return colors;
    }
}
