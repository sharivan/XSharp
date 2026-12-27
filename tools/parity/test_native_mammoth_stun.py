"""Check the controlled Mammoth landing and compare stagger ownership."""
from copy import deepcopy
import csv
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_mammoth_stun as report
import native_visit_reports as visits


class MammothStunComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.measured, cls.hashes = visits.recorded(report.DEST, report.CASES)
        cls.samples = {k: [] for k in report.CASES}
        with (report.DEST / "native.csv").open(encoding="utf-8", newline="") as f:
            rows = csv.reader(f)
            if next(rows) != ["case", *report.COLUMNS]:
                raise ValueError("Unexpected Mammoth landing header")
            for key, *values in rows:
                cls.samples[key].append(list(map(int, values)))
        cls.result = report.analyze(cls.samples, cls.measured)

    def test_same_boss_position_step_counter_and_admission(self):
        for key, gate in zip(report.CASES, (0, 1, 29, 30)):
            rows = self.samples[key]
            self.assertEqual([r[:5] for r in self.measured[key]], [r[:5] for r in rows])
            self.assertEqual([r[1] for r in rows], [8] * 10 + [10] * 55)
            self.assertEqual([r[2] for r in rows], list(range(29, 29 - gate, -1)) + [0] * (65 - gate))
            self.assertEqual([r[3:5] for r in rows], [[7889 * 256 + 96 + i * 128, 671 * 256 + 255]
                                                      for i in range(65)])
            for side in ("native", "managed"):
                data = self.result[key][side]
                self.assertEqual(data["accepted"], 285 + gate if gate < 30 else None)
                self.assertEqual(data["countAtAcceptance"], 30 - gate if gate < 30 else None)

    def test_first_free_visit_and_first_countdown_difference(self):
        for key, gate in zip(report.CASES[:3], (0, 1, 29)):
            result = self.result[key]
            self.assertEqual(result["firstDifference"], 286 + gate)
            self.assertEqual(result["firstOwnershipDifference"], 315)
            self.assertEqual(result["fields"]["count"], 61 - gate)
            self.assertEqual(result["fields"]["held"], 32)
            for name, start, end in (("native", 318, 347), ("managed", 286, 315)):
                summary = result[name]
                self.assertEqual(summary["firstDecrease"], start + gate)
                self.assertEqual(summary["firstFree"], end)
                self.assertEqual(summary["heldVisits"], end - (285 + gate))

    def test_exhaustion_control_never_claims_the_player(self):
        result = self.result["mammoth_stun_30"]
        self.assertEqual(result["differentVisits"], 0)
        for name in ("native", "managed"):
            self.assertIsNone(result[name]["firstDecrease"])
            self.assertIsNone(result[name]["firstFree"])
            self.assertEqual(result[name]["heldVisits"], 0)

    def test_reject_unpaired_missing_and_impossible_samples(self):
        with self.assertRaisesRegex(ValueError, "four stagger controls"):
            report.analyze(self.samples, {})
        for i, field, value, why in ((1, 0, 285, "Invalid visit"), (0, 1, True, "Invalid visit"),
                                     (1, 2, 31, "landing"), (4, 4, -1, "landing"),
                                     (5, 5, 256, "landing"), (0, 6, 1, "ownership")):
            changed = deepcopy(self.measured)
            changed["mammoth_stun_29"][i][field] = value
            with self.subTest(i=i, field=field), self.assertRaisesRegex(ValueError, why):
                report.analyze(self.samples, changed)

    def test_regenerate_from_recorded_inputs(self):
        report.asm.verify(report.documents(self.samples, self.measured, self.hashes), report.DEST, False)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
    def test_replay_native_visits(self):
        self.assertEqual(report.native(), self.samples)


if __name__ == "__main__":
    unittest.main()
