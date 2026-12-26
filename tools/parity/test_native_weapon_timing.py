"""Measure three independent X1 weapon differences and accept corrected controllers."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_weapon_timing as timing


class WeaponTiming(unittest.TestCase):
    def setUp(self):
        self.rows = [dict(kind=k, tick=i, right=right, x=i, y=0, vx=1, vy=0, phase=0, heading=8,
                          image=0, trailImage=8, trailX=i, trailY=0, eligible=i>=18, probe=int(i==18),
                          refund=129 if i==18 else 0)
                     for right in (False, True) for k, n in timing.KINDS.items() for i in range(n)]

    def test_order_does_not_matter_but_every_tick_and_cpu_field_is_required(self):
        table = timing.group(self.rows[::-1], False)
        self.assertEqual(len(table), 6)
        for rows in (self.rows[1:], self.rows + self.rows[:1]):
            with self.assertRaises(ValueError):
                timing.group(rows, False)
        for k, v in (("right", 1), ("phase", True), ("tick", -1), ("kind", "other"),
                     ("x", 2.5), ("eligible", 1)):
            rows = deepcopy(self.rows)
            rows[0][k] = v
            with self.subTest(k=k), self.assertRaises(ValueError):
                timing.group(rows, True)

    def test_matching_motion_can_have_an_independent_contact_or_trail_difference(self):
        actual = deepcopy(self.rows)
        summary = timing.summarize(self.rows, actual)
        self.assertTrue(all(not r["different"] for r in summary.values()))
        self.assertIsNone(summary["chargedRight"]["firstShadow"])
        self.assertEqual(summary["ordinaryRight"]["firstEligible"], 18)
        for r in actual:
            if r["right"] and r["kind"] == "charged" and r["tick"] in (0, 4):
                r["trailY"] = 1
            if r["right"] and r["kind"] == "ordinary" and r["tick"] == 17:
                r["eligible"] = True
        updated = timing.summarize(self.rows, actual)
        self.assertEqual(updated["chargedRight"]["firstShadow"], 4)
        self.assertEqual(updated["chargedRight"]["shadowDifferent"], 1)
        self.assertEqual(updated["chargedLeft"], summary["chargedLeft"])
        self.assertEqual(updated["ordinaryRight"]["firstEligible"], 17)
        self.assertEqual(updated["ordinaryRight"]["different"], [])

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set X1 USA v1.0")
    def test_evidence_matches_native_per_direction(self):
        report = timing.recorded(timing.asm.load_game("X1"))
        timing.asm.verify(timing.documents(report), timing.DEST)
        self.assertEqual(set(report["inputs"]), set((*timing.WATCH, *timing.FILES)))
        for f in report["inputs"]:
            self.assertTrue((timing.asm.ROOT/f).is_file(), f)
        for side in ("Left", "Right"):
            summary = report["summary"]
            ordinary = summary["ordinary"+side]
            self.assertEqual((ordinary["firstProbe"], ordinary["firstRefund"]), (18, 18))
            self.assertEqual(summary["charged"+side]["shadowCompared"], 39)
            sled = summary["sled"+side]["native"]
            self.assertEqual([r[1] for r in sled],
                             [1008, 1024, 1024, 1024] if side == "Right" else [-1008, -1024, -1040, -1024])


if __name__ == "__main__":
    unittest.main()
