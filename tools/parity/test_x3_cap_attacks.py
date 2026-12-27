"""X3 USA. Cap Sigma's shield, volley, jump gates and marker latches.

The room route keeps the opening allocation and starts the projectile pass
on combat visit 1. Other tests explicitly select an action or supply slots,
HP or facing to isolate branches. All inputs are CPU visits with free
frame queues, no device timing or rendering.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import N, Z
from test_x3_bank01_pickups import foreground
from test_x3_boss_defeat import BODY, advance
from test_x3_saber_motion import BLADE, NEXT, inputs
from test_x3_sigma_defeat import CAP, prepare_sigma
from test_x3_sigma_hits import armed, fields
from test_x3_sigma_opening import opening_slot, sigma_opening


SHIELD = 0x1318
SLOTS = range(SHIELD, 0x1518, 64)
ACTIVE = 0x7FCD91


def position(p, addr):
    return p.word(addr + 5), p.word(addr + 8)


def guarded_opening(image):
    """Preserve the real $05:94A4 slot using the existing fixed-camera opening."""
    p = opening_slot(image, CAP)
    layer = foreground(image, 13, 13)
    # Two 24-bit pointers, 46 expanded scenes and 15 layout rows.
    for start, size in ((0x09C2, 6), (0x7E2800, 0x2E00), (0x7EE800, 15 * 32)):
        for a in range(start, start + size):
            p.put(a, layer.byte(a))
    result = sigma_opening(p)
    if (result["states"][-1], p.word(SHIELD), p.word(SHIELD + 10), p.word(SHIELD + 56)) != (
            (569, 2, 0, 0), 1, 0x2C, BODY):
        raise ValueError("Opening must retain the uninitialized shield with its owner")
    return p


def armed_room(base, stock=True):
    """Supply X with 32 HP and the arm and body parts, facing right on the floor."""
    p = armed(base)
    p.put(0x09FF, 32)
    p.put(0x1FD2, 32)
    p.put(0x1FD1, 6)
    if not stock:
        for a in (0x1FB2, 0x0A8E, 0x0A8F):
            p.put(a, 0)
    return p


def visit_room(p, t, edge, stop=()):
    inputs(p, t, 0x4000 if t == edge else 0)
    p.run(0x009C40, stop=(0x009C54, *stop), limit=35000)


def actor(p, t):
    p.put(0x1F38, 0)
    advance(p, t)


def with_projectiles(p, t):
    p.d = 0
    p.put(0x09CB, t)
    p.put(0x09CC, t)
    p.put(0x1F38, 0)
    for a in (0xA4, 0xE8, 0xEA, 0xEC):
        p.put(a, 0, 2)
    p.put(0x09D3, 0)
    p.run(0x00D9B1, stop=(0x00D9D8,), limit=24000)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA image")
class X3CapAttacks(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.opening = guarded_opening(cls.image)
        cls.bare = prepare_sigma(cls.image, CAP)

    def test_shield_intercepts_until_the_pose_moves(self):
        for stock, last_edge in ((True, 41), (False, 47)):
            base = armed_room(self.opening, stock)
            for edge, when, receiver in ((1, 24 if stock else 18, SHIELD),
                                         (last_edge, 64, SHIELD), (last_edge + 1, 66, BODY)):
                with self.subTest(stock=stock, shot=edge):
                    p = deepcopy(base)
                    for t in range(1, when):
                        visit_room(p, t, edge)
                        self.assertNotIn(0x04CF19, p.trace)
                        self.assertNotIn(0x04CF44, p.trace)
                    q = deepcopy(p)
                    visit_room(q, when, edge, (0x04CF19, 0x04CF44))
                    block = receiver == SHIELD
                    self.assertEqual((q.pc, q.d), (0x04CF19 if block else 0x04CF44, receiver))
                    self.assertEqual((q.word(receiver + 32), q.byte(receiver + 40)),
                                     (0xF0DF, 13) if block else (0xED9B, 31))
                    slot = NEXT if stock else BLADE
                    self.assertEqual(q.byte(slot + 10), 4 if stock else 0)
                    self.assertEqual(position(q, slot), ((1960 if block else 1968), 2735) if stock else
                                     ((1967 if block else 1973), 2731))
                    visit_room(p, when, edge)
                    self.assertEqual(position(p, SHIELD), (1980, 2720) if block else (1996, 2716))
                    self.assertEqual(p.byte(BODY + 39) & 63, 32 if block else 24 if stock else 31)
                    self.assertEqual(p.byte(slot + 1), 4 if block else 8)

    def test_one_shot_enters_low_health_attack_with_no_forced_hits(self):
        p = armed_room(self.opening)
        events, health, costs, attempts = [], [], [], []
        old_body = old_x = 32
        for t in range(1, 561):
            visit_room(p, t, 42)
            now, player = p.byte(BODY + 39) & 63, p.byte(0x09FF) & 63
            if now != old_body or 0x018F04 in p.trace:
                health.append((t, now))
            if player != old_x:
                costs.append((t, player))
            old_body, old_x = now, player
            if t in (64, 65, 66):
                self.assertEqual(position(p, SHIELD), (1980, 2720) if t == 64 else (1996, 2716))
                self.assertEqual((p.byte(BODY + 15), p.byte(SHIELD + 18)), (13, 4 if t == 64 else 8))
                self.assertLess(p.trace.index(0x04E589), p.trace.index(0x059529))
            if t == 66:
                self.assertEqual(p.word(NEXT + 0x38), BODY)
                self.assertIn(0x05953B, p.trace)
            if 0x0595E9 in p.trace or 0x05986D in p.trace:
                self.assertIn(0x05989B, p.trace)
                slots = [s for s in SLOTS if p.word(s) == 1 and p.byte(s + 10) == 0x2C]
                self.assertEqual(len(slots), 1)
                s, = slots
                self.assertEqual(p.word(s + 0x38), BODY)
                self.assertEqual(position(p, s), position(p, BODY))
                attempts.append((t, p.byte(s + 11), p.byte(s + 55) if p.byte(s + 11) == 2 else None))
            if 315 <= t <= 390:
                self.assertEqual(position(p, BODY), (1900, 2651))
                self.assertEqual((p.word(BODY + 26), p.word(BODY + 28)), (0xFC00, 0xFFC0))
            if t in (408, 412):
                self.assertEqual(p.byte(BODY + 43), 2 if t == 408 else 4)
                self.assertEqual(p.word(BODY + 26), 0)
            if t == 487:
                self.assertEqual((p.byte(BODY + 15), p.byte(0x1F55)), (0xD2, 6))
            if t == 488:
                self.assertLess(p.trace.index(0x04E5C6), p.trace.index(0x05971B))
                self.assertEqual((p.byte(0x1F55), p.byte(ACTIVE)), (0, 1))
                self.assertEqual((p.word(0x1F58), p.byte(SHIELD + 52)), (0x9F28, 0))
            if t >= 488:
                self.assertEqual(p.byte(ACTIVE), int(t <= 540))
            if t in (488, 489, 540, 541):
                self.assertEqual(position(p, SHIELD), {
                    488: (1832, 2719), 489: (1848, 2720), 540: (1850, 2715), 541: (1852, 2719)
                }[t])
            if t in (229, 289, 315, 389, 390, 412, 413, 473, 488, 548):
                events.append((t, p.word(BODY + 2), p.byte(BODY + 54)))
        self.assertEqual(health, [(66, 24), (95, 20), (110, 16), (125, 12), (140, 12)])
        self.assertEqual(costs, [(96, 28), (186, 25), (337, 24), (420, 21), (503, 17)])
        self.assertEqual(attempts, [(72 + i * 29, 2, 5 - i) for i in range(6)] +
                         [(323, 4, None), (351, 4, None), (379, 4, None), (560, 2, 5)])
        self.assertEqual(events, [
            (229, 0, 4), (289, 4, 4), (315, 0x0404, 4), (389, 0x0604, 4),
            (390, 0x0804, 4), (412, 0x0A04, 4), (413, 0, 6), (473, 6, 6),
            (488, 0, 2), (548, 2, 2),
        ])

    def test_ground_volley_only_counts_successes(self):
        # Isolate just the boss. High bytes alone reserve the word-scanned slots.
        # The flag fork isolates the selector, independent of the shield trajectory.
        for release, flag in ((1, 0), (13, 0), (13, 1), (None, 0)):
            p = deepcopy(self.bare)
            p.put(BODY + 2, 2, 2)
            p.put(ACTIVE, flag)
            for s in SLOTS:
                p.put(s, 0x0200, 2)
            entered = []
            for t in range(1, 199):
                if t == release:
                    for s in SLOTS:
                        p.put(s, 0, 2)
                actor(p, t)
                if 0x0595E9 in p.trace:
                    self.assertIn(0x0595EE, p.trace)
                    self.assertEqual(p.word(BODY + 2), 0x0402)
                    success = 0x05989B in p.trace
                    self.assertEqual(0x059894 in p.trace, success)
                    entered.append((t, success))
                if 0x0595FF in p.trace:
                    break
            self.assertEqual([i for i, _ in entered], list(range(12, 158 if release == 1 else 187, 29)))
            self.assertEqual([ok for _, ok in entered], [release is not None and i >= release for i, _ in entered])
            if release is None:
                self.assertEqual((p.word(BODY + 2), p.byte(BODY + 58)), (0x0202, 5))
            else:
                self.assertEqual(t, 169 if release == 1 else 198)
                self.assertEqual(fields(p, BODY, 2, 3, 54, 58), (0, 0, 2 if flag else 4, 255))
                self.assertEqual([p.byte(s + 55) for s in SLOTS if p.word(s)], [5, 4, 3, 2, 1, 0])

    def test_plx_decides_the_ground_step_even_if_the_terrain_test_is_clear(self):
        for x, y, facing, mask in ((2000, 2720, 0, 0), (2000, 2720, 64, 0), (1920, 2752, 64, 3)):
            p = deepcopy(self.bare)
            p.d = BODY
            p.put(BODY + 5, x, 2)
            p.put(BODY + 8, y, 2)
            p.put(BODY + 17, facing)
            p.run(0x05983A)
            self.assertEqual((p.a & 3, p.x, p.p & (N | Z)), (mask, 2 if facing else 254, 0 if facing else N))
            self.assertEqual(p.word(BODY + 41), 16 if facing else 240)
            self.assertEqual(position(p, BODY), (x, y))
            self.assertEqual(p.trace[-4:], [0x059851, 0x059853, 0x059854, 0x05985C])
            self.assertNotIn(0x05985A, p.trace)

    def near_apex(self):
        p = deepcopy(self.bare)
        p.put(BODY + 2, 4, 2)
        p.put(BODY + 39, 32)
        for t in range(290, 315):
            actor(p, t)
        self.assertEqual((position(p, BODY), p.word(BODY + 28)), ((1904, 2651), 0))
        return p

    def test_word_distance_gates_and_low_byte_side_choice(self):
        base = self.near_apex()
        for x, dx, facing, selection in (
            (1900, -97, 0, 0), (1900, -96, 0, 2), (1900, -33, 0, 2),
            (1900, -32, 0, 1), (1900, 31, 0, 1), (1900, 32, 0, 3),
            (1900, 95, 0, 3), (1900, 96, 0, 0), (1900, -96, 64, 3), (1900, 95, 64, 2),
            # Cross a page edge or the word edge. The two windows still use words.
            (0x080C, -64, 0, 3), (0x07CC, 64, 0, 2), (0x000C, -64, 0, 3), (0xFFCC, 64, 0, 2),
        ):
            p = deepcopy(base)
            p.put(BODY + 5, x + 4, 2)
            p.put(0x09DD, x + dx, 2)
            p.put(BODY + 17, 0x29 | facing)
            actor(p, 315)
            self.assertEqual((p.word(BODY + 5), p.word(BODY + 28)), (x, 0xFFC0))
            self.assertEqual(p.trace.count(0x02DA99), 1 if selection == 0 else 2)
            self.assertEqual(fields(p, BODY, 3, 59, 60), (8, 1, 0) if selection == 0 else (4, 0, selection))
            self.assertEqual(p.word(BODY + 20), (0xC8C0, 0xC8F4, 0xC8C5, 0xC923)[selection])

    def test_air_latch_spends_the_marker_even_when_full(self):
        base = self.near_apex()
        for dx, first, landing in ((-97, None, 337), (-96, 323, 412), (-32, 323, 412), (32, 319, 404)):
            p = deepcopy(base)
            p.put(0x09DD, 1900 + dx, 2)
            attempts = []
            for t in range(315, landing + 1):
                if first is not None:
                    if t == first:
                        for s in SLOTS:
                            p.put(s, 0x0200, 2)
                    if t == first + 1:
                        for s in SLOTS:
                            p.put(s, 0, 2)
                actor(p, t)
                if 0x05986D in p.trace:
                    self.assertEqual(p.byte(BODY + 59), 1)
                    self.assertLess(p.trace.index(0x0596A0), p.trace.index(0x05986F))
                    attempts.append((t, 0x05989B in p.trace))
                if first is not None and t == first + 2:
                    self.assertEqual(p.byte(BODY + 59), 0)
                if t < landing:
                    self.assertNotEqual(p.byte(BODY + 3), 10)
            self.assertEqual(attempts, [] if first is None else [
                (first, False), (first + 28, True), (first + 56, True)])
            self.assertEqual((p.byte(BODY + 3), position(p, BODY)), (10, (1832, 2719)))

    def test_landing_uses_n_from_byte_compare_before_the_scan(self):
        for hp, action in ((15, 6), (16, 2), (0x8F, 2), (0x90, 6)):
            p = deepcopy(self.bare)
            p.put(BODY + 2, 0x0A04, 2)
            p.put(BODY + 15, 0x80)
            p.put(BODY + 39, hp)
            actor(p, 413)
            self.assertLess(p.trace.index(0x0596E6), p.trace.index(0x04CB74))
            self.assertEqual(fields(p, BODY, 2, 3, 39, 54), (0, 0, hp & 0x7F, action))

    def test_shield_throw_consumes_offset_pairs_and_one_extra_x_read(self):
        # Force action 6 at the start. The other tests establish its natural entry.
        for facing, hp, seed, variant in ((64, 8, 0, 0), (64, 7, 0, 1), (0, 7, 0, 1),
                                          (0, 12, 0, 0), (64, 9, 1, 1)):
            p = deepcopy(self.opening)
            p.put(BODY + 5, 1832, 2)
            p.put(BODY + 8, 2719, 2)
            p.put(BODY + 2, 6, 2)
            p.put(BODY + 17, 0x29 | facing)
            p.put(BODY + 39, hp)
            with_projectiles(p, 1)
            p.put(SHIELD + 52, seed)
            for t in range(2, 16):
                with_projectiles(p, t)
                self.assertEqual(0x04E5C6 in p.trace, t == 15)
            self.assertEqual(fields(p, SHIELD, 2, 52, 54), (2, variant, 0))
            self.assertEqual(p.word(SHIELD + 20), 0xC9E6 if variant else 0xC9DE)
            self.assertEqual(p.word(0x1F58), 0x9F28)
            xt, yt, count = (0x06F205, 0x06F276, 112) if variant else (0x06F19B, 0x06F1D0, 52)
            xread, yread = (0x04E608, 0x04E610) if variant else (0x04E5F8, 0x04E600)
            for i in range(count):
                dx = p.byte(xt + i)
                dy = p.byte(yt + i)
                self.assertNotEqual(dx, 0)
                with_projectiles(p, 16 + i)
                self.assertIn(xread, p.trace)
                self.assertIn(yread, p.trace)
                self.assertEqual((p.byte(ACTIVE), p.byte(SHIELD + 54)), (1, i + 1))
                self.assertEqual(position(p, SHIELD), (
                    0x0700 | ((40 - dx if facing else 40 + dx) & 255), 0x0A00 | ((159 + dy) & 255)))
            self.assertEqual(p.byte(xt + count), 0)
            with_projectiles(p, 16 + count)
            self.assertIn(xread, p.trace)
            self.assertNotIn(yread, p.trace)
            self.assertIn(0x04E61D, p.trace)
            self.assertEqual((p.byte(ACTIVE), fields(p, SHIELD, 2, 52, 54)), (0, (0, variant, 0)))
            self.assertEqual(position(p, SHIELD), (1852, 2719))


if __name__ == "__main__":
    unittest.main()
