using System;
using System.Linq;
using System.Collections.Generic;
using XSharp.CommandConsole;
using XSharp.Engine.Content;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    [XSharp.Serialization.NotSerializable] private bool initialWeaponOptionsApplied;

    [XSharp.Serialization.NotSerializable] private string profileWeaponInventory;
    [XSharp.Serialization.NotSerializable] private string profileWeaponSelection;

    private const string WeaponInventoryEnvironment = "XSHARP_CVAR_PLAYER_WEAPONS";
    private const string WeaponSelectionEnvironment = "XSHARP_CVAR_PLAYER_WEAPON";

    private void SelectOwnedWeapon(string id)
    {
        if (!TrySelectWeapon(id == "buster" ? null : id))
            throw new ConsoleCommandException("Unknown or unowned weapon.");
    }

    private IEnumerable<string> OwnedWeaponIds() => specialWeapons.Values
        .Where(w => w.Definition.ArmorAbility == null && GameManager?.Context?.WeaponEnergy.ContainsKey(w.Definition.Id) == true)
        .Select(w => w.Definition.Id);

    private string[] ResolveWeaponInventory(string text)
    {
        if (text.Trim().Equals("none", StringComparison.OrdinalIgnoreCase)) return [];
        if (text.Trim(',', ';', ' ', '\t').Length == 0)
            throw new ConsoleCommandException("Use none to remove all special weapons.");
        return ResolveWeaponGrant(text);
    }

    private void ReplaceWeaponInventory(string[] ids)
    {
        var removed = OwnedWeaponIds().Except(ids, StringComparer.Ordinal).ToArray();
        var session = GameManager?.Context;
        if (session == null)
        {
            if (ids.Length == 0) return;
            throw new ConsoleCommandException("The current game manager has no weapon inventory.");
        }
        if (removed.Contains(session.SelectedWeaponId))
            TrySelectWeapon(null);
        foreach (string id in removed)
            session.WeaponEnergy.Remove(id);
        foreach (string id in ids)
            if (TryUnlockWeapon(id))
                TrySetWeaponEnergy(id, specialWeapons[id].Definition.EnergyCapacity);
    }

    private string[] ResolveWeaponGrant(string text)
    {
        var result = new HashSet<string>(StringComparer.Ordinal);
        foreach (string token in text.Split([',', ';', ' ', '\t'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            bool all = token.Equals("all", StringComparison.OrdinalIgnoreCase);
            OriginalGame? game = token.ToLowerInvariant() switch
            { "x1" => OriginalGame.X1, "x2" => OriginalGame.X2, "x3" => OriginalGame.X3, _ => null };
            if (all || game.HasValue)
            {
                foreach (var item in specialWeapons.Values)
                    if (item.Definition.ArmorAbility == null && (all || item.Definition.SourceGame == game))
                        result.Add(item.Definition.Id);
            }
            else
            {
                if (!specialWeapons.TryGetValue(token, out var action))
                    throw new ConsoleCommandException($"Unknown weapon '{token}'. Use weapon_list to see registered weapons.");
                if (action.Definition.ArmorAbility is { } ability)
                    throw new ConsoleCommandException($"'{token}' is an armor ability. Equip its {ability.Game} {ability.Slot} part instead.");
                result.Add(token);
            }
        }
        return result.Order(StringComparer.Ordinal).ToArray();
    }

    private void GiveWeaponsForTesting(string[] ids)
    {
        if (GameManager?.Context == null)
            throw new ConsoleCommandException("The current game manager has no weapon inventory.");
        foreach (string id in ids)
        {
            TryUnlockWeapon(id);
            TrySetWeaponEnergy(id, specialWeapons[id].Definition.EnergyCapacity);
        }
    }

    /// <summary>Run once after level/content registration and resource preparation,
    /// never again on map changes, respawn or state playback. Startup options are
    /// explicit host configuration; gameplay grants remain cheat protected.</summary>
    internal void ApplyInitialWeaponOptions(Func<string, string> read = null)
    {
        if (initialWeaponOptionsApplied) return;
        initialWeaponOptionsApplied = true;
        read ??= Environment.GetEnvironmentVariable;
        string replacement = read(WeaponInventoryEnvironment);
        string inventory = read("XSHARP_WEAPONS"), selection = read("XSHARP_WEAPON")?.Trim();
        string abilitySelection = read("XSHARP_ARMOR_ABILITY")?.Trim();
        if (!string.IsNullOrWhiteSpace(abilitySelection))
        {
            if (!string.IsNullOrWhiteSpace(selection))
            {
                Console.Print("Initial equipment: set only one of XSHARP_WEAPON and XSHARP_ARMOR_ABILITY.", ConsoleLineKind.Warning);
                return;
            }
            selection = abilitySelection;
        }
        else
            selection ??= read(WeaponSelectionEnvironment)?.Trim();
        // Replacing a profile inventory must not require the old selected weapon.
        if (replacement == null)
        {
            replacement = profileWeaponInventory;
            if (string.IsNullOrWhiteSpace(selection))
                selection = profileWeaponSelection;
        }
        if (replacement == null && string.IsNullOrWhiteSpace(inventory) && string.IsNullOrWhiteSpace(selection)) return;
        try
        {
            var exact = replacement == null ? null : ResolveWeaponInventory(replacement);
            var ids = ResolveWeaponGrant(inventory ?? "");
            if (!string.IsNullOrWhiteSpace(abilitySelection) &&
                (!specialWeapons.TryGetValue(abilitySelection, out var ability) || ability.Definition.ArmorAbility == null ||
                 !IsEquipmentActionAvailable(ability.Definition)))
                throw new ConsoleCommandException("Initial armor ability is unknown or its required part is not equipped.");
            if (selection is { Length: > 0 } && selection != "buster" &&
                (!specialWeapons.TryGetValue(selection, out var selectedAction) || !IsEquipmentActionAvailable(selectedAction.Definition) ||
                 !(ids.Contains(selection, StringComparer.Ordinal) ||
                   (exact != null && selectedAction.Definition.ArmorAbility == null
                       ? exact.Contains(selection, StringComparer.Ordinal)
                       : GameManager?.Context.WeaponEnergy.ContainsKey(selection) == true))))
                throw new ConsoleCommandException($"Initial weapon '{selection}' is unknown or unowned. Set XSHARP_WEAPONS to grant it.");
            // Validate the whole request before changing ownership, energy or selection.
            if (exact != null) ReplaceWeaponInventory(exact);
            if (ids.Length > 0) GiveWeaponsForTesting(ids);
            if (!string.IsNullOrWhiteSpace(selection) && !TrySelectWeapon(selection == "buster" ? null : selection))
                throw new ConsoleCommandException("The current game manager has no weapon inventory.");
        }
        catch (ConsoleCommandException error)
        {
            Console.Print("Initial weapons: " + error.Message, ConsoleLineKind.Warning);
        }
    }
}
