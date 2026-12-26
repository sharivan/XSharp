"""Require complete comparisons while permitting a corrected launch schedule."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_kangaroo_release as kangaroo


class DrillRelease(unittest.TestCase):
    def setUp(self):
        self.rows, self.hashes = kangaroo.recorded()

    def test_missing_contact_case_or_skipped_visit_cannot_hide_a_delay(self):
        samples = deepcopy(self.rows[74])
        for invalid in ([], samples[:-1], samples[1:], samples[::-1], samples + samples):
            with self.assertRaises(ValueError):
                kangaroo.measure(invalid)
        samples[0][4] = True
        with self.assertRaises(ValueError):
            kangaroo.measure(samples)
        schedules = {k: kangaroo.measure(v) for k, v in self.rows.items()}
        del self.rows[72]
        with self.assertRaises(ValueError):
            kangaroo.report(schedules, self.rows, {})

    def test_no_launch_is_a_valid_observation_and_independent_of_recovery(self):
        for sample in self.rows[74]:
            sample[4] = 0
        schedules = {k: kangaroo.measure(v) for k, v in self.rows.items()}
        self.assertIsNone(schedules[74][0])
        cases = kangaroo.report(schedules, self.rows, {})["cases"]
        self.assertTrue(all(not row["changed"] for row in cases))
        self.rows[74][12][4] = 1
        row, = [r for r in kangaroo.report(schedules, self.rows, {})["cases"] if r["after"] == 74]
        self.assertEqual(row["changed"], ["launch"])
        self.assertEqual(row["managed"][0], 80)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Set X3 USA")
    def test_release_on_both_sides_of_the_contact_window(self):
        schedules = kangaroo.native(kangaroo.asm.load_game("X3"))
        for n in kangaroo.DAMAGE:
            self.assertEqual(schedules[n], (None if 70 <= n <= 74 else 75, 120 if n else 115, 137 if n else 132))
        self.assertEqual(set(self.hashes), set(kangaroo.FILES))
        kangaroo.asm.verify(kangaroo.documents(schedules, self.rows, self.hashes), kangaroo.DEST)


if __name__ == "__main__":
    unittest.main()
