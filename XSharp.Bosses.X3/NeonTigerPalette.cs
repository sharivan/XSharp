using XSharp.Engine;
using XSharp.Graphics;

namespace XSharp.Bosses.X3;

public static class NeonTigerPalette
{
    // Slot 5 at $8C:EC28 and the three non-default slot 6 rows selected by $06:EC91.
    private static readonly ushort[][] Rows =
    [
        [0x35D0, 0x739C, 0x669C, 0x5A37, 0x59D4, 0x5110, 0x5BBE, 0x32DC,
         0x0E5C, 0x15DB, 0x0558, 0x4CAC, 0x36EB, 0x36EB, 0x36EB, 0x14A5],
        [0x35D0, 0x51B9, 0x410B, 0x42DE, 0x29FC, 0x1D16, 0x0CAD, 0x55FF,
         0x34FA, 0x1850, 0x6ABC, 0x3245, 0x7BDE, 0x5B8F, 0x7A26, 0x14A5],
        [0x35D0, 0x4E16, 0x2551, 0x575E, 0x2EDD, 0x19D9, 0x0CF3, 0x4A9E,
         0x219B, 0x10D5, 0x6F1A, 0x2210, 0x7BDE, 0x3F34, 0x4E31, 0x0CAD],
        [0x35D0, 0x331D, 0x1E7B, 0x7BDE, 0x5BBE, 0x373C, 0x1A1A, 0x579E,
         0x2ADC, 0x0DFA, 0x6FDE, 0x229C, 0x7BDE, 0x4B9E, 0x229C, 0x04B8]
    ];

    private static readonly string[] Names =
        [NeonTiger.ShotPalette, NeonTiger.Sheet + ".Charge1", NeonTiger.Sheet + ".Charge2", NeonTiger.Sheet + ".Charge3"];

    public static ReadOnlySpan<ushort> Row(int index) => Rows[index];

    // $13:E3E8 reads bit 1 of the global clock only during the wind-up.
    // $13:E10D restores slot 4 at level 4. Cooling only changes the stored rows.
    public static string Body(NeonTigerControl body, long tick) =>
        body.Action == NeonTigerAction.Charge && body.Step == 2 && body.ChargeLevel is > 0 and < 4 && (tick & 2) != 0
            ? Names[body.ChargeLevel] : NeonTiger.Sheet;

    internal static void Precache(BaseEngine engine)
    {
        for (int index = 0; index < Rows.Length; index++)
        {
            var colors = new Color[16];
            for (int i = 1; i < colors.Length; i++)
            {
                int word = Rows[index][i];
                colors[i] = new Color((word & 31) << 3, ((word >> 5) & 31) << 3, ((word >> 10) & 31) << 3);
            }
            engine.PrecachePalette(Names[index], colors);
        }
    }
}
