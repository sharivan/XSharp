"""X2 USA. Check the $1D satellites from the subtype read through two table wraps."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, N, V, Z, Probe

CORE, BODY = 0x10D8, 0x1118
# Signed 8.8 words, expressed as integer pixels for these fourteen records.
HALF = ((-4, -1), (-6, -5), (-5, -9), (-3, -8), (-1, -10), (1, -5), (2, -4))
READS = {0x2AC31D, 0x2AC337, 0x2AC34A, 0x2AC438, 0x2AC443, 0x2AC44A, 0x2AC44F}


class Orbit(Probe):
    def _data(self, name, mode, arg, pc):
        if pc in READS:
            self.rows.append((pc, name, self._effective(mode, arg), self.db, self.m, self.ix, self.x))
        super()._data(name, mode, arg, pc)


def read(pc, address, index, m=8):
    return pc, "LDA", 0x060000 + address + index, 6, m, 8, index


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
class SatelliteMotion(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X2")

    def initial(self, child, facing):
        p = Orbit(self.image, d=BODY, db=6, y=0x6A)
        p.rows = []
        p.put(BODY+11, child)
        p.put(BODY+12, CORE, 2)
        p.put(BODY+17, facing)
        p.put(BODY+4, 160*256+7, 3)
        p.put(BODY+7, 216*256+9, 3)
        p.put(BODY+24, 8)
        p.run(0x2AC31B, stop=(0x2AC376,))
        index = 2*(child-1)
        self.assertEqual(p.rows, [read(0x2AC31D, 0xBA59, child), read(0x2AC337, 0xBA55, index, 16),
                                  read(0x2AC34A, 0xBA56, index, 16)])
        self.assertEqual((p.word(BODY+5), p.word(BODY+8)), (168, 195) if child == 1 else (152, 237))
        self.assertEqual((p.byte(BODY+55), p.byte(BODY+56), p.byte(BODY+24)), (42*(child-1), 1, 12))
        self.assertEqual((p.word(BODY+32), p.word(BODY+49), p.word(BODY+57)),
                         (0xBA51, 0x9C58, 0xB800+256*(child-1)))
        self.assertEqual((p.d, p.db, p.m, p.ix, p.s), (BODY, 6, 8, 8, 0x1FF))
        return p

    def test_seed_and_rewind_load_the_next_segment_without_an_idle_visit(self):
        for child in (1, 2):
            for facing in (0, 64):
                p = self.initial(child, facing)
                x, y = p.word(BODY+5), p.word(BODY+8)
                for t in range(29):
                    j = (7*(child-1)+t) % 14
                    sign = 1 if j < 7 else -1
                    vx, vy = (sign*v for v in HALF[j % 7])
                    cursor = 6*j
                    p.rows.clear()
                    if t == 0:
                        # The history setup is outside this measurement. Rejoin at the actual first JSR.
                        p.run(0x2AC37E, stop=(0x2AC381,))
                    else:
                        delta = (8, 0, -7, 1)[t % 4]
                        p.put(CORE+5, 160+delta, 2)
                        p.put(CORE+34, 160, 2)
                        p.run(0x2AC3D4)
                        x, y = (x+vx+delta) & 65535, (y-vy) & 65535
                    extra = [read(0x2AC438, 0xBA5C, 84)] if t and j == 0 else []
                    with self.subTest(child=child, facing=facing, visit=t):
                        self.assertEqual(p.rows, extra + [
                            read(0x2AC438, 0xBA5C, cursor), read(0x2AC443, 0xBA5D, cursor),
                            read(0x2AC44A, 0xBA5E, cursor, 16), read(0x2AC44F, 0xBA60, cursor, 16)])
                        self.assertEqual(p.trace.count(0x2AC43D), len(extra))
                        self.assertEqual((p.byte(BODY+55), p.byte(BODY+56)), (cursor+6, 1))
                        self.assertEqual(p.byte(BODY+18), 2 if j < 7 else 6)
                        self.assertEqual((p.word(BODY+26), p.word(BODY+28)), (vx*256 & 65535, vy*256 & 65535))
                        self.assertEqual((p.word(BODY+5), p.word(BODY+8)), (x, y))
                        self.assertEqual((p.byte(BODY+4), p.byte(BODY+7)), (7, 9))
                        self.assertEqual((p.d, p.db, p.m, p.ix, p.s), (BODY, 6, 8, 8, 0x1FF))

    def test_nonzero_duration_skips_both_the_sentinel_and_new_loads(self):
        for timer in (0, 2, 128, 129, 255):
            p = self.initial(2, 0)
            p.rows.clear()
            p.put(BODY+55, 84)
            p.put(BODY+56, timer)
            p.put(BODY+26, 0x5678, 2)
            p.put(BODY+28, 0x1234, 2)
            p.p |= C | V | Z
            p.run(0x2AC432)
            left = (timer-1) & 255
            self.assertEqual(p.rows, [])
            self.assertEqual((p.byte(BODY+55), p.byte(BODY+56)), (84, left))
            self.assertEqual((p.word(BODY+26), p.word(BODY+28)), (0x5678, 0x1234))
            self.assertEqual(p.p & (C | N | V | Z), C | V | (left & N))

    def test_independent_motion_retains_the_y_word_but_only_integrates_x(self):
        for child in (1, 2):
            p = self.initial(child, 64)
            p.run(0x2AC37E, stop=(0x2AC381,))
            start = p.word(BODY+5), p.word(BODY+8)
            state = [p.byte(BODY+j) for j in (18, 26, 27, 28, 29, 55, 56)]
            p.rows.clear()
            p.run(0x2AC3DE)
            self.assertEqual(p.rows, [])
            self.assertEqual([p.byte(BODY+j) for j in (18, 26, 27, 28, 29, 55, 56)], state)
            self.assertEqual((p.word(BODY+5), p.word(BODY+8)), (start[0]+(-4 if child == 1 else 4), start[1]))


if __name__ == "__main__":
    unittest.main()
