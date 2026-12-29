"""X2 USA. Test ordinary life awards, the held action and the low-health selector."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe
from test_x2_crab_rematch import play, select, start


PLAYER = 0x9D8
ITEM = 0x1518
LIFE = PLAYER + 0x27
CAPACITY = 0x1FD1


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the X2 USA image")
class OrdinaryHealth(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def contact(self, initial, small, action=2, step=2):
        p = Probe(self.image, db=6, d=ITEM)
        p.put(ITEM, 1)
        p.put(ITEM + 0x0B, 0x80 | int(small))
        p.put(PLAYER + 2, action)
        p.put(PLAYER + 3, step)
        p.put(LIFE, initial)
        p.put(CAPACITY, 16)
        p.run(0x01D5EE)
        self.assertEqual((p.byte(ITEM + 3), p.byte(ITEM + 0x26), p.byte(ITEM + 0x27)), (2, 4, 2 if small else 8))
        self.assertEqual([p.byte(a) for a in range(0x1F24, 0x1F2C)], [0] + [1]*7)
        self.assertEqual((p.byte(PLAYER + 0x6A), p.byte(PLAYER + 0xA6)), (action, step))
        self.assertEqual(p.byte(PLAYER + 0xA3), 0x98)
        return p

    def test_awards_then_release(self):
        for initial, small, awards in [(15, True, 1), (14, True, 2), (4, True, 2),
                                        (11, False, 5), (8, False, 8), (1, False, 8)]:
            with self.subTest(initial=initial, small=small):
                p = self.contact(initial, small)
                for visit in range(1, 4*awards+1):
                    p.run(0x01D62A)
                    self.assertEqual(p.byte(LIFE) & 127, initial + visit//4)
                    self.assertEqual(0x8549 in p.trace, visit % 4 == 0)
                    self.assertEqual(p.byte(ITEM + 3), 4 if visit == 4*awards else 2)
                    self.assertEqual(p.byte(0x1F2B), 1)
                p.run(0x01D65F)
                self.assertEqual([p.byte(a) for a in range(0x1F25, 0x1F2C)], [0]*7)
                self.assertEqual(p.byte(ITEM + 1), 4)
                self.assertEqual(p.byte(PLAYER + 0xA3), 0x82)
                self.assertEqual(p.byte(PLAYER + 0xA6), 2)

    def test_zero_precedes_the_countdown_and_capacity_clamps_on_award(self):
        for visit in (1, 3, 4, 5, 8):
            p = self.contact(8, False)
            for _ in range(visit - 1):
                p.run(0x01D62A)
            before = p.byte(ITEM + 0x26)
            p.put(LIFE, 0x80)
            p.run(0x01D62A)
            self.assertEqual((p.byte(LIFE), p.byte(ITEM+3), p.byte(ITEM+0x26)), (0x80, 4, before))
            self.assertNotIn(0x8549, p.trace)
        for changed in (15, 16, 17):
            p = self.contact(8, False)
            p.put(LIFE, changed)
            for _ in range(4):
                p.run(0x01D62A)
            self.assertEqual((p.byte(LIFE), p.byte(ITEM+3)), (0x90, 4))
            self.assertIn(0x8549, p.trace)

    def test_tired_pose_and_clearing_the_current_step_leave_the_saved_step_alone(self):
        for maximum in range(16, 33):
            for hp in range(maximum//4 - 1, maximum//4 + 2):
                p = Probe(self.image, db=6, d=PLAYER)
                p.put(CAPACITY, maximum)
                p.put(LIFE, hp)
                p.run(0x08BFAD)
                self.assertEqual(p.byte(PLAYER + 0x73), 0x1E if hp <= maximum//4 else 0)
        for saved in (0, 2):
            p = self.contact(4, True, saved)
            p.d = PLAYER
            p.put(PLAYER+2, 0x18)
            p.run(0x08BFAD)
            self.assertEqual(p.byte(PLAYER+0x73), 0x1E)
            p.put(LIFE, 5)
            p.run(0x08BFAD)
            self.assertEqual(p.byte(PLAYER+0x73), 0)
            self.assertEqual(p.byte(PLAYER+3), 2 if saved else 0)
            self.assertEqual(p.byte(PLAYER+0xA6), 2)

    def test_held_charge_services_palette_before_the_gate(self):
        p = self.contact(8, True)
        p.d = PLAYER
        p.put(PLAYER+0x7D, 1)
        p.put(PLAYER+0x58, 201)
        p.put(PLAYER+0x5A, 2)
        p.put(PLAYER+0x5B, 2)
        p.put(PLAYER+0x82, 6)
        for visit in range(1, 10):
            p.run(0x08BBD4)
            self.assertIn(0x08BE18, p.trace)
            self.assertEqual(p.byte(PLAYER+0x58), 201)
            self.assertEqual(p.byte(PLAYER+0x5A), 2-(visit & 1))
            self.assertEqual(p.byte(PLAYER+0x82), 6 if visit & 2 == 0 else 4)

    def test_idle_restores_its_saved_step_and_steering_binds_a_fresh_row(self):
        # Stage 12 CP0. Supply low HP during the descent and insert a
        # supported small pickup. Let the actor pass detect the contact.
        seed = select(self.image)
        start(seed)
        for t in range(1, 35):
            if t == 3:
                seed.put(LIFE, 4)
            play(seed)
        self.assertEqual(0xA548, seed.word(PLAYER + 20))
        self.assertFalse(seed.byte(ITEM))
        for off, value in ((0, 1), (1, 2), (2, 4), (10, 2), (11, 0x81), (14, 0x81),
                           (19, 1), (20, 0x65), (21, 0xBB), (22, 0x12), (23, 0x84), (43, 4), (38, 240)):
            seed.put(ITEM + off, value)
        for off in (5, 8):
            seed.put(ITEM + off, seed.word(PLAYER + off), 2)
        for steer in (False, True):
            p = deepcopy(seed)
            for t in range(-2, 57):
                play(p, 0x100 if steer and 8 <= t < 12 else 0)
                self.assertEqual(t == 0, 0x01D5EE in p.trace)
                self.assertEqual(t == 10, 0x08962B in p.trace)
                self.assertEqual(4 + int(t >= 4) + int(t >= 8), p.byte(LIFE) & 127)
                self.assertEqual(0x1E if t < 5 else 0, p.byte(PLAYER + 0x73))
                cell = p.word(PLAYER + 20), p.byte(PLAYER + 23) & 127, p.byte(PLAYER + 19)
                if 0 <= t <= 9:
                    self.assertEqual((0xA54B, 30, 7), cell)
                if t == 10:
                    self.assertEqual((0xA54B, 30, 6), cell)
                if steer and t == 13:
                    self.assertEqual((0xA4D1, 0, 79), cell)
                if not steer and t in (16, 46, 47, 56):
                    self.assertEqual({16: (0xA54E, 0, 10), 46: (0xA557, 30, 1),
                                      47: (0xA55A, 30, 9), 56: (0xA55D, 0, 10)}[t], cell)


if __name__ == "__main__":
    unittest.main()
