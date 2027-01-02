"""X2 USA. Approach the upper right teleporter and continue to the first battle decision.

Reuse the stage-select, wait, transfer and presentation boundaries of the Bubble
Crab probe. Only the raw controller changes in the hub. No player, camera, pad,
item mask, clock, actor, boss or trigger state is injected after selection on the
ordinary path. Mask and occupancy controls use separate copies.
"""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_placements import decode_directory, DIRECTORIES
import test_x2_crab_rematch as route


def hub_buttons(t):
    """Raw $A8 word, visit zero at the first hub $D2=4 pass."""
    if t < 40:
        return 0
    jump = t < 70 or 72 <= t < 99 or 135 <= t < 158 or 160 <= t < 183
    return 0x0100 | (0x8000 if jump else 0)


def through_upper_pad(image):
    """Select stage twelve and return at the first unfaded checkpoint-eight gameplay pass."""
    p = route.select(image)
    route.start(p)
    touches, forks, transfers = [], {}, []
    for checkpoint, selector, slot in ((0, 1, 0x1518), (1, 8, 0x15A8)):
        for t in range(400):
            if checkpoint and t in (32, 33, 63, 207):
                forks[t] = deepcopy(p)
            route.play(p, hub_buttons(t) if checkpoint else route.buttons(0, t))
            hit = tuple(a for a in p.trace if a in (0x2AF06E, 0x2AF084, 0x2AF0A0, 0x2AF0DB, 0x2AF0E0, 0x9932))
            if hit:
                touches.append((t, p.word(slot + 10), p.byte(slot + 2), *route.world(p)[:2], p.byte(0x1FB4), hit))
            if p.byte(0xD2) != 4:
                break
        if (p.byte(0xD2), p.byte(0x1FB4)) != (14, selector):
            raise AssertionError(f"Missed selector {selector} on visit {t}")
        transfers.append(route.transfer(p))
    # Supply blank Cx4 transformation windows, as in the stage seven probe.
    for a in range(0x6000, 0x65A0):
        p.put(a, 0)
    return p, touches, transfers, forks


