"""B164. Test the ca446c28 opening controller alongside its caller's visibility setter."""
import csv
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import ROOT
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents
from managed_x2_field_plan import FIELD_REVISION
from test_x2_moth_blink_managed import PARAROID_IL


SOURCES = tuple("XSharp.Enemies.X2/Enemies/Functional/PararoidS38"+suffix+".cs"
                for suffix in ("", "Arena", "Armor", "CenterVisual", "Opening"))

PROGRAM = "using System.Reflection.Emit;\n"+SYMBOL_CHECK+PARAROID_IL+r"""
var body = Read("", "UpdateController");
int advance = body.FindIndex(x => x.Member == "PararoidS38Opening.Advance");
int visible = body.FindIndex(x => x.Member == "Sprite.set_Visible");
if (advance < 0 || visible <= advance || body.Count(x => x.Member == "Sprite.set_Visible") != 1)
    throw new InvalidOperationException("Changed opening caller");
var members = body.GetRange(advance, visible-advance+1).Where(x => x.Member.Length != 0);
Console.WriteLine("opening " + string.Join(" ", members.Select(x => x.Member)));
Console.WriteLine("setter " + body[visible-1].Code);
var opening = new XSharp.Enemies.X2.PararoidS38Opening((2976,352));
var counter = typeof(XSharp.Enemies.X2.PararoidS38Opening).GetField("settlingUpdates",
    BindingFlags.Instance | BindingFlags.NonPublic)!;
for (int i = 2198; i <= 2535; ++i)
{
    opening.Advance(2890, 2816, p => p.Y >= 448 ?
        XSharp.Engine.Collision.CollisionData.SOLID : XSharp.Engine.Collision.CollisionData.NONE);
    int wait = (int)counter.GetValue(opening)!;
    Console.WriteLine($"state {i} {(int)opening.Phase} {wait} {opening.Animation.Frame} " +
        $"{opening.Origin.X.RawValue >> 8} {opening.Origin.Y.RawValue >> 8}");
}
"""


@unittest.skipUnless(os.getenv("XSHARP_TEST_CA_BUILD"), "Supply .NET 9 and ca446c28 XSharp.Tests output")
class Opening(unittest.TestCase):
    def test_compiled_wait_and_setter_are_independent(self):
        directory = Path(os.environ["XSHARP_TEST_CA_BUILD"]).resolve(strict=True)
        inputs = documents(directory, SOURCES, revision=FIELD_REVISION)
        rows = run_control(directory, PROGRAM, inputs, x2_enemies=True)
        self.assertIn("Body.UpdateController Visible ldc.i4.1 0", rows)
        self.assertIn("CenterVisual.Advance Visible ldc.i4.1 0", rows)
        self.assertIn("opening PararoidS38Opening.Advance PararoidS38Opening.get_Phase "
                      "PararoidS38Opening.get_Phase PararoidS38Opening.get_Origin PararoidS38.BreakTube "
                      "PararoidS38Opening.get_Origin Entity.set_Origin PararoidS38Opening.get_Velocity "
                      "Sprite.set_Velocity Entity.set_Direction Sprite.set_Visible", rows)
        self.assertIn("setter ldc.i4.1", rows)
        fixture = ROOT / "XSharp.Tests/Fixtures/Enemies/pararoid-s38-opening.csv"
        actual = [tuple(map(int, line.split()[1:])) for line in rows if line.startswith("state ")]
        with fixture.open(encoding="utf-8-sig", newline="") as stream:
            expected = []
            for raw in csv.DictReader(stream):
                n = int(raw["frame"])
                expected.append((n, int(raw["substate"])//2, 2535-n if 2475 <= n < 2535 else 0,
                                 int(raw["pose"]) & 127, int(raw["x"]), int(raw["y"])))
        self.assertEqual(len(actual), 338)
        self.assertEqual(actual, expected)


if __name__ == "__main__":
    unittest.main()
