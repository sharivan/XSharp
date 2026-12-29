"""B60. X2 USA Beetron fatal contact ordering, timed descent and fragments.

Use the real stage 04 walls. Reapply one published normal buster record
on consecutive enemy visits to control the instant of defeat, with the
original actor HP, geometry, damage routine, allocation and random calls.
The cadence is a controlled input to the weapon contact fixture.
"""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_beetron_walls import (
    BODY, BURST, EFFECTS, LINKS, WALLS, active, aftermath, changed, created, fork, maps, origin,
    original, stage, state, visit,
)
from test_x2_beetron_contacts import SHOT, approach, bullet, hit, impact_ready, place_shot


def speed(p, slot, off):
    v = p.word(slot + off)
    return v if v < 32768 else v - 65536


def subpixel(p, slot):
    x, y = origin(p, slot)
    return 256 * x + p.byte(slot + 4), 256 * y + p.byte(slot + 7)


def links(p):
    return p.word(BODY + 54), p.word(BODY + 56)


def fragments(p):
    return [d for d in active(p) if p.byte(d + 10) == 0x2B]


def damage(prefix, record, first, last):
    """Start at a known aligned tick. Leave the final actor visit to the caller."""
    p = fork(prefix)
    for t in range(first, last):
        place_shot(p, record, 0, 0)
        route, _, reads, result = hit(p, t, small=True)
        hp = 48 - (t + 1 - first) * 3
        if (reads, result, p.byte(BODY + 39), 0x07D1EE in route) != (
                [(SHOT, 3, 0x124, 3)], [(1, 0)], 128 + hp, False):
            raise AssertionError((t, hp, reads, result))
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class BeetronDefeat(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.prefix = stage(cls.image)
        cls.normal = bullet(cls.image)
        cls.aligned = approach(cls.prefix)
        cls.spin = impact_ready(cls.aligned, 1)

    def _fatal(self, p, t):
        self.assertEqual(p.byte(BODY + 39), 0x83)
        place_shot(p, self.normal, 0, 0)
        reads, result, drill = [], [], []

        def capture(pc):
            if pc == 0x08DAD4:
                reads.append((p.x, p.byte(BODY + 40), p.y, p.byte(0x06F3A4 + p.y)))
            if pc == 0x07D1DA:
                result.append((p.a & 255, p.p & 0x82))
            if pc == 0x07D1FA:
                drill.append((p.db, p.x, p.a & 255, p.m, p.ix))

        route, writes = visit(p, t, capture)
        self.assertEqual(drill, [] if t == 56 else [(6, 0 if t == 57 else LINKS[0], 11, 8, 16)])
        if t == 57:
            self.assertIn((0x06000B, 11), writes)
        self.assertEqual((reads, result), ([(SHOT, 3, 0x124, 3)], [(255, 128)]))
        self.assertIn(0x07D1EE, route)
        self.assertNotIn(0x07D1E2, route)
        self.assertEqual((p.byte(BODY + 39), p.word(SHOT)), (128, 0x601))
        self.assertEqual(state(p)[:3], (1, 4, 0))
        return route

    def test_sixteen_hits_release_second_then_180_visits_then_first(self):
        self.assertEqual(self.spin.byte(BODY + 39), 48)
        p = damage(self.spin, self.normal, 2, 17)
        trace = self._fatal(p, 17)
        self.assertEqual((state(p), links(p), active(p)), ((1, 4, 0, 2), LINKS, LINKS))
        self.assertIn(0x07D1FA, trace)
        self.assertEqual(p.byte(BODY + 59), 1)
        self._fall(p, 18, (280, 2818), linked=True, burst=True, pressure=True)

    def test_same_shot_before_during_and_after_the_wall(self):
        # Alignment at zero. The entrance reaches $33 at +56, then edits at +57.
        base = impact_ready(self.aligned, 39)
        for fatal in (55, 56, 57):
            with self.subTest(fatal=fatal):
                p = fork(base)
                for tick in range(40, fatal - 15):
                    visit(p, tick)
                p = damage(p, self.normal, fatal - 15, fatal)
                route = self._fatal(p, fatal)
                self.assertEqual(0x07D403 in route, fatal == 56)
                self.assertEqual(0x07D47B in route, fatal == 57)
                self.assertEqual(0x07D1FA in route, fatal != 56)
                self.assertEqual(links(p), LINKS if fatal == 55 else (0, 0))
                self.assertEqual((p.word(BODY + 26), p.byte(BODY + 59)),
                                 (768 if fatal == 55 else 792, int(fatal != 56)))
                self.assertEqual(active(p), EFFECTS[:{55: 2, 56: 0, 57: 24}[fatal]])
                if fatal == 56:
                    self.assertLess(route.index(0x07D403), route.index(0x07D1EE))
                if fatal == 57:
                    self.assertLess(route.index(0x08E0F3), route.index(0x07D1EE))
                self._fall(p, fatal + 1, (581, 2786) if fatal == 57 else (357, 2866),
                           linked=fatal == 55, burst=fatal != 56)
                self.assertEqual(maps(p, WALLS[-1]), (changed if fatal == 57 else original)(WALLS[-1]))

    def test_one_less_shot_leaves_the_special_edit_intact(self):
        p = damage(impact_ready(self.aligned, 40), self.normal, 41, 56)
        route, _ = visit(p, 56)
        self.assertEqual((state(p), p.byte(BODY + 39)), ((1, 2, 6, 0), 3))
        self.assertIn(0x07D403, route)
        route, _ = visit(p, 57)
        self.assertEqual((state(p), maps(p, WALLS[-1])), ((1, 4, 4, 0), changed(WALLS[-1])))
        self.assertIn(0x07D47B, route)
        route, _ = visit(p, 58)
        self.assertIn(0x00DB4B, route)
        self.assertNotIn(0x07D532, route)
        self.assertEqual(state(p), (0, 0, 0, 0))

    def _fall(self, p, start, endpoint, *, linked, burst, pressure=False):
        point = subpixel(p, BODY)
        speed_x = p.word(BODY + 26)
        route, _ = visit(p, start)
        self.assertEqual((p.byte(BODY + 51), p.byte(BODY + 2), p.word(BODY + 32)), (180, 2, 0xC93C))
        self.assertEqual((subpixel(p, BODY), p.word(BODY + 26)), (point, speed_x))
        self.assertNotIn(0x07D558, route)
        self.assertEqual(0x07D53C in route, linked)
        self.assertEqual(links(p), (LINKS[0] if linked else 0, 0))
        cues, sparks, terminal, drill_addresses = [], [], [], []
        for n in range(1, 181):
            if n == 180 and pressure:
                self._last_vacancy(fork(p), start + n)

            def capture(pc):
                if pc == 0x00851E and p.d == BODY:
                    cues.append((n, p.a & 255))
                if pc == 0x08E0C9:
                    sparks.append((n, p.word(0) - origin(p)[0], p.word(2) - origin(p)[1], p.word(4)))
                if pc == 0x07D5B3:
                    drill_addresses.append(p.x)
                if pc == 0x07D5D1:
                    terminal.extend(r for r in created(p) if r[0] == 43)

            route, _ = visit(p, start + n, capture)
            self.assertIn(0x07D558, route)
            self.assertEqual(route.count(0x08E10B), 1)
            self.assertEqual(p.byte(BODY + 51), 180 - n)
            self.assertEqual(0x07D5BD in route, n < 180 and bool((start + n) & 1))
            if linked and n < 180:
                self.assertEqual(p.byte(LINKS[0] + 3), (start + n) & 1)
            if n == 1:
                self.assertEqual(speed(p, BODY, 28), -32)
            if n < 180:
                self.assertEqual(state(p)[:3], (1, 4, 2))
        self.assertEqual(drill_addresses, [LINKS[0] if linked else 0] * 179)
        self.assertEqual(origin(p), endpoint)
        self.assertEqual(state(p), (0, 0, 0, 0))
        self.assertIn(0x07D5C5, route)
        self.assertEqual(route.count(0x07D723), 7 if burst else 0)
        self.assertLess(route.index(0x08DFF5), route.index(0x00DB5C))
        self.assertEqual(terminal, [(43, v, endpoint[0] + dx, endpoint[1] + dy) for v, dx, dy in BURST] if burst else [])
        self.assertEqual([n for n, *_ in sparks], [n for n in range(1, 181) if not (start + n) & 7])
        self.assertEqual([n for n, _ in cues], [n for n in range(1, 181) if not (start + n) & 15])
        self.assertTrue(all(v in (0x23, 0x26) for _, v in cues))
        for _, dx, dy, control in sparks:
            self.assertEqual(control, 0x0508)
            self.assertIn(dx, range(-8, 21, 4))
            self.assertIn(dy, (-2, 2, 6, 10))

    def _last_vacancy(self, p, tick):
        for slot in EFFECTS[1:]:
            p.put(slot, 1)
        trace, _ = visit(p, tick, small=False)
        self.assertEqual(trace.count(0x07D723), 7)
        self.assertEqual(trace.count(0x07D729), 1)
        self.assertEqual(p.word(LINKS[0] + 10), 0xC42B)
        self.assertLess(trace.index(0x07D705), trace.index(0x07D723))

    def test_full_pool_still_posts_periodic_requests_and_consumes_random_words(self):
        p = damage(self.spin, self.normal, 2, 17)
        self._fatal(p, 17)
        visit(p, 18)
        for slot in EFFECTS[1:]:
            p.put(slot, 1)
        for t in (31, 32, 40):
            q = fork(p)
            route, _ = visit(q, t, small=False)
            self.assertEqual(route.count(0x00851E), int(t == 32))
            self.assertEqual(route.count(0x08CB42), {31: 0, 32: 3, 40: 2}[t])
            self.assertEqual(route.count(0x08E0C3), int(t != 31))
            self.assertNotIn(0x08E0C9, route)

    def test_camera_cull_is_direct_release_and_does_not_emit_fragments(self):
        for dx in (-65, 320):
            p = fork(self.spin)
            p.put(0x1E5D, origin(p)[0] - dx, 2)
            trace, _ = visit(p, 2)
            self.assertIn(0x07D20D, trace)
            self.assertEqual((state(p), active(p)), ((1, 4, 4, 2), LINKS))
            trace, _ = visit(p, 3)
            self.assertIn(0x00DB4B, trace)
            self.assertNotIn(0x07D717, trace)
            self.assertEqual((state(p), active(p)), ((0, 0, 0, 0), ()))

    def test_terrain_descriptor_change_after_fall_initialization(self):
        for shape in (0xC928, 0xC93C):
            p = approach(self.prefix, idle=True)
            if shape == 0xC93C:
                # Isolate the fall initializer with the admitted pair still linked.
                p.d = BODY
                p.run(0x07D532)
                p.put(BODY + 1, 4)
            p.put(BODY + 26, 0, 2)
            p.put(BODY + 28, 0xFF00, 2)
            reads = []
            sites = (0x08CDFD, 0x08CE01, 0x08CE06, 0x08CE2A, 0x08CE41)

            def capture(pc):
                if pc in sites:
                    reads.append((pc, p.db, p.d, p.x, p.y, p.m, p.ix))

            visit(p, 1, capture)
            self.assertEqual(reads, [(pc, 6, 0, BODY, shape, 8, 16) for pc in sites])

    def test_119_uninterrupted_sweeps_between_the_upper_walls(self):
        p = approach(self.prefix, WALLS[1], y=1440)
        p.put(0x1E60, 1328, 2)
        x = 1688 * 256
        for t in range(1, 144):
            # Keep the active body in camera range through the last moving pass.
            p.put(0x1E5D, origin(p)[0] - 88, 2)
            trace, _ = visit(p, t)
            self.assertEqual(0x07D382 in trace, 24 <= t < 143)
            if 24 <= t < 143:
                x += min((t - 23) * 24, 0x418)
                self.assertEqual(p.word(BODY + 26), min(1024, (t - 23) * 24))
            self.assertEqual(subpixel(p, BODY), (x, 1440 * 256))
        self.assertEqual((origin(p), p.byte(BODY + 4)), ((2087, 1440), 208))
        self.assertEqual((state(p), p.byte(BODY + 51)), ((1, 4, 0, 0), 0))
        self.assertEqual((p.byte(BODY + 39), p.byte(BODY + 59)), (48, 1))
        self._fall(p, 144, (2597, 1700), linked=True, burst=True)
        self.assertEqual([maps(p, wall) for wall in WALLS], [original(wall) for wall in WALLS])

    def test_wall_fragment_order_velocity_gravity_submission_and_retirement(self):
        p = aftermath(self.prefix)
        rows, velocities, start = [], [], []
        last = [-1] * 24
        for age in range(85):
            submit = []
            before = fragments(p)

            def capture(pc):
                if pc == 0x01F090:
                    rows.append((p.d, p.db, p.word(p.d + 14), p.y, p.m, p.ix))
                if pc in (0x01F0CD, 0x01F0DA):
                    velocities.append((p.d, p.db, p.x, p.m, p.ix))
                if pc == 0x01F134:
                    submit.append(p.d)

            trace, _ = visit(p, 155 + age, capture)
            if age == 0:
                self.assertEqual(fragments(p), list(EFFECTS[:23]))
                self.assertEqual(p.word(EFFECTS[23] + 10), 0x0502)
                self.assertEqual(trace.count(0x08CB42), 16 + 23 * 2)
                self.assertEqual(rows, [(d, 6, 0xEB38, 4 * (v & 127), 8, 16)
                                        for d, v in zip(EFFECTS, [r[0] for r in BURST] + [0xCC] * 16)])
                self.assertEqual(len(velocities), 46)
                for m, (d, db, x, width, index) in enumerate(velocities):
                    self.assertEqual((d, db, width, index), (EFFECTS[m // 2], 6, 16, 16))
                    self.assertIn(x, range(0, 16, 2))
                for i, d in enumerate(EFFECTS[:23]):
                    self.assertEqual((p.byte(d + 11), p.word(d + 12), p.word(d + 30)), ((i & 1) * 32, 0, 48))
                    start.append((*subpixel(p, d), speed(p, d, 26), speed(p, d, 28)))
                self.assertEqual(start[0], (313 * 256, 2752 * 256, 384, 1280))
                self.assertEqual(start[1], (340 * 256, 2740 * 256, -512, 512))
            alive = fragments(p)
            if age:
                self.assertEqual(trace.count(0x01F11B), len(before) - len(alive))
                self.assertEqual(trace.count(0x01F11F), len(alive))
                self.assertEqual(submit, [d for d in alive if (EFFECTS.index(d) + age) & 1])
            else:
                self.assertFalse(submit)
            for i, d in enumerate(EFFECTS[:24]):
                if p.byte(d):
                    last[i] = age
                    if i < 23:
                        x, y, vx, vy = start[i]
                        self.assertEqual(p.byte(d + 16), age)
                        self.assertEqual(speed(p, d, 28), vy - 48 * age)
                        self.assertEqual(subpixel(p, d), (x + vx * age, y - vy * age + 24 * age * (age + 1)))
        self.assertEqual(last, [77, 57, 65, 70, 74, 73, 71, 76, 83, 79, 62, 78,
                                82, 81, 73, 65, 59, 76, 75, 52, 59, 60, 78, 21])
        self.assertEqual(active(p), ())


if __name__ == "__main__":
    unittest.main()
