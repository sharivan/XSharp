using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;

namespace XSharp.Enemies.X3;

internal static class X3EnemyVisibility
{
    // $02:D58A and $02:D636 test integer origin against the previous
    // camera with 64 and 32 pixels of padding respectively.
    internal static bool BeginRetirement(Enemy enemy, Camera camera, int margin, out bool submitted)
    {
        submitted = true;
        if (camera == null)
            return false;
        int dx = enemy.Origin.X.Floor() - camera.Left.Floor();
        int dy = enemy.Origin.Y.Floor() - camera.Top.Floor();
        // $02:D636 always uses 32. Some controllers also call $02:D58A
        // to remain alive outside the submission window.
        int width = camera.Width.Floor(), height = camera.Height.Floor();
        submitted = dx >= -32 && dx < width + 32 && dy >= -32 && dy < height + 32;
        if (!enemy.KillOnOffscreen || dx >= -margin && dx < width + margin &&
            dy >= -margin && dy < height + margin)
            return false;

        enemy.Visible = enemy.CheckTouchingEntities = false;
        return true;
    }
}
