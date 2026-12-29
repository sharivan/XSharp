"""B167. Hamma Hamma primary box, second weapon scan and linked mace."""

from functools import cache
from itertools import product
import os
import unittest

from native_probe import Probe
from test_x3_b167_fang import BODY, PLAYER, W, read_cells
from test_x3_b167_scanner import SECOND, duplicate, fixture


@cache
def initialized(charged, right, variant):
    p = fixture(charged)
    for i in range(64):
        p.put(BODY + i, 0)
    p.put(BODY, 1)
    p.put(BODY + 10, 0x2D)
    p.put(BODY + 11, variant)
    p.put(BODY + 5, 1952, 2)
    p.put(BODY + 8, 1168, 2)
    p.put(PLAYER + 5, 2052 if right else 1852, 2)
    p.run(0x07F1AD, limit=5000)
    p.run(0x07F1AD, stop=(0x07F272,), limit=5000)
    if p.pc != 0x07F272 or p.byte(BODY + 14) != 0x81 or p.byte(BODY + 39) != 31:
        raise ValueError("Expected a submitted Hamma Hamma body entering its primary scan")
    return p


def guard(charged=False, right=False, variant=0):
    # A fresh probe at the contact boundary. These calls return before
    # the enclosing bank-07 subroutine needs to unwind.
    base = initialized(charged, right, variant)
    p = Probe(base.image, db=6, d=BODY)
    p._ram.update(base._ram)
    return p


def position(p, slot, dx, dy, column=None):
    p.put(slot + 5, 1952 + dx, 2)
    p.put(slot + 8, 1168 + dy, 2)
    if column is not None:
        # Isolate the column and shape. These substitute records never
        # enter the weapon motion, animation or allocation routines.
        p.put(slot + 10, column)
        p.put(slot + 32, {8: 0xB925, 10: 0xB9BC}[column], 2)


def damage(p):
    p.d = BODY
    return read_cells(p, lambda: p.run(0x07F272, stop=(0x07F2A4, 0x07F2B4), limit=5000))


