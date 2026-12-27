using XSharp.CommandConsole;
using XSharp.Engine;
using XSharp.Engine.Games;

// Check the real module registrations and environment ordering before any
// test code changes the loadout, inventory or selected action.
internal static class ArmorAbilityStartupSmoke
{
    internal static int Run(BaseEngine engine, string scenario)
    {
        void Require(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException($"Armor startup {scenario}: {message}");
        }

        var console = engine.Console;
        var inventory = engine.GameManager.Context.WeaponEnergy;
        bool Available(string id) => engine.UnlockedSpecialWeapons.Any(w => w.Id == id);
        bool Selected(string id) => (engine.SelectedSpecialWeapon?.Id ?? "buster") == id &&
            console.Variables["player_weapon"].String == id;
        var warnings = console.Lines.Where(line => line.Kind == ConsoleLineKind.Warning &&
            line.Text.StartsWith("Initial ", StringComparison.Ordinal)).Select(line => line.Text).ToArray();
        if (scenario is "missing-chip" or "conflict")
        {
            string diagnostic = scenario == "conflict" ? "set only one of" : "required part is not equipped";
            Require(warnings.Count(line => line.Contains(diagnostic, StringComparison.Ordinal)) == 1,
                $"expected one warning about '{diagnostic}', got {string.Join(", ", warnings)}");
            Require(Selected("buster") && !inventory.ContainsKey(BaseEngine.SpinWheelWeaponId),
                "invalid request partially changed the weapon inventory");
            Require(Available(BaseEngine.HyperChargeWeaponId) == (scenario == "conflict"),
                "the independently equipped X3 arms lost their chip requirement");
        }
        else
        {
            var (slot, energy) = scenario switch
            {
                BaseEngine.ItemTracerWeaponId => (ArmorParts.Helmet, 1),
                BaseEngine.GigaCrushWeaponId => (ArmorParts.Body, 0),
                BaseEngine.HyperChargeWeaponId => (ArmorParts.Arms, 0),
                _ => throw new ArgumentException($"Unknown armor startup test '{scenario}'.")
            };
            Require(warnings.Length == 0, string.Join(", ", warnings));
            Require(Selected(scenario) && Available(scenario) && engine.GetWeaponEnergy(scenario) == energy,
                $"incorrect action or energy, selected {console.Variables["player_weapon"].String}");
            Require(console.Variables["player_weapons"].String == BaseEngine.SpinWheelWeaponId &&
                Available(BaseEngine.SpinWheelWeaponId), "an armor action leaked into the standalone inventory");

            var part = engine.PlayerArmorEquipment.Get(slot);
            Require(part != null, $"missing {slot}");
            engine.EquipArmor(slot, null);
            Require(Selected("buster") && !Available(scenario) && !engine.TrySelectWeapon(scenario),
                "removed part left its action selected or accessible");
            engine.EquipArmor(slot, part);
            Require(Available(scenario) && engine.TrySelectWeapon(scenario) && engine.GetWeaponEnergy(scenario) == energy,
                "re-equipping a part failed to restore its action");
        }
        Console.WriteLine($"PASS armor ability startup {scenario}.");
        return 0;
    }
}
