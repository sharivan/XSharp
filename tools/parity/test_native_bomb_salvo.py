"""Recorded carrier timing, with an optional ROM replay for the original dispatcher."""
from copy import deepcopy
import csv
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_bomb_salvo as report
import native_visit_reports as visits


class BombSalvo(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.managed, cls.hashes = visits.recorded(report.DEST, report.CASES)
        cls.samples = {k: [] for k in report.CASES}
        with (report.DEST / "native.csv").open(encoding="utf-8", newline="") as f:
            rows = csv.reader(f)
            if next(rows) != ["case", *report.COLUMNS]:
                raise ValueError("Unexpected native record header")
            for name, *values in rows:
                cls.samples[name].append(list(map(int, values)))
        cls.outcomes = report.analyze(cls.samples, cls.managed)

    def test_reference_and_explicit_clear_change_only_the_third_bomb_position(self):
        for group in (self.samples, self.managed):
            original, clean = group["bomb_256"], group["bomb_256_clean"]
            self.assertEqual(original[187*4+3], [187, 2, 0x1468, 0, 1044352, 75968, -384, 2880, 0x1468])
            self.assertEqual(clean[187*4+3], [187, 2, 0x1468, 0, 1044224, 75776, -384, 2880, 0x1468])
            for a, b in zip(original, clean):
                if a[1] != 2 or a[0] < 187:
                    self.assertEqual(a, b)
                else:
                    self.assertEqual(a[:4] + a[6:], b[:4] + b[6:])
                    self.assertEqual((a[4] - b[4], a[5] - b[5]), (128, 192))

    def test_reference_and_adjacent_exit_controls(self):
        for top, exit_age in ((240, 183), (255, 184), (256, 185), (267, 186),
                              (278, 186), (279, 187), (290, 187), (291, 188)):
            result = self.outcomes[f"bomb_{top}"]
            self.assertEqual((result["native"]["secondExit"], result["managed"]["secondExit"]),
                             (exit_age, exit_age))
            self.assertEqual(result["native"]["thirdRequest"][2], 0x1468 if exit_age <= 187 else 0x14A8)
            self.assertEqual(result["managed"]["thirdRequest"][2], 0x1468 if exit_age < 187 else 0x14A8)
        self.assertEqual({k for k, item in self.outcomes.items() if item["differentRows"]},
                         {"bomb_279", "bomb_290"})

    def test_same_visit_exit_changes_address_and_half_pixel_until_blast(self):
        for key in ("bomb_279", "bomb_290"):
            change = self.outcomes[key]
            self.assertEqual((change["differentRows"], change["firstDifference"], change["lastDifference"],
                              change["changedOrdinals"]), (108, 187, 294, [2]))
            self.assertEqual(change["fields"], dict(slot=108, phase=0, x=108, y=0, vx=1, vy=1, heldSlot=108))
            native, managed = change["native"], change["managed"]
            self.assertEqual(native["thirdRequest"][6:8], [-384, 3008])
            self.assertEqual(managed["thirdRequest"][6:8], [0, 0])
            for record, fraction in ((native, 128), (managed, 0)):
                self.assertEqual(record["thirdFirstVisit"][6:8], [-768, 0])
                self.assertEqual(record["wall"][0], 214)
                self.assertEqual(record["wall"][4:8], [4004*256 + fraction, 383*256 + 192, -768, 1664])
                self.assertEqual(record["thirdEnd"][3], 8)
        self.assertEqual(self.managed["bomb_279_early"], self.samples["bomb_279"])

    def test_report_detects_ambiguous_pool_ownership_and_dropped_samples(self):
        rows = deepcopy(self.samples["bomb_256"])
        first, second = rows[140*4+1], rows[140*4+2]
        second[2] = second[8] = first[2]
        with self.assertRaisesRegex(ValueError, "same address"):
            report._check(rows)
        with self.assertRaisesRegex(ValueError, "four rows"):
            report._check(rows[:-1])
        with self.assertRaisesRegex(ValueError, "scenarios"):
            report.analyze({"bomb_256": rows}, self.managed)

    def test_reconstruct_report_from_the_recorded_inputs(self):
        report.asm.verify(report.documents(self.samples, self.managed, self.hashes), report.DEST, False)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
    def test_original_projectile_before_carrier_pass_matches_every_native_visit(self):
        self.assertEqual(report.native(), self.samples)


if __name__ == "__main__":
    unittest.main()
