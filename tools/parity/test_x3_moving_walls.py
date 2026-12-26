"""X3 stage 0A, the alternating wall chain and $04:DD5A player corrections.

Use real loader-verified terrain, direct actor admission and mapped neutral
input. The chain tests isolate actor dispatch with no player descriptor.
The pressure case also runs the normal player and terrain passes. No camera
travel, ambient actors, rendering or NMI scheduling is simulated.
"""
from copy import deepcopy
from itertools import product
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_placements as placements
from native_probe import Probe, C, N, V
from test_x3_bank01_pickups import foreground
from test_x3_player_actions import D, available, player


B = 0x0D18
SLOTS = range(B, 0x10D8, 64)


def prepare_wall(image, base, *, x=2384, y=1775, hero=False, fraction=0):
    records = placements.decode_directory(image, placements.DIRECTORIES["X3"])[10][2]
    marker, = [r for r in records if r.kind == 3 and r.selector == 0x38]
    if (marker.index, marker.parameter, marker.x, marker.y) != (32, 0, 2360, 1727):
        raise ValueError("Unexpected stage 10 wall marker")
    if hero:
        p = player(image, x=x, y=y, stage=10, base=base)
        p.put(D + 43, 4)
        p.put(D + 0x67, 1)
        p.put(0x1F18, 10)
    else:
        p = deepcopy(base)
        p.put(D + 5, x, 2)
        p.put(D + 8, y, 2)
    for a in (0x1E5D, 0x1E66, 0x1E68, 0x1E6E, 0x1E70):
        p.put(a, 2304, 2)
    for a in (0x1E60, 0x1E6A, 0x1E6C, 0x1E78, 0x1E7E):
        p.put(a, 1584, 2)
    for a, value in ((B, 1), (B + 5, marker.x), (B + 8, marker.y), (B + 10, marker.selector)):
        p.put(a, value, 2)
    p.put(B + 4, fraction)
    if hero:
        p.d = D
        p.run(0x04823F)
        p.d = 0
    return p


def advance(p, tick, *, hero=False):
    available(p)
    p.put(0x09CB, tick & 255)
    if hero:
        p.put(D + 54, 0, 2)
        p.put(D + 58, 0, 2)
        p.run(0x00D957, limit=30000)
        if (p.word(0x1E5D), p.word(0x1E60)) != (2304, 1584):
            raise ValueError("Unexpected motion of the trial camera")
    else:
        p.put(0x0A04, 0)
        p.put(0x09CC, tick & 255)
        p.d = 0
        p.run(0x00D9CB, stop=(0x00D9D8,), limit=30000)


def pressure(p):
    """Use a standing player at (2384,1775). Yield the full first 232 scheduler visits."""
    for t in range(232):
        advance(p, t, hero=True)
        yield dict(tick=t, x=p.word(D + 5), y=p.word(D + 8), hero=p.word(D + 2),
                   terrain=p.byte(D + 43), moving=p.byte(D + 44), sample=p.byte(D + 94),
                   hp=p.byte(0x09FF), pending=p.byte(0x0A7B), wall=p.word(B + 5),
                   presses=p.trace.count(0x05BD27), corrections=p.trace.count(0x04DE1B))


def writes(p, address):
    return [v for addr, v in p.writes if addr & 65535 == address]


def contact(p, dx, dy, right, *, x2=False, mask=0, hp=16):
    """Deltas are wall center minus player center. Keep both fractions nonzero."""
    p.put(B + 5, 1000 + dx + (54 if right else -54), 2)
    p.put(B + 8, 1110 + dy, 2)
    p.put(B + 17, right << 6)
    p.put(B + 44, 0x4000, 2)
    p.put(D + 5, 1000, 2)
    p.put(D + 8, 1111, 2)
    p.put(D + 4, 211)
    p.put(D + 7, 139)
    p.put(D + 39, hp)
    p.put(D + 44, mask, 2)
    if x2:
        # Copy only the four descriptor scalars to two test WRAM records.
        # This asks about the shared helper under equal geometry.
        for start, fields in ((0x1DA0, (54, 0, 64, 68)), (0x1DB0, (0, -1, 6, 14))):
            for i, value in enumerate(fields):
                p.put(start + i, value)
    p.put(B + 32, 0x1DA0 if x2 else 0xC5DE, 2)
    p.put(D + 32, 0x1DB0 if x2 else 0xB404, 2)
    p.run(0x01D822 if x2 else 0x04DD5A)
    return p.word(D + 5) - 1000, p.word(D + 8) - 1111, p.word(D + 44), p.word(B + 44)


