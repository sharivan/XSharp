"""X1 stage 09. Bosspider admission, bridge writes, weapon checks and departure.

Count scans from zero starting at the real event with a stationary player and
camera. The harness drives the weapon, child, enemy and small-slot sweeps. The
ordinary player action is run separately when departure is requested. Clock
and queue reset are inputs. No cartridge replies, media or interrupts.
"""
from copy import deepcopy
from functools import lru_cache
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_layouts as layouts
import native_map_programs as maps
import native_placements as placements
import native_x1_stage_composition as scene
from test_x1_bank81_effects import foreground
from test_x1_bank82_successors import select


P, B, W = 0x0BA8, 0x0E68, 0x1228
CHILD = range(0x1428, 0x1628, 64)
SMALL = range(0x1928, 0x1D08, 32)
STOP = 0x80D2A0
EDGES = (0x849FBF, 0x84A46D, 0x80CF02, 0x818246, 0x818526, 0x81816B)


def _check(condition, reason):
    if not condition:
        raise ValueError(reason)


def _room(image):
    event = placements.decode_directory(image, placements.DIRECTORIES["X1"])[9][2][116]
    _check((event.address, event.kind, event.selector, event.parameter, event.x, event.y, event.flags)
           == (0x85A05F, 3, 0x63, 0, 5832, 224, 4), "Unexpected stage 09 boss event")
    p = foreground(image, 9)
    p.put(0xB95, layouts.pointer_rows(image, layouts.GAMES["X1"])[9][3], 3)
    for a, v in ((B, 1), (B + 10, event.selector), (0xBCF, 16), (0xC32, 1), (0xBAA, 6),
                 (0xC0C, 4), (0x1F19, 1)):
        p.put(a, v)
    for a, v in ((B + 5, event.x), (B + 8, event.y), (0x1E4D, 5632), (0x1E50, 256),
                 (0x1E56, 5632), (0x1E58, 5632), (0x1E5A, 256), (0x1E5C, 256),
                 (0xBAD, 5712), (0xBB0, 431), (0xBA6, 0x1234), (0xBC8, 0xA552)):
        p.put(a, v, 2)
    return p


def _scan(p, t, end=STOP):
    """Execute from the first weapon pool read through the short pass."""
    select(p, 0)
    p.put(0xB9C, t)
    for a in (0xA3, 0xA5, 0xA6, 0x1F25, 0xBD4, *range(0xE8, 0xEE)):
        p.put(a, 0)
    # Observe the wrapper's selector only. Its blocking worker is external.
    commands = []
    p.run(0x80D233, stop=(end, *EDGES, STOP), limit=30000,
          hooks={0x8087B0: lambda q: commands.append(q.a & 255)})
    _check(p.pc == end, f"Unexpected stop at t{t}, ${p.pc:06X}")
    if end == STOP:
        _check((p.s, p.db, p.m, p.ix) == (0x1FF, 0x86, 8, 8), "Unbalanced pool pass")
    return tuple(commands)


def _reserve(p, slots):
    for s in slots:
        _check(p.word(s) == 0, "Unexpected occupied slot")
        p.put(s, 0x100, 2)  # Word busy for allocation, low byte inactive for the scan.


def _clock(p, slot):
    return p.byte(slot + 0x17) & 127, p.byte(slot + 0x0F), p.byte(slot + 0x13)


def _pair(p, addr):
    return p.word(addr), p.word(addr + 3)


def _interval(p, first, last):
    for t in range(first, last + 1):
        _scan(p, t)


@lru_cache(maxsize=1)
def _path(image):
    """The cached snapshots are read-only. Callers use a fresh copy for each control."""
    p = _room(image)
    points = {}
    steps = []
    for t in range(374):
        _scan(p, t)
        steps.append((_pair(p, B + 5), p.word(B + 1), p.byte(B + 53), p.byte(B + 39), p.byte(B + 40),
                      p.byte(B + 61), p.word(B + 32), p.word(0xBA6)))
        if t in (190, 191, 195, 196, 252, 293, 347, 348, 349, 371, 372, 373):
            points[t] = deepcopy(p)
    return points, steps


