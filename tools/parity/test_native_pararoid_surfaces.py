"""Controlled X2 comparisons and invalid evidence checks."""
from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_pararoid_surfaces as probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set X2 USA")
class PararoidSurfacesTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.native = probe.native()
        cls.rows, cls.hashes = probe.visits.recorded(probe.DEST, probe.CASES)

    def test_reproduce_reports(self):
        probe.asm.verify(probe.documents(self.native, self.rows, self.hashes), probe.DEST)

    def test_asymmetric_solid_cells(self):
        cases = probe.analyze(self.native, self.rows)
        self.assertEqual([r["native"][0] for r in cases], [4, 6, 4, 6, 6, 6, 8, 8])
        self.assertEqual([r["native"][1] for r in cases[:4]], [753984, 753984, 750144, 750144])
        self.assertEqual([r["native"][3:] for r in cases[4:]],
                         [[3030, 448, 0]]*2 + [[3030, 448, 60]]*2)

    def test_reject_missing_scenarios_shifted_frames_and_changed_prefixes(self):
        for change in (lambda r: r.pop("opening-2417-1"), lambda r: r["opening-2475-2"].pop(),
                       lambda r: r["opening-2417-2"][1].__setitem__(0, 2198),
                       lambda r: r["opening-2417-1"][0].__setitem__(4, 1),
                       lambda r: r["opening-2475-0"][-1].__setitem__(7, 256)):
            rows = deepcopy(self.rows)
            change(rows)
            with self.assertRaises(ValueError):
                probe.analyze(self.native, rows)
        rows = deepcopy(self.rows)
        for key in probe.CASES:
            rows[key][0][9] -= 1
        with self.assertRaisesRegex(ValueError, "measured opening"):
            probe.analyze(self.native, rows)

    def test_future_corner_implementation_may_agree(self):
        rows = deepcopy(self.rows)
        for key, (frame, mask) in zip(probe.CASES, probe.SCENARIOS, strict=True):
            cpu = self.native[frame][mask]
            r = rows[key][-1]
            r[1:4] = cpu[:3]
            if frame == 2417:
                r[9] = -cpu[4]
            else:
                r[7] = cpu[5]
        docs = probe.documents(self.native, rows, self.hashes)
        self.assertEqual(set(json.loads(docs["comparison.json"])["outcomes"]["differences"].values()), {0})


if __name__ == "__main__":
    unittest.main()
