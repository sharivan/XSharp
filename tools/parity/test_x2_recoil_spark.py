"""X2 player damage and the independent $0B/00 effect in the $1818 pool."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from test_x2_late_actor_steps import D, load_game, player


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the private X2 USA image")
class RecoilSpark(unittest.TestCase):
    def test_normal_and_body_recoil_use_different_effect_paths(self):
        image = load_game("X2")
        s = 0x1818
        for armor in (0, 1):
            p = player(image, 136, 175, armor, 0)
            p.put(D + 0x26, 2)
            p.run(0x08DBE4)
            for t in range(1, 24):
                for a in (0x09D3, 0xA4, *range(0xE8, 0xEE)):
                    p.put(a, 0)
                p.put(0x09CC, t)
                p.put(D + 0x37, 0)
                p.run(0x00CE73, limit=19000)
                with self.subTest(armor=armor, t=t):
                    active = not armor and 5 <= t <= 21
                    self.assertEqual(0x08C232 in p.trace, not armor and t == 5)
                    self.assertEqual(0x01EB5E in p.trace, not armor and t == 22)
                    self.assertEqual(p.byte(s), 0x81 if active else 0)
                    if not active:
                        continue
                    frame, elapsed = divmod(t - 5, 4)
                    self.assertEqual([p.byte(s + k) for k in
                                      (10, 11, 15, 17, 18, 19, 22, 23)],
                                     [11, 0, 128 if frame == 4 else 0, 66, 2,
                                      4 - elapsed, 96, 128 + frame])
                    self.assertEqual(p.word(s + 20), 0xD16E + 3 * frame)
                    for k in (5, 8):
                        self.assertEqual(p.word(s + k), p.word(D + k))
