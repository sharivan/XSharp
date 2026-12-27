"""X1 dynamic road carrier admission, timeline, indexed parameters and bounded allocator cases."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_checkpoints as checkpoints
import native_placements as placements
import test_x1_bomb_slot_order as actions
import test_x1_stage_admission as stage
from native_probe import M, X, Probe
from test_x1_bee_capacity import Reads


P = 0x0BA8
E = 0x1D08
A, B, C, D = (0x0E68 + 64*i for i in range(4))
COLUMNS = ("age", "phase", "turn", "drop", "x", "y", "vx", "timer", "pulse",
           "drawOffset", "choicePlayerX", "emitX", "emitY")
# Single-step boundary controls use a whole-pixel start and a velocity in
# eighths per visit. The upper camera limit need not be a normal CP1 value.
BOUNDS = {
    "lower_inside": (7042, -11, 7424),
    "lower_cross": (7041, -11, 7424),
    "upper_inside": (7486, 11, 7424),
    "upper_cross": (7487, 11, 7424),
    "upper_reduced": (7487, 11, 7168),
    "upper_actual": (7743, 11, 7424),
}
STOP = actions.salvo.STOP


def _require(value, message):
    if not value:
        raise ValueError(message)


def _select(p, slot):
    p.d = slot
    p.p |= M | X
    p.x &= 255
    p.y &= 255


def _begin(image):
    events = placements.decode_directory(image, placements.DIRECTORIES["X1"])[0][2]
    row = events[87]
    _require((row.address, row.kind, row.selector, row.parameter, row.x, row.y) ==
             (0x85858B, 2, 14, 0, 6848, 384), "Wrong road marker")
    p = stage.foreground(image, 0)
    p.run(0x80DB70, limit=7000)
    p.run(0x80DB87, limit=30000)
    _require(stage._right(p, events, 6592, 256, 6720) == [(87, E)], "Unexpected event claim")
    points, _ = checkpoints.resolve(image, checkpoints.LAYOUTS["X1"])
    cp = next(row for row in points if row["stage"] == 0 and row["index"] == 1)
    _require(cp["address"] == 0x86A80F and cp["limits"] == [0, 6912, 256, 256], "Changed CP1")
    p.put(0x1F81, 1)
    for index, limit in enumerate(cp["limits"]):
        p.put(0x1E56 + index*2, limit, 2)
    _select(p, P)
    p.p &= ~M
    p.run(0x818208, stop=(0x818220,))
    _select(p, 0)
    p.run(0x80DDF1, stop=STOP)
    _require(p.pc == 0x80DE28 and p.s == 0x1FF, "Camera initialization failed")
    p.put(0x1E89, cp["installedControl"])
    p.put(0x1E8D, 3296, 2)
    p.put(0x1E90, 0, 2)
    p.put(0xBA6, 0x1234, 2)
    actions._player(p, image, 6720, 432)
    return p


def _row(p, age, selector=-1, player=-1, x=-1, y=-1):
    return [age, p.byte(A + 2), p.word(A + 51), p.word(A + 53),
            p.word(A + 5)*256 + p.byte(A + 4), p.word(A + 8)*256 + p.byte(A + 7),
            (p.word(A + 26) ^ 32768) - 32768, p.byte(A + 57), int(0x88944E in p.trace),
            selector, player, x, y]


def controlled_step(image, x, speed, limit):
    """Synthetic turn in progress at an odd clock tick. Return the entire state."""
    p = Probe(image, d=A, db=0x86)
    for addr, value in ((A, 1), (A + 1, 2), (A + 2, 6), (A + 10, 26), (A + 57, 30), (0xB9C, 1)):
        p.put(addr, value)
    for addr, value in ((A + 5, x), (A + 8, 320), (A + 26, speed*32), (A + 51, 2),
                        (A + 53, 2), (A + 55, -1), (0x1E58, limit)):
        p.put(addr, value & 65535, 2)
    p.run(0x8893A4, stop=STOP, limit=1000)
    _require(0x889719 in p.trace and p.pc not in STOP and p.s == 0x1FF, "Unexpected clamp path")
    return p


def highway_trace(image, *, save=()):
    """One isolated highway column and held Right, through the first contact boundary.

    Setup is age zero. Both child and carrier phases then run in the scheduler
    with the native follow and BG2 workers. Saved visits are optional test forks.
    """
    p = _begin(image)
    rows, forks = [], {}
    events = dict(turns=[], emissions=[], clamps=[], pages=[], exit=[], gates={}, cameras={}, scans=[])
    write = p._write

    def watch(address, value, bits):
        pc = p.trace[-1]
        if pc == 0x8894EB:
            _require((p.d, address, bits) == (A, A + 51, 16), "Unexpected turn timer store")
            inputs[0:2] = p.x, p.word(P + 5)
            events["turns"].append((age, p.x, p.word(P + 5), value))
        elif pc == 0x889548:
            _require(p.d == A and bits == 16 and address & 65535 == p.x + 8 and
                     p.word(p.x + 12) == A and p.word(p.x + 10) == 0x8011, "Unlinked delivery")
            inputs[2:] = p.word(p.x + 5), value
            events["emissions"].append((age, p.x, *inputs[2:]))
        elif pc in (0x889738, 0x88974B):
            events["clamps"].append((age, pc, p.word(A + 5), p.byte(A + 4), p.word(0x1E58), value))
        write(address, value, bits)

    def right(cpu):
        at = actions._action(cpu, 0x100)
        _require(at not in STOP, "Player action reached a device boundary")

    for age in range(1, 1026):
        _select(p, 0)
        stage._clear_lists(p)
        p.put(0xB9C, (p.byte(0xB9C) + 1) & 255)
        inputs = [-1, -1, -1, -1]
        p._write = watch
        try:
            p.run(0x809A96, hooks={0x81812E: right}, stop=(0x809AA0, *STOP), limit=45000)
        finally:
            del p._write
        if age == 1025:
            _require((p.pc, p.d) == (0x849D07, 0x1428), "Changed contact boundary")
            break
        _require((p.pc, p.s, p.word(P + 8), p.word(0x1E50)) == (0x809AA0, 0x1FF, 431, 256),
                 f"Unexpected pass at {age}")
        if age in (199, 200, 201, 202):
            events["gates"][age] = (p.word(P + 5), p.word(0x1E4D), p.word(0x1E58), p.word(0x1E60),
                                   p.byte(0x1F81), p.word(E), p.word(A), p.byte(A + 2))
        if age <= 237 and (0x80DFF0 in p.trace or 0x80E02E in p.trace or 0x80E01E in p.trace):
            events["pages"].append((age, p.byte(A + 1), p.byte(A + 2), p.byte(0x1F27), p.byte(0x1E89)))
        if 0x81D5B8 in p.trace:
            events["exit"].append((age, p.word(P + 5), p.word(B + 5), p.byte(A + 14)))
        if age in (237, 365, 366, 489, 622, 694, 695, 732, 885, 893, 979, 1024):
            events["cameras"][age] = (p.word(P + 5), p.word(0x1E4D), p.word(0x1E58))
        if age in (489, 732, 979):
            events["scans"].append((age, tuple((address, p.byte(address + 10), p.byte(address + 1))
                                   for address in range(A, 0x1228, 64) if p.byte(address))))
        if age >= 237:
            _require(0x889439 in p.trace and p.byte(A + 14) == 0,
                     "Unexpected carrier pass or completed vehicle")
            rows.append(_row(p, age, *inputs))
        if age in save:
            forks[age] = deepcopy(p)
    return rows, events, forks


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class RoadReaders(unittest.TestCase):

    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_highway_admission_through_three_deliveries(self):
        # Run once inside this test so the execution ledger can attribute the
        # recorded instructions and all branches on the saved-state forks.
        self.rows, self.events, self.forks = highway_trace(self.image, save=(200, 365, 488))
        for case in (self._highway_gate_and_bg2_pages, self._camera_equality_and_full_pool_retry_on_event_copy,
                     self._all_duration_words_with_equality_and_nearby_direction,
                     self._observed_flight_drops_and_cleanup,
                     self._carrier_equality_scan_and_vehicle_rollback_are_distinct):
            with self.subTest(case=case.__name__):
                case()

    def _highway_gate_and_bg2_pages(self):
        self.assertEqual(self.events["gates"], {
            199: (7007, 6879, 6912, 6912, 1, 1, 0, 0),
            200: (7008, 6880, 6912, 7424, 2, 257, 0, 0),
            201: (7010, 6882, 7424, 7424, 2, 0, 1, 0),
            202: (7011, 6884, 7424, 7424, 2, 0, 1, 2),
        })
        # These are CPU-side BG2 requests. There is no PPU or display clock here.
        self.assertEqual(self.events["pages"],
                         [(age, 0, phase, 6 if step < 16 else 0, 6 if step < 16 else 2)
                          for start, phase in ((202, 2), (219, 4))
                          for step in range(17) for age in (start + step,)] + [(236, 2, 0, 0, 12)])
        self.assertEqual(self.rows[0][:8], [237, 2, 0, 0, 7040*256, 256*256, 0, 29])
        self.assertEqual(self.rows[365-237][:8], [365, 4, 0, 120, 7040*256, 320*256, 0, 21])
        self.assertEqual([row[0] for row in self.rows if row[8]], list(range(266, 1025, 30)))

    def _camera_equality_and_full_pool_retry_on_event_copy(self):
        p = deepcopy(self.forks[200])
        self.assertEqual((p.word(0x1E5E), p.word(0x1E60)), (6976, 7424))
        for limit, full, cause in ((6879, False, 0x82FB59), (6880, True, 0x82FB5F)):
            for slot in range(A, 0x1228, 64):
                p.put(slot, int(full))
            _select(p, E)
            p.put(0x1E4D, limit, 2)
            p.run(0x82FB2F, stop=STOP)
            self.assertEqual((p.pc, p.word(E), p.m, p.ix), (0x82FB50, 257, 8, 16))
            self.assertIn(cause, p.trace)
        p.put(D, 0)
        _select(p, E)
        p.run(0x82FB2F, stop=STOP)
        self.assertEqual((p.word(E), p.word(D), p.byte(D + 10)), (0, 1, 0x1A))

    def _all_duration_words_with_equality_and_nearby_direction(self):
        for player_x, velocity in ((7103, -352), (7104, -352), (7105, 352)):
            for offset, duration in enumerate((200, 30, 100, 60)):
                p = deepcopy(self.forks[365])
                _select(p, A)
                p.put(P + 5, player_x, 2)
                p.put(A + 5, 7200, 2)
                p.put(0xBA6, 2*offset, 2)
                with Reads(p, 0x86CB06, 0x86CB10) as reads:
                    p.run(0x8893A4, stop=STOP)
                self.assertEqual(reads, [(0x8894E8, 0x86CB06 + 2*offset + i) for i in range(2)])
                self.assertEqual((p.byte(A + 2), p.word(A + 51), p.word(A + 53)),
                                 (6, duration, 120))
                row = _row(p, 1)
                self.assertEqual((row[4], row[6]), (7200*256 + velocity, velocity))

    def _observed_flight_drops_and_cleanup(self):
        self.assertEqual([r[0] for r in self.rows], list(range(237, 1025)))
        self.assertEqual(self.events["turns"], [
            (366, 4, 7252, 100), (467, 4, 7401, 100), (569, 0, 7550, 200),
            (771, 6, 7673, 60), (832, 6, 7674, 60), (893, 0, 7673, 200)])
        self.assertEqual(self.events["emissions"], [
            (489, B, 7206, 272), (732, B, 7536, 271), (979, D, 7743, 271)])
        first = ((A, 26, 2), (B, 17, 12), (C, 18, 12), (D, 27, 2))
        third = ((A, 26, 2), (B, 17, 2), (C, 18, 2), (D, 17, 12),
                 (D + 64, 18, 12), (D + 128, 27, 2))
        self.assertEqual(self.events["scans"], [(489, first), (732, first), (979, third)])
        self.assertEqual(self.events["exit"], [(622, 7628, 7243, 0)])
        self.assertEqual(self.events["clamps"], [
            (885, 0x889738, 7744, 0, 7424, 7743), (893, 0x889738, 7744, 96, 7424, 7743)])
        for age in (694, 695, 732, 885, 893, 979, 1024):
            self.assertEqual(self.events["cameras"][age], (7672, 7424, 7424))
        self.assertEqual([r[4] for r in self.rows if r[0] in (694, 695)],
                         [7486*256 + 224, 7488*256 + 64])

    def test_hard_and_dynamic_edge_controls_keep_the_fraction(self):
        for name, expected in (("lower_inside", (7040, 160, -352)),
                               ("lower_cross", (7040, 160, 0)),
                               ("upper_inside", (7487, 96, 352)),
                               ("upper_cross", (7488, 96, 352)),
                               ("upper_reduced", (7487, 96, 0)),
                               ("upper_actual", (7743, 96, 0))):
            p = controlled_step(self.image, *BOUNDS[name])
            self.assertEqual((p.word(A + 5), p.byte(A + 4), _row(p, 1)[6]), expected, name)

    def _carrier_equality_scan_and_vehicle_rollback_are_distinct(self):
        # The extra headers are capacity controls only. Do not dispatch them.
        for free, others in ((0, 0), (1, 0), (2, 0), (3, 0), (3, 1), (3, 2), (3, 3)):
            p = deepcopy(self.forks[488])
            p.put(0xB9C, 489 & 255)
            _select(p, A)
            for i in range(14-free):
                slot = B + (i + free)*64
                p.put(slot, 1)
                p.put(slot + 10, 17 if i < others else 62)
            p.run(0x8893A4, stop=STOP, limit=2000)
            self.assertEqual((p.byte(A + 2), p.word(A + 53), p.byte(A + 10)), (6, 240, 26))
            self.assertEqual(0x88952A in p.trace, bool(free and others != 2))
            if 0x88952A not in p.trace:
                continue
            self.assertEqual((p.word(B + 10), p.word(B + 12)), (0x8011, A))
            _select(p, B)
            p.run(0x81D541, stop=STOP, limit=6500)
            self.assertNotIn(p.pc, STOP)
            if free < 3 or others >= 2:
                self.assertEqual([p.word(h) for h in (B, C, D)[:free]], [0]*free)
                self.assertIn({1: 0x81D660, 2: 0x81D6B4, 3: 0x81D61C}[free], p.trace)
            else:
                self.assertEqual([(p.word(h), p.byte(h + 10)) for h in (B, C, D)],
                                 [(0xC01, 17), (1, 18), (1, 27)])


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class RoadPortraitReaders(unittest.TestCase):
    """Synthetic late sequence. No natural defeat or dialogue completion is assumed."""

    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_pair_capacity_is_independent_of_effect_capacity(self):
        for effects, prior in ((0, 0), (0, 0x80), (1, 0)):
            for free in (0, 1, 2):
                p = Probe(self.image, d=A, db=0x86)
                for off, val in ((0, 1), (1, 2), (2, 10), (3, 22), (10, 26), (51, 1)):
                    p.put(A + off, val)
                p.put(0x1F2C, prior)
                for s in range(B + free*64, 0x1228, 64):
                    p.put(s, 1)
                for s in range(0x1928 + effects*32, 0x1D08, 32):
                    p.put(s, 1)
                with Reads(p, 0x86CB0E, 0x86CB10) as reads:
                    p.run(0x8896E3, stop=STOP, limit=3200)
                self.assertEqual((p.pc, p.byte(A + 3), p.m, p.ix), (0x8897B9, 24, 8, 8))
                self.assertEqual(reads, [(0x8897AE, 0x86CB0F-i) for i in range(free)])
                self.assertEqual([p.word(s + 10) for s in (B, C)[:free]], [0x23C, 0x3C][:free])
                self.assertEqual(p.byte(0x1F2C), prior | (effects << 7))
                self.assertEqual((p.byte(0x1F3B), p.byte(0x1932)), (42*effects, 42*effects))
                if effects:
                    self.assertEqual([p.byte(0x192C+i) for i in range(5)], [128, 80, 0, 88, 48])
                p.run(0x88970E, stop=STOP)
                self.assertEqual(p.byte(A + 1), 2 if effects or prior else 4)

    def test_second_pair_producer_stops_after_failure(self):
        for free in (0, 1, 2):
            p = Probe(self.image, d=A, db=0x86)
            p.put(A, 1)
            for slot in range(B + free*64, 0x1228, 64):
                p.put(slot, 1)
            with Reads(p, 0x86D800, 0x86D802) as reads:
                p.run(0x83EF00, stop=STOP)
            self.assertEqual((p.pc, p.m, p.ix), (0x83EF1E, 8, 8))
            self.assertEqual(reads, [(0x83EF13, 0x86D801-i) for i in range(free)])
            self.assertEqual([p.word(s + 10) for s in (B, C)[:free]], [0x73C, 0x43C][:free])

    def test_variant_coordinate_words_and_overlapping_mask_byte(self):
        # All ten selector values are supplied at the actor boundary.
        for variant, index in enumerate((111, 112, 113, 113, 113, 113, 113, 112, 113, 112)):
            p = Probe(self.image, d=B, db=0x86)
            p.put(B, 1)
            p.put(B + 10, 60)
            p.put(B + 11, variant)
            p.put(B + 12, 255)
            p.put(B + 4, 77)
            p.put(B + 7, 88)
            p.put(0x1E4D, 7424, 2)
            p.put(0x1E50, 256, 2)
            p.put(0x7F8300 + index, 5)
            x = 0x86D176 + variant*2
            with Reads(p, 0x86D176, 0x86D19E) as reads:
                p.run(0x87ABA3, stop=(0x87ABF5, *STOP))
            self.assertEqual(reads, [(0x87ABC3, x), (0x87ABC3, x + 1),
                                     (0x87ABCF, x + 1), (0x87ABCF, x + 2),
                                     (0x87ABE4, 0x86D194 + variant), (0x87ABEE, 0x86D18A + variant)])
            self.assertEqual((p.pc, p.word(B + 5), p.word(B + 8), p.byte(B + 4), p.byte(B + 7)),
                             (0x87ABF5, 7424 + (192 if variant in (1, 2, 3, 6) else 64),
                              256 + (88 if variant == 1 else 104), 77, 88))
            self.assertEqual((p.byte(B + 16), p.byte(B + 17), p.word(B + 49)),
                             (index, 0x75 if variant in (0, 8) else 0x35, 0xA8E8))


if __name__ == "__main__":
    unittest.main()
