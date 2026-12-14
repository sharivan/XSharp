using XSharp.Math.Fixed;

namespace XSharp.Engine.Entities;

public partial class Player
{
    /// <summary>Whether this live owner may begin capture. Queries have no side effects.</summary>
    public bool CanBeCapturedBy(Entity owner) => owner != null && owner != this && owner.Alive &&
        !owner.MarkedToRemove && !IsCaptured && Alive && Health > 0 && !Dying && !spawning &&
        !teleporting && !CrossingBossDoor && !VictoryPosing && !InputLocked && !NoClip && !GodMode && !Camouflaged && MountedVehicle == null;

    /// <summary>Owner-authorized HP damage for hazards inside a capture. Armor applies,
    /// but ordinary invincibility, hurt pose, knockback, barrier and hurt audio do not.</summary>
    public bool DamageCaptured(Entity owner, FixedSingle damage)
    {
        if (owner == null || CaptureOwner != owner || !owner.Alive || owner.MarkedToRemove ||
            !Alive || Dying || Health <= 0 || NoClip || GodMode || damage <= 0)
            return false;
        damage = Engine.ApplyPlayerArmorDamage(damage);
        if (damage <= 0) return false;
        Health = Health > damage ? Health - damage : 0;
        return true;
    }
}
