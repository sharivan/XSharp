"""Anglerge setup, ascending pool order and parameterized $1B motion on X1.

The camera is stepped through the entry thresholds. Unless explicitly
changed, $0C32 is held at one and unrelated player/camera work is omitted.
"""
from copy import deepcopy
from functools import lru_cache
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_object_programs as programs
import native_placements as placements
import native_x1_stage01_columns as columns
import test_x1_stage_admission as entry
from test_x1_bank82_successors import EVENT, ITEM, motion, select
from test_x1_bank83_riders import ACTOR, SMALL, level
from test_x1_bee_capacity import Reads


STOP = (*entry.STOP, 0x849D07, 0x81816B)
MARKERS = {19: (3022, 0x80), 33: (4382, 0x82)}
POSITIONS = ((144, 48), (144, -48), (96, 40), (96, -40), (144, 0), (64, 0), (48, 16), (48, -16))
UPWARD = (224, -224, 240, -240, 0, 0, 112, -112)
HORIZONTAL = (-1024, -1280, -1280, -1312, -1952, -1296, -1840, -1696)
VERTICAL = (-256, -384, -128, -512, 0, 32, 128, 16)


def _require(ok, message):
    if not ok:
        raise ValueError(message)


@lru_cache(maxsize=1)
def water(image):
    p = level(image, 1)
    p.put(0x0BC8, 0xA552, 2)
    p.run(0x80DB70, limit=4000)
    p.run(0x80DB87, limit=30000)
    p.run(0x80E60D, limit=2000)
    events = placements.decode_directory(image, placements.DIRECTORIES["X1"])[1][2]
    return p, events, programs.catalogue("X1", image)


def admit(image, index):
    base, events, sets = water(image)
    p = deepcopy(base)
    row = events[index]
    # Use the corresponding object-set metadata only. The preceding
    # palette and resource crossings are outside these controlled scans.
    selector = {19: 2, 33: 4, 52: 6}[index]
    objects, _ = programs.probe_set("X1", image, sets, 1, selector)
    for address, value in objects.writes:
        if 0x7F8200 <= address < 0x7F8400:
            p.put(address, value)
    claims = entry._right(p, events, (row.column - 8)*32, 512, row.x - 88)
    slot = EVENT if index == 52 else ACTOR
    _require(claims == [(index, slot)], "Unexpected camera admission")
    if index in MARKERS:
        _require((row.kind, row.selector, row.y, row.x, row.parameter) == (3, 0x21, 633, *MARKERS[index]),
                 "Unexpected Anglerge marker")
    else:
        _require((row.kind, row.selector, row.x, row.y, row.parameter) == (2, 0x14, 6400, 608, 0),
                 "Unexpected room marker")
    return p


def _run(p, t, caller, end):
    entry._clear_lists(p)
    p.put(0x0B9C, t & 255)
    p.run(caller, stop=(*STOP, 0x80D372, 0x80D2AD) if caller == 0x80D367 else (*STOP, 0x80D2AD), limit=100000)
    _require((p.pc, p.s, p.db) == (end, 0x1FF, 0x86), f"Unexpected return at ${p.pc:06X}")


def actor(p, t):
    select(p, ACTOR)
    _run(p, t, 0x80D546, 0x80FA70)


def effect(p, s, t):
    select(p, s)
    _run(p, t, 0x80D367, 0x80D372)


def sweep(p, t):
    select(p, 0)
    p.put(0x1F19, 1)
    _run(p, t, 0x80D25A, 0x80D2AD)


