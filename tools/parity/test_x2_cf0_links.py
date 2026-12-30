"""X2 USA CF-0. Allocation, refresh, rollback and the first coordinated commands.

The placement scan and the two actor walks use the CPU. The player, camera,
available pools, task-$40 delay, presentation drains and visit clocks are
fixtures. No fight inputs, display timing or off-CPU work are inferred.
"""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_object_programs import word
import native_placements as placements
from native_probe import Probe
from test_x2_bank01_pickups import foreground
from test_x2_boss_victory import clear_queues
from test_x2_crab_rematch import run
from test_x2_solar_descent import cross


BASE, VECTOR = 0x06A15D, 0x7FBE00
BODY, SMALL = 0x0D18, 0x1818
ROLES = (0x0D58, 0x0DD8, 0x0E18, 0x0E58, 0x0E98)
COUNTS = (4, 4, 5, 5, 2, 4, 5, 5)


class Reader(Probe):
    def __init__(self, image, group):
        super().__init__(image, db=5, d=BODY, a=0xA500 | group, p=0xC3)
        self.seen = []

    def byte(self, addr):
        if BASE <= addr < BASE + 0x200:
            self.seen.append((self.trace[-1], addr, self.m, self.ix))
        return super().byte(addr)


def point(p, d):
    return p.word(d + 5), p.word(d + 8)


def visit(p, t, after_actors=None):
    clear_queues(p)
    p.put(0x09CC, t & 255)
    p.put(0x09CB, t & 255)
    p.d = 0
    run(p, 0xCEE4, stop={0xCEF1}, limit=50000)
    if after_actors:
        after_actors(p)
    trace = list(p.trace)
    statuses = [v for a, v in p.writes if a & 65535 == 0x1F53]
    p.d = 0
    run(p, 0xD008, limit=50000)
    return trace + p.trace, statuses


def before_assembly(image):
    p = foreground(image, 0)
    p.run(0xDB74, limit=8000)
    p.run(0xDB8B, limit=30000)
    event = placements.decode_directory(image, placements.DIRECTORIES["X2"])[0][2][72]
    if event.address != 0x29D616:
        raise AssertionError(event.address)
    cross(p, event)
    p.keys, p.requests = [], []
    p.put(0x09DD, 7176, 2)
    p.put(0x09E0, 1016, 2)
    p.put(0x09FF, 16)
    p.put(0x1FD1, 16)
    p.put(0x09D6, 0x634B, 2)
    states = []
    for t in range(39):
        if t == 4:
            p.put(0x40, 0)
        if t:
            visit(p, t)
        states.append((p.word(BODY + 10), *point(p, BODY), p.byte(BODY + 1), p.byte(BODY + 0x33), p.byte(0x40)))
    return p, states


def links(p, start, count):
    return [p.word(VECTOR + start + i * 2) for i in range(count)]


