using XSharp.Engine.Parity;

namespace XSharp.Engine.Entities.Weapons;

/// <summary>Special weapons sharing the X3 weapon records at $10D8.</summary>
public abstract class X3SpecialWeapon : Weapon
{
    private EntityReference<SnesObjectPoolController> weaponPool;

    internal void SpawnInSlot(SnesObjectPoolController slots)
    {
        if (slots != null)
        {
            if (!slots.TryReserveUntilDeath(this, out var slot))
                throw new System.InvalidOperationException("X3 weapon slot changed during allocation.");
            weaponPool = Engine.Entities.GetReferenceTo(slots);
            Origin = slot.ApplyFractions(Origin);
        }
        Spawn();
    }

    // A vehicle or scripted encounter can take over between two weapon
    // updates. Only the arm-bound portion loses control at this point.
    protected static bool ArmControlReleased(Player player) =>
        player.TeleportSequenceActive || player.InputLocked || player.MountedVehicle != null;

    protected bool CanUseArm(Player player, string weaponId) => player != null && player == Shooter &&
        !ArmControlReleased(player) && !player.TakingDamage && !player.Dying && !player.NoClip &&
        !player.IsCaptured && !player.CrossingBossDoor && Engine.SelectedSpecialWeapon?.Id == weaponId;

    protected SnesObjectPoolController WeaponSlots => weaponPool?.Target;
    protected bool HasWeaponSlot => WeaponSlots != null;
    protected SnesObjectSlot NativeSlot => WeaponSlots is { } slots &&
        slots.Pool.TryGetOwnedSlot(Index, out var slot) ? slot : default;
    protected ushort? RetainedHitbox => WeaponSlots?.Pool.ReadRetainedWord(Index, 0x20);

    // $02:D933 leaves both fields intact. Only replace what this state writes.
    protected void PublishWeaponRecord(ushort? hitbox, byte? counter)
    {
        if (WeaponSlots is not { } slots) return;
        if (hitbox.HasValue) slots.Pool.WriteRetainedWord(Index, 0x20, hitbox.Value);
        if (counter.HasValue) slots.Pool.WriteRetainedByte(Index, 0x3A, counter.Value);
    }

    protected override void OnDeath()
    {
        weaponPool = null;
        base.OnDeath();
    }
}
