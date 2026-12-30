"""US X1 stage crossings, platform indices, allocation prefixes and movement visits."""
from collections import defaultdict
from dataclasses import dataclass
from fractions import Fraction
import json
import os
from pathlib import Path
import sys
import unittest
from zipfile import ZipFile

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_placements import decode_directory, DIRECTORIES, LEVELS
from native_probe import Probe


ITEMS = tuple(range(0x1628, 0x1928, 48))
EVENT = 0x1D08
CROSS = 0x81F91A
ITEM_PASS = 0x80D2F4
ALLOCATE = 0x8282B9


@dataclass(frozen=True)
class Group:
    stage: int
    gate: int
    create: int
    remove: int
    controller: int
    selectors: tuple
    name: str
    visits: int


GROUPS = {
    0x0E: Group(5, 3, 0x81FAB5, 0x81FA8E, 0x83EFFE, (0x89, 0x88, 0x87, 0x86, 5, 4, 3, 2, 1, 0),
                "airport_circuit", 1152),
    0x0F: Group(5, 5, 0x81FAF7, 0x81FB33, 0x83F137, tuple(reversed(range(12))), "airport_lifts", 316),
    0x13: Group(9, 7, 0x81FB5A, 0x81FB98, 0x83F27D, (0x1B, 0x16, 0x12, 0x0F, 9, 6, 0),
                "fortress_platforms", 416),
    0x14: Group(10, 9, 0x81FBBF, 0x81FBFD, 0x83F360, (0x84, 0x82, 0), "fortress_platforms", 256),
}


class TableProbe(Probe):
    def __init__(self, image):
        super().__init__(image, db=0x86, d=EVENT)
        self.reads = defaultdict(list)

    def byte(self, addr):
        if (0x86DAB5 <= addr <= 0x86DBB1 or 0x86E45B <= addr <= 0x86E470) and self.trace:
            self.reads[self.trace[-1]].append(addr)
        return super().byte(addr)


def crossings(image, group):
    events = decode_directory(image, DIRECTORIES["X1"])[group.stage][2]
    return [e for e in events if e.kind == 2 and e.selector == 4 and e.parameter in (group.gate, group.gate + 1)]


def sample_crossing(p, x, trigger=EVENT):
    p.d = trigger
    p.put(0x0BAD, x, 2)
    p.run(CROSS, limit=5000)
    if (p.pc, p.d, p.m, p.ix, p.db, p.s) != (0x81F92F, trigger, 8, 8, 0x86, 0x1FF):
        raise ValueError("Unexpected crossing return contract")


def enter_group(image, selector, *, event=None, capacity=16):
    group = GROUPS[selector]
    event = event or crossings(image, group)[0]
    p = TableProbe(image)
    for d in ITEMS[capacity:]:
        p.put(d, 1)
        p.put(d + 10, 0x19)
    p.put(0x1F7A, group.stage)
    p.put(0x1E4D, event.x - 128, 2)
    p.put(0x1E50, event.y - 112, 2)
    p.put(0x0BB0, event.y, 2)
    p.put(EVENT, 1)
    p.put(EVENT + 5, event.x, 2)
    p.put(EVENT + 8, event.y, 2)
    p.put(EVENT + 10, event.selector)
    p.put(EVENT + 11, event.parameter)
    start, end = (event.x - 1, event.x) if event.parameter == group.gate else (event.x, event.x - 1)
    sample_crossing(p, start)
    if p.byte(EVENT + 1) != 2 or p.byte(EVENT + 2) != (2 if start < event.x else 0):
        raise ValueError("Unexpected initial side memory")
    if group.create in p.trace or group.remove in p.trace:
        raise ValueError("The trigger acted before a crossing")
    sample_crossing(p, end)
    return p


def occupied(p, selector):
    return [d for d in ITEMS if p.byte(d) and p.byte(d + 10) == selector]


def world(p, d):
    """8.8 pixel units. The extra lift can move above the top edge."""
    y = p.word(d + 8)
    if y & 0x8000:
        y -= 65536
    return (p.word(d + 5) * 256 + p.byte(d + 4), y * 256 + p.byte(d + 7))


def points(group):
    with ZipFile(LEVELS / "X1" / f"{group.stage:02d}.xlevel") as archive:
        entities = json.loads(archive.read("entities/entities.json"))
    return [e["Properties"] for e in entities
            if e["ClassName"] == "point_path_platform" and e["Properties"]["targetname"] == group.name]


