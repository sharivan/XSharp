using System;
using XSharp.Engine.Games;
using XSharp.Math.Fixed;

namespace XSharp.Engine.Players;

/// <summary>Equipment rules supplied by a game. The session owns acquired parts.</summary>
public sealed record ArmorProfile
{
    public static ArmorProfile Default { get; } = new();

    public bool DashRequiresLegs { get; init; }
    public int BodyDamagePercent { get; init; } = 100;
    public string BodyPaletteName { get; init; }

    public bool CanDash(ArmorParts parts) => !DashRequiresLegs || parts.HasFlag(ArmorParts.Legs);

    public FixedSingle DamageTaken(ArmorParts parts, FixedSingle damage) =>
        parts.HasFlag(ArmorParts.Body) ? damage * (FixedSingle)(BodyDamagePercent / 100.0) : damage;

    public void Validate()
    {
        if (BodyDamagePercent is < 0 or > 100 ||
            BodyPaletteName != null && string.IsNullOrWhiteSpace(BodyPaletteName))
            throw new ArgumentException("Invalid armor profile.");
    }
}
