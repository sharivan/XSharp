"""Player contact through the folding and motion passes of $87:C07A."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe
from test_x1_airport_access import ACTOR, select


def visit(p):
    p.put(ACTOR+34, p.word(ACTOR+5), 2)
    p.put(ACTOR+36, p.word(ACTOR+8), 2)
    p.put(0xBD4, 0)
    p.put(0xE8, 0)
    p.put(0x40, 1)
    select(p, ACTOR)
    p.run(0x87C07A, hooks={0x848000: lambda _: None, 0x80B087: lambda _: None}, limit=10000)


@unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X1'), 'Requires X1 USA')
class EagleRider(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        p = Probe(asm.load_game('X1'), db=0x86, d=ACTOR)
        p.put(ACTOR, 1)
        p.put(ACTOR+10, 0x48)
        p.put(0xBC8, 0xA552, 2)
        p.put(0xBCF, 16)
        p.put(0xBAD, 6208, 2)
        p.put(0xBB0, 354, 2)
        p.put(0xBAC, 64)
        p.put(0xBAF, 128)
        visit(p)
        visit(p)
        if (p.word(ACTOR+2), p.word(ACTOR+32), p.word(0xBB0)) != (2, 0xD29C, 354):
            raise ValueError(f'Boarding {p.word(ACTOR+2):04X} {p.word(ACTOR+32):04X} {p.word(0xBB0)}')
        cls.start = p

    def test_boarding_checks_health_and_resolves_rejected_side_contacts(self):
        for x, y, hp, accepted, end_x, end_y in (
            (-45, 2, 16, False, -45, 2), (-44, 2, 16, True, -44, 2),
            (54, 2, 16, True, 54, 2), (55, 2, 16, False, 55, 2),
            (0, 1, 16, False, 0, 1), (0, 2, 16, True, 0, 2),
            (0, 8, 16, True, 0, 6), (0, 9, 16, False, -6, 9),
            (0, 2, 128, False, 0, 2), (0, 2, 129, True, 0, 2),
            (-41, 9, 16, False, -44, 9), (50, 9, 16, False, 54, 9),
            (-37, 9, 16, False, -43, 9), (45, 9, 16, False, 51, 9),
            (5, 9, 16, False, -1, 9), (6, 9, 16, False, 12, 9),
        ):
            with self.subTest(x=x, y=y, hp=hp):
                p = Probe(self.start.image, db=0x86, d=ACTOR)
                p.put(0x1F80, 5)
                p.put(ACTOR, 1)
                p.put(ACTOR+10, 0x48)
                p.put(ACTOR+5, 5632, 2)
                p.put(ACTOR+8, 208, 2)
                for offset, value in ((1, 2), (2, 4), (4, 64), (7, 128), (17, 32), (39, hp)):
                    p.put(0xBA8 + offset, value)
                for offset, value in ((5, 6208+x), (8, 352+y), (32, 0xA552), (34, 6208+x), (36, 352+y)):
                    p.put(0xBA8 + offset, value, 2)
                visit(p)
                visit(p)
                self.assertEqual((p.byte(ACTOR+2), p.byte(0xBAA)), (2, 0x46) if accepted else (0, 4))
                self.assertEqual((p.word(0xBAD), p.word(0xBB0)), (6208+end_x, 352+end_y))
                self.assertEqual((p.byte(0xBAC), p.byte(0xBAF)), (64, 128))

    def test_first_lift_corrects_against_the_replaced_shape_before_carry(self):
        p = deepcopy(self.start)
        for n in range(1, 411):
            visit(p)
            x = 6208 - 2*min(80, max(0, n-79))
            y = 352 - min(63, max(0, n-16)) - min(68, max(0, n-159))
            self.assertEqual((p.word(ACTOR+5), p.word(ACTOR+8)), (x, y), n)
            self.assertEqual(p.word(ACTOR+32), 0xD29C if n < 16 else 0xD2A0)
            delta = (0, 5, 9, 13)[min(3, n//4)] if n <= 16 else 14
            self.assertEqual((p.word(0xBAD), p.word(0xBB0)), (x, y-delta), n)
            self.assertEqual((p.byte(0xBAC), p.byte(0xBAF)), (64, 128))
            if n == 17:
                self.assertLess(p.trace.index(0x82D86C), p.trace.index(0x82C726))

    def test_support_edges_and_clamping_before_the_first_move(self):
        base = deepcopy(self.start)
        for _ in range(16):
            visit(base)
        for offset, result, carried in ((-15, -15, False), (-14, -15, True), (-13, -15, True),
                                        (-12, -15, True), (-11, -14, True)):
            p = deepcopy(base)
            p.put(0xBB0, 352 + offset, 2)
            visit(p)
            self.assertEqual((p.word(0xBB0), p.byte(ACTOR+44)), (352+result, int(carried)), offset)
            self.assertEqual(0x82C726 in p.trace, carried)
            visit(p)
            self.assertEqual((p.word(ACTOR+8), p.word(0xBB0), p.byte(0xBAF)), (350, 336, 128), offset)


if __name__ == '__main__':
    unittest.main()
