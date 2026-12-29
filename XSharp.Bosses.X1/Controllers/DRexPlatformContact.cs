using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Contact = XSharp.Engine.Players.X3CapsuleCollisionControl;

namespace XSharp.Bosses.X1;

/// <summary>The solid $D643 pushes first. The wider $D64D probe observes
/// that result before $82:C70E transfers the platform's integer motion.</summary>
internal readonly record struct DRexPlatformContact(int X, int Y, PlayerSolidContact Sides, int Damage)
{
    internal static DRexPlatformContact Resolve(Vector previous, Vector origin, int x, int y,
        Contact.Rectangle target, bool grounded, bool pinned, bool guarded)
    {
        int centerX = origin.X.Floor(), centerY = origin.Y.Floor();
        Contact.Contact Hit(byte width, int dx = 0, int dy = 0) => Contact.Intersect(
            (ushort)centerX, (ushort)centerY, new(0, 0, width, 16),
            (ushort)(x + dx), (ushort)(y + dy), target);
        var push = Contact.Resolve(Hit(38), grounded);
        var side = Hit(46, push.DeltaX, push.DeltaY);
        var blocked = push.PlayerFlags switch
        {
            1 => Direction.RIGHT,
            2 => Direction.LEFT,
            4 => Direction.DOWN,
            8 => Direction.UP,
            _ => Direction.NONE
        };
        var wall = !side.Touching ? Direction.NONE : side.SignedX < 0 ? Direction.RIGHT : Direction.LEFT;
        int carriedX = push.Rider ? centerX - previous.X.Floor() : 0;
        int carriedY = push.Rider ? centerY - previous.Y.Floor() : 0;
        int damage = push.CrushRequest ? 127 : pinned && !guarded ? 6 : 0;
        return new(push.DeltaX + carriedX, push.DeltaY + carriedY,
            new(blocked, wall) { CarriesUp = carriedY < 0 }, damage);
    }
}
