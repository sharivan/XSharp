"""Regression checks for the controlled X1 stage 09 package and camera comparisons."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_capsule_admission as admission


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class CapsuleAdmission(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.samples = admission.native()
        cls.rows, cls.hashes = admission.visits.recorded(admission.DEST, admission.CASES)

    def test_every_actor_requires_a_regular_slot_and_only_the_companion_needs_another(self):
        result = admission.analyze(self.samples, self.rows)
        for key, (index, busy) in admission.INDIVIDUAL.items():
            row = result[key]["native"]
            self.assertEqual(row["slot"], {0: 0x0E68, 14: 0x11E8, 15: 0}[busy])
            pair = 0
            if index == 48 and busy == 0:
                pair = 0x866
            if index in (49, 54) and busy != 15:
                pair = 0x2E10
            self.assertEqual(row["child"], pair)

    def test_no_camera_result_may_move_to_another_marker_or_capacity(self):
        for key, field in (("capsule09_49_0", 0), ("capsule09_45_14", 20),
                           ("capsule09_54_15", 26), ("capsule09_32_14", 24)):
            bad = deepcopy(self.rows)
            bad[key][0][field] += 1
            with self.assertRaises(ValueError):
                admission.analyze(self.samples, bad)
        bad = deepcopy(self.rows)
        bad["capsule09_-1_-1"].reverse()
        with self.assertRaises(ValueError):
            admission.analyze(self.samples, bad)

    def test_recorded_report_reproduces_the_order_and_one_crossing_cases(self):
        self.assertEqual(len(self.samples), 15)
        self.assertEqual(len(self.rows), 17)
        files = admission.documents(self.samples, self.rows, self.hashes)
        admission.asm.verify(files, admission.DEST, False)


if __name__ == "__main__":
    unittest.main()
