"""Regression checks on the linked slot, polar and release comparison."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_serges_slots as study


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2SergesSlotsComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.samples = study.native()
        cls.records, cls.hashes = study.visits.recorded(study.DEST, study.CASES)

    def test_recording_and_helper_contract(self):
        study.asm.verify(study.documents(self.samples, self.records, self.hashes), study.DEST)
        report = study.analyze(self.samples, self.records)
        for seed in (0, 1):
            with self.subTest(initial_clock=seed):
                bounded = report[f"serges-{seed}-1"]
                ordinary = report[f"serges-{seed}-0"]
                self.assertEqual(bounded["differentVisits"], {})
                self.assertEqual(bounded["acceptedCPU"], list(range(232, 278, 3)))
                self.assertEqual(bounded["acceptedManaged"], bounded["acceptedCPU"])
                self.assertEqual(ordinary["acceptedManaged"], list(range(232, 281, 3)))
                changes = ordinary["differentVisits"]
                self.assertEqual(changes["admitted"], [280])
                self.assertEqual((len(changes["x"]), len(changes["y"])), (7, 7))
                self.assertFalse({"dx", "dy"} & changes.keys())
                self.assertEqual(ordinary["integerDifferences"], ([232] if seed else []) + [268, 271, 274])

    def test_birth_after_two_retirements_and_first_rejection(self):
        for seed in (0, 1):
            rows = self.samples[seed]
            self.assertEqual([row[1] for row in rows if row[0] == 256], [241, 244, 0])
            born = next(r for r in rows if r[:2] == [256, 0])
            self.assertEqual((born[5:8], born[8] & 255, born[9] & 255), ([2, 1, 0x13D8], 218, 131))
            self.assertEqual(rows[-1][5:], [0] * 9)

    def test_reject_stale_inputs_missing_rows_and_invalid_outputs(self):
        for change in range(6):
            observations = deepcopy(self.records)
            case = observations["serges-0-1"]
            if change == 0:
                del observations["serges-1-0"]
            elif change == 1:
                case.pop()
            elif change == 2:
                case[0][2] += 1
            elif change == 3:
                case[1][4] ^= 32
            elif change == 4:
                case[-1][-1] = 1
            else:
                case[1][8] = False
            with self.assertRaises(ValueError):
                study.analyze(self.samples, observations)
