"""B95. Check the two additional native receiver types against the 999a448e component constructor."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from managed_clock_control import run_control

PROGRAM = r"""
using System.Reflection;
using XSharp.Math.Fixed.Geometry;

var folder = Path.GetFullPath(Environment.GetEnvironmentVariable("XSHARP_TEST_CLOCK_BUILD")!);
var file = Path.Combine(folder, "XSharp.Enemies.X2.dll");
var type = Assembly.LoadFrom(file).GetType("XSharp.Enemies.X2.PararoidS38ComponentMotion", throwOnError: true)!;
var ctor = type.GetConstructor(BindingFlags.NonPublic | BindingFlags.Instance, null,
    [typeof(byte), typeof(Vector)], null)!;
string? line;
while ((line = Console.ReadLine()) != null)
{
    byte value = byte.Parse(line);
    try
    {
        ctor.Invoke([value, Vector.NULL_VECTOR]);
        Console.WriteLine("accepted");
    }
    catch (TargetInvocationException error) when (error.InnerException is ArgumentOutOfRangeException reason)
    {
        Console.WriteLine($"{value} {reason.ParamName}");
    }
}
"""


@unittest.skipUnless(os.getenv("XSHARP_TEST_CLOCK_BUILD"), "Supply .NET 9 and the 999a448e test build")
class LowerReceiver(unittest.TestCase):
    def test_zero_and_ten_are_outside_the_component_motion_adapter(self):
        result = run_control(Path(os.environ["XSHARP_TEST_CLOCK_BUILD"]), PROGRAM, ["0", "10"])
        self.assertEqual(result, ["0 subtype", "10 subtype"])


if __name__ == "__main__":
    unittest.main()
