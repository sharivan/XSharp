"""X2 USA. Moth gate requests and the two ordered scroll comparisons."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the US X2 image")
class MothCorridorBounds(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def corridor(self):
        cpu = Probe(self.image, db=2, d=0x1D18)
        cpu.put(0x1FAD, 1)
        # Initialize both effective and requested bounds to one viewport.
        for address, word in (
            (0x1E5D, 4864), (0x1E60, 1792), (0x1E62, 2), (0x1E64, 8),
            (0x1E66, 4864), (0x1E68, 4864), (0x1E6A, 1792), (0x1E6C, 1792),
            (0x1E6E, 4864), (0x1E70, 4864), (0x1E78, 1792), (0x1E7E, 1792),
            (0x1E84, 128), (0x1E86, 128),
        ):
            cpu.put(address, word, 2)
        return cpu

    @staticmethod
    def request(cpu, subtype, x, y):
        cpu.d, cpu.db = 0x1D18, 2
        cpu._status(0x30)
        cpu.put(0x1D23, subtype)
        cpu.put(0x09DD, x, 2)
        cpu.put(0x09E0, y, 2)
        cpu.run(0x02EB33, stop={0x02EB96})
        return tuple(cpu.word(a) for a in (0x1E6E, 0x1E70, 0x1E78, 0x1E7E))

    @staticmethod
    def follow(cpu):
        cpu.d, cpu.db = 0x1E58, 0
        cpu._status(0)
        cpu.run(0x00E166)
        cpu.run(0x00E08F)
        return tuple(cpu.word(a) for a in (0x1E66, 0x1E68, 0x1E5D))

    def test_half_open_trigger_and_ordered_clamp(self):
        for x, y, active in (
            (4975, 1967, False), (4976, 1967, True), (5007, 1967, True),
            (5008, 1967, False), (4992, 1919, False), (4992, 1920, True),
            (4992, 1983, True), (4992, 1984, False),
        ):
            with self.subTest(x=x, y=y):
                cpu = self.corridor()
                self.assertEqual(self.request(cpu, 24, x, y),
                                 (4864, 4608 if active else 4864, 1792, 1792))
                for _ in range(3):
                    self.assertEqual(self.follow(cpu), (4864, 4862 if active else 4864, 4864))
                    self.assertEqual(cpu.word(0x09DD), x)

    def test_next_lock_changes_only_the_near_word(self):
        for prior in (False, True):
            with self.subTest(prior=prior):
                cpu = self.corridor()
                if prior:
                    self.request(cpu, 24, 4976, 1967)
                    self.follow(cpu)
                self.assertEqual(self.request(cpu, 28, 5104, 1967),
                                 (5120, 4608 if prior else 4864, 1792, 1792))
                for step in range(1, 4):
                    left = 4864 + 2 * step
                    self.assertEqual(self.follow(cpu), (left, left - 4 if prior else 4864, left))


if __name__ == "__main__":
    unittest.main()
