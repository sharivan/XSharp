"""B72. Execute all 14 X1 stage 07 camera lock records, including retirement.

The target is X1 USA 1.0. Start with admitted type-2 records and their
occupied placement flags. No movie, player controller or event loader is
required for these endpoint and lifetime checks.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_camera_locks as locks
import native_placements as placements
from native_probe import Probe
from native_x1_stage_composition import _insert


E = 0x1D08
EDGES = (0x1E5E, 0x1E60, 0x1E68, 0x1E6E)
START = (0x1122, 0x3344, 0x5566, 0x7788)
# Grouped by the physical region ordinal at $86:E5AC. The placements
# themselves arrive in column order. They are not sorted by ordinal.
EVENTS = (6, 1, 4, 27, 29, 24, 26, 65, 70, 71, 44, 40, 37, 42)
WRITES = (
    ((2, 5120),), ((1, 0), (3, 5888)), ((1, 1024), (3, 5120)),
    ((0, 0), (2, 5120)), ((0, 1024), (2, 4352)), ((1, 1024), (3, 5120)),
    ((1, 1280), (3, 4352)), ((2, 0), (0, 1536)), ((0, 1280),),
    ((0, 1536),), ((1, 1536),), ((1, 1280),), ((3, 2560),), ((3, 0),),
)


def catalog(image):
    start, length, events = placements.decode_directory(image, placements.DIRECTORIES["X1"])[7]
    if (start, length, len(events)) != (0x8597B6, 608, 82):
        raise ValueError("Unexpected X1 stage 07 placement list")
    tables, rows, records, _ = locks.decode(image, locks.LAYOUTS["X1"])
    pointers = rows[tables[7]]
    if tables[7] != 0x86E5AC or len(pointers) != len(EVENTS):
        raise ValueError("Unexpected stage 07 lock directory")
    for i, (index, address) in enumerate(zip(EVENTS, pointers, strict=True)):
        event = events[index]
        if (event.index, event.kind, event.selector, event.parameter) != (index, 2, 0, i):
            raise ValueError("Unexpected stage 07 lock marker")
    return tuple((events[i], pointer, records[pointer]) for i, pointer in zip(EVENTS, pointers, strict=True))


class Records(Probe):
    def dispatch(self, x, y, scroll, restricted=False):
        self.put(0x0BAC, x, 3)
        self.put(0x0BAF, y, 3)
        self.put(0x1E4D, scroll[0], 2)
        self.put(0x1E50, scroll[1], 2)
        self.put(0x1E52, 13, 2)
        for address, value in zip(EDGES, START, strict=True):
            self.put(address, value, 2)
        self.commands = []
        self.d = 0
        self.run(0x80D3D2 if restricted else 0x80D3B1, limit=3000)
        if (self.pc, self.d, self.m, self.ix, self.s, self.db) != (
                0x80D3F2 if restricted else 0x80D3D1, 0x1DF8, 8, 8, 0x1FF, 0x86):
            raise ValueError("Unexpected event-pass return")
        return self.commands

    def _write(self, addr, value, bits):
        if self.trace[-1] == 0x81F708:
            if (bits, self.m, self.ix, self.db) != (16, 16, 16, 0x86):
                raise ValueError("Unexpected lock command width or bank")
            self.commands.append((self.d, EDGES.index(addr & 0xFFFF), value))
        super()._write(addr, value, bits)


def region_edges(rect):
    # Last subpixel before each edge and the first on or beyond it.
    right, left, bottom, top = rect[:4]
    for x in (left*256 - 1, left*256, right*256 - 1, right*256):
        yield x, (top + 1)*256, left*256 <= x < right*256
    for y in (top*256 - 1, top*256, bottom*256 - 1, bottom*256):
        yield (left + 1)*256, y, top*256 <= y < bottom*256


def lifetime_edges(rect):
    right, left, bottom, top = rect[:4]
    # Include signed scroll inputs to isolate each retirement
    # boundary, including scratch words that wrap near the origin.
    for x, active in ((right + 64, True), (right + 65, False),
                      (left - 319, True), (left - 320, False)):
        yield (x, top), active, top if active else x
    for y, active in ((bottom + 64, True), (bottom + 65, False),
                      (top - 319, True), (top - 320, False)):
        yield (left, y), active, y


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class KuwangerLocks(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X1")
        cls.records = catalog(cls.image)

    def prepare(self, ordinal, slot=E):
        p = Records(self.image, db=0x86)
        p.put(0x1F7A, 7)
        _insert(p, self.records[ordinal][0], slot)
        return p

    def result(self, p, ordinal, inside, slot=E):
        expected = WRITES[ordinal] if inside else ()
        self.assertEqual(p.commands, [(slot, axis, value) for axis, value in expected])
        self.assertEqual(p.word(0x1E52), 2 if inside else 13)
        edges = list(START)
        for axis, value in expected:
            edges[axis] = value
        self.assertEqual(tuple(map(p.word, EDGES)), tuple(edges))

    def test_all_four_half_open_edges_cache_and_repeat(self):
        for ordinal, (event, pointer, rect) in enumerate(self.records):
            p = self.prepare(ordinal)
            scroll = rect.left, rect.top
            p.dispatch(event.x*256, event.y*256, scroll)
            self.result(p, ordinal, True)
            self.assertEqual(p.word(E + 4), pointer & 65535)
            self.assertEqual((p.word(E), p.byte(E + 11)), (0x201, ordinal))
            self.assertIn(0x81F6CA, p.trace)
            for x, y, inside in region_edges(rect):
                with self.subTest(region=ordinal, x=x, y=y):
                    p.dispatch(x, y, scroll)
                    self.result(p, ordinal, inside)
                    self.assertEqual(p.word(E + 4), pointer & 65535)
                    self.assertNotIn(0x81F6CA, p.trace)
                    self.assertEqual(p.word(E), 0x201)
                    self.assertEqual((p.byte(0xBAC), p.byte(0xBAF)), (x & 255, y & 255))

    def test_last_command_precedes_retirement_and_rearms_only_its_placement(self):
        for ordinal, (event, pointer, rect) in enumerate(self.records):
            for scroll, resident, axis in lifetime_edges(rect):
                with self.subTest(region=ordinal, scroll=scroll):
                    p = self.prepare(ordinal)
                    marker = 0x7EFA02 + 5*event.index
                    p.put(marker + 1, 0xA5)
                    p.dispatch(event.x*256, event.y*256, scroll)
                    self.result(p, ordinal, True)
                    self.assertEqual(p.word(E + 4), pointer & 65535)
                    self.assertEqual(p.word(E + 6), (axis + 320) & 65535)
                    self.assertEqual(p.word(E + 8), (axis - 64) & 65535)
                    self.assertEqual((p.word(E), p.word(marker)), (0x201, 0xA501) if resident else (0, 0xA500))
                    self.assertEqual(0x828387 in p.trace, not resident)
                    if not resident:
                        self.assertLess(p.trace.index(0x81F708), p.trace.index(0x828387))

    def test_ordinary_and_restricted_scans_include_the_last_slot(self):
        # The two active copies model simultaneous admission. No duplicate
        # placement occurs in the real level. The first is gated by status.
        ordinal = 7
        event, _, rect = self.records[ordinal]
        p = self.prepare(ordinal)
        last = E + 15*16
        _insert(p, event, last)
        p.put(last, 0x80)
        position = event.x*256, event.y*256, (rect.left, rect.top)
        p.dispatch(*position, restricted=True)
        self.result(p, ordinal, True, last)
        self.assertEqual((p.word(E), p.word(last)), (1, 0x280))
        p.dispatch(*position)
        self.assertEqual(p.commands, [(slot, axis, value) for slot in (E, last) for axis, value in WRITES[ordinal]])
        self.assertEqual((p.word(E), p.word(last)), (0x201, 0x280))


if __name__ == "__main__":
    unittest.main()
