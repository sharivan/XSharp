"""Regression boundaries for the X2 blade lifetime and retained fractions."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_blade_reuse as study


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2BladeReuseComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.samples = study.native()
        cls.records, cls.hashes = study.visits.recorded(study.DEST, study.CASES)

    def test_single_speed_selection_changes_heading_and_retirement(self):
        docs = study.documents(self.samples, self.records, self.hashes)
        study.asm.verify(docs, study.DEST)
        native = self.samples["blade2-single"]
        managed = self.records["blade2-single"]
        self.assertEqual(study.boundaries(native), (1280, 33, 37))
        self.assertEqual(study.boundaries(managed), (641, 55, 64))
        self.assertEqual(native[:7], managed[:7])
        self.assertEqual(native[7][:-1], managed[7][:-1])
        self.assertEqual((native[8][2:4], managed[8][2:4]), ([1519042, 225047], [1519574, 224698]))
        self.assertEqual(native, self.records["blade2-threshold"])

    def test_two_retained_vertical_fractions_change_integer_height_and_the_visibility_boundary(self):
        report = study.analyze(self.samples, self.records)
        self.assertEqual(report["blade2-impact"]["different"], {"visible": [50]})
        for i in range(5):
            for control in ("clean", "supplied"):
                self.assertEqual(report[f"blade2-{control}-{i}"]["different"], {})
            case = report[f"blade2-reused-{i}"]
            if i in (0, 2):
                self.assertEqual(case["different"]["visible"], [8])
                self.assertEqual(case["integerPosition"], list(range(2, 17, 2)))
                self.assertEqual(case["different"]["y"], list(range(1, 17)))
                self.assertEqual(case["different"].get("x", []), list(range(1, 17)) if i == 0 else [])
            else:
                self.assertEqual(case["different"], {})

    def test_malformed_visits_and_partial_trials_are_rejected(self):
        for mutation in ("missing", "order", "state", "display", "type"):
            with self.subTest(mutation=mutation), self.assertRaises(ValueError):
                rows = deepcopy(self.records)
                if mutation == "missing":
                    rows.pop("blade2-threshold")
                else:
                    column, value = {"order": (0, 1), "state": (1, 3), "display": (6, 2), "type": (2, True)}[mutation]
                    rows["blade2-impact"][3][column] = value
                study.analyze(self.samples, rows)


if __name__ == "__main__":
    unittest.main()
