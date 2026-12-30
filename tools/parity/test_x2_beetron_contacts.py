"""B59. X2 USA Beetron contact, rider transport, buster selection and recovery.

Coordinates are player or shot integer centers relative to Beetron. Camera
admission and foreground come from the B57 fixture. For boundary tests
choose the local actor height after activation, then run the original code.
"""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_bank01_buster import SHOT, buster, visit as weapon_visit
from test_x2_beetron_walls import (
    BODY, EFFECTS, LINKS, PLAYER, WALLS, active, admit, fork, maps, origin, original,
    place, stage, state, visit, wake,
)


def relative(p, dx, dy, *, armor=0):
    x, y = origin(p)
    place(p, x + dx, y + dy, armor=armor)
    p.put(0x09FA, x + dx, 2)
    p.put(0x09FC, y + dy, 2)
    p.put(0x0A04, 0)
    p.put(0x09DC, 0x57)
    p.put(0x09DF, 0xA1)


def approach(prefix, wall=WALLS[-1], *, y=None, idle=False):
    """Start inside the camera after the real release. Use one pass to establish +$0E."""
    p = wake(prefix, wall)
    y = wall.y + 43 if y is None else y
    p.put(BODY + 8, y, 2)
    relative(p, wall.x - 7 - origin(p)[0], 12 if idle else 0)
    visit(p, 0)
    return p


def impact_ready(base, t):
    """Relative tick zero aligns. Advance from the next visit through t inclusive."""
    p = fork(base)
    for tick in range(1, t + 1):
        visit(p, tick)
    return p


def bullet(image, selector=0, age=0, right=True):
    """Publish an original slot, including its descriptor, using the weapon dispatch."""
    p = buster(image, selector, right)
    for _ in range(age + 1):
        weapon_visit(p)
    return bytes(p.byte(SHOT + off) for off in range(64))


def place_shot(p, record, dx, dy, slot=SHOT):
    """Only change the position of the published slot."""
    for i, value in enumerate(record):
        p.put(slot + i, value)
    x, y = origin(p)
    p.put(slot + 5, x + dx, 2)
    p.put(slot + 8, y + dy, 2)


