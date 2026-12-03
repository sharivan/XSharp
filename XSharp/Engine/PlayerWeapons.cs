using System;
using System.Collections.Generic;
using System.Linq;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private sealed record RegisteredSpecialWeapon(SpecialWeaponDefinition Definition, Func<Player, bool> Fire,
        Action<BaseEngine> Precache);

    private readonly Dictionary<string, RegisteredSpecialWeapon> specialWeapons = new(StringComparer.Ordinal);

    /// <summary>Register in host configuration. Fire returns true only after the weapon accepts a shot.
    /// Precache declares the assets and entity types that firing can use.</summary>
    public void RegisterSpecialWeapon(SpecialWeaponDefinition definition, Func<Player, bool> fire, Action<BaseEngine> precache = null)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(fire);
        definition.Validate();
        RequireAssetPrecache(definition.Id);
        if (!specialWeapons.TryAdd(definition.Id, new(definition, fire, precache)))
            throw new InvalidOperationException($"Weapon '{definition.Id}' is already registered.");
    }

    public SpecialWeaponDefinition SelectedSpecialWeapon
    {
        get
        {
            var session = GameManager?.Context;
            return session?.SelectedWeaponId is { } id && session.WeaponEnergy.ContainsKey(id) &&
                specialWeapons.TryGetValue(id, out var weapon) ? weapon.Definition : null;
        }
    }

    public IEnumerable<SpecialWeaponDefinition> UnlockedSpecialWeapons =>
        specialWeapons.Values.Select(weapon => weapon.Definition)
            .Where(definition => GameManager?.Context.WeaponEnergy.ContainsKey(definition.Id) == true)
            .OrderBy(definition => definition.Id, StringComparer.Ordinal);

    public bool TryUnlockWeapon(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        return specialWeapons.TryGetValue(id, out var weapon) && GameManager?.Context.WeaponEnergy
            .TryAdd(id, weapon.Definition.InitialEnergy ?? weapon.Definition.EnergyCapacity) == true;
    }

    public bool TrySelectWeapon(string id)
    {
        if (GameManager?.Context is not { } session)
            return false;
        if (id != null && (!specialWeapons.ContainsKey(id) || !session.WeaponEnergy.ContainsKey(id)))
            return false;

        if (session.SelectedWeaponId != id && (NativeHyperChargeSelected || nativeHyperChargeRegistered && id == HyperChargeWeaponId))
            Player?.ResetHyperCharge();
        if (session.SelectedWeaponId != id)
            Player?.CancelSaberAction();
        session.SelectedWeaponId = id;
        return true;
    }

    public int GetWeaponEnergy(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        if (!specialWeapons.TryGetValue(id, out var weapon) || GameManager?.Context is not { } session)
            return 0;
        return System.Math.Clamp(session.WeaponEnergy.GetValueOrDefault(id), 0, weapon.Definition.EnergyCapacity);
    }

    /// <summary>Sets an owned resource in its definition's units; fractional
    /// weapons expose their scale through EnergyUnitsPerPoint.</summary>
    public bool TrySetWeaponEnergy(string id, int energy)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        if (!specialWeapons.TryGetValue(id, out var weapon) || GameManager?.Context is not { } session || !session.WeaponEnergy.ContainsKey(id))
            return false;
        if (energy < 0 || energy > weapon.Definition.EnergyCapacity)
            throw new ArgumentOutOfRangeException(nameof(energy));
        session.WeaponEnergy[id] = energy;
        return true;
    }

    internal void CycleSpecialWeapon(int direction)
    {
        string[] choices = UnlockedSpecialWeapons.Select(weapon => weapon.Id).Prepend(null).ToArray();
        int selected = Array.IndexOf(choices, SelectedSpecialWeapon?.Id);
        TrySelectWeapon(choices[(selected + direction + choices.Length) % choices.Length]);
    }

    internal bool TryFireSelectedWeapon(Player player)
    {
        if (SelectedSpecialWeapon is not { } weapon || GameManager?.Context is not { } session)
            return false;
        int energy = GetWeaponEnergy(weapon.Id);
        if (energy < weapon.ShotCost || !specialWeapons[weapon.Id].Fire(player))
            return false;
        session.WeaponEnergy[weapon.Id] = energy - weapon.ShotCost;
        return true;
    }

    internal void StartWeaponEnergyRecovery(int amount)
    {
        if (amount <= 0 || SelectedSpecialWeapon is not { AcceptEnergyDrops: true } weapon || GetWeaponEnergy(weapon.Id) >= weapon.EnergyCapacity)
            return;
        string id = weapon.Id;
        Freeze(4, () => RecoverWeaponEnergyStep(id, amount));
    }

    private void RecoverWeaponEnergyStep(string id, int amount)
    {
        OnFreezeComplete = null;
        if (amount <= 0 || GameManager?.Context is not { } session || !session.WeaponEnergy.ContainsKey(id) ||
            !specialWeapons.TryGetValue(id, out var weapon) || !weapon.Definition.AcceptEnergyDrops)
            return;
        int energy = GetWeaponEnergy(id);
        if (energy >= weapon.Definition.EnergyCapacity)
            return;

        session.WeaponEnergy[id] = energy = (int) System.Math.Min(weapon.Definition.EnergyCapacity, (long) energy + weapon.Definition.EnergyUnitsPerPoint);
        PlayCollectionSound(CollectionAudioAction.WeaponEnergyFill);
        if (amount > 1 && energy < weapon.Definition.EnergyCapacity)
            Freeze(4, () => RecoverWeaponEnergyStep(id, amount - 1));
    }
}
