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
    AnotherChipInstalled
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
        return admission != ArmorCapsuleAdmission.AlreadyAcquired;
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
