"""Exercise X2's room countdown and the original $1A player until departure."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X
from test_x2_boss_victory import clear_queues, stage_fixture

PLAYER = 0x09D8


def signal(terrain, stage=8, variant=0, bypass=0, admitted=1, hp=16):
    p = deepcopy(terrain)
    # Fix a supported player 100 pixels from the left and 192 from the
    # top. Other actors are isolated here. test_x2_gator_wave runs the oil.
    for address, value in (
        (0x09D8, 1), (0x09D9, 2), (0x09E9, 64), (0x09FF, hp), (0x1FD1, 16),
        (0x1F22, 2), (0x0A03, 4), (0x1E58, 1), (0x1F44, 2),
        (0x1F39, admitted), (0x1FAE, variant), (0x1FAD, stage), (0x1FD4, bypass),
        (0x1F36, 1), (0xD1, 6), (0xD2, 4)
    ):
        p.put(address, value)
    for address, value in ((0x09DD, 3940), (0x09E0, 1472), (0x1E5D, 3840), (0x1E60, 1280)):
        p.put(address, value, 2)
    p.d = 0
    p.p |= M | X
    p.run(0x990B)
    return p


def visit(p):
    # Stop immediately after the player call or at the timeout branch
    # before the PPU read. The partial call does not unwind the CPU stack.
    p.s = 0x1FF
    p.d = 0
    p.p |= M | X
    clear_queues(p)
    p.put(PLAYER + 0x2B, 4)
    commands = []
    p.run(0x99E8, stop={0xCEA8, 0x99FB},
          hooks={0x8457: lambda cpu: commands.append(cpu.a & 255)}, limit=9000)
    return commands


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2VictoryDeparture(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.terrain = stage_fixture(load_game("X2"), 8)[1]

    def test_cf0_uses_the_gate_from_stage_selection_before_victory(self):
        route = deepcopy(self.terrain)
        route.put(0x1FAD, 0)
        route.put(0x1FD4, 0)
        route.d = 0
        route.p |= M | X
        route.run(0x9700)
        self.assertEqual((1, 4), (route.byte(0x1FD4), route.byte(0xD2)))
        p = signal(route, stage=0, bypass=route.byte(0x1FD4))
        for t in range(1, 46):
            self.assertEqual([], visit(p), t)
            self.assertNotEqual(10, p.byte(PLAYER + 3), t)
            self.assertNotIn(0x08B206, p.trace, t)
            self.assertEqual(t == 44, 0x08B21C in p.trace, t)
            self.assertEqual(36 <= t < 44, p.byte(PLAYER + 3) == 12, t)
            self.assertEqual(t >= 44, p.byte(PLAYER + 3) == 14, t)

    def test_setup_cue_and_expiration_use_independent_guards(self):
        for stage, seed, cleared, admitted, cue, expiry, wait, depart in (
            (0, 0, 0, 1, 0, 0, 300, 358),
            (8, 0, 0, 1, 0, 0, 300, 358), (8, 0, 1, 1, 0, 0, 36, 36),
            (8, 0, 0, 0, 0, 0, 36, 36), (7, 5, 0, 1, 5, 5, 36, 36),
            (6, 5, 0, 1, 0, 0, 36, 94), (5, 0, 0, 1, 5, 0, 300, 358),
            (4, 0, 0, 1, 0, 5, 300, 300), (9, 0, 1, 1, 0, 0, 300, 358),
            (10, 0, 0, 1, 0, 0, 300, 358), (11, 0, 0, 0, 0, 0, 36, 36),
            (11, 5, 0, 1, 5, 5, 36, 36),
        ):
            with self.subTest(stage=stage, variant=seed, cleared=cleared, admitted=admitted):
                p = signal(self.terrain, stage, seed, cleared, admitted)
                self.assertEqual(480, p.word(0xD6))
                rise = depart + 8
                for t in range(1, rise + 26):
                    if t == 4:
                        p.put(0x1FAE, cue)
                    if t == wait:
                        p.put(0x1FAE, expiry)
                    commands = visit(p)
                    play = t == 4 and admitted and cue != 5 and (stage >= 9 or not cleared)
                    self.assertEqual([0x24] if play else [], commands, t)
                    self.assertEqual(480 - t, p.word(0xD6), t)
                    self.assertEqual(t == wait + 9 and depart > wait, 0x08B206 in p.trace, t)
                    self.assertEqual(t == rise, 0x08B21C in p.trace, t)
                    self.assertEqual(3940, p.word(PLAYER + 5), t)
                    self.assertEqual(1472 * 256 - max(t - rise, 0) * 2726,
                                     p.word(PLAYER + 8) * 256 + p.byte(PLAYER + 7), t)
                    self.assertEqual((376 if 2 <= t < rise else 0, 2726 if t >= rise else 0),
                                     (p.word(PLAYER + 26), p.word(PLAYER + 28)), t)
                    self.assertEqual(255 if t == rise + 25 else 1, p.byte(0x1F36), t)
                    phase = next(state for start, state in ((rise + 25, 0), (rise, 14), (depart, 12),
                                                            (wait, 10), (4, 8), (3, 6), (2, 4), (1, 0))
                                 if t >= start)
                    self.assertEqual(phase, p.byte(PLAYER + 3), t)

    def test_death_precedes_the_gator_signal(self):
        for hp in (0, 1, 16, 128):
            p = signal(self.terrain, hp=hp)
            self.assertEqual(8 if hp else 6, p.byte(0xD2))
            self.assertEqual(bool(hp), 0x9929 in p.trace)
            self.assertEqual(0xE0 if hp else 0xF0, p.byte(0xD6))

    def test_post_move_integer_boundaries_and_timeout(self):
        base = signal(self.terrain, variant=5)
        for _ in range(44):
            visit(base)
        for dx, dy, visible in ((-65, 0, False), (-64, 0, True), (319, 0, True), (320, 0, False),
                                (0, -65, False), (0, -64, True), (0, 287, True), (0, 288, False)):
            p = deepcopy(base)
            p.put(PLAYER + 5, 3840 + dx, 2)
            p.put(PLAYER + 4, 255)
            origin = (1280 + dy) * 256 + 255 + 2726
            p.put(PLAYER + 8, origin >> 8, 2)
            p.put(PLAYER + 7, origin & 255)
            visit(p)
            self.assertEqual((1280 + dy, 255), (p.word(PLAYER + 8), p.byte(PLAYER + 7)))
            self.assertEqual(1 if visible else 255, p.byte(0x1F36))
        base.put(0xD6, 1, 2)
        visit(base)
        self.assertEqual(0, base.word(0xD6))
        self.assertNotIn(0xCE73, base.trace)
        self.assertNotIn(0xD25A, base.trace)

    def test_player_script_and_victory_glint_share_the_capsule_marker(self):
        p = signal(self.terrain)
        for t in range(1, 371):
            visit(p)
            if t < 3:
                continue
            image, clock, flag = (
                (0, 80, 0) if t < 300 else
                (80, 308 - t, 0) if t < 308 else
                (80, 1, 1) if t == 308 else
                (80, 357 - t, 0) if t < 357 else
                (80, 32, 128) if t == 357 else
                (62 + t - 358, 1, 0) if t < 363 else
                (61, 365 - t, 0) if t < 365 else
                (61, 255, 128) if t == 365 else
                (60, 254, 128))
            self.assertEqual((image, clock, flag), (p.byte(PLAYER + 0x17) & 127,
                             p.byte(PLAYER + 0x13), p.byte(PLAYER + 0x0F)), t)
            if t == 308:
                before = deepcopy(p)
            self.assertEqual(t == 309, 0x08BFD0 in p.trace, t)

        for busy in (0, 17, 39, 40):
            p = deepcopy(before)
            for i in range(40):
                a = 0x1818 + 32 * i
                p.put(a, int(i < busy), 2)
                p.put(a + 4, 154)
                p.put(a + 7, 131)
            p.put(PLAYER + 4, 186)
            p.put(PLAYER + 7, 11)
            p.put(0x7F839B, 0)
            p.put(0x7F829B, 0)
            visit(p)
            self.assertLess(p.trace.index(0x08B206), p.trace.index(0x8707))
            self.assertLess(p.trace.index(0x8707), p.trace.index(0xDA97))
            controls = p.byte(0x7F839B), p.byte(0x7F829B)
            self.assertEqual((48, 16) if busy < 40 else (0, 0), controls)
            self.assertEqual(min(40, busy + 1), sum(p.byte(a) for a in range(0x1818, 0x1D18, 32)))
            if busy < 40:
                a = 0x1818 + busy * 32
                self.assertEqual((0x10, 0x22, 64), (p.byte(a + 10), p.byte(a + 11), p.byte(a + 17)))
                self.assertEqual((3940, 154, 1472, 131),
                                 (p.word(a + 5), p.byte(a + 4), p.word(a + 8), p.byte(a + 7)))


if __name__ == "__main__":
    unittest.main()
