using System;
using XSharp.Engine.Entities;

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
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Id) || string.IsNullOrWhiteSpace(Name) || EnergyCapacity <= 0 ||
            ShotCost < 0 || ShotCost > EnergyCapacity || EnergyUnitsPerPoint <= 0 || EnergyUnitsPerPoint > EnergyCapacity ||
            InitialEnergy is { } initial && (initial < 0 || initial > EnergyCapacity))
            throw new ArgumentException("Invalid special weapon definition.");
    }
}

/// <summary>Gameplay callbacks supplied by the host for a weapon from a resource package.</summary>
public sealed record SpecialWeaponController(Func<Player, bool> Fire, Action<BaseEngine> Precache = null);
