using System;
using XSharp.Engine.Games;

namespace XSharp.Engine.Players;

/// <summary>Semantic inventory supplied by a game, rather than packed ROM
/// flags on an entity. Reserve energy is deliberately not an admission gate.</summary>
public readonly record struct SecretCapsuleInventory(ArmorParts Armor, int HeartTanks, int SubTanks,
    bool AllMavericksDefeated = false)
{
    internal bool Complete => Armor == (ArmorParts.Helmet | ArmorParts.Arms | ArmorParts.Body | ArmorParts.Legs)
        && HeartTanks >= 8 && SubTanks >= 4;
}

public static class SecretCapsulePolicy
{
    public readonly record struct HadoukenVisit(int Visits, ArmorCapsuleAdmission Admission);

    /// <summary>X1 USA87:CA86..CAC8. Increment before inventory/HP tests,
    /// saturate at five, and never increment after ownership was acquired.</summary>
    public static HadoukenVisit VisitHadouken(int visits, bool owned, SecretCapsuleInventory inventory, int health)
    {
        if (visits is < 0 or > 5)
            throw new ArgumentOutOfRangeException(nameof(visits));
        if (owned)
            return new(visits, ArmorCapsuleAdmission.AlreadyAcquired);
        visits = System.Math.Min(5, visits + 1);
        return new(visits, visits == 5 && inventory.Complete && inventory.AllMavericksDefeated && health == 32
            ? ArmorCapsuleAdmission.Available : ArmorCapsuleAdmission.RequirementsNotMet);
    }

    /// <summary>X2 USA29:9312..933C. No visit count or all-bosses gate is
    /// tested here; Zero parts and filled reserve tanks are not prerequisites.</summary>
    public static ArmorCapsuleAdmission InspectShoryuken(bool owned, SecretCapsuleInventory inventory, int health)
    {
        return owned ? ArmorCapsuleAdmission.AlreadyAcquired : inventory.Complete && health == 32
            ? ArmorCapsuleAdmission.Available : ArmorCapsuleAdmission.RequirementsNotMet;
    }
}
