using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;

namespace XSharp.Enemies.X3;

internal static class X3EnemyDamage
{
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
