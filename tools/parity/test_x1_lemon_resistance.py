"""Base and dash Buster contact at the $84:9B43 receiver pass."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe
from test_x1_bank81_actors import B, W, position, put_fields
from test_x1_bank83_weapons import visit


@unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X1'), 'Requires X1 USA')
class LemonResistance(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rom = asm.load_game('X1')

    def contact(self, shot, row, dx=0):
        p = Probe(self.rom, d=B, db=0x86)
        reflecting = row == 17
        x, y = (144, 90) if reflecting else (139, 103)
        sx, sy = (99, 114) if reflecting else (136, 106)
        put_fields(p, B, {0: 1, 1: 4, 10: 87 if reflecting else 2, 14: 129, 39: 16, 40: row})
        put_fields(p, B, {5: x, 8: y, 32: 0xD465 if reflecting else 0xC43F}, 2)
        put_fields(p, W, {0: 1, 1: 2, 10: shot, 14: 129, 17: 64, 19: 2, 22: 8, 23: 12,
                          31: 0 if shot else 64})
        put_fields(p, W, {5: sx + dx, 8: sy, 20: 0xA855, 26: 1536 if shot else 1152,
                          32: 0xBE1D, 51: 77, 53: 46}, 2)
        p.put(0xBCF, 16)
        p.run(0x849B43, hooks={0x8088A2: lambda _: None}, limit=3000)
        return p

    def test_miss_preserves_the_two_words_from_the_previous_occupant(self):
        for shot in (0, 6):
            for row in (5, 9, 17):
                p = self.contact(shot, row, -8)
                self.assertNotIn(0x849E10, p.trace)
                self.assertEqual((p.byte(W + 1), p.byte(W + 48)), (2, 0))
                self.assertEqual((p.word(W + 51), p.word(W + 53)), (77, 46))

    def test_reflection_records_contact_and_spends_a_stationary_visit(self):
        for shot, speed in ((0, 1152), (6, 1536)):
            for dx in (0, 1):
                p = self.contact(shot, 17, dx)
                self.assertIn(0x849EE9, p.trace)
                self.assertEqual(p.byte(B + 39), 16)
                self.assertEqual((p.byte(W + 1), p.byte(W + 48)), (4, 1))
                self.assertEqual((p.word(W + 51), p.word(W + 53)), (99 + dx, 114))
                start = position(p, W)
                p.put(W+34, 17, 2)
                p.put(W+36, 19, 2)
                visit(p)
                self.assertEqual(position(p, W), start)
                self.assertEqual((p.word(W+34), p.word(W+36)), (99+dx, 114))
                self.assertEqual((p.word(W+20), p.byte(W+19), p.byte(W+23)), (0xA855, 2, 12))
                self.assertEqual((p.byte(W + 1), p.byte(W + 48)), (2, 2))
                self.assertEqual((p.word(W + 26), p.word(W + 28)), (65536 - speed, 768))
                visit(p)
                self.assertEqual(position(p, W), (start[0] - speed, start[1] - (704 if shot else 768)))
                self.assertEqual(p.byte(W + 48), 2)

    def test_numeric_zero_response_still_marks_the_surviving_shot(self):
        for row in (5, 9):
            for shot, damage in ((0, 1), (6, 2)):
                for dx in (0, 1):
                    p = self.contact(shot, row, dx)
                    self.assertIn(0x849E53, p.trace)
                    self.assertEqual(p.byte(B + 39) & 127, 16 if row == 5 else 16 - damage)
                    self.assertEqual((p.byte(W + 1), p.byte(W + 48)), (8, 1))
                    self.assertEqual((p.word(W + 51), p.word(W + 53)), (140 + dx, 106))
                    visit(p)
                    self.assertEqual((p.byte(W), p.byte(W + 48)), (0, 2))


if __name__ == '__main__':
    unittest.main()
