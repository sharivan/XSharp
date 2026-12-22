using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;

namespace XSharp.Enemies.X3;

internal static class X3EnemyDamage
{
    internal static bool TryReceiver03(Sprite attacker, FixedSingle damage, out byte value)
    {
        if (damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X3, NativeWeaponIndex: var column } &&
            column < X3EnemyDamageData.Receiver03.Length)
        {
            // $04:D00E links the special attack without subtracting HP.
            value = X3EnemyDamageData.Receiver03[column];
            if (value == 0x82) value = 0;
            return true;
        }
        value = 0;
        return false;
    }

    internal static bool TryReceiver0D(Sprite attacker, FixedSingle damage, out bool reflect)
    {
        if (damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X3, NativeWeaponIndex: var column } &&
            column < X3EnemyDamageData.Receiver0D.Length)
        {
            reflect = X3EnemyDamageData.Receiver0D[column] == 0x80;
            return true;
        }
        reflect = false;
        return false;
    }

    // $04:CEDE uses the receiver's +28 and the attack's +0A, regardless of the active player profile.
    internal static bool TryReceiver02(Sprite attacker, FixedSingle damage, out byte value)
    {
        if (damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X3, NativeWeaponIndex: var column } &&
            column < X3EnemyDamageData.Receiver02.Length)
        {
            value = X3EnemyDamageData.Receiver02[column];
            return true;
        }
        value = 0;
        return false;
    }
}