def expected_route(point):
    """Independent interpretation of the packaged route fields at subpixel precision."""
    x, y = [point["origin"][axis] * 256 for axis in "xy"]
    yield x, y
    steps = [s.split(",") for s in point["Route"].split(";")]
    index = point["StartSegment"]
    initial = point.get("InitialFrames", 0)
    while True:
        sx, sy, end = steps[index]
        vx, vy = Fraction(sx) * 256, Fraction(sy) * 256
        if vx.denominator != 1 or vy.denominator != 1:
            raise ValueError("Nonrepresentable native velocity")
        use_position = end.startswith("x")
        limit = int(end[1:]) if use_position else initial or int(end)
        initial = 0
        while True:
            x += int(vx)
            y += int(vy)
            yield x, y
            if use_position:
                if (x // 256 >= limit if vx > 0 else x // 256 <= limit):
                    break
            else:
                limit -= 1
                if limit == 0:
                    break
        index = (index + 1) % len(steps)


def platform_traces(image, selector):
    """The center and transfers are real. The selected camera and player remain at the trigger."""
    group = GROUPS[selector]
    p = enter_group(image, selector)
    slots = occupied(p, selector)
    result = [[] for _ in slots]
    for _ in range(group.visits + 1):
        p.run(ITEM_PASS, limit=5000)
        if p.trace.count(group.controller) != len(slots) or p.pc != 0x80D315:
            raise ValueError("Item pass omitted a platform")
        for d, rows in zip(slots, result, strict=True):
            rows.append(world(p, d))
    return result


def reentry_trace(image, movement_visits, limit=52):
    """Cross the stage 9 gate, move the platforms, back out and re-enter with the pool intact."""
    selector = 0x13
    event = crossings(image, GROUPS[selector])[0]
    p = enter_group(image, selector, event=event)
    for _ in range(1 + movement_visits):
        p.run(ITEM_PASS, limit=5000)
    first = ITEMS[0]
    fraction = p.byte(first + 4)
    sample_crossing(p, event.x - 1)
    if occupied(p, selector) or p.byte(first + 4) != fraction:
        raise ValueError("Unexpected removal or fraction reset")
    sample_crossing(p, event.x)
    if occupied(p, selector) != list(ITEMS[:7]) or p.byte(first + 4) != fraction:
        raise ValueError("Unexpected second allocation")
    rows = []
    for _ in range(limit + 1):
        p.run(ITEM_PASS, limit=5000)
        rows.append((*world(p, first), p.byte(first + 1), p.byte(first + 0x26)))
    return rows


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the pinned X1 USA image")
class PlatformTriggerTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_first_fortress_decks_use_the_hover_sequence(self):
        p = enter_group(self.image, 0x13)
        slots = occupied(p, 0x13)
        self.assertEqual(len(slots), 7)
        for frame in [0x80, 0x80, 0x81, 0x82, 0x82, 0x83] * 2:
            p.run(ITEM_PASS, limit=5000)
            for d in slots:
                self.assertEqual((0x9C, frame), (p.byte(d + 0x16), p.byte(d + 0x17)))

    def test_every_mirrored_gate_and_equality_boundary(self):
        seen = []
        for selector, group in GROUPS.items():
            for event in crossings(self.image, group):
                with self.subTest(stage=group.stage, event=event.index):
                    seen.append((group.stage, event.index))
                    p = enter_group(self.image, selector, event=event)
                    self.assertIn(group.create, p.trace)
                    self.assertEqual(p.trace.count(ALLOCATE), len(group.selectors))
                    self.assertEqual(tuple(p.byte(d + 11) for d in occupied(p, selector)), group.selectors)
                    left = event.x - 1
                    first, second = (left, event.x) if event.parameter == group.gate else (event.x, left)
                    sample_crossing(p, second)
                    self.assertNotIn(group.create, p.trace)
                    sample_crossing(p, first)
                    self.assertIn(group.remove, p.trace)
                    self.assertEqual(occupied(p, selector), [])
                    self.assertTrue(all(p.word(d) == p.word(d + 2) == 0 for d in ITEMS))
        self.assertEqual(seen, [(5, i) for i in (5, 6, 7, 8, 32, 41, 42, 43, 55, 57)] +
                         [(9, 11), (9, 24), (10, 1), (10, 9)])

    def test_failed_allocation_retains_a_prefix_and_one_survivor_blocks_replenishment(self):
        for selector, group in GROUPS.items():
            for free in range(len(group.selectors) + 1):
                with self.subTest(selector=selector, free=free):
                    p = enter_group(self.image, selector, capacity=free)
                    self.assertEqual(tuple(p.byte(d + 11) for d in occupied(p, selector)), group.selectors[:free])
                    self.assertEqual(p.trace.count(ALLOCATE), min(free + 1, len(group.selectors)))
                    self.assertTrue(all(p.byte(d + 10) == 0x19 for d in ITEMS[free:]))
                    if not free:
                        continue
                    for d in ITEMS[1:]:
                        p.put(d, 0, 2)
                    p.run(group.create, limit=5000)
                    self.assertNotIn(ALLOCATE, p.trace)
                    self.assertEqual(occupied(p, selector), [ITEMS[0]])

    def test_exact_indexed_columns_including_overlap_and_unused_padding(self):
        expected = {
            0x0E: [(0x83F022, 0x86DAB5, 1, 10), (0x83F02E, 0x86DABF, 2, 10),
                   (0x83F033, 0x86DAD3, 2, 10), (0x83F038, 0x86DAE7, 2, 10)],
            0x0F: [(0x83F1DB, 0x86DB03, 2, 12), (0x83F1E0, 0x86DB19, 2, 12),
                   (0x83F1C7, 0x86DB2F, 1, 12), (0x83F1C2, 0x86DB3A, 1, 12)],
            0x13: [(0x81FB8E, 0x86E467, 1, 7), (0x83F2AC, 0x86DB66, 2, 7),
                   (0x83F2B7, 0x86DB74, 2, 7), (0x83F2B2, 0x86DB82, 2, 7)],
            0x14: [(0x81FBF3, 0x86E46E, 1, 3), (0x83F391, 0x86DBA6, 2, 3),
                   (0x83F396, 0x86DBAC, 2, 3)],
        }
        for selector, rows in expected.items():
            p = enter_group(self.image, selector)
            p.run(ITEM_PASS, limit=5000)
            for pc, start, width, count in rows:
                with self.subTest(pc=asm.label(pc)):
                    self.assertEqual(p.reads[pc], [start + width * k + b for k in reversed(range(count))
                                                   for b in range(width)])
            if selector == 0x0F:
                overlap = set(p.reads[0x83F1DB]) & set(p.reads[0x83F1E0])
                self.assertEqual(overlap, {0x86DB19, 0x86DB1A})
                self.assertEqual(world(p, ITEMS[0]), (728 * 256, 2 * 256))
                self.assertEqual((p.word(ITEMS[0] + 0x29), p.byte(ITEMS[0] + 1)), (0, 6))
            if selector == 0x13:
                self.assertEqual([a - 0x86DB90 for a in p.reads[0x83F35A][::2]], [6, 4, 4, 6, 2, 4, 0])
            if selector == 0x14:
                self.assertEqual(p.reads[0x83F38A], [0x86DBA4, 0x86DBA2, 0x86DBA0])

    def test_full_routes_match_the_packaged_points(self):
        count = visits = 0
        for selector, group in GROUPS.items():
            actual = platform_traces(self.image, selector)
            for slot, (point, rows) in enumerate(zip(points(group), actual, strict=True)):
                with self.subTest(selector=selector, slot=slot):
                    model = expected_route(point)
                    self.assertEqual(rows, [next(model) for _ in range(group.visits + 1)])
                    count += 1
                    visits += len(rows) - 1
        self.assertEqual((count, visits), (32, 18992))

    def test_reentering_after_seven_ticks_preserves_fraction_and_reaches_the_pause_earlier(self):
        for first, fraction, age, overshoot in ((0, 0, 50, 64), (1, 32, 50, 96), (7, 224, 49, 0)):
            rows = reentry_trace(self.image, first, 120)
            self.assertEqual(rows[0][:2], (1560 * 256 + fraction, 2048 * 256))
            self.assertEqual(rows[1][0], rows[0][0] + 288)
            self.assertEqual(next(i for i, r in enumerate(rows) if r[2] == 4), age)
            self.assertEqual(rows[age], (1616 * 256 + overshoot, 2048 * 256, 4, 64))
            self.assertEqual(rows[age + 63][2:], (4, 1))
            self.assertEqual(rows[age + 64][2:], (2, 0))
            self.assertEqual(rows[age + 65][0], rows[age][0] - 288)


if __name__ == "__main__":
    unittest.main()
