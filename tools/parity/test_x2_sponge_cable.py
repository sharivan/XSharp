"""B209/B210. Both facings, timer and terrain turnaround, and slot retirement."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_sponge_cable as wire


class SpongeCable(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rows = wire.read()

    def test_two_rooms_two_directions(self):
        self.assertEqual(wire.render(self.rows), wire.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        self.assertEqual(wire.sha256(wire.ledger(self.rows).encode()).hexdigest(),
                         "064f7586b63fa5abc8bdb6d2986aa0d475f35d49d3b3c368a6de08073c9966df")
        self.assertEqual(sum(t["tipDots"] for t in self.rows), 19032)
        self.assertEqual(sum(t["linkDots"] for t in self.rows), 33348)
        self.assertEqual(sum(t["delayedHoles"] > 0 for t in self.rows), 66)
        for right in range(2):
            for stage, last in ((2, [21, 23, 25, 27, 29, 31, 33, 35, 37, 39]),
                                (12, [18, None, 19, 21, 23, 25, 27, 29, 31, 33])):
                rows = [r for r in self.rows if (r["stage"], r["right"]) == (stage, right)]
                self.assertEqual([max((r["n"] for r in rows if r["visibleLinks"] & (1 << i)), default=None)
                                  for i in range(10)], last)

    def test_archived_substitution(self):
        native, managed = wire.archive()
        self.assertEqual(native[21], managed[21])
        self.assertEqual(native[22][3:], [x+7 for x in managed[22][3:]])
        self.assertEqual(native[24][-1], 77)
        self.assertEqual(managed[24][-1], 56)
        self.assertEqual([r["managedHoles"] for r in self.rows[22:25]], [0, 6, 13])
        self.assertEqual([r["managedAhead"] for r in self.rows[22:25]], [0, 0, 5])
        self.assertEqual(max(r["managedAhead"] for r in self.rows), 103)
        self.assertEqual(sum(r["managedHoles"] for r in self.rows if r["managedHoles"] >= 0), 256)

    def test_negative_controls(self):
        for n, key, result in ((19, "holesUpper", "discontinuity"), (3, "delayedHoles", "delayed"),
                               (41, "liveLinks", "retirement"), (42, "tipDots", "tip submission"),
                               (25, "managedChanges", "Managed projection"), (16, "x9", "mirror position")):
            rows = deepcopy(self.rows)
            rows[n][key] += 1
            with self.subTest(n=n, key=key), self.assertRaisesRegex(ValueError, result):
                wire.verify(rows)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Private X2 USA image required")
    def test_scheduler_packer_cx4_and_opaque_edges(self):
        self.assertEqual(wire.study(wire.asm.load_game("X2")), self.rows)


if __name__ == "__main__":
    unittest.main()