def standard_geometry(dx, dy, right):
    """Closed extents and the floor-distance guard for $C5DE against $B404."""
    X, Y = 71 - abs(dx), 83 - abs(dy)
    if X <= 0 or Y <= 0:
        return 0, 0, 0, 0x4000
    floor = X >= 8 and dy >= 0
    vertical = 4 if floor else 8 if X >= 8 else 0
    ty = -min(Y - 1, 4) if floor else Y if vertical and Y <= 5 else 0
    # Bottom of the player's box is y+13 and the wall top is wallY-68.
    lateral = abs(82 - dy + ty) >= 5
    tx = (1 if dx < 0 else -1) * min(X - 1, 4) if lateral else 0
    side = 2 if right else 1 if dx >= 0 else 0x09D8
    return tx, ty, vertical | (side if lateral else 0), 0x4000 | int(floor)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class MovingWall(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.base = foreground(cls.image, 10, 10)

    def test_contact_edges_and_side_word_under_the_two_directions(self):
        p = Probe(self.image, d=B, db=6, p=C | N | V)
        status = p.p
        horizontal = (-71, -70, -69, -66, -65, -64, -63, -1, 0, 1, 63, 64, 65, 66, 69, 70, 71)
        vertical = (-83, -82, -81, -78, -77, -1, 0, 1, 73, 74, 75, 77, 78, 79, 80, 81, 82, 83)
        for dx, dy, right in product(horizontal, vertical, (False, True)):
            result = contact(p, dx, dy, right)
            self.assertEqual(result, standard_geometry(dx, dy, right), (dx, dy, right))
            self.assertEqual((p.d, p.db, p.s, p.p), (B, 6, 0x1FF, status))
            self.assertEqual((p.byte(D + 4), p.byte(D + 7)), (211, 139))
        self.assertEqual(contact(p, -70, 0, False, mask=0x4201), (0, 0, 0x4BD9, 0x4000))
        self.assertIn(0x04DE1B, p.trace)
        self.assertNotIn(0x04DE0C, p.trace)
        self.assertNotIn(0x04DDF4, p.trace)
        for hp in (0, 128):
            self.assertEqual(contact(p, 0, 0, True, hp=hp), (0, 0, 0, 0x4000))
            self.assertNotIn(0x04CC5C, p.trace)

    def test_supplied_offset_carries_into_clearance_and_wraps_integer_x(self):
        # Synthetic +1 actor Y offset makes -offset + 68 set carry.
        # $04:DDDE adds that carry, producing 81 rather than 80.
        for distance, new_x, side in ((76, 0, 2), (77, 65535, 0)):
            p = Probe(self.image, db=6, d=B)
            for i, value in enumerate((54, 1, 64, 68)):
                p.put(0x1DA0 + i, value)
            for a, value in ((B + 32, 0x1DA0), (B + 5, 65535 - 69 + 54), (B + 8, 1111 + distance),
                             (D + 32, 0xB404), (D + 5, 65535), (D + 8, 1111)):
                p.put(a, value, 2)
            p.put(B + 17, 64)
            p.put(D + 39, 16)
            p.put(D + 4, 173)
            p.run(0x04DD5A)
            self.assertEqual((p.word(4), p.byte(10), p.byte(12)), (2, distance, 13))
            self.assertEqual((p.word(D + 5), p.byte(D + 4), p.word(D + 44)), (new_x, 173, side))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
    def test_x2_uses_the_same_word_mask_for_supplied_geometry(self):
        x2 = asm.load_game("X2")
        a = asm.read(x2, 0x01D822, 200)
        b = asm.read(self.image, 0x04DD5A, 200)
        self.assertEqual([i for i in range(200) if a[i] != b[i]], [16, 17, 18])
        self.assertEqual(int.from_bytes(a[16:19], "little"), 0x08D865)
        self.assertEqual(int.from_bytes(b[16:19], "little"), 0x04CC5C)
        for image, other in ((x2, True), (self.image, False)):
            p = Probe(image, d=B, db=6)
            for dx, dy, right in product((-70, -63, 0, 63), (-80, 0, 73, 74, 82), (False, True)):
                self.assertEqual(contact(p, dx, dy, right, x2=other), standard_geometry(dx, dy, right))


    def test_all_five_generations_and_the_completion_height_cutoff(self):
        for y, fraction, end, patches, removals in (
                (1710, 0, 259, 48, (260, 320, 382, 442, 504)),
                (1711, 0, 259, 28, (260,) * 5),
                (1711, 128, 258, 27, (259,) * 5)):
            p = prepare_wall(self.image, self.base, y=y, fraction=fraction)
            starts, releases, updates = [], [], []
            for t in range(removals[-1] + 1):
                advance(p, t)
                if 0x05BBFE in p.trace:
                    slot = SLOTS[len(starts)]
                    i = len(starts)
                    starts.append(t)
                    self.assertEqual((p.byte(slot + 10), p.byte(slot + 11), p.byte(slot + 53)),
                                     (56, i & 1, i))
                    self.assertEqual((p.word(slot + 5), p.word(slot + 8)),
                                     (2504 if i & 1 else 2360, 1727 - 128 * i))
                    if i:
                        self.assertLess(p.trace.index(0x05BD67), p.trace.index(0x05BBFE))
                if 0x02C411 in p.trace:
                    self.assertEqual(p.trace.count(0x02C411), 1)
                    updates.append(t)
                if t == end:
                    self.assertIn(0x05BCFF, p.trace)
                    self.assertEqual(p.trace.count(0x05BDB9), 4 if y == 1711 else 0)
                    self.assertEqual(p.trace.count(0x05BD06), 1)
                self.assertEqual(p.byte(0x1F53) & 1, int(t >= end))
                releases.extend([t] * p.trace.count(0x05BC56))
            self.assertEqual(starts, [0, 61, 122, 183, 244])
            self.assertEqual(tuple(releases), removals)
            self.assertEqual(len(updates), patches)
            self.assertEqual(updates[:2], [2, 33] if fraction else [2, 3])
            self.assertTrue(all(p.word(a) == 0 for a in SLOTS))

    def test_full_word_slots_consume_the_single_child_attempt(self):
        p = prepare_wall(self.image, self.base, y=1710)
        for t in range(61):
            advance(p, t)
        for slot in SLOTS[1:]:
            # The byte walker skips these records. The word allocator sees them.
            p.put(slot, 0x0100, 2)
        advance(p, 61)
        self.assertEqual(p.trace.count(0x02D8AC), len(SLOTS))
        self.assertIn(0x02D8BE, p.trace)
        self.assertNotIn(0x05BD67, p.trace)
        self.assertEqual((p.byte(B + 58), p.byte(B + 52)), (1, 0))
        p.put(SLOTS[1], 0, 2)
        for t in range(62, 261):
            advance(p, t)
            self.assertNotIn(0x05BD5F, p.trace)
            self.assertEqual(p.word(SLOTS[1]), 0)
        self.assertEqual((p.word(B), p.byte(0x1F53) & 1), (0, 1))

    def test_first_successor_can_publish_both_bytes_of_the_side_mask(self):
        # This deliberately supplies a point across the solid column at
        # X=2496..2559. No route around that column is presumed.
        p = prepare_wall(self.image, self.base, x=2592, y=1599)
        p.put(D + 39, 16)
        p.put(D + 32, 0xB404, 2)
        for t in range(64):
            advance(p, t)
        self.assertEqual(p.trace.count(0x04DE1B), 1)
        self.assertEqual((p.word(D + 5), p.word(D + 8), p.word(D + 44)), (2595, 1595, 0x09DC))
        self.assertIn(9, writes(p, 0x0A05))
        self.assertEqual((p.word(SLOTS[1] + 5), p.word(SLOTS[1] + 8)), (2503, 1599))

    def test_stationary_player_meets_the_opposing_wall_before_crush(self):
        p = prepare_wall(self.image, self.base, hero=True)
        rows = []
        for row in pressure(p):
            rows.append(row)
            if row["tick"] == 229:
                snapshot = deepcopy(p)
            if row["tick"] == 230:
                self.assertLess(p.trace.index(0x048012), p.trace.index(0x04DE1B))
                self.assertLess(p.trace.index(0x04DE1B), p.trace.index(0x05BD27))
                self.assertLess(p.trace.index(0x05BD27), p.trace.index(0x04B58A))
                self.assertEqual(writes(p, 0x09FE), [127] * 4)
                self.assertEqual(writes(p, 0x0A7B), [0x8C] * 4)
                self.assertEqual(writes(p, 0x09FF), [145, 0, 128] + [129, 0, 128] * 3)
                self.assertIn(2490 & 255, writes(p, 0x09DD))
                self.assertEqual(writes(p, 0x09DD)[-1], 2489 & 255)
        self.assertEqual(next(r["tick"] for r in rows if r["moving"]), 17)
        self.assertEqual(next(r["tick"] for r in rows if r["terrain"] & 1), 229)
        self.assertEqual(next(r["tick"] for r in rows if r["hp"] != 16), 230)
        self.assertEqual([(r["x"], r["y"], r["terrain"], r["moving"], r["sample"]) for r in rows[228:231]],
                         [(2489, 1775, 4, 194, 198), (2489, 1775, 5, 194, 198), (2489, 1775, 5, 194, 199)])
        self.assertEqual((rows[230]["presses"], rows[230]["corrections"]), (4, 1))
        self.assertEqual((rows[230]["hp"], rows[230]["pending"], rows[231]["hero"]), (128, 0x8C, 0x020C))
        # Clearing either prior contact removes the combined low bits.
        # Armor adjusts the debit, but 16 HP still depletes. A supplied
        # player immunity timer does not prevent this damage entry.
        for assignments, sampled, first in (
                (((0x0A03, 4),), 198, None), (((0x0A04, 0),), 5, None),
                (((0x1FD1, 4),), 199, 209), (((0x1FD1, 4), (0x1FFF, 48)), 199, 211),
                (((0x0A43, 40),), 199, 145)):
            q = deepcopy(snapshot)
            for a, value in assignments:
                q.put(a, value)
            advance(q, 230, hero=True)
            self.assertEqual(q.byte(0x0A36), sampled)
            self.assertEqual(q.trace.count(0x04D065), 0 if first is None else 4)
            if first is None:
                self.assertEqual((q.byte(0x09FF), q.byte(0x0A7B)), (16, 0))
            else:
                self.assertEqual(writes(q, 0x09FF)[0], first)
                self.assertEqual((q.byte(0x09FF), q.byte(0x0A7B)), (128, 0x8C))


if __name__ == "__main__":
    unittest.main()
