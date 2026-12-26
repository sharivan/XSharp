"""Verify X3 stage 10 package admission and historical .NET controls."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_wall_admission as probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class MovingWallAdmission(unittest.TestCase):
    def setUp(self):
        self.observed, self.hashes = probe.visits.recorded(probe.DEST, probe.CASES)

    def test_original_and_exported_rows_reach_the_expected_actor_initializers(self):
        native = probe.native()
        self.assertEqual(native["marker31"], [[31, 24, 128, 2272, 1968, 0x07C43F, 1, 2, 2272, 1960, 18, 4]])
        self.assertEqual(native["marker32"], [[32, 56, 0, 2360, 1727, 0x05BBE6, 1, 2, 2360, 1727, 5, 14]])
        probe.asm.verify(probe.documents(native, self.observed, self.hashes), probe.DEST)

    def test_recorded_sandbox_accepts_the_control_and_lacks_the_wall_factory(self):
        for row in self.observed.values():
            self.assertEqual(row[0][probe.MANAGED.index("enabled")], 1)
        self.assertEqual(self.observed["marker31"][0][6:], [1, 2, 1, 1, 1, 1])
        self.assertEqual(self.observed["marker32"][0][6:], [0, 0, 0, 0, 0, 0])

    def test_reject_swapped_subtype_and_impossible_counts(self):
        native = probe.native()
        for field, value in (("subtype", 128), ("registered", 2), ("head", 1)):
            bad = deepcopy(self.observed)
            bad["marker32"][0][probe.MANAGED.index(field)] = value
            with self.assertRaises(ValueError):
                probe.analyze(native, bad)
        bad = dict(self.observed)
        del bad["marker31"]
        with self.assertRaises(ValueError):
            probe.analyze(native, bad)


if __name__ == "__main__":
    unittest.main()
