"""X3 USA. Compare the admission, payment, release and cleanup gates of charged Tornado Fang."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from test_x3_bank01_successors import COUNTS, PLAYER, W, _idle, _input, _quick_fang


ENERGY = 0x1FC9
SHOT = 0x40


def reservation(p):
    return tuple(p.byte(a) for a in COUNTS)


def boundary(p):
    """Header, age, cancellation count, usable energy, firing timer and charge counter."""
    return (p.word(W), p.byte(W + 0x37), p.byte(W + 0x3E), p.word(ENERGY) & 0x3FFF,
            p.byte(PLAYER + 0x50), p.byte(PLAYER + 0x57))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class FangRelease(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.held = _quick_fang(cls.image)
        for t in range(2, 64):
            _input(cls.held, t, SHOT)

    def test_new_drill_requires_a_whole_unit_without_spending_it(self):
        idle = _idle(self.image, 16)
        for offset, value in ((0x58, 8), (0x5B, 1), (0x8E, 1), (0x8F, 1)):
            idle.put(PLAYER + offset, value)
        for energy in (0, 1, 255, 256, 512):
            with self.subTest(energy=energy):
                p = deepcopy(idle)
                p.put(ENERGY, 0x4000 | energy, 2)
                _input(p, 1, SHOT)
                self.assertIn(0x04B7FB, p.trace)
                admitted = int(energy >= 256)
                self.assertEqual(reservation(p), (admitted,) * 4)
                if admitted:
                    self.assertEqual(boundary(p), (0x0201, 1, 0, energy, 16, 0))
                    self.assertEqual((p.byte(0x09EF) & 127, p.byte(0x09EB)), (49, 4))
                    route = [0x04B81B, 0x01BE69, 0x01BEB4, 0x01BEBA, 0x01BEF5]
                    self.assertEqual([pc for pc in p.trace if pc in route], route)
                else:
                    self.assertEqual(boundary(p), (0, 0, 0, energy, 255, 1))
                    self.assertNotIn(0x04B80C, p.trace)
                self.assertNotIn(0x01BEC4, p.trace)

    def test_payment_and_empty_guard_on_consecutive_updates(self):
        for energy in (512, 768, 769):
            with self.subTest(energy=energy):
                p = deepcopy(self.held)
                p.put(ENERGY, 0x4000 | energy, 2)
                self.assertEqual(boundary(p), (0x0201, 63, 0, energy, 16, 0))
                _input(p, 64, SHOT)
                route = [0x01AF68, 0x01AF78, 0x01BEBA, 0x01BEC4, 0x04A556, 0x01BEF5]
                self.assertEqual([pc for pc in p.trace if pc in route], route)
                self.assertEqual(boundary(p), (0x0201, 64, 0, max(0, energy - 768), 16, 0))
                _input(p, 65, SHOT)
                self.assertEqual(reservation(p), (1,) * 4)
                if energy == 769:
                    # One fractional tick is enough to sustain an existing reservation.
                    self.assertEqual(boundary(p), (0x0201, 65, 0, 1, 16, 0))
                    self.assertIn(0x01AF78, p.trace)
                    self.assertNotIn(0x01BEC4, p.trace)
                    continue
                self.assertIn(0x01AF68, p.trace)
                self.assertNotIn(0x01AF78, p.trace)
                self.assertIn(0x01AF7F, p.trace)
                self.assertIn(0x01BEEE, p.trace)
                self.assertNotIn(0x01BEF5, p.trace)
                self.assertEqual(boundary(p), (0x0A01, 64, 1, 0, 15, 0))
                _input(p, 66, SHOT)
                self.assertIn(0x01BF52, p.trace)
                self.assertEqual(reservation(p), (0,) * 4)
                self.assertEqual(boundary(p), (0, 64, 1, 0, 14, 0))
                _input(p, 67, SHOT)
                self.assertEqual(boundary(p), (0, 64, 1, 0, 13, 1))
                self.assertEqual(p.byte(PLAYER + 0x58), 2)

    def test_unheld_shot_precedes_the_debit_even_at_wrap(self):
        for initial_age in (63, 255):
            for held in (False, True):
                with self.subTest(age=initial_age, held=held):
                    p = deepcopy(self.held)
                    p.put(W + 0x37, initial_age)
                    p.put(ENERGY, 0x4600, 2)
                    _input(p, 64, SHOT if held else 0)
                    self.assertIn(0x01AF78, p.trace)
                    self.assertEqual(reservation(p), (1,) * 4)
                    if held:
                        self.assertEqual(boundary(p), (0x0201, (initial_age + 1) & 255, 0, 768, 16, 0))
                        self.assertIn(0x01BEC4, p.trace)
                        continue
                    self.assertIn(0x01AF7F, p.trace)
                    self.assertNotIn(0x01BEBA, p.trace)
                    self.assertEqual(boundary(p), (0x0A01, initial_age, 1, 1536, 15, 0))
                    _input(p, 65, 0)
                    self.assertEqual(reservation(p), (0,) * 4)
                    self.assertEqual(boundary(p), (0, initial_age, 1, 1536, 14, 0))
                    _input(p, 66, 0)
                    self.assertEqual(boundary(p), (0, initial_age, 1, 1536, 13, 0))
                    self.assertEqual(p.byte(PLAYER + 0x58), 0)

    def test_fall_action_with_an_outgoing_wall_image_still_tests_terrain(self):
        # Change only the dispatch inputs. The player does not move through
        # the floor. The offset selects a second map cell in stage 01.
        for pose, mapped, image, dx, dy in ((35, 35, 12, -24, -7), (44, 44, 12, -22, -6),
                                             (45, 40, 13, 7, -21), (46, 41, 14, 9, -16),
                                             (41, 41, 14, 9, -16)):
            for offset in (0, 64):
                with self.subTest(pose=pose, offset=offset):
                    p = deepcopy(self.held)
                    p.d = W
                    p.put(0x09DA, 8)
                    p.put(0x09EF, pose | 128)
                    p.put(0x09E0, p.word(0x09E0) + offset, 2)
                    p.put(0x0A4F, 0)
                    p.put(PLAYER + 0x50, 15)
                    p.run(0x01BEB4, limit=6000)
                    self.assertEqual(0x01BEE1 in p.trace, pose != mapped)
                    self.assertEqual(p.byte(0x09EF), mapped | 128)
                    self.assertEqual((p.word(W + 5) - p.word(PLAYER + 5),
                                      p.word(W + 8) - p.word(PLAYER + 8)), (dx, dy))
                    self.assertEqual((p.byte(W + 1), p.byte(W + 55), p.byte(PLAYER + 0x50)), (2, 64, 16))
                    self.assertEqual(0x01BFD8 in p.trace, image == 14)
                    hit = int(image == 14 and offset == 64)
                    self.assertEqual(0x01BFE5 in p.trace, bool(hit))
                    self.assertEqual((p.byte(W + 23), p.byte(W + 59), p.byte(0x0A4F)),
                                     (128 + image + hit, hit, hit))
