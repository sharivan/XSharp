"""X2 USA Neo Sigma decisions, hits and succession probes."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import Probe
from test_x2_bank29_violen import SHOT, center_buster
from test_x2_bank2a_neo import neo_room, neo_step
from test_x2_boss_victory import STATUS, clear_queues
from test_x2_room_effects import NEO, VIRUS


def combat(image):
    """Resume after the normal loader. Supply the opening's final admission state."""
    p = neo_room(image)
    p.d = NEO
    p.put(NEO + 3, 1)
    p.run(0x2ADF28)
    p.a = 10
    p.run(0x2AA800, limit=30000)
    p.put(NEO + 1, 2)
    p.put(NEO + 2, 0, 2)
    p.put(NEO + 5, 3776, 2)
    p.put(NEO + 8, 3487, 2)
    p.put(NEO + 14, 0x81)
    p.put(NEO + 39, 32)
    p.put(0x09CC, 14)
    p.put(0x1F1F, NEO, 2)
    return p


def active_scan(p):
    """Run weapons, projectiles and enemies with a stationary player target."""
    p.d = 0
    clear_queues(p)
    p.run(0xCE8C, stop={0xCF10}, limit=30000, hooks={0x089428: lambda c: None})


def centered_hit(p, seed, hp):
    p.put(0x09D6, seed, 2)
    center_buster(p, NEO, hp)
    active_scan(p)


