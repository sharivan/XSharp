using XSharp.Gameplay.X1;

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
    internal static ReadOnlySpan<byte> BodyWeights => X1ItemDrops.GetWeights(1);
    internal static ReadOnlySpan<byte> ProjectileWeights => X1ItemDrops.GetWeights(255);
    internal static ReadOnlySpan<byte> CrusherWeights => X1ItemDrops.GetWeights(3);
    internal static ReadOnlySpan<byte> FlamerWeights => X1ItemDrops.GetWeights(0);
    internal static AmenhopperDropKind Select(byte argument, byte random)
        => (AmenhopperDropKind) X1ItemDrops.Select(argument, random);
}
