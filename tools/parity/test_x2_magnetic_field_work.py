"""X2 USA small object $1B. Ownership scan and exits before the first emission."""
import os
import struct
import unittest

from annotated_routines import load_game, read
from native_probe import M, Probe, X
from test_x2_airborne_buster_work import PlayerTrace
from test_x2_airborne_search import clocks
from test_x2_moth_approach import intervals


FIRST = 0x1818


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the X2 USA image")
class MagneticFieldWork(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_field_rejects_other_owners_then_restores_neutral_on_a_range_miss(self):
        def visit(p):
            p.p |= M | X
            p.trace = PlayerTrace(p)
            p.run(0xF75E)
            work, = intervals(p, clocks(p), 0xF75E)
            return work

        def field(selector, peers=0):
            p = Probe(self.image, db=6, d=FIRST + 3 * 32)
            for i in range(4):
                p.put(FIRST + 32 * i, 1)
                p.put(FIRST + 32 * i + 10, 0x1B if i == 3 or i < peers else 0x3B)
            p.put(p.d + 11, selector)
            p.put(p.d + 12, 0xFA3E, 2)
            p.put(0x7EFA3E, 1)
            return p

        for count, cost in ((1, 8964), (2, 9156)):
            p = field(0, count)
            self.assertEqual(visit(p), cost)
            self.assertEqual((p.word(p.d), p.byte(0x7EFA3E), p.byte(0xA1)), (0, 0, 0))

        for selector in range(4):
            left, right, top, bottom = struct.unpack('<4H', read(self.image, 0x06E9DA + 9 * selector, 8))
            for x, y, cost in ((left - 193, top, 2154), (right + 192, top, 2240),
                               (left - 192, top - 1, 2342), (right + 191, bottom, 2404)):
                p = field(selector)
                self.assertEqual(visit(p), 8864)
                self.assertEqual((p.word(p.d), p.word(p.d + 2), p.word(p.d + 26), p.byte(p.d + 17)),
                                 (0x0201, 4 if selector else 0, 10, 1))
                self.assertEqual((p.byte(0x1F54), p.byte(0xA1)), (selector, 0))
                p.put(0x09DD, x, 2)
                p.put(0x09E0, y, 2)
                self.assertEqual(visit(p), cost)
                self.assertEqual((p.word(p.d), p.byte(0x7EFA3E), p.byte(0xA1)), (0, 0, 1))
                self.assertEqual(bytes(p.byte(0x3BA + i) for i in range(6)), read(self.image, 0x05D01A, 6))
