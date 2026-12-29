using System;
using System.IO;

namespace XSharp.Gameplay.X1;

public enum X1ItemDropKind : byte
{
    None, SmallHealth, BigHealth, SmallAmmo, BigAmmo, Life
}

/// <summary>Reviewed byte-indexed X1 drop rows used by $84:A37F.</summary>
public static class X1ItemDrops
{
    public static ReadOnlySpan<byte> GetWeights(byte argument) => argument switch
    {
        0 => [207, 16, 16, 8, 8, 1, 0, 0], // $86:BB9F
        1 => [158, 32, 32, 16, 16, 2, 0, 0], // $86:BBA7
        3 => [128, 64, 64, 0, 0, 0, 0, 0], // $86:BBB7
        5 => [0, 60, 60, 60, 60, 16, 0, 0], // $86:BBC7
        // M8 wraps argument FF's index; do not normalize this overflow row.
        255 => [62, 6, 98, 31, 219, 5, 117, 31], // $86:BC97
        _ => throw new ArgumentOutOfRangeException(nameof(argument), "Unreviewed native X1 drop argument.")
    };

    public static X1ItemDropKind Select(byte argument, byte random)
    {
        var weights = GetWeights(argument);
        int remaining = random;
        for (int choice = 0; choice < weights.Length; choice++)
        {
            if (remaining < weights[choice])
                return (X1ItemDropKind) choice;
            remaining -= weights[choice];
        }
        throw new InvalidDataException("Native drop subtraction did not reach a dispatch.");
    }
}
