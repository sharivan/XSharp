using System;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Math.Fixed;

namespace XSharp.Engine.Players;

/// <summary>Equipment rules supplied by a game. The session owns acquired parts.</summary>
public record ArmorProfile
{
    public static ArmorProfile Default { get; } = new();
    public static ArmorProfile X1 { get; } = new MegaManXArmorProfile();
    public static ArmorProfile X2 { get; } = new MegaManX2ArmorProfile();
    public static ArmorProfile X3 { get; } = new MegaManX3ArmorProfile();
    public virtual OriginalGame? SourceGame => null;
    public virtual bool SupportsCombinedLadderBoost => false;

    public bool DashRequiresLegs
    {
        get; init;
    }
    public int BodyDamagePercent { get; init; } = 100;
    /// <summary>Optional source restriction for strict game hosts; null allows mixed boots.</summary>
    public OriginalGame? RequiredDashLegsGame { get; init; }
    /// <summary>Native profiles can explicitly opt into a custom percentage policy in an asset.</summary>
    public bool UseSourceDamageRules { get; init; } = true;
    public string BodyPaletteName
    {
        get; init;
    }

    public bool CanDash(ArmorParts parts)
    {
        return CanDash(parts, null);
    }

    public bool CanDash(ArmorParts parts, ArmorLoadout equipment) =>
        (!DashRequiresLegs || parts.HasFlag(ArmorParts.Legs)) &&
        (RequiredDashLegsGame is not { } game || equipment?.Legs?.Game == game);

    /// <summary>X2/X3 double stored ladder speed when arms and boots are present.
    /// Mixed equipment combines parts that both provide that capability; X1
    /// parts do not acquire it merely from the player's selected game.</summary>
    public virtual FixedSingle LadderSpeed(ArmorLoadout equipment, FixedSingle normalSpeed)
    {
        return equipment?.Arms is { } arms && equipment.Legs is { } legs &&
        ForGame(arms.Game).SupportsCombinedLadderBoost && ForGame(legs.Game).SupportsCombinedLadderBoost
            ? normalSpeed * 2 : normalSpeed;
    }

    public virtual FixedSingle DamageTaken(ArmorParts parts, FixedSingle damage)
    {
        return parts.HasFlag(ArmorParts.Body) ? damage * (FixedSingle) (BodyDamagePercent / 100.0) : damage;
    }

    public void Validate()
    {
        if (RequiredDashLegsGame.HasValue && !Enum.IsDefined(RequiredDashLegsGame.Value) ||
            BodyDamagePercent is < 0 or > 100 ||
            BodyPaletteName != null && string.IsNullOrWhiteSpace(BodyPaletteName))
            throw new ArgumentException("Invalid armor profile.");
    }

    public static ArmorProfile ForGame(OriginalGame game)
    {
        return game switch
        {
            OriginalGame.X1 => X1,
            OriginalGame.X2 => X2,
            OriginalGame.X3 => X3,
            _ => throw new ArgumentOutOfRangeException(nameof(game))
        };
    }
}

public sealed record MegaManXArmorProfile : ArmorProfile
{
    public override OriginalGame? SourceGame => OriginalGame.X1;
    public MegaManXArmorProfile()
    {
        DashRequiresLegs = true;
        BodyDamagePercent = 50;
    }
    // X1 $84:9D3C: LSR damage; carry adds the discarded odd point back.
    public override FixedSingle DamageTaken(ArmorParts parts, FixedSingle damage)
    {
        return !UseSourceDamageRules ? base.DamageTaken(parts, damage) :
        !parts.HasFlag(ArmorParts.Body) || damage <= 0 ? damage : (damage.Floor() + 1) / 2;
    }
}

public sealed record MegaManX2ArmorProfile : ArmorProfile
{
    public override OriginalGame? SourceGame => OriginalGame.X2;
    public override bool SupportsCombinedLadderBoost => true;
    // X2 $08:DA15: subtract one, minimum one, then subtract another at >= 5.
    public override FixedSingle DamageTaken(ArmorParts parts, FixedSingle damage)
    {
        if (!UseSourceDamageRules)
            return base.DamageTaken(parts, damage);
        if (!parts.HasFlag(ArmorParts.Body) || damage <= 0)
            return damage;
        int reduced = System.Math.Max(1, damage.Floor() - 1);
        return reduced >= 5 ? reduced - 1 : reduced;
    }
}

public sealed record MegaManX3ArmorProfile : ArmorProfile
{
    public override OriginalGame? SourceGame => OriginalGame.X3;
    public override bool SupportsCombinedLadderBoost => true;
    // X3 $04:CE3C: the initial hit is halved, rounded down, minimum one.
    // This stateless policy describes the initial hit. Player's independent
    // X3BodyBarrierControl handles subsequent hits, hurt recovery and lifetime.
    public override FixedSingle DamageTaken(ArmorParts parts, FixedSingle damage)
    {
        return !UseSourceDamageRules ? base.DamageTaken(parts, damage) :
        !parts.HasFlag(ArmorParts.Body) || damage <= 0 ? damage : System.Math.Max(1, damage.Floor() / 2);
    }
}
