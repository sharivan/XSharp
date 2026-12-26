"""Controlled X3 comparisons and invalid evidence checks."""
from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_ice_handoff as probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Set X3 USA")
class IceHandoffTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.native = probe.native()
        cls.rows, cls.hashes = probe.visits.recorded(probe.DEST, probe.CASES)

    def test_reproduce_reports(self):
        probe.asm.verify(probe.documents(self.native, self.rows, self.hashes), probe.DEST)

    def test_late_sample_separates_starting_and_prepared_motion(self):
        data = probe.analyze(self.native, self.rows)
        for key, case in data.items():
            cpu, cs = case["cpu"], case["managed"]
            direction = case["direction"]
            self.assertEqual((cpu["firstMove"], cs["firstMove"]), (1 if case["preSampled"] else 2, 1))
            self.assertEqual(cs["dx"][1], direction * 1016)
            self.assertEqual(cpu["dx"][1], direction * 1016 if case["preSampled"] else 0)
            self.assertEqual(case["differentVisits"]["vx"], [])
            self.assertEqual(case["differentVisits"]["vy"], [])
            self.assertEqual(len(self.native[direction, case["preSampled"]]), 14)

    def test_prepared_movements_and_internal_speeds(self):
        data = probe.analyze(self.native, self.rows)
        pos, neg = data["ice-1-1"], data["ice--1-1"]
        for k in ("x", "bottom", "dx", "dy"):
            self.assertFalse(pos["differentVisits"][k])
        self.assertEqual(pos["differentVisits"]["slope"], [1, 2, 3, 4, 5, 6])
        self.assertEqual(pos["cpu"]["dx"][6:9], [1016, 1001, 986])
        self.assertEqual(neg["differentVisits"]["x"], list(range(7, 14)))
        self.assertFalse(neg["differentVisits"]["bottom"])
        self.assertEqual(neg["cpu"]["dx"][6:9], [-1016, -1016, -999])
        self.assertEqual(neg["managed"]["dx"][6:9], [-1016, -1000, -984])

    def test_visit_zero_and_each_displacement_checked(self):
        for field, message in ((1, "initial position"), (5, "initial position"), (10, "left the floor")):
            changed = deepcopy(self.rows)
            changed["ice--1-0"][0][field] += 1 if field != 10 else -1
            with self.assertRaisesRegex(ValueError, message):
                probe.analyze(self.native, changed)
        changed = deepcopy(self.rows)
        changed["ice-1-1"][9][3] += 1
        with self.assertRaisesRegex(ValueError, "displacement"):
            probe.analyze(self.native, changed)
        changed = deepcopy(self.native)
        changed[1, True][1]["visit"] = 2
        with self.assertRaisesRegex(ValueError, "visit 1"):
            probe.analyze(changed, self.rows)


if __name__ == "__main__":
    unittest.main()
