"""X3 USA. Sigma damage rows, flash, reflected wave and delayed rescans.

The matrix injects an identical overlapping projectile for each column. The
room cases start with a supplied Saber stock, use the original stage 13
terrain and issue pad edges. No forced contacts on the timed room routes.
Cap starts after the omitted shield allocation. The exposed-body timing
is conditional on that omission. Kaiser retains all three children.
The opening text, intermediate refill, charge preparation, camera and PPU
are out of scope.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from test_x3_boss_defeat import BODY, advance
from test_x3_saber_motion import BLADE, NEXT, inputs
from test_x3_sigma_defeat import CAP, KAISER, LINKS, contact, prepare_sigma


# Damage row, first address, positive response branch, normal flags.
TARGETS = {
    CAP: (31, 0x06E939, 0x05953B, 0x29),
    KAISER: (32, 0x06E95F, 0x059B6F, 0x39),
}


def armed(base, y=2735):
    """Start X facing right at x=1856, on the floor or already falling."""
    p = deepcopy(base)
    airborne = y != 2735
    for a, v in ((0x09D8, 0x0201), (0x09DD, 1856), (0x09E0, y), (0x09FA, 1856),
                 (0x09FC, y), (0x09F8, 0xB404), (0x0A37, 0xFA80), (0x7EFFC0, 0x8040)):
        p.put(a, v, 2)
    for a, v in ((0x09DA, 8 if airborne else 0), (0x09DB, 2), (0x1FB2, 0xD1),
                 (0x0A8E, 0), (0x0A8F, 0xD1), (0x09FF, 16), (0x0A03, 0 if airborne else 4),
                 (0x09F6, 64), (0xD2, 4), (0x7EFFC2, 0x20), (0x0A41, 64), (0x0A3F, 3),
                 (0x1FD1, 2), (0x0A7B, 0)):
        p.put(a, v)
    for a in (0x1E5D, 0x1E7A, 0x1E66, 0x1E68, 0x1E6E, 0x1E70):
        p.put(a, 1792, 2)
    for a in (0x1E60, 0x1E7C, 0x1E6A, 0x1E6C, 0x1E78, 0x1E7E):
        p.put(a, 2560, 2)
    return p


def room(p, t, *, jump=False, second=0, stop=()):
    joy = 0x8000 if jump and 73 <= t <= 94 else 0
    if t == 1 or t == second:
        joy |= 0x4000
    inputs(p, t, joy)
    p.run(0x009C40, stop=(0x009C54, *stop), limit=31000)


def primary(p):
    """Exclude all later slots, including Kaiser's three linked targets."""
    return p.trace[:p.trace.index(0x04B94A) + 1]


def challenge(p, clock):
    """Fork the actor pass and place a fresh ID 1 directly on the body."""
    q = deepcopy(p)
    for i in range(64):
        q.put(BLADE + i, 0)
    contact(q, 1, hp=q.byte(BODY + 0x27) & 63, clock=clock)
    return q


def fields(p, base, *offsets):
    return tuple(p.byte(base + i) for i in offsets)


