using System;

namespace XSharp.Gameplay;

/// <summary>Common weapon-emission arithmetic, in the game's fractional energy
/// units. X1 $81:94D2, X2 $08:B888, X3 $04:A55A debit the base first and the
/// additional charged cost separately. Only X2/X3 test armor for discounts.</summary>
public static class NativeWeaponEnergyCost
{
    public static int Calculate(int game, int baseCost, int chargedExtraCost, bool charged,
        bool matchingHelmet, bool matchingBody)
    {
        if (game is < 1 or > 3 || baseCost is < 0 or > 0x3FFF || chargedExtraCost is < 0 or > 0x3FFF)
            throw new ArgumentOutOfRangeException(nameof(baseCost));
        bool discounts = game is 2 or 3;
        int basic = discounts && matchingHelmet && matchingBody ? baseCost >> 1 : baseCost;
        int extra = discounts && matchingHelmet ? chargedExtraCost >> 1 : chargedExtraCost;
        return basic + (charged ? extra : 0);
    }
}
