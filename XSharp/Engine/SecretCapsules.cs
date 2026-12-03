using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Players;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    /// <summary>Actor4E's flag40 award callback, after scene admission. Repeated
    /// marker updates are idempotent; this does not repeat the visit/HP gate.</summary>
    public bool TryAcquireX1CapsuleReward(X1CapsuleReward reward)
    {
        if (!System.Enum.IsDefined(reward)) throw new System.ArgumentOutOfRangeException(nameof(reward));
        if (GameManager == null) return false;
        if (reward == X1CapsuleReward.Hadouken)
        {
            if (PlayerHasHadouken) return false;
            GameManager.RecordArmorUpgrade(OriginalGame.X1, ArmorParts.Arms, false);
            PlayerHasHadouken = true;
            return true;
        }
        var part = reward switch
        {
            X1CapsuleReward.Helmet => ArmorParts.Helmet, X1CapsuleReward.Arms => ArmorParts.Arms,
            X1CapsuleReward.Body => ArmorParts.Body, _ => ArmorParts.Legs
        };
        return TryAcquireArmorCapsule(OriginalGame.X1, part);
    }

    /// <summary>Call exactly once on each Hadouken capsule actor initialization,
    /// before deciding whether its body exists. Not a per-frame proximity check.</summary>
    public ArmorCapsuleAdmission RegisterHadoukenCapsuleVisit()
    {
        if (GameManager == null)
            return ArmorCapsuleAdmission.RequirementsNotMet;
        var context = GameManager.Context;
        var result = SecretCapsulePolicy.VisitHadouken(context.HadoukenCapsuleVisits, context.Hadouken,
            SecretCapsuleInventory(OriginalGame.X1), Player?.Health.Floor() ?? 0);
        context.HadoukenCapsuleVisits = result.Visits;
        return result.Admission;
    }

    public ArmorCapsuleAdmission InspectShoryukenCapsule()
    {
        return GameManager == null ? ArmorCapsuleAdmission.RequirementsNotMet :
            SecretCapsulePolicy.InspectShoryuken(PlayerHasShoryuken, SecretCapsuleInventory(OriginalGame.X2), Player?.Health.Floor() ?? 0);
    }

    private SecretCapsuleInventory SecretCapsuleInventory(OriginalGame game)
    {
        var equipment = PlayerArmorEquipment;
        ArmorParts acquired = ArmorParts.None;
        foreach (var slot in new[] { ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Body, ArmorParts.Legs })
            if (equipment.Get(slot)?.Game == game || GameManager?.OwnsArmorUpgrade(game, slot) == true)
                acquired |= slot;
        return new(acquired, GameManager?.Context.HeartTanks.Count ?? 0, GameManager?.Context.SubTanks.Count ?? 0,
            GameManager?.HasDefeatedAllMavericks(game) == true);
    }
}
