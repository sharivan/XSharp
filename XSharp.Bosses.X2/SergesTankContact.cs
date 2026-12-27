using XSharp.Engine.Content;
using XSharp.Engine.Entities;

namespace XSharp.Bosses.X2;

/// <summary>X2 receiver rows from the relative directory at $06:F3A4.</summary>
public static class SergesTankContact
{
    internal static byte? Response(int row, Sprite attacker) =>
        attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X2, UsesOriginalWeaponDamage: true,
            NativeWeaponIndex: < 38 } weapon ? Response(row, weapon.NativeWeaponIndex) : row == 5 ? (byte)0 : null;

    public static byte Response(int row, int column)
    {
        if ((uint)column >= 38) return 0;
        return row switch
        {
            0 => 0x80,
            5 => column switch { 4 => 8, 7 => 0x80, 29 => 1, _ => 0 },
            9 => column switch
            {
                3 or 5 or 6 or 11 or 14 or 18 or 22 or 29 or 31 or 32 => 2,
                4 => 16, 7 => 0x80, 20 or 34 => 5, 30 => 3, 36 => 7, 37 => 127,
                _ => 1
            },
            0x1D => column switch
            {
                1 or 3 or 4 or 6 or 8 or 11 or 13 => 2,
                5 or 7 or 16 => 0x80,
                9 or 24 or 27 or 28 or 30 => 15,
                12 or 17 or 20 or 22 => 3,
                18 or 31 or 32 or 33 or 34 => 20,
                25 => 16, 26 => 32, 36 => 7, 37 => 127,
                _ => 1
            },
            _ => throw new ArgumentOutOfRangeException(nameof(row))
        };
    }
}
