using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;

namespace XSharp.Enemies.X3;

internal static class X3EnemyVisibility
{
    // $02:D58A and $02:D636 test integer origin against the previous
    // camera with 64 and 32 pixels of padding respectively.
    internal static bool BeginRetirement(Enemy enemy, Camera camera, int margin)
    {
        if (!enemy.KillOnOffscreen || camera == null)
            return false;
        int dx = enemy.Origin.X.Floor() - camera.Left.Floor();
        int dy = enemy.Origin.Y.Floor() - camera.Top.Floor();
        if (dx >= -margin && dx < camera.Width + margin &&
            dy >= -margin && dy < camera.Height + margin)
            return false;

        enemy.Visible = enemy.CheckTouchingEntities = false;
        return true;
    }
}
