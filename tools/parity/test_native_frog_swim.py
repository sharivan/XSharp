"""Controlled X3 comparisons and invalid evidence checks."""
from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_frog_swim as probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Set X3 USA")
class FrogSwimTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.native = probe.native()
        cls.rows, cls.hashes = probe.visits.recorded(probe.DEST, probe.CASES)

    def test_reproduce_reports(self):
        probe.asm.verify(probe.documents(self.native, self.rows, self.hashes), probe.DEST)

    def test_pulse_eligibility_and_stored_acceleration(self):
        controls, edges = probe.analyze(self.native, self.rows)
        self.assertEqual([r[0] for r in edges if r[1]], list(range(29, 45)))
        self.assertEqual([r["firstFall"][0] for r in controls], [46, 29])
        self.assertEqual(controls[1]["firstDry"][0], 8)
        self.assertEqual([r[6] for r in self.native["frog-6080-0"]], [32]*29+[64])
        for pulse in (29, 44):
            r = self.native[f"frog-384-{pulse}"]
            self.assertEqual(r[-1][2:4], r[-2][2:4])
            self.assertEqual((r[-1][5], r[-1][8:]), (-832, [4, 16, 1]))

    def test_reject_shifted_impulses_and_mixed_runs(self):
        for change in (lambda r: r.pop("frog-384-31"), lambda r: r["frog-6080-0"].pop(),
                       lambda r: r["frog-384-33"][-2].__setitem__(3, 1),
                       lambda r: r["frog-384-33"][-1].__setitem__(7, 2),
                       lambda r: r["frog-384-0"][8].__setitem__(10, 1)):
            rows = deepcopy(self.rows)
            change(rows)
            with self.assertRaises(ValueError):
                probe.analyze(self.native, rows)

    def test_accepted_fix_can_report_identical_motion_and_edges(self):
        docs = probe.documents(self.native, self.native, self.hashes)
        data = json.loads(docs["comparison.json"])["outcomes"]
        self.assertFalse(data["differentDecisions"])
        for row in data["controls"]:
            self.assertIsNone(row["firstYDifference"])
            self.assertIsNone(row["firstWindowDifferenceWhileSwimming"])
            self.assertIsNone(row["firstGravityDifferenceWhileSwimming"])


if __name__ == "__main__":
    unittest.main()
