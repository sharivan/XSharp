using System;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Players;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    /// <summary>Native part/chip eligibility. Does not load resources or change equipment.</summary>
    public ArmorCapsuleAdmission InspectArmorCapsule(OriginalGame game, ArmorParts slot, bool enhanced = false)
    {
        if (!Enum.IsDefined(game)) throw new ArgumentOutOfRangeException(nameof(game));
        if (enhanced && game != OriginalGame.X3) throw new ArgumentException("Only X3 capsules grant enhancement chips.");
        var equipment = PlayerArmorEquipment;
        var part = equipment.Get(slot);
        return game == OriginalGame.X3 ? X3ArmorCapsulePolicy.Inspect(equipment, slot, enhanced) :
            part?.Game == game ? ArmorCapsuleAdmission.AlreadyAcquired : ArmorCapsuleAdmission.Available;
    }

    public ArmorCapsuleAdmission InspectX3ArmorCapsule(ArmorParts slot, bool enhanced = false) =>
        InspectArmorCapsule(OriginalGame.X3, slot, enhanced);

    /// <summary>Commit an accepted capsule reward after its acquisition controller finishes.
    /// Console EquipArmor/TryEnhanceArmor deliberately retain free mixed-chip authoring.</summary>
    public bool TryAcquireArmorCapsule(OriginalGame game, ArmorParts slot, bool enhanced = false)
    {
        // Validate the slot before returning for a missing host session.
        var admission = InspectArmorCapsule(game, slot, enhanced);
        if (GameManager == null || admission != ArmorCapsuleAdmission.Available) return false;
        EquipArmor(slot, new(game, enhanced));
        // $05:C824..C836 writesFF to the HIGH byte of the1FCB resource for
        // the arm chip. The ordinary HUD clamps that request to its full bar.
        // The engine stores resource units without native ownership/fill flags.
        // X2 $01:CE04/CE3C likewise fill Item Tracer/Giga Crush on acquisition.
        string resource = (game, slot, enhanced) switch
        {
            (OriginalGame.X2, ArmorParts.Helmet, false) => ItemTracerWeaponId,
            (OriginalGame.X2, ArmorParts.Body, false) => GigaCrushWeaponId,
            (OriginalGame.X3, ArmorParts.Arms, true) => HyperChargeWeaponId,
            _ => null
        };
        if (resource != null && specialWeapons.TryGetValue(resource, out var weapon))
        {
            TryUnlockWeapon(resource);
            TrySetWeaponEnergy(resource, weapon.Definition.EnergyCapacity);
        }
        return true;
    }

    public bool TryAcquireX3ArmorCapsule(ArmorParts slot, bool enhanced = false) =>
        TryAcquireArmorCapsule(OriginalGame.X3, slot, enhanced);
}
