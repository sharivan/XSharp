"""Guard the matched X2 air-script controls and wall jump decisions."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_arm_kick as kick


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2ArmKickComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.samples = kick.native()
        cls.records, cls.hashes = kick.visits.recorded(kick.DEST, kick.CASES)

    def test_recorded_documents(self):
        kick.asm.verify(kick.documents(self.samples, self.records, self.hashes), kick.DEST)

    def test_both_sides_require_a_fresh_jump_and_the_second_stock_can_change_sides(self):
        report = kick.analyze(self.samples, self.records)
        self.assertEqual(len(report), 8)
        self.assertEqual(sum(bool(r["differentVisits"]) for r in report.values()), 4)
        for name, r in report.items():
            with self.subTest(case=name):
                first = r["stock"] == 1
                self.assertEqual(r["managed"], dict(t=7 if first else 8, weapon=3 if first else 29,
                                                    pose=120 if first else 132))
                if r["wall"] == "none" or not r["jump"]:
                    self.assertEqual(r["cpu"], r["managed"])
                    self.assertFalse(r["differentVisits"])
                    continue
                self.assertEqual(r["state1"], [16, 78 if first else 80])
                self.assertEqual(r["request1"], 8 if first else 6)
                self.assertEqual(r["cpu"], dict(t=2, weapon=3 if first else 29, pose=54))
                left = first and r["wall"] == "left"
                self.assertEqual(r["vx6"], [376 if left else -376, 0])
                changes = dict(x=[7, 8], y=list(range(1, 9)), vx=[6, 7, 8], vy=list(range(1, 9)),
                               state=list(range(1, 9)), weapon=list(range(2, 7 if first else 8)), pose=list(range(2, 9)))
                changes["first" if first else "second"] = list(range(1, 7 if first else 8))
                if left:
                    changes["facing"] = list(range(2, 9))
                self.assertEqual(r["differentVisits"], changes)

    def test_invalid_sequence_or_weapon(self):
        for column, t, value, reason in (
            ("t", 2, 1, "visit"), ("second", 0, 0, "initial"), ("script", 0, 123, "entry"),
            ("facing", 1, 1, "direction"), ("pose", 1, 54, "Pose"), ("weapon", 7, 29, "weapon"),
        ):
            with self.subTest(column=column):
                rows = deepcopy(self.records)
                rows[kick.CASES[0]][t][kick.MANAGED.index(column)] = value
                with self.assertRaisesRegex(ValueError, reason):
                    kick.analyze(self.samples, rows)
        samples = deepcopy(self.samples)
        samples[kick.SCENARIOS[0]][1]["jump"] = 0
        with self.assertRaisesRegex(ValueError, "jump"):
            kick.analyze(samples, self.records)
        with self.assertRaisesRegex(ValueError, "input"):
            kick.analyze(self.samples, {})