def cap_buster_hits(base):
    """Share 80 held Y visits, then release on either side of the $50 counter."""
    p = armed(base)
    for a in (0x1FB2, 0x1FD1, 0x0A8E, 0x0A8F):
        p.put(a, 0)
    rows = []
    for edge, visits in ((0, range(1, 81)), (81, range(81, 105)), (82, range(81, 100))):
        q = deepcopy(p) if edge else p
        for t in visits:
            inputs(q, t, 0x4000 if not edge or t < edge else 0)
            q.run(0x009C40, stop=(0x009C54,), limit=31000)
            if 0x05953B in q.trace:
                rows.append((edge, t, q.byte(BLADE + 10), q.word(BLADE + 5), q.word(BLADE + 8),
                             q.byte(BODY + 0x27), q.byte(BODY + 0x37)))
            if t == 80 or (t == 81 and edge == 82):
                if q.word(0x0A2F) != (0x044F if t == 80 else 0x0650):
                    raise ValueError("Unexpected no-arms charge threshold")
            if t == edge and (q.word(BLADE), q.byte(BLADE + 10)) != (0x0201, 1 if edge == 81 else 3):
                raise ValueError("Release did not create the expected weapon")
    return rows


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA image")
class X3SigmaHits(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.start = {actor: prepare_sigma(cls.image, actor) for actor in TARGETS}

    def test_setup_isolates_cap_and_keeps_kaiser_links(self):
        self.assertTrue(all(not self.start[CAP].word(slot) for slot in range(0x1318, 0x1518, 64)))
        self.assertEqual([self.start[KAISER].byte(s + 10) for s in LINKS], [0x44] * 3)

    def test_synthetic_columns_distinguish_filter_zero_reflect_and_damage(self):
        for actor, (row, start, branch, flags) in TARGETS.items():
            base = self.start[actor]
            self.assertEqual(0x06E4A5 + base.word(0x06E4A5 + 2 * row), start)
            reflected = set()
            positive = []
            for col in range(38):
                with self.subTest(actor=actor, column=col):
                    p = deepcopy(base)
                    contact(p, col, hp=32, clock=1)
                    path = primary(p)
                    response = p.byte(start + col)
                    skip = col in (0x0C, 0x15)
                    self.assertEqual(0x04CBBF in path, skip)
                    self.assertEqual(0x04CF0E in path, not skip)
                    self.assertEqual(path.index(0x02D636) < path.index(0x04CB74), actor == CAP)
                    self.assertEqual(fields(p, BODY, 1, 2, 3), fields(p, 0x1F54, 0, 1, 2))
                    self.assertEqual(p.word(0x1F30), 0 if skip else BLADE)
                    self.assertEqual(0x04CF19 in path, response == 128)
                    self.assertEqual(0x04CF24 in path, col == 0x25)
                    hit = 0 < response < 128
                    self.assertEqual(branch in path, hit)
                    self.assertEqual(0x04CB31 in path, not hit)
                    self.assertEqual(0x04CF44 in path, hit or col == 0x25)
                    if hit:
                        positive.append(response)
                        hp, mode = 0x80 | (32 - response), 8
                    elif response == 128:
                        reflected.add(col)
                        self.assertIn(0x04CFEC, path)
                        hp, mode = 32, 4
                    else:
                        self.assertIn(col, (0x0C, 0x15, 0x25))
                        hp, mode = (32, 2) if skip else (0xA0, 8)
                    self.assertEqual(fields(p, BODY, 0x27, 0x28, 0x37), (hp, 1 if hit else row, 60 if hit else 0))
                    self.assertEqual(fields(p, BODY, 0x11, 0x38), (flags & ~14 if hit else flags, flags))
                    linked = col == 4
                    self.assertEqual(fields(p, BODY, 1, 0x30, 0x33), (10, 68, 4) if linked else (2, 0, 0))
                    self.assertEqual(p.word(BLADE + 0x38), BODY if linked else 0)
                    touched = not (skip or (response == 128 and col == 0x12))
                    self.assertEqual(fields(p, BLADE, 1, 0x30), (mode, int(touched)))
            self.assertEqual(positive[:5], [1, 1, 16, 2, 8] if actor == CAP else [1, 16, 2, 8, 4])
            self.assertEqual(len(positive), 32 if actor == CAP else 13)
            self.assertEqual(reflected, {14, 23, 30} if actor == CAP else
                             {0, *range(6, 12), *range(13, 21), *range(22, 25), 27, 28, 30, 33})

    def test_flash_reads_zero_until_the_restoration_pass(self):
        for actor, (row, _, response, _) in TARGETS.items():
            p = deepcopy(self.start[actor])
            contact(p, 1, hp=32, clock=1)
            for age in range(1, 61):
                if age in (1, 59, 60):
                    q = challenge(p, age + 1)
                    path = primary(q)
                    self.assertIn(0x04CF44, path)
                    self.assertEqual(0x04CF24 in path, age < 60)
                    self.assertEqual(response in path, age == 60)
                    self.assertEqual(fields(q, BODY, 0x27, 0x28, 0x37),
                                     (159, 1, 60 - age) if age < 60 else (158, 1, 60))
                    if age == 60:
                        self.assertLess(path.index(0x02DF87), path.index(0x04CB74))
                p.put(BLADE, 0, 2)
                p.put(0x1F38, 0)
                advance(p, age + 1)
                self.assertEqual(fields(p, BODY, 0x28, 0x37), (1 if age < 60 else row, 60 - age))
                flags = p.byte(BODY + 0x38)
                visible = age == 60 or bool((age + 1) & 2)
                self.assertEqual(p.byte(BODY + 0x11) & 14, flags & 14 if visible else 0)

    def test_nonlethal_wave_and_last_pulse_rearm_the_scan_timer(self):
        for actor, start_y, blade, impact, x, y in (
            (CAP, 2735, 7, 25, 1968, 2735), (KAISER, 2580, 8, 23, 1944, 2606)
        ):
            row, _, response, _ = TARGETS[actor]
            p = armed(self.start[actor], start_y)
            pulses = []
            for t in range(1, impact + 108):
                age = t - impact
                before = p.word(BODY + 5), p.word(BODY + 8)
                if age in (60, 75, 105, 106):
                    # This fork alone bypasses travel. The original route continues unchanged.
                    q = challenge(p, t)
                    self.assertEqual(0x04CBAA in primary(q), age == 106)
                    self.assertEqual(response in primary(q), age == 106)
                    self.assertEqual(fields(q, BODY, 1, 0x27, 0x28, 0x37),
                                     (10, 139, 1, 60) if age == 106 else (10, 12, row, 0))
                room(p, t)
                if t == blade:
                    self.assertEqual((p.word(BLADE), p.byte(BLADE + 10)), (0x0201, 2))
                if t == blade + 8:
                    self.assertEqual((p.word(NEXT), p.byte(NEXT + 10), p.word(NEXT + 5), p.word(NEXT + 8)),
                                     (0x0201, 4, 1888, y))
                if age < 0:
                    self.assertEqual(p.byte(BODY + 0x27) & 63, 32)
                    continue
                if age == 0:
                    self.assertLess(p.trace.index(0x04CF44), p.trace.index(response))
                    self.assertEqual((p.word(0x1F30), p.word(NEXT + 0x38)), (NEXT, BODY))
                    self.assertEqual((p.word(NEXT), p.word(NEXT + 5), p.word(NEXT + 8)), (0x0801, x, y))
                    self.assertEqual(fields(p, BODY, 0x27, 0x30, 0x33), (152, 68, 4))
                if age in (1, 15):
                    self.assertEqual(fields(p, NEXT, 1, 2, 10, 0x37),
                                     (2, 2, 5, 14) if age == 1 else (2, 4, 5, 4))
                if 16 <= age <= 74:
                    self.assertIn(0x018F09, p.trace)
                    self.assertEqual((p.word(NEXT + 5), p.word(NEXT + 8)), before)
                if 0x018F04 in p.trace:
                    self.assertLess(p.trace.index(0x018F04), p.trace.index(0x02DE1C))
                    self.assertEqual(p.byte(BODY + 0x30), 32)
                    pulses.append((age, p.byte(BODY + 0x27), p.byte(BODY + 0x33)))
                if age == 74:
                    self.assertLess(p.trace.index(0x018F23), p.trace.index(0x02DE1C))
                    self.assertEqual(fields(p, NEXT, 1, 2, 0x37), (10, 0, 0))
                if age == 75:
                    self.assertIn(0x018F98, p.trace)
                    self.assertEqual(p.word(NEXT), 0)
                self.assertEqual(fields(p, BODY, 0x28, 0x37), (1, 60 - age) if age < 60 else (row, 0))
                self.assertEqual(p.byte(BODY + 1), 10 if age < 107 else 2)
                if age >= 74:
                    self.assertEqual(p.byte(BODY + 0x30), max(106 - age, 0))
                    self.assertEqual(0x02DE2F in p.trace, age == 107)
            self.assertEqual(pulses, [(29, 20, 4), (44, 16, 4), (59, 12, 4), (74, 12, 0)])

    def test_first_contact_changes_from_kaiser_to_child_one_pixel_lower(self):
        for y, hit, slot, kind, box, target_y, wave_x, wave_y in (
            (2596, 23, BODY, KAISER, 0xEDA8, 2667, 1944, 2622),
            (2597, 22, LINKS[2], 0x0244, 0xEA3D, 2668, 1936, 2623),
            (2600, 19, LINKS[2], 0x0244, 0xEA3D, 2671, 1912, 2626),
            (2735, 21, LINKS[0], 0x0444, 0xEA45, 2669, 1936, 2735),
        ):
            p = armed(self.start[KAISER], y)
            for t in range(1, hit):
                room(p, t)
                self.assertNotIn(0x04CF44, p.trace)
                self.assertNotIn(0x04CF19, p.trace)
            q = deepcopy(p)
            room(q, hit, stop=(0x04CF19, 0x04CF44))
            body = slot == BODY
            self.assertEqual((q.pc, q.d), (0x04CF44 if body else 0x04CF19, slot))
            self.assertEqual((q.word(slot + 10), q.word(slot + 32), q.byte(slot + 40)),
                             (kind, box, 32 if body else 13))
            self.assertEqual((q.word(slot + 5), q.word(slot + 8)), (1972, target_y))
            room(p, hit)
            self.assertEqual((p.word(NEXT + 5), p.word(NEXT + 8)), (wave_x, wave_y))
            self.assertEqual((p.byte(NEXT + 1), p.byte(BODY + 0x27)), (8, 152) if body else (4, 32))

    def test_cap_actual_pellet_scores_before_linked_mode_clears(self):
        # Jump avoids the incoming shot. Only the second pad edge varies.
        p = armed(self.start[CAP])
        for t in range(1, 102):
            room(p, t, jump=True)
        self.assertEqual((p.byte(0x09FF), p.byte(BODY + 0x27)), (16, 12))
        for edge, x, y, first in ((105, 2032, 2690, None), (106, 2026, 2693, 131), (115, 1970, 2731, 132)):
            q = deepcopy(p)
            hits = []
            for t in range(102, 133):
                room(q, t, jump=True, second=edge)
                if t == 130:
                    self.assertIn(0x04CB74, q.trace)
                    self.assertNotIn(0x04CBAA, q.trace)
                    self.assertEqual(fields(q, BODY, 1, 0x27, 0x30), (10, 12, 1))
                if t == 131:
                    self.assertIn(0x04CBAA, q.trace)
                    self.assertEqual(fields(q, BODY, 1, 0x30), (10, 0))
                    self.assertEqual((q.word(BLADE + 5), q.word(BLADE + 8), q.byte(BLADE + 10)), (x, y, 0))
                if 0x05953B in q.trace:
                    hits.append(t)
                    self.assertEqual(fields(q, BODY, 0x27, 0x28, 0x37), (139, 1, 60))
                    self.assertEqual(q.word(BLADE), 0x0801)
            self.assertEqual(hits, [] if first is None else [first])
            self.assertEqual(fields(q, BODY, 1, 0x27, 0x37),
                             (2, 12, 0) if first is None else (2, 11 if first == 131 else 139, 60 - (132 - first)))
            self.assertEqual(q.byte(0x09FF), 16)

    def test_no_arms_release_straddles_the_charge_threshold(self):
        self.assertEqual(cap_buster_hits(self.start[CAP]), [
            (0, 19, 0, 1973, 2731, 159, 60),
            (81, 103, 1, 1948, 2731, 158, 60),
            (82, 98, 3, 1966, 2731, 157, 60),
        ])


if __name__ == "__main__":
    unittest.main()
