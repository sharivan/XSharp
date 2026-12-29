"""X3 USA. Vary a single contact on the first rest after Mac lands.

The body runs in the enemy dispatcher. Projectiles use the earlier
$00:D9B1 pass, so the first admitted shot cannot move in that same pass.
"""

from copy import deepcopy
import os
import unittest

from test_x3_mac_battle import MAC, PLAYER, fight, turn
from test_x3_vile_defeat import overlap


SHOT = 0x1318


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Private X3 USA image required")
class MacContact(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.landed = fight()
        for tick in range(46):
            turn(cls.landed, tick)

    def test_ordinary_hit_and_flash(self):
        p = deepcopy(self.landed)
        overlap(p, MAC, 0, hp=32, clock=46)
        self.assertIn(0x08BB79, p.trace)
        self.assertEqual((p.byte(MAC + 39), p.byte(MAC + 40), p.byte(MAC + 55)), (0x9D, 1, 60))
        p.put(0x10D8, 0, 2)
        for i in range(1, 61):
            turn(p, 46 + i)
            self.assertEqual((p.byte(MAC + 39), p.byte(MAC + 40), p.byte(MAC + 55)),
                             (29, 1 if i < 60 else 3, 60 - i))

    def test_lethal_hit_keeps_the_link_during_the_destruction_pass(self):
        p = deepcopy(self.landed)
        overlap(p, MAC, 0, hp=1, clock=46)
        self.assertIn(0x08BB8E, p.trace)
        self.assertEqual((p.byte(MAC + 1), p.byte(MAC + 2)), (4, 0))
        p.put(0x10D8, 0, 2)
        for i in range(1, 181):
            turn(p, 46 + i)
            self.assertIn(0x04D6FB, p.trace)
            self.assertEqual((p.word(MAC), p.byte(MAC + 2), p.byte(MAC + 0x34), p.byte(MAC + 23) & 127),
                             (0x401, 2 if i < 180 else 4, 180 - i, 21))
        turn(p, 227)
        self.assertEqual(p.word(MAC), 0)

    def test_first_shot_takes_the_direct_path_and_later_shots_consult_retained_health(self):
        for kind, retained, protection, damage in (
                (0, 0, 0, 2), (0, 0, 5, 2), (0, 1, 0, 2),
                (1, 0, 0, 0), (1, 1, 0, 2), (1, 1, 5, 0)):
            with self.subTest(kind=kind, retained=retained, protection=protection):
                p = deepcopy(self.landed)
                p.put(MAC + 2, 6)
                p.put(MAC + 3, 8 if kind == 0 else 16)
                if kind:
                    p.put(MAC + 0x34, 1)
                    p.put(MAC + 0x35, 2)
                p.put(SHOT + 39, retained)
                p.d = 0
                p.run(0x00DCC0, stop=(0x00DCCF,), limit=6000)
                self.assertEqual((p.word(SHOT + 10), p.byte(SHOT + 39), p.byte(SHOT + 40)),
                                 (0x1C + kind * 256, retained, 3))
                p.put(PLAYER + 5, p.word(SHOT + 5) - 8, 2)
                p.put(PLAYER + 8, p.word(SHOT + 8), 2)
                p.put(PLAYER + 0x8A, protection)
                for tick in range(3):
                    p.d = 0
                    p.run(0x00D9B1, stop=(0x00D9BE,), limit=6000)
                    if tick == 0:
                        self.assertEqual((p.word(SHOT + 32), p.byte(SHOT + 23) & 127), (0xD4C7, 19 + kind))
                    if tick == 1:
                        self.assertEqual(0x04D062 in p.trace, kind == 0)
                        self.assertEqual(0x04CB31 in p.trace, kind == 1)
                        self.assertEqual(0x04CD6A in p.trace, bool(damage))
                        self.assertEqual((p.byte(PLAYER + 39) & 127, p.byte(PLAYER + 0x8A)),
                                         (28 - damage, protection + int(bool(damage))))
                self.assertEqual(p.word(SHOT), 0x201 if kind else 0)


if __name__ == "__main__":
    unittest.main()
