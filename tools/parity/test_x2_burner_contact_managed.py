"""B167. Compare Speed Burner lookup and local contact gates in the pinned .NET build."""
import os
from pathlib import Path
import unittest

from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents
from managed_x2_field_plan import FIELD_REVISION

SOURCES = (
    "XSharp/Engine/Entities/Weapons/Weapon.cs",
    "XSharp/Engine/Entities/Weapons/X2SpecialWeapon.cs",
    "XSharp/Engine/Entities/Weapons/X2SpeedBurnerWeapon.cs",
    "XSharp/Engine/Entities/Enemies/Enemy.cs",
    "XSharpShared/Engine/Players/X2/X2SpeedBurnerControl.cs",
    "XSharpShared/Engine/Players/X2/X2SpeedBurnerAuraControl.cs",
    "XSharp.Enemies.X2/Enemies/Functional/SoleSolar.cs",
    "XSharp.Enemies.X2/Enemies/Functional/JellySeeker.cs",
)

PROGRAM = r"""
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Enemies.X2;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
""" + SYMBOL_CHECK + r"""
foreach (var receiver in new Enemy[] { new SoleSolar(), new JellySeeker() })
{
    var damage = receiver.GetType().GetMethod("GetWeaponDamage", instance)!;
    foreach (bool full in new[] {false, true})
    {
        var shot = new X2SpeedBurnerWeapon { Charged = full };
        var amount = (FixedSingle)damage.Invoke(receiver, [shot,shot.BaseDamage])!;
        Console.WriteLine($"{receiver.GetType().Name} {shot.NativeWeaponIndex} {(int)amount}");
    }
}

foreach (bool wet in new[] {false, true})
{
    var shot = new X2SpeedBurnerControl();
    shot.Begin((911,944), false, submerged: wet);
    Console.WriteLine($"before {wet} {shot.Snapshot.Routine} {shot.CanDamage}");
    shot.Hit();
    Console.WriteLine($"after {wet} {shot.Snapshot.Routine} {shot.CanDamage}");
}
var aura = new X2SpeedBurnerAuraControl();
aura.Begin(false);
Console.WriteLine($"aura 0 {aura.Visible} {aura.CanDamage}");
for (int i=1; i<=8; i++)
{
    aura.Step(true, false, i);
    Console.WriteLine($"aura {i} {aura.Visible} {aura.CanDamage}");
}
aura.Step(true, true, 9);
Console.WriteLine($"hidden {aura.Visible} {aura.CanDamage}");
"""


def compare():
    directory = Path(os.environ["XSHARP_TEST_CA_BUILD"]).resolve(strict=True)
    inputs = documents(directory, SOURCES, revision=FIELD_REVISION)
    return run_control(directory, PROGRAM, inputs, x2_enemies=True, x2_gameplay=True)


@unittest.skipUnless(os.getenv("XSHARP_TEST_CA_BUILD"), "Provide ca446c28 assemblies and symbols")
class ManagedBurner(unittest.TestCase):
    def test_receiver_resolution_and_separate_damage_gates(self):
        rows = compare()
        self.assertEqual(rows[:4], ["SoleSolar 14 2", "SoleSolar 23 4", "JellySeeker 14 2", "JellySeeker 23 4"])
        self.assertEqual(rows[4:8], ["before False 2 True", "after False 4 False",
                                     "before True 14 False", "after True 14 False"])
        self.assertEqual(rows[8:-1], [f"aura {i} True {i%2 == 0}" for i in range(9)])
        self.assertEqual(rows[-1], "hidden False False")


if __name__ == "__main__":
    unittest.main()
