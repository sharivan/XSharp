"""Exercise both native player checks on the moving-platform routes of US X1."""
from collections import defaultdict
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe
from test_x1_crossing_platforms import GROUPS, ITEM_PASS, enter_group, occupied, points


PLAYER, ITEM = 0x0BA8, 0x1628
# Selector, start, stop, primary box, secondary box. Boxes use signed offsets and unsigned extents.
ROUTES = (
    (0x0E, 0x83F11B, 0x83F12D, (0xDAAD, -13, 15, 6), (0xDAB1, -13, 23, 5)),
    (0x0F, 0x83F186, 0x83F198, (0xDAFB, -5, 24, 5), (0xDAFF, 0, 32, 4)),
    (0x13, 0x83F2D3, 0x83F2E5, (0xDB58, 0, 16, 11), (0xDB62, 0, 24, 11)),
    (0x13, 0x83F33E, 0x83F350, (0xDB58, 0, 16, 11), (0xDB62, 0, 24, 11)),
    (0x14, 0x83F3F7, 0x83F409, (0xDB98, -13, 15, 6), (0xDB9C, -13, 23, 5)),
)
LOCAL = (0x849C4E, 0x849C59, 0x849C80, 0x849CCE)
OTHER = (0x849C52, 0x849C5D, 0x849C66, 0x849CBC)
O = 256


class ContactProbe(Probe):
    def __init__(self, image):
        super().__init__(image, d=PLAYER, db=0x86)
        self.reads = defaultdict(list)

    def byte(self, address):
        if self.trace and self.trace[-1] in (*LOCAL, *OTHER) and address >= 0x868000:
            self.reads[self.trace[-1]].append(address)
        return super().byte(address)


def idle_box(p):
    p.d = PLAYER
    p.put(PLAYER + 3, 0)
    p.run(0x8182F6, stop=(0x818302,))
    if (p.pc, p.word(PLAYER + 0x20), p.m, p.ix) != (0x818302, 0xA552, 16, 8):
        raise ValueError("Standing player receiver no longer installed by the idle initializer")


def contact(p, route, x, y, *, previous=0, current=0, saved=False, moved=(0, 0), disabled=False):
    """One actual route tail. X and Y are player coordinates relative to the current platform."""
    selector, start, stop, _, _ = route
    idle_box(p)
    p.d = ITEM
    p.put(ITEM + 10, selector)
    p.put(ITEM + 0x2C, int(saved))
    p.put(0x0BD3, previous)
    p.put(0x0BD4, current)
    p.put(0x0E22, 0x40 if disabled else 0)
    for off, delta, frac, travel in zip((5, 8), (x, y), (0xFF, 0x11), moved):
        p.put(PLAYER + off - 1, frac)
        p.put(PLAYER + off, O + delta, 2)
        p.put(ITEM + off - 1, 0x80)
        p.put(ITEM + off, O, 2)
        p.put(ITEM + (0x22 if off == 5 else 0x24), O - travel, 2)
    p.run(start, stop=(stop,))
    if (p.pc, p.d, p.m, p.ix, p.db, p.s) != (stop, ITEM, 16, 8, 0x86, 0x1FF):
        raise ValueError("Platform contact did not restore the caller context")
    if (p.byte(PLAYER + 4), p.byte(PLAYER + 7)) != (0xFF, 0x11):
        raise ValueError("Unexpected fractional transfer")
    return p.word(PLAYER + 5) - O, p.word(PLAYER + 8) - O, p.byte(0x0BD4), p.byte(ITEM + 0x2C)


def expected(route, x, y, *, previous=0, current=0, saved=False, moved=(0, 0), disabled=False):
    """Derive the response from the two integer rectangles at this route, with no ROM access."""
    _, _, _, first, second = route
    rider = 0
    if saved and not (previous | current) & 4:
        x += moved[0]
        y += moved[1]
    # The standing player is symmetric about (0, -1) with half extents 6 and 14.
    _, offset, width, height = first
    vertical = y - 1 - offset
    sx, sy = width + 6 - abs(x), height + 14 - abs(vertical)
    if not disabled and min(sx, sy) >= 0:
        if sx >= sy:
            if vertical <= 0:
                y -= min(8, sy)
                current |= 4
                rider = 1
            elif not (previous | current) & 4:
                current |= 8
        else:
            x += min(8, sx) * (1 if x > 0 else -1)
            current |= 2 if x > 0 else 1
    _, offset, width, height = second
    if not current & 128 and abs(x) <= width + 6 and abs(y - 1 - offset) <= height + 14:
        current = (current & ~64) | (0xC0 if x > 0 else 0x80)
    return x, y, current, rider


