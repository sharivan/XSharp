namespace XSharp.Engine;

internal static class SnesRandom
{
    // X2 $08:CB42 and X3 $04:BE35 update the same two-byte seed.
    // The caller owns the schedule and any observable draws.
    public static ushort NextSeed(ushort seed)
    {
        byte high = unchecked((byte)((seed * 3) >> 8));
        return (ushort)((high << 8) | ((seed + high) & 255));
    }
}
