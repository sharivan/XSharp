using XSharp.Math.Fixed;

namespace XSharp.Engine.Entities;

public partial class Player
{
    /// <summary>Whether this live owner may begin capture. Queries have no side effects.</summary>
    public bool CanBeCapturedBy(Entity owner) => owner != null && owner != this && owner.Alive &&
        !owner.MarkedToRemove && !IsCaptured && Alive && Health > 0 && !Dying && !spawning &&
        !teleporting && !CrossingBossDoor && !VictoryPosing && !IndependentInputLock && !NoClip && !GodMode &&
        !Camouflaged && MountedVehicle == null && (!EncounterHeld ||
            owner is IX1EncounterCapture { SealingRoom: { } room } && IsEncounterHeldBy(room));

    /// <summary>Owner-authorized HP damage for hazards inside a capture. Armor applies,
    /// but ordinary invincibility, hurt pose, knockback, barrier and hurt audio do not.</summary>
    public bool DamageCaptured(Entity owner, FixedSingle damage) =>
        DamageCapturedCore(owner, damage, false, out _);

    /// <summary>For captures that also charge the arm chip, return the replacement hurt cue.</summary>
    public bool DamageCapturedWithEnergy(Entity owner, FixedSingle damage, out byte? energyCue) =>
        DamageCapturedCore(owner, damage, true, out energyCue);

    private bool DamageCapturedCore(Entity owner, FixedSingle damage, bool chargeChip, out byte? energyCue)
    {
        energyCue = null;
        if (owner == null || CaptureOwner != owner || !owner.Alive || owner.MarkedToRemove ||
            !Alive || Dying || Health <= 0 || NoClip || GodMode || damage <= 0)
            return false;
        if (chargeChip) energyCue = Engine.AbsorbHyperChargeDamage(damage.Floor());
        damage = Engine.ApplyPlayerArmorDamage(damage);
        if (damage <= 0) return false;
        Health = Health > damage ? Health - damage : 0;
        return true;
    }
}
