"""Recorded carrier motion comparison and optional native controller replay."""
from copy import deepcopy
import csv
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_road_carrier_bound as report
import native_visit_reports as visits


class RoadCarrierComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.measured, cls.hashes = visits.recorded(report.DEST, report.CASES)
        cls.samples = {k: [] for k in report.CASES}
        with (report.DEST / "native.csv").open(encoding="utf-8", newline="") as f:
            rows = csv.reader(f)
            if next(rows) != ["case", *report.COLUMNS]:
                raise ValueError("Unexpected carrier motion record header")
            for key, *values in rows:
                cls.samples[key].append(list(map(int, values)))
        cls.result = report.analyze(cls.samples, cls.measured)

    def test_first_change_and_nonhorizontal_controls(self):
        item = self.result["carrier_flight"]
        self.assertEqual((item["rows"], item["differences"], item["firstAge"], item["lastAge"]),
                         (788, 330, 695, 1024))
        self.assertEqual({k: v for k, v in item["fields"].items() if v}, {"x": 330, "vx": 190, "emitX": 2})
        self.assertEqual(item["firstNative"][4:7], [7488*256 + 64, 319*256, 352])
        self.assertEqual(item["firstManaged"][4:7], [7487*256 + 224, 319*256, 0])
        self.assertEqual(item["deliveries"], [
            dict(age=489, native=[7206, 272], managed=[7206, 272]),
            dict(age=732, native=[7536, 271], managed=[7487, 271]),
            dict(age=979, native=[7743, 271], managed=[7487, 271])])

    def test_inside_outside_and_same_integer_ceiling(self):
        for name in ("lower_inside", "upper_inside"):
            self.assertEqual(self.result["carrier_" + name]["differences"], 0)
        for name, native_x, managed_x, vx in (
                ("lower_cross", 7040*256 + 160, 7040*256, 0),
                ("upper_cross", 7488*256 + 96, 7487*256 + 224, 352),
                ("upper_reduced", 7487*256 + 96, 7487*256 + 224, 0),
                ("upper_actual", 7743*256 + 96, 7487*256 + 224, 0)):
            item = self.result["carrier_" + name]
            self.assertEqual(item["firstNative"][4:7], [native_x, 320*256, vx])
            self.assertEqual(item["firstManaged"][4:7], [managed_x, 320*256, 0])

    def test_reject_incomplete_misordered_or_unpaired_samples(self):
        key = "carrier_flight"
        with self.assertRaisesRegex(ValueError, "Expected 788"):
            report._check(key, self.samples[key][1:])
        for age, index, value, text in ((237, 0, 238, "Invalid visit"),
                                        (366, 9, 3, "Missing turn"),
                                        (366, 10, 0, "Unpaired turn"),
                                        (488, 11, 1, "Unexpected delivery"),
                                        (489, 12, -1, "Missing delivery")):
            modified = deepcopy(self.measured)
            modified[key][age-237][index] = value
            with self.assertRaisesRegex(ValueError, text):
                report.analyze(self.samples, modified)

    def test_regenerate_from_measured_inputs(self):
        report.asm.verify(report.documents(self.samples, self.measured, self.hashes), report.DEST, False)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
    def test_replay_native_flight_and_bounds(self):
        self.assertEqual(report.native(), self.samples)


if __name__ == "__main__":
    unittest.main()
