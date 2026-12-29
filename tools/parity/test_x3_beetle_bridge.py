"""Upper and lower bridge events in X3 stage $03. Real parents and projectile records."""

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
FIRST = 0x1318
NEXT = FIRST + 64
PARENT = 0x07E322
SECTION = 0x05CC42


def step(p, slot=BODY):
    p.d = slot
    for a in range(0xE8, 0xEE):
        p.put(a, 0)
    p.put(0xA4, 0)
    p.put(0xA6, 0, 2)
    # $80:DCAD saves the integer pair before a child can carry its riders.
    p.put(slot+34, p.word(slot+5), 2)
    p.put(slot+36, p.word(slot+8), 2)
    p.put(slot+14, p.byte(slot+14) & 127)
    p.run(PARENT if slot == BODY else SECTION, limit=8500)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class BeetleBridgeTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        image = load_game("X3")
        cls.stage = foreground(image, 3, 3)
        cls.events = [event for event in decode_directory(image, DIRECTORIES["X3"])[3][2]
                      if event.kind == 3 and event.selector == 0x25]

    def place(self, index=0):
        e = self.events[index]
        p = deepcopy(self.stage)
        p.put(BODY, 1)
        p.put(BODY+10, e.selector | e.parameter << 8, 2)
        for addr, value in ((BODY+5, e.x), (BODY+8, e.y), (0x1E5D, e.x-64), (0x1E60, e.y-112),
                            (0x09DD, e.x), (0x09E0, e.y-90)):
            p.put(addr, value, 2)
        return p

    def test_failed_first_or_later_allocation_consumes_the_request(self):
        for later in (False, True):
            p = self.place()
            if later:
                step(p)
                p.put(BODY+2, 2)
            for addr in range(FIRST, 0x1518, 64):
                p.put(addr, 1)
            step(p)
            self.assertEqual((2, 0, 32*later, 6-later), (p.byte(BODY+1), p.byte(BODY+2),
                                                        p.word(BODY+52), p.byte(BODY+54)))
            self.assertIn(0x02D8DE, p.trace)
            p.put(NEXT, 0)
            step(p)
            self.assertNotIn(0x02D8DE, p.trace)
            self.assertEqual(0, p.byte(NEXT))

    def test_both_placements_request_exactly_six_sections(self):
        self.assertEqual([(5008, 1472, 6), (5264, 1504, 6)],
                         [(e.x, e.y, e.parameter) for e in self.events])
        for index, event in enumerate(self.events):
            p = self.place(index)
            step(p)
            for number in range(6):
                slot = FIRST + number*64
                with self.subTest(marker=index, section=number):
                    self.assertEqual((1, 0, 0x10, 6, 6-number, event.x+32*number, event.y-1, BODY),
                                     (p.byte(slot), p.byte(slot+1), p.byte(slot+10), p.byte(slot+11),
                                      p.byte(slot+54), p.word(slot+5), p.word(slot+8), p.word(slot+62)))
                    step(p, slot)
                    self.assertEqual((2, 2 if number else 0, 4, 48, 0xD2BD, 0),
                                     (p.byte(slot+1), p.byte(slot+2), p.byte(slot+18), p.byte(slot+52),
                                      p.word(slot+32), p.byte(slot+14)))
                    if number == 0:
                        for x in (event.x-1, event.x):
                            p.put(0x09DD, x, 2)
                            step(p, slot)
                            self.assertEqual((0, 0), (p.byte(slot+2), p.byte(BODY+2)))
                        p.put(0x09DD, event.x+1, 2)
                    else:
                        for remaining in range(47, 0, -1):
                            step(p, slot)
                            self.assertEqual((remaining, 2, 0), (p.byte(slot+52), p.byte(slot+2), p.byte(BODY+2)))
                    step(p, slot)
                    self.assertEqual((2, 4, 64, 0xFFC0), (p.byte(BODY+2), p.byte(slot+2),
                                                         p.byte(slot+7), p.word(slot+28)))
                    self.assertNotIn(0x02C4C4, p.trace)
                    step(p)
                    self.assertEqual(4 if number == 5 else 2, p.byte(BODY+1))
                    step(p, slot)
                    maps = [p.word(a) for a, _ in p.writes if 0x7E2800 <= a < 0x7EE800 and not a & 1]
                    self.assertEqual([0x1D6]*4 + [0x1D1]*4 if number in (0, 5) else [0x1D2]*8, maps)
                    step(p, slot)
                    self.assertNotIn(0x02C4C4, p.trace)
            step(p)
            self.assertEqual(0, p.byte(BODY))
            self.assertNotIn(0x02D917, p.trace)

    def test_threshold_is_before_motion_and_release_is_delayed(self):
        p = self.place()
        step(p)
        step(p, FIRST)
        p.put(0x09DD, p.word(FIRST+5)+1, 2)
        y = p.word(FIRST+8)
        for age in range(1, 27):
            step(p, FIRST)
            self.assertEqual(32 * age * (age+1), (p.word(FIRST+8)-y)*256 + p.byte(FIRST+7))
            self.assertEqual(4 if age == 26 else 2, p.byte(FIRST+1))
            self.assertEqual(8 if age == 2 else 0, p.trace.count(0x02C4C4))
        step(p, FIRST)
        self.assertEqual(0, p.byte(FIRST))
        self.assertNotIn(0x02D7C2, p.trace)

    def test_hidden_and_visible_platforms_carry_both_coordinate_pairs(self):
        p = self.place()
        step(p)
        step(p, FIRST)
        for phase in (0, 4):
            for slot, descriptor, top in ((0x09D8, 0xB404, 45), (0x0CC8, 0xB503, 64), (0x0CC8, 0xB50D, 64)):
                for gap in (0, 1):
                    with self.subTest(phase=phase, descriptor=descriptor, gap=gap):
                        q = deepcopy(p)
                        q.put(FIRST+2, phase)
                        q.put(FIRST+28, -0x200, 2)
                        x, y = q.word(FIRST+5), q.word(FIRST+8) - top - gap
                        for a, v in ((5, x), (8, y), (32, descriptor), (34, x), (36, y)):
                            q.put(slot+a, v, 2)
                        q.put(slot, 1)
                        q.put(slot+39, 16)
                        q.put(0x09DF, 0x45)
                        q.put(0x0CCF, 0x77)
                        before = q.word(0x09E0), q.word(0x0CD0)
                        step(q, FIRST)
                        displacement = 0 if gap else 2
                        self.assertEqual(phase == 4, bool(q.byte(FIRST+14) & 128))
                        self.assertEqual((before[0]+displacement, before[1]+displacement, 0x45, 0x77),
                                         (q.word(0x09E0), q.word(0x0CD0), q.byte(0x09DF), q.byte(0x0CCF)))
                        self.assertEqual((not gap, not gap), (0x04C07F in q.trace, 0x04C09E in q.trace))
                        self.assertEqual(descriptor, q.word(slot+32))
