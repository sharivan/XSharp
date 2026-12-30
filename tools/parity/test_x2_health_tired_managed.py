"""B99. Verify X2 health thresholds and standing selection on the compiled 999a448e build."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from managed_clock_control import run_control


PROGRAM = r"""
using System.Reflection;
using System.Runtime.Loader;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;

string directory = Console.ReadLine()!;
AssemblyLoadContext.Default.Resolving += (context, name) =>
{
    string path = Path.Combine(directory, name.Name + ".dll");
    return File.Exists(path) ? context.LoadFromAssemblyPath(path) : null;
};
var tests = Assembly.LoadFile(Path.Combine(directory, "XSharp.Tests.dll"));
var type = tests.GetType("XSharp.Tests.LadderGapPhysicsTests", true)!;
const BindingFlags instance = BindingFlags.Instance | BindingFlags.NonPublic;
var get = typeof(Player).GetMethod("GetAnimation", instance, new[] { typeof(PlayerState), typeof(bool) })!;
string? profile;
while ((profile = Console.ReadLine()) != null)
{
    using var fixture = (IDisposable)Activator.CreateInstance(type)!;
    var engine = (BaseEngine)type.GetField("engine", instance)!.GetValue(fixture)!;
    engine.PlayerProfile = PlayerProfile.FromName(profile);
    var player = (Player)type.GetMethod("StandingPlayer", instance)!.Invoke(
        fixture, new object[] { PlayerPhysicsProfile.FromName(profile), Keys.NONE })!;
    var slots = (Array)typeof(Player).GetField("animations", instance)!.GetValue(player)!;
    object? normal = slots.GetValue((int)PlayerState.STAND, 0);
    object? tired = slots.GetValue((int)PlayerState.STAND, 2);
    if (ReferenceEquals(normal, tired)) throw new InvalidOperationException("Need distinct selection results");
    foreach (int capacity in new[] { 16, 18, 20, 28, 32 })
    {
        engine.HealthCapacity = capacity;
        for (int hp = capacity/4 - 1; hp <= capacity/4 + 1; hp++)
        {
            player.Health = hp;
            if (engine.HealthCapacity != capacity || player.Health != hp)
                throw new InvalidOperationException("Health setup failed");
            bool low = player.Tired;
            var selected = get.Invoke(player, new object[] { PlayerState.STAND, false });
            if (!ReferenceEquals(selected, low ? tired : normal))
                throw new InvalidOperationException("Unexpected idle choice");
            Console.WriteLine($"{profile} {capacity} {hp} {low}");
        }
    }
}
"""


@unittest.skipUnless(os.getenv("XSHARP_TEST_CLOCK_BUILD"), "Requires the 999a448e test build and .NET 9")
class CompiledTired(unittest.TestCase):
    def test_whole_quarter_equality_is_inclusive_only_on_x1_strict(self):
        directory = Path(os.environ["XSHARP_TEST_CLOCK_BUILD"]).resolve(strict=True)
        profiles = ("x1-strict", "x2", "x3")
        measured = run_control(directory, PROGRAM, [str(directory), *profiles])
        expected = []
        for profile in profiles:
            for capacity in (16, 18, 20, 28, 32):
                for hp in range(capacity//4-1, capacity//4+2):
                    low = 4*hp <= capacity if profile == "x1-strict" else 4*hp < capacity
                    expected.append(f"{profile} {capacity} {hp} {low}")
        self.assertEqual(measured, expected)


if __name__ == "__main__":
    unittest.main()