def pressure(image, free, index=6, large=True):
    """Role six needs one enemy slot and four small slots. Mark reservations in header byte one."""
    d = BODY + 64
    p = Probe(image, db=6, d=d)
    p.put(BODY, 1)
    p.put(d, 1)
    p.put(d + 10, 0x060E, 2)
    p.put(d + 12, BODY, 2)
    p.put(0x1F65, index)
    if not large:
        for a in range(BODY + 128, 0x10D8, 64):
            p.put(a + 1, 1)
    for i in range(free, 40):
        p.put(SMALL + 32 * i + 1, 1)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Cf0Links(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.start, cls.states = before_assembly(cls.image)

    def test_all_eight_layouts_record_widths_and_refresh(self):
        # The last three are real refresh selectors. Exercise the allocation
        # reader on those records directly as a separate layout control.
        consumed = set()
        cursor = BASE + 18
        for group, count in enumerate(COUNTS):
            p = Reader(self.image, group)
            saved = p.p
            p.put(BODY, 1)
            p.put(BODY + 5, 0xFFFE, 2)
            p.put(BODY + 8, 1, 2)
            p.put(BODY + 0x11, 0xA0)
            p.put(BODY + 0x18, 0x33)
            p.put(0x1F65, 6)
            p.run(0x08C7B1, limit=3000)
            self.assertEqual((p.p, p.db, p.s, p.d), (saved, 6, 0x1FF, BODY))
            self.assertEqual((p.byte(BODY + 16), p.word(0x1F65)), (6, 6 + 2 * count))
            entry = BASE + word(self.image, BASE) + 2 * group
            self.assertEqual((entry, BASE + word(self.image, entry)), (BASE + 2 + group * 2, cursor))
            self.assertEqual(read(self.image, cursor, 1)[0], count)
            expected, refresh = [], []

            def access(out, pc, at, width=2):
                out.extend((pc, at + i, width * 8, 16) for i in range(width))

            for out, pc in ((expected, 0x08C7C6), (refresh, 0x08C876)):
                access(out, pc, BASE)
                access(out, pc + 8, entry)
                access(out, pc + 12, cursor)
            cursor += 1
            slots = links(p, 6, count)
            self.assertEqual(len(set(slots)), count)
            for i, d in enumerate(slots):
                pool, ident, subtype, flag, param = read(self.image, cursor, 5)
                dx, dy = word(self.image, cursor + 5), word(self.image, cursor + 7)
                self.assertEqual(pool, 6 if d < SMALL else 2)
                self.assertEqual((p.word(d), p.byte(d + 10), p.byte(d + 11)), (1, ident, subtype))
                self.assertEqual(point(p, d), ((0xFFFE + dx) & 65535, (1 + dy) & 65535))
                self.assertEqual((p.byte(d + 17), p.byte(d + 18), p.byte(d + 24)), (flag | 0xA0, param, 0x33))
                # The allocator and count both read words but discard their high bytes.
                access(expected, 0x08C7E5, cursor)
                for k, pc in enumerate((0x08C802, 0x08C809, 0x08C810, 0x08C819), 1):
                    access(expected, pc, cursor + k, 1)
                access(expected, 0x08C822, cursor + 5)
                access(expected, 0x08C82D, cursor + 7)
                access(refresh, 0x08C8A1, cursor + 3, 1)
                access(refresh, 0x08C8AD, cursor + 5)
                access(refresh, 0x08C8B8, cursor + 7)
                cursor += 9
                p.put(d, 0, 2)
                p.put(d + 10, 0x1234, 2)
                p.put(d + 18, 0x55)
                p.put(d + 4, i + 1)
                p.put(d + 7, i + 2)
            self.assertEqual(p.seen, expected)
            consumed.update(a for _, a, _, _ in p.seen)
            p.seen.clear()
            p.put(BODY + 5, 25, 2)
            p.put(BODY + 8, 100, 2)
            p.put(BODY + 17, 0x40)
            p.a, p.db = 0xF000 | group, 5
            p.run(0x08C861)
            self.assertEqual(p.seen, refresh)
            self.assertEqual((p.p, p.db, p.s, p.d), (saved, 6, 0x1FF, BODY))
            for i, d in enumerate(slots):
                row = cursor - 9 * (count - i)
                self.assertEqual(point(p, d), ((25 + word(self.image, row + 5)) & 65535,
                                               (100 + word(self.image, row + 7)) & 65535))
                self.assertEqual((p.byte(d + 4), p.byte(d + 7)), (i + 1, i + 2))
                self.assertEqual((p.word(d), p.word(d + 10), p.byte(d + 18)), (0, 0x1234, 0x55))
                self.assertEqual(p.byte(d + 17), read(self.image, row + 3, 1)[0] | 0x40)
        self.assertEqual(cursor, 0x06A2A9)
        self.assertEqual(consumed, set(range(BASE, cursor)))

    def test_event_assembly_and_first_acknowledgements(self):
        p = deepcopy(self.start)
        self.assertEqual(self.states[0], (14, 7296, 864, 0, 0, 0))
        self.assertEqual(self.states[1:4], [(14, 7296, 864, 2, 0, 1)] * 3)
        self.assertEqual(self.states[4:37], [(14, 7296, 688, 4, n, 0) for n in range(33, 0, -1)])
        self.assertEqual([r[3] for r in self.states[-2:]], [6, 8])
        scheduled = (0x0793EA, 0x07A219, 0x079F52, 0x079E0C, 0x079CC0, 0x079B98, 0x079A73,
                     0x01B8EF, 0x01E560, 0x02E309)
        marks = {}
        for t in range(39, 413):
            tr, status = visit(p, t)
            if t == 39:
                self.assertEqual([a for a in tr if a in scheduled],
                                 [*scheduled[:7], *([0x01B8EF] * 4), 0x01E560, 0x01E560, 0x02E309,
                                  *([0x01E560] * 14)])
                self.assertEqual([p.byte(d + 16) for d in ROLES], [0, 4, 14, 24, 32])
                self.assertEqual([p.word(d + 12) for d in ROLES], [BODY] * 5)
                self.assertEqual([p.word(d + 10) for d in range(0xED8, 0xFD8, 64)], [15, 15, 0x820F, 0x020F])
                self.assertEqual(links(p, 0, 20), [
                    0x1818, 0x1838, 0x0ED8, 0x1878, 0x1898, 0x18B8, 0x18D8,
                    0x0F18, 0x18F8, 0x1918, 0x1938, 0x1958,
                    0x0F58, 0x1978, 0x1998, 0x19B8, 0x0F98, 0x19D8, 0x19F8, 0x1A18])
            self.assertEqual(p.word(0x1F65), 40)
            if t in (121, 176, 177, 180, 280, 281, 347, 348, 411, 412):
                marks[t] = (p.word(BODY + 2), p.byte(0x1F53), p.byte(0x1F5B), p.byte(0x1F5C))
            if t == 121:
                self.assertEqual((p.word(BODY + 8), p.word(0x1F56)), (1200, 0x0202))
                self.assertEqual(tr.count(0x08C861), 2)
            if t == 176:
                self.assertEqual(status, [8, 12])
                self.assertLess(tr.index(0x079551), tr.index(0x079C04))
            if t == 411:
                self.assertEqual(status, [32, 34, 35, 43, 47])
        self.assertEqual(marks, {
            121: (0x0402, 0, 0, 0), 176: (0x0402, 12, 0x83, 0), 177: (0x0016, 12, 0x83, 1),
            180: (0x0016, 12, 0x80, 1), 280: (0x0016, 12, 0x80, 2), 281: (0x0116, 12, 0x80, 2),
            347: (4, 12, 0x80, 2), 348: (0x0104, 0, 0, 2), 411: (0x0104, 47, 0, 2),
            412: (6, 47, 0, 2)})
        self.assertEqual(point(p, BODY), (7174, 1200))

    def test_fewer_slots_make_three_roles_translate_the_same_children(self):
        p = deepcopy(self.start)
        # Six free small slots. Give unused vector words distinct, reserved
        # WRAM destinations so accidental propagation into scratch is excluded.
        for i in range(6, 40):
            p.put(SMALL + 32 * i + 1, 1)
        for i in range(32):
            p.put(VECTOR + 2 * i, SMALL + 32 * (39 - i), 2)
        tr, _ = visit(p, 39)
        self.assertEqual(tr.count(0x08C857), 3)
        self.assertEqual((p.word(0x1F65), [p.byte(d + 16) for d in ROLES]), (12, [0, 4, 4, 4, 12]))
        shared = links(p, 4, 5)
        self.assertEqual(shared, [0x0ED8, 0x1878, 0x1898, 0x18B8, 0x0F18])
        self.assertEqual((p.word(0x0ED8 + 10), p.word(0x0F18)), (0x820F, 0))
        initial = [p.word(d + 8) for d in shared]
        for t in range(40, 46):
            tr, _ = visit(p, t)
            delta = max(t - 42, 0)
            self.assertEqual(p.word(BODY + 8), 688 + delta)
            self.assertEqual(tr.count(0x08C8F6), 5)
            self.assertNotIn(0x08C7B1, tr)
            self.assertEqual([p.word(d + 8) for d in shared], [y + 3 * delta for y in initial])
            self.assertEqual(p.word(0x0F18), 0)

    def test_reserving_five_actor_slots_until_assembly_loses_the_final_group(self):
        pressed = deepcopy(self.start)
        for i in range(1, 6):
            pressed.put(BODY + 64 * i + 1, 1)
        # Point unused entries at valid, reserved small records. These are
        # sentinels for writes, not an assumption about uninitialized WRAM.
        unused = [SMALL + 32 * (39 - j) for j in range(4)]
        for j, d in enumerate(unused):
            pressed.put(VECTOR + 32 + 2 * j, d, 2)
            pressed.put(d + 1, 1)
        for release in (39, 45):
            p = deepcopy(pressed)
            whole = release == 39

            def before_small_walk(q):
                last = links(q, 32, 4)[-1]
                self.assertEqual((q.word(last + 8), q.word(last + 28)), (1350, 0xFCC0))
                self.assertLess(q.trace.index(0x079B03), q.trace.index(0x079B09))
                self.assertLess(q.trace.index(0x079B09), q.trace.index(0x079AAA))

            for t in range(39, 122):
                if t == release:
                    p.put(BODY + 64 + 1, 0)
                tr, _ = visit(p, t, before_small_walk if t == 121 else None)
                self.assertEqual(p.byte(BODY + 1), 10)
                self.assertEqual(p.word(0x1F65), 40 if whole else 32)
                self.assertEqual(sum(bool(p.byte(SMALL + j * 32)) for j in range(40)), 17 if whole else 14)
                self.assertEqual(sum(bool(p.byte(BODY + j * 64)) for j in range(1, 15)), 10 if whole else 9)
                if t == 39:
                    self.assertEqual((tr.count(0x0793F8), tr.count(0x08C7B1)), (6, 5))
                    self.assertEqual(tr.count(0x08C857), int(not whole))
                    self.assertEqual(p.word(BODY + 14 * 64 + 10), 0x020F if whole else 0x820F)
                    self.assertEqual(links(p, 32, 4), [0x1098, 0x19D8, 0x19F8, 0x1A18] if whole else unused)
                    continue
                self.assertNotIn(0x08C7B1, tr)
                self.assertNotIn(0x0793F8, tr)
                self.assertEqual([p.word(d) for d in unused], [0x0100] * 4)
                if t in (44, 45, 120):
                    self.assertEqual([p.word(d + 8) for d in unused],
                                     [0 if whole else {44: 2, 45: 3, 120: 510}[t]] * 4)
            self.assertEqual((p.word(BODY + 8), p.word(0x1F56), tr.count(0x08C861)), (1200, 0x0202, 2))
            self.assertEqual([p.word(d + 8) for d in links(p, 32, 4)], [1439, 1398, 1374, 1353 if whole else 1350])
            self.assertEqual([p.word(d + 8) for d in unused], [0] * 4 if whole else [1439, 1398, 1374, 1350])

    def test_owner_keeps_partial_role_sets_after_every_early_stop(self):
        for available in range(7):
            p = deepcopy(self.start)
            for i in range(1 + available, 15):
                p.put(BODY + 64 * i + 1, 1)
            tr, _ = visit(p, 39)
            self.assertEqual(tr.count(0x0793F8), min(available + 1, 6))
            self.assertEqual(tr.count(0x0793FE), available)
            self.assertEqual(p.word(BODY + 1), 0x020A)
            self.assertEqual(p.byte(BODY + 14), 1)
            self.assertEqual([p.word(BODY + 64 * i + 10) for i in range(1, 7)],
                             [0x0C0E, 0x0A0E, 0x080E, 0x060E, 0x040E, 0x020E][:available] + [0] * (6 - available))
            self.assertEqual(p.word(0x1F65), 4 if available else 0)
            self.assertEqual(tr.count(0x08C857), max(available - 2, 0))

    def test_every_failure_position_restores_only_the_header_words_and_cursor(self):
        for failure in range(6):
            # Five successful reservations fill the vector exactly at $40.
            for by_vector in (False, True):
                index = 64 - 2 * failure if by_vector else 6
                free = 4 if by_vector else max(0, failure - 1)
                p = pressure(self.image, free, index=index, large=by_vector or failure != 0)
                p.put(VECTOR + index - 2, 0x1234, 2)
                p.run(0xD211, limit=5000)
                success = failure == 5
                self.assertEqual(p.trace.count(0x08C8E8), 0 if success else failure)
                self.assertEqual(0x08C857 in p.trace, not success)
                self.assertEqual(0x08C7F8 in p.trace and p.trace.count(0x08C7F8) > failure,
                                 by_vector and not success)
                self.assertEqual(p.word(VECTOR + index - 2), 0x1234)
                self.assertEqual(p.word(0x1F65), index + 10 if success else index)
                self.assertEqual((p.byte(p.d + 1), p.byte(p.d + 16)), (2, index))
                expected = [BODY + 128, SMALL, SMALL + 32, SMALL + 64, SMALL + 96][:failure]
                self.assertEqual(links(p, index, failure), expected)
                for d in expected:
                    self.assertEqual(p.word(d), int(success))
                    self.assertEqual(p.byte(d + 10), 15 if d < SMALL else 1)


if __name__ == "__main__":
    unittest.main()
