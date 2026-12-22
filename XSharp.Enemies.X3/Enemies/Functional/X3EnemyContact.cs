using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

internal static class X3EnemyContact
{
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
