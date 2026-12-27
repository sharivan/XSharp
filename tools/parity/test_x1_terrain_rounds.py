"""First live burst and missile in X1 using the two original ship placements."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import M
import test_x1_bee_capacity as bee


SHOT = 0x1428
PLAYER = 0x0BA8


def _scan(p, t, end=0x80D2AD):
    bee._prepare(p, t)
    bee._segment(p, 0x80D24D, end, (0x849D07,))


def _contact(root, x, y, *, end=0x80D25A):
    """Supply a target on the first movement visit. Keep the original shot slot intact."""
    q = deepcopy(root)
    q.put(0xC32, 0)
    q.put(PLAYER+5, x, 2)
    q.put(PLAYER+8, y, 2)
    q.d = PLAYER
    q.p &= ~M
    q.run(0x8182FD, stop=(0x818302,))
    if q.word(PLAYER+32) != 0xA552:
        raise ValueError("Wrong target descriptor")
    _scan(q, 24, end=end)
    return q


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class BeeRounds(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")
        # Both copies precede selection, projectile allocation and the descriptor stores.
        cls.opening = [bee._opening(cls.image, clip) for clip in (0, 1)]

    def _initialized(self, clip, seed):
        p = deepcopy(self.opening[clip])
        p.put(0xBA6, seed, 2)
        t = 21 + clip*8
        _scan(p, t)
        missile = seed == 14
        self.assertEqual((p.byte(bee.ACTOR+1), p.word(SHOT)), (10 if missile else 8, 0))
        self.assertIn(0x82B9B0, p.trace)
        _scan(p, t+1)
        self.assertEqual((p.word(SHOT), p.word(SHOT+10), p.word(SHOT+32)),
                         (1, 0x0D0D if missile else 0x000D, 0))
        self.assertNotIn(0x828E72, p.trace)
        xy = p.word(SHOT+5), p.word(SHOT+8)
        _scan(p, t+2)
        self.assertEqual(p.pc, 0x80D2AD)
        self.assertEqual(xy, (p.word(SHOT+5), p.word(SHOT+8)))
        self.assertEqual((p.byte(SHOT+1), p.word(SHOT+32)),
                         (6, 0xC14B) if missile else (2, 0xC141))
        self.assertIn(0x828ED7 if missile else 0x828EAA, p.trace)
        self.assertNotIn(0x828EFA, p.trace)
        return p

    def test_burst_word_to_terrain_on_the_first_movement_pass(self):
        for clip, x, y, land in ((0, 2752, 357, 366), (1, 3392, 388, 398)):
            p = self._initialized(clip, 0)
            self.assertEqual((p.word(SHOT+5), p.word(SHOT+8)), (x, y))
            self.assertEqual((p.word(SHOT+26), p.word(SHOT+28)), (0xF4B8, 0xF4B8))
            t = 24+8*clip
            with bee.Reads(p, 0x86C141, 0x86C14B) as reads:
                _scan(p, t)
            self.assertEqual(p.pc, 0x80D2AD)
            self.assertEqual({addr for _, addr in reads}, set(range(0x86C146, 0x86C14B)))
            order = [p.trace.index(pc) for pc in (0x828EFA, 0x828EFE, 0x849B03, 0x828F02,
                                                   0x8491BE, 0x8492CA, 0x8492E9, 0x8492FD, 0x849261)]
            self.assertEqual(order, sorted(order))
            self.assertEqual((p.word(SHOT+34), p.word(SHOT+36)), (x, y))
            self.assertEqual((p.byte(SHOT+43), p.byte(SHOT+45), p.byte(SHOT+46)), (6, 0x34, 0x34))
            for i in range(7):
                if i:
                    _scan(p, t+i)
                self.assertEqual((p.word(SHOT), p.word(SHOT+5), p.byte(SHOT+4),
                                  p.word(SHOT+8), p.byte(SHOT+7)), (0x401, x+1, 184, land, 72))
            _scan(p, t+7)
            self.assertEqual(p.word(SHOT), 0)
            self.assertIn(0x8283A3, p.trace)

    def test_player_pass_before_terrain_and_before_the_ship(self):
        p = self._initialized(0, 0)
        for x, y, hit in ((2732, 365, False), (2733, 365, True), (2755, 365, True), (2756, 365, False),
                          (2744, 345, False), (2744, 346, True), (2744, 384, True), (2744, 385, False)):
            q = _contact(p, x, y)
            self.assertEqual(q.pc, 0x849D07 if hit else 0x80D25A)
            self.assertEqual((q.word(SHOT+5), q.word(SHOT+8)), (2740, 368) if hit else (2753, 366))
            self.assertEqual(0x828F02 in q.trace, not hit)
            self.assertIn(0x849C80, q.trace)
        # One pixel past the projectile's inclusive right edge reaches the
        # body on the same sweep, after the projectile resolves the floor.
        q = _contact(p, 2756, 365, end=0x80D2AD)
        self.assertEqual((q.pc, q.d, q.trace.count(0x849C0E)), (0x849D07, bee.ACTOR, 2))
        self.assertIn(0x828F02, q.trace)

    def test_missile_uses_a_distinct_store_and_no_terrain_in_acceleration(self):
        p = self._initialized(0, 14)
        self.assertEqual((p.word(SHOT+5), p.word(SHOT+8)), (2780, 340))
        q = _contact(p, 2777, 340)
        self.assertEqual((q.pc, q.d), (0x849D07, SHOT))
        self.assertEqual((q.word(SHOT+5), q.byte(SHOT+4), q.word(SHOT+8)), (2777, 224, 340))
        for t in range(24, 36):
            _scan(p, t, 0x80D25A)
            self.assertEqual(p.pc, 0x80D25A)
            self.assertEqual(p.trace.count(0x849B43), 2)
            self.assertNotIn(0x8491BE, p.trace)
            self.assertNotIn(0x8492BB, p.trace)


if __name__ == "__main__":
    unittest.main()
