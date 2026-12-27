"""X2 USA Wheel Gator $1F/0C in the fixed CP3 arena, including subpixels."""

from collections import defaultdict
from copy import deepcopy
import hashlib
import os
from pathlib import Path
import struct
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_gator_wave import ARENA, WaveRam, foreground


SHOT = 0x1318
LEFT, TOP = 3840, 1280
ROUTES = ("before", "after", "retain")
LURES = ("lure", "blocked", "cursor")


def room_material(p, x, y):
    """Read the material through the live CPU layout, expanded screen and $09C2."""
    page = p.byte(0x7EE800 + ((x >> 8) & 31) + 32 * ((y >> 8) & 31))
    cell = ((x >> 4) & 15) + 16 * ((y >> 4) & 15)
    index = p.word(0x7E2800 + 512 * page + 2 * cell)
    return p.byte((p.byte(0x09C4) << 16) + p.word(0x09C2) + index)


def snap(p, t):
    def speed(off):
        word = p.word(SHOT + off)
        return word - 65536 if word & 32768 else word

    return [t, p.byte(SHOT + 1) if p.byte(SHOT) else 0,
            p.word(SHOT + 5) * 256 + p.byte(SHOT + 4),
            p.word(SHOT + 8) * 256 + p.byte(SHOT + 7), speed(26), speed(28),
            p.byte(SHOT + 55), p.byte(SHOT + 56), p.byte(0x1F55)]


def setup(image, x=4024, y=1745, *, sub=12):
    """Prepare the same launch as t786. Use the static foreground, no copied WRAM."""
    p = WaveRam(image, db=6)
    p._ram = foreground(image, 8)._ram
    for a in range(0x6B00, 0x6B80):
        p.put(a, 0)
    for a, value in ((0x1E5D, LEFT), (0x1E60, TOP), (0x09DD, 3867), (0x09E0, 1492),
                     (SHOT + 5, x), (SHOT + 8, y), (SHOT + 10, sub << 8 | 0x1F)):
        p.put(a, value, 2)
    p.put(SHOT, 1)
    p.put(SHOT + 17, 0x29)
    return p


def advance_arena(p, t):
    if t == 541:
        p.put(0x1F53, 1)
    p.d = ARENA
    p.run(0x058639)


def move(p, cursor=0):
    for a in (0x09D3, 0xE9, 0xEA, 0xA4):
        p.put(a, 0)
    p.put(0x1F38, cursor)
    p.run(0xD15A, limit=3000)


def replay(image, observe=None):
    p = setup(image)
    for t in range(203, 787):
        advance_arena(p, t)
    rows = []
    for t in range(787, 981):
        move(p)
        rows.append(snap(p, t))
        if observe:
            observe(t, p)
        advance_arena(p, t)
    return rows


def lure(p, t):
    """Compare request state and motion. Inactive $1F/02 slots retain stale motion bytes."""
    row = snap(p, t)
    if not row[1]:
        row[4:8] = [0] * 4
    return row


def try_lure(image, queued):
    p = setup(image, sub=2)
    p.put(SHOT + 4, 64)
    p.put(SHOT + 7, 128)
    p.put(SHOT + 17, 2)
    p.put(0x09DD, 3862, 2)
    rows = []
    for t in range(1134, 1137):
        move(p, 34 if queued and t == 1134 else 0)
        rows.append(lure(p, t))
    return rows


