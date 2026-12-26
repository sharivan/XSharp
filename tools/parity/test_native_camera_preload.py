"""Check chronological CPU allocations, package membership and the scanner recording."""
from collections import Counter
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_camera_preload as camera


class Identity(unittest.TestCase):
    def test_revision_is_checked_before_a_probe(self):
        with self.assertRaisesRegex(ValueError, "revision"):
            camera.native(bytes(256))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the pinned X1 USA image")
class CheckpointAdmission(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = camera.asm.load_game("X1")
        cls.inputs, cls.original = camera.native(cls.image)
        cls.measured = camera.read_managed(camera.DEST)
        cls.result = camera.compare(cls.image, cls.original, cls.measured)

    def test_fresh_scan_and_incremental_steps_have_distinct_contracts(self):
        self.assertEqual(len(self.result), 44)
        self.assertEqual(sum(len(row["rows"]) for row in self.result.values()), 146)
        self.assertEqual([k for k, row in self.result.items() if not row["packaged"]], ["00/2", "00/3", "05/2"])
        self.assertEqual(Counter(row["initialResult"] for row in self.result.values()),
                         {"same": 28, "order": 14, "membership": 2})
        self.assertEqual([k for k, row in self.result.items() if row["samePoolDifferences"]],
                         ["01/2", "02/1", "03/1", "04/1", "05/0", "07/1", "09/0", "09/1", "09/2", "0B/1"])
        self.assertEqual({i for row in self.result.values() for i in row["samePoolDifferences"]}, {2})
        self.assertTrue(all(r["eightIncrementalStepsMatch"] for r in self.result.values()))

    def test_non_monotone_stage_three_rows_change_the_controller_order(self):
        row = self.result["03/1"]
        self.assertEqual(row["fresh"], [147, 148, 151, 152, 153, 154, 155])
        self.assertEqual([(e["event"], e["slot"]) for e in row["rows"] if e["lane"] == 2],
                         [(151, "1D08"), (153, "1D18"), (154, "1D28"),
                          (148, "1D38"), (152, "1D48"), (155, "1D58")])

    def test_fixed_camera_and_forced_upper_strip_exercise_palette_crossing(self):
        row = self.result["01/2"]
        self.assertEqual(row["camera"], [7168, 512])
        self.assertEqual(row["setDifferences"], [
            dict(event=62, side="fresh", x=7200, y=496, relativeY=-16, lane=2, selector="17",
                 address="85:8793", fileOffset="028793")])
        self.assertEqual(camera.crossing(self.image, 1), [
            [7296, 0, 4, 0], [7199, 2, 3, 1], [7200, 0, 4, 1], [7199, 2, 3, 1]])

    def test_low_strip_claim_is_unique_and_preserves_both_object_crossings(self):
        row = self.result["04/1"]
        self.assertEqual(row["camera"], [4144, 256])
        self.assertEqual(row["setDifferences"], [
            dict(event=48, side="native", x=4188, y=523, relativeY=267, lane=2, selector="18",
                 address="85:9039", fileOffset="029039")])
        self.assertEqual((row["rows"][-1]["slot"], row["rows"][-1]["step"]), ("1D38", 8))
        self.assertEqual(camera.crossing(self.image, 4), [
            [256, 2, 2, 0], [522, 2, 2, 0], [523, 0, 5, 1], [522, 2, 2, 1]])

    def test_duplicate_or_missing_results_fail_and_timing_changes_are_detected(self):
        for value in (True, -1, 65536, 0):
            wrong = deepcopy(self.measured)
            wrong["01/0"][0].append(value)
            with self.assertRaisesRegex(ValueError, "Invalid event order"):
                camera.compare(self.image, self.original, wrong)
        wrong = deepcopy(self.measured)
        wrong["01/0"].pop()
        with self.assertRaisesRegex(ValueError, "eight incremental"):
            camera.compare(self.image, self.original, wrong)
        wrong = deepcopy(self.measured)
        wrong["01/0"][4].append(wrong["01/0"][5].pop())
        comparison = camera.compare(self.image, self.original, wrong)
        self.assertFalse(comparison["01/0"]["eightIncrementalStepsMatch"])
        self.assertEqual(comparison["01/0"]["initialResult"], "same")


if __name__ == "__main__":
    unittest.main()