def cases(route):
    """Axis edges, equal-penetration corners and a near-deep overlap in each quadrant."""
    cases = set()
    for _, offset, width, height in route[3:]:
        cx, cy = width + 6, height + 14
        for direction in (-1, 1):
            for gap in (-9, -8, -1, 0, 1):
                cases.add((direction * (cx + gap), offset + 1))
                cases.add((0, offset + 1 + direction * (cy + gap)))
            for other in (-1, 1):
                for shift in (-1, 0, 1):
                    cases.add((direction * (cx - 3), offset + 1 + other * (cy - 3 + shift)))
        cases.add((0, offset + 1))
    return sorted(cases)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the pinned X1 cartridge")
class PlatformContacts(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_signed_edges_choose_the_smaller_penetration_and_ties_use_vertical(self):
        p = ContactProbe(self.image)
        for route in ROUTES:
            for x, y in cases(route):
                with self.subTest(caller=hex(route[1]), x=x, y=y):
                    result = contact(p, route, x, y)
                    self.assertEqual(result, expected(route, x, y))
                    self.assertEqual(p.trace.count(0x849C0E), 2)
                    self.assertEqual(p.word(ITEM + 0x20), route[4][0])

    def test_both_descriptor_origins_and_every_extent_byte_are_read(self):
        for route in ROUTES:
            p = ContactProbe(self.image)
            contact(p, route, 0, route[3][1] + 1)
            for box, pcs in [(route[3], LOCAL), (route[4], LOCAL), ((0xA552, -1, 6, 14), OTHER)]:
                ptr, off, width, height = box
                base = 0x860000 + ptr
                self.assertEqual(tuple(asm.read(self.image, base, 4)), (0, off & 255, width, height))
                for pc, indexes in zip(pcs, [(2,), (3,), (0, 1), (1, 2)]):
                    for i in indexes:
                        self.assertIn(base + i, p.reads[pc])

    def test_old_rider_transfer_and_independent_gates(self):
        p = ContactProbe(self.image)
        for route in ROUTES:
            for previous, current in [(0, 0), (4, 0), (0, 4), (0, 0x80), (4, 0xC0)]:
                for disabled in (False, True):
                    args = dict(previous=previous, current=current, saved=True, moved=(-2, 1), disabled=disabled)
                    for x, y in [(0, route[3][1] - 13 - route[3][3]), (8, route[3][1] + 4), (80, 0)]:
                        with self.subTest(caller=hex(route[1]), x=x, y=y, **args):
                            self.assertEqual(contact(p, route, x, y, **args), expected(route, x, y, **args))
                            self.assertEqual(p.trace.count(0x849C0E), int(not disabled) + int(not current & 128))

    def test_all_four_real_crossings_route_the_first_item_to_the_pair_of_checks(self):
        for selector, start, _, first, second in ROUTES:
            if start == 0x83F33E:
                continue
            with self.subTest(selector=selector):
                p = enter_group(self.image, selector)
                slot = occupied(p, selector)[0]
                p.run(ITEM_PASS, limit=5000)
                x, y = p.word(slot + 5), p.word(slot + 8)
                p.put(0x1E4D, x - 128, 2)
                p.put(0x1E50, y - 112, 2)
                p.put(PLAYER + 5, x, 2)
                p.put(PLAYER + 8, y + first[1] - first[3] - 12, 2)
                idle_box(p)
                p.run(ITEM_PASS, limit=12000)
                self.assertIn(start, p.trace)
                self.assertGreaterEqual(p.trace.count(0x849C0E), 2)
                self.assertEqual(p.word(slot + 0x20), second[0])
                self.assertEqual((p.byte(slot + 0x2C), p.byte(0x0BD4) & 4), (1, 4))
                self.assertEqual(p.word(PLAYER + 8), (p.word(slot + 8) + first[1] - first[3] - 13) & 0xFFFF)

    def test_packaged_route_height_and_width_are_distinct_from_the_two_cpu_checks(self):
        for selector, start, _, first, second in ROUTES:
            if start == 0x83F33E:
                continue
            group = GROUPS[selector]
            rows = points(group)
            self.assertEqual(len(rows), len(group.selectors))
            for row in rows:
                # Defaults for missing values are in PathPlatformPoint.
                deck = row.get("DeckOffset", -5), 24, row.get("DeckHalfHeight", 5)
                self.assertEqual(deck == first[1:], selector == 0x0F)
                self.assertEqual(deck == second[1:], selector == 0x13)
                self.assertEqual(deck[0] - deck[2] - (first[1] - first[3]), int(selector in (0x0E, 0x14)))


if __name__ == "__main__":
    unittest.main()
