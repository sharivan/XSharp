"""P02/P04. X3 ground dash dust, phase gates, retained fractions and item pauses."""
import os
import unittest

import annotated_routines as asm
from native_probe import Probe


PLAYER, FX = 0x09D8, 0x1818
SLOTS = range(FX, 0x1D18, 32)


def point(p, slot):
    return tuple(256 * p.word(slot + i) + p.byte(slot + i - 1) for i in (5, 8))


def materials(image, first=0, second=0):
    """Two separately addressable terrain words for X=128, Y=128."""
    p = Probe(image, db=6, d=PLAYER)
    p.put(0x09C2, 0x7FC000, 3)
    p.put(0x7E2950, 4, 2)
    p.put(0x7E2930, 8, 2)
    p.put(0x7FC004, first)
    p.put(0x7FC008, second)
    p.put(0x09DD, 128, 2)
    p.put(0x09E0, 128, 2)
    p.put(0x09E9, 0xFF)
    p.put(FX + 4, 0x18)
    p.put(FX + 7, 0x80)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class Dust(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_inhibits_budget_phase_water_and_two_material_samples(self):
        for offset, value in ((0x0A48, 1), (0x0A86, 1), (0x0A4D, 6), (0x09CC, 1), (0x1F40, 127)):
            p = materials(self.image)
            p.put(offset, value)
            p.run(0x04B42F)
            self.assertNotIn(0x04B47E, p.trace)
            self.assertEqual((p.word(FX), p.m, p.ix, p.d), (0, 8, 8, PLAYER))
        for first, second, reads, success in ((0x11, 0, 1, 0), (0, 0x11, 2, 0),
                                              (0, 0, 2, 1), (0x91, 0x51, 2, 1)):
            p = materials(self.image, first, second)
            p.put(0x1F40, 128, 2)
            p.put(0x0A4D, 5)
            p.put(0x09CC, 252)
            p.run(0x04B42F)
            self.assertEqual(p.trace.count(0x04BEB7), reads)
            self.assertEqual(p.word(PLAYER + 0x29), 0x2200 if reads == 1 else 0x1000)
            self.assertEqual((p.word(FX), p.byte(0x0A4D)), (success, 5 + success))
            self.assertEqual((p.d, p.m, p.ix, p.s), (PLAYER, 8, 8, 0x1FF))

    def test_first_free_word_and_exhaustion(self):
        p = materials(self.image)
        for slot in SLOTS:
            p.put(slot, 0x0100, 2)
        p.run(0x04B42F)
        self.assertEqual(p.byte(0x0A4D), 0)
        self.assertNotIn(0x04B45A, p.trace)
        p.put(SLOTS[-1], 0, 2)
        p.run(0x04B42F)
        self.assertEqual((p.byte(0x0A4D), p.word(SLOTS[-1]), p.word(SLOTS[-1] + 10)), (1, 1, 0x31))
        self.assertEqual(p.word(FX), 0x0100)

    def test_twenty_four_steps_and_delayed_marker_retirement(self):
        p = materials(self.image)
        p.run(0x04B42F)
        self.assertEqual((p.word(FX), p.word(FX + 10), p.byte(FX + 17)), (1, 0x31, 255))
        x, y = point(p, FX)
        self.assertEqual((x, y), (128 * 256 + 0x18, 143 * 256 + 0x80))
        for age in range(26):
            p.d = 0
            p.put(0xE9, 0)
            p.run(0x80DB07, limit=4000)
            self.assertEqual(p.trace.count(0x01FE20), 1)
            self.assertEqual((p.d, p.m, p.ix), (0x1CF8, 8, 8))
            steps = min(age, 24)
            self.assertEqual(point(p, FX), (x, y - 8 * steps * (steps + 1)))
            self.assertEqual((p.word(FX + 26), p.word(FX + 28)), (0, 16 * steps))
            self.assertEqual(p.byte(FX + 15), 128 if age == 24 else 0)
            self.assertEqual(p.byte(0xE9), int(0 < age < 25))
            if age == 25:
                self.assertIn(0x01FE54, p.trace)
                self.assertNotIn(0x01FE58, p.trace)
                self.assertEqual((p.word(FX), p.byte(FX + 14)), (0, 0))
                continue
            self.assertEqual((p.word(FX), p.byte(FX + 17), p.byte(FX + 22)), (257, 0x74, 0x17))
            self.assertEqual(p.word(FX + 30), 16)
            saved = bytes(p.byte(FX + i) for i in range(32))
            p.d = 0
            p.put(0xE9, 0)
            p.run(0x80DB2C, limit=4000)
            self.assertNotIn(0x01FE20, p.trace)
            self.assertEqual(p.trace.count(0x02D636), int(age != 0))
            self.assertEqual(bytes(p.byte(FX + i) for i in range(32)), saved)
