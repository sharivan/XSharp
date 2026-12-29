using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;

namespace XSharp.Enemies.X2;

/// <summary>$00:DA22 initializes class three. $08:DAB2 selects
/// $06:F4C8 for this row. A value of $80 requests reflection.</summary>
internal static class X2CommonDamage
{
    internal static ReadOnlySpan<byte> ClassThree =>
    [
        3, 5, 10, 8, 48, 4, 5, 128, 2, 15, 25, 4, 5, 5, 5, 48, 3, 5, 30,
        50, 1, 1, 5, 1, 15, 16, 32, 15, 5, 10, 15, 30, 30, 10, 30, 1, 7, 127
    ];

    // Use only for actors confirmed to retain the class initialized by
    // $00:DA22. Enemy handles Crystal Hunter reflection before this call.
    internal static FixedSingle? ClassThreeDamage(Sprite attacker, FixedSingle incoming)
    {
        if (incoming <= 0 || attacker is not INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X2 } attack ||
            attack.NativeWeaponIndex >= ClassThree.Length)
            return null;
        byte response = ClassThree[attack.NativeWeaponIndex];
        return (FixedSingle)(response == 0x80 ? 0 : response);
    }
}
