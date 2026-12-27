"""X2 and X3 USA. Action $0E, previous contact, terminal marker and body row."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from test_x2_bank08_charge_switch import PLAYER, arm, empty_queues
from test_x3_player_actions import player, visit


def recoil(image, game, body, *, held=0, contact=0, when=2, limit=32):
    """Inject the resolved terrain result, not the saved copy at +$5E."""
    p = arm(image, 0) if game == 2 else player(image, action=14)
    p.put(PLAYER + 2, 14, 2)
    p.put(PLAYER + 0x69, 64)
    p.put(0x1FD0 if game == 2 else 0x1FD1, 4 if body else 0)
    for t in range(1, limit + 1):
        p.put(PLAYER + 0x37, held if t == when else 0)
        flags = contact if t == when else 0
        if game == 2:
            p.d = 0
            empty_queues(p)
            p.put(PLAYER + 0x2B, flags)
            p.run(0x089428, limit=12000)
        else:
            visit(p, flags)
        yield p
        if p.byte(PLAYER + 2) != 14:
            return


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2") and os.environ.get("XSHARP_TEST_ROM_X3"),
                     "Requires local X2 and X3 USA images")
class RecoilContact(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {game: load_game(f"X{game}") for game in (2, 3)}

    def test_only_the_matching_held_side_requests_slide_after_the_initializer(self):
        for game, image in self.images.items():
            for body in (False, True):
                for held, contact in ((1, 1), (2, 2), (1, 2), (2, 1), (0, 1), (1, 0), (1, 4), (2, 6)):
                    for when in (1, 2, 5):
                        with self.subTest(game=game, body=body, held=held, contact=contact, when=when):
                            p = list(recoil(image, game, body, held=held, contact=contact, when=when, limit=when))[-1]
                            exit_to_wall = bool(when > 1 and held & contact & 3)
                            self.assertEqual(p.byte(PLAYER + 0x5E), contact)
                            self.assertEqual(p.word(PLAYER + 2), 0x12 if exit_to_wall else 0x020E)
                            self.assertEqual(p.byte(PLAYER + 0x6B), 60 if exit_to_wall else 0)
                            self.assertEqual(p.byte(PLAYER + 15), int(when == 5 and not exit_to_wall))
                            self.assertEqual(p.byte(PLAYER + 19), {1: 4, 2: 3, 5: 1}[when])
                            self.assertEqual((0x089A58 if game == 2 else 0x0486C1) in p.trace, exit_to_wall)

    def test_body_selects_a_different_image_row_and_shorter_impulse_before_recovery(self):
        for game, image in self.images.items():
            for body in (False, True):
                with self.subTest(game=game, body=body):
                    terminal = 21 if body else 30
                    rows = []
                    for t, p in enumerate(recoil(image, game, body, held=1, contact=1, when=terminal + 1), 1):
                        if t == 1:
                            self.assertEqual(p.word(PLAYER + 0x1A), 0xFF76)
                            self.assertEqual(p.word(PLAYER + 0x1C), 0x100 if body else 0x200)
                        if t <= terminal:
                            pointer = (0x2F0000 if game == 2 else 0x3F0000) | p.word(PLAYER + 0x14)
                            rows.append((read(image, pointer + 2, 1)[0], p.byte(PLAYER + 19), p.byte(PLAYER + 15)))
                    self.assertEqual(t, terminal + 1)
                    base = 0x4D if body else 0x33
                    self.assertEqual(rows[0], (base, 4, 0))
                    self.assertEqual(rows[4], (base + 1, 1, 1))
                    self.assertEqual(rows[6], (base + 2, 2, 64))
                    self.assertEqual(rows[16], (base + 1, 4 if body else 13, 0))
                    self.assertEqual(rows[-1], (base, 4, 128))
                    self.assertEqual(p.word(PLAYER + 2), 0x0208)
                    self.assertEqual(p.byte(PLAYER + 0x6B), 60)
