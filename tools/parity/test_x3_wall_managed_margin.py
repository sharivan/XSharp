"""P04. Bounded comparison against the existing 999a448e test projection."""
import os
from pathlib import Path
import unittest


BIN = os.environ.get("XSHARP_TEST_X3_WALL_MANAGED")
# Use the same no-display fixture and the same nine input updates as
# X3WallDustUsesTheIntegratedPositionAndAllocatesBeforeTakingOneDraw.
PROGRAM = r"""
using System.Reflection;
using System.Runtime.Loader;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Content;

string directory = Console.ReadLine()!;
AssemblyLoadContext.Default.Resolving += (context, name) =>
{
    string path = Path.Combine(directory, name.Name + ".dll");
    return File.Exists(path) ? context.LoadFromAssemblyPath(path) : null;
};
var tests = Assembly.LoadFile(Path.Combine(directory, "XSharp.Tests.dll"));
var type = tests.GetType("XSharp.Tests.LadderGapPhysicsTests", true)!;
const BindingFlags instance = BindingFlags.Instance | BindingFlags.NonPublic;
foreach (int shift in new[] { 0, 1 })
{
    using var suite = (IDisposable)Activator.CreateInstance(type)!;
    var engine = (BaseEngine)type.GetField("engine", instance)!.GetValue(suite)!;
    var setup = type.GetMethod("PrepareX3DustSlide", instance)!;
    var stage = setup.GetParameters()[2].DefaultValue!;
    var player = (Player)setup.Invoke(suite, new object[] { false, false, stage })!;
    var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
    var tick = player.GetType().GetMethod("Tick", instance)!;
    for (int age = 1; age <= 9; age++)
    {
        player.AlignX3LogicClock((byte)(0xD7 + age));
        tick.Invoke(player, new object[] { Keys.RIGHT, false });
    }

    var dust = engine.Entities.OfType<X3WallSlideDust>().Single();
    dust.NotifySpawn();
    dust.Origin = engine.EffectCameraLeftTop + (-32, 64);
    for (int age = 1; age <= 25; age++)
    {
        if (age == 2)
            engine.Camera.SetOrigin(engine.Camera.Origin + (shift, 0), false);
        int dx = dust.Origin.X.Floor() - engine.EffectCameraLeftTop.X.Floor();
        dust.AdvanceDust();
        if (age <= 2 || age >= 24)
            Console.WriteLine($"{shift} {age} {dx} {dust.MarkedToRemove} {pool.IsVacant(0)}");
        if (dust.MarkedToRemove) break;
    }
}
"""


@unittest.skipUnless(BIN, "Requires a local .NET 9 build with the 999a448e XSharp.Tests fixture")
class ManagedMargin(unittest.TestCase):
    def test_one_pixel_camera_shift_releases_dust_early_in_999a448e(self):
        from managed_clock_control import run_control

        path = Path(BIN).resolve(strict=True)
        self.assertEqual(run_control(path, PROGRAM, [str(path)]), [
            "0 1 -32 False False", "0 2 -32 False False", "0 24 -32 False False",
            "0 25 -32 True True", "1 1 -32 False False", "1 2 -33 True True",
        ])


if __name__ == "__main__":
    unittest.main()