def position(p, index, t, dx):
    x = MARKERS[index][0]
    left = ((x // 32 - 8)*32 if t == 1 else x-256 if t == 2 else x-255 if t == 3 else x-160)
    top = 512 if t < 4 else 505
    entry.layers._camera(p, left, top, x+dx)
    p.put(0x0BB0, top + 143, 2)


def pieces(p, code):
    return [a for a in range(SMALL, EVENT, 32) if p.byte(a) and p.byte(a + 10) == code]


@lru_cache(maxsize=2)
def _idle(image, index):
    """Isolate the body to reach the first choice with the original row."""
    p = admit(image, index)
    for t in range(1, 102):
        position(p, index, t, -88)
        actor(p, t)
    _require((p.word(ACTOR + 1), p.byte(ACTOR + 3), p.byte(ACTOR + 22)) == (2, 1, 1), "Unexpected idle")
    return p


def choose(image, index, dx, seed):
    p = deepcopy(_idle(image, index))
    position(p, index, 102, dx)
    p.put(0xBA6, seed, 2)
    return p


def _ready(image, timed):
    p = choose(image, 33, -40, 1) if timed else choose(image, 19, -88, 0)
    actor(p, 102)
    actor(p, 103)
    _require((p.byte(ACTOR + 2), p.byte(ACTOR + 3)) == ((6 if timed else 4), 1), "Wrong attack")
    return p


def _produce(p, seed):
    p.put(0xBA6, seed, 2)
    actor(p, 104)
    child, = pieces(p, 0x1B)
    return child


def _draw(n):
    high = (3*n >> 8) & 255
    return high << 8 | ((n+high) & 255)


def _rolls(n, count):
    for _ in range(count):
        n = _draw(n)
        yield n


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class Anglerge(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")
        cls.addClassCleanup(water.cache_clear)
        cls.addClassCleanup(_idle.cache_clear)

    def test_ordinary_item_actor_and_effect_order_through_the_first_pull(self):
        p = admit(self.image, 19)
        transitions, births, exits = [], [], []
        for t in range(1, 225):
            position(p, 19, t, -88)
            sweep(p, t)
            state = [p.byte(ACTOR + off) for off in (1, 2, 3)]
            if not transitions or transitions[-1][1:] != state:
                transitions.append([t, *state])
            if t == 1:
                self.assertNotIn(0x80D344, p.trace)
                self.assertEqual([(p.byte(s + 10), p.word(s + 12)) for s in (SMALL, ITEM, SMALL + 32)],
                                 [(0x1C, ACTOR), (0x0A, ACTOR), (0x1E, ACTOR)])
                self.assertEqual(p.trace.count(0x80D367), 2)
            if t == 2:
                self.assertLess(p.trace.index(0x80D344), p.trace.index(0x80D546))
                self.assertEqual(p.word(0x1E4D), 3022 - 256)
            if t == 3:
                self.assertEqual([p.word(a) for a in (0x1E5E, 0x1E60, 0x1E68, 0x1E6E)], [2862, 2878, 425, 505])
            if 0x82F196 in p.trace:
                births.append(t)
                self.assertLess(p.trace.index(0x82B63D), p.trace.index(0x82F196))
            if 0x82F2D8 in p.trace:
                exits.append(t)
            if t == 81:
                self.assertEqual(len(pieces(p, 0x20)), 20)
            if t == 104:
                child, = pieces(p, 0x1B)
                self.assertEqual((child, p.byte(child + 2), p.byte(child + 24)), (0x1BE8, 2, 0xE0))
                self.assertEqual(motion(p, child), (2866*256, 681*256, 256, 224))
            if t == 223:
                self.assertEqual((len(pieces(p, 0x20)), len(pieces(p, 0x1B))), (0, 14))
        self.assertEqual(transitions, [[1, 0, 2, 0], [3, 0, 4, 0], [81, 2, 0, 0], [82, 2, 0, 1],
                                       [102, 2, 4, 0], [103, 2, 4, 1], [223, 2, 0, 0], [224, 2, 0, 1]])
        self.assertEqual(births, list(range(104, 221, 4)))
        self.assertEqual(exits, list(range(160, 225, 4)))

    def test_rise_writes_the_low_page_after_narrowing_the_index(self):
        for index in MARKERS:
            p = admit(self.image, index)
            for t in range(1, 4):
                position(p, index, t, -88)
                actor(p, t)
            children = [p.word(ACTOR + k) for k in (26, 28, 15)]
            self.assertEqual(children, [SMALL, ITEM, SMALL + 32])
            self.assertEqual([p.word(a + 8) for a in children], [721, 696, 717])
            position(p, index, 4, -88)
            actor(p, 4)
            writes = [a & 65535 for a, _ in p.writes]
            self.assertEqual([a for a in writes if a in (0x31, 0x51)], [0x31, 0x31, 0x51])
            self.assertFalse(any(a+9 in writes for a in children))
            self.assertEqual([motion(p, a)[1] for a in children], [v*256 - 264 for v in (721, 696, 717)])
            # Isolate a borrow that the observed initial Y values do not cause.
            p.put(SMALL + 7, 512*256, 3)
            p.put(0x31, 0x4D)
            actor(p, 5)
            self.assertEqual((motion(p, SMALL)[1], p.byte(0x31)), (768*256 - 264, 0x4C))

    def test_unchecked_part_reservations_can_write_the_next_lane(self):
        for full in (False, True):
            p = admit(self.image, 19)
            for a in range(ITEM, SMALL, 48):
                p.put(a, 1)
            if full:
                for a in range(SMALL, EVENT, 32):
                    p.put(a, 1)
            actor(p, 1)  # End before any synthetic occupant can be dispatched.
            self.assertEqual(p.word(ACTOR + 28), SMALL)
            self.assertEqual((p.word(SMALL), p.byte(SMALL + 10), p.word(SMALL + 12)), (2, 0x0A, ACTOR))
            self.assertEqual(p.byte(SMALL + 32 + 11), 0x0A)
            if full:
                self.assertEqual((p.word(ACTOR + 26), p.word(ACTOR + 15)), (EVENT, EVENT))
                self.assertEqual((p.word(EVENT), p.byte(EVENT + 10), p.word(EVENT + 8)), (2, 0x1E, 797))
                self.assertEqual(p.word(SMALL + 8), 696)
            else:
                self.assertEqual((p.word(ACTOR + 26), p.word(ACTOR + 15)), (SMALL, SMALL + 32))
                self.assertEqual(p.word(SMALL + 8), 776)

    def test_each_movement_row_compares_the_prior_integer_then_steps_before_retirement(self):
        prepared = _ready(self.image, False)
        seen = set()
        for i, (distance, offset) in enumerate(POSITIONS):
            p = deepcopy(prepared)
            row = i*4
            s = _produce(p, row)
            self.assertEqual((p.byte(s + 11), p.trace.count(0x849086)), (row, 3))
            x, y = motion(p, s)[:2]
            self.assertEqual((x, y), ((3010 + (row & 7))*256, (633 + (row & 15))*256))
            with Reads(p, 0x86DE2B, 0x86DE6B) as log:
                effect(p, s, 104)
            self.assertEqual(log, [(op, base + row + j) for op, base in
                                   ((0x82F24C, 0x86DE2D), (0x82F254, 0x86DE2B),
                                    (0x82F25B, 0x86DE4B), (0x82F260, 0x86DE4D)) for j in (0, 1)])
            seen.update(a for _, a in log)
            x -= distance*256
            y += offset*256
            self.assertEqual((motion(p, s), p.word(s + 12)), ((x, y, 256, UPWARD[i]), x >> 8))
            for n in range(1, 70):
                previous = (motion(p, s)[0] >> 8) - (x >> 8)
                effect(p, s, 104+n)
                self.assertEqual(p.trace.count(0x848EEA), 2)
                self.assertEqual(motion(p, s), (x + n*256 + n*(n+1)*8, y - n*UPWARD[i],
                                                256 + n*16, UPWARD[i]))
                self.assertEqual(p.byte(s + 1), 4 if previous >= distance else 2)
                if previous >= distance:
                    break
            self.assertEqual(p.byte(s + 1), 4)
            effect(p, s, 105+n)
            self.assertEqual(p.word(s), 0)
            self.assertIn(0x82F2D8, p.trace)
        self.assertEqual(seen, set(range(0x86DE2B, 0x86DE6B)))

    def test_timed_launch_has_independent_horizontal_and_vertical_draws(self):
        prepared = _ready(self.image, True)
        seen = set()
        for seed in (*range(0, 32, 4), 0x4321):
            p = deepcopy(prepared)
            s = _produce(p, seed)
            self.assertEqual((p.byte(s + 11), p.trace.count(0x849086)), (0xFF, 2))
            first, second, third, fourth = _rolls(seed, 4)
            x, y = (4370 + (second & 7))*256, (633 + (first & 15))*256
            self.assertEqual(motion(p, s)[:2], (x, y))
            a, b = third & 28, fourth & 28
            if seed == 0x4321:
                self.assertEqual((a, b), (28, 4))
            with Reads(p, 0x86DE6B, 0x86DE8B) as log:
                effect(p, s, 104)
            self.assertEqual(log, [(op, addr+j) for op, addr in
                                   ((0x82F29C, 0x86DE6B+a), (0x82F2A9, 0x86DE6D+b)) for j in (0, 1)])
            seen.update(addr for _, addr in log)
            vx, up = HORIZONTAL[a//4], VERTICAL[b//4]
            self.assertEqual(motion(p, s), (x, y, vx, up))
            self.assertEqual((p.word(0xBA6), p.byte(s + 16)), (fourth, 60))
            for n in range(1, 61):
                effect(p, s, 104+n)
                self.assertEqual(p.trace.count(0x848EEA), 1)
                vx, up = vx+16, up+16
                x, y = x+vx, y-up
                if up >= 768:
                    up = 512 + (up & 255)
                self.assertEqual(motion(p, s), (x, y, vx, up))
                self.assertEqual((p.byte(s + 16), p.byte(s + 1)), (60-n, 4 if n == 60 else 2))
            effect(p, s, 165)
            self.assertEqual(p.word(s), 0)
            self.assertIn(0x82F2D8, p.trace)
        self.assertEqual(seen, set(range(0x86DE6B, 0x86DE8B)))

    def test_failed_four_visit_request_costs_no_draws_and_waits_for_its_clock(self):
        for timed in (False, True):
            p = _ready(self.image, timed)
            for s in range(SMALL, EVENT, 32):
                if p.byte(s) == 0:
                    p.put(s, 1)
            p.put(0xBA6, 0x4321, 2)
            for t in range(104, 108):
                actor(p, t)
                self.assertEqual(p.trace.count(0x8282D3), int(t == 104))
                self.assertEqual((p.trace.count(0x849086), p.word(0xBA6)), (0, 0x4321))
                self.assertEqual(pieces(p, 0x1B), [])
                p.put(EVENT - 32, 0)
            actor(p, 108)
            self.assertEqual(pieces(p, 0x1B), [EVENT - 32])
            self.assertEqual(p.trace.count(0x849086), 2 if timed else 3)

    def test_column_variant_borrows_the_adjacent_word_and_obeys_stale_parent_fields(self):
        # Reuse the verified column's active producer with a forced timer.
        # Copy only the local slots and camera into an initialized stage.
        source = columns.active_dispatch(self.image)
        s, = pieces(source, 0x1B)
        self.assertEqual((s, source.word(s + 12)), (0x1968, SMALL))
        level_one = level(self.image, 1)
        for addr in (*range(SMALL, SMALL + 128), *range(0x1E4D, 0x1E54)):
            level_one.put(addr, source.byte(addr))
        level_one.put(s + 41, 0x4578, 2)
        for slot, phase, clock in ((1, 4, 255), (0, 4, 255), (0, 0, 237), (0, 0, 238)):
            p = deepcopy(level_one)
            if not slot:
                p.put(SMALL, 0)
                p.put(SMALL + 10, 0x31)
            p.put(SMALL + 2, phase)
            p.put(SMALL + 11, clock)
            x, y = motion(p, s)[:2]
            effect(p, s, 1)
            reset = not phase and clock >= 238
            self.assertEqual(0x82F204 in p.trace, reset)
            self.assertEqual(0x82F340 in p.trace, bool(phase))
            self.assertEqual((p.byte(s + 16), p.byte(s + 31)), (14, 8 if reset else 80))
            v = -8 if reset else 1069
            self.assertEqual(motion(p, s), (x+v, y-256, v, 256))
            self.assertEqual([(a, b) for a, b in p.writes if a in (s+41, s+42)],
                             [(s+41, 0), (s+42, 0), (s+41, 0x78), (s+42, 0x45)])

    @unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + g) for g in ("X2", "X3")),
                         "Requires the approved X2 and X3 USA images")
    def test_no_identical_complete_numeric_tables_in_the_other_revisions(self):
        for game in ("X2", "X3"):
            image = asm.load_game(game)
            for addr, count in ((0x86DE2B, 32), (0x86DE4B, 32), (0x86DE6B, 32), (0x86DE8B, 16)):
                off = asm.offset(addr)
                self.assertEqual(image.find(self.image[off:off+count]), -1, (game, addr))
