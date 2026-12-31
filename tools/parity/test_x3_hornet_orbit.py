"""X3 USA. Full masked orbit and dispatch controls."""
from collections import Counter
from itertools import product
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x3_hornet_orbit as h


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "X3 USA required")
class HornetOrbit(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = h.asm.load_game("X3")

    def test_every_input_phase_wraps_and_preserves_both_fractions(self):
        signals = {}
        for tracking, reverse, clock in product((0, 1), repeat=3):
            outputs = [h.flight(self.image, tracking, reverse, clock, i) for i in range(256)]
            self.assertEqual({v[0] for v in outputs}, set(range(256)))
            self.assertEqual({(x & 255, y & 255) for _, x, y in outputs}, {(101, 229)})
            vector = {i: (x, y) for i, x, y in outputs}
            self.assertEqual([vector[i][1] for i in range(128)], [vector[i][1] for i in range(128, 256)])
            if signals:
                self.assertEqual(vector, signals)
            signals = vector
            self.assertEqual(outputs[0][0], (2 - clock if tracking else clock - 2 if reverse else 1) & 255)

    def test_dispatch_keeps_zero_and_finished_counts_distinct(self):
        cases = {key: h.dispatch(self.image, *key) for key in product(h.FLAGS, h.CAPACITY, (0, 1))}
        self.assertEqual(Counter(r[0] for r in cases.values()), {8: 2, 10: 16, 12: 30})
        for flags in (64, 128, 192):
            for free in (0, 1):
                self.assertEqual(cases[flags, 0, free], (12, 0, 0, 0, 0))
                self.assertEqual(cases[flags, 132, free], (12, 132, 0, 0, 0))
                self.assertEqual(cases[flags, 4, free], (10, 4 - free, 1, free, 131 * free))
                self.assertEqual(cases[0, 0, free], (8, 0, 0, 0, 0))
        self.assertEqual(cases[0, 132, 1], (10, 131, 1, 1, 131))
