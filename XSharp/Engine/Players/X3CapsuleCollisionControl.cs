using XSharp.Engine.Entities;

namespace XSharp.Engine.Players;

/// <summary>Integer actor contact from04:CC5C and the displacement portion of
///04:BFAE. Position words wrap; the caller retains their fractional bytes.</summary>
public static class X3CapsuleCollisionControl
{
    public readonly record struct Rectangle(short X, short Y, byte HalfWidth, byte HalfHeight);
    public readonly record struct Contact(bool Touching, short SignedX, short SignedY, ushort DepthX, ushort DepthY);
    public readonly record struct Resolution(short DeltaX, short DeltaY, byte PlayerFlags, bool Rider, bool CrushRequest);
    public readonly record struct BodyResolution(short DeltaX, short DeltaY, PlayerSolidContact Contact, bool Rider, bool CrushRequest);

    /// <summary>13:C0BC..C0F8: upper then lower displacement, each immediately
    /// followed by its expanded side test. Action1E skips the upper pair.</summary>
    public static BodyResolution ResolveBody(ushort actorX, ushort actorY, ushort playerX, ushort playerY,
        Rectangle player, bool open, bool waiting, bool playerWasOnFloor)
    {
        ushort startX = playerX, startY = playerY;
        byte flags = 0;
        bool rider = false, crush = false;
        for (int index = waiting ? 1 : 0; index < 2; index++)
        {
            int solidIndex = (open ? 2 : 0) + index;
            var solid = X3CapsuleWorldData.Colliders[solidIndex];
            var step = Resolve(Intersect(actorX, actorY, solid, playerX, playerY, player),
                playerWasOnFloor, X3CapsuleWorldData.SuppressCrush);
            playerX = unchecked((ushort)(playerX + step.DeltaX));
            playerY = unchecked((ushort)(playerY + step.DeltaY));
            flags |= step.PlayerFlags; rider |= step.Rider; crush |= step.CrushRequest;
            var side = Intersect(actorX, actorY, X3CapsuleWorldData.Colliders[solidIndex + 4], playerX, playerY, player);
            if (side.Touching)
            {
                flags |= 0xC0;
                if (side.SignedX < 0) flags &= 0xBF;
            }
        }
        var blocked = ((flags & 1) != 0 ? Direction.RIGHT : Direction.NONE) |
            ((flags & 2) != 0 ? Direction.LEFT : Direction.NONE) |
            ((flags & 4) != 0 ? Direction.DOWN : Direction.NONE) |
            ((flags & 8) != 0 ? Direction.UP : Direction.NONE);
        var wall = (flags & 0x80) == 0 ? Direction.NONE : (flags & 0x40) == 0 ? Direction.RIGHT : Direction.LEFT;
        return new(unchecked((short)(playerX - startX)), unchecked((short)(playerY - startY)),
            new(blocked, wall), rider, crush);
    }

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
