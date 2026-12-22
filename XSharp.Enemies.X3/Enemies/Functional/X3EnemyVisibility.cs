using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;

namespace XSharp.Enemies.X3;

internal static class X3EnemyVisibility
{
    // $02:D58A and $02:D636 test integer origin against the previous
    // camera with 64 and 32 pixels of padding respectively.
    internal static bool BeginRetirement(Enemy enemy, Camera camera, int margin, out bool submitted)
    {
        submitted = X3WeaponArea.Contains(enemy.Origin, camera);
        if (submitted || !enemy.KillOnOffscreen || margin != 32 && X3WeaponArea.Contains(enemy.Origin, camera, margin))
            return false;

        enemy.Visible = enemy.CheckTouchingEntities = false;
        return true;
    }
}
