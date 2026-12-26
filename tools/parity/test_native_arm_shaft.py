"""Pin observed pad results separately from the isolated air control."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_arm_shaft as shaft


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2ArmShaftComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.samples = shaft.native()
        cls.records, cls.hashes = shaft.visits.recorded(shaft.DEST, shaft.CASES)

    def test_recorded_documents(self):
        shaft.asm.verify(shaft.documents(self.samples, self.records, self.hashes), shaft.DEST)

    def test_launch_and_movement_clocks(self):
        outcomes = shaft.analyze(self.samples, self.records)
        self.assertEqual(sum(bool(r["changedLaunch"]) for r in outcomes.values()), 8)
        for case, key in zip(shaft.SCENARIOS, shaft.CASES, strict=True):
            with self.subTest(case=case):
                stock, left, mode = case
                r = outcomes[key]
                a, b = r["cpu"], r["managed"]
                self.assertEqual(b["weapon"], 29 if stock else 1)
                self.assertEqual(b["pose"], 132 if stock else 120)
                self.assertEqual(b["shotFacing"], 0 if left else 64)
                self.assertEqual(a["shotFacing"], 64 if stock and mode == 1 else b["shotFacing"])
                self.assertEqual((a["t"], b["t"]), ((7 + stock, 7 + stock), (2, 7 + stock),
                                                   (6 + stock, 5 + stock))[mode])
                self.assertEqual(r["request"], [[a["t"] - 1, 6 if stock else 8]] if mode else [])
                changes = {}
                if left:
                    changes["facing"] = [-14 if mode else -12]
                if stock and mode != 2:
                    changes["vx"] = [0]
                if not mode:
                    self.assertEqual(a, b)
                    self.assertEqual(self.records[key][15 + b["t"]][shaft.MANAGED.index("reservedY")], 909)
                    self.assertEqual(b["rootY"], 911)
                elif mode == 1:
                    self.assertEqual((a["pose"], b["rootY"]), (54, 906))
                    changes.update(x=[7, 8], y=list(range(1, 9)), vy=list(range(1, 9)), state=list(range(1, 9)))
                    changes.setdefault("vx", []).extend((6, 7, 8))
                    changes["second" if stock else "first"] = list(range(1, 7 + stock))
                    if stock and left:
                        changes["facing"].extend(range(2, 9))
                else:
                    self.assertEqual((a["weapon"], a["pose"], a["rootY"]), (29 if stock else 3, 48, 894))
                    self.assertEqual((b["rootX"], b["rootY"]), (78 if left else 177, 900))
                    changes.update(vx=[6 + stock], vy=[6 + stock])
                self.assertEqual(r["differentVisits"], changes)

    def test_wrong_phase_or_missing_arm_is_rejected(self):
        for name, tick, value, reason in (
            ("t", -15, 1, "visit"), ("x", -15, 7, "initial"), ("second", -1, 0, "charge"),
            ("facing", 1, 2, "orientation"), ("weapon", 7, 29, "weapon"), ("pose", 7, 9, "pose"),
            ("shotFacing", 7, 0, "direction"), ("rootY", -1, 1, "muzzle"),
        ):
            with self.subTest(column=name):
                records = deepcopy(self.records)
                records[shaft.CASES[0]][tick + 15][shaft.MANAGED.index(name)] = value
                with self.assertRaisesRegex(ValueError, reason):
                    shaft.analyze(self.samples, records)
        samples = deepcopy(self.samples)
        samples[shaft.SCENARIOS[0]][2]["raw"] = 0
        with self.assertRaisesRegex(ValueError, "pad"):
            shaft.analyze(samples, self.records)
        with self.assertRaisesRegex(ValueError, "all three"):
            shaft.analyze(self.samples, {})