def hit(p, t=2, *, small=False):
    shapes, reads, results = [], [], []

    def capture(pc):
        if pc == 0x08D8A5:
            shapes.append((p.x, p.y))
        if pc == 0x08DAD4:
            reads.append((p.x, p.byte(BODY + 40), p.y, p.byte(0x06F3A4 + p.y)))
        if pc == 0x07D1DA:
            results.append((p.a & 255, p.p & 0x82))

    trace, _ = visit(p, t, capture, small=small)
    return trace, shapes, reads, results


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class BeetronContacts(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.prefix = stage(cls.image)
        cls.idle = approach(cls.prefix, idle=True)
        cls.aligned = approach(cls.prefix)
        cls.spin = impact_ready(cls.aligned, 1)
        cls.charge = impact_ready(cls.aligned, 23)
        cls.normal = bullet(cls.image)

    def test_waiting_and_first_visible_pass_gate_player_and_shot_independently(self):
        p = admit(self.prefix, WALLS[-1])
        for t in range(3):
            visit(p, t)
        relative(p, 0, 0)
        place_shot(p, self.normal, 0, 0)
        route, shapes, reads, _ = hit(p)
        self.assertEqual((shapes, reads, state(p)), ([], [], (1, 0, 4, 0)))
        self.assertNotIn(0x08D79A, route)
        p = wake(self.prefix)
        p.put(BODY + 8, 2747, 2)
        relative(p, 54, 0)
        place_shot(p, self.normal, 0, 0)
        self.assertEqual(p.byte(BODY + 14), 0)
        route, shapes, reads, _ = hit(p)
        self.assertIn(0x08D79A, route)
        self.assertEqual((shapes, reads), ([(0xC932, 0xA153)], []))
        self.assertEqual((p.byte(BODY + 39), p.byte(0x09FF), p.byte(BODY + 14)), (48, 16, 0x81))
        _, shapes, reads, _ = hit(p)
        self.assertEqual(reads, [(SHOT, 3, 0x124, 3)])
        self.assertEqual(shapes[-1], (0xC928, 0xA153))
        self.assertEqual((p.byte(BODY + 39), p.byte(0x09FF)), (0xAD, 0x8C))

    def test_inclusive_player_edges_have_no_extra_forward_damage_box(self):
        for base in (self.idle, self.spin, self.charge):
            for dx, dy, hurt in ((-33, 0, False), (-32, 0, True), (58, 0, True), (59, 0, False),
                                 (54, -25, False), (54, -24, True), (54, 26, True), (54, 27, False)):
                p = fork(base)
                relative(p, dx, dy)
                trace, shapes, reads, _ = hit(p)
                self.assertEqual(shapes, [(0xC932, 0xA153), (0xC928, 0xA153)])
                self.assertEqual(reads, [])
                self.assertEqual(0x08D963 in trace, hurt)
                self.assertEqual((p.byte(0x09FF), p.byte(0x0A62), p.byte(0x0A08), p.byte(0x0A7B)),
                                 (0x8C, 1, 1, 0x8E) if hurt else (16, 0, 0, 0))
        for armor, expected in ((0, 12), (4, 13), (8, 12), (12, 13)):
            p = fork(self.spin)
            relative(p, 58, 0, armor=armor)
            hit(p)
            self.assertEqual(p.byte(0x09FF), 128 + expected)
            _, shapes, _, _ = hit(p)
            self.assertEqual(shapes, [(0xC932, 0xA153)])
            self.assertEqual(p.byte(0x09FF), 128 + expected)

    def test_top_side_and_under_edge_are_different_transitions_on_both_markers(self):
        for wall in WALLS:
            base = approach(self.prefix, wall, idle=True)
            for dx, dy, push_x, push_y, side, action in (
                (-2, -30, 0, 0, 0, 0), (-1, -30, 0, -1, 4, 2), (41, -30, 0, -1, 4, 2),
                (42, -30, 0, 0, 0, 0), (20, -32, 0, 0, 0, 0), (20, -31, 0, 0, 4, 2),
                (20, -25, 0, -2, 4, 2), (20, -24, -6, 0, 1, 0), (20, -8, -6, 0, 1, 0),
                (20, -7, -6, 0, 1, 4), (20, 0, -6, 0, 1, 4), (21, 0, 6, 0, 2, 4),
                (20, 4, -6, 0, 1, 4), (20, 5, 0, 3, 8, 0), (20, 11, 0, 1, 8, 0),
                (20, 12, 0, 0, 0, 0),
            ):
                with self.subTest(marker=wall.event, y=wall.y, dx=dx, dy=dy):
                    p = fork(base)
                    x, y = origin(p)
                    relative(p, dx, dy)
                    trace, _, _, _ = hit(p)
                    self.assertEqual(origin(p, PLAYER), (x + dx + push_x, y + dy + push_y))
                    self.assertEqual((p.byte(0x09DC), p.byte(0x09DF)), (0x57, 0xA1))
                    self.assertEqual((p.byte(0x0A04), p.byte(BODY + 44)), (side, 129 if side == 4 else 128))
                    self.assertEqual(state(p), (1, 2, action, 0))
                    self.assertEqual(0x07D226 in trace, side == 4)
                    self.assertEqual(0x08CD2E in trace, side == 4)
                    self.assertEqual(p.byte(0x09FF), 16 if dy < -24 else 0x8C)

    def test_dash_descriptor_and_rider_ceiling_branch(self):
        for dy, side, hurt in ((-32, 0, False), (-31, 4, False), (-25, 4, False), (-24, 1, True),
                               (-8, 1, True), (-7, 8, True), (-1, 8, True), (0, 0, True),
                               (14, 0, True), (15, 0, False)):
            p = fork(self.spin)
            relative(p, 20, dy)
            p.put(0x09F8, 0xB045, 2)
            route, shapes, _, _ = hit(p)
            self.assertEqual(shapes, [(0xC932, 0xB045), (0xC928, 0xB045)])
            self.assertEqual((p.byte(0x0A04), p.byte(0x09FF)), (side, 0x8C if hurt else 16))
            self.assertEqual(0x08CD2E in route, side == 4)
        for dy, side in ((-31, 4), (0, 1), (5, 8)):
            p = fork(self.idle)
            relative(p, 20, dy)
            p.put(0x0A03, 8)
            route, _, _, _ = hit(p)
            self.assertEqual(p.byte(0x0A04), side)
            self.assertEqual(0x07D625 in route, side == 4)
            self.assertEqual(0x08DBE4 in route, side == 4)

    def test_rider_fraction_crossing_adjust_and_dismount(self):
        p = wake(self.prefix)
        p.put(BODY + 8, 2338, 2)
        relative(p, 20, -31)
        self.assertEqual(p.word(BODY + 60), 2336)
        for t in range(24):
            trace, _ = visit(p, t)
            self.assertIn(0x08CD2E, trace)
            self.assertEqual(state(p), (1, 2, 2, 0 if t < 12 else 2))
            self.assertEqual((origin(p, PLAYER), p.byte(0x09DC), p.byte(0x09DF)),
                             ((300, origin(p)[1] - 31), 0x57, 0xA1))
            self.assertEqual(p.word(BODY + 28), 8 * (t if t < 12 else 23 - t))
            if t in (11, 12):
                self.assertEqual((origin(p), p.byte(BODY + 7)), ((280, 2335), 240))
            if t == 13:
                self.assertEqual(p.byte(BODY + 7), 160)
        relative(p, 42, -31)
        route, _ = visit(p, 24)
        self.assertIn(0x07D2BE, route)
        self.assertNotIn(0x08CD2E, route)
        self.assertEqual(state(p), (1, 2, 0, 0))

    def test_normal_shot_horn_appears_on_spin_request_not_alignment(self):
        for base, armed in ((self.idle, False), (self.aligned, True), (self.spin, True), (self.charge, True)):
            for dx in (-31, -30, 44, 45, 54, 56, 57, 63, 64):
                p = fork(base)
                place_shot(p, self.normal, dx, 0)
                _, shapes, reads, results = hit(p)
                self.assertEqual(shapes[0], (0xC932, 0xA153))
                self.assertEqual(shapes[1], (0xC950 if armed else 0xC946, 0xB5DA))
                reflected = armed and 45 <= dx <= 63
                damaged = not reflected and -30 <= dx <= 56
                row = 3 if armed else 2
                expected = [(SHOT, 0, 0xB2, 128)] if reflected else (
                    [(SHOT, row, 0x124 if armed else 0xFE, 3)] if damaged else [])
                self.assertEqual(reads, expected)
                self.assertEqual(results, [(1, 0)] if damaged else [(0, 2)])
                self.assertEqual((p.byte(BODY + 39), p.byte(BODY + 40)), (0xAD if damaged else 48, row))
                self.assertEqual(p.word(SHOT), 0x401 if reflected else 0x801 if damaged else 0x201)
                self.assertEqual(shapes[-1], (0xC928, 0xA153))

    def test_three_buster_sizes_body_and_horn_damage_rows(self):
        for weapon, age, damage in ((0, 0, 3), (1, 0, 5), (1, 10, 5), (3, 5, 8)):
            record = bullet(self.image, weapon, age)
            for dx in (0, 54):
                p = fork(self.spin)
                place_shot(p, record, dx, 0)
                _, _, reads, _ = hit(p)
                self.assertEqual(reads, [(SHOT, 0, 0xB2 + weapon, 128)] if dx else [
                    (SHOT, 3, 0x124 + weapon, damage)])
                self.assertEqual(p.byte(BODY + 39), 48 if dx else 0x80 + 48 - damage)
                self.assertEqual(p.word(SHOT), 0x401 if dx else 0x801)

    def test_upper_rear_hit_changes_the_same_visit_player_descriptor(self):
        for dx, dy, upper in ((-30, -20, False), (-29, -20, True), (5, -20, True), (6, -20, False),
                              (-12, -34, False), (-12, -33, True), (0, -11, True)):
            p = fork(self.spin)
            relative(p, 54, 0)
            place_shot(p, self.normal, dx, dy)
            _, shapes, reads, _ = hit(p)
            self.assertEqual(bool(reads), upper)
            self.assertEqual(shapes[-1], (0xC946 if upper else 0xC928, 0xA153))
            self.assertEqual(p.byte(0x09FF), 16 if upper else 0x8C)

    def test_wall_edit_visit_uses_the_changed_body_and_still_checks_contacts(self):
        for dx, dy, hurt in ((20, -31, False), (20, -25, True), (36, 12, True), (37, 12, False)):
            p = fork(self.charge)
            p.d = BODY
            p.run(0x07D403)
            relative(p, dx, dy)
            place_shot(p, self.normal, 54, 0)
            trace, shapes, reads, _ = hit(p)
            self.assertEqual(shapes, [(0xC932, 0xA153), (0xC946, 0xB5DA),
                                      (0xC93C, 0xB5DA), (0xC93C, 0xA153)])
            self.assertEqual(0x08CD2E in trace, dy <= -25)
            self.assertEqual((reads, p.byte(0x09FF)), ([], 0x8C if hurt else 16))

    def test_solid_cap_rebound_waits_for_both_animation_events(self):
        wall = WALLS[-1]
        p = approach(self.prefix, y=wall.y + 8)
        programs, commands, checks = [], [], []
        for t in range(1, 116):
            def capture(pc):
                if pc == 0x08C690 and p.d in (BODY, *LINKS):
                    programs.append((t, p.d, p.a & 255))
                if pc == 0x00851E:
                    commands.append((t, p.a & 255))
                if pc in (0x07D42F, 0x07D455):
                    checks.append((t, pc, p.byte(BODY + 15) & 128))

            route, _ = visit(p, t, capture)
            self.assertEqual(maps(p, wall), original(wall))
            if t == 56:
                self.assertEqual((origin(p), p.byte(BODY + 4)), ((331, 2712), 152))
                self.assertEqual((p.byte(BODY + 45), p.word(BODY + 26)), (0x3B, 65536 - 792))
                self.assertEqual((route.count(0x00DA97), active(p)), (3, EFFECTS[:5]))
                self.assertEqual([origin(p, d) for d in EFFECTS[2:5]], [(383, 2712)] * 3)
            if 57 <= t <= 89:
                n = t - 56
                self.assertIn(0x00D93A, route)
                self.assertEqual(p.word(BODY + 26), (24 * n - 792) & 65535)
                self.assertEqual(origin(p)[0] * 256 + p.byte(BODY + 4),
                                 331 * 256 + 152 - 792 * n + 12 * n * (n + 1))
            if t >= 89:
                self.assertEqual((origin(p), p.byte(BODY + 4)), ((282, 2712), 24))
            if 56 <= t <= 113:
                self.assertEqual(state(p), (1, 2, 4, 6 if t < 92 else 8))
                self.assertEqual(p.byte(BODY + 62), 3 if t < 92 else 2)
            if t in (114, 115):
                self.assertEqual(state(p), (1, 2, 0 if t == 114 else 4, 0))
                self.assertEqual(p.byte(BODY + 62), 0)
        self.assertEqual(commands, [(56, 0x22)])
        self.assertEqual(programs, [(1, BODY, 3), (1, LINKS[0], 9), (1, LINKS[1], 15),
                                    (23, BODY, 5), (23, LINKS[1], 14), (56, BODY, 6),
                                    (92, BODY, 4), (92, LINKS[0], 11), (92, LINKS[1], 16), (114, BODY, 0)])
        self.assertEqual(checks, [(t, 0x07D42F if t <= 92 else 0x07D455, 128 if t in (92, 114) else 0)
                                  for t in range(90, 115)])


if __name__ == "__main__":
    unittest.main()
