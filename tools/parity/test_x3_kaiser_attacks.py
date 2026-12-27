"""X3 USA. Kaiser command feedback, two traversals and projected attack timing.

Use the resource grants from the Sigma opening. Start the projectile
walker on the first combat visit with X held at the supplied room position.
Stop at the first window request consumed by ID $2D, before its CX4 job.
Other tests isolate actor slots, status bytes or random seeds explicitly.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from test_x3_bank01_pickups import foreground
from test_x3_cap_attacks import SLOTS, actor, position, with_projectiles
from test_x3_sigma_defeat import BODY, KAISER, LINKS, prepare_sigma
from test_x3_sigma_opening import opening_slot, sigma_opening


FIRST = SLOTS.start
FEEDBACK = 0x0D0D
OTHERS = range(BODY + 64, 0x10D8, 64)


def parts(p):
    return tuple(p.byte(0x0D08 + i) for i in range(3))


def new_shots(p):
    return [(p.word(s + 10), p.byte(s + 55)) for s in SLOTS if p.word(s) == 1]


def room_start(image):
    p = opening_slot(image, KAISER)
    fg = foreground(image, 13, 13)
    for start, size in ((0x09C2, 6), (0x7E2800, 0x2E00), (0x7EE800, 15 * 32)):
        for a in range(start, start + size):
            p.put(a, fg.byte(a))
    opening = sigma_opening(p)
    if (opening["states"][-1], p.byte(0x09CC), p.word(0x09D6)) != ((827, 2, 0, 0), 59, 0):
        raise ValueError("Unexpected combat start")
    return p


def reserve(image, empty, *, lock=False, feedback=0):
    """Select the setup action directly. Reserve words without creating extra actors."""
    p = opening_slot(image, KAISER)
    for s in OTHERS:
        if s not in empty:
            p.put(s, 0x0200, 2)
    if lock:
        for s in SLOTS:
            p.put(s, 0x0200, 2)
    p.put(FEEDBACK, feedback)
    p.put(BODY + 2, 4, 2)
    actor(p, 0)
    return p


def force_refill_end(p):
    """Free every artificial reservation. Use the last refill visit to start combat."""
    for s in (*OTHERS, *SLOTS):
        if p.word(s) == 0x0200:
            p.put(s, 0, 2)
    p.put(BODY + 2, 0x040A, 2)
    p.put(BODY + 57, 0)
    actor(p, 1)
    p.put(BODY + 3, 8)
    p.put(BODY + 57, 1)
    p.put(BODY + 39, 0xA0)
    actor(p, 2)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA image")
class X3KaiserAttacks(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.initial = prepare_sigma(cls.image, KAISER)

    def test_ground_to_burst_and_return_to_window_with_ordinary_walkers(self):
        p = room_start(self.image)
        self.assertEqual((p.word(0x1EA2), p.word(0x1EA4), p.byte(FEEDBACK)), (76, 0, 128))
        self.assertEqual((p.word(FIRST), p.byte(FIRST + 10)), (65, 45))
        transitions, periodic, bursts, landings = [], [], [], []
        previous = 0
        for t in range(1, 791):
            with_projectiles(p, 827 + t)
            phase = p.word(BODY + 2)
            if phase != previous:
                transitions.append((t, phase))
                previous = phase
            x, y = position(p, BODY)
            bx, by = p.word(0x1EA2), p.word(0x1EA4)
            self.assertEqual(y + by, 2688)
            if 3 <= t <= 67 or 496 <= t <= 560:
                rise = t - (2 if t <= 67 else 495)
                self.assertEqual((y, by), (2688 - rise, rise))
            if 68 <= t <= 151:
                self.assertEqual((x, bx), (1972 - (t - 67), 76 + t - 67))
            if 152 <= t <= 560:
                self.assertEqual((x, bx), (1888, 161))
            if 561 <= t <= 643:
                self.assertEqual((x, bx), (1888 + t - 560, 161 - (t - 560)))
            if t >= 644:
                self.assertEqual((x, bx), (1972, 76))
            if t in (1, 175, 494, 667):
                self.assertEqual(parts(p), (8, 12, 1))
                self.assertIn(0x078ED9, p.trace)
                self.assertNotIn(0x078EFE, p.trace)
                self.assertEqual(p.byte(FEEDBACK), 128)
            if t in (2, 495):
                self.assertEqual(parts(p), (6, 9, 2))
                self.assertEqual(p.word(LINKS[0] + 32), 0xEA45)
            if t in (175, 667):
                self.assertLess(p.trace.index(0x04D599), p.trace.index(0x059C9D))
                self.assertEqual((p.byte(0x1E8A), p.byte(0x1E93), p.byte(0x1E8F), p.byte(0x1E91)), (20, 3, 1, 1))
                self.assertEqual((p.byte(BODY + 57), p.byte(BODY + 59)), (60, 0))
                landings.append((t, x, y, p.word(BODY + 28)))
            if t in (176, 668):
                self.assertLess(p.trace.index(0x059CC8), p.trace.index(0x078ED9))
                self.assertEqual((p.byte(BODY + 57), p.byte(BODY + 59), parts(p)), (59, 1, (6, 9, 0)))
            if 238 <= t <= 493:
                self.assertEqual(p.byte(BODY + 57), (493 - t) & 255)
            if 0x059F2F in p.trace:
                self.assertEqual((827 + t) & 127, 0)
                periodic.append((t, new_shots(p)))
            if 0x059F0B in p.trace:
                bursts.append((t, new_shots(p)))
            if t in (728, 788, 789, 790):
                self.assertEqual((p.byte(0x0D09), p.byte(BODY + 57), p.byte(0x1F58), p.byte(FIRST + 2)), {
                    728: (14, 60, 0, 0), 788: (14, 0, 0, 0),
                    789: (15, 120, 1, 0), 790: (15, 120, 1, 2),
                }[t])
        self.assertEqual(landings, [(175, 1888, 2688, 0xFA40), (667, 1972, 2688, 0xFA40)])
        self.assertEqual(periodic, [(69 + i * 128, [(0x062C, i % 4)]) for i in range(6)])
        self.assertEqual(bursts, [(237, [(0x082C, i) for i in (3, 2, 1, 0)])])
        self.assertEqual(transitions, [
            (1, 0x0200), (2, 0x0400), (67, 0x0600), (152, 0x0A00), (175, 0x0C00),
            (235, 2), (236, 0x0202), (237, 0x0602), (493, 0),
            (494, 0x0200), (495, 0x0400), (560, 0x0800), (644, 0x0A00), (667, 0x0C00),
            (727, 4), (728, 0x0204), (789, 0x0404),
        ])

    def test_sparse_admission_and_residual_feedback(self):
        for count, feedback in ((0, 0), (0, 128), (1, 0), (2, 0), (3, 0)):
            free = (0x0DD8, 0x0F58, 0x1098)[:count]
            p = reserve(self.image, free, feedback=feedback)
            self.assertEqual(p.trace.count(0x02D8A7), 3)
            self.assertEqual(p.trace.count(0x059EAD), count)
            self.assertEqual([p.word(s + 10) for s in free], [0x0444, 0x0044, 0x0244][:count])
            self.assertTrue(all(p.word(s + 62) == BODY for s in free))
            self.assertEqual((p.word(FIRST), p.word(FIRST + 10)), (65, 45))
            force_refill_end(p)
            expected = 128 if count or feedback else 0
            self.assertEqual(p.byte(FEEDBACK), expected)
            for t in range(1, 26):
                with_projectiles(p, t)
                self.assertEqual(0x059BF0 in p.trace, bool(expected and t == 2))
            self.assertEqual(p.word(BODY + 2), 0x0400 if expected else 0x0200)
            self.assertEqual(tuple(s for s in OTHERS if p.byte(s)), free)

    def test_zeroed_reply_takes_two_visits_after_child_script_marker(self):
        p = reserve(self.image, LINKS)
        force_refill_end(p)
        self.assertEqual(p.byte(FEEDBACK), 128)
        p.put(FEEDBACK, 0)
        child = LINKS[0]
        for t in range(1, 21):
            with_projectiles(p, t)
            self.assertEqual(0x078EFE in p.trace, 2 <= t <= 19)
            self.assertEqual(p.byte(child + 15), 128 if t in (18, 19) else 0)
            self.assertEqual(p.byte(FEEDBACK), 128 if t >= 19 else 0)
            self.assertEqual(p.word(BODY + 2), 0x0400 if t == 20 else 0x0200)
        self.assertEqual((p.byte(child + 52), p.word(child + 32)), (2, 0xEA45))

    def test_failed_window_reservation_stays_missing_even_after_release(self):
        p = reserve(self.image, LINKS, lock=True)
        self.assertIn(0x059F68, p.trace)
        self.assertNotIn(0x059F6C, p.trace)
        force_refill_end(p)
        # Select the window action directly. No new window actor is inserted.
        p.put(BODY + 2, 4, 2)
        for t in range(1, 191):
            with_projectiles(p, t)
            self.assertNotIn(0x059F62, p.trace)
            self.assertFalse(any(p.byte(s) and p.byte(s + 10) == 45 for s in SLOTS))
            self.assertEqual(p.byte(0x1F58), int(t >= 62))
        self.assertEqual((p.word(BODY + 2), p.byte(BODY + 57)), (0x0404, 120))
        p.put(0x1F58, 129)
        actor(p, 191)
        self.assertEqual((p.word(BODY + 2), p.byte(BODY + 57)), (0, 60))


    def test_landing_decrement_starts_on_first_negative_even_if_response_then_clears(self):
        p = deepcopy(self.initial)
        p.put(BODY + 2, 0x0C00, 2)
        p.put(BODY + 57, 60)
        p.put(BODY + 59, 0)
        p.put(BODY + 60, 0)
        for t in range(1, 63):
            p.put(FEEDBACK, (0, 0x7F, 0x80)[t - 1] if t <= 3 else 0)
            actor(p, t)
            self.assertEqual(0x059CC3 in p.trace, t <= 3)
            self.assertEqual(0x059CC8 in p.trace, t == 3)
            self.assertEqual(0x059CDF in p.trace, t >= 3)
            self.assertEqual(p.byte(BODY + 57), 60 - max(0, t - 2))
        self.assertEqual((p.word(BODY + 2), p.byte(BODY + 60)), (2, 1))

    def test_window_uses_unsigned_low_player_y_and_fires_on_underflow(self):
        for y, initial, later in ((0x0A5F, 10, 9), (0x0A60, 14, 15), (0x0B00, 10, 9)):
            p = deepcopy(self.initial)
            p.put(BODY + 2, 4, 2)
            p.put(0x09E0, y, 2)
            p.put(0x1F58, 0x80)
            for t in range(1, 63):
                actor(p, t)
                self.assertEqual(p.byte(0x0D09), initial if t <= 61 else later)
                self.assertEqual(p.byte(BODY + 57), 61 - t if t <= 61 else 120)
                self.assertEqual(p.byte(0x1F58), int(t == 62))
                self.assertEqual(0x059D8D in p.trace, t == 62)
            self.assertEqual(p.word(BODY + 2), 0x0404)

    def burst_setup(self):
        p = deepcopy(self.initial)
        p.put(BODY + 2, 2, 2)
        p.put(BODY + 39, 32)
        p.put(BODY + 57, 0)
        p.put(BODY + 60, 1)
        return p

    def test_rng_choice_and_the_spaced_pattern_clock(self):
        for seed, after, selector in ((0, 0, 2), (1, 1, 4), (0x0100, 0x0303, 4), (0xFFFF, 0xFFFE, 2)):
            p = self.burst_setup()
            p.put(0x09D6, seed, 2)
            with_projectiles(p, 827 + 236)
            self.assertIn(0x04BE35, p.trace)
            self.assertEqual((p.word(0x09D6), p.byte(BODY + 3), p.byte(BODY + 58)), (after, selector, 3))
            if seed != 1:
                continue
            shots = []
            for t in range(237, 321):
                with_projectiles(p, 827 + t)
                if 0x059F0B in p.trace:
                    shots.append((t, new_shots(p)))
                    self.assertEqual(p.byte(BODY + 57), 20)
                if t < 320:
                    self.assertEqual(p.word(BODY + 2), 0x0402 if t < 300 else 0x0602)
                if t in (257, 278, 299):
                    self.assertEqual(p.byte(BODY + 57), 0)
                    self.assertNotIn(0x059D33, p.trace)
            self.assertEqual(shots, [(237 + i * 21, [(0x082C, 3 - i)]) for i in range(4)])
            self.assertEqual((p.word(BODY + 2), p.byte(BODY + 57)), (0, 0))

    def test_burst_precedes_periodic_and_only_periodic_preserves_a_failed_index(self):
        for step, requested in ((2, 4), (4, 1)):
            for free in range(requested + 2):
                p = self.burst_setup()
                p.put(BODY + 3, step)
                p.put(BODY + 58, 3)
                p.put(BODY + 53, 2)
                for i, s in enumerate(SLOTS):
                    p.put(s, 0 if i < free else 0x0200, 2)
                actor(p, 128)
                expected = [(0x082C, 3 - i) for i in range(min(requested, free))]
                self.assertEqual(p.trace.count(0x059EF9), requested)
                self.assertLess(p.trace.index(0x059EF9), p.trace.index(0x059F10))
                periodic = free > requested
                if periodic:
                    expected.append((0x062C, 2))
                self.assertEqual(new_shots(p), expected)
                self.assertEqual(p.byte(BODY + 53), 3 if periodic else 2)
                self.assertEqual((p.byte(BODY + 58), p.byte(BODY + 3), p.byte(BODY + 57)),
                                 (255, 6, 0) if step == 2 else (2, 4, 20))

    def test_next_gate_after_a_full_periodic_bank_is_a_fresh_clock_match(self):
        p = self.burst_setup()
        p.put(BODY + 3, 6)
        p.put(BODY + 53, 3)
        for s in SLOTS:
            p.put(s, 0x0200, 2)
        attempts = []
        for t in range(127, 257):
            if t == 129:
                p.put(FIRST, 0, 2)
            actor(p, t)
            if 0x059F19 in p.trace:
                attempts.append((t, p.byte(BODY + 53), new_shots(p)))
        self.assertEqual(attempts, [(128, 3, []), (256, 0, [(0x062C, 3)])])


if __name__ == "__main__":
    unittest.main()
