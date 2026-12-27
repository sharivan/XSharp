namespace XSharp.Gameplay.X2;

/// <summary>
/// Sizes from a single X2 layout stream. Runs exclude the $FF terminator.
/// IncrementingCells counts cells in runs whose control byte has bit seven clear.
/// </summary>
public readonly record struct X2LayoutLayerCounts(int Width, int Height, int Scenes, int Runs, int IncrementingCells);

/// <summary>
/// Intrinsic slow-LoROM master clocks from X2 USA $00:B83A through $B8CC.
/// Includes both layers, the shared clear and all scene definitions, even
/// unplaced ones. The caller supplies refresh and interrupt work separately.
/// </summary>
public static class X2OpeningLayoutWork
{
    private const int Wrapper = 2098; // $B83A..B8CC, including the $B9D5 RTS.
    private const int Clear = 22 + 24 + 24 + 512 * (48 + 48 + 14 + 14 + 22) - 6 + 22 + 42; // $B9BE

    public static int Estimate(X2LayoutLayerCounts foreground, X2LayoutLayerCounts background, int stage = 0)
    {
        if ((uint) stage >= 13)
            throw new ArgumentOutOfRangeException(nameof(stage));
        // $B857 and $B85C use X8 with three-byte directory entries. Only
        // $88F7 and $88F9 can cross a page over the thirteen stage selectors.
        int index = 3 * stage;
        int extra = (0xF7 + index > 255 ? 6 : 0) + (0xF9 + index > 255 ? 6 : 0);
        return Wrapper + extra + Clear + Layer(foreground) + Layer(background);
    }

    private static int Layer(X2LayoutLayerCounts layer)
    {
        if (layer.Width is < 1 or > 32 || layer.Height is < 1 or > 32 || layer.Scenes is < 1 or > 255)
            throw new ArgumentOutOfRangeException(nameof(layer));
        int cells = layer.Width * layer.Height;
        if (layer.Runs < 1 || layer.Runs > cells || cells > layer.Runs * 127 ||
            layer.IncrementingCells < 0 || layer.IncrementingCells > cells)
            throw new ArgumentOutOfRangeException(nameof(layer));

        // $B978..B9BD. Each real run restarts the header loop. Skipping INC A
        // costs a taken BMI, so incrementing cells cost 14 - 6 more clocks.
        int unpack = 506 + 86 + 236 * layer.Runs + 160 * cells + 8 * layer.IncrementingCells;
        // $B8F0..B911. The grid uses a fixed stride of 32 in WRAM.
        int grid = 276 * layer.Height + 176 * cells - 6;
        // $B929..B975. Each 8 by 8 scene visits four word pairs per block.
        const int row = 56 + 8 * 838 - 6 + 142;
        const int scene = 86 + 8 * row - 6 + 150;
        int expand = scene * layer.Scenes - 6;
        return 806 + unpack + grid + expand;
    }
}
