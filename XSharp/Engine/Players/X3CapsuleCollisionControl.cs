namespace XSharp.Engine.Players;

/// <summary>Integer actor contact from04:CC5C and the displacement portion of
///04:BFAE. Position words wrap; the caller retains their fractional bytes.</summary>
public static class X3CapsuleCollisionControl
{
    public readonly record struct Rectangle(short X, short Y, byte HalfWidth, byte HalfHeight);
    public readonly record struct Contact(bool Touching, short SignedX, short SignedY, ushort DepthX, ushort DepthY);
    public readonly record struct Resolution(short DeltaX, short DeltaY, byte PlayerFlags, bool Rider, bool CrushRequest);

    public static Contact Intersect(ushort actorX, ushort actorY, Rectangle actor,
        ushort playerX, ushort playerY, Rectangle player)
    {
        int dx = unchecked((short)(actorX + actor.X - playerX - player.X));
        int dy = unchecked((short)(actorY + actor.Y - playerY - player.Y));
        int halfX = unchecked((byte)(actor.HalfWidth + player.HalfWidth));
        int halfY = unchecked((byte)(actor.HalfHeight + player.HalfHeight));
        if (System.Math.Abs(dx) > halfX || System.Math.Abs(dy) > halfY) return default;
        ushort px = (ushort)(halfX - System.Math.Abs(dx) + 1);
        ushort py = (ushort)(halfY - System.Math.Abs(dy) + 1);
        return new(true, (short)(dx < 0 ? px : -px), (short)(dy < 0 ? py : -py), px, py);
    }

    public static Resolution Resolve(Contact contact, bool playerWasOnFloor = false, bool suppressCrush = false)
    {
        if (!contact.Touching) return default;
        if (contact.DepthY >= 8)
        {
            int magnitude = System.Math.Min(contact.DepthX, (ushort)7) - 1;
            return new((short)(contact.SignedX < 0 ? -magnitude : magnitude), 0,
                contact.SignedX < 0 ? (byte)1 : (byte)2, false, false);
        }
        if (contact.SignedY < 0)
            return new(0, (short)-(System.Math.Min(contact.DepthY, (ushort)3) - 1), 4, true, false);
        return new(0, (short)System.Math.Min(contact.DepthY, (ushort)3), 8, false,
            playerWasOnFloor && !suppressCrush);
    }
}
