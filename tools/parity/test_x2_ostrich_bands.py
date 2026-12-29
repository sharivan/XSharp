"""X2 USA. Stage-seven scene $2F builds a per-band BG2 horizontal scroll list."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe
from test_x2_bank01_rocket import span


SLOT = 0x1818
LENGTHS = (20, 12, 8, 8, 8, 8, 24, 8, 8, 16, 24, 1)
SHIFTS = (2, 3, 4, 5, 6, 7, 8, 5, 4, 3, 2, 1)


def owner(image, slot=SLOT):
    p = Probe(image, db=6, d=slot)
    p.put(slot, 1)
    p.put(slot + 10, 0x2F)
    p.put(slot + 16, 255)
    return p


def visit(p):
    p.run(0x03F412, limit=2000)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2OstrichBands(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_guard_checks_the_other_header_word_and_id_only_on_entry(self):
        for address in (SLOT + 32, 0x1CF8):
            for header, selector, keep in ((1, 0x2F, False), (0x200, 0x2F, False),
                                            (1, 0x2E, True), (0, 0x2F, True)):
                with self.subTest(address=address, header=header, selector=selector):
                    p = owner(self.image)
                    p.put(address, header, 2)
                    p.put(address + 10, selector)
                    p.put(address + 11, 0xFF)
                    p.put(0x8DF, 0xF5)
                    visit(p)
                    self.assertEqual((0x201, 0) if keep else (0, 0xF5),
                                     (p.word(SLOT), p.byte(0x8DF)))

    def test_both_placements_choose_one_owner_in_scene_order(self):
        p = owner(self.image)
        p.put(SLOT + 8, 384, 2)
        p.put(SLOT + 32, 1)
        p.put(SLOT + 42, 0x2F)
        p.put(SLOT + 40, 816, 2)
        visit(p)
        p.d += 32
        visit(p)
        self.assertEqual((0, 0x201), (p.word(SLOT), p.word(SLOT + 32)))
        self.assertEqual((0, 0), (p.byte(0x8DF), p.byte(p.d + 16)))
        # The surviving controller keeps its ownership when the other
        # placement later enters the scene. Only the newcomer checks peers.
        p.put(SLOT, 1)
        visit(p)
        p.d -= 32
        visit(p)
        self.assertEqual((0, 0x201, 1), (p.word(SLOT), p.word(SLOT + 32), p.byte(0x8DF)))

    def test_both_halves_follow_unsigned_camera_x_with_an_inactive_first_visit(self):
        p = owner(self.image)
        for address in (0x7FD000, 0x7FD200):
            for i in range(38):
                p.put(address + i, 0xE4)
        visit(p)
        self.assertEqual((2, 0), (p.byte(SLOT + 1), p.byte(SLOT + 16)))
        self.assertEqual(bytes.fromhex("00 02 0F 12 09 7F 00"), span(p, 0x8DF, 7))
        for address in (0x7FD000, 0x7FD200):
            self.assertEqual((1, 0, 0, 0, 0, 0xE4), tuple(span(p, address, 6)))
        for i, left in enumerate((0, 1, 2, 3, 4, 255, 256, 6047, 6048, 6055, 6056, 6057, 0x8000, 0xFFFF)):
            with self.subTest(left=left):
                p.put(0x1E5D, left, 2)
                p.put(0x8DF, 0)
                address = 0x7FD000 if i & 1 else 0x7FD200
                other = address ^ 0x200
                previous = span(p, other, 38)
                visit(p)
                self.assertEqual((1, address & 0xFFFF, address & 0xFFFF, (i + 1) & 1),
                                 (p.byte(0x8DF), p.word(0x8E2), p.word(SLOT + 20), p.byte(SLOT + 16)))
                self.assertEqual(list(zip(LENGTHS, (left >> shift for shift in SHIFTS))),
                                 [(p.byte(a), p.word(a + 1)) for a in range(address, address + 36, 3)])
                self.assertEqual((0, 0), (p.byte(address + 36), p.byte(address + 37)))
                self.assertEqual(previous, span(p, other, 38))


if __name__ == "__main__":
    unittest.main()
