"""P01. Boundaries for the manual air dash with active second-shot parts."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_neons_dash as dash


class NeonsDash(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data = dash.read()
        cls.row = {r["t"]:r for r in cls.data["rows"]}

    def test_receipt_and_report(self):
        self.assertEqual(dash.DEST.with_suffix(".md").read_text(encoding="utf-8"), dash.render(self.data))
        self.assertEqual(self.row[509]["elapsed"]-self.row[509]["cost"],31*40)
        sites = self.row[509]["entry"]
        self.assertEqual(sites["08BBB2"]-sites["08BBAE"],16592)
        self.assertEqual(sites["08BB88"]-sites["08BB84"],5530)

    def test_timing_and_identity_corruption(self):
        for change in (lambda d:d["rows"][0]["after"].__setitem__(5,-256),
                       lambda d:d["rows"][12]["atExit"].__setitem__(9,2),
                       lambda d:d["rows"][16]["after"].__setitem__(7,0),
                       lambda d:d["rows"][20].update(elapsed=12936),
                       lambda d:d["managed"][1].update(reads=1),
                       lambda d:d["controls"].update(count=35),
                       lambda d:d.update(frozenFirst=521),
                       lambda d:d.update(state=""),
                       lambda d:d.update(ticks=""),
                       lambda d:d.update(revision="")):
            bad = deepcopy(self.data)
            change(bad)
            with self.assertRaises(ValueError):
                dash.check(bad)

    def test_timer_zero_moves_once_more(self):
        self.assertEqual(self.row[524]["after"][7],0)
        self.assertEqual(self.row[525]["after"][:6],[0x56,0,188940+17*885,201882,885,-45])
        self.assertEqual(self.row[526]["after"][:6],[8,0,188940+17*885,201882,0,0])
        self.assertEqual(self.row[527]["after"][:6],[8,2,188940+18*885,201946,885,-64])
        for t in (508,530):
            with self.assertRaises(ValueError):
                dash.expected(t,after=True)

    def test_charge_and_physical_hold_coexist(self):
        self.assertEqual(self.row[521]["atExit"][8:11],[64,3,3])
        for t in range(521,530):
            self.assertEqual(self.row[t]["after"][8:11],[64,2,2])
        calls = self.data["managed"]
        self.assertTrue(calls[1]["SecondArmInFlight"])
        self.assertEqual(calls[1]["reads"],0)
        self.assertFalse(calls[2]["SecondArmInFlight"])
        self.assertEqual(calls[-1]["IntrinsicMasterCycles"],self.data["noDash"][0])

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"),"requires the approved X2 revision")
    def test_native_controls(self):
        self.assertEqual(dash.independent(dash.asm.load_game("X2")),self.data["controls"])


if __name__ == "__main__":
    unittest.main()
