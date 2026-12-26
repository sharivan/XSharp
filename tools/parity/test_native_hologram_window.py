"""Recorded window-controller and task markers for the X2 capsule sequence."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_hologram_window as study


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2HologramWindowComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.samples = study.native()
        cls.records, cls.hashes = study.visits.recorded(study.DEST, study.CASES)

    def test_first_divergence_and_control_across_all_six_clocks(self):
        study.asm.verify(study.documents(self.samples, self.records, self.hashes), study.DEST)
        report = study.analyze(self.samples, self.records)
        for stage, hold in study.INPUTS:
            with self.subTest(stage=stage, held=hold):
                ordinary = report[f"hologram-{stage}-0-{hold}"]
                busy = report[f"hologram-{stage}-1-{hold}"]
                self.assertEqual(ordinary["firstDifference"], "font")
                changes = ordinary["managedMinusNative"]
                self.assertEqual({k: changes[k] for k in study.COLUMNS[3:18]},
                                 dict.fromkeys(study.COLUMNS[3:18], -1))
                self.assertNotIn("faceDraws", changes)
                self.assertIn(changes.get("worldDraws", 0), (0, -1))
                self.assertIsNone(busy["firstDifference"])
                self.assertEqual(busy["managedMinusNative"], {})

    def test_delayed_input_changes_completion_but_keeps_the_opening(self):
        start, delayed = self.samples[1, 1], self.samples[1, 221]
        self.assertEqual(start[:9], [1, 13, 38, 39, 40, 41, 130, 132, 133])
        self.assertEqual(delayed[:9], start[:9])
        self.assertEqual(delayed[9:18], [304, 304, 353, 354, 355, 373, 391, 303, 392])
        self.assertEqual([b - a for a, b in zip(start[9:18], delayed[9:18])], [88] * 9)
        self.assertEqual((start[-1], delayed[-1]), (84, 172))

    def test_reject_missing_or_out_of_order_observations(self):
        for mode in range(7):
            recorded = deepcopy(self.records)
            rows = recorded["hologram-1-1-221"]
            if mode == 0:
                del recorded["hologram-7-0-1"]
            elif mode == 1:
                rows.append(rows[0])
            elif mode == 2:
                rows[0][1] = 11
            elif mode == 3:
                rows[0][6] = rows[0][5]
            elif mode == 4:
                rows[0][16] = rows[0][10]
            elif mode == 5:
                rows[0][19] += 1
            else:
                rows[0].pop()
            with self.subTest(mode=mode):
                with self.assertRaises(ValueError):
                    study.analyze(self.samples, recorded)
