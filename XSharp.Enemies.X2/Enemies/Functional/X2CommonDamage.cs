using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;

namespace XSharp.Enemies.X2;

/// <summary>$08:DAB2 indexes $06:F3A4 by the receiver's +28 and the
/// weapon's +0A. The amount is resolved before notifying the weapon.</summary>
internal static class X2CommonDamage
{
    // $06:F40A
    internal static ReadOnlySpan<byte> ClassOne =>
    [
        3, 5, 10, 8, 48, 4, 5, 1, 2, 3, 5, 4, 20, 1, 5, 48, 3, 5, 6,
        10, 1, 5, 1, 1, 3, 16, 32, 3, 1, 10, 3, 6, 6, 2, 6, 1, 7, 127
    ];

    // $06:F4A2
    internal static ReadOnlySpan<byte> ClassTwo =>
    [
        3, 5, 10, 8, 48, 4, 5, 128, 10, 3, 5, 25, 5, 1, 25, 48, 3, 25, 6,
        10, 5, 2, 1, 1, 3, 16, 32, 3, 1, 10, 3, 6, 6, 2, 6, 5, 7, 127
    ];

    // $06:F4C8, default from $00:DA22.
    internal static ReadOnlySpan<byte> ClassThree =>
    [
        3, 5, 10, 8, 48, 4, 5, 128, 2, 15, 25, 4, 5, 5, 5, 48, 3, 5, 30,
        50, 1, 1, 5, 1, 15, 16, 32, 15, 5, 10, 15, 30, 30, 10, 30, 1, 7, 127
    ];

    internal static FixedSingle? ClassThreeDamage(Sprite attacker, FixedSingle incoming) =>
        Resolve(ClassThree, attacker, incoming);

    // Enemy handles Crystal Hunter reflection before scalar damage.
    // Other games, custom shots and disabled contacts keep their own policy.
    internal static FixedSingle? Resolve(ReadOnlySpan<byte> row, Sprite attacker, FixedSingle incoming)
    {
        if (incoming <= 0 || attacker is not INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X2 } attack ||
            attack.NativeWeaponIndex >= row.Length)
            return null;
        byte response = row[attack.NativeWeaponIndex];
        return (FixedSingle)(response == 0x80 ? 0 : response);
    }
}
