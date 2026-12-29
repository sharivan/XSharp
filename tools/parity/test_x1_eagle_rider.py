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
