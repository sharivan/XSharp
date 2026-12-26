"""Controlled X1 comparisons and invalid evidence checks."""
from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_boss_scatter as probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set X1 USA")
class BossScatterTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.native = probe.native()
        cls.rows, cls.hashes = probe.visits.recorded(probe.DEST, probe.CASES)

    def test_reproduce_reports(self):
        probe.asm.verify(probe.documents(self.native, self.rows, self.hashes), probe.DEST)

    def test_draws_precede_the_scatter_capacity_check(self):
        for free in range(3):
            with self.subTest(free=free):
                block = self.native[f"closing-3-{free}"]
                tick = block[133-131]
                self.assertEqual((tick[0], tick[1], tick[2], tick[4], tick[7]),
                                 (133, 136, 5 if free else 3, 0 if free else -1, 1 if free == 2 else -1))
                self.assertEqual(block[-2][:5], [313, 60, 3, 59894, -1])
                self.assertEqual(block[-2][7], 0 if free else -1)
                self.assertEqual(block[-1][2:5], [0, 0x1234, -1])
                self.assertEqual(block[-1][7], -1)
        self.assertEqual(sum(map(len, self.native.values())), 2208)

    def test_known_inputs_must_preserve_seed_range_capacity_and_clock(self):
        for change in (lambda r: r.pop("closing-1-0"), lambda r: r["closing-0-1"].pop(80),
                       lambda r: r["closing-3-2"][2].__setitem__(7, 2),
                       lambda r: r["closing-3-2"][2].__setitem__(3, 65536),
                       lambda r: r["closing-3-1"][2].__setitem__(1, 135),
                       lambda r: r["closing-2-2"][2].__setitem__(3, False)):
            rows = deepcopy(self.rows)
            change(rows)
            with self.assertRaises(ValueError):
                probe.analyze(self.native, rows)

    def test_duplicate_slot_and_complete_agreement(self):
        rows = {key: [row[:10] for row in block] for key, block in self.native.items()}
        docs = probe.documents(self.native, rows, self.hashes)
        self.assertEqual(json.loads(docs["comparison.json"])["outcomes"]["differences"], 0)
        rows["closing-3-2"][2][7] = 0
        with self.assertRaises(ValueError):
            probe.analyze(self.native, rows)


if __name__ == "__main__":
    unittest.main()
