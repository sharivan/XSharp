"""X1 USA 1.0. Highway traffic and the two producers of small effect $23."""
from copy import deepcopy
from functools import lru_cache
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_camera_preload as preload
import native_object_programs as programs
import native_placements as placements
import test_x1_mole_borer as borer
import test_x1_stage_admission as entry
from test_x1_bank82_successors import ITEM, motion, select, slab_before_release, slab_visit
from test_x1_bank83_riders import SMALL, level
from test_x1_bee_capacity import Reads


END = 0x1D08
STOP = (*entry.STOP, 0x849D07, 0x81816B)
CARS = {
    1: (0x8582EB, 319, 360, 0x11),
    2: (0x8582F3, 383, 368, 0x05),
    3: (0x8582FB, 479, 360, 0x11),
    5: (0x85830A, 511, 363, 0x27),
}
SPEEDS = (-576, -512, -640, -768, -464, -512, -640, -896)
# Marker 2 has no exhaust or colocated type 2 event. Inputs relative to
# its X at scan and dispatch. A full-lane case frees one before recrossing.
REENTRY = (("ahead", -1, -1, 0), ("equal", 0, 0, 0), ("past", 1, 1, 0),
           ("enter", 0, -1, 0), ("leave", -1, 0, 0), ("jump", 1, -1, 0),
           ("last", 0, 0, 30), ("full", 0, 0, 31), ("expiry", -1, -1, 0))
COLUMNS = "checkpoint calls slot x y freeEffects".split()


def _require(ok, reason):
    if not ok:
        raise ValueError(reason)


@lru_cache(maxsize=1)
def _base(image):
    events = placements.decode_directory(image, placements.DIRECTORIES["X1"])[0][2]
    p = preload.build(image, 0, events)
    resources, _ = programs.probe_set("X1", image, programs.catalogue("X1", image), 0, 0)
    for addr, v in resources.writes:
        if 0x7F8200 <= addr < 0x7F8400:
            p.put(addr, v)
    p.put(0xBCF, 16)
    p.put(0xBA6, 0x45F1, 2)
    p.put(0xB9C, 7)
    return p, events


def _cross(p, events, previous, left, player):
    select(p, 0)
    entry.layers._camera(p, left, 256, player)
    p.put(0x1E6A, previous, 2)
    p.put(0xBB0, 352, 2)
    p.run(0x80DC4C, limit=5000)
    return preload.claims(p, events)


def _traffic(image, index, direction=1, delta=-1, occupied=0):
    source, events = _base(image)
    event = events[index]
    _require((event.kind, event.selector) == (1, 0x21) and
             (event.address, event.x, event.y, event.parameter) == CARS[index], "Wrong car placement")
    p = deepcopy(source)
    for k in range(31):
        s = SMALL + 32*k
        p.put(s, int(k < occupied))
        p.put(s + 4, 144)
        p.put(s + 7, 72)
    left = (event.column - 8)*32 if direction == 1 else (event.column + 1)*32 - 1
    claims = _cross(p, events, left - direction, left, event.x + delta)
    s = SMALL + occupied*32 if occupied < 31 else 0
    _require([pair for pair in claims if pair[0] == index] == ([(index, s)] if s else []),
             "Unexpected car reservation")
    return p, s, left


def _run(p, s=SMALL, *, sweep=None):
    select(p, s)
    entry._clear_lists(p)
    start, end = 0x80D367, 0x80D372
    if sweep is not None:
        start, end = 0x80D293, 0x80D2A0
        p.put(0x1F17, sweep)
    p.run(start, stop=(end, *STOP), limit=16000)
    _require((p.pc, p.s, p.db) == (end, 0x1FF, 0x86), f"Unexpected pool boundary at ${p.pc:06X}")


