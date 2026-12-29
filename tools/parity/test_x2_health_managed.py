"""B99. Compare the 999a448e ordinary-pickup handlers on a matched walking pose."""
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
using XSharp.Engine.Content;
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
string? line;
while ((line = Console.ReadLine()) != null)
{
    string[] fields = line.Split(' ');
    string profile = fields[0];
    int hp = int.Parse(fields[1]), amount = int.Parse(fields[2]), total = int.Parse(fields[3]);
    using var suite = (IDisposable)Activator.CreateInstance(type)!;
    var player = (Player)type.GetMethod("PrepareEquippedX3Arms", instance)!.Invoke(
        suite, new object[] { profile })!;
    var engine = (BaseEngine)type.GetField("engine", instance)!.GetValue(suite)!;
    var tick = player.GetType().GetMethod("Tick", instance)!;
    player.ApplyConsolePhysics(PlayerPhysicsProfile.FromName(profile));
    engine.PlayerProfile = profile switch {
        "x2" => PlayerProfile.X2, "x3" => PlayerProfile.X3, "x1-strict" => PlayerProfile.X1Strict,
        _ => throw new ArgumentException()
    };
    engine.EquipArmor(new());
    engine.HealthCapacity = 16;
    player.Health = hp;
    if (engine.Player != player) throw new InvalidOperationException();
    type.GetMethod("Set", instance)!.Invoke(suite, new object[] { "aliveEntities", new EntitySet<Entity>() });
    var fading = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!;
    if (fading.GetValue(engine) == null)
        fading.SetValue(engine, Activator.CreateInstance(fading.PropertyType));
    if (engine.RNG == null)
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG());
    var screen = typeof(BaseEngine).GetMethod("HandleScreenEffects", instance)!;
    player.Origin = new Vector(amount == 8 ? 100 : 102, player.Origin.Y);
    player.Direction = Direction.RIGHT;
    player.GetType().GetMethod("Walk", instance)!.Invoke(player, new object[] { Direction.RIGHT, false });
    var start = player.Origin;
    bool charge = fields.Length > 4;
    Keys buttons = charge ? Keys.RIGHT | Keys.SHOT : Keys.RIGHT;
    if (charge)
    {
        player.PushKeys(buttons);
        player.RestoreNativeBusterCharge(new(36, 4, 1, 1, 2));
    }
    for (int t = -10; t <= total; t++)
    {
        engine.BeginEntityUpdateFrame();
        screen.Invoke(engine, null);
        bool block = engine.Freezing || engine.IsPlayerUpdateHeld(player);
        if (block) player.PushKeys(buttons);
        else tick.Invoke(player, new object[] { buttons, false });
        if (t == 0 && amount != 0)
        {
            Item item = amount == 2 ? new SmallHealthRecover() : new BigHealthRecover();
            item.GetType().GetMethod("OnCollecting", instance)!.Invoke(item, new object[] { player });
        }
        int image = player.WalkingPresentationIndex is int index ?
            3 + Array.IndexOf(new[] { 0,1,3,6,9,12,14,16,19,22 },index) : -1;
        var c = player.NativeBusterChargeState;
        var d = player.Origin - start;
        Console.WriteLine($"{profile} {amount} {t} {player.State} {block} {engine.Freezing} {engine.FreezingFrameCounter} " +
            $"{(int)player.Health} {d.X.RawValue} {d.Y.RawValue} {image} {player.WalkingPresentationTicks ?? 255} " +
            $"{c.Counter} {c.Phase} {c.PaletteTimer} {c.PaletteLevel} {c.PaletteIndex}");
    }
}
"""


@unittest.skipUnless(os.getenv("XSHARP_TEST_CLOCK_BUILD"), "Supply the local 999a448e test build and .NET 9")
class CompiledHealth(unittest.TestCase):
    def test_pickup_callback_awards_pose_motion_and_visible_charge(self):
        directory = Path(os.environ["XSHARP_TEST_CLOCK_BUILD"]).resolve(strict=True)
        cases = []
        for profile in ("x2", "x1-strict", "x3"):
            for hp, amount, charge in ((8, 0, False), (15, 2, False), (8, 2, False), (8, 8, False), (8, 2, True)):
                if profile == "x1-strict" and charge:
                    continue
                useful = min(16-hp, amount)
                cadence = 4 if profile == "x3" else 5
                first_free = (cadence*useful + (2 if profile == "x3" else 0)) if useful else 1
                cases.append((profile, hp, amount, charge, cadence, first_free))
        records = [str(directory)]
        for profile, hp, amount, charge, _, first in cases:
            records.append(f"{profile} {hp} {amount} {first+1}" + (" charge" if charge else ""))
        lines = iter(run_control(directory, PROGRAM, records))
        for profile, hp, amount, charge, cadence, first in cases:
            for t in range(-10, first+2):
                with self.subTest(profile=profile, hp=hp, amount=amount, charge=charge, t=t):
                    data = next(lines).split()
                    blocked = 0 < t < first
                    frozen = bool(amount and 0 <= t < first-int(profile == "x3"))
                    self.assertEqual(data[:6], [profile, str(amount), str(t), "WALK", str(blocked), str(frozen)])
                    if t < 0:
                        continue
                    timer, life, dx, dy, image, ticks, *state = map(int, data[6:])
                    advances = max(0, t-first+1)
                    self.assertEqual((dx, dy), ((11+advances)*376*256, 0))
                    self.assertEqual((image, ticks), ((7, 2), (7, 1), (8, 2))[advances])
                    self.assertEqual(life, min(16, hp+min(amount, t//cadence)))
                    if profile != "x3" and frozen:
                        self.assertEqual(timer, t%5)
                    if charge:
                        elapsed = t if profile == "x3" else advances
                        self.assertEqual(state, [47+advances, 4, 2-elapsed%2, 1, 2 if elapsed%4 < 2 else 0])
        self.assertIsNone(next(lines, None))


if __name__ == "__main__":
    unittest.main()
