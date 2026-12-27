"""X2 USA Slidame attachment, side pairing and field launch under bounded pool pressure."""

from copy import deepcopy
import os
from struct import unpack
from pathlib import Path
import sys
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import Probe, C, Z
from test_x2_bank02_actors import place, point, foreground, placements

BODY, LEFT, RIGHT = 0x0D18, 0x0D58, 0x0D98
SMALL = tuple(range(0x1818, 0x1D18, 0x20))
FIELDS = tuple(range(0x1518, 0x1818, 0x30))
SIDES = LEFT, RIGHT


def markers(image):
    events = placements.decode_directory(image, placements.DIRECTORIES["X2"])
    return {e.parameter: (stage, e) for stage in (0, 9) for e in events[stage][2]
            if e.kind == 3 and e.selector == 4}


def setup(image, stage, marker, dx=-64, dy=-32):
    p = foreground(image, stage)
    p.run(0xCE41, limit=1400)
    p.put(0x7F5E, 0)
    place(p, BODY, marker)
    for address, value in ((0x09DD, marker.x + dx), (0x09E0, marker.y + dy),
                           (0x1E5D, marker.x - 128), (0x1E60, marker.y - 128)):
        p.put(address, value, 2)
    return p


def actors(p, t):
    for a in (0xE9, 0xEA, 0x9D3, 0xA4, 0xA5, 0xA6, 0xA7, 0x1F38):
        p.put(a, 0)
    p.put(0x09CC, t & 255)
    p.run(0x00CED7, stop={0x00CEF1}, limit=20000)


def step(p, t, unavailable=()):
    # A temporary reservation constrains only the small allocator in the actor scan.
    # No synthetic ID is dispatched in the subsequent small scan.
    for s in unavailable:
        if p.word(s):
            raise ValueError("Slot already occupied")
        p.put(s, 1)
    actors(p, t)
    for s in unavailable:
        p.put(s, 0)
    p.run(0x00CF2F, stop={0x00CF3C}, limit=20000)


def field_list(image, index):
    table = 0x06BF3D
    offset = int.from_bytes(read(image, table + 2 * index, 2), "little")
    start = table + offset
    count = read(image, start, 1)[0]
    return offset, [unpack("<BBhh", read(image, start + 1 + 6 * i, 6)) for i in range(count)]


def release_reads(p, tick):
    """Record effective ROM byte addresses at the original LDY and five LDA instructions."""
    results = []
    read_byte = p.byte

    def observe(address):
        if 0x06BF3D <= address < 0x06C069:
            pc = p.trace[-1]
            index = p.x if pc == 0x01B3B4 else p.y
            results.append((p.d, pc, p.ix, index, address))
        return read_byte(address)

    with patch.object(p, "byte", observe):
        step(p, tick)
    return results


def snapshot(p, tick):
    def side(s):
        return [p.byte(s + 1), *point(p, s), p.byte(s + 3), p.byte(s + 2), p.byte(s + 0x37)]

    return [tick, *point(p, BODY), sum(bool(p.word(s)) for s in SMALL[2:]),
            *side(LEFT), *side(RIGHT), sum(bool(p.word(s)) for s in FIELDS)]


FREE = (0, 1, 16, 17, 18, 38)


