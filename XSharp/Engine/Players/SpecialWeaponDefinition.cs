using System;
using XSharp.Engine.Entities;

namespace XSharp.Engine.Players;

/// <summary>Data for a game-authored weapon. Its firing controller is registered separately.</summary>
public sealed record SpecialWeaponDefinition(string Id, string Name, int EnergyCapacity, int ShotCost)
{
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Id) || string.IsNullOrWhiteSpace(Name) || EnergyCapacity <= 0 ||
            ShotCost <= 0 || ShotCost > EnergyCapacity)
            throw new ArgumentException("Invalid special weapon definition.");
    }
}

/// <summary>Gameplay callbacks supplied by the host for a weapon from a resource package.</summary>
public sealed record SpecialWeaponController(Func<Player, bool> Fire, Action<BaseEngine> Precache = null);