def bounds(p):
    return tuple(p.word(a) for a in (0x1E66, 0x1E68, 0x1E6A, 0x1E6C, 0x1E6E,
                                     0x1E70, 0x1E78, 0x1E7E, 0x1E84, 0x1E86))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2OstrichRematch(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_upper_pad_from_stage_select_to_first_run(self):
        p, touches, transfers, forks = through_upper_pad(self.image)
        # Snapshots precede each visit. $08:A628 calls $00:E67B on
        # visit 32. Both upper limits open together, with no change to
        # the other edges or to X's horizontal tracking targets.
        self.assertEqual(bounds(forks[32]), (256, 512, 768, 784, 256, 512, 768, 784, 128, 128))
        self.assertEqual(bounds(forks[33]), (256, 512, 512, 784, 256, 512, 512, 784, 128, 128))
        with self.subTest(check="markers and placement order"):
            events = decode_directory(self.image, DIRECTORIES["X2"])[12][2]
            self.assertEqual([(e.address, e.kind, e.selector, e.parameter, e.x, e.y)
                              for e in (events[16], events[17], events[24])], [
                (0x29FDA8, 1, 0x40, 8, 680, 762), (0x29FDAF, 1, 0x40, 7, 680, 890),
                (0x29FDE5, 3, 0x35, 0, 1576, 1932),
            ])
            self.assertEqual(p.selection[-1], (8, 63, 255, 63, 12, 12))
            self.assertEqual(transfers[0][2:4], ((512, 768, 384, 768), 139))
            self.assertEqual(transfers[1], (
                (2767, 0, 8, 0),
                [(y, 0, 0 if y < 1664 else 53) for y in (*range(1568, 1793, 32), 1792)],
                (1584, 1792, 1536, 1792), 141, 0, 0))
            self.assertEqual((p.word(0xD22), p.word(0xD1D), p.word(0xD20)), (0x35, 1576, 1932))
            snap, floor, wait, send = (0x2AF06E,), (0x2AF084,), (0x2AF0A0,), (0x2AF0DB, 0x2AF0E0, 0x9932)
            self.assertEqual(touches, [
                (344, 0x10D, 2, 200, 410, 0, snap), (346, 0x10D, 4, 200, 415, 0, floor),
                (370, 0x10D, 6, 223, 415, 0, wait), (394, 0x10D, 6, 224, 415, 1, send),
                (207, 0x80D, 2, 680, 762, 1, snap), (209, 0x80D, 4, 680, 767, 1, floor),
                (233, 0x80D, 6, 697, 767, 1, wait), (257, 0x80D, 6, 697, 767, 8, send),
            ])
        with self.subTest(check="marker and overlap have independent gates"):
            self.assertEqual(route.world(forks[63]), (544, 889, 416, 784))
            self.assertEqual(route.world(forks[207]), (671, 767, 512, 662))
            for mask, busy, first, second, touch in (
                    (0, 0, 0x80D, 0x70D, True), (0x40, 0, 0x70D, 0, False),
                    (0x20, 0, 0x80D, 0, True), (0x80, 0, 0x80D, 0x70D, True),
                    (0, 1, 0x80D, 0x70D, False)):
                for t in (63, 207):
                    q = deepcopy(forks[t])
                    q.put(0x1FD9, mask)
                    q.put(0x0A60, busy)
                    route.play(q, hub_buttons(t))
                    self.assertEqual((q.word(0x15B2), q.word(0x15E2)),
                                     (first, second) if t == 63 else (0x80D, 0x70D))
                    if t == 63:
                        self.assertEqual((q.trace.count(0x2AF185), q.trace.count(0x2AF1AB)),
                                         (2, 1 + bool(second)))
                    else:
                        self.assertEqual(0x2AF06E in q.trace, touch)
                        self.assertEqual(route.world(q)[:2], (680, 762) if touch else (672, 767))
        with self.subTest(check="zero input through battle release"):
            self.check_opening(p)

    def check_opening(self, p):
        changes, samples, gains = [], {}, []
        first_visible = {}
        for t in range(490):
            route.play(p)
            self.assertEqual(p.byte(0x09CC), (142 + t) & 255)
            for d in (0x0D18, 0x0D58, 0x0D98):
                if p.byte(d) and p.byte(d + 14) & 128:
                    first_visible.setdefault(d, t)
                    if d != 0x0D18:
                        # $08:E7F1, object flags on the distant runner and its jump.
                        self.assertEqual((p.byte(0xCF), p.byte(d + 17) & 0x30), (2, 0), (t, d))
                    self.assertEqual((0x35, 4), (p.byte(d + 10), p.byte(d + 18)), (t, d))
            state = tuple(p.byte(a) for a in (0xD19, 0xD1A, 0xD1B))
            if not changes or state != changes[-1][1]:
                changes.append((t, state, p.word(0xD1D), p.word(0xD20)))
            if 0x08E911 in p.trace:
                gains.append((t, p.byte(0xD3F)))
            self.assertEqual(0xD708 in p.trace, t >= 206)
            self.assertEqual(p.byte(0xD3F), max(0, min(32, (t - 416) // 2)))
            self.assertEqual(p.byte(0xA46), 128 if 32 <= t < 482 else 0)
            if t in (32, 33, 122, 205, 206, 418, 480, 482, 483, 486, 489):
                samples[t] = (route.world(p), bounds(p), (p.byte(0xA7B), p.byte(0x9DA)),
                              tuple(a for a in p.trace if a in (
                                  0x089428, 0x08DCDD, 0x08E818, 0x08F160, 0x08F2C9, 0x08F3E2,
                                  0x08E851, 0x08E91A, 0x08DD02, 0x08EB15, 0xE166, 0xD25A, 0xD708)),
                              tuple(v for a, v in p.writes if a & 65535 == 0xD3F),
                              tuple(v for a, v in p.writes if a & 65535 == 0x6626))
        self.assertEqual({0x0D58: 34, 0x0D98: 125, 0x0D18: 207}, first_visible)
        self.assertEqual(changes[:11], [
            (0, (0, 0, 0), 1576, 1932), (32, (0, 2, 0), 1576, 1932),
            (33, (0, 6, 2), 1408, 1936), (206, (0, 6, 4), 1714, 1791),
            *[(t, (0, 6, step), 1714, 1981) for t, step in
              ((235, 6), (296, 8), (314, 10), (356, 12), (416, 14))],
            (482, (2, 4, 0), 1714, 1981), (483, (2, 4, 4), 1714, 1981),
        ])
        self.assertEqual(gains, list(zip(range(418, 481, 2), range(1, 33))))
        for t, hit in ((32, (0x08DCDD,)), (33, (0x08E818, 0x08F160)), (122, (0x08F2C9,)),
                       (205, (0x08F3E2,)), (206, (0x08E851,)), (482, (0x08E91A, 0x08DD02)),
                       (483, (0x08EB15,))):
            self.assertEqual(samples[t][3], (0x089428, *hit, 0xE166, 0xD25A) + ((0xD708,) if t >= 206 else ()))
        self.assertEqual(samples[205][5], (16,))
        self.assertEqual(samples[206][4:], ((128, 0), (24,)))
        self.assertEqual(samples[418][4], (129, 129, 1))
        self.assertEqual(samples[480][4], (160, 160, 32))
        self.assertEqual(samples[32][2], (158, 0))
        self.assertEqual(samples[33][2], (0, 30))
        self.assertEqual(samples[482][:3], ((1584, 1955, 1536, 1808),
                                            (1534, 1538, 1810, 1810, 0, 3840, 1816, 1816, 64, 192),
                                            (128, 30)))
        self.assertEqual(samples[483][:3], ((1584, 1955, 1534, 1810),
                                            (1532, 1536, 1812, 1812, 0, 3840, 1816, 1816, 64, 192),
                                            (0, 0)))
        self.assertEqual(samples[486][0][-2:], (1528, 1816))
        self.assertEqual(samples[489][1][:4], (0, 1524, 1816, 1816))


if __name__ == "__main__":
    unittest.main()
