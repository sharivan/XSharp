#nullable enable
using System;
using System.Text.Json.Serialization;
using XSharp.Engine.Content;
using XSharp.Engine.Games;

namespace XSharp.Engine.Players;

/// <summary>A source-game part. A chip enhances an X3 part; it is not a fourth armor family.</summary>
public sealed record ArmorPartEquipment(OriginalGame Game, bool Enhanced = false)
{
    public void Validate()
    {
        if (!Enum.IsDefined(Game) || Enhanced && Game != OriginalGame.X3)
            throw new ArgumentException("Only X3 armor parts support enhancement chips.");
    }

    public override string ToString()
    {
        return Game.ToString().ToLowerInvariant() + (Enhanced ? ":enhanced" : "");
    }

    /// <summary>Console/startup syntax shared by every host; none removes the part.</summary>
    public static ArmorPartEquipment? Parse(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        string text = value.Trim().ToLowerInvariant();
        var part = text switch
        {
            "none" or "" => null,
            "x1" => new ArmorPartEquipment(OriginalGame.X1),
            "x2" => new ArmorPartEquipment(OriginalGame.X2),
            "x3" => new ArmorPartEquipment(OriginalGame.X3),
            "x3:enhanced" => new ArmorPartEquipment(OriginalGame.X3, true),
            _ => throw new ArgumentException("Expected none, x1, x2, x3 or x3:enhanced.")
        };
        return part;
    }
}

/// <summary>Immutable equipment, independent of graphics/audio and of the player's base game.</summary>
public sealed record ArmorLoadout
{
    public static ArmorLoadout Empty { get; } = new();
    public ArmorPartEquipment? Helmet
    {
        get; init;
    }
    public ArmorPartEquipment? Body
    {
        get; init;
    }
    public ArmorPartEquipment? Arms
    {
        get; init;
    }
    public ArmorPartEquipment? Legs
    {
        get; init;
    }
    [JsonIgnore]
    public ArmorParts Parts => (Helmet == null ? 0 : ArmorParts.Helmet) |
        (Body == null ? 0 : ArmorParts.Body) | (Arms == null ? 0 : ArmorParts.Arms) |
        (Legs == null ? 0 : ArmorParts.Legs);

    public ArmorPartEquipment? Get(ArmorParts slot)
    {
        return slot switch
        {
            ArmorParts.Helmet => Helmet,
            ArmorParts.Body => Body,
            ArmorParts.Arms => Arms,
            ArmorParts.Legs => Legs,
            _ => throw new ArgumentOutOfRangeException(nameof(slot), "Select one armor slot.")
        };
    }

    public ArmorLoadout With(ArmorParts slot, ArmorPartEquipment? part)
    {
        part?.Validate();
        return slot switch
        {
            ArmorParts.Helmet => this with { Helmet = part },
            ArmorParts.Body => this with { Body = part },
            ArmorParts.Arms => this with { Arms = part },
            ArmorParts.Legs => this with { Legs = part },
            _ => throw new ArgumentOutOfRangeException(nameof(slot), "Select one armor slot.")
        };
    }

    public void Validate()
    {
        Helmet?.Validate();
        Body?.Validate();
        Arms?.Validate();
        Legs?.Validate();
    }

    public static ArmorLoadout FromParts(ArmorParts parts, OriginalGame game)
    {
        const ArmorParts all = ArmorParts.Helmet | ArmorParts.Body | ArmorParts.Arms | ArmorParts.Legs;
        if ((parts & ~all) != 0 || !Enum.IsDefined(game))
            throw new ArgumentException("Invalid armor parts or source game.");
        var result = Empty;
        foreach (var slot in new[] { ArmorParts.Helmet, ArmorParts.Body, ArmorParts.Arms, ArmorParts.Legs })
            if (parts.HasFlag(slot))
                result = result.With(slot, new(game));
        return result;
    }
}
