"""Crystal Snail projectile turns using the stage-six foreground (X2 USA)."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X
from test_x2_bank07_snail_contact import BODY, SHELL, body_turn, drain, ready


def launch(p, x, y, right, seed):
    p.d = BODY
    p.p |= M | X
    p.put(BODY + 5, x + (-37 if right else 37), 2)
    p.put(BODY + 8, y, 2)
    p.put(BODY + 57, 64 if right else 0)
    p.put(0x09D6, seed, 2)
    p.run(0x07BEC7)


def player(p, x, y, left):
    p.put(0x09DD, x, 2)
    p.put(0x09E0, y, 2)
    p.put(0x09DF, 117)
    p.put(0x09E9, 0 if left else 64)
    p.put(0x09D8, 1)
    p.put(0x09D9, 2)
    p.put(0x09DA, 0)
    p.put(0x09FF, 16)
    p.put(0x09F8, 0xA153, 2)


def projectile_pass(p, turn):
    # The dispatcher keeps the previous integer position for the sweep.
    p.d = 0
    p.p |= M | X
    p.put(0x09CC, turn & 255)
    drain(p)
    p.run(0xD15A, limit=30000)


def volley(base):
    p = deepcopy(base)
    launch(p, 5560, 640, False, 1)
    launch(p, 5448, 640, True, 1)
    player(p, 5504, 712, True)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2CrystalSnailDisplay(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.base = ready(load_game("X2"))

    def test_spin_up_publishes_a_complete_page_before_subtracting_the_rate(self):
        for right in (False, True):
            p = deepcopy(self.base)
            p.put(0x09DD, 5620 if right else 5420, 2)
            p.put(0x09E0, 687, 2)
            p.put(0x09D6, 1, 2)
            p.put(0x1F55, 8)
            for turn in range(56):
                if turn == 2:
                    p.put(0x1F55, 0)
                body_turn(p, turn)
                if turn < 49:
                    continue
                age = turn - 49
                self.assertEqual(64 if right else 0, p.byte(BODY + 57))
                self.assertEqual(3 if age in (2, 3) else 2, p.byte(BODY + 23))
                self.assertEqual([] if age == 0 else [3 + (age - 1) % 3], p.copies)
                self.assertEqual(0 if age < 3 else 511 if age < 6 else 508, p.word(BODY + 59))
                self.assertEqual(age in (3, 6), 0x07BE4C in p.trace)
                if 0x07BE4C in p.trace:
                    self.assertLess(p.trace.index(0x07BE4C), p.trace.index(0x07BE58))

    def test_opposing_volleys_pass_through_each_other_then_splash_at_the_wall(self):
        p = volley(self.base)
        slots = [SHELL + 64 * i for i in range(6)]
        self.assertEqual([3, 2, 1] * 2, [p.byte(d + 11) for d in slots])
        isolated = [deepcopy(p), deepcopy(p)]
        for i, d in enumerate(slots):
            isolated[1 - i // 3].put(d, 0, 2)
        for turn in range(109):
            for trial in (p, *isolated):
                projectile_pass(trial, turn)
                self.assertEqual(0, trial.byte(0x1F55))
            for i, d in enumerate(slots):
                other = isolated[i // 3]
                self.assertEqual(bytes(other.byte(d + k) for k in range(64)),
                                 bytes(p.byte(d + k) for k in range(64)), (turn, hex(d)))
            for i, (speed, crossing) in enumerate(((5, 12), (3, 19), (2, 28))):
                if abs(turn - crossing) <= 1:
                    self.assertEqual((5560 - speed * turn, 5448 + speed * turn),
                                     tuple(p.word(slots[j] + 5) for j in (i, i + 3)))
            for d, corrected, offset, side, phase in ((slots[0], 5402, -8, 2, 6), (slots[3], 5605, 8, 1, 4)):
                if 32 <= turn <= 59:
                    self.assertEqual((corrected + (0 if turn < 34 else offset), 641, side,
                                      0 if turn == 32 else phase, int(turn >= 34),
                                      2 if turn < 59 else 4, 64 if side == 1 else 0),
                                     (p.word(d + 5), p.word(d + 8), p.byte(d + 43), p.byte(d + 2),
                                      p.byte(d + 3), p.byte(d + 1), p.byte(d + 17) & 64), (turn, hex(d)))
                if turn == 60:
                    self.assertEqual(0, p.word(d))
            self.assertEqual(turn < 108, any(p.byte(d) for d in slots))

    def test_capture_checks_the_unswept_coordinate_first(self):
        p = volley(self.base)
        for turn in range(32):
            projectile_pass(p, turn)
        for d, x, delta, corrected in ((SHELL, 5400, 1, 5402), (SHELL + 192, 5608, -1, 5605)):
            for gap in (13, 14, 15, 16):
                with self.subTest(d=hex(d), gap=gap):
                    trial = deepcopy(p)
                    player(trial, x + delta * gap, 641, delta > 0)
                    projectile_pass(trial, 32)
                    self.assertIn(0x02DA29, trial.trace)
                    self.assertIn(0x08D752, trial.trace)
                    self.assertEqual(corrected, trial.word(d + 5))
                    self.assertEqual((8, 0x96, 8) if gap <= 14 else (0, 0, 0),
                                     (trial.byte(d + 2), trial.byte(0x0A7B), trial.byte(0x1F55)))

    def test_only_one_crystal_holds_the_visible_player_and_copies_pre_motion_y(self):
        heights = {27: (646, 650, 16), 35: (682, 687, 16), 36: (687, 684, 240),
                   52: (683, 687, 240), 53: (687, 687, 64)}
        for left in (True, False):
            p = deepcopy(self.base)
            player(p, 5424, 620, left)
            launch(p, 5424 - 5 if left else 5424 + 5, 620, left, 0)
            for turn in range(54):
                if turn >= 2:
                    p.d = 0x09D8
                    p.p |= M | X
                    p.run(0x08A726)
                previous = p.word(SHELL + 8)
                projectile_pass(p, turn)
                if turn == 1:
                    self.assertEqual(1, p.trace.count(0x08D752))
                    self.assertEqual((0x96, 8, 8, 0, 0),
                                     (p.byte(0x0A7B), p.byte(0x1F55), p.byte(SHELL + 2),
                                      p.byte(SHELL + 66), p.byte(SHELL + 130)))
                if turn >= 2:
                    self.assertEqual(0 if left else 64, p.byte(SHELL + 17) & 64)
                    self.assertIn(p.byte(0x09EF), (0xB3, 0xB4))
                    self.assertEqual((5424, 117), (p.word(0x09DD), p.byte(0x09DF)))
                if 0x02DBAD in p.trace:
                    self.assertEqual(previous, p.word(0x09E0))
                if turn in heights:
                    self.assertEqual(heights[turn], (p.word(0x09E0), p.word(SHELL + 8), p.byte(SHELL + 7)))
                if turn in (36, 53):
                    self.assertIn(0x08DFA9, p.trace)
                    self.assertEqual((30, 3, 1, 1, 0),
                                     tuple(p.byte(a) for a in (0x1E8A, 0x1E93, 0x1E8F, 0x1E91, 0x1E95)))
            self.assertEqual((6, 50), (p.byte(SHELL + 3), p.byte(SHELL + 56)))

    def test_detached_shell_inherits_only_the_vacated_projectile_fractions(self):
        for fx, fy in ((0, 0), (81, 192)):
            p = deepcopy(self.base)
            player(p, 5424, 620, True)
            p.d = BODY
            p.p |= M | X
            p.put(BODY + 4, 31)
            p.put(BODY + 5, 5552, 2)
            p.put(BODY + 57, 0)
            p.put(SHELL + 4, fx)
            p.put(SHELL + 7, fy)
            p.run(0x07BF9D)
            self.assertEqual(SHELL, p.word(0x1F56))
            self.assertEqual((0x0D, 5552, fx, 681, fy),
                             (p.byte(SHELL + 10), p.word(SHELL + 5), p.byte(SHELL + 4),
                              p.word(SHELL + 8), p.byte(SHELL + 7)))
            for turn in range(14):
                projectile_pass(p, turn)
                self.assertEqual(4, p.byte(SHELL + 18))
                if turn < 13:
                    self.assertEqual((681, fy), (p.word(SHELL + 8), p.byte(SHELL + 7)))
                if turn == 12:
                    self.assertIn(0x08DF87, p.trace)
            self.assertEqual((678, 0, 960) if fy else (677, 64, 960),
                             (p.word(SHELL + 8), p.byte(SHELL + 7), p.word(SHELL + 28)))
            for turn in range(14, 47):
                projectile_pass(p, turn)
                if turn == 44:
                    self.assertEqual((685, fy, 0), (p.word(SHELL + 8), p.byte(SHELL + 7), p.byte(SHELL + 43)))
                if turn in (45, 46):
                    self.assertEqual(turn == 45, 0x08D261 in p.trace)
                    self.assertEqual((686 if turn == 45 else 684, (fy + 64) & 255, 4 if turn == 45 else 0,
                                      0xFBC0 if turn == 45 else 512),
                                     (p.word(SHELL + 8), p.byte(SHELL + 7), p.byte(SHELL + 43),
                                      p.word(SHELL + 28)))


if __name__ == "__main__":
    unittest.main()
