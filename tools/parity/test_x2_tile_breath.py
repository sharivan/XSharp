"""P04. Dry intervals, failed allocation and first displacement of X2's periodic breath."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe, C, Z

D = 0x09D8
GATE, RESULT = 0x08C12D, 0x08C141
SLOTS = tuple(range(0x1818, 0x1D18, 32))


def player(image, *, timer=59, wet=1, hp=18, right=False, x=432, y=775):
    q = Probe(image, db=6, d=D)
    for delta, value in ((0x27, hp), (0x70, wet), (0x71, timer), (0x68, 0x40), (0x69, 0x80 | 64*right)):
        q.put(D+delta, value)
    q.put(D+5, x, 2)
    q.put(D+8, y, 2)
    return q


def rising(q, slot):
    """Run the actual first visit through integration, before the material probe."""
    q.d = slot
    q.run(0x01EB6A, stop=(0x01EBD7,))
    return q.byte(slot+4)+256*q.word(slot+5), q.byte(slot+7)+256*q.word(slot+8)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2")
class TileBreath(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_dry_and_zero_hp_preserve_partial_count(self):
        q = player(self.image, timer=58)
        q.run(GATE)
        self.assertEqual(q.byte(D+0x71), 59)
        for wet, hp, branch in ((0, 18, 0x08C12F), (0, 0, 0x08C12F), (1, 0, 0x08C133)):
            q.put(D+0x70, wet)
            q.put(D+0x27, hp)
            q.run(GATE)
            self.assertEqual(q.trace[-3:], [branch, 0x08C16E, 0x08C170])
            self.assertFalse(q.writes)
            self.assertEqual((q.m, q.ix, q.byte(D+0x71)), (8, 8, 59))
        q.put(D+0x70, 128)
        q.put(D+0x27, 128)
        q.run(GATE)
        self.assertEqual((q.byte(D+0x71), q.word(SLOTS[0])), (0, 1))

    def test_byte_increment_wraps_before_unsigned_comparison(self):
        for start in (0, 35, 58, 59, 60, 127, 254, 255):
            q = player(self.image, timer=start)
            q.run(0x089499, stop=(0x08949C,))
            tick = (start+1) & 255
            self.assertEqual(0x00DA97 in q.trace, tick >= 60)
            self.assertEqual((q.m, q.ix, q.s), (8, 8, 0x1FF))
            self.assertEqual((q.byte(D+0x71), q.word(SLOTS[0])), (0, 1) if tick >= 60 else (tick, 0))

    def test_full_pool_restarts_at_one_when_the_last_slot_becomes_free(self):
        q = player(self.image)
        for i, s in enumerate(SLOTS):
            q.put(s, 1 << (8*(i % 2)), 2)
        q.run(GATE, stop=(RESULT,))
        self.assertEqual((q.m, q.ix, q.x, q.a & 255, q.p & Z), (8, 16, 0x1D18, 1, 0))
        self.assertEqual(q.trace.count(0x00DA9C), 40)
        q.run(RESULT)
        self.assertEqual(q.trace, [RESULT, 0x08C16A, 0x08C16C, 0x08C16E, 0x08C170])
        self.assertEqual((q.m, q.ix, q.byte(D+0x71)), (8, 8, 0))
        last = SLOTS[-1]
        q.put(last, 0, 2)
        for n in range(1, 60):
            q.run(GATE)
            self.assertNotIn(0x00DA97, q.trace)
            self.assertEqual((q.byte(D+0x71), q.word(last)), (n, 0))
        q.run(GATE, stop=(RESULT,))
        self.assertEqual((q.m, q.ix, q.x, q.p & Z), (8, 16, last, Z))
        self.assertEqual(q.trace.count(0x00DA9C), 40)
        q.run(RESULT)
        self.assertEqual((q.byte(D+0x71), q.word(last), q.word(last+10)), (0, 1, 0x030C))
        self.assertEqual((q.m, q.ix, q.x), (8, 8, last & 255))

    def test_coordinate_carry_uses_both_word_wrap_boundaries(self):
        for right in (False, True):
            delta = 7 if right else 0xFFF9
            for x in (0, 6, 7, 432, 0xFFF8, 0xFFF9, 0xFFFF):
                for y in (5, 6, 775):
                    q = player(self.image, right=right, x=x, y=y)
                    q.run(GATE, stop=(0x08C162,))
                    carry, result = divmod(x+delta, 65536)
                    self.assertEqual((q.m, q.ix, q.p & C), (16, 16, carry))
                    self.assertEqual(0x08C159 in q.trace, not right)
                    self.assertEqual(q.word(SLOTS[0]+5), result)
                    q.run(0x08C162)
                    self.assertEqual((q.m, q.ix), (8, 8))
                    self.assertEqual(q.word(SLOTS[0]+8), (y-6+carry) & 65535)

    def test_ordinary_allocation_retains_both_fractions_and_moves_immediately(self):
        for right in (False, True):
            for fx, fy in ((0, 0), (223, 63), (89, 64), (255, 255)):
                q = player(self.image, right=right)
                s = SLOTS[0]
                q.put(s+4, fx)
                q.put(s+7, fy)
                q.run(GATE)
                x, y = (439, 769) if right else (425, 770)
                self.assertEqual((q.word(s), q.word(s+10), q.word(s+5), q.word(s+8)), (1, 0x030C, x, y))
                self.assertEqual((q.byte(s+4), q.byte(s+7)), (fx, fy))
                self.assertEqual(rising(q, s), (256*x+fx, 256*y+fy-320))
                self.assertEqual((q.byte(s+1), q.word(s+26), q.word(s+28)), (1, 0, 320))
                self.assertIn(0x00D9AF, q.trace)
                self.assertNotIn(0x08C673, q.trace)


if __name__ == "__main__":
    unittest.main()
