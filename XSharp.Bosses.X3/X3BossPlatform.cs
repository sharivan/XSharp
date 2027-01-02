using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Collision = XSharp.Engine.Players.X3CapsuleCollisionControl;

namespace XSharp.Bosses.X3;

internal static class X3BossPlatform
{
    internal static PlayerSolidContact Resolve(Vector previous, Vector current, byte halfWidth, byte halfHeight)
    {
        if (Entity.Engine.Player is not { Alive: true, Dying: false, IsCaptured: false, NoClip: false,
            CheckCollisionWithSolidSprites: true, MountedVehicle: null, PlayerSpawning: false } player) return default;
        var box = player.CollisionBox;
        var target = new Collision.Rectangle(
            (short)(box.Center.X.Floor() - player.Origin.X.Floor()), (short)(box.Center.Y.Floor() - player.Origin.Y.Floor()),
            (byte)(box.Width.Floor() / 2), (byte)(box.Height.Floor() / 2));
        var hit = Collision.Intersect((ushort)previous.X.Floor(), (ushort)previous.Y.Floor(), new(0, 0, halfWidth, halfHeight),
            (ushort)player.Origin.X.Floor(), (ushort)player.Origin.Y.Floor(), target);
        var push = Collision.Resolve(hit, suppressCrush: true);
        Direction side = push.PlayerFlags switch
        {
            1 => Direction.RIGHT, 2 => Direction.LEFT, 4 => Direction.DOWN, 8 => Direction.UP, _ => Direction.NONE
        };
        int dx = push.DeltaX + (push.Rider ? current.X.Floor() - previous.X.Floor() : 0);
        if (dx != 0 || push.DeltaY != 0) player.Origin += (dx, push.DeltaY);
        return new(side, side & Direction.BOTH_HORIZONTAL);
    }
}