def pressure_visits(image):
    """Single Intro prefix through the ID 05 constructor. Visit 0 is proximity acceptance."""
    p = setup(image, *markers(image)[0])
    for tick in range(106):
        step(p, tick)
    cases = {}
    for free in FREE:
        q = deepcopy(p)
        rows = cases[free] = [snapshot(q, 105)]
        for tick in range(106, 181):
            step(q, tick, SMALL[2 + free:])
            rows.append(snapshot(q, tick))
            if rows[-1][4] == rows[-1][10] == 6:
                break
        else:
            raise AssertionError("No return launch")
    return cases


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SlidameAdmission(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.events = markers(cls.image)

    def test_singleton_and_initial_pair_rollback(self):
        p = setup(self.image, *self.events[0])
        for available in (0, 1, 2):
            with self.subTest(available=available):
                q = deepcopy(p)
                for s in SMALL[available:]:
                    q.put(s, 1)
                q.run(0x00D1C1, limit=4000)
                self.assertEqual(q.trace.count(0x00DA97), 1 if not available else 2)
                self.assertEqual(0x01AEEA in q.trace, available == 1)
                self.assertEqual(q.word(BODY), 0x401 if available == 2 else 0)
                self.assertEqual(q.word(0x1F5D), 0x100 if available == 2 else 1)
                if available == 2:
                    self.assertEqual([(q.word(s), q.word(s + 10), q.word(s + 30)) for s in SMALL[:2]],
                                     [(1, 3, BODY), (1, 5, BODY)])
                else:
                    self.assertEqual([q.word(s) for s in SMALL], [0] * available + [1] * (40 - available))
                if available == 1:
                    self.assertEqual([v for a, v in q.writes if a & 0xFFFF == SMALL[0]], [1, 0])
        p.put(0x1F5E, 0x34)
        p.run(0x00D1C1, limit=4000)
        self.assertEqual((p.word(BODY), p.word(0x1F5D)), (0, 0x3400))
        self.assertNotIn(0x00DA97, p.trace)

    def test_proximity_and_absolute_anchor(self):
        stage, event = self.events[0]
        p = setup(self.image, stage, event)
        for sign in (-1, 1):
            for dx, dy in ((95, 63), (96, 0), (0, 64)):
                with self.subTest(sign=sign, dx=dx, dy=dy):
                    q = deepcopy(p)
                    q.put(0x09DD, event.x + sign * dx, 2)
                    q.put(0x09E0, event.y + sign * dy, 2)
                    step(q, 0)
                    self.assertEqual(q.byte(BODY + 1), 4 if dx == 95 else 2)

        # Shift only the actor and player X before initialization. The table anchor stays fixed.
        p.put(BODY + 5, event.x + 24, 2)
        p.put(0x09DD, event.x + 24, 2)
        step(p, 0)
        self.assertEqual((p.word(BODY + 0x33), p.word(BODY + 0x35)), (6528, 410))
        for t in range(1, 108):
            step(p, t)
            if t == 90:
                self.assertEqual((point(p, BODY), p.byte(BODY + 0x38)), ((6545, 453), 15))
            self.assertEqual(p.byte(BODY + 1), 6 if t == 107 else 4)
        self.assertEqual(point(p, BODY), (6528, 410))
        for x in (-4, -3, 0, 3, 4):
            for y in (-4, -3, 0, 3, 4):
                q = Probe(self.image, db=6, d=BODY)
                for address, value in ((5, 6528 + x), (8, 410 + y), (0x33, 6528), (0x35, 410)):
                    q.put(BODY + address, value, 2)
                q.run(0x01B0D5)
                self.assertEqual(bool(q.p & Z), abs(x) < 4 and abs(y) < 4)

    def test_exit_window_uses_anchor_camera_and_player(self):
        for index, extra in enumerate((528, 592, 656, 672, 736)):
            for x_rel in (-129, -128, 383, 384):
                for y_rel in (-extra - 224, -extra - 223, extra, extra + 1):
                    # Interior map coordinates let both sides of each 16-bit bound be tested.
                    p = Probe(self.image, db=6, d=BODY)
                    p.put(BODY + 0x0B, index)
                    p.put(BODY + 0x33, 1024, 2)
                    p.put(BODY + 0x35, 2048, 2)
                    p.put(0x1E5D, 1024 - x_rel, 2)
                    p.put(0x09E0, 2048 + y_rel, 2)
                    p.run(0x01B0F8)
                    self.assertEqual(0x01B110 in p.trace, -128 <= x_rel < 384)
                    inside = -128 <= x_rel < 384 and -extra - 224 < y_rel <= extra
                    self.assertEqual(bool(p.p & C), not inside)

    def test_six_admission_budgets(self):
        cases = pressure_visits(self.image)
        self.assertEqual(list(cases), list(FREE))
        for free, last, triggers, delays, held, fields in (
            (0, 146, (0, 0), (21, 21), (1, 1), 0),
            (1, 150, (1, 0), (21, 21), (0, 0), 6),
            (16, 178, (8, 8), (21, 21), (1, 1), 0),
            (17, 179, (9, 8), (5, 21), (0, 0), 6),
            (18, 179, (9, 9), (5, 5), (0, 0), 6),
            (38, 179, (9, 9), (5, 5), (0, 0), 6),
        ):
            with self.subTest(free=free):
                rows = cases[free]
                row = rows[-1]
                self.assertEqual((row[0], row[3], row[16]), (last, min(free, 18), fields))
                self.assertEqual((row[7], row[13]), triggers)
                self.assertEqual((row[8], row[14]), delays)
                self.assertEqual((row[9], row[15]), held)
                self.assertFalse(any(a[-1] for a in rows[:-1]))
                self.assertEqual([a[8] for a in rows[-41:-1]], list(range(40, 0, -1)))
                self.assertEqual([a[14] for a in rows[-41:-1]], list(range(40, 0, -1)))
        self.assertEqual(cases[18], cases[38])
        self.assertEqual([(a[9], a[15]) for a in cases[1][1:7]],
                         [(0, 1), (0, 0), (0, 0), (0, 0), (1, 0), (0, 0)])
        self.assertEqual([(a[0], a[9], a[15]) for a in cases[17] if a[9] | a[15]], [(138, 0, 1)])

    def test_all_five_markers_and_the_ten_field_lists(self):
        self.assertEqual(set(self.events), set(range(5)))
        offset = 20
        for index, (x, y, rise) in enumerate(((6528, 410, 105), (1408, 3338, 154), (896, 2466, 175),
                                              (640, 1442, 175), (1920, 258, 212))):
            with self.subTest(index=index):
                stage, event = self.events[index]
                self.assertEqual((stage, event.x), (9 if index else 0, x))
                p = setup(self.image, stage, event)
                for tick in range(rise + 75):
                    if index == 0 and tick == rise:
                        self.check_missing_side_slots(p, tick)
                    if index == 0 and tick == rise + 74:
                        self.check_missing_field_slots(p)
                    if tick == rise + 74:
                        actual_reads = release_reads(p, tick)
                    else:
                        step(p, tick)
                    self.assertEqual(p.byte(BODY + 1), 4 if tick < rise else 6)
                    if tick == rise:
                        self.assertEqual(point(p, BODY), (x, y))
                        self.assertEqual((p.byte(BODY + 4), p.byte(BODY + 7)), (0, 0))
                        self.assertEqual((p.word(BODY + 0x39), p.word(BODY + 0x3B)), SIDES)
                        self.assertEqual([point(p, s) for s in SIDES], [(x - 16, y + 5), (x + 14, y + 5)])
                        self.assertEqual([p.word(s) for s in SIDES], [1, 1])
                        self.assertEqual([p.word(s + 0x33) for s in SIDES], [BODY, BODY])
                        self.assertEqual([p.word(s + 10) for s in SIDES], [6, 0x206])
                    if tick > rise:
                        phase = 2 if tick < rise + 34 else 4 if tick < rise + 74 else 6
                        self.assertEqual([p.byte(s + 1) for s in SIDES], [phase, phase])
                        self.assertEqual(p.byte(BODY + 0x3E), max(0, tick - rise - 34))
                self.assertEqual([point(p, s) for s in SIDES], [(x - 82, y + 5), (x + 80, y + 5)])
                self.assertEqual([p.byte(s + 3) for s in SIDES], [9, 9])
                self.assertEqual([p.word(s + 0x3D) for s in SIDES],
                                 [x + (16 if index == 2 else 0), x - (32 if index == 4 else 0)])
                self.assertEqual([p.word(s + 0x1E) for s in SMALL[2:20]], list(SIDES) * 9)
                self.assertEqual([p.byte(s + 3) for s in SMALL[2:20]], [i for i in range(1, 10) for _ in SIDES])
                need = (3, 4, 5, 5, 5)[index]
                count = 0
                expected_reads = []
                for right, side in enumerate(SIDES):
                    pointer, items = field_list(self.image, 2 * index + right)
                    self.assertEqual((pointer, len(items)), (offset, need + (index == 4 and right)))
                    entry = 2 * (2 * index + right)
                    expected_reads.extend((side, 0x01B3B4, 16, entry, 0x06BF3D + entry + i) for i in range(2))
                    expected_reads.append((side, 0x01B3B9, 16, offset, 0x06BF3D + offset))
                    offset += 1
                    sx, sy = point(p, side)
                    for kind, attr, dx, dy in items:
                        for pc, size in ((0x01B3D6, 1), (0x01B3DD, 1), (0x01B3EA, 2), (0x01B3F4, 2)):
                            expected_reads.extend((side, pc, 16, offset, 0x06BF3D + offset + i) for i in range(size))
                            offset += size
                        s = FIELDS[count]
                        self.assertEqual(attr, 0 if right else 0x40)
                        self.assertEqual((p.word(s), p.byte(s + 10), p.byte(s + 11)), (1, 3, kind))
                        self.assertEqual((p.byte(s + 0x11), p.byte(s + 0x18)),
                                         (attr | p.byte(0x7F8302), p.byte(0x7F8202)))
                        self.assertEqual(point(p, s), ((sx + dx + (0 if right else 15)) & ~15, sy + dy))
                        self.assertEqual((p.word(s + 0x1A), p.word(s + 0x1C)), (0xFF80 if right else 128, 1))
                        self.assertEqual((p.word(s + 0x1E), p.word(s + 0x29)), (side, BODY))
                        count += 1
                self.assertEqual(actual_reads, expected_reads)
                self.assertFalse(any(p.word(s) for s in FIELDS[count:]))
        self.assertEqual(offset, 20 + 10 + 45 * 6)

    def check_missing_side_slots(self, p, tick):
        # Run the real arrival first. Reserve tail addresses only for the ID 05 update.
        a = deepcopy(p)
        actors(a, tick)
        self.assertEqual(a.word(BODY), 0x601)
        for remaining in (0, 1, 2):
            q = deepcopy(a)
            for s in range(LEFT + remaining * 64, 0x10D8, 64):
                q.put(s, 1)
            q.run(0x00D008, limit=5000)
            self.assertEqual(q.trace.count(0x00DAFE), 2 - remaining)
            self.assertEqual((q.word(BODY + 0x39), q.word(BODY + 0x3B)),
                             (LEFT if remaining else 0x10D8, RIGHT if remaining == 2 else 0x10D8))
            self.assertEqual(q.word(0x10D8), 2 - remaining)
            if remaining < 2:
                self.assertEqual((q.word(0x10E2), point(q, 0x10D8), q.word(0x110B)), (0x206, (6542, 415), BODY))

    def check_missing_field_slots(self, p):
        # Headers are occupied only across the allocating pass. End before any new small dispatch.
        for remaining in (0, 4, 5, 6):
            q = deepcopy(p)
            for s in FIELDS[remaining:]:
                q.put(s, 1)
            q.run(0x00D1C1, limit=6000)
            self.assertEqual(q.trace.count(0x00DA96), 6 - remaining)
            self.assertEqual(q.trace.count(0x01B3C7), 6)
            self.assertEqual(q.word(0x1818), 0x201 + 6 - remaining)
            if remaining < 6:
                self.assertEqual((q.word(0x1822), point(q, 0x1818)), (0x203, (6592, 695)))
                self.assertEqual((q.word(0x1836), q.word(0x1841)), (RIGHT, BODY))
            else:
                self.assertEqual((q.word(0x1822), q.word(0x1836), q.byte(0x1842)), (3, BODY, 5))
