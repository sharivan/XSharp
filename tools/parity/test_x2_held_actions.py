"""X2 player requests from the Mecha Arm and the Wheel Gator bite loop."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from test_x2_bank08_charge_switch import PLAYER, arm, empty_queues


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the local X2 USA image")
class HeldActions(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def advance(self, p):
        p.d = 0
        empty_queues(p)
        p.put(PLAYER + 0x2B, 0)
        p.run(0x089428, limit=12000)
        pointer = 0x2F0000 | p.word(PLAYER + 0x14)
        return p.word(PLAYER + 2), read(self.image, pointer + 2, 1)[0], p.byte(PLAYER + 19)

    def test_claw_command_retains_motion_words_and_loops_only_the_second_cell(self):
        p = arm(self.image, 0)
        p.put(PLAYER + 0x1A, 426, 2)
        p.put(PLAYER + 0x1C, 798, 2)
        p.run(0x08DBAC)
        self.assertEqual(0x96, p.byte(0x0A7B))
        for visit in range(50):
            self.assertEqual((0x116, 0x33 if visit < 8 else 0x34, 8 - visit % 8), self.advance(p))
            self.assertEqual((426, 798), (p.word(PLAYER + 0x1A), p.word(PLAYER + 0x1C)))
        p.put(PLAYER + 0x1A, 0, 2)
        p.put(PLAYER + 0x1C, 0, 2)
        p.run(0x08DC3C)
        self.assertEqual(0x88, p.byte(0x0A7B))
        self.assertEqual((0x208, 0x19, 3), self.advance(p))

    def test_gator_queues_feedback_only_for_surviving_bites_then_restarts_the_hold(self):
        for hp in (1, 2, 14):
            for armor in (0, 4):
                with self.subTest(hp=hp, armor=armor):
                    p = arm(self.image, 0)
                    p.put(0x1FD0, armor)
                    p.put(0x9FF, hp)
                    p.put(0x9FE, 1)
                    p.put(0x9D3, 30)
                    p.run(0x08DBE4)
                    self.assertEqual(0x80 | (hp - 1), p.byte(0x9FF))
                    if hp == 1:
                        self.assertEqual(0x8C, p.byte(0x0A7B))
                        self.assertEqual(30, p.byte(0x9D3))
                        continue
                    self.assertEqual(0x8E, p.byte(0x0A7B))
                    self.assertEqual((0, 0x000D), (p.byte(0x9D3), p.word(0x9A2 + 30)))
                    self.assertEqual((0x20E, 0x4D if armor else 0x33, 4), self.advance(p))
                    for _ in range(25):
                        self.advance(p)
                    p.run(0x08DBAC)
                    self.assertEqual((0x116, 0x33, 8), self.advance(p))
