namespace XSharp.Enemies.X2;

internal enum CannonDriverDropKind : byte
{
    None = 0, SmallHealth = 1, BigHealth = 2
}

/// <summary>$03:9035 calls $08:DFF5 with A=4; row four is $06:B0B6.</summary>
internal static class CannonDriverDrop
{
    internal static int RecoveryAmount(CannonDriverDropKind kind)
    {
        return kind switch
        {
            CannonDriverDropKind.None => 0,
            CannonDriverDropKind.SmallHealth => 2,
            CannonDriverDropKind.BigHealth => 8,
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
    }

    internal static CannonDriverDropKind Select(byte random)
    {
        var data = CannonDriver.Data.Art.OriginalAnimation;
        for (int index = 0; index < 8; index++)
        {
            int weight = data.Read(0x06B0B6 + index, true);
            if (random < weight)
                return (CannonDriverDropKind) index;
            random = (byte) (random - weight);
        }
        throw new InvalidDataException("Native Cannon Driver drop weights do not cover the random byte.");
    }
}
