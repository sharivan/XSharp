namespace XSharp.Gameplay.X2;

/// <summary>The tentative weather selection in X2 USA $07:FF03..FF44, using DBR $06.</summary>
public static class X2WeatherSelection
{
    private static readonly ushort[] Thresholds = [0, 0x240, 0x520, 0x7C0, 0xB20, 0xF00, 0x1040, 0x1380, 0x2000];
    private static readonly byte[] Weights = [0, 4, 8, 0, 24, 8, 20, 0, 0];
    private static readonly byte[] Choices =
    [
        0, 0, 0, 0, 2, 2, 2, 2, 8, 8, 8, 8, 2, 0, 2, 2,
        0, 8, 8, 8, 2, 2, 8, 8, 0, 2, 8, 8
    ];

    /// <summary>
    /// Produces a candidate, not the applied weather. The native queue/timers consume it separately.
    /// Returns false beyond the table's sentinel; that native path leaves scratch output unspecified.
    /// </summary>
    public static bool TrySelect(int integerX, int integerY, Func<ushort> drawRandom, out byte candidate, out byte region)
    {
        ArgumentNullException.ThrowIfNull(drawRandom);
        candidate = 0;
        region = byte.MaxValue;
        if (unchecked((short) (integerY - 0x400)) >= 0)
            return true; // Indoor/below-stage path does not draw or define a new region register.

        byte weight = Weights[0];
        for (int index = 0; index < Thresholds.Length; index++)
        {
            if (unchecked((short) (Thresholds[index] - integerX)) >= 0)
            {
                region = (byte) (index * 3);
                candidate = Choices[weight + (drawRandom() & 3)];
                return true;
            }
            // LDY occurs only after crossing a threshold: use the preceding band's weight.
            weight = Weights[index];
        }
        return false;
    }
}
