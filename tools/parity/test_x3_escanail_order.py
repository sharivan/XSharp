"""R37 / B185. X3 USA Doppler II. Compare fixed player submissions with Escanail."""

from collections import Counter
from copy import deepcopy
from dataclasses import replace
import os
from pathlib import Path
from struct import unpack
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_obj_order import Submission
from native_object_programs import catalogue
from native_placements import decode_directory, DIRECTORIES
from native_probe import M, X
from native_x3_object_order import repack
from native_object_pixels import object_page, opaque_points
from test_x23_buster_contact import for_boss
from test_x3_bank01_pickups import foreground
from test_x3_player_actions import D, player, available
from test_x3_sigma_priority import rebuild


STAGE, S = 11, 0x0D18
ARMOR = (0x0B08, 0x0B28, 0x0AE8)
MARKERS = ((61, 64, 3888, 544), (62, 64, 3888, 736), (63, 64, 3888, 1056),
           (75, 0, 4048, 864), (76, 0, 4048, 1328))
# Action, pose, Y relative to the exposed body and opaque intersections.
# Counts in the final tuple give the winning fixed slots in ARMOR order, then X.
PASSES = {
    14: (8, 27, -22, 232, (85, 39, 11, 97)),
    15: (8, 27, -18, 235, (50, 70, 5, 110)),
    16: (10, 28, -18, 237, (48, 73, 10, 107)),
    20: (0, 0, -18, 299, (35, 110, 27, 130)),
    23: (6, 0, -18, 299, (35, 110, 27, 130)),
    24: (6, 23, -24, 214, (63, 54, 54, 47)),
}


def shell(image, event, base, request):
    """Isolate a real shot at its first active rectangle, without a player body."""
    p = deepcopy(base)
    for a, value in ((S, 1), (S + 10, 9 | event.parameter << 8),
                     (S + 5, event.x), (S + 8, event.y),
                     (0x1E5D, 3840), (0x1E60, event.y - 116)):
        p.put(a, value, 2)
    p.run(0x00DCC0)
    if (p.byte(S + 39), p.byte(S + 40), p.word(S + 32)) != (63, 2, 0xBCF7):
        raise AssertionError("Changed intact receiver")
    p.put(0x1FD2, 16)
    age, shape = for_boss(p, "X3", request)
    available(p)
    p.p |= M | X
    p.run(0x00DCC0, limit=17000)
    if 0x04CF0E not in p.trace or 0x05B96A not in p.trace or 0x05B849 in p.trace:
        raise AssertionError("Expected hit before the first platform check")
    return p, age, shape


def rider(image, event, base, exposed, mask):
    # Transfer only the resulting actor. The spent weapon and debris are
    # outside the isolated order check. All direct-page fields travel together.
    facing = event.parameter
    p = player(image, 8, x=event.x + (10 if facing else -10), y=event.y - 52,
               stage=STAGE, base=base)
    for a in range(S, S + 64):
        p.put(a, exposed.byte(a))
    for a in (0x1E5D, 0x1E66, 0x1E68, 0x1E6E, 0x1E70):
        p.put(a, 3840, 2)
    for a in (0x1E60, 0x1E6A, 0x1E6C, 0x1E78, 0x1E7E):
        p.put(a, event.y - 116, 2)
    p.put(D + 0x69, facing)
    p.put(0x1FD1, mask)
    p.d = D
    p.run(0x04B5BB)
    if rebuild(p) != (2, 32, 34 | facing):
        raise AssertionError("Different stage priority")
    return p


def visit(image, p, t, vram, valid, jump=True):
    available(p)
    p.put(0x1F38, 0)
    p.put(0x09CB, t)
    p.put(0x09CC, t)
    p.put(D + 59, 128 if jump and t == 23 else 0)
    p.put(D + 55, 128 if jump and t >= 23 else 0)
    p.run(0x00D957, limit=29000)
    # Apply the emitted pose requests to a private tile buffer. No queued
    # operation in these controls needs WRAM staging or a device read.
    if p.byte(0xA4) % 8:
        raise AssertionError("Partial pose job")
    for a in range(0x500, 0x500 + p.byte(0xA4), 8):
        mode, dest, size, src, bank = unpack("<BHHHB", bytes(p.byte(a+i) for i in range(8)))
        start, end = 2 * dest, 2 * dest + size
        if not (mode == 128 and 0xC000 <= start < end <= 0xE000 and bank < 0x7E):
            raise AssertionError("Unexpected transfer")
        vram[start:end] = read(image, bank << 16 | src, size)
        valid[start:end] = bytes([1]) * size


