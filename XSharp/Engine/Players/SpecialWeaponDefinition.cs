using System;
using XSharp.Engine.Entities;
using XSharp.Engine.Content;

namespace XSharp.Engine.Players;

/// <summary>Data for a game-authored weapon. Its firing controller is registered
/// separately. Zero shot cost supports reusable abilities such as Item Tracer.</summary>
public sealed record SpecialWeaponDefinition(string Id, string Name, int EnergyCapacity, int ShotCost)
{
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
    public OriginalGame? ChargeGame { get; init; }
    /// <summary>Native fractional resources may require one whole point for
    /// admission while a discounted shot costs less, or a charged shot costs more.</summary>
    public int? MinimumShotEnergy { get; init; }
    public string PlayerPaletteName { get; init; }
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Id) || string.IsNullOrWhiteSpace(Name) || EnergyCapacity <= 0 ||
            ShotCost < 0 || ShotCost > EnergyCapacity || EnergyUnitsPerPoint <= 0 || EnergyUnitsPerPoint > EnergyCapacity ||
            InitialEnergy is { } initial && (initial < 0 || initial > EnergyCapacity) ||
            ChargedShotCost is { } charged && (charged < 0 || charged > EnergyCapacity) ||
            MinimumShotEnergy is { } minimum && (minimum < 0 || minimum > EnergyCapacity) ||
            ChargeGame.HasValue != ChargedShotCost.HasValue || ChargeGame is OriginalGame.X1 ||
            ChargeGame.HasValue && !Enum.IsDefined(ChargeGame.Value) || PlayerPaletteName is { Length: 0 })
            throw new ArgumentException("Invalid special weapon definition.");
    }
}

/// <summary>Gameplay callbacks supplied by the host for a weapon from a resource package.</summary>
public sealed record SpecialWeaponController(Func<Player, bool> Fire, Action<BaseEngine> Precache = null)
{
    public Func<Player, bool> ChargedFire { get; init; }
    public Func<Player, bool, int> ShotCost { get; init; }
}