def car_reentry(image, direction, name, scan, first, occupied):
    """One rightward or leftward camera-strip crossing, then leave and recross."""
    _, events = _base(image)
    p, slot, left = _traffic(image, 2, direction, scan, occupied)
    x = events[2].x
    marker = preload.OCCUPANCY + 10
    calls = 0
    rows, claims = [], []

    def sample():
        active = [s for s in range(SMALL, END, 32) if p.byte(s) and p.byte(s + 10) == 0x21]
        _require(len(active) <= 1, "Duplicate pool occupant")
        s = active[0] if active else 0
        pos = motion(p, s)[:2] if s else (0, 0)
        rows.append([len(rows), calls, s, *pos, sum(not p.word(a) for a in range(SMALL, END, 32))])
        claims.append(p.byte(marker))

    sample()
    p.put(0xBAD, x + first, 2)
    if slot:
        while p.byte(slot):
            _run(p, slot)
            calls += 1
            if name != "expiry":
                break
            _require(calls < 250, "Car did not leave the draw window")
    sample()
    if occupied == 31:
        p.put(0x1CE8, 0, 2)
    _cross(p, events, left, left - direction, x - 1)
    sample()
    _cross(p, events, left - direction, left, x - 1)
    sample()
    return rows, claims


def _word(image, bus):
    return int.from_bytes(asm.read(image, bus, 2), "little", signed=True)