def _state(image, t):
    return deepcopy(_path(image)[0][t])


def _fire(p, dx=0, dy=0, hp=1, player=16):
    """Select a new ordinary pellet, launched during this same scheduler scan."""
    _check(not p.word(W), "Expected the first pellet slot free")
    p.put(W, 1)
    p.put(0xBAD, 5768 + dx, 2)
    p.put(0xBB0, 426 + dy, 2)
    p.put(0xBB9, 64)
    p.put(0xBDD, 1)
    p.put(0xBCF, player)
    p.put(B + 39, hp)


def _impact(image, t, dx=0, dy=0, hp=1, player=16):
    p = _state(image, t - 1)
    _fire(p, dx, dy, hp, player)
    _scan(p, t)
    _check(_pair(p, B + 5) == (5784, 433) and p.word(B + 32) == 0xD652, "Unexpected body geometry")
    _check(_pair(p, W + 5) == (5784 + dx, 423 + dy) and p.word(W + 32) == 0xBE1D,
           "Unexpected pellet origin or descriptor")
    return p


def bosspider_axes(image):
    """258 controls. Offsets in pixels from the post-movement body center at (x, y - 10)."""
    result = []
    offsets = [(i, 0) for i in range(-34, 35)] + [(0, i) for i in range(-30, 31) if i]
    for t in (348, 349):
        for dx, dy in offsets:
            p = _impact(image, t, dx, dy)
            result.append(dict(t=t, x=p.word(B + 5), y=p.word(B + 8), dx=dx, dy=dy,
                               hit=0x849E10 in p.trace, lethal=0x849F85 in p.trace))
    return result


def _child_wave(image):
    p = _state(image, 252)
    p.put(0xBB0, 296, 2)  # One close pass while the boss is in descent.
    _scan(p, 253)
    _check((p.word(B + 2), p.byte(B + 53)) == (0x040A, 32), "Launch not armed")
    p.put(0xBB0, 431, 2)
    _interval(p, 254, 268)
    return p


