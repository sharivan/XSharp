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

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "requires X2 USA")
    def test_last_motion_and_recovery_with_both_shot_slots_active(self):
        image = dash.asm.load_game("X2")
        for right, steer, expected in (
            (True, True, [10964, 15980, 18716, 12936]),
            (False, True, [11000, 15990, 18722, 12932]),
            (True, False, [10964, 17380, 12158, *([11584]*5), 10110, 18438, 12800]),
            (False, False, [11000, 17390, 12178, *([11604]*5), 10130, 18458, 12820]),
        ):
            p = dash.synthetic(image, right=right, parts=2, animation_offset=0x49)
            sign = 1 if right else -1
            leave = 1 if steer else 8
            for i in range(-15, len(expected)):
                held = 0x4080
                if steer or i <= 0:
                    held |= 0x100 if right else 0x200
                dash.empty_queues(p)
                p.put(dash.P+0x38, p.word(dash.P+0x36), 2)
                p.put(dash.P+0x36, held, 2)
                p.put(dash.P+0x3A, 0, 2)
                p.trace = dash.Trace(p)
                p.run(0x089428, limit=5000)
                if i < 0:
                    continue
                with self.subTest(right=right, steer=steer, visit=i):
                    self.assertEqual(expected[i], p.trace.elapsed+62)
                    steps = max(0, i-leave)
                    gravity = steps if steer else i-1 if i >= leave else i
                    script = 0xA61D if not i else 0xA530 if steps else 0xA622 if i == 1 else 0xA625
                    self.assertEqual(script, p.word(dash.P+20))
                    self.assertEqual([0x56 if i < leave else 8,
                                      0 if i in (0, leave) else 1 if i < leave else 2,
                                      136*256+sign*(17+(steps if steer else 0))*885,
                                      192*256+32*gravity*(gravity+1),
                                      sign*885 if i == 0 or steer and steps else 0,
                                      -45 if not i else -64*gravity, 0xB045 if not i else 0xA153,
                                      255, 64, 2, 2, 4 if i == leave else 0,
                                      0 if not i else 8-min(i, leave)], dash.player(p))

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
