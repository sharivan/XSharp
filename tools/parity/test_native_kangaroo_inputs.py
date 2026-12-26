"""Landing decisions, signed dash displacement and sample integrity."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_kangaroo_inputs as ride


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Set X3 USA")
class RideControls(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.native = ride.native()
        cls.rows, cls.hashes = ride.visits.recorded(ride.DEST, ride.CASES)

    def test_both_controls_surround_the_unbuffered_jump_interval(self):
        trials, motion = ride.analyze(self.native, self.rows)
        self.assertEqual((len(trials), len(motion)), (24, 42))
        jumps = [r["visit"] for r in trials if r["input"] == 0x8000 and r["native"] == 8]
        self.assertEqual(jumps, [70])
        self.assertEqual([(edge, dx, dy) for edge, t, _, _, dx, dy, *_ in motion if t == 13],
                         [(0, 1024, -1299), (256, 2048, -1299), (512, 0, -1299)])
        ride.asm.verify(ride.documents(self.native, self.rows, self.hashes), ride.DEST)

    def test_compare_neither_missing_visits_nor_different_pre_input_paths(self):
        for change in (lambda r: r.pop("ride-55-0"), lambda r: r["ride-0-256"].pop(),
                       lambda r: r["ride-56-32768"][0].__setitem__(1, 6),
                       lambda r: r["ride-0-0"][4].__setitem__(2, False)):
            rows = deepcopy(self.rows)
            change(rows)
            with self.assertRaises(ValueError):
                ride.analyze(self.native, rows)

    def test_complete_agreement_is_valid(self):
        landing, motion = self.native
        rows = deepcopy(self.rows)
        for (t, edge), (action, _, dx) in landing.items():
            rows[f"ride-{t}-{edge}"][-1][1:3] = [action, dx]
        for (edge, t), (action, _, dx, dy) in motion.items():
            rows[f"ride-0-{edge}"][t-1][1:4] = [action, dx, dy]
        import json
        data = json.loads(ride.documents(self.native, rows, self.hashes)["comparison.json"])["outcomes"]
        self.assertEqual((data["landingActionDifferences"], data["dashXDiffs"], data["dashYDiffs"]), (0, 0, 0))


if __name__ == "__main__":
    unittest.main()
