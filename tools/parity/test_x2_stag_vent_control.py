"""B61. Apply the compiled Box comparison to the observed tail and vent centers."""

import json
import os
from pathlib import Path
import unittest

from managed_clock_control import run_control
import native_x2_stag_vents as vents


PROGRAM = r"""
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

var gas = new Box(-19, -12, 38, 24);
while (Console.ReadLine() is string line)
{
    int[] data = line.Split(' ').Select(int.Parse).ToArray();
    (int x, int y, int r, int s) = (data[0], data[1], data[2]-19, data[3]-12);
    var tail = new Box(-r, -s, r*2, s*2);
    bool Check(int fx, int fy)
    {
        var center = new Vector(FixedSingle.FromSubpixels(x*256+fx), FixedSingle.FromSubpixels(y*256+fy));
        return (center + tail).IsOverlaping(gas);
    }
    Console.WriteLine($"{Check(data[4], data[5])} {Check(0, 0)}");
}
"""


@unittest.skipUnless(os.getenv("XSHARP_TEST_CLOCK_BUILD"), "Requires XSharp 999a448e and .NET 9")
class VentGeometry(unittest.TestCase):
    def test_before_and_after_morgun_updates(self):
        pairs = json.loads(vents.DEST.with_suffix(".json").read_bytes())["fires"]
        records = [" ".join(map(str, v)) for event in pairs for v in event["geometry"]]
        self.assertEqual(len(records), 12)
        result = run_control(os.environ["XSHARP_TEST_CLOCK_BUILD"], PROGRAM, records)
        self.assertEqual(result, ["False False", "True True", "True True",
                                  "True True", "True True", "False False",
                                  "True True", "True True", "True True",
                                  "False False", "True True", "True True"])


if __name__ == "__main__":
    unittest.main()