def succession(image):
    """Tick zero is the verified fatal shot. Advance the player on all later scans.

    Apply the status bytes measured separately for the shared palette task.
    neo_step supplies a loader acknowledgement and ordered visits through
    the small-effect pass. No device timing or real frame counts are implied.
    """
    p = combat(image)
    centered_hit(p, 0, 1)
    yield 0, p, p.trace
    registered = None
    for t in range(1, 731):
        if registered is not None:
            age = t - registered - 1
            p.put(0x58, next(s for u, s in reversed(STATUS) if age >= u))
        trace, _ = neo_step(p, t)
        if 0x2AC016 in trace:
            registered = t
        yield t, p, trace


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank2ANeoCombat(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_all_nibbles_in_each_distance_and_health_region(self):
        positions = ((3631, 3456, 0), (3792, 3456, 0), (3631, 3455, 1), (3792, 3455, 1),
                     (3632, 3455, 2), (3791, 3455, 2))
        cuts = ((12, 14, 16), (2, 6, 16), (2, 14, 16), (2, 4, 8), (2, 4, 12), (3, 7, 10))
        for x, y, region in positions:
            for hp in (1, 15, 16, 32, 0x81):
                row = cuts[region + (3 if hp < 16 else 0)]
                for seed in range(16):
                    p = self.probe(NEO)
                    p.put(0x09DD, x, 2)
                    p.put(0x09E0, y, 2)
                    p.put(0x09D6, seed, 2)
                    p.put(NEO + 39, hp)
                    p.put(NEO + 54, 1)
                    p.run(0x2AE1DF)
                    self.assertEqual(p.byte(NEO + 56), region)
                    self.assertEqual(tuple(p.byte(k) for k in (0, 2, 4)), row)
                    self.assertEqual(p.trace.count(0x08CB42), 1)
                    expected = (2, 8, 10, 6)[sum(seed >= threshold for threshold in row)]
                    self.assertEqual((p.word(NEO + 2), p.byte(NEO + 40), p.byte(NEO + 54)), (expected, 27, 0))

    def test_identical_first_buster_hits_after_the_selected_action_updates_its_row(self):
        initial = combat(self.image)
        for seed, action, shape in ((0, 0x2AE249, 0xDC37), (2, 0x2AE39F, 0xDC37),
                                    (4, 0x2AE4F7, 0xDC2D), (8, 0x2AE300, 0xDC2D)):
            for hp in (1, 2):
                p = deepcopy(initial)
                centered_hit(p, seed, hp)
                self.assertEqual((p.word(SHOT + 5), p.word(SHOT + 8)), (3776, 3487))
                self.assertEqual(p.word(NEO + 32), shape)
                self.assertEqual(p.trace.count(0x2AE1BF), 2)
                self.assertLess(p.trace.index(0x2AE1DF), p.trace.index(action))
                self.assertLess(p.trace.index(action), p.trace.index(0x08D79A))
                self.assertEqual(0x08D752 in p.trace, seed != 0)
                if seed == 8:
                    self.assertEqual((p.byte(NEO + 40), p.byte(NEO + 39), p.byte(NEO + 1)), (0, hp, 2))
                    self.assertIn(0x2AE311, p.trace)
                    self.assertNotIn(0x2AE675, p.trace)
                else:
                    self.assertEqual((p.byte(NEO + 40), p.byte(NEO + 39), p.byte(NEO + 1)),
                                     (27, 128, 4) if hp == 1 else (5, 129, 2))
                    self.assertEqual(p.byte(NEO + 55), 0 if hp == 1 else 59)
                    self.assertEqual(p.byte(0x1F1D), int(hp == 1))

    def test_both_walls_pause_before_reversal_then_land_and_redispatch(self):
        initial = combat(self.image)
        for x, wall, side, vx in ((3776, 3806, 1, 1024), (3648, 3617, 2, -1024)):
            p = deepcopy(initial)
            p.put(NEO + 5, x, 2)
            p.put(0x09D6, 12, 2)
            for tick in range(179):
                active_scan(p)
                if tick <= 7:
                    self.assertEqual((p.word(NEO + 5), p.word(NEO + 2)), (x + tick * (vx // 256), 0x0208))
                if 8 <= tick <= 23:
                    self.assertEqual((p.word(NEO + 5), p.word(NEO + 8), p.byte(NEO + 43)), (wall, 3462, side))
                    self.assertEqual(p.byte(NEO + 17) & 64, 0 if side == 1 else 64)
                if tick == 8:
                    self.assertLess(p.trace.index(0x00D919), p.trace.index(0x08CD5E))
                    self.assertEqual((p.word(NEO + 2), p.word(NEO + 26), p.word(NEO + 28)), (0x0408, vx & 65535, 672))
                if tick == 23:
                    self.assertEqual((p.word(NEO + 2), p.word(NEO + 26), p.word(NEO + 28), p.byte(NEO + 52)),
                                     (0x0608, -vx & 65535, 896, 20))
                if tick == 43:
                    self.assertEqual((p.word(NEO + 2), p.word(NEO + 5), p.word(NEO + 8), p.byte(NEO + 52)),
                                     (0x0808, wall - 20 * (vx // 256), 3159, 80))
                    self.assertLess(p.trace.index(0x2AE430), p.trace.index(0x2AE43B))
                if tick == 123:
                    self.assertEqual((p.word(NEO + 2), p.word(NEO + 5), p.word(NEO + 8), p.word(NEO + 32)),
                                     (0x0A08, 3712, 3136, 0xDC55))
                if tick == 141:
                    self.assertEqual((p.word(NEO + 2), p.byte(0x1F60), p.word(NEO + 8)), (0x0C08, 2, 3392))
                if tick == 156:
                    self.assertEqual((p.word(NEO + 2), p.byte(NEO + 43), p.word(NEO + 8), p.word(NEO + 32)),
                                     (0x0E08, 4, 3488, 0xDC2D))
                if tick == 178:
                    self.assertEqual([site for site in p.trace if site in (0x2AE4DD, 0x2AE1DF, 0x2AE39F, 0x2AE644)],
                                     [0x2AE4DD, 0x2AE1DF, 0x2AE39F, 0x2AE644])
                    self.assertEqual((p.word(NEO + 2), p.word(NEO + 26), p.word(NEO + 32)), (0x0208, 1024, 0xDC37))

    def test_reversal_is_a_word_negation_and_wait_requires_two(self):
        for speed in (0, 1, -1, 1024, -1024, -32768):
            p = self.probe(NEO)
            p.put(NEO + 26, speed, 2)
            p.run(0x2AE402, stop={0x2AE413})
            self.assertEqual((p.word(NEO + 26), p.word(NEO + 28), p.m), (-speed & 65535, 896, 8))
        for count in (0, 1, 2, 3, 4, 255):
            p = self.probe(NEO)
            p.put(NEO + 22, 0x94)
            p.put(NEO + 3, 10)
            p.put(0x1F60, count)
            p.run(0x2AE4A0)
            self.assertEqual((p.byte(NEO + 3), p.word(NEO + 8)), (12, 3392) if count == 2 else (10, 0))

    def test_eight_delays_use_only_three_draw_bits(self):
        for seed in range(16):
            p = self.probe(NEO)
            p.put(NEO + 52, 1)
            p.put(NEO + 8, 3000, 2)
            p.put(0x09D6, seed, 2)
            p.run(0x2AE426)
            self.assertEqual(p.byte(NEO + 52), (60, 70, 90, 120, 80, 60, 100, 150)[seed & 7])
            self.assertEqual((p.word(0x1322), p.word(0x1320), p.word(NEO + 8)), (0x062F, 3000, 2744))

    def test_replacement_relative_slot_controls_which_scan_consumes_ba(self):
        for d, slot in ((NEO, VIRUS), (VIRUS, NEO)):
            p = self.probe()
            p.put(d, 1)
            p.put(d + 1, 6)
            p.put(d + 2, 1)
            p.put(d + 10, 0x67)
            p.put(0x0A03, 4)
            p.run(0xCEE4, stop={0xCEF1}, limit=8500)
            self.assertEqual((p.byte(d), p.byte(slot + 10), p.byte(slot + 2)), (0, 0x5E, 2 if slot > d else 0))
            self.assertEqual((0x2AD101 in p.trace, p.byte(0x0A7B)), (True, 0xBA) if slot > d else (False, 0))
            if slot < d:
                p.run(0xCEE4, stop={0xCEF1}, limit=8500)
                self.assertIn(0x2AD101, p.trace)
                self.assertEqual((p.byte(slot + 2), p.byte(0x0A7B)), (2, 0xBA))

    def test_lethal_visit_through_the_second_form_gate(self):
        marks = {0: (4, 0, 0), 1: (4, 0x0200, 0), 61: (4, 2, 0), 62: (4, 0x0202, 0),
                 551: (4, 0x0402, 1), 583: (4, 4, 1), 643: (4, 4, 255), 644: (6, 0, 255), 645: (6, 1, 255)}
        commands = {1: 0x98, 61: 0x9E, 645: 0x9E, 646: 0xBA}
        for t, p, trace in succession(self.image):
            self.assertEqual(p.byte(0x1F72), int(t >= 730))
            self.assertEqual(p.byte(0x1F1D), int(t < 644))
            self.assertEqual(p.word(0x1F1F), NEO if t < 730 else 0)
            self.assertEqual(p.byte(0x0A7B), commands.get(t, 0))
            self.assertEqual(p.byte(VIRUS + 10), 0 if t < 646 else 0x5E)
            self.assertEqual(0x2AC016 in trace, t == 62)
            if t in marks:
                self.assertEqual((p.byte(NEO + 1), p.word(NEO + 2), p.byte(NEO + 0x33)), marks[t])
            if t == 0:
                self.assertIn(0x2AE675, trace)
            if t == 644:
                self.assertIn(0x2AE55D, trace)
            if t == 646:
                self.assertEqual([pc for pc in trace if pc in (0x089428, 0x2AE589, 0x2AD101)],
                                 [0x089428, 0x2AE589, 0x2AD101])
                self.assertEqual((p.byte(NEO), p.word(0x09DD), p.word(0x09E0)), (0, 3751, 3493))
            if t == 729:
                self.assertEqual((p.word(0x09DA), p.word(0x09DD), p.byte(VIRUS + 2)), (0x083A, 3633, 4))
            if t == 730:
                self.assertIn(0x2AD124, trace)
                self.assertEqual((p.byte(VIRUS + 2), p.byte(VIRUS + 39), p.byte(0x0895)), (6, 64, 1))

    def test_introduction_speeds_are_signed_pairs_from_thirteen_words(self):
        for ordinal in range(26):
            p = self.probe(0x1318)
            p.put(0x1318, 1)
            p.put(0x1322, 0x0C2F, 2)
            p.put(0x132E, 0x94)
            p.put(0x134F, ordinal)
            p.run(0x2AEA40, stop={0x2AEC17})
            speed = 1280 + 128 * (ordinal // 2)
            x, v = (3680, speed) if ordinal % 2 == 0 else (3872, -speed)
            self.assertEqual((p.pc, p.word(0x131D), p.word(0x1332), p.word(0x1334)),
                             (0x2AEC17, x, v & 65535, 0))