def samples(image):
    rows = replay(image)
    queued = try_lure(image, True)
    return {**{route: rows for route in ROUTES}, "lure": try_lure(image, False),
            "blocked": queued, "cursor": queued}


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class GatorSurf(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_territory_and_pre_arena_motion_through_slot_release(self):
        room = setup(self.image)
        for x in range(16):
            for y in range(14):
                expected = 61 if x == 0 and 5 <= y <= 7 else 59 if x in (0, 15) or y == 0 else 0
                self.assertEqual(room_material(room, LEFT + 16*x, TOP + 16*y), expected, (x, y))
        hits = defaultdict(list)

        def observe(t, p):
            for pc in (0x03E665, 0x03E725, 0x03E6FC, 0x03E716, 0x03E6DE, 0x03E3BF,
                       0x03E3C9, 0x03E3FD, 0x03E416, 0x03E42B, 0x03E64F, 0x00DB67):
                if pc in p.trace:
                    hits[pc].append(t)
            if t < 979:
                self.assertEqual((p.byte(SHOT), p.byte(SHOT + 57), p.word(SHOT + 32)), (1, 1, 0xE131))
            else:
                self.assertEqual(p.byte(SHOT), 0)

        rows = replay(self.image, observe)
        self.assertEqual(hits, {
            0x03E665: [787], 0x03E725: list(range(787, 837)), 0x03E6FC: [787],
            0x03E716: list(range(787, 837)), 0x03E6DE: [837], 0x03E3BF: list(range(854, 890)),
            0x03E3C9: [889], 0x03E3FD: [900], 0x03E416: [933], 0x03E42B: list(range(934, 980)),
            0x03E64F: [979], 0x00DB67: [979]})
        self.assertEqual(len(rows), 194)
        # Same nine fields as the independent X2WheelGatorProjectileTests run.
        digest = hashlib.sha256(b"".join(struct.pack("<9i", *row) for row in rows))
        self.assertEqual(digest.hexdigest(), "ca2770ea58de469225c3a445c72057d6a46ba62416babf284a87dafe50fae25f")
        for t, phase, x, y, vx, up, timer, delay in (
            (787, 4, 4024*256, 1479*256+192, -832, 832, 96, 16),
            (788, 4, 4020*256+192, 1476*256+128, -832, 832, 96, 16),
            (836, 4, 3864*256+192, 1472*256+128, -832, 832, 96, 16),
            (837, 6, 3863*256+128, 1469*256+64, 0, 832, 96, 16),
            (889, 8, 3863*256+128, 1303*256+64, 832, 0, 44, 10),
            (900, 10, 3863*256+128, 1303*256+64, 832, 0, 33, 255),
            (933, 12, 3970*256+192, 1303*256+64, 832, 0, 0, 255),
            (979, 0, 4120*256+64, 1573*256+128, 832, -2944, 0, 255),
        ):
            self.assertEqual(rows[t-787], [t, phase, x, y, vx, up, timer, delay, int(phase != 0)])
        self.assertEqual(rows[-2][1:], rows[-1][1:])

    def test_carry_equality_latches_orientation_and_changes_only_y_low_byte(self):
        base = setup(self.image)
        for player in (4023, 4024, 4025):
            for sample in (251, 252):
                with self.subTest(player=player, sample=sample):
                    p = deepcopy(base)
                    p.put(0x09DD, player, 2)
                    p.put(0x1F57, 114)
                    p.put(0x6B00 + ((114 + 4024//2) & 127), sample)
                    move(p)
                    acquired = sample == 252  # 188 after ADC #$C0 vs moved Y=1468.75
                    speed = (832 if player > 4024 else -832) if acquired else 0
                    self.assertEqual(snap(p, 1), [1, 4, 4024*256, 1468*256+192, speed, 832, 96, 16, 1])
                    self.assertEqual((p.byte(SHOT + 57), 0x03E6FC in p.trace), (int(acquired), acquired))
                    if acquired:
                        p.put(0x09DD, 4020 if speed > 0 else 4030, 2)
                        move(p)
                        self.assertNotIn(0x03E6FC, p.trace)
                        self.assertEqual(snap(p, 2)[2:6], [4024*256+speed, 1472*256+128, speed, 832])

    def test_submerged_clamps_before_queue_gate(self):
        base = setup(self.image)
        for x in (3860, 3872, 3873, 4063, 4064, 4070):
            p = deepcopy(base)
            p.put(SHOT + 5, x, 2)
            for t in range(1, 3):
                move(p, 34)
                self.assertEqual(0x03E665 in p.trace, t == 1)
                self.assertEqual(snap(p, t), [t, 2, max(3872, min(4064, x))*256, 1472*256, 0, 0, 0, 0, 1])
            move(p)
            self.assertEqual((p.byte(SHOT + 1), p.byte(0x1F55), p.byte(SHOT + 57)), (4, 1, 1))

    def test_lure_wait_checks_original_request_against_unsigned_view_bounds(self):
        base = setup(self.image, sub=2)
        for dx, dy, keep in ((-64, 192, True), (-65, 192, False), (319, 192, True), (320, 192, False),
                             (184, -64, True), (184, -65, False), (184, 287, True), (184, 288, False),
                             (184, 465, False)):
            with self.subTest(x=dx, y=dy):
                p = deepcopy(base)
                p.put(SHOT + 5, LEFT + dx, 2)
                p.put(SHOT + 8, TOP + dy, 2)
                move(p, 34)
                self.assertIn(0x03E363, p.trace)
                self.assertNotIn(0x03E364, p.trace)
                self.assertEqual((p.byte(SHOT), p.byte(0x1F55), 0x03E341 in p.trace), (int(keep), int(keep), not keep))
                self.assertEqual([v for a, v in p.writes if a & 65535 == 0x1F55], [1] if keep else [1, 0])
                move(p)
                self.assertEqual(0x03E364 in p.trace, keep)
                if keep:
                    self.assertEqual(lure(p, 2), [2, 6, 3864*256, 1468*256+192, 0, 832, 95, 15, 1])
                else:
                    self.assertEqual(lure(p, 2), [2, 0, (LEFT+dx)*256, (TOP+dy)*256, 0, 0, 0, 0, 0])


if __name__ == "__main__":
    unittest.main()
