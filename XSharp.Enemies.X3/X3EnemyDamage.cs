using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;

namespace XSharp.Enemies.X3;

internal static class X3EnemyDamage
{
    internal static bool IsDrill(Sprite attacker) => attacker is INativeWeaponAttack
        { WeaponGame: OriginalGame.X3, UsesOriginalWeaponDamage: true, NativeWeaponIndex: 0x0E or 0x17 };

    // $04:CF91 stores 16. Mode 0A calls $02:DDF6.
    // Count the zero tick too, except when $02:DE0A selects the Tornado
    // Fang path ($10), which resumes on zero instead of underflow.
    internal static bool AdvanceDrillStun(Enemy actor, ref int ticks, out bool visible)
    {
        if (--ticks == 1 && Entity.Engine.SelectedSpecialWeapon?.Id == BaseEngine.TornadoFangWeaponId)
            ticks = 0;
        return X3EnemyVisibility.BeginRetirement(actor, Entity.Engine.Camera, 64, out visible);
    }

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

    internal static bool TryReceiver05(Sprite attacker, FixedSingle damage, out byte value)
    {
        if (damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X3, NativeWeaponIndex: var column } &&
            column < X3EnemyDamageData.Receiver05.Length)
        {
            value = X3EnemyDamageData.Receiver05[column];
            if (value == 0x84) value = 0; // $04:D00E links without direct damage.
            return true;
        }
        value = 0;
        return false;
    }

    internal static bool TryReceiver0F(Sprite attacker, FixedSingle damage, out byte value)
    {
        if (damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X3, NativeWeaponIndex: var column } &&
            column < X3EnemyDamageData.Receiver0F.Length)
        {
            value = X3EnemyDamageData.Receiver0F[column];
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
        // $06:E667 guards against every standard buster strength. A
        // visiting buster uses its own bank's column numbers, so it
        // must not fall through to ordinary damage or index that row.
        reflect = damage > 0 && attacker is IBusterAttack;
        return reflect;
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
