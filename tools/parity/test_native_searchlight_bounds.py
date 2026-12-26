"""Controlled X2 comparisons and invalid evidence checks."""
from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_searchlight_bounds as probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set X2 USA")
class SearchlightBoundsTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.native = probe.native()
        cls.rows, cls.hashes = probe.visits.recorded(probe.DEST, probe.CASES)

    def test_reproduce_reports(self):
        probe.asm.verify(probe.documents(self.native, self.rows, self.hashes), probe.DEST)

    def test_gate_changes_command_as_well_as_cue_eligibility(self):
        report = probe.analyze(self.native, self.rows)
        self.assertEqual(len(report), 20)
        self.assertEqual(sum(bool(row["differing"]) for row in report), 8)
        for row in report:
            x, y = row["screen"]
            admitted = 1 <= x <= 256 and 1 <= y <= 224
            left = row["case"] == "search-1"
            self.assertEqual(row["aim"], admitted)
            self.assertEqual(row["cpu"][2], 115 if admitted else 0)
            self.assertEqual(row["managed"][2], row["cpu"][2])
            if admitted:
                self.assertEqual(row["cpu"], [4, 64, 115, 224 if left else 32, -2 if left else 2])
                self.assertFalse(row["differing"])
            else:
                self.assertEqual(row["cpu"], [2, -1, 0, 32 if left else 223, -1])
                self.assertEqual(row["managed"], [4, 64, 0, 224 if left else 32, -2 if left else 2])
                self.assertEqual(row["differing"], ["phase", "command", "heading", "turn"])

    def test_different_camera_or_sweep_cannot_form_a_pair(self):
        changed = deepcopy(self.rows)
        changed["search-0"][1][1] += 1
        with self.assertRaisesRegex(ValueError, "camera coordinate"):
            probe.analyze(self.native, changed)
        native = deepcopy(self.native)
        del native["search-1"][1, 1]
        with self.assertRaisesRegex(ValueError, "boundary set"):
            probe.analyze(native, self.rows)

    def test_no_fresh_observation_when_reading_recorded_rows(self):
        docs = probe.documents(self.native, self.rows, self.hashes)
        self.assertEqual(json.loads(docs["comparison.json"])["inputs"], self.hashes)
        self.assertEqual(len(docs["native.csv"].splitlines()), 21)
        self.assertEqual(len(docs["managed.csv"].splitlines()), 20)


if __name__ == "__main__":
    unittest.main()
