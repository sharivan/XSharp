"""X2 USA Crystal Snail hide, rise, landing and volley probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X, Probe
from test_x2_bank07_snail_contact import BODY, SHELL, SHOT, actor_pass, body_turn, commands, ready


def _ground_shot(p, stock):
    # First ground stock path. Supply the marker and a stock value. Let the
    # actual allocator and initializer determine whether to publish a pulse.
    p.d = 0x09D8
    p.p |= M | X
    p.put(p.d + 17, 0)
    p.put(p.d + 15, 64)
    p.put(p.d + 142, stock)
    p.run(0x08A7FD, stop={0x08A814})
    return 0x08B06B in p.trace


def hide_samples(image):
    """Weapon allocation pulses at 1, 32 and 33. No player movement."""
    p = ready(image)
    rows = []
    for t in range(63):
        p.put(0x1F1E, 0)
        issued = False
        if t in (1, 32, 33):
            p.put(0x09D6, 8 if t == 33 else 1, 2)
            issued = _ground_shot(p, 2 if t == 32 else 1)
        actor_pass(p, t)
        rows.append(dict(t=t, issued=issued, pulse=p.byte(0x1F1E), action=p.byte(BODY + 2),
                         phase=p.byte(BODY + 3), timer=p.byte(BODY + 51), group=p.byte(BODY + 22),
                         sheltered=bool(p.byte(BODY + 58) & 64), draws=p.trace.count(0x08CB42)))
    return rows


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank07SnailActions(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_ground_stock_allocation_reaches_the_hide_countdown(self):
        r = hide_samples(self.image)
        self.assertEqual([(1, 2), (32, 4), (33, 2)], [(q["t"], q["pulse"]) for q in r if q["issued"]])
        self.assertEqual([1, 32, 33], [q["t"] for q in r if q["draws"]])
        for t, action, phase, timer, group, shelter in (
                (1, 2, 0, 29, 46, False), (2, 2, 2, 29, 46, False), (11, 2, 4, 29, 47, True),
                (31, 2, 6, 30, 47, True), (32, 2, 6, 59, 47, True), (33, 2, 8, 58, 46, False),
                (61, 0, 0, 58, 46, False), (62, 0, 1, 30, 46, False)):
            self.assertEqual((action, phase, timer, group, shelter),
                             tuple(r[t][k] for k in ("action", "phase", "timer", "group", "sheltered")))
        p = ready(self.image)
        body_turn(p, 0)
        for slot in range(SHOT, 0x1318, 64):
            p.put(slot, 0x0100, 2)
        self.assertFalse(_ground_shot(p, 1))
        # Do not dispatch the artificial weapon headers.
        body_turn(p, 1)
        self.assertEqual((0, 0, 29), (p.byte(0x1F1E), p.byte(BODY + 2), p.byte(BODY + 51)))
        self.assertNotIn(0x08CB42, p.trace)

    def test_hide_decrements_before_testing_the_pulse_with_byte_wrap(self):
        for timer, pulse, draw, after, phase, count in (
                (1, 1, 1, 0, 8, 0), (2, 0, 1, 1, 6, 0), (30, 1, 0, 29, 8, 1),
                (227, 1, 1, 0, 6, 1), (0, 0, 1, 255, 6, 0), (0, 1, 1, 29, 6, 1)):
            p = self.probe(BODY)
            p.put(0x1F1E, pulse)
            p.put(0x09D6, draw, 2)
            p.put(BODY + 3, 6)
            p.put(BODY + 51, timer)
            p.put(BODY + 58, 64)
            p.run(0x07B720)
            self.assertEqual((after, phase, count, phase == 6),
                             (p.byte(BODY + 51), p.byte(BODY + 3), p.trace.count(0x08CB42),
                              bool(p.byte(BODY + 58) & 64)))

    def test_rise_to_slow_and_fall_without_a_second_trigger(self):
        p = ready(self.image)
        p.put(BODY + 39, 9)
        p.put(0x09D6, 1, 2)
        p.put(0x1F55, 8)
        details, gates, draws = {}, [], []
        for t in range(193):
            if t == 2:
                p.put(0x1F55, 0)
            body_turn(p, t)
            details[t] = (p.byte(BODY + 2), p.byte(BODY + 3), p.byte(BODY + 51),
                          p.word(BODY + 8), p.copies, commands(p))
            if 0x08CB42 in p.trace:
                draws.append(t)
            if t >= 189:
                gates.append((p.word(BODY + 12), p.word(0x1F24)))
        self.assertEqual([31, 81], draws)
        self.assertEqual((6, 6, 17, 681), details[31][:4])
        self.assertEqual((16, 0, 0, 613), details[48][:4])
        self.assertEqual((16, 2), details[49][:2])
        self.assertEqual((16, 4, 61), details[81][:3])
        self.assertEqual((16, 6, 0, 613, [5, 3, 4], [113]), details[142])
        self.assertEqual([112], details[164][5])
        self.assertEqual((12, 0, 0, 613, [], [68]), details[189])
        self.assertEqual((12, 2), details[190][:2])
        self.assertEqual(12, p.byte(SHELL + 10))
        self.assertEqual([(599, 257), (598, 0), (597, 257), (596, 0)], gates)

    def test_rise_checks_the_old_slow_low_byte_and_always_moves_on_expiry(self):
        for hp, old, forced, action in ((10, 0, 0, 8), (9, 0, 0, 16), (9, 256, 0, 16),
                                         (9, 512, 0, 16), (9, 257, 0, 8), (32, 257, 1, 16)):
            p = self.probe(BODY)
            p.put(BODY + 2, 0x0606, 2)
            p.put(BODY + 8, 650, 2)
            p.put(BODY + 12, old, 2)
            p.put(BODY + 22, 47)
            p.put(BODY + 49, 0xA44B, 2)
            p.put(BODY + 28, 1024, 2)
            p.put(BODY + 39, hp)
            p.put(BODY + 51, 1)
            p.put(BODY + 58, 64 | forced)
            p.put(0x09CC, 1)
            p.run(0x07B7DF)
            self.assertEqual((action, 1, 646, old), tuple(p.word(BODY + i) for i in (2, 62, 8, 12)))

    def test_fall_uses_the_stored_floor_flag_before_gravity_and_switches_both_programs(self):
        for separated, first, landed in ((0, 131, 129), (128, 163, 161)):
            p = self.probe(BODY)
            for off, value in ((2, 12), (22, 46), (30, 64), (58, separated)):
                p.put(BODY + off, value)
            p.put(BODY + 8, 640, 2)
            p.put(BODY + 26, 256, 2)
            p.run(0x07BA2D)
            self.assertEqual((0, first), (p.word(BODY + 26), p.byte(BODY + 23)))
            p.run(0x07BA2D)
            self.assertEqual((64, 65536 - 64), (p.byte(BODY + 7), p.word(BODY + 28)))
            p.put(BODY + 43, 4)
            p.run(0x07BA2D)
            self.assertNotIn(0x00D919, p.trace)
            self.assertEqual((64, 4, landed, [9]),
                             (p.byte(BODY + 7), p.byte(BODY + 3), p.byte(BODY + 23), commands(p)))
            for _ in range(12):
                p.run(0x07BA2D)
            self.assertEqual((12, 128), (p.byte(BODY + 2), p.byte(BODY + 15)))
            p.run(0x07BA2D)
            self.assertEqual(0, p.word(BODY + 2))
            self.assertIn(0x08C673, p.trace)

    def test_volley_start_and_marker_depend_on_hurt_at_setup(self):
        for hurt, select, launch, end, x, px, offsets in (
                (0, 31, 92, 132, 5450, 5608, (1, 0, 3)), (24, 2, 7, 47, 5584, 5424, (3, 2, 1))):
            p = ready(self.image)
            p.put(0x09D6, 1, 2)
            p.put(0x09DD, px, 2)
            p.put(BODY + 5, x, 2)
            p.put(BODY + 56, hurt)
            markers = []
            requests = []
            for t in range(end + 1):
                if t == 32 and not hurt:
                    p.put(0x09D6, 3, 2)
                body_turn(p, t)
                if 0x07BA84 in p.trace:
                    self.assertEqual(select, t)
                    self.assertEqual((1, 1), (p.byte(BODY + 3), p.byte(BODY + 63)))
                if p.byte(BODY + 15) & 64:
                    markers.append(t)
                if p.trace.count(0x00DB1C):
                    requests.append(t)
                    self.assertLess(p.trace.index(0x00851E), p.trace.index(0x00DB1C))
                    self.assertEqual((3, [66]), (p.trace.count(0x00DB1C), commands(p)))
                if t == end - 1:
                    self.assertEqual((14, 128), (p.byte(BODY + 2), p.byte(BODY + 15)))
            self.assertEqual(([launch - 1], [launch], 0), (markers, requests, p.word(BODY + 2)))
            for i, direction in enumerate(offsets):
                slot = SHELL + 64 * i
                self.assertEqual((1, x + (37 if px > x else -37), 681, 11 + 256 * direction),
                                 tuple(p.word(slot + off) for off in (0, 5, 8, 10)))

    def test_one_pattern_draw_even_when_pressure_stops_the_burst(self):
        for pattern in range(4):
            for free in range(4):
                p = self.probe(BODY)
                p.put(BODY + 5, 5500, 2)
                p.put(BODY + 8, 600, 2)
                p.put(BODY + 57, 64)
                p.put(0x09D6, pattern, 2)
                for i in range(free, 8):
                    p.put(SHELL + 64 * i, 0x0100, 2)
                p.run(0x07BEC7)
                self.assertEqual((1, min(free + 1, 3)), (p.trace.count(0x08CB42), p.trace.count(0x00DB1C)))
                self.assertEqual([(pattern + 2 - i) & 3 for i in range(free)],
                                 [p.byte(SHELL + 64 * i + 11) for i in range(free)])
                for i in range(free, 8):
                    self.assertEqual(0x0100, p.word(SHELL + 64 * i))


if __name__ == "__main__":
    unittest.main()
