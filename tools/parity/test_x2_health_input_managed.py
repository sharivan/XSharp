"""B99. Compare first-free button edges against the compiled 999a448e walking fixture."""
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
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

string directory = Console.ReadLine()!;
AssemblyLoadContext.Default.Resolving += (context, name) =>
{
    string path = Path.Combine(directory, name.Name + ".dll");
    return File.Exists(path) ? context.LoadFromAssemblyPath(path) : null;
};
var tests = Assembly.LoadFile(Path.Combine(directory, "XSharp.Tests.dll"));
var type = tests.GetType("XSharp.Tests.LadderGapPhysicsTests", true)!;
const BindingFlags instance = BindingFlags.Instance | BindingFlags.NonPublic;
var screen = typeof(BaseEngine).GetMethod("HandleScreenEffects", instance)!;
var pickup = typeof(SmallHealthRecover).GetMethod("OnCollecting", instance)!;
string? line;
while ((line = Console.ReadLine()) != null)
{
    var input = line.Split(' ');
    int change = int.Parse(input[0]);
    var next = Enum.Parse<Keys>(input[1]);
    using var suite = (IDisposable)Activator.CreateInstance(type)!;
    var player = (Player)type.GetMethod("PrepareEquippedX3Arms", instance)!.Invoke(suite, new object[] { "x2" })!;
    var engine = (BaseEngine)type.GetField("engine", instance)!.GetValue(suite)!;
    engine.EquipArmor(new());
    player.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManX2);
    engine.PlayerProfile = PlayerProfile.X2;
    engine.HealthCapacity = 16;
    player.Health = 8;
    type.GetMethod("Set", instance)!.Invoke(suite, new object[] { "aliveEntities", new EntitySet<Entity>() });
    var fading = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!;
    if (fading.GetValue(engine) == null)
        fading.SetValue(engine, Activator.CreateInstance(fading.PropertyType));
    if (engine.RNG == null)
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG());
    var tick = player.GetType().GetMethod("Tick", instance)!;
    player.Origin = new Vector(102, player.Origin.Y);
    player.GetType().GetMethod("Walk", instance)!.Invoke(player, new object[] { Direction.RIGHT, false });
    var contact = player.Origin;
    for (int t = -10; t <= 11; t++)
    {
        var keys = t >= change ? next : Keys.RIGHT;
        engine.BeginEntityUpdateFrame();
        screen.Invoke(engine, null);
        bool block = engine.Freezing || engine.IsPlayerUpdateHeld(player);
        if (block != (t > 0 && t < 10)) throw new InvalidOperationException("Unexpected dispatch");
        if (block) player.PushKeys(keys);
        else tick.Invoke(player, new object[] { keys, false });
        if (t == 0)
        {
            contact = player.Origin;
            pickup.Invoke(new SmallHealthRecover(), new object[] { player });
        }
        if (t < 0) continue;
        var d = player.Origin - contact;
        int dx = d.X.RawValue, dy = d.Y.RawValue;
        if (((dx | dy) & 255) != 0) throw new InvalidOperationException("Nonintegral subpixel");
        var c = player.NativeBusterChargeState;
        Console.WriteLine($"{t} {player.State} {dx >> 8} {dy >> 8} {player.Shooting} " +
            $"{c.Counter} {c.Phase} {player.WalkingPresentationIndex ?? -1} {player.WalkingPresentationTicks ?? 255}");
    }
}
"""


def cases():
    yield 3, "NONE"
    yield 3, "LEFT"
    for action in ("JUMP", "SHOT", "DASH"):
        for t in (3, 9, 10, 11):
            yield t, "RIGHT," + action


def replay(directory):
    directory = Path(directory).resolve(strict=True)
    records = [str(directory)] + [f"{change} {keys}" for change, keys in cases()]
    lines = iter(run_control(directory, PROGRAM, records))
    for change, keys in cases():
        for t in range(12):
            row = next(lines).split()
            if int(row[0]) != t:
                raise ValueError("Mismatched visit")
            yield change, keys, t, (row[1], int(row[2]), int(row[3]), row[4] == "True", *map(int, row[5:]))
    if next(lines, None) is not None:
        raise ValueError("Extra visits")


@unittest.skipUnless(os.getenv("XSHARP_TEST_CLOCK_BUILD"), "Requires the 999a448e test build and .NET 9")
class CompiledButtons(unittest.TestCase):
    def test_held_chord_first_free_edge_and_next_edge(self):
        count = 0
        for change, keys, t, result in replay(os.environ["XSHARP_TEST_CLOCK_BUILD"]):
            count += 1
            with self.subTest(change=change, keys=keys, visit=t):
                if t < 10:
                    self.assertEqual(result, ("WALK", 0, 0, False, 0, 0, 9, 2))
                    continue
                distance = (t-9)*376
                active = 10 <= change <= t
                if keys == "NONE":
                    expected = ("STAND", 0, 0, False, 0, 0, -1, 255)
                elif active and keys.endswith("DASH"):
                    expected = ("PRE_DASH", (change-10)*376+(t-change+1)*885, 0, False, 0, 0, -1, 255)
                elif active and keys.endswith("JUMP"):
                    expected = ("JUMP", distance, (-1299, -2534)[t-change], False, 0, 0, -1, 255)
                else:
                    held = keys.endswith("SHOT") and change <= t
                    firing = held and active
                    expected = ("WALK", -distance if keys == "LEFT" else distance, 0, firing,
                                t-max(10, change) if held else 0, 2 if held else 0,
                                9 if t == 10 else 12, 1 if t == 10 else 2+int(firing))
                self.assertEqual(result, expected)
        self.assertEqual(count, 14*12)


if __name__ == "__main__":
    unittest.main()