def _positions(index):
    return [(0x82F64E, 0x86DF06 + index), (0x82F653, 0x86DEB6 + index),
            (0x82F660, 0x86DEC6 + 2*index), (0x82F660, 0x86DEC7 + 2*index),
            (0x82F665, 0x86DEE6 + 2*index), (0x82F665, 0x86DEE7 + 2*index)]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class Traffic(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")
        cls.addClassCleanup(_base.cache_clear)

    def test_real_markers_and_all_eight_speed_indexes(self):
        seen = set()
        for index, (_, x, y, parameter) in CARS.items():
            seed, slot, _ = _traffic(self.image, index)
            model = parameter >> 4
            # Run the authored row first. Vary only the low three bits for
            # controlled reads that the four markers do not supply.
            for i in [parameter & 7, *(j for j in range(8) if j != parameter & 7)]:
                p = deepcopy(seed)
                if i != parameter & 7:
                    p.put(slot + 11, parameter & 0xF8 | i)
                with Reads(p, 0x86DE9B, 0x86DEB6) as log:
                    _run(p, slot)
                self.assertEqual(log, [(0x82F567, 0x86DE9E+i), (0x82F571, 0x86DEA6+2*i),
                                       (0x82F571, 0x86DEA7+2*i), (0x82F584, 0x86DE9B+model)])
                seen.update(a for _, a in log)
                self.assertEqual(motion(p, slot), (x*256 + 144 + SPEEDS[i], y*256 + 72, SPEEDS[i], 0))
                self.assertEqual((p.byte(slot + 18), p.byte(slot + 22)), (4 if i < 4 else 0xFE, 0x3A + model))
                self.assertEqual((p.byte(slot + 24), p.byte(slot + 17)),
                                 ((0x4C, 0x2B), (0x7C, 0x2D), (0xBC, 0x2F))[model])
                self.assertEqual((p.byte(slot + 1), p.byte(slot + 19)), (1, 1))
                self.assertNotIn(0x849086, p.trace)
        self.assertEqual(seen, set(range(0x86DE9B, 0x86DEB6)))

    def test_equality_retires_without_rearming_on_either_camera_edge(self):
        for direction in (-1, 1):
            for case in REENTRY:
                name, scan, first, occupied = case
                with self.subTest(direction=direction, name=name):
                    rows, flags = car_reentry(self.image, direction, *case)
                    if name == "full":
                        self.assertEqual(flags, [0, 0, 0, 1])
                        self.assertEqual([r[2] for r in rows], [0, 0, 0, 0x1CE8])
                        self.assertEqual([r[-1] for r in rows], [0, 0, 1, 0])
                        continue
                    self.assertEqual(flags, [1]*4)
                    self.assertEqual(rows[0][2:5], [SMALL + occupied*32, 383*256 + 144, 368*256 + 72])
                    if name == "expiry":
                        self.assertEqual(rows[1][1], 49 if direction == -1 else 192)
                    if first >= 0 or name == "expiry":
                        self.assertEqual([r[2] for r in rows[1:]], [0]*3)
                        self.assertEqual(rows[-1][-1], 31 - occupied)
                    else:
                        self.assertEqual(rows[1][2:5], [SMALL, 381*256 + 144, 368*256 + 72])
                        self.assertEqual(rows[1][1:], rows[3][1:])

    def test_entry_filter_precedes_reads_and_clears_only_the_slot_header(self):
        for i, (_, x, y, _) in CARS.items():
            for d in (-1, 1):
                p, s, _ = _traffic(self.image, i, direction=d, delta=-1)
                flag = preload.OCCUPANCY + i*5
                self.assertEqual((p.word(s), p.word(s + 12), p.byte(flag)), (1, flag & 65535, 1))
                p.put(0xBAD, x, 2)
                with Reads(p, 0x86DE9B, 0x86DEB6) as log:
                    _run(p, s)
                self.assertFalse(log)
                self.assertIn(0x82F55C, p.trace)
                self.assertIn(0x828398, p.trace)
                self.assertNotIn(0x828387, p.trace)
                self.assertEqual((p.word(s), p.word(s + 12), p.byte(flag)), (0, flag & 65535, 1))
                self.assertEqual(motion(p, s)[:2], (x*256 + 144, y*256 + 72))

    def test_exhaust_allocates_before_two_draws_and_before_the_parent_steps(self):
        for clock, used, called, draws in ((7, 0, False, 0), (8, 30, True, 0), (8, 29, True, 2),
                                           (0, 0, True, 2), (255, 0, False, 0)):
            p, s, _ = _traffic(self.image, 5, occupied=used)
            p.put(0xB9C, clock)
            if used < 30:
                p.put(s + 32 + 12, 0xC0A4, 2)
            _run(p, s)
            self.assertEqual(p.trace.count(0x8282D3), int(called))
            self.assertEqual(p.trace.count(0x849086), draws)
            self.assertEqual(p.word(0xBA6), 0x7537 if draws else 0x45F1)
            self.assertEqual(motion(p, s), (511*256 + 144 - 896, 363*256 + 72, -896, 0))
            if called:
                self.assertLess(p.trace.index(0x8282D3), p.trace.index(0x82823E))
            if draws:
                self.assertLess(p.trace.index(0x8282D3), p.trace.index(0x849086))
                self.assertLess(p.trace.index(0x82F60B), p.trace.index(0x82823E))
                child = s + 32
                self.assertEqual((p.word(child), p.word(child + 10), p.word(child + 12)), (1, 0x8009, 0xC000))
                self.assertEqual(motion(p, child), (530*256 + 144, 351*256 + 72, 0, 0))

    def test_same_pass_child_order_and_frozen_dispatch(self):
        for earlier in (True, False):
            p, s, _ = _traffic(self.image, 5, occupied=int(earlier))
            if earlier:
                p.put(SMALL, 0)
            p.put(0xB9C, 8)
            _run(p, sweep=0)
            child = SMALL if earlier else SMALL + 32
            self.assertEqual((p.word(child), p.word(child + 10)), (1 if earlier else 0x0101, 0x8009))
            self.assertEqual(0x81EFF1 in p.trace, not earlier)
            if earlier:
                _run(p, child)
            self.assertEqual(motion(p, child), (530*256 + 144 + 192, 349*256 + 72, 186, 512))
        p, s, _ = _traffic(self.image, 2)
        _run(p, s)
        before = motion(p, s)
        _run(p, sweep=1)
        self.assertIn(0x8280B4, p.trace)
        self.assertNotIn(0x82F54D, p.trace)
        self.assertEqual(motion(p, s), before)
        p.put(s, 0x81)  # Synthetic dispatch opt-in during the restricted pass.
        _run(p, sweep=1)
        self.assertIn(0x82F54D, p.trace)
        self.assertEqual(motion(p, s)[0], before[0] - 512)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class FallingPieces(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")
        streams = placements.decode_directory(cls.image, placements.DIRECTORIES["X1"])
        highway, mine = streams[0][2][56], streams[3][2][48]
        _require((highway.kind, highway.selector, highway.x, highway.y) == (0, 9, 3984, 386), "Wrong highway slab")
        _require((mine.kind, mine.selector, mine.x, mine.y) == (3, 44, 2592, 872), "Wrong second Mole Borer")
        # Only visit the parent until the next burst. The slab has one
        # pending impact and eight earlier pieces. The drill has none.
        cls.slab = slab_before_release(level(cls.image, 0), highway)
        cls.drill = borer.fixture(cls.image, mine)
        for t in range(1, 17):
            borer.visit(cls.drill, t)
        _require([cls.slab.byte(SMALL+32*k+10) for k in range(9)] == [0x22] + [0x23]*8,
                 "Unexpected earlier slab burst")
        _require(all(not cls.drill.word(a) for a in range(SMALL, END, 32)), "Drill burst already active")

    def check_launch(self, p, s, variant):
        high = variant >= 128
        i = variant & 0x7F
        self.assertLess(i, 16)
        self.assertEqual((p.word(s), p.byte(s + 10), p.byte(s + 11)), (1, 0x23, variant))
        x, y = motion(p, s)[:2]
        gravity = asm.read(self.image, 0x86DF06 + i, 1)[0]
        vx = _word(self.image, 0x86DEC6 + 2*i)
        up = _word(self.image, 0x86DEE6 + 2*i) - gravity
        with Reads(p, 0x86DEB6, 0x86DF16) as seen:
            _run(p, s)
        self.assertEqual(seen, _positions(i))
        self.assertEqual(motion(p, s), (x + vx, y - up, vx, up))
        self.assertEqual(p.byte(s + 30), gravity)
        self.assertEqual(p.byte(s + 19), 1 if high else 7)
        self.assertEqual(p.word(s + 20), (0xC2BF if high else 0xBEA5) + 5*(i % 3))
        self.assertEqual(p.byte(s + 22), 0x49 if high else 0x37)
        self.assertEqual(p.byte(s + 23), (0x84 if high else 0x81) + i % 3)
        self.assertEqual(0x8280B4 in p.trace, bool((variant ^ p.byte(0xB9C)) & 1))
        return vx, up, gravity

    def test_all_eight_highway_and_sixteen_drill_rows_drive_the_same_vectors(self):
        vectors = {}
        reads = set()
        for start in range(0, 64, 8):
            p = deepcopy(self.slab)
            # Small seed values survive the first generator update because
            # the high byte of the 16-bit triple is still zero.
            p.put(0xBA6, start // 8, 2)
            with Reads(p, 0x86DA5F, 0x86DA9F) as log:
                slab_visit(p)
            self.assertEqual((p.pc, p.word(ITEM + 38)), (0x80F38D, 0xDA5F + start))
            self.assertEqual(log, [(0x82EA8C, 0x86DA5F + start + i) for i in reversed(range(8))])
            for j, (_, addr) in enumerate(log):
                reads.add(addr)
                s = SMALL + 32*(j + 9)
                variant = asm.read(self.image, addr, 1)[0]
                self.assertLess(variant, 16)
                self.assertEqual(motion(p, s)[:2], (3968*256, (370 + 4*j)*256))
                vectors[variant] = self.check_launch(p, s, variant)
        self.assertEqual(set(vectors), set(range(16)))
        self.assertEqual(reads, set(range(0x86DA5F, 0x86DA9F)))
        reads.clear()
        alternates = set()
        for start in range(0, 64, 4):
            p = deepcopy(self.drill)
            p.put(0xBA6, start, 2)
            with Reads(p, 0x86CEBB, 0x86CEFB) as log:
                borer.visit(p, 17)
            self.assertEqual(p.pc, 0x80FAA7)
            self.assertEqual(log, [(0x83C37A, 0x86CEBB + start + i) for i in reversed(range(4))]*3)
            for j, (_, addr) in enumerate(log):
                reads.add(addr)
                s = SMALL + 32*j
                variant = asm.read(self.image, addr, 1)[0]
                alternates.add(variant)
                self.assertEqual(motion(p, s)[:2], ((2632 + 16*(j//4))*256, 824*256))
                self.assertEqual(p.byte(s + 11), variant)
                if j < 4:
                    self.assertEqual(self.check_launch(p, s, variant), vectors[variant & 0x7F])
        self.assertEqual(alternates, set(range(128, 144)))
        self.assertEqual(reads, set(range(0x86CEBB, 0x86CEFB)))

    def test_slab_parameter_selects_the_side_of_the_vertical_burst(self):
        rows = placements.decode_directory(self.image, placements.DIRECTORIES["X1"])[0][2]
        road = level(self.image, 0)
        for i, parameter in ((56, 0), (59, 0), (61, 1), (63, 2), (74, 2)):
            event = rows[i]
            self.assertEqual((event.kind, event.selector, event.parameter), (0, 9, parameter))
            p = slab_before_release(road, event)
            with Reads(p, 0x86DA4A, 0x86DA4D) as log:
                slab_visit(p)
            self.assertEqual(log, [(0x82EA55, 0x86DA4A + parameter)])
            self.assertEqual(p.word(ITEM + 41), 16 if parameter == 2 else 0xFFF0)
            self.assertEqual(p.word(SMALL + 9*32 + 5), event.x + (16 if parameter == 2 else -16))

    def test_random_advance_belongs_to_the_burst_even_if_no_piece_fits(self):
        for free in (0, 1, 3):
            for mine, template in ((False, self.slab), (True, self.drill)):
                p = deepcopy(template)
                p.put(0xBA6, 0x45F1, 2)
                for s in range(SMALL, END - 32*free, 32):
                    p.put(s, 1)
                if mine:
                    borer.visit(p, 17)
                else:
                    slab_visit(p)
                draws = 3 if mine else 1
                self.assertEqual(p.trace.count(0x849086), draws)
                self.assertEqual(p.trace.count(0x8282D3), draws + free)
                self.assertEqual(p.trace.count(0x83C37A if mine else 0x82EA8C), free)
                self.assertEqual(p.word(0xBA6), 0x5F96 if mine else 0xD1C2)
                self.assertLess(p.trace.index(0x849086), p.trace.index(0x8282D3))
                self.assertEqual([p.byte(a+10) for a in range(END - 32*free, END, 32)], [0x23]*free)

    def test_drill_snap_sign_extends_independent_offset_bytes(self):
        # Boundary controls at the producer itself. The room cut above
        # supplies positive X offsets, not this signed stress pair.
        for dx, dy in ((-1, 1), (1, -1), (-128, 127), (127, -128)):
            p = deepcopy(self.drill)
            s = borer.BODY
            select(p, s)
            p.put(s + 5, 2592, 2)
            p.put(s + 8, 864, 2)
            p.put(s + 41, dx & 255)
            p.put(s + 42, dy & 255)
            p.run(0x83C316, limit=1500)
            self.assertEqual((p.pc, p.m, p.ix), (0x83C386, 8, 8))
            self.assertEqual(0x83C346 in p.trace, dx < 0)
            self.assertEqual(0x83C360 in p.trace, dy < 0)
            centers = [(p.word(a + 5), p.word(a + 8)) for a in range(SMALL, SMALL+128, 32)]
            self.assertEqual(centers, [((2592 + dx)//16*16 + 8, (864 + dy)//16*16 + 8)]*4)

    def test_hidden_drill_piece_moves_once_before_next_draw_turn_retires_it(self):
        p = deepcopy(self.drill)
        p.put(0xBA6, 0, 2)
        borer.visit(p, 17)
        self.assertEqual((p.word(SMALL + 8), p.word(0x1E50)), (824, 856))
        self.check_launch(p, SMALL, 0x83)
        self.assertEqual((p.word(SMALL), p.byte(SMALL + 14)), (0x0101, 0))
        self.check_launch(p, SMALL + 32, 0x82)
        self.assertEqual(p.word(SMALL + 32), 0)
        prior = motion(p, SMALL)
        p.put(0xB9C, 18)
        _run(p, SMALL)
        self.assertEqual(motion(p, SMALL), (prior[0]+128, prior[1]+360, 128, -360))
        self.assertIn(0x8280B4, p.trace)
        self.assertEqual(p.word(SMALL), 0)


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + g) for g in ("X1", "X2", "X3")),
                     "Requires all three approved USA images")
class TableComparison(unittest.TestCase):
    def test_complete_launch_tables_are_not_reused_verbatim(self):
        x1, x2, x3 = (asm.load_game(g) for g in ("X1", "X2", "X3"))
        for start, size in ((0x86DE9B, 27), (0x86DEA6, 16), (0x86DEB6, 16), (0x86DEC6, 32),
                            (0x86DEE6, 32), (0x86DF06, 16), (0x86DA5F, 64), (0x86CEBB, 64)):
            table = asm.read(x1, start, size)
            self.assertEqual(x1.count(table), 1)
            self.assertEqual((x2.count(table), x3.count(table)), (0, 0))


if __name__ == "__main__":
    unittest.main()
