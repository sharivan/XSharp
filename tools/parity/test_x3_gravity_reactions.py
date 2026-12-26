"""X3 USA. Bind enemies to the Gravity Well and execute the actual response tables.

The shortened cases supply a single eligible target, an already active source
and the last delay count. The stage 03 control uses the full delay on the
original terrain. These are enemy passes, with no route or simultaneous fire.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_placements as placements
from native_probe import Probe
from test_x3_bank01_pickups import foreground
from test_x3_boss_defeat import BODY, advance
from test_x3_gunner_flight import aim_point


SOURCE, FIRST, LIMIT = 0x10D8, 0x1818, 0x1D18
DISPATCH, PULL, SHAKE, LIFT = 0x02DB3F, 0x02DB76, 0x02DC83, 0x02DD20
RNG, PART, GATE = 0x04BE35, 0x02D96D, 0x02D58A
NORMAL = {3: 0x0785FE, 6: 0x0799CE, 14: 0x07AD33, 31: 0x07D8E4}
# Actor ID, charged field, source X, first inactive visit (−1 means never).
CASES = {
    "pullRight": (3, False, 248, -1), "pullLeft": (3, False, 8, -1),
    "pullNoParts": (31, False, 248, -1),
    "shake": (6, False, 248, -1), "shakeParts": (14, False, 248, -1),
    "lift": (3, True, 248, -1),
    "pullLost": (3, False, 248, 1), "liftLost": (3, True, 248, 1),
    "shakeLost": (6, False, 248, 1),
    "pullLate": (3, False, 248, 31), "liftLate": (3, True, 248, 31),
}


def _scan(p, charged, x, y):
    for a, v in ((SOURCE, 0x0201), (SOURCE + 5, x), (SOURCE + 8, y)):
        p.put(a, v, 2)
    p.put(SOURCE + 10, 21 if charged else 12)
    p.put(SOURCE + 14, 0 if charged else 1)
    p.d = SOURCE
    p.run(0x01B9DA if charged else 0x01A506, stop=(0x01A511, 0x01B9E5))
    p.d = BODY


def _bound(image, actor, charged, x=248, y=100):
    p = Probe(image, d=BODY, db=6)
    p.put(BODY, 1)
    p.put(BODY + 10, actor)
    p.put(BODY + 4, 128 * 256 + 128, 3)
    p.put(BODY + 8, 100, 2)
    p.run(0x02E15C)
    p.put(BODY + 26, 256, 2)
    p.put(BODY + 28, -512, 2)
    _scan(p, charged, x, y)
    if p.byte(BODY + 1) != 6 or p.byte(BODY + 48) != (1 if charged else 60):
        raise ValueError("Missing capture or unexpected delay")
    return p


def _signed(value, bits):
    return value - (1 << bits) if value >> (bits - 1) else value


def _position(p, b=BODY):
    return tuple(_signed(256 * p.word(b + k + 1) + p.byte(b + k), 24) for k in (4, 7))


def gravity_runs(image):
    """Per-case rows of t, X/Y, VX/VY, draw count, RNG, new parts, defeat and normal update.

    All coordinates and velocities are in 1/256 pixels, positive Y down.
    t0 consumes the last delay count. A removed field leaves its two stored
    coordinates intact. Only the enemy walker runs after the initial scan.
    """
    result = {}
    for name, (actor, charged, x, lost) in CASES.items():
        p = _bound(image, actor, charged, x)
        p.put(BODY + 48, 1)
        p.put(0x09D6, 0x5678, 2)
        rows = result[name] = []
        for t in range(67):
            if t == lost:
                p.put(SOURCE, 0)
            advance(p, t)
            if DISPATCH not in p.trace:
                raise ValueError(f"Unexpected actor mode at {name} t{t}")
            mode = p.byte(BODY + 1)
            rows.append([t, *_position(p), _signed(p.word(BODY + 26), 16), -_signed(p.word(BODY + 28), 16),
                         p.trace.count(RNG), p.word(0x09D6), p.trace.count(0x02D9D5),
                         int(mode == 4), p.trace.count(NORMAL[actor])])
            if mode != 6:
                break
        else:
            raise ValueError(f"Unterminated case {name}")
    return result


def _stage_body(image):
    p = foreground(image, 3, 3)
    events = placements.decode_directory(image, placements.DIRECTORIES["X3"])[3][2]
    marker = next(e for e in events if e.kind == 3 and e.selector == 3)
    x, y = marker.x, marker.y
    if (x, y, marker.parameter) != (3184, 2384, 0):
        raise ValueError("Unexpected first Blady marker")
    for a, v in ((BODY, 1), (BODY + 5, x), (BODY + 8, y), (BODY + 10, 3),
                 (0x1E5D, x - 128), (0x1E60, y - 112), (0x09D8, 0x0201),
                 (0x09DD, x - 96), (0x09E0, y), (0x09F8, 0xB404)):
        p.put(a, v, 2)
    p.put(0x09FF, 16)
    p.put(0xD2, 4)
    advance(p, 0)
    _scan(p, False, x - 64, y - 24)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class GravityReactions(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_real_scan_and_all_eight_reviewed_enemy_dispatchers(self):
        for actor in (3, 6, 8, 11, 13, 14, 28, 31):
            for charged in (False, True):
                p = _bound(self.image, actor, charged)
                response = 4 if charged else 1 if actor in (3, 31) else 2
                self.assertEqual(p.byte(BODY + 51), response)
                p.put(BODY + 48, 1)
                advance(p, 0)
                target = {1: PULL, 2: SHAKE, 4: LIFT}[response]
                self.assertLess(p.trace.index(DISPATCH), p.trace.index(target))
                self.assertNotIn(0x02DDD3, p.trace)
                self.assertEqual((p.byte(BODY + 48), p.byte(BODY + 51)),
                                 (30, response | (0xC8 if charged else 0x88)))
                self.assertEqual((p.word(BODY + 26), p.word(BODY + 28), p.word(BODY + 30)),
                                 (0, 0, 0xC0) if charged else (256, 0xFE00, 0))

    def test_three_motions_full_duration_release_and_debris_draws(self):
        cases = gravity_runs(self.image)
        self.assertEqual(sum(map(len, cases.values())), 506)
        self.assertEqual(cases["pullRight"], cases["pullLate"])
        self.assertEqual(cases["lift"], cases["liftLate"])
        for name, rows in cases.items():
            actor, charged, field_x, lost = CASES[name]
            pull = not charged and actor in (3, 31)
            self.assertEqual(len(rows), 2 if lost == 1 else 67 if charged else 61)
            x, y, vx, vy = 32896, 25600, 0 if charged else 256, 0 if charged else 512
            calls = (38, 46) if pull else (8, 16)
            for t, *values in rows:
                if t and lost != 1:
                    if pull and t < 60:
                        speed = 96 if t <= 30 else 384 if t <= 38 else 512 if t <= 46 else 1024
                        x += speed if field_x == 248 else -speed
                    elif not pull and t <= (30 if charged else 59):
                        x += (256, -256, -256, 256)[t & 3]
                    elif charged:
                        vy -= 64
                        y += vy
                draw = int(t in calls)
                rng = 0x5678 if t < calls[0] else 0x037B if t < calls[1] else 0x0A85
                part = draw if actor in (3, 14) else 0
                defeat = int(t == (66 if charged else 60))
                self.assertEqual(values, [x, y, vx, vy, draw, rng, part, defeat, 0], (name, t))

    def test_stage_03_blady_delay_and_first_ordinary_callback_after_release(self):
        p = _stage_body(self.image)
        self.assertEqual((p.byte(BODY + 1), p.byte(BODY + 48), p.byte(BODY + 51)), (6, 60, 1))
        for t in range(1, 60):
            advance(p, t)
            self.assertIn(NORMAL[3], p.trace)
            self.assertNotIn(DISPATCH, p.trace)
            self.assertEqual(p.byte(BODY + 48), 60 - t)
        self.assertEqual(_position(p), (3125 * 256, 2391 * 256))
        advance(p, 60)
        self.assertIn(PULL, p.trace)
        self.assertNotIn(NORMAL[3], p.trace)
        self.assertEqual((p.byte(BODY + 48), p.byte(BODY + 51)), (30, 0x89))
        p.put(SOURCE, 0)
        advance(p, 61)
        self.assertIn(0x02DB97, p.trace)
        self.assertNotIn(NORMAL[3], p.trace)
        self.assertEqual((p.byte(BODY + 1), p.byte(BODY + 48), _position(p)), (8, 0, (800000, 612096)))
        advance(p, 62)
        self.assertLess(p.trace.index(0x0785F3), p.trace.index(NORMAL[3]))
        self.assertEqual((p.byte(BODY + 1), _position(p)), (2, (3124 * 256, 2392 * 256)))

    def test_signed_24_bit_displacement_in_all_32_sectors_and_four_bands(self):
        base = _bound(self.image, 3, False)
        base.put(BODY + 8, 112, 2)
        for angle in range(32):
            x, y = aim_point(angle)
            for tag, timer, table, power in ((0x89, 30, 0x06E10E, -2), (0x91, 30, 0x06E10E, 0),
                                             (0x91, 22, 0x06E18E, 0), (0x91, 14, 0x06E18E, 1)):
                p = deepcopy(base)
                p.put(SOURCE + 5, x, 2)
                p.put(SOURCE + 8, y, 2)
                p.put(BODY + 51, tag)
                p.put(BODY + 48, timer)
                p.run(DISPATCH)
                unit = [_signed(p.word(table + 4 * angle + axis), 16) for axis in (0, 2)]
                dx, dy = (v >> 2 if power == -2 else v << power for v in unit)
                self.assertEqual(_position(p), (128 * 256 + 128 + dx, 112 * 256 - dy), (angle, timer))
                self.assertEqual((p.m, p.ix, p.d, p.db), (8, 8, BODY, 6))
        # $FFFF relative to zero is one pixel left and one above, including wrap.
        p = _bound(self.image, 3, False, 0xFFFF, 0xFFFF)
        p.put(BODY + 4, 0, 3)
        p.put(BODY + 7, 0, 3)
        p.run(DISPATCH)
        p.run(DISPATCH)
        self.assertEqual(_position(p), (-68, -67))

    def test_source_gate_ends_after_thirty_steps(self):
        p = _bound(self.image, 3, False)
        p.run(DISPATCH)
        for field, state, valid in ((0, 0, False), (10, 11, False), (14, 0, False), (48, 1, False),
                                    (10, 21, True)):
            q = deepcopy(p)
            q.put(SOURCE + field, state)
            if state == 21:
                q.put(SOURCE + 14, 0)
            q.run(DISPATCH)
            self.assertEqual((q.byte(BODY + 1), q.byte(BODY + 48)), (6, 29) if valid else (8, 0))
        for _ in range(29):
            p.run(DISPATCH)
        self.assertEqual((p.byte(BODY + 48), p.byte(BODY + 51)), (1, 0x89))
        q = deepcopy(p)
        q.put(SOURCE, 0)
        q.run(DISPATCH)
        self.assertEqual(q.byte(BODY + 1), 8)
        p.run(DISPATCH)
        self.assertEqual((p.byte(BODY + 48), p.byte(BODY + 51)), (30, 0x91))
        p.put(SOURCE, 0)
        p.run(DISPATCH)
        self.assertNotIn(0x02DDD3, p.trace)
        self.assertEqual((p.byte(BODY + 1), p.byte(BODY + 48)), (6, 29))

    def test_milestone_requests_before_and_after_motion_and_under_saturation(self):
        for actor, charged, tag, delay, sub, before in (
                (3, False, 0x91, 23, 0x88, False), (3, False, 0x91, 15, 0x88, False),
                (14, False, 0x8A, 23, 0x8D, True), (14, False, 0x8A, 15, 0x90, True),
                (3, True, 0xCC, 23, 0x88, True)):
            for full in (False, True):
                p = _bound(self.image, actor, charged)
                p.put(BODY + 48, delay)
                p.put(BODY + 51, tag)
                if full:
                    for slot in range(FIRST, LIMIT, 32):
                        p.put(slot + 1, 1)
                p.run(DISPATCH)
                self.assertEqual(p.trace.count(RNG), 1)
                self.assertEqual(p.trace.index(PART) < p.trace.index(0x02DCCE if before else 0x02DD7D), before)
                if full:
                    self.assertNotIn(0x02D9D5, p.trace)
                else:
                    self.assertEqual((p.word(FIRST + 10), p.word(FIRST + 26), p.word(FIRST + 28),
                                      p.word(FIRST + 30)), (sub * 256 + 0x2B, 768, 0, 0))
                    self.assertEqual(p.word(FIRST + 5), 128 if before else p.word(BODY + 5))

    def test_wall_cancer_ordinary_entry_and_vertical_shake_control(self):
        p = _bound(self.image, 14, False)
        p.run(0x07ACC1, stop=(0x07AD33,))
        self.assertEqual((p.pc, p.byte(BODY + 48)), (0x07AD33, 59))
        self.assertNotIn(DISPATCH, p.trace)
        p = _bound(self.image, 14, False)
        p.put(BODY + 48, 1)
        advance(p, 0)
        self.assertLess(p.trace.index(0x07AD21), p.trace.index(DISPATCH))
        p.put(SOURCE, 0)
        advance(p, 1)
        self.assertEqual(p.byte(BODY + 1), 8)
        self.assertNotIn(0x07AD33, p.trace)
        p.d = BODY
        p.run(0x07ACC1, stop=(0x07AD33,))
        self.assertIn(0x07AD28, p.trace)
        self.assertEqual((p.pc, p.byte(BODY + 1)), (0x07AD33, 2))
        # Supply bit 5 directly. None of the eight scanned rows sets it.
        q = _bound(self.image, 14, False)
        q.put(BODY + 51, 0xAA)
        q.put(BODY + 48, 2)
        q.put(0x09CC, 1)
        q.run(DISPATCH)
        self.assertIn(0x02DCE8, q.trace)
        self.assertEqual(_position(q), (32896, 99 * 256))

    def test_projectiles_skip_fragment_draw_and_lift_checks_camera_twice(self):
        p = _bound(self.image, 3, False)
        p.d = 0x1318
        p.put(p.d, 0x0601, 2)
        p.put(p.d + 51, 0x91)
        p.put(p.d + 48, 23)
        p.run(DISPATCH)
        self.assertIn(0x02DC4D, p.trace)
        self.assertNotIn(PART, p.trace)
        self.assertNotIn(RNG, p.trace)
        for y, expected in ((-64, [GATE, 0x02D7C2, 0x02D636, GATE]), (-65, [GATE, GATE])):
            q = _bound(self.image, 3, True)
            q.run(DISPATCH)
            q.put(BODY + 51, 0xD4)
            q.put(BODY + 8, y, 2)
            q.run(DISPATCH)
            self.assertEqual([i for i in q.trace if i in expected or i in (0x02D7C2, 0x02D636)], expected)
            self.assertEqual((q.byte(BODY + 1), q.byte(BODY + 51)), (4, 0x94))


if __name__ == "__main__":
    unittest.main()
