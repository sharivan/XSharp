"""Check the first Sea Attacker damage request independently of ongoing overlap."""
from copy import deepcopy
import csv
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_sea_contact_timing as timing
import native_visit_reports as visits


class SeaContactTiming(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.observed, cls.hashes = visits.recorded(timing.DEST, timing.CASES)
        cls.samples = {str(k): [] for k in timing.sea.TARGETS}
        with (timing.DEST / "native.csv").open(encoding="utf-8", newline="") as f:
            rows = csv.reader(f)
            if next(rows) != ["rightThrough", *timing.COLUMNS]:
                raise ValueError("Unexpected sample columns")
            for name, *values in rows:
                cls.samples[name].append(list(map(int, values)))
        cls.results = timing.analyze(cls.samples, cls.observed)

    def test_first_overlap_and_callback_sequence(self):
        for key, expected in (("33", [147, 12, 147, 148, 148, 148, 149, 149, 2]),
                              ("34", [146, 14, 147, 147, 148, 148, 149, 149, 3]),
                              ("35", [146, 13, 146, 147, 147, 147, 148, 148, 2])):
            row = self.results[key]
            self.assertEqual([row[k] for k in ("cpuHit", "gap", "after", "candidate", "before",
                                               "start", "touching", "request", "delay")], expected)
            self.assertEqual([row[k] for k in ("nominal", "hp", "armorHP", "amount")], [2, 14, 15, 2])
            self.assertEqual(row["positionChanges"], [])
        rows = self.observed["sea_order_34_normal"]
        self.assertEqual([r[1:9] for r in rows[91:95]], [
            [1823, 1819, 632, 0, 0, 0, 0, 0], [1819, 1815, 632, 0, 1, 0, 0, 1],
            [1815, 1811, 632, 1, 1, 1, 0, 1], [1811, 1807, 632, 1, 1, 2, 2, 1]])

    def test_translation_and_single_visit_contacts(self):
        for key, row in self.results.items():
            self.assertTrue(row["sameWithShift"])
            self.assertEqual(row["withdrawalStart"], row["start"])
            self.assertEqual(row["withdrawalEnd"], row["start"] + 1)
            self.assertIsNone(row["withdrawalRequest"])
            out = self.observed[f"sea_order_{key}_withdraw"]
            stay = self.observed[f"sea_order_{key}_normal"]
            self.assertEqual([r[6] for r in out if r[6]], [1, 4])
            self.assertEqual([r[9] - p[9] for r, p in zip(out, stay)],
                             [0 if t <= row["start"] else 48 * 256 for t in range(55, 158)])
            self.assertFalse(any(r[7] for r in out))

    def test_missing_request_is_visible_and_order_matters(self):
        for column, wrong in ((0, 999), (6, 3), (7, -1), (8, 2)):
            trial = deepcopy(self.observed)
            trial["sea_order_34_normal"][91][column] = wrong
            with self.subTest(column=column), self.assertRaises(ValueError):
                timing.analyze(self.samples, trial)
        trial = deepcopy(self.observed)
        for row in trial["sea_order_34_normal"]:
            row[7] = 0
        out = timing.analyze(self.samples, trial)["34"]
        self.assertIsNone(out["request"])
        self.assertIsNone(out["delay"])
        self.assertFalse(out["sameWithShift"])

    def test_documents_rebuild_from_stored_samples(self):
        files = timing.documents(self.samples, self.observed, self.hashes)
        timing.asm.verify(files, timing.DEST, False)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the pinned X1 USA image")
    def test_first_contact_then_independent_debit(self):
        self.assertEqual(timing.native(), self.samples)


if __name__ == "__main__":
    unittest.main()