def _map_words(p):
    return {a: p.word(a) for a, _ in p.writes if 0x7E2000 <= a < 0x7EA600 and not a & 1}


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the X1 USA image")
class BosspiderRoute(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_body_and_bridge_command_clocks_on_every_visit(self):
        p = _room(self.image)
        for t in range(446):
            _scan(p, t)
            if t < 125:
                continue
            if 348 <= t < 373:
                if t <= 356:
                    expected = (21, 128 if t == 356 else 0, 8 - (t - 348) % 8)
                elif t < 366:
                    expected = (17, 0, 366 - t)
                else:
                    expected = (18, 0, 376 - t)
            else:
                if t <= 141:
                    tick = t - 125
                elif t < 190:
                    tick = t - 142
                elif t <= 252:
                    tick = 0
                elif t < 348:
                    tick = t - 252
                else:
                    tick = min(t, 444) - 372
                frame = tick // 4 % 4
                expected = (frame, 128 if frame == 3 else 0, 4 - tick % 4)
            self.assertEqual(_clock(p, B), expected, t)
            if 191 <= t < 196 or 373 <= t < 378:
                image = 12 + t - 191 if t < 196 else 16 - (t - 373)
                for slot in SMALL[:8]:
                    self.assertEqual(_clock(p, slot), (image, 128 if t in (195, 377) else 0, 1), t)

    def test_landing_marker_is_read_before_both_walking_periods(self):
        p = _child_wave(self.image)
        for t in range(269, 367):
            _scan(p, t)
            for slot, landing, period in zip(CHILD[:4], (317, 317, 322, 322), (4, 4, 2, 2)):
                if t < 270:
                    continue
                if t < landing:
                    self.assertEqual(_clock(p, slot), (4, 128, 16 - (t - 270) % 16), t)
                    continue
                step = t - landing
                if step < 33:
                    frame = next(image for until, image in ((16, 5), (18, 6), (20, 7), (30, 8),
                                                            (32, 7), (33, 6)) if step < until)
                    self.assertEqual(_clock(p, slot)[:2], (frame, 128 if step == 32 else 0), t)
                else:
                    cell = (step - 33) // period % 2
                    self.assertEqual(_clock(p, slot), (5 + cell, 128 * cell, period - (step - 33) % period), t)

    def test_real_entrance_preview_and_six_bridge_turns(self):
        _, steps = _path(self.image)
        changes = [(t, pos, state, timer) for t, (pos, state, timer, *_) in enumerate(steps)
                   if not t or state != steps[t - 1][1]]
        self.assertEqual(changes, [
            (0, (5832, 224), 0x0100, 59), (59, (5832, 224), 0x0002, 0),
            (60, (5832, 224), 0x0202, 0), (125, (5832, 224), 0x0402, 16),
            (142, (5832, 264), 0x0804, 48), (190, (5832, 264), 0x0204, 0),
            (191, (5832, 264), 0x0E04, 60), (252, (5832, 264), 0x0404, 0),
            (294, (5832, 369), 0x0604, 0), (307, (5780, 369), 0x0404, 0),
            (311, (5780, 385), 0x0604, 0), (323, (5732, 385), 0x0404, 0),
            (331, (5732, 417), 0x0604, 0), (344, (5784, 417), 0x0404, 0),
            (348, (5784, 433), 0x1004, 24), (373, (5784, 433), 0x0C04, 1)])
        self.assertEqual([steps[t][5] for t in (294, 307, 311, 323, 331, 344)], [22, 20, 22, 20, 20, 22])
        self.assertEqual([steps[t][3] for t in (60, 61, 63, 125, 142, 143)], [0, 129, 130, 160, 160, 32])
        self.assertEqual([t for t, r in enumerate(steps) if r[4]], list(range(349, 373)))
        self.assertEqual([steps[t][2] for t in range(348, 373)], list(range(24, -1, -1)))
        self.assertEqual({r[6] for r in steps[59:]}, {0xD652})

    def test_all_lane_and_speed_words_are_selected_by_real_rng_and_low_seven_hp(self):
        start = _state(self.image, 373)
        for seed, x in enumerate((5832, 5784, 5736, 5688)):
            for hp in (1, 7, 8, 15, 16, 32, 135, 136, 144, 160):
                p = deepcopy(start)
                select(p, B)
                p.put(B + 2, 0)
                p.put(B + 39, hp)
                p.put(0xBA6, seed, 2)
                p.run(0x82DCEA)
                low = hp & 127
                speed = 4 if low >= 16 else 5 if low >= 8 else 6
                self.assertEqual((p.word(B + 5), p.byte(B + 62)), (x, 2 * (speed - 4)))
                self.assertEqual((p.word(B + 28), p.byte(B + 53)), ((-speed * 256) & 65535, 48))
                self.assertEqual(p.trace.count(0x849086), 1)

    def test_ninth_launch_uses_the_scene_zero_alias_but_adds_no_screen_packet(self):
        points, _ = _path(self.image)
        birth, before, opened, closed = (points[t] for t in (191, 195, 196, 373))
        self.assertEqual((birth.trace.count(0x849086), birth.trace.count(0x82E1B2), birth.trace.count(0x82E28B)),
                         (9, 9, 9))
        self.assertEqual([_pair(birth, s + 5) for s in SMALL[:9]],
                         [(5760, 411), (5808, 395), (5760, 379), (5808, 363), (5760, 347),
                          (5712, 331), (5760, 315), (5712, 299), (5760, 2133)])
        self.assertEqual({(birth.word(s), birth.byte(s + 10), birth.word(s + 12)) for s in SMALL[:9]},
                         {(0x0201, 60, B)})
        self.assertEqual((before.byte(SMALL[0] + 15) & 128, before.word(0xA5)), (128, 0))
        record = layouts.pointer_rows(self.image, layouts.GAMES["X1"])[9]
        grid = layouts.decode(self.image, record[0])
        self.assertEqual((grid.width, grid.height, grid.grid.count(0)), (23, 10, 193))
        self.assertEqual((grid.grid[22 + 8 * 23], birth.byte(0x7EE916), birth.byte(0x7EE836)), (0, 0, 9))
        bases = [0x7E332C, 0x7E3312, 0x7E32EC, 0x7E32D2, 0x7E32AC, 0x7E3286, 0x7E326C, 0x7E3246, 0x7E20AC]
        self.assertEqual([before.word(bases[-1] + 2 * i) for i in range(4)], [0] * 4)
        for p, entry, words, materials in ((opened, 0x82E2E4, (166, 167, 167, 168), (20, 21, 21, 22)),
                                           (closed, 0x82E31C, (165, 0, 0, 165), (0, 0, 0, 0))):
            self.assertEqual((p.trace.count(entry), p.trace.count(0x848011), p.trace.count(0x84916A)), (9, 9, 36))
            self.assertEqual(_map_words(p), {base + 2 * i: word for base in bases for i, word in enumerate(words)})
            self.assertEqual(tuple(asm.read(self.image, record[4] + value, 1)[0] for value in words), materials)
            self.assertEqual(p.word(0xA5), 320)
            q = deepcopy(p)
            q.db, q.d = 0x80, 0
            maps.drain(q, "X1", bytes(q.byte(0x7EF000 + i) for i in range(320)))
            self.assertEqual(sum(a & 65535 == 0x420B for a, _ in q.writes), 16)
        p = _state(self.image, 190)
        _reserve(p, SMALL[8:])
        _interval(p, 191, 196)
        self.assertEqual((p.trace.count(0x82E2E4), p.word(0xA5), len(_map_words(p))), (8, 320, 32))
        self.assertEqual((p.word(0x7E20AC), p.word(0xBA6)), (0, 0xE7EE))
        self.assertTrue(all(p.byte(0x7EF000 + i) == opened.byte(0x7EF000 + i) for i in range(320)))

    def test_turn_is_committed_before_the_vertical_proximity_pause(self):
        for delta in (-32, -31, 0, 31, 32):
            p = _state(self.image, 293)
            p.put(0xBB0, 369 + delta, 2)
            _scan(p, 294)
            self.assertLess(p.trace.index(0x82E140), p.trace.index(0x82E0B2))
            self.assertEqual((_pair(p, B + 5), p.word(B + 26)), ((5832, 369), 0xFC00))
            if abs(delta) < 32:
                self.assertEqual((p.word(B + 2), p.byte(B + 53)), (0x060A, 32))
            else:
                self.assertEqual((p.byte(B + 2), p.byte(B + 53)), (6, 0))
            if not delta:
                p.put(0xBB0, 431, 2)
                _interval(p, 295, 326)
                self.assertEqual((p.byte(B + 2), _pair(p, B + 5)), (6, (5832, 369)))
                _scan(p, 327)
                self.assertEqual((p.byte(B + 2), _pair(p, B + 5)), (6, (5828, 369)))

    def test_unhit_retreat_crosses_the_nominal_top_before_selecting_a_lane(self):
        p = _state(self.image, 373)
        _interval(p, 374, 442)
        for t, phase, y, speed in ((442, 12, 226, 768), (443, 12, 223, 768),
                                    (444, 0, 223, 768), (445, 8, 223, 0xFC00)):
            if t > 442:
                _scan(p, t)
            self.assertEqual((p.byte(B + 2), p.word(B + 8), p.word(B + 28)), (phase, y, speed))
            self.assertEqual(p.trace.count(0x849086), int(t == 445))
        self.assertEqual((p.word(B + 5), p.byte(B + 53), p.word(0xBA6)), (5784, 48, 0xB7A5))

    def test_zero_capacity_preserves_the_draws_but_removes_the_detour(self):
        p = _state(self.image, 190)
        _reserve(p, SMALL)
        _scan(p, 191)
        self.assertEqual((p.trace.count(0x849086), p.trace.count(0x82E1B2), p.trace.count(0x82E1B8)), (9, 9, 9))
        self.assertEqual((p.trace.count(0x82E28B), p.word(0xBA6)), (0, 0xE7EE))
        for t in range(192, 321):
            _scan(p, t)
            self.assertEqual(p.trace.count(0x848011), 0)
            self.assertEqual(p.word(B + 5), 5832)
            if t < 320:
                self.assertNotEqual(p.byte(B + 2), 16)
        self.assertEqual((_pair(p, B + 5), p.word(B + 1), p.byte(B + 53)), ((5832, 434), 0x1004, 24))

    def test_nine_effects_wait_for_the_owner_then_skip_reversing_the_markers(self):
        p = _impact(self.image, 349)
        original = _map_words(_path(self.image)[0][196])
        self.assertEqual(len(original), 36)
        for t in range(350, 391):
            _scan(p, t)
            self.assertEqual(p.trace.count(0x82E31C), 0)
            self.assertEqual(p.trace.count(0x82E29D), 9 if t == 390 else 0)
            self.assertEqual({p.word(s) for s in SMALL[:9]}, {0 if t == 390 else 0x0401})
        self.assertEqual({a: p.word(a) for a in original}, original)
        self.assertLess(p.trace.index(0x82DFA4), p.trace.index(0x82E29D))

    def test_child_launch_prefix_and_first_update_with_zero_to_four_free_slots(self):
        initial = _child_wave(self.image)
        expected = [(5818, 256, 0, -256, 512), (5846, 256, 0, 256, 512),
                    (5818, 253, 1, -768, 768), (5846, 253, 1, 768, 768)]
        for free in range(5):
            p = deepcopy(initial)
            _reserve(p, CHILD[free:])
            _scan(p, 269)
            self.assertEqual((p.byte(B + 53), p.trace.count(0x828358), p.trace.count(0x888162)),
                             (16, min(4, free + 1), 0))
            self.assertEqual(p.word(B + 55), (38 - free * 10) & 65535)
            for s, (x, y, variant, vx, vy) in zip(CHILD[:free], expected):
                self.assertEqual((_pair(p, s + 5), p.word(s), p.word(s + 12)), ((x, y), 1, B))
                self.assertEqual((p.byte(s + 11), p.word(s + 26), p.word(s + 28)), (variant, vx & 65535, vy))
            _scan(p, 270)
            self.assertEqual(p.trace.count(0x888162), free)
            for s in CHILD[:free]:
                self.assertEqual((p.word(s), p.byte(s + 10), p.byte(s + 39), p.byte(s + 19)),
                                 (0x0201, 43, 2, 16))
                self.assertLess(p.trace.index(0x888162), p.trace.index(0x82DB76))

    def test_each_child_moves_after_the_hold_before_owner_cleanup(self):
        p = _child_wave(self.image)
        observed = []
        for t in range(269, 424):
            if t == 381:
                _fire(p)
            if t == 423:
                _reserve(p, SMALL)
            _scan(p, t)
            phases = tuple(p.byte(s + 1) for s in CHILD[:4])
            if not observed or phases != observed[-1][1]:
                observed.append((t, phases))
            if t == 381:
                self.assertLess(p.trace.index(0x888162), p.trace.index(0x82DC78))
                self.assertEqual(p.byte(B + 1), 6)
            if 382 <= t <= 422:
                self.assertEqual([p.word(s + 5) for s in CHILD[:4]], [5753, 5832, 5740, 5785])
                self.assertEqual((p.trace.count(0x80D4C0), p.trace.count(0x888162)), (1, 0))
            if t == 422:
                self.assertEqual((p.word(0x1F13), p.trace.count(0x82E29D)), (0, 9))
        self.assertEqual(observed, [(269, (0, 0, 0, 0)), (270, (2, 2, 2, 2)), (317, (4, 4, 2, 2)),
                                    (322, (4, 4, 4, 4)), (350, (6, 6, 4, 4)), (355, (6, 6, 6, 6)),
                                    (423, (0, 0, 0, 0))])
        self.assertEqual([p.word(s + 5) for s in CHILD[:4]], [5752, 5831, 5743, 5782])
        self.assertEqual((p.trace.count(0x888182), p.trace.count(0x888186)), (4, 4))
        # The earlier weapon pass also retires a slot through the shared target.
        self.assertEqual(p.trace.count(0x8283A3), 5)
        self.assertLess(p.trace.index(0x8283A3), p.trace.index(0x888162))
        self.assertTrue(all(p.trace[i + 1] == 0x8283A3 for i, pc in enumerate(p.trace) if pc == 0x888186))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the X1 USA image")
class BosspiderHit(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_same_descriptor_reflects_then_accepts_the_two_axis_extrema(self):
        rows = bosspider_axes(self.image)
        self.assertEqual(len(rows), 258)
        for r in rows:
            contact = abs(r["dx"]) <= 30 and abs(r["dy"]) <= 23
            self.assertEqual((r["hit"], r["lethal"]), (contact, contact and r["t"] == 349), r)
        self.assertEqual(sum(v["hit"] for v in rows), 214)
        self.assertEqual(sum(v["lethal"] for v in rows), 107)
        for dx in (-30, 30):
            for dy in (-23, 23):
                p = _impact(self.image, 349, dx, dy)
                self.assertEqual((p.word(B + 1), p.byte(B + 39)), (6, 128))

    def test_opening_last_count_and_retreat_are_three_distinct_responses(self):
        for t, hurt in ((348, False), (349, True), (350, True), (372, True), (373, False)):
            p = _impact(self.image, t)
            self.assertLess(p.trace.index(0x80D439), p.trace.index(0x82DC78))
            self.assertIn(0x849E10, p.trace)
            self.assertEqual((p.byte(B + 39), p.byte(B + 40), p.byte(W + 1)),
                             (128, 10, 6) if hurt else (1, 0, 4))
            self.assertEqual((p.byte(B + 1), p.byte(P + 2)), (6, 24) if hurt else (4, 0))
            if t == 348:
                self.assertEqual((p.byte(B + 2), p.byte(B + 53)), (16, 24))
            if t == 373:
                self.assertEqual((p.byte(B + 2), p.byte(B + 53)), (12, 1))

    def test_zero_hp_masked_player_hp_and_surviving_boss(self):
        for hp, player, result, kind, phase, cool in (
                (0, 16, 0, 10, 4, 0), (128, 16, 0, 10, 4, 0),
                (24, 16, 0x97, 5, 4, 24), (1, 0, 128, 5, 4, 24),
                (1, 128, 128, 5, 4, 24), (1, 129, 128, 10, 6, 0)):
            p = _impact(self.image, 349, hp=hp, player=player)
            self.assertEqual((p.byte(B + 39), p.byte(B + 40), p.byte(B + 1), p.byte(B + 63)),
                             (result, kind, phase, cool))
            self.assertEqual(0x849B43 in p.trace, bool(hp))
            self.assertEqual(0x849E10 in p.trace, bool(hp & 127))
            self.assertEqual((0x82DCB7 in p.trace, 0x82DCBB in p.trace), (hp == 24, kind == 5))
            self.assertEqual((p.word(0x1F13), p.byte(0x1F17)), (0x101, 1) if phase == 6 else (0, 0))

    def test_free_slot_stops_at_the_cartridge_boundary_after_the_pellet_effect(self):
        p = _impact(self.image, 349)
        _interval(p, 350, 391)
        self.assertEqual((p.word(W), p.byte(SMALL[0] + 10)), (0, 9))
        _scan(p, 392, end=0x84A46D)
        self.assertEqual(p.trace.count(0x849086), 3)
        self.assertIn(0x84A4C6, p.trace)
        self.assertNotIn(0x84A46D, p.trace)

    def test_color_expansion_publisher_and_terminal_player_order(self):
        p = _impact(self.image, 349)
        p.put(0x7FD0E0, 0x7B)  # The last list entry points one byte past the initialized span.
        state = []
        levels = [0] * 224
        intensity = 1
        nonzero = []
        white = []
        handoff = []
        for t in range(350, 905):
            if t == 391:
                _reserve(p, SMALL)
            if t >= 900:
                # Admit the active action before the enemy pass at the request boundary.
                select(p, P)
                p.run(0x818258, stop=EDGES, limit=7000)
                prior, terminal = p.word(P + 2), p.pc
            _scan(p, t)
            if t >= 900:
                handoff.append((t, terminal, prior, p.word(P + 2), p.byte(0x1F23),
                                p.byte(0x1F10), p.byte(0x1F7B)))
            if t <= 837:
                self.assertEqual(_clock(p, B), (21, 0, 7), t)
            if not state or state[-1][1] != p.word(B + 1):
                state.append((t, p.word(B + 1), p.byte(B + 53)))
            self.assertEqual((p.word(0x1F13), p.byte(0x1F17)), (0x101, 1) if t < 390 else (0, 0))
            if 646 <= t <= 837:
                if t > 646 and not t & 1:
                    intensity = min(intensity + 1, 31)
                if t <= 662:
                    levels = levels[1:113] + [intensity] + levels[112:223]
                else:
                    # The second block move sees the first move's writes.
                    levels[:109] = levels[8:117]
                    levels[115:224] = levels[105:214]
                    levels[108:116] = [intensity] * 8
                self.assertEqual([p.byte(0x7FD000 + i) for i in range(224)],
                                 [level | 224 if level else 0 for level in levels])
                if all(levels):
                    nonzero.append(t)
                if min(levels) == 31:
                    white.append(t)
            self.assertEqual(p.byte(0x7FD0E0), 123)
            if t in (645, 646, 662, 663, 674, 706, 720, 837, 838, 899, 900, 901):
                q = deepcopy(p)
                scene._publish(q)
                self.assertEqual(scene._channels(q),
                                 {7: (64, 0x32, 0xAD2, 0x7F)} if 646 <= t <= 837 else {})
                if 646 <= t <= 837:
                    self.assertEqual([(q.byte(a), q.word(a + 1)) for a in (0xAD2, 0xAD5, 0xAD8)],
                                     [(240, 0xD000), (240, 0xD070), (1, 0xD0E0)])
                    self.assertEqual(q.byte(0xADB), 0)
                self.assertEqual(scene._port(q, 0x2131), [0 if t < 646 else 63])
                delta = max(0, 31 - (t - 838) // 2) if t >= 838 else 0
                self.assertEqual(scene._port(q, 0x2132), [bit | delta for bit in (32, 64, 128)])
        self.assertEqual(state, [(350, 6, 39), (390, 0x206, 255), (645, 0x406, 0), (646, 0x606, 192),
                                 (838, 0x806, 0), (900, 0xA06, 0), (901, 0, 0)])
        self.assertEqual(nonzero, list(range(674, 838)))
        self.assertEqual(white, list(range(720, 838)))
        self.assertEqual(handoff, [
            (900, 0x81995F, 0x021E, 0x021E, 1, 0, 0), (901, 0x8196E4, 26, 0, 1, 4, 1),
            (902, 0x8196E4, 26, 26, 1, 4, 1), (903, 0x818BF0, 0x021A, 0x021A, 1, 4, 1),
            (904, 0x818C34, 0x021A, 0x021A, 1, 4, 1)])


if __name__ == "__main__":
    unittest.main()
