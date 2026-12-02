using System;
using XSharp.Engine.Content;
using XSharp.Engine.Games;

namespace XSharp.Engine.Players;

/// <summary>Native capsule admission, separate from unrestricted editor/console equipment.</summary>
public enum ArmorCapsuleAdmission
{
    Available,
    AlreadyAcquired,
    RequiresBasePart,
    AnotherChipInstalled,
    RequirementsNotMet
}

/// <summary>X3 USA $13:C031..C06B. Refusals1/2 leave the capsule present;
/// an already-owned reward removes it. Mixed equipment uses each slot's source.</summary>
public static class X3ArmorCapsulePolicy
{
    public static ArmorCapsuleAdmission Inspect(ArmorLoadout equipment, ArmorParts slot, bool enhanced)
    {
        ArgumentNullException.ThrowIfNull(equipment);
        equipment.Validate();
        var part = equipment.Get(slot); // Reject combined/unknown slots even for an empty loadout.
        bool matching = part?.Game == OriginalGame.X3;
        if (matching && (!enhanced || part.Enhanced))
            return ArmorCapsuleAdmission.AlreadyAcquired;
        if (!enhanced)
            return ArmorCapsuleAdmission.Available;
        if (!matching)
            return ArmorCapsuleAdmission.RequiresBasePart;
        foreach (var candidate in new[] { equipment.Helmet, equipment.Arms, equipment.Body, equipment.Legs })
            if (candidate is { Game: OriginalGame.X3, Enhanced: true })
                return ArmorCapsuleAdmission.AnotherChipInstalled;
        return ArmorCapsuleAdmission.Available;
    }

    public static bool IsPresent(ArmorCapsuleAdmission admission)
    {
        return admission is not (ArmorCapsuleAdmission.AlreadyAcquired or ArmorCapsuleAdmission.RequirementsNotMet);
    }

    public static byte NativeRefusalReason(ArmorCapsuleAdmission admission)
    {
        return admission switch
        {
            ArmorCapsuleAdmission.RequiresBasePart => 1,
            ArmorCapsuleAdmission.AnotherChipInstalled => 2,
            ArmorCapsuleAdmission.Available or ArmorCapsuleAdmission.AlreadyAcquired => 0,
            _ => throw new ArgumentOutOfRangeException(nameof(admission))
        };
    }
}

/// <summary>13:C018..C030: the hidden Hyper Chip requires the complete game
/// inventory, no other enhancement and full current health. The game manager
/// supplies its own collectible counts; entity fields never contain ROM flags.</summary>
public static class X3HyperChipCapsulePolicy
{
    public static ArmorCapsuleAdmission Inspect(ArmorLoadout equipment, int heartTanks, int subTanks,
        RideArmorModels rideArmors, bool fullHealth)
    {
        ArgumentNullException.ThrowIfNull(equipment); equipment.Validate();
        bool allChips = true, allNormal = true;
        foreach (var slot in new[] { ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Body, ArmorParts.Legs })
        {
            allChips &= equipment.Get(slot) is { Game: OriginalGame.X3, Enhanced: true };
            allNormal &= equipment.Get(slot) is { Game: OriginalGame.X3, Enhanced: false };
        }
        if (allChips) return ArmorCapsuleAdmission.AlreadyAcquired;
        const RideArmorModels allModels = RideArmorModels.Chimera | RideArmorModels.Kangaroo | RideArmorModels.Hawk | RideArmorModels.Frog;
        return allNormal && heartTanks >= 8 && subTanks >= 4 && (rideArmors & allModels) == allModels && fullHealth
            ? ArmorCapsuleAdmission.Available : ArmorCapsuleAdmission.RequirementsNotMet;
    }
}
