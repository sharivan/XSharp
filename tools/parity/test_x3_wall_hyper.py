"""X3 USA Hyper Charge on a supplied wall and the nine weapon slots.

Use the player and the real weapon pass. No controller mapper, NMI, player
route, scene collision with other actors, or allocation hook. A nonzero high
byte can reserve a slot for the word scan without creating an active actor.
A second control removes low-byte reservations before the actor pass.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from test_x3_bank01_pickups import foreground
from test_x3_player_actions import D, available, player


SLOTS = range(0x10D8, 0x1318, 0x40)
# Restrict immediately before this visit, leave this many free and optionally
# release only the reservations before the following visit. Zero start is open.
CASES = {
    "open": (0, 0, False), "discount": (0, 0, False),
    "full1": (1, 0, True), "full3": (3, 0, True),
    "hold1": (1, 0, False), "hold3": (3, 0, False),
    "one1": (1, 1, True), "one3": (3, 1, True),
}


def prepare(image, base=None, *, action=0x12, weapon=0x12, discount=False):
    p = player(image, action, base=base)
    p.d = D
    p.run(0x04A63C)
    p.a = 0x16
    p.run(0x04B8F4)
    for at, value in ((0x33, weapon), (0x67, 3), (0x69, 0x40), (0x6F, 0),
                      (0x2D, 0x3B), (0x11, 0x40)):
        p.put(D + at, value)
    p.put(0x1FD1, 7 if discount else 2)
    p.put(0x1FD7, 0x20)
    p.put(0x1FCB, 0xDC00, 2)
    return p


def visits(p, key, *, low_byte=False):
    first, spare, release = CASES[key]
    for t in range(7):
        available(p)
        p.put(0x09CB, t)
        p.put(0x09CC, t)
        p.put(0x1F1E, 0)
        press = 0x40 if t in (1, 3, 5) else 0
        p.put(D + 0x2B, 1)
        p.put(D + 0x37, 1 | press)
        p.put(D + 0x3B, press)
        busy = []
        if first and (t == first or (not release and t > first)):
            free = [s for s in SLOTS if not p.word(s)]
            busy = free[:len(free) - spare]
            for s in busy:
                p.put(s, 1 if low_byte else 0x0200, 2)
            if sum(not p.word(s) for s in SLOTS) != spare:
                raise AssertionError("Could not establish the requested capacity")

        previous = p.word(0x1FCB)
        p.run(0x048000, limit=10000)
        if previous != p.word(0x1FCB) or 0x04A55A in p.trace:
            raise AssertionError("Unexpected player-side debit")
        player_trace = tuple(p.trace)
        # Keep only the stock and temporary limit writes, without stack noise.
        writes = [(a & 65535, v) for a, v in p.writes
                  if a & 65535 in (D + 0x8E, D + 0x8F, D + 0x67)]
        if low_byte:
            for s in busy:
                p.put(s, 0, 2)
        p.d = 0
        p.run(0x00DB9F, limit=15000)
        for s in busy:
            p.put(s, 0, 2)
        arms, buster = p.trace.count(0x01C102), p.trace.count(0x018FB4)
        if p.trace.count(0x04A55A) != arms + buster:
            raise AssertionError("Missing or extra weapon-side debit call")
        sample = [t, p.byte(D + 0xBE), p.byte(D + 0x8E), p.byte(D + 0x8F),
                  p.word(0x1FCB) & 0x3FFF, arms, buster]
        yield sample, player_trace, writes, len(busy)


def hyper_runs(image):
    """Seven post-player, post-weapon rows per slide. Count only new primaries."""
    base = foreground(image, 4, 4)
    rows = {}
    for key in CASES:
        p = prepare(image, base, discount=key == "discount")
        rows[key] = [row for row, *_ in visits(p, key)]
    return rows


def direct(image, action, *, weapon=0x12, second=2, live=0, mode=0x80, extra=0):
    """Enter the second-shot gate independently of selection and first shot."""
    p = prepare(image, action=action, weapon=weapon)
    for at, value in ((0x35, live), (0x37, 0x40), (0x3B, 0x40), (0x8F, second),
                      (0xAC, mode), (0xBE, 4), (0xB7, extra), (0x5B, 4), (0x5A, 3)):
        p.put(D + at, value)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the local X3 USA image")
class X3WallHyperTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_open_one_free_full_and_release_on_either_press(self):
        base = foreground(self.image, 4, 4)
        for key in CASES:
            with self.subTest(key=key):
                p = prepare(self.image, base, discount=key == "discount")
                start, spare, release = CASES[key]
                charge = 512 if key == "discount" else 1024
                energy = 7168
                for row, trace, writes, occupied in visits(p, key):
                    t = row[0]
                    self.assertEqual(p.byte(D + 2), 0x12)
                    is_limited = start and (t == start or (not release and t > start))
                    blocked = is_limited and not spare
                    first = int(t == 1 and not blocked)
                    second = int(t == 3 and not blocked)
                    energy -= (first + second) * charge
                    waiting = t in (1, 2, 3) or key == "hold1" and t >= 5
                    stock = t in (1, 2) or key == "hold1" and t >= 5
                    self.assertEqual(row, [t, 4 if waiting else 2, 0, 2 if stock else 0, energy, first, second])
                    if t in (1, 3):
                        self.assertEqual(occupied, ((9 if t == 1 or key == "hold1" else 5) - spare)
                                         if is_limited else 0)
                        self.assertLess(trace.index(0x04AB1D if t == 1 else 0x04AE77), trace.index(0x02D8C4))
                        self.assertIn(0x04A32F, trace)
                        self.assertEqual(0x02D8DD in trace, bool(blocked))
                        self.assertEqual(0x04A52B in trace, not blocked)
                        self.assertNotIn(0x04A52F, trace)
                        if t == 1:
                            self.assertEqual(writes, [(D + 0x8E, 2), (D + 0x8F, 2), (D + 0x8E, 0)])
                            count = 0 if blocked else 1 if key == "one1" else 4
                            self.assertEqual(p.byte(D + 0x7D), count)
                            self.assertEqual([p.word(s + 10) for s in SLOTS if p.byte(s)],
                                             [0x1D, 0x031D, 0x021D, 0x011D][:count])
                            self.assertEqual(0x02D8DD in p.trace, key == "one1")
                        else:
                            self.assertLess(trace.index(0x04AB3D), trace.index(0x04AE38))
                            self.assertLess(trace.index(0x02D8C4), trace.index(0x04AE9B))
                            self.assertEqual(writes, [(D + 0x8F, 0), (D + 0x67, 5), (D + 0x67, 3)])
                    if first or second:
                        self.assertLess(p.trace.index(0x01C102 if first else 0x018FB4),
                                        p.trace.index(0x04A556))
                        self.assertEqual(p.word(0x1FCB), 0xC000 | energy)
                    if t == 5:
                        self.assertEqual(0x04AAEB in trace, key != "hold1")
                        self.assertEqual(0x04AB1D in trace, key == "hold1")

    def test_occupied_low_byte_takes_the_same_failure_before_actor_visits(self):
        base = foreground(self.image, 4, 4)
        for key in ("full1", "full3"):
            p = prepare(self.image, base)
            q = deepcopy(p)
            low = list(visits(p, key, low_byte=True))
            high = list(visits(q, key))
            self.assertEqual(low, high)

    def test_wall_kick_checks_the_temporary_shot_limit_while_slide_bypasses_it(self):
        for action, launcher in ((0x10, 0x04A407), (0x12, 0x04A32F)):
            for weapon in (0, 0x12):
                for stock, request, weapon_id in ((1, 2, 1), (2, 8, 3)):
                    for live in (4, 5):
                        with self.subTest(action=action, weapon=weapon, stock=stock, live=live):
                            p = direct(self.image, action, weapon=weapon, second=stock, live=live)
                            p.run(0x04AE38, limit=4500)
                            accepted = live < 5 or action == 0x12
                            self.assertLess(p.trace.index(0x04AE77), p.trace.index(launcher))
                            self.assertLess(p.trace.index(launcher), p.trace.index(0x04AE9B))
                            self.assertEqual(0x02D8C4 in p.trace, accepted)
                            self.assertEqual(0x04A4CA in p.trace, accepted)
                            self.assertEqual((p.d, p.db, p.m, p.ix, p.pc), (D, 6, 8, 8, 0x04AD9B))
                            self.assertEqual((p.x, p.byte(D + 0x67)), (weapon >> 1, 3))
                            self.assertEqual([v for a, v in p.writes if a & 65535 == D + 0x59],
                                             [request, 0])
                            self.assertEqual((p.byte(D + 0x8F), p.byte(D + 0xAC)), (0, 0xA8))
                            self.assertEqual(p.byte(D + 0x35), live + int(accepted))
                            self.assertEqual(p.byte(0x10E2), weapon_id if accepted else 0)
                            self.assertEqual(p.word(0x1FCB), 0xDC00)

    def test_restored_limit_and_cue_on_early_or_capacity_rejection(self):
        for action in (0x10, 0x12):
            for weapon in (0, 0x12):
                for early in (False, True):
                    p = direct(self.image, action, weapon=weapon)
                    if early:
                        p.put(0x1F1E, 1)
                    else:
                        for s in SLOTS:
                            p.put(s, 1)
                    p.run(0x04AE38, stop=(0x04AEA6,), limit=4500)
                    self.assertEqual(p.pc, 0x04AEA6)
                    self.assertEqual(0x02D8DD in p.trace, not early)
                    self.assertNotIn(0x04A4CA, p.trace)
                    self.assertEqual((p.a & 255, p.x, p.byte(D + 0x67)), (5, weapon >> 1, 3))
                    self.assertEqual((p.byte(D + 0x8F), p.byte(D + 0x35)), (0, 0))
                    self.assertEqual(p.word(0x1FCB), 0xDC00)

    def test_clear_palette_only_outside_the_active_mode_without_extra_stock(self):
        for mode in (0, 0x80):
            for extra in (0, 2):
                p = direct(self.image, 0x12, mode=mode, extra=extra)
                p.run(0x04AE38, limit=4500)
                clear = not (mode or extra)
                self.assertIn(0x04AEA6, p.trace)
                self.assertIn(0x04AD88, p.trace)
                self.assertEqual(0x04B6D6 in p.trace, clear)
                self.assertEqual(p.word(D + 0x5A), 0 if clear else 0x0403)
                self.assertEqual(p.byte(D + 0xB7), extra)

    def test_second_gate_requires_a_fresh_press_without_first_stock_or_pending_request(self):
        for at, value in ((0x33, 0x10), (0x8E, 1), (0x59, 2), (0x3B, 0), (0x6E, 1)):
            p = direct(self.image, 0x12)
            p.put(D + at, value)
            p.run(0x04AE38, limit=4500)
            self.assertNotIn(0x04AE77, p.trace)
            self.assertNotIn(0x02D8C4, p.trace)
            self.assertEqual(p.byte(D + 0x8F), 2)


if __name__ == "__main__":
    unittest.main()