def pack(image, p, vram, valid, *, control=False):
    actors = [Submission(s, p.byte(s+18) if s == S else "fixed",
                         p.word(s+5), p.word(s+8), p.byte(s+17), p.byte(s+22),
                         p.byte(s+23), p.byte(s+24))
              for s in (S, D, *reversed(ARMOR)) if p.byte(s+14)]
    if control:
        actors[0] = replace(actors[0], queue=2)
    order, parts = repack(image, actors, (p.word(0x1E5D), p.word(0x1E60)))
    points = opaque_points(parts, vram, valid)
    overlap = {xy: seq for xy, seq in points.items()
               if any(v.owner == S for v, _ in seq) and any(v.owner != S for v, _ in seq)}
    return order, parts, overlap


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Set XSHARP_TEST_ROM_X3")
class EscanailOrder(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X3")
        cls.events = decode_directory(cls.image, DIRECTORIES["X3"])[STAGE][2]
        cls.base = foreground(cls.image, STAGE, STAGE)
        cls.vram, cls.valid, metadata = object_page("X3", cls.image, catalogue("X3", cls.image),
                                                   STAGE, 5, (6,))
        for a, value in metadata:
            cls.base.put(a, value)

    def test_buster_selects_the_platform_after_the_hit(self):
        self.assertEqual(tuple((e.index, e.parameter, e.x, e.y) for e in self.events
                               if (e.kind, e.selector) == (3, 9)), MARKERS)
        for index in (62, 75):
            for request, age, shape, hp in ((0, 0, 0xB7FB, 60), (2, 1, 0xB7FF, 58),
                                            (8, 1, 0xB867, 54)):
                p, old, hit = shell(self.image, self.events[index], self.base, request)
                self.assertEqual((old, hit, p.byte(S + 39)), (age, shape, 128 | hp))
                self.assertEqual((p.byte(S+53), p.byte(S+40), p.word(S+32)),
                                 (1, 1, 0xBD01) if request == 8 else (0, 2, 0xBCF7))

    def compare_pass(self, p, t, vram, valid, mask):
        action, pose, height, plain, layers = PASSES[t]
        self.assertEqual((p.byte(D+2), p.byte(D+23) & 127, p.word(D+8) - p.word(S+8)),
                         (action, pose, height))
        on = 15 <= t <= 23
        self.assertEqual((p.byte(D+43) & 4, p.byte(D+94) & 4), (0, 4 if 16 <= t <= 24 else 0))
        self.assertEqual((p.byte(D+44) & 4, p.byte(S+44), 0x04C07F in p.trace),
                         (4 if on else 0, 0x80 | on, on))
        self.assertEqual((p.byte(S+18), p.byte(0xEC), p.word(0x800)), (6, 1, S))
        order, parts, both = pack(self.image, p, vram, valid)
        expected = (*ARMOR, D, S) if mask else (D, S)
        self.assertEqual(tuple(a.owner for a in order), expected)
        self.assertEqual(tuple(a.group for a in order), (94, 95, 93, 0, 10) if mask else (0, 10))
        self.assertEqual([a.pose & 127 for a in order], [pose]*(len(order)-1) + [3])
        self.assertEqual({o.entry.priority for o in parts}, {2})
        self.assertEqual(Counter(v[0][0].owner for v in both.values()),
                         Counter(dict(zip(expected[:-1], layers if mask else (plain,), strict=True))))
        if t == 20:
            if not mask:
                xy = (63 if p.byte(S+11) else 192, 80)
                self.assertEqual([(o.owner, o.entry.slot, o.part, c) for o, c in both[xy]],
                                 [(D, 16, 0, 159), (S, 28, 4, 200)])
            earlier, shifted, control = pack(self.image, p, vram, valid, control=True)
            self.assertEqual(earlier[0].owner, S)
            self.assertEqual({o.entry.priority for o in shifted}, {2})
            self.assertEqual(both.keys(), control.keys())
            self.assertEqual({seq[0][0].owner for seq in control.values()}, {S})

    def test_board_support_and_leave_both_walls(self):
        for index, *_ in MARKERS:
            event = self.events[index]
            exposed, _, _ = shell(self.image, event, self.base, 8)
            for mask in ((0, 14) if index in (62, 75) else (0,)):
                with self.subTest(marker=index, armor=mask):
                    p = rider(self.image, event, self.base, exposed, mask)
                    vram, valid = self.vram.copy(), self.valid.copy()
                    for t in range(25):
                        visit(self.image, p, t, vram, valid)
                        if t in PASSES:
                            self.compare_pass(p, t, vram, valid, mask)

    def test_first_moving_support_both_walls(self):
        for index in (62, 75):
            event = self.events[index]
            exposed, _, _ = shell(self.image, event, self.base, 8)
            p = rider(self.image, event, self.base, exposed, 0)
            vram, valid = self.vram.copy(), self.valid.copy()
            for t in range(126):
                visit(self.image, p, t, vram, valid, jump=False)
                if t >= 15:
                    self.assertEqual((p.word(S+8), p.word(D+8), p.byte(S+44)),
                                     (event.y + max(0, t-118), event.y - 18 + max(0, t-118), 129))
                if t in (120, 125):
                    order, parts, both = pack(self.image, p, vram, valid)
                    self.assertEqual((order[-1].pose & 127, len(both)), (4, 280) if t == 120 else (5, 266))
                    self.assertEqual({o.entry.priority for o in parts}, {2})
                    self.assertEqual({v[0][0].owner for v in both.values()}, {D})


if __name__ == "__main__":
    unittest.main()
