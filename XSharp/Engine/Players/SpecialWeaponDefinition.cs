using System;
using XSharp.Engine.Entities;
using XSharp.Engine.Content;
using XSharp.Engine.Games;

namespace XSharp.Engine.Players;

/// <summary>Data for a game-authored weapon. Its firing controller is registered
/// separately. Zero shot cost supports reusable abilities such as Item Tracer.</summary>
public sealed record SpecialWeaponDefinition(string Id, string Name, int EnergyCapacity, int ShotCost)
{
    /// <summary>Content family for inventory grants. Null denotes custom content.</summary>
    public OriginalGame? SourceGame { get; init; }
    /// <summary>Armor-owned selectable action. Shares resource/selection plumbing
    /// with weapons, but is granted by equipment rather than weapon inventory cheats.</summary>
    public ArmorAbilityRequirement ArmorAbility { get; init; }
    /// <summary>Resource units per displayed/refilled point. Native fractional
    /// resources can retain subpoints without changing the session format.</summary>
    public int EnergyUnitsPerPoint { get; init; } = 1;
    public int? InitialEnergy
    {
        get; init;
    }
    public bool AcceptEnergyDrops { get; init; } = true;
    public bool UsesFiringPose { get; init; } = true;
    public int? ChargedShotCost { get; init; }
    /// <summary>Opt into source-game armor discounts. ShotCost is the base and
    /// ChargedShotCost is base plus additional charge cost, before discounts.
    /// Custom definitions retain their explicit costs unless this is enabled.</summary>
    public bool NativeEnergyCosts { get; init; }
    public OriginalGame? ChargeGame { get; init; }
    /// <summary>Native fractional resources may require one whole point for
    /// admission while a discounted shot costs less, or a charged shot costs more.</summary>
    public int? MinimumShotEnergy { get; init; }
    public string PlayerPaletteName { get; init; }
    /// <summary>Optional native palette packet. The row role matches the weapon ID.</summary>
    public string PlayerPaletteAsset { get; init; }
    /// <summary>Optional packaged image overriding the source game's HUD symbol.
    /// Prepared at level load; a custom weapon without an icon retains the W fallback.</summary>
    public string HudIconAsset { get; init; }
    public void Validate()
    {
        ArmorAbility?.Validate();
        if (string.IsNullOrWhiteSpace(Id) || string.IsNullOrWhiteSpace(Name) || EnergyCapacity <= 0 ||
            SourceGame.HasValue && !Enum.IsDefined(SourceGame.Value) ||
            ArmorAbility != null && SourceGame.HasValue && SourceGame != ArmorAbility.Game ||
            ShotCost < 0 || ShotCost > EnergyCapacity || EnergyUnitsPerPoint <= 0 || EnergyUnitsPerPoint > EnergyCapacity ||
            InitialEnergy is { } initial && (initial < 0 || initial > EnergyCapacity) ||
            ChargedShotCost is { } charged && (charged < 0 || charged > EnergyCapacity) ||
            NativeEnergyCosts && (!SourceGame.HasValue || ArmorAbility != null || ChargedShotCost is { } total && total < ShotCost) ||
            MinimumShotEnergy is { } minimum && (minimum < 0 || minimum > EnergyCapacity) ||
            ChargeGame.HasValue != ChargedShotCost.HasValue ||
            ChargeGame.HasValue && !Enum.IsDefined(ChargeGame.Value) || PlayerPaletteName is { Length: 0 } ||
            PlayerPaletteAsset != null && (string.IsNullOrWhiteSpace(PlayerPaletteAsset) || string.IsNullOrWhiteSpace(PlayerPaletteName)) ||
            HudIconAsset!=null && string.IsNullOrWhiteSpace(HudIconAsset))
            throw new ArgumentException("Invalid special weapon definition.");
    }
}

public sealed record ArmorAbilityRequirement(OriginalGame Game, ArmorParts Slot, bool Enhanced = false)
{
    public void Validate()
    {
        if (!Enum.IsDefined(Game) || Slot is not (ArmorParts.Helmet or ArmorParts.Body or ArmorParts.Arms or ArmorParts.Legs) ||
            Enhanced && Game != OriginalGame.X3)
            throw new ArgumentException("Invalid armor ability requirement.");
    }
}

/// <summary>Gameplay callbacks supplied by the host for a weapon from a resource package.</summary>
public sealed record SpecialWeaponController(Func<Player, bool> Fire, Action<BaseEngine> Precache = null)
{
    public Func<Player, bool> ChargedFire { get; init; }
    public Func<Player, bool, int> ShotCost { get; init; }
}