def attach_mace(p):
    p.put(BODY + 55, 0)
    p.run(0x07F4F2, limit=4000)
    slot = p.word(BODY + 60)
    if slot != 0x1318 or p.word(slot + 62) != BODY:
        raise ValueError("Unexpected first mace or missing owner")
    p.d = slot
    p.run(0x08C761, limit=10000)
    return slot


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class HammaContact(unittest.TestCase):
    def test_body_then_upper_region_on_both_headings(self):
        for charged in (False, True):
            for right in (False, True):
                for variant in (0, 2):
                    with self.subTest(charged=charged, right=right, variant=variant):
                        row = 15 if variant else 2
                        debit = 1 if variant else 6 if charged else 2
                        for dx, dy in ((0, 0), (-4, 0), (4, 0), (0, -20), (0, -24), (0, -28), (0, -40)):
                            p = guard(charged, right, variant)
                            self.assertEqual((p.byte(BODY + 17) & 64, p.byte(BODY + 40)), (64 * right, row))
                            position(p, W, dx, dy)
                            cells = damage(p)
                            primary = dy >= (-16 if charged else -23)
                            upper = not primary and dy != -40
                            expected = [(row, debit)] if primary else [(13, 128)] if upper else []
                            self.assertEqual([(c.row, c.response) for c in cells], expected, (dx, dy))
                            self.assertEqual(p.trace.count(0x04CB74), 2)
                            self.assertEqual((p.word(BODY + 32), p.byte(BODY + 40)), (0xC3B9, row))
                            self.assertEqual(p.byte(BODY + 39), 31 - debit if primary else 31)
                            self.assertEqual((p.byte(BODY + 48), p.byte(W + 48)), (16 * primary, int(dy != -40)))
                            self.assertEqual(p.byte(W + 1), 8 if primary else 4 if upper else 2)

    def test_inclusive_boundaries_and_the_facing_bit(self):
        for charged in (False, True):
            for right in (False, True):
                # These are weapon record coordinates. The ordinary shot
                # faces right with center X+5. The charged tip uses Y-6.
                body_left, body_right, low, high = (-21, 21, -16, 28) if charged else (-31, 21, -23, 23)
                center = (8 if right else -8) - (0 if charged else 5)
                width = 18 if charged else 23
                top = -31 if charged else -38
                checks = [
                    (body_left - 1, 0, None), (body_left, 0, 2),
                    (body_right, 0, 2), (body_right + 1, 0, None),
                    (0, high, 2), (0, high + 1, None), (0, low, 2), (0, low - 1, 13),
                    (0, top - 1, None), (0, top, 13),
                    (center - width - 1, -28, None), (center - width, -28, 13),
                    (center + width, -28, 13), (center + width + 1, -28, None),
                ]
                for dx, dy, row in checks:
                    with self.subTest(charged=charged, right=right, dx=dx, dy=dy):
                        p = guard(charged, right)
                        position(p, W, dx, dy)
                        cells = damage(p)
                        self.assertEqual([c.row for c in cells], [] if row is None else [row])

    def test_two_records_are_reconsidered_from_the_first_slot(self):
        for reverse in (False, True):
            for first, second, hp, response in ((8, 10, 29, 128), (10, 8, 22, 0), (None, 10, 29, None)):
                with self.subTest(reverse=reverse, primary=first, upper=second):
                    p = guard()
                    duplicate(p)
                    a, b = (SECOND, W) if reverse else (W, SECOND)
                    position(p, a, 0, 0, first)
                    position(p, b, 0, -30, second)
                    cells = damage(p)
                    expected = [(a, 2, 31 - hp)]
                    if response is not None:
                        expected.append((b, 13, response))
                    self.assertEqual([(c.weapon, c.row, c.response) for c in cells], expected)
                    self.assertEqual(p.byte(BODY + 39), hp + (128 if response == 0 else 0))
                    self.assertEqual(p.byte(BODY + 48), 16 if first is None else 0)
                    self.assertEqual(p.byte(a + 1), 8)
                    self.assertEqual(p.byte(b + 1), {None: 2, 128: 4, 0: 8}[response])
                    self.assertEqual(p.byte(b + 48), int(response is not None))
                    self.assertEqual(p.trace.count(0x07F294), 1)

    def test_action_four_omits_the_upper_region_and_a_lethal_body_hit_exits(self):
        for action in (0, 2, 4):
            p = guard()
            p.put(BODY + 2, action)
            position(p, W, 0, -28)
            self.assertEqual([c.row for c in damage(p)], [] if action == 4 else [13])
            self.assertEqual(0x07F294 in p.trace, action != 4)
        p = guard()
        p.put(BODY + 39, 2)
        duplicate(p)
        position(p, W, 0, 0)
        position(p, SECOND, 0, -28)
        self.assertEqual([c.row for c in damage(p)], [2])
        self.assertEqual((p.pc, p.byte(W + 1), p.byte(SECOND + 1)), (0x07F2B4, 6, 2))
        self.assertNotIn(0x07F294, p.trace)

    def test_descent_and_landing_tile_switch_the_primary_row(self):
        # Enter directly at the countdown action with one eligible visit
        # left. Supply only the result of the landing cell probe later.
        for terrain in (0x3C, 0):
            p = guard()
            for k, v in ((11, 1), (2, 6), (48, 1), (53, 1)):
                p.put(BODY + k, v)
            p.run(0x07F434, limit=4000)
            self.assertEqual((p.byte(BODY + 2), p.byte(BODY + 40), p.byte(BODY + 48)), (8, 13, 0))
            self.assertIn(0x07F45F, p.trace)
            p.a = terrain
            p.run(0x07F49E, limit=4000)
            self.assertEqual((p.byte(BODY + 2), p.byte(BODY + 40)), (10, 13) if terrain else (0, 2))
            self.assertEqual(0x07F4A8 in p.trace, terrain != 0x3C)

    def test_linked_mace_can_skip_both_scans(self):
        for mode, action in ((2, 4), (4, 0), (4, 4)):
            p = guard()
            slot = attach_mace(p)
            self.assertEqual((p.byte(slot + 10), p.byte(slot + 40), p.word(slot + 32)), (21, 13, 0xD3B1))
            p.put(BODY + 1, mode)
            p.put(BODY + 2, action)
            position(p, W, 1, -26)
            cells = read_cells(p, lambda: p.run(0x08C761, limit=10000))
            self.assertEqual([c.receiver for c in cells], [slot] if mode == 2 else [])
            self.assertEqual(0x08C803 in p.trace, mode == 2)
            self.assertEqual(0x08C807 in p.trace, mode == 2)
            if mode == 4:
                self.assertEqual((p.byte(slot + 1), p.byte(slot + 2)), (2, 8) if not action else (4, 4))

    def test_mace_overlaps_the_body_and_consumes_the_earlier_scan(self):
        for charged, right, active, dy in product((False, True), (False, True), (False, True), (-14, 10)):
            with self.subTest(charged=charged, right=right, active=active, dy=dy):
                p = guard(charged, right)
                slot = attach_mace(p)
                self.assertEqual((p.word(slot + 5), p.word(slot + 8)), (1952 + (-1 if right else 1), 1142))
                if not active:
                    p.put(slot, 0)
                p.put(BODY + 2, 4)
                p.put(BODY + 55, 0)
                position(p, W, 0, dy)
                p.d = 0
                cells = read_cells(p, lambda: p.run(0x00D9B1, stop=(0x00D9D8,), limit=14000))
                self.assertEqual(p.pc, 0x00D9D8)
                points = (0x08C803, 0x07F272, 0x07F294)
                self.assertEqual([pc for pc in p.trace if pc in points],
                                 [0x08C803, 0x07F272] if active else [0x07F272])
                intercepted = active and dy == -14
                debit = 6 if charged else 2
                self.assertEqual([(c.receiver, c.row, c.response) for c in cells],
                                 [(slot, 13, 128)] if intercepted else [(BODY, 2, debit)])
                self.assertEqual((p.byte(BODY + 39), p.byte(W + 1)),
                                 (31, 4) if intercepted else (159 - debit, 8))


if __name__ == "__main__":
    unittest.main()
