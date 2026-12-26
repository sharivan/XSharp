"""Recorded X1 Turn Cannon flight checks, with an optional exact-image replay."""
from copy import deepcopy
import csv
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_turn_cannon_flight as flight
import native_visit_reports as visits


class TurnCannonFlight(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.measured, cls.hashes = visits.recorded(flight.DEST, flight.CASES)
        cls.native = {k: [] for k in flight.CASES}
        with (flight.DEST / "native.csv").open(encoding="utf-8", newline="") as f:
            rows = csv.reader(f)
            if next(rows) != ["case", *flight.COLUMNS]:
                raise ValueError("Unexpected native record schema")
            for name, *values in rows:
                cls.native[name].append(list(map(int, values)))

    def test_shots_agree_through_launch_and_initialization(self):
        report = flight.analyze(self.native, self.measured)
        for mode in flight.MODES:
            key = f"cannon_{mode}_ordinary"
            self.assertEqual(self.measured[key], self.measured[f"cannon_{mode}_restored"])
            self.assertEqual(self.native[key], self.native[f"cannon_{mode}_restored"])
            case = report[key]
            self.assertTrue(all(case[k+"Matches"] for k in ("smoke", "launch", "completion", "firstVisit")))
            dx = 512 if mode == "flat" else 368
            dy = {"up": -368, "flat": 0, "down": 368}[mode]
            for i, sign in enumerate((-1, 1)):
                rows = self.measured[key][i::2]
                self.assertEqual(rows[1][2:], rows[2][2:])
                self.assertEqual(rows[2][2:], rows[3][2:])
                self.assertEqual(rows[3][6:], [sign*dx, dy])
                self.assertEqual(rows[4][4:6], [rows[3][4]+sign*dx, rows[3][5]+dy])

    def test_only_retention_differs_after_the_shared_position_samples(self):
        # The recorded historical engine is intentionally distinct from a fresh comparison.
        for key, case in flight.analyze(self.native, self.measured).items():
            for i, name in enumerate(("left", "right")):
                d = case[name]
                self.assertEqual(d["activeMotionDifferences"], 0)
                self.assertEqual(d["nativeEnd"], d["nativeSlotEnd"])
                self.assertEqual(d["managedEnd"], d["managedSlotEnd"])
                if "_flat_" in key:
                    self.assertEqual((d["nativeEnd"], d["managedEnd"]), (74-i, 90-i))
                    self.assertEqual(d["differentRows"], 16)
                    self.assertEqual(d["managedFirst"][4], (288 if i else -34)*256)
                else:
                    self.assertEqual((d["nativeEnd"], d["managedEnd"]), (97, None))
                    self.assertEqual(d["differentRows"], 4)
                self.assertEqual(d["firstDifference"], d["nativeEnd"])
                self.assertEqual(d["managedFirst"][2:4], [1, 0x1428+64*i])
                self.assertEqual(d["nativeFirst"][2:], [0]*6)

    def test_incomplete_or_reordered_observations_are_rejected(self):
        for defect in ("duplicate", "omitted", "slot", "inactive", "area"):
            source = deepcopy(self.measured)
            rows = source[flight.CASES[0]]
            if defect == "duplicate":
                rows[1] = rows[0]
            elif defect == "omitted":
                rows.pop()
            elif defect == "slot":
                rows[3][3] = 0x1228
            elif defect == "inactive":
                rows[-1][4] = 1
            else:
                rows[0][-1] = 256
            with self.assertRaises(ValueError):
                flight.analyze(self.native, source)

    def test_recorded_documents_regenerate(self):
        docs = flight.documents(self.native, self.measured, self.hashes)
        flight.asm.verify(docs, flight.DEST)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
    def test_replay_the_three_original_paired_constructors(self):
        self.addCleanup(flight.platforms._directory.cache_clear)
        self.addCleanup(flight.platforms._area.cache_clear)
        self.assertEqual(flight.native(), self.native)


if __name__ == "__main__":
    unittest.main()
