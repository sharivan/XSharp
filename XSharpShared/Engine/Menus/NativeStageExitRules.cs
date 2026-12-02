using System;

namespace XSharp.Engine.Menus;

/// <summary>USA pause-exit gates: X1 $80:C952, X2 $00:C622 and X3 $00:CEF4.
/// The variant byte is native stage context, not a checkpoint index.</summary>
public static class NativeStageExitRules
{
    private static readonly int[] X2WeaponSlots = [3, 6, 2, 8, 7, 1, 5, 4];
    private static readonly int[] X3WeaponSlots = [2, 7, 6, 1, 3, 4, 8, 5];
    public static int RequiredWeaponSlot(string game, int stage)
    {
        if (game is not ("X1" or "X2" or "X3"))
            throw new ArgumentException("Unknown native exit family.", nameof(game));
        if (stage is < 1 or > 8)
            return -1;
        return game switch
        {
            "X1" => stage,
            "X2" => X2WeaponSlots[stage - 1], // DB=$06:$9BA2, byte offsets / 2 + 1.
            "X3" => X3WeaponSlots[stage - 1], // DB=$06:$BCBA.
            _ => throw new ArgumentException("Unknown native exit family.", nameof(game))
        };
    }
    public static bool CanExit(string game, int stage, int variant, bool ownsStageWeapon)
    {
        return RequiredWeaponSlot(game, stage) > 0 && ownsStageWeapon &&
                !(game is "X2" or "X3" && stage == 5 && variant == 4);
    }
}
