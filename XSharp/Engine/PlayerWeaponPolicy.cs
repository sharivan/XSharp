using System;
using System.Collections.Generic;
using System.Linq;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    /// <summary>Opt-in coexistence of different player weapon families. Native-style selection clears old shots by default.</summary>
    public bool AllowSimultaneousWeaponFamilies { get; set; }
    /// <summary>Keep active charge progress when selecting another chargeable
    /// weapon. Disable to use the original X3 cancellation policy.</summary>
    public bool PreserveChargeOnWeaponSwitch { get; set; } = true;
    private int maximumActiveWeaponFamilies = 2;
    public int MaximumActiveWeaponFamilies
    {
        get => maximumActiveWeaponFamilies;
        set => maximumActiveWeaponFamilies = value is >= 1 and <= 32 ? value : throw new ArgumentOutOfRangeException(nameof(value));
    }
    internal IEnumerable<Weapon> ActivePlayerWeapons(Player owner) => owner == null || Entities == null ? Enumerable.Empty<Weapon>() :
        Entities.OfType<Weapon>().Where(weapon => weapon.Shooter == owner && !weapon.MarkedToRemove && (weapon.Alive || weapon.Spawning));
    internal bool HasSwitchBlockingPlayerShot => ActivePlayerWeapons(Player).Any(weapon => weapon.BlocksWeaponSwitch);
    internal bool CanEmitPlayerWeaponFamily(Player owner, string family)
    {
        var active = ActivePlayerWeapons(owner).Where(weapon => weapon.BlocksWeaponSwitch).Select(weapon => weapon.InventoryFamily ?? weapon.AttackIdentity.Weapon).Distinct(StringComparer.Ordinal).ToArray();
        if (active.Length == 0 || active.Contains(family, StringComparer.Ordinal)) return true;
        return AllowSimultaneousWeaponFamilies && active.Length < MaximumActiveWeaponFamilies;
    }
    internal bool TrySelectWeaponFromShoulder(string id) =>
        (AllowSimultaneousWeaponFamilies || !HasSwitchBlockingPlayerShot) && TrySelectWeapon(id);
    private void RemovePreviousPlayerShots(bool equipmentRemoved)
    {
        foreach (var weapon in ActivePlayerWeapons(Player).ToArray())
        {
            // Removing the helmet gates the next scan. An explicit menu
            // selection still retires the cursor like any other shot.
            if (equipmentRemoved && weapon is X2ItemTracerWeapon)
                continue;
            weapon.Visible = false;
            weapon.Kill();
        }
    }
    private IEnumerable<SpecialWeaponDefinition> OrderWeaponsForMenu(IEnumerable<SpecialWeaponDefinition> available)
    {
        var definitions = available.ToDictionary(weapon => weapon.Id, StringComparer.Ordinal);
        // The currently selected native layout and its slot overrides lead the list.
        // The custom menu consumes this same enumeration, keeping mixed inventories deterministic.
        var primary = PauseMenu?.SourceGame.HasValue == true
            ? Enumerable.Range(1, NativeMenuWeaponIds.Length).Select(NativeMenuWeapon)
            : Enumerable.Empty<string>();
        var order = primary.Concat(X1MenuWeaponIds).Concat(X2MenuWeaponIds).Concat(X3MenuWeaponIds)
            .Concat(definitions.Keys.OrderBy(id => id, StringComparer.Ordinal)).Distinct(StringComparer.Ordinal);
        foreach (string id in order) if (definitions.TryGetValue(id, out var definition)) yield return definition;
    }
}
