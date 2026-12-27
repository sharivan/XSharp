"""Recorded slot-order comparison and optional native controller replay."""
from copy import deepcopy
import csv
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_bomb_slot_order as report
import native_visit_reports as visits


class BombOrderComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.measured, cls.hashes = visits.recorded(report.DEST, report.CASES)
        cls.samples = {k: [] for k in report.CASES}
        with (report.DEST / "native.csv").open(encoding="utf-8", newline="") as f:
            rows = csv.reader(f)
            if next(rows) != ["case", *report.COLUMNS]:
                raise ValueError("Unexpected slot-order record header")
            for key, *values in rows:
                cls.samples[key].append(list(map(int, values)))
        cls.result = report.analyze(cls.samples, cls.measured)

    def test_stock_and_adjacent_admissions_agree(self):
        self.assertEqual({key for key, row in self.result.items() if row["differences"]},
                         {"order_57_69_legs", "order_64_46_target"})
        for key, target in (("order_57_69_stock", 4120), ("order_57_69_legs", 4069)):
            self.assertEqual(self.samples[key][114*6][9:], [target, 351, target - 128])
        for key, row in self.result.items():
            first, claim, _ = report.SCENES[report.EARLY.get(key, key)]
            self.assertEqual(row["rows"], 1242 if first == 57 else 1274)
            for side in ("native", "managed"):
                self.assertEqual(row[side]["request"][0], claim + 116)
                self.assertEqual(row[side]["following"][0], 187 if first == 57 else claim + 119)

    def test_early_order_uses_the_ordinary_release_and_restores_both_traces(self):
        for diagnostic, source in report.EARLY.items():
            self.assertEqual(self.measured[diagnostic], self.samples[source])
            self.assertEqual(self.samples[diagnostic], self.samples[source])
            self.assertNotEqual(self.measured[source], self.measured[diagnostic])

    def test_equipped_input_path_changes_only_two_projectiles(self):
        item = self.result["order_57_69_legs"]
        a, b = item["native"], item["managed"]
        self.assertEqual((item["differences"], item["firstAge"], item["lastAge"]), (42, 185, 206))
        self.assertEqual(item["affected"], [[57, 2], [60, 0]])
        self.assertEqual((a["request"][3], a["following"][3]), (0x1468, 0x14A8))
        self.assertEqual((b["request"][3], b["following"][3]), (0x14A8, 0x1468))
        self.assertEqual(a["request"][5:9], [4175*256+128, 314*256+192, -384, 2880])
        self.assertEqual(b["request"][5:9], [4175*256, 314*256, 0, 0])
        self.assertEqual((a["floor"][0], b["floor"][0]), (205, 205))
        self.assertEqual(a["floor"][5:7], [4166*256, 361*256+64])
        self.assertEqual(b["floor"][5:7], [4165*256+128, 361*256+128])
        self.assertEqual(item["fields"], dict(address=42, phase=0, x=42, y=42, vx=2, vy=2,
                                              targetX=0, targetY=0, cameraX=0))

    def test_target_control_preserves_the_floor_age_and_changes_the_fraction(self):
        item = self.result["order_64_46_target"]
        a, b = item["native"], item["managed"]
        self.assertEqual((item["differences"], item["firstAge"], item["lastAge"]), (37, 162, 181))
        self.assertEqual(item["affected"], [[60, 0], [67, 0]])
        self.assertEqual((a["request"][3], a["following"][3]), (0x1428, 0x14A8))
        self.assertEqual((b["request"][3], b["following"][3]), (0x14A8, 0x1428))
        self.assertEqual((a["floor"][0], b["floor"][0]), (173, 173))
        self.assertEqual(a["floor"][5:7], [4471*256, 329*256])
        self.assertEqual(b["floor"][5:7], [4471*256, 329*256+192])
        self.assertEqual(item["fields"], dict(address=37, phase=0, x=0, y=37, vx=2, vy=2,
                                              targetX=0, targetY=0, cameraX=0))

    def test_reject_missing_wrong_owner_duplicate_and_moved_target(self):
        key = "order_57_69_legs"
        rows = self.samples[key]
        with self.assertRaisesRegex(ValueError, "Incomplete"):
            report._check(key, rows[6:])
        for column, value, error in ((1, 64, "order"), (3, 0x1428, "Duplicate"), (9, 4068, "camera")):
            trial = deepcopy(rows)
            trial[185*6+4][column] = value
            with self.assertRaisesRegex(ValueError, error):
                report._check(key, trial)

    def test_regenerate_from_measured_inputs(self):
        report.asm.verify(report.documents(self.samples, self.measured, self.hashes), report.DEST, False)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
    def test_replay_native_inputs_and_reservations(self):
        self.assertEqual(report.native(), self.samples)


if __name__ == "__main__":
    unittest.main()
