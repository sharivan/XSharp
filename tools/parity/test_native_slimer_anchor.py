"""Recorded Slimer anchor comparison and optional native controller replay."""
from copy import deepcopy
import csv
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_slimer_anchor as report
import native_visit_reports as visits


class SlimerAnchorComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.measured, cls.hashes = visits.recorded(report.DEST, report.CASES)
        cls.samples = {k: [] for k in report.CASES}
        with (report.DEST / "native.csv").open(encoding="utf-8", newline="") as f:
            rows = csv.reader(f)
            if next(rows) != ["case", *report.COLUMNS]:
                raise ValueError("Unexpected Slimer anchor record header")
            for key, *values in rows:
                cls.samples[key].append(list(map(int, values)))
        cls.result = report.analyze(cls.samples, cls.measured)

    def test_controller_and_anchor_are_distinct(self):
        live, anchored = (self.result[k] for k in report.CASES)
        self.assertEqual(live["body"], dict(count=1, first=25, last=25))
        self.assertEqual(live["background"], dict(count=275, first=26, last=300))
        self.assertEqual(live["contact"], dict(count=138, first=26, last=163))
        self.assertEqual(live["fields"]["bgVisible"], 0)
        self.assertEqual(anchored["body"], live["body"])
        self.assertEqual(anchored["contact"], live["contact"])
        self.assertEqual(anchored["background"]["count"], 0)
        self.assertEqual(self.measured["slimer_live"][25][8:10], [256, 1024])
        self.assertEqual(self.measured["slimer_anchor"][25][8:10], [-247, 1048])
        self.assertEqual(self.measured["slimer_anchor"][287][8:10], [-57, 1048])
        self.assertEqual(self.measured["slimer_anchor"][196][8:10], [-56, 1049])

    def test_reject_unpaired_camera_and_extra_diagnostic_changes(self):
        with self.assertRaisesRegex(ValueError, "scenario"):
            report.analyze(self.samples, {})
        with self.assertRaisesRegex(ValueError, "visits"):
            report._check(self.samples["slimer_live"][1:])
        for i, value, text in ((1, 3000, "Unpaired"), (2, 2900, "Discontinuous"),
                               (6, 3199, "another output"), (8, -249, "post-camera"),
                               (10, 2, "visibility"), (9, 65535, "pixel")):
            modified = deepcopy(self.measured)
            modified["slimer_anchor"][25][i] = value
            with self.assertRaisesRegex(ValueError, text):
                report.analyze(self.samples, modified)
        native = deepcopy(self.samples)
        native["slimer_anchor"][25][8] = -249
        with self.assertRaisesRegex(ValueError, "histories"):
            report.analyze(native, self.measured)

    def test_regenerate_from_measured_inputs(self):
        report.asm.verify(report.documents(self.samples, self.measured, self.hashes), report.DEST, False)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
    def test_replay_native_visits(self):
        self.assertEqual(report.native(), self.samples)


if __name__ == "__main__":
    unittest.main()
