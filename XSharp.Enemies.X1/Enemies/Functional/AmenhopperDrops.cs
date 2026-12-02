namespace XSharp.Enemies.X1;

internal enum AmenhopperDropKind : byte
{
    None, SmallHealth, BigHealth, SmallAmmo, BigAmmo, Life
}

/// <summary>
/// Reviewed $84:A37F callers: Amenhopper body1/projectileFF, Crusher3 and Flamer0.
/// M8 shifts/indexing make FF read86:BC97, outside the ordinary drop rows.
/// Preserve these native bytes and subtraction bands; do not normalize them.
/// </summary>
internal static class AmenhopperDrops
{
    internal static ReadOnlySpan<byte> BodyWeights => [158, 32, 32, 16, 16, 2, 0, 0]; // $86:BBA7
    internal static ReadOnlySpan<byte> ProjectileWeights => [62, 6, 98, 31, 219, 5, 117, 31]; // $86:BC97
    internal static ReadOnlySpan<byte> CrusherWeights => [128, 64, 64, 0, 0, 0, 0, 0]; // $86:BBB7, argument3.
    internal static ReadOnlySpan<byte> FlamerWeights => [207, 16, 16, 8, 8, 1, 0, 0]; // $86:BB9F, argument0.

    internal static AmenhopperDropKind Select(byte argument, byte random)
    {
        ReadOnlySpan<byte> weights = argument switch
        {
            0 => FlamerWeights,
            1 => BodyWeights,
            3 => CrusherWeights,
            255 => ProjectileWeights,
            _ => throw new ArgumentOutOfRangeException(nameof(argument), "Unreviewed native drop argument.")
        };
        int remaining = random;
        for (int choice = 0; choice < weights.Length; choice++)
        {
            if (remaining < weights[choice])
                return (AmenhopperDropKind) choice;
            remaining -= weights[choice];
        }
        throw new InvalidDataException("Native drop subtraction did not reach a dispatch.");
    }
}
