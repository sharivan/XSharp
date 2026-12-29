"""X1 USA fortress armor and partner. The window bytes are supplied inputs."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import test_x1_bank83_riders as riders


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1")
class FortressWindowTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        riders.Bank83RidersTests.setUpClass()

    def test_only_first_entry_reloads_the_armor_at_the_scroll_bound(self):
        for progress in (0, 1):
            p = riders.Bank83RidersTests().fortress(progress)
            p.put(0x0C32, 1)
            p.put(0x1E4D, 2688, 2)
            p.put(0x1E50, 1280, 2)
            p.put(0x1E56, 2687, 2)
            riders.visit(p, 1, riders.ACTOR, requests=[])
            p.put(riders.ACTOR + 19, 2)
            p.put(riders.ACTOR + 23, 0x91)
            for t in (2, 3):
                if t == 3:
                    p.put(0x1E56, 2688, 2)
                riders.visit(p, t, riders.ACTOR, requests=[])
                expected = (8, 0x80) if t == 3 and not progress else (2, 0x91)
                self.assertEqual(expected, (p.byte(riders.ACTOR + 19), p.byte(riders.ACTOR + 23)), t)

    def test_armor_wait_and_companion_animation_have_independent_clocks(self):
        armor, partner = riders.ACTOR, riders.ACTOR + 64
        for progress in (0, 1):
            p = riders.Bank83RidersTests().fortress(progress)
            p.put(0x0C32, 1)  # No player body pass.
            for addr, value in ((0x1E4D, 2688), (0x1E50, 1280), (0x1E56, 2687),
                                (0x0BAD, 2777), (0x0BB0, 1423)):
                p.put(addr, value, 2)
            p.put(partner + 4, 43)
            p.put(partner + 7, 111)
            requests = []
            release = 19 if not progress else 4
            for t in range(1, 21):
                if t == 3:
                    p.put(0x1E56, 2688, 2)
                if t in (5, 6, 18):
                    p.put(0x1F3C, {5: 3, 6: 5, 18: 4}[t])
                if t == 19:
                    p.put(0x1F2C, 0)
                if t == 20:
                    p.put(0x1F40, 1)
                # Stop advancing the armor before its first combat decision.
                if t <= release:
                    riders.visit(p, t, armor, requests=requests)
                    self.assertEqual((0x52, 0x80, 8, 0xC632),
                                     (p.byte(armor + 22), p.byte(armor + 23),
                                      p.byte(armor + 19), p.word(armor + 20)), t)
                    self.assertEqual(4 if t < release else 0, p.byte(armor + 48), t)
                self.assertEqual(0x0866, p.word(partner + 10), t)
                riders.visit(p, t, partner, requests=requests)
                self.assertEqual((43, 111), (p.byte(partner + 4), p.byte(partner + 7)))
                if t == 1:
                    continue
                self.assertEqual((2912, 1422), (p.word(partner + 5), p.word(partner + 8)))
                if progress or t >= 18:
                    image, remaining = 32, 5
                else:
                    elapsed = max(0, t - 5)
                    image = 33 if 6 <= elapsed < 12 else 32
                    remaining = 6 - elapsed % 6
                self.assertEqual((image, remaining), (p.byte(partner + 23), p.byte(partner + 19)), t)
                self.assertEqual(0xC92F if image == 32 else 0xC932, p.word(partner + 20), t)
                self.assertEqual(10 if t == 20 else 8, p.byte(partner + 2), t)
            self.assertEqual([(release, 30)], requests)


if __name__ == "__main__":
    unittest.main()
