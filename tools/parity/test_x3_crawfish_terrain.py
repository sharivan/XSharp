"""Stage 06, two independent type-3 records that modify the foreground."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_placements import decode_directory, DIRECTORIES
from test_x3_bank01_pickups import foreground


BODY = 0x0D18
EFFECT = 0x1818
GATE = 0x01CD9B
TARGET = 0x01CDF5


def foreground_writes(p):
    return [p.word(addr) for addr, _ in p.writes if 0x7E2800 <= addr < 0x7EE800 and not addr & 1]


def visit(p, pc):
    p.d = BODY
    for i in range(0xE8, 0xEE):
        p.put(i, 0)
    p.put(0xA4, 0)
    p.put(0xA6, 0, 2)
    p.run(pc, limit=12000)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3CrawfishTerrainTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        image = load_game("X3")
        cls.stage = foreground(image, 6, 6)
        cls.events = decode_directory(image, DIRECTORIES["X3"])[6][2]

    def place(self, selector):
        marker, = [e for e in self.events if e.kind == 3 and e.selector == selector]
        self.assertEqual((2944, 1648, 0) if selector == 0x3B else (856, 948, 0),
                         (marker.x, marker.y, marker.parameter))
        p = deepcopy(self.stage)
        p.put(BODY, 1)
        p.put(BODY+10, selector, 2)
        p.put(BODY+5, marker.x, 2)
        p.put(BODY+8, marker.y, 2)
        p.put(0x1E5D, marker.x-128, 2)
        p.put(0x1E60, marker.y-112, 2)
        p.put(0x1FAE, 6)
        return p

    def test_gate_owns_one_decision_and_one_release(self):
        base = self.place(0x3B)
        for owned in range(9):
            for flags in (0, 0x10, 0x20, 0xCF):
                with self.subTest(owned=owned, flags=flags):
                    p = deepcopy(base)
                    for i in range(8):
                        p.put(0x1FBC+2*i, 0x40FF if i < owned else 0x40BF, 2)
                    p.put(0x1FD8, flags)
                    visit(p, GATE)
                    close = owned < 2 or owned == 8 or flags & 0x30
                    self.assertEqual((1, 4, 4 if close else 0),
                                     (p.byte(BODY), p.byte(BODY+1), p.trace.count(0x02C4C4)))
                    self.assertEqual([0x97] * 4 if close else [], foreground_writes(p))
                    p.put(0x1FD8, flags ^ 0x30)
                    visit(p, GATE)
                    self.assertEqual((0, 0), (p.byte(BODY), p.trace.count(0x02C4C4)))
                    self.assertNotIn(0x02D917, p.trace)

    def field(self):
        p = self.place(0x3C)
        visit(p, TARGET)
        self.assertEqual((2, 12, 5, 8, 0xC624), (p.byte(BODY+1), p.byte(BODY+18),
                                               p.byte(BODY+39), p.byte(BODY+40), p.word(BODY+32)))
        for a, v in ((0x10D8, 0x0201), (0x10DD, p.word(BODY+5)), (0x10E0, p.word(BODY+8)),
                     (0x10F2, 0x0600), (0x10F8, 0xB7FB)):
            p.put(a, v, 2)
        p.put(0x10E2, 0x12)
        return p

    def test_receiver_checks_overlap_field_lock_and_damage_column(self):
        base = self.field()
        for addr, value in ((0x1E5D, 0), (BODY+47, 1), (BODY+48, 1), (0x10DD, 360),
                            (0x10E2, 8), (0x10E2, 0x11), (0x10E2, 0x15), (0x10E2, 0x1E)):
            with self.subTest(address=addr, value=value):
                p = deepcopy(base)
                p.put(addr, value, 2 if addr in (0x10DD, 0x1E5D) else 1)
                visit(p, TARGET)
                self.assertEqual((0, 0), (p.byte(BODY+2), p.byte(BODY+52)))
        visit(base, TARGET)
        self.assertEqual((2, 180, 0x84), (base.byte(BODY+2), base.byte(BODY+52), base.byte(BODY+39)))

    def test_countdown_outlives_visibility_and_pool_scarcity(self):
        for full in (False, True):
            p = self.field()
            visit(p, TARGET)
            p.put(0x1E5D, 0, 2)
            for age in range(1, 181):
                for i in range(40):
                    p.put(EFFECT+32*i, int(full), 2)
                visit(p, TARGET)
                burst = age in range(4, 180, 16)
                self.assertNotIn(0x04CB74, p.trace)
                self.assertEqual(0, p.byte(BODY+14))
                self.assertEqual(180-age, p.byte(BODY+52))
                self.assertEqual(6 if burst else 0, p.trace.count(0x02D859))
                self.assertEqual(6 if burst else 0, p.trace.count(0x018000))
                self.assertEqual(6 if age == 180 else 0, p.trace.count(0x02C4C4))
                self.assertEqual([0] * 6 if age == 180 else [], foreground_writes(p))
                if burst and not full:
                    for i in range(6):
                        effect = EFFECT + 32*i
                        self.assertEqual((2, 5, 840 + 16*(i%3), 956 if i < 3 else 933),
                                         (p.byte(effect+10), p.byte(effect+11), p.word(effect+5), p.word(effect+8)))
            self.assertEqual((1, 4), (p.byte(BODY), p.byte(BODY+1)))
            visit(p, TARGET)
            self.assertEqual(0, p.byte(BODY))
