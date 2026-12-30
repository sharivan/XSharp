"""B94. Check the entrance predicates against XSharp 999a448e without constructing any actors."""
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from managed_clock_control import run_control
from test_x2_moth_column import native, PAIRS

PROGRAM = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

var folder = Path.GetFullPath(Environment.GetEnvironmentVariable("XSHARP_TEST_CLOCK_BUILD")!);
var file = Path.Combine(folder, "XSharp.Enemies.X2.dll");
var type = Assembly.LoadFrom(file).GetType("XSharp.Enemies.X2.PararoidS38Opening", throwOnError: true)!;
const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Static;
var crossed = type.GetMethod("CrossedEntrance", flags)!;
var aligned = type.GetMethod("Aligned", flags)!;
Vector placement = (2976, 352);
string? line;
while ((line = Console.ReadLine()) != null)
{
    var pair = JsonSerializer.Deserialize<int[]>(line)!;
    var player = FixedSingle.FromSubpixels(pair[0]);
    var camera = FixedSingle.FromSubpixels(pair[1]);
    bool pass = (bool)crossed.Invoke(null, [placement, player])!;
    bool ready = (bool)aligned.Invoke(null, [placement, camera])!;
    Console.WriteLine($"{(pass ? 1 : 0)} {(ready ? 1 : 0)}");
}
"""


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Supply X2 USA")
class ManagedGate(unittest.TestCase):
    @unittest.skipUnless(os.getenv("XSHARP_TEST_CLOCK_BUILD"), "Supply .NET 9 and the 999a448e test build")
    def test_compiled_gate_predicates(self):
        image = load_game("X2")
        expected = [native(image, x, camera) for x, camera in PAIRS]
        actual = run_control(Path(os.environ["XSHARP_TEST_CLOCK_BUILD"]), PROGRAM,
                             [json.dumps(pair) for pair in PAIRS])
        self.assertEqual(actual, expected)


if __name__ == "__main__":
    unittest.main()
