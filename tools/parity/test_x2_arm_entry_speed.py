"""X2 USA idle jumps, immediate $50/02 and interrupted $12/00 motion."""

from copy import deepcopy
import os
import unittest

from annotated_routines import load_game
from test_x2_bank08_arm_shaft import D, play, sample, select, start


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the supplied X2 USA image")
class ArmEntrySpeed(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        game = select(load_game("X2"))
        start(game)
        for _ in range(40):
            play(game)
        cls.idle = deepcopy(game)
        game.put(0x1FD0, 2)
        for _ in range(141):
            play(game, 0x4000)
        cls.first = deepcopy(game)
        for _ in range(42):
            play(game)
        cls.second = game

    def test_jump_enters_before_the_idle_turn_or_resume_decrement(self):
        for resume in (0, 4):
            for buttons in (0x0200, 0x8200, 0xC200, 0x8280):
                p = deepcopy(self.idle)
                p.put(D + 0x4F, resume)
                play(p, buttons)
                jump = bool(buttons & 0x8000)
                self.assertEqual(p.byte(D + 0x69), 64 if jump else 0)
                self.assertEqual(p.byte(D + 0x4F), resume if jump else max(0, resume - 1))
                self.assertEqual(0x089701 in p.trace, not jump)
                if jump:
                    self.assertIn(0x089CCC if buttons & 128 else 0x0896F8, p.trace)
                    self.assertEqual((p.byte(D + 2), p.byte(D + 3)), (6, 0))
                    self.assertEqual((p.word(D + 26), p.word(D + 28)), (0, 1363))
                    play(p, buttons)
                    self.assertEqual(p.byte(D + 0x69), 0)
                    self.assertIn(0x08B970, p.trace)

    def test_second_stock_defers_steering_in_either_direction(self):
        for side, incoming in ((0x0100, 376), (0x0200, -376)):
            p = deepcopy(self.second)
            for n in range(12):
                play(p, side | (0x8000 if n < 11 else 0))
            for steering, outgoing in ((0, 0), (0x0100, 376), (0x0200, -376)):
                q = deepcopy(p)
                first = sample(q, 0, 0x4000 | steering)
                self.assertIn(0x08AF09, q.trace)
                self.assertNotIn(0x08AF48, q.trace)
                self.assertEqual((first["action"], first["step"]), (80, 2))
                self.assertEqual((first["vx"], first["vy"], first["facing"]), (incoming, 64, 64 if incoming > 0 else 0))
                next_row = sample(q, 1, steering)
                self.assertIn(0x08AF48, q.trace)
                self.assertEqual((next_row["vx"], next_row["vy"], next_row["facing"]),
                                 (outgoing, 128, 64 if (outgoing or incoming) > 0 else 0))
                self.assertEqual((next_row["x"] - first["x"], next_row["y"] - first["y"]), (outgoing, 128))

    def test_second_stock_kick_latches_new_steering_before_the_palette_restores_facing(self):
        for side, incoming in ((0x0100, 376), (0x0200, -376)):
            p = deepcopy(self.second)
            for n in range(14):
                play(p, side | (0x8000 if n < 13 else 0))
            first = sample(p, 0, 0x4000)
            self.assertEqual((first["vx"], first["vy"]), (incoming, 64))
            for steering, vx in ((0, 0), (0x0100, 376), (0x0200, -376)):
                q = deepcopy(p)
                for t in (1, 2, 3):
                    row = sample(q, t, 0x8000 | steering)
                    if t == 1:
                        self.assertLess(q.trace.index(0x08AF48), q.trace.index(0x08AF77))
                    self.assertEqual((row["action"], row["saved"]), (16, 64))
                    self.assertEqual((row["vx"], row["vy"]), (vx, 64))
                    self.assertEqual((row["x"], row["y"]), (first["x"], first["y"]))
                    self.assertEqual(row["facing"], 64 if t > 1 or (vx or incoming) > 0 else 0)

    def test_slide_writes_both_speeds_even_when_the_next_action_is_fall(self):
        for side, vx in ((0x0100, 256), (0x0200, -256)):
            for stock, game in enumerate((self.first, self.second)):
                p = deepcopy(game)
                for n in range(14):
                    play(p, side | (0x8000 if n < 13 else 0) | (0 if stock else 0x4000))
                for t in range(6 + stock):
                    request = sample(p, t, side | (0x4000 if stock and t == 0 else 0))
                self.assertEqual((request["action"], request["step"]), (18, 0))
                shot = sample(p, t + 1, side)
                self.assertLess(p.trace.index(0x089BB1), p.trace.index(0x08BE91))
                self.assertLess(p.trace.index(0x08BE91), p.trace.index(0x08B797))
                self.assertEqual((shot["action"], shot["step"], shot["pose"]), (8, 0, 48))
                self.assertEqual((shot["x"], shot["y"]), (request["x"], request["y"]))
                self.assertEqual((shot["vx"], shot["vy"]), (vx, 512))

    def test_a_live_charged_count_gates_charge_after_the_second_press(self):
        p = deepcopy(self.second)
        for n in range(12):
            play(p, 0x0200 | (0x8000 if n < 11 else 0))
        for occupied in (0, 1):
            q = deepcopy(p)
            # Vary only the two counters observed by the player dispatch.
            q.put(D + 0x35, occupied)
            q.put(D + 0x7D, occupied)
            row = sample(q, 0, 0x4000)
            self.assertLess(q.trace.index(0x08BDDF), q.trace.index(0x08BBD7))
            self.assertIn(0x08AF09, q.trace)
            self.assertEqual((row["action"], row["vx"], row["vy"], row["facing"]), (80, -376, 64, 0))
