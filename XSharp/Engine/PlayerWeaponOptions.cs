using System;
using System.Linq;
using XSharp.CommandConsole;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    [XSharp.Serialization.NotSerializable] private bool initialWeaponOptionsApplied;

    private string[] ResolveWeaponGrant(string text)
    {
        var ids = text.Split([',', ';', ' ', '\t'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (ids.Length == 1 && ids[0].Equals("all", StringComparison.OrdinalIgnoreCase))
            return specialWeapons.Keys.Order(StringComparer.Ordinal).ToArray();
        foreach (string id in ids)
            if (!specialWeapons.ContainsKey(id))
                throw new ConsoleCommandException($"Unknown weapon '{id}'. Use weapon_list to see registered weapons.");
        return ids.Distinct(StringComparer.Ordinal).ToArray();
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
        string inventory = read("XSHARP_WEAPONS"), selection = read("XSHARP_WEAPON")?.Trim();
        if (string.IsNullOrWhiteSpace(inventory) && string.IsNullOrWhiteSpace(selection)) return;
        try
        {
            var ids = ResolveWeaponGrant(inventory ?? "");
            if (selection is { Length: > 0 } && selection != "buster" &&
                (!specialWeapons.ContainsKey(selection) ||
                 !(ids.Contains(selection, StringComparer.Ordinal) || GameManager?.Context.WeaponEnergy.ContainsKey(selection) == true)))
                throw new ConsoleCommandException($"Initial weapon '{selection}' is unknown or unowned. Set XSHARP_WEAPONS to grant it.");
            // Validate the whole request before changing ownership, energy or selection.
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
