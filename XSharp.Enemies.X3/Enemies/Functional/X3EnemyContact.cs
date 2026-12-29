using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

internal static class X3EnemyContact
{
    // $04:BFAE. These callers set +2C bit 7 to suppress crushing. Resolve
    // before moving, then transfer only integer displacement to the rider.
    internal static Player ResolvePlatform(Enemy actor, X3CapsuleCollisionControl.Rectangle platform, out Direction contact) =>
        ResolvePlatform(actor, platform, out contact, out _);

    private static Player ResolvePlatform(Enemy actor, X3CapsuleCollisionControl.Rectangle platform,
        out Direction contact, out Player target)
    {
        contact = Direction.NONE;
        target = null;
        if (!actor.Visible || Entity.Engine.Player is not { Alive: true, Dying: false, IsCaptured: false, NoClip: false,
            CheckCollisionWithSolidSprites: true, MountedVehicle: null, PlayerSpawning: false, MarkedToRemove: false } player)
            return null;

        target = player;
        var overlap = Intersect(actor, platform, player, player.Hitbox);
        var step = X3CapsuleCollisionControl.Resolve(overlap, suppressCrush: true);
        contact = BlockingSide(step.PlayerFlags);
        if (step.DeltaX != 0 || step.DeltaY != 0)
            player.Origin += (step.DeltaX, step.DeltaY);
        return step.Rider ? player : null;
    }

    internal static PlayerSolidContact ResolvePlatformAndWall(Enemy actor, X3CapsuleCollisionControl.Rectangle platform)
    {
        ResolvePlatform(actor, platform, out var blocked, out var player);
        if (player == null) return default;
        // $04:CA30 retests after displacement, including shallow contacts.
        var side = Intersect(actor, platform, player, player.Hitbox);
        return new(blocked, !side.Touching ? Direction.NONE :
            side.SignedX < 0 ? Direction.RIGHT : Direction.LEFT);
    }

    internal static X3CapsuleCollisionControl.Contact Intersect(Enemy actor, X3CapsuleCollisionControl.Rectangle platform,
        Sprite target, Box box)
    {
        var bounds = new X3CapsuleCollisionControl.Rectangle(
            (short) (box.Center.X.Floor() - target.Origin.X.Floor()), (short) (box.Center.Y.Floor() - target.Origin.Y.Floor()),
            (byte) (box.Width.Floor() / 2), (byte) (box.Height.Floor() / 2));
        return X3CapsuleCollisionControl.Intersect(
            unchecked((ushort)actor.Origin.X.Floor()), unchecked((ushort)actor.Origin.Y.Floor()), platform,
            unchecked((ushort)target.Origin.X.Floor()), unchecked((ushort)target.Origin.Y.Floor()), bounds);
    }

    internal static Direction BlockingSide(byte flags) => flags switch
    {
        1 => Direction.RIGHT, 2 => Direction.LEFT, 4 => Direction.DOWN, 8 => Direction.UP, _ => Direction.NONE
    };

    // $04:CB31 and $04:CC5C. Call after the actor has tested its own draw flag.
    internal static void CheckPlayer(Enemy actor, Box contact)
    {
        if (!actor.CheckTouchingEntities || actor.ContactDamage <= 0 ||
            Entity.Engine.Player is not { Alive: true, Dying: false, MarkedToRemove: false } player)
            return;

        // Mounting disables the pilot's automatic contacts. The armor
        // receives the hit through $04:CE8F and owns its damage cooldown.
        var victim = player.MountedVehicle ?? player;
        if (victim.Alive && !victim.MarkedToRemove && (victim != player || player.CheckTouchingEntities) &&
            X3BusterControl.Intersects(contact, victim.Hitbox))
            actor.Hurt(victim, actor.ContactDamage);
    }
}
