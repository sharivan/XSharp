"""B168. Only aggregate bounds and occupancy relative to the shot receiver."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents

REVISION = "ca446c283199bf107b5a92f8aff9a1259dec39bd"
SOURCES = (
    "XSharp.Tests/X2RoomGraphicsTests.cs",
    "XSharp.Enemies.X2/Enemies/Functional/MagnaQuartz.cs",
    "XSharp.Enemies.X2/Enemies/Functional/QuartzAnimation.cs",
    "XSharp/Engine/NativeObjectArt.cs",
    "XSharp/Engine/NativeObjectBank.cs",
    "XSharp/Engine/NativeRideArmor.cs",
    "XSharp/Engine/Graphics/Animation.cs",
    "XSharpShared/Math/Fixed/Geometry/Box.cs",
)
PROGRAM = r"""
#nullable disable
using XSharp.Engine;
""" + SYMBOL_CHECK + r"""
_ = hidden;
_ = instance;
using var input = new BinaryReader(File.OpenRead(Console.ReadLine()));
var colors = NativeObjectArt.ReadColors(input);
_ = NativeObjectArt.ReadColors(input);
var tiles = input.ReadBytes(66*32);
var assembled = NativeObjectArt.ReadGroup(input, "Original", 25, tiles, colors);
if (input.BaseStream.Position != input.BaseStream.Length)
    throw new InvalidDataException("Unexpected trailing data");
for (int i=0; i<4; i++)
{
    var frame=assembled.Frames[i];
    foreach (bool red in new bool[]{false,true})
    foreach (bool mirror in new bool[]{false,true})
    {
        int left = 512, top=512, right=-512, bottom=-512, inside=0, count=0;
        for (int dy=0; dy<frame.Height; dy++)
        for (int dx=0; dx<frame.Width; dx++)
        {
            int color=frame.Pixels[dy*frame.Width+dx];
            if (color==0) continue;
            int r=color>>16 &255, g=color>>8 &255, b=color &255;
            if (red && (r<=g || r<=b)) continue;
            int x=dx-frame.X, y=dy-frame.Y;
            if (mirror) x=-1-x;
            if (x>=-10 && x<=10 && y>=-16 && y<=8) inside++;
            left=System.Math.Min(left,x); right=System.Math.Max(right,x);
            top=System.Math.Min(top,y); bottom=System.Math.Max(bottom,y);
            count++;
        }
        Console.WriteLine($"{i} {red} {mirror} {left} {top} {right} {bottom} {inside} {count}");
    }
}
"""

# Each row holds both mirror states. These are bounds and counts only.
ALL = [
    ((-14, -19, 19, 19, 458, 683), (-20, -19, 13, 19, 462, 683)),
    ((-14, -19, 19, 19, 458, 683), (-20, -19, 13, 19, 462, 683)),
    ((-14, -19, 19, 19, 458, 683), (-20, -19, 13, 19, 462, 683)),
    ((-12, -20, 19, 18, 455, 670), (-20, -20, 11, 18, 445, 670)),
]
RED = [
    ((-13, -18, 8, 9, 76, 111), (-9, -18, 12, 9, 83, 111)),
    ((-13, -18, 8, 9, 56, 83), (-9, -18, 12, 9, 60, 83)),
    ((-11, -18, 8, 9, 42, 59), (-9, -18, 10, 9, 43, 59)),
    ((-9, -19, 9, 8, 53, 63), (-10, -19, 8, 8, 53, 63)),
]


@unittest.skipUnless(os.getenv("XSHARP_TEST_CA_BUILD") and os.getenv("XSHARP_TEST_X2_QUARTZ_BANK"),
                     "Supply private MagnaQuartz.bin and matching ca446c28 assemblies")
class QuartzAlignment(unittest.TestCase):
    def test_first_four_poses_and_mirror(self):
        build = Path(os.environ["XSHARP_TEST_CA_BUILD"]).expanduser().resolve(strict=True)
        bank = Path(os.environ["XSHARP_TEST_X2_QUARTZ_BANK"]).expanduser().resolve(strict=True)
        inputs = list(documents(build, SOURCES, revision=REVISION))
        inputs.append(str(bank))
        rows = iter(run_control(build, PROGRAM, inputs, x2_gameplay=True, x2_enemies=True))
        for i in range(4):
            for red, values in ((False, ALL), (True, RED)):
                for mirror in (False, True):
                    number, chosen, side, *metrics = next(rows).split()
                    self.assertEqual((number, chosen, side), (str(i), str(red), str(mirror)))
                    self.assertEqual(tuple(map(int, metrics)), values[i][mirror])
                    left, top, right, bottom, inside, total = values[i][mirror]
                    self.assertTrue(0 < inside < total)
                    if red:
                        # A radius-four ordinary bullet centered on any of these pixels fits
                        # even the stricter half-open inset test in the compiled receiver.
                        self.assertTrue(-14 < left <= right < 14 and -20 < top <= bottom < 12)
        self.assertEqual(list(rows), [])


if __name__ == "__main__":
    unittest.main()
