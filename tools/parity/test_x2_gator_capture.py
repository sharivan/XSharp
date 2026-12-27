"""X2 USA stage 08 CP3 to Wheel Gator's wall lure, bite and escape."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import test_x2_gator_surf as surf
from test_x2_gator_wave import BODY, play, prefix


RIGHT, LEFT, JUMP = 0x0100, 0x0200, 0x8000


def state(p):
    """Coordinates in pixels, rates and fractions stored separately in WRAM."""
    return [p.word(0x09DD), p.word(0x09E0), p.word(0x0A03), p.word(0x0A78),
            p.byte(0x0A41), p.byte(0x09FF), p.byte(0x0A3C), p.byte(0x1F53),
            p.byte(0x1F54), p.byte(0x1F55), p.byte(BODY + 2), p.byte(BODY + 3),
            p.word(BODY + 5), p.word(BODY + 8), p.byte(BODY + 52), p.word(BODY + 57)]


def branches(image, observe):
    """One complete shared prefix, then only pad changes on independent machine copies."""
    root, jobs = prefix(image, lambda t, p, _: observe("approach", t, p), count=1100)

    def fork(p, key, first, stop, pad):
        branch = deepcopy(p)
        for t in range(first, stop):
            play(branch, pad(t))
            observe(key, t, branch)
        return branch

    wall = fork(root, "wall", 1100, 1133, lambda t: LEFT | (JUMP if t >= 1110 else 0))
    for key, edge in (("lure", 0), ("blocked", LEFT)):
        fork(wall, key, 1133, 1137, lambda t: edge if t == 1133 else 0)
    bite = fork(root, "grab", 1100, 1226, lambda t: 0)
    fork(bite, "wait", 1226, 1370, lambda t: 0)
    fork(bite, "hold", 1226, 1229, lambda t: RIGHT)
    fork(bite, "mash", 1226, 1372, lambda t: (LEFT if t & 1 else RIGHT) if t <= 1261 else 0)
    return jobs


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class GatorCapture(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_pad_route_to_lure_or_bite_then_wait_or_escape(self):
        rows = surf.samples(self.image)
        reached = {}
        requests = []
        events = []
        ordering = (0x03E6D0, 0x058639, 0x03B9DE)
        first = (0x03BA81, 0x03BA92, 0x08DBAC, 0x03C0A5)
        writes = lambda p, a: [v for address, v in p.writes if address & 65535 == a]

        def observe(key, t, p):
            reached[key] = t
            if t < 780:
                return
            self.assertEqual((p.byte(0xD2), p.word(0x1E5D), p.word(0x1E60)), (4, 3840, 1280))
            x, y, side, pressed, flags, hp, pose, wave, capture, holds, phase, step, bx, by, timer, count = state(p)
            if key == "approach":
                if t == 786:
                    self.assertEqual((bx, by, phase, step, holds), (4024, 1745, 4, 6, 0))
                    self.assertLess(p.trace.index(0xD15A), p.trace.index(0x03B9D4))
                    self.assertEqual((p.word(surf.SHOT + 10), p.byte(surf.SHOT + 17)), (0x0C1F, 0x29))
                    self.assertEqual(surf.snap(p, t)[2:4], [4024*256, 1745*256])
                if 787 <= t <= 980:
                    self.assertEqual(surf.snap(p, t), rows["before"][t-787])
                    self.assertEqual(hp, 16 if t < 831 else 14)
                    if t <= 837:
                        self.assertEqual([pc for pc in p.trace if pc in ordering], list(ordering))
                if t == 787:
                    self.assertEqual((x, y, wave), (3867, 1481, 1))
                return
            if t == 1132:
                self.assertLess(p.trace.index(0x058639), p.trace.index(0x03B9DE))
                self.assertEqual((wave, step, hp, holds), (0, 0, 14, 0))
                if key == "wall":
                    self.assertEqual((x, y, side, phase), (3862, 1410, 2, 8))
                    self.assertIn(0x03B9F9, p.trace)
                else:
                    self.assertEqual((x, y, side, phase), (3862, 1469, 1024, 6))
                    self.assertIn(0x03BA03, p.trace)
            if key in ("lure", "blocked"):
                self.assertEqual((phase, step, timer), (8, 2, 112 - (t - 1133)))
                if t == 1133:
                    self.assertIn(0x03BC46, p.trace)
                    self.assertEqual((p.byte(surf.SHOT), p.word(surf.SHOT + 10)), (1, 0x021F))
                    # Later work reuses scratch $0006. Check it at the slot writes.
                    launch = [(a & 65535, v) for a, v in p.writes if a & 65535 in (6, surf.SHOT + 11, surf.SHOT + 17)]
                    self.assertEqual(launch[:3], [(6, 2), (surf.SHOT + 11, 2), (surf.SHOT + 17, 2)])
                    self.assertEqual(surf.snap(p, t)[2:4], [4024*256+64, 1745*256+128])
                else:
                    self.assertEqual(surf.lure(p, t), rows[key][t-1134])
                if t == 1134:
                    self.assertEqual((x, y, pressed), (3862, 1411, 0))
                    pcs = [pc for pc in p.trace if pc in
                           (0x08CA01, 0xD15A, 0x03E35E, 0x03E363, 0x03E364, 0x03E341, 0x03E3AF)]
                    if key == "blocked":
                        self.assertEqual(pcs, [0x08CA01]*3 + [0xD15A, 0x03E35E, 0x03E363, 0x03E341])
                        self.assertEqual(writes(p, 0x1F38), [16, 32, 34])
                        self.assertEqual(writes(p, 0x1F55), [1, 0])
                    else:
                        self.assertEqual(pcs, [0xD15A, 0x03E35E, 0x03E364] + [0x08CA01]*4 + [0x03E3AF])
                        self.assertEqual(writes(p, 0x1F38), [8, 24, 40, 45])
                        self.assertEqual(writes(p, 0x1F55), [1])
            if key == "grab":
                if 0x03C008 in p.trace:
                    requests.append(t)
                self.assertEqual(capture, int(t >= 1135))
                if t == 1135:
                    self.assertEqual([pc for pc in p.trace if pc in first], list(first))
                    self.assertEqual((y, by, pose, step), (1487, 1513, 1, 2))
                if t >= 1135:
                    self.assertEqual((x, y), (bx, by-26))
                if t == 1184:
                    self.assertEqual((by, step), (1464, 6))
                if t == 1225:
                    self.assertEqual((by, step, timer, count, hp), (1505, 8, 80, 0, 14))
            if key == "wait":
                self.assertEqual((capture, count, y, hp), (1, 0, 1479, 14 - int(t >= 1305) - int(t >= 1369)))
                if 0x03BB8A in p.trace or 0x08DBE4 in p.trace:
                    events.append((t, hp, timer, pose))
            if key == "hold":
                self.assertEqual((pressed, count, flags & 64), (RIGHT if t == 1226 else 0, 1, 0))
            if key == "mash":
                self.assertEqual((capture, hp, count), (int(t < 1276), 14, min(36, t-1225)))
                if t <= 1261:
                    self.assertEqual((pressed, flags & 64, timer), (LEFT if t & 1 else RIGHT, 64*(t & 1), 1305-t))
                if t in (1260, 1261, 1276, 1371):
                    expected = {1260: (8, 45, 1479, 3862), 1261: (10, 44, 1479, 3862),
                                1276: (12, 95, 1464, 3862), 1371: (2, 0, 1470, 3958)}
                    self.assertEqual((step, timer, y, bx), expected[t])
                if t == 1276:
                    self.assertEqual((pose, writes(p, BODY + 52)), (0, [96, 95]))

        jobs = branches(self.image, observe)
        self.assertEqual([(a, b) for a, b, _ in jobs], [(350, 361)])
        self.assertEqual(reached, dict(approach=1099, wall=1132, lure=1136, blocked=1136,
                                       grab=1225, wait=1369, hold=1228, mash=1371))
        self.assertEqual(requests, [1133, 1142, 1184])
        self.assertEqual(events, [(1267, 14, 38, 2), (1305, 13, 64, 1), (1331, 13, 38, 2), (1369, 12, 64, 1)])

    def test_wait_wave_requires_release_height_and_either_wall_bit(self):
        for wave in (0, 1):
            for height in (159, 160, 161):
                for flags in (0, 1, 2, 3, 4, 1024):
                    p = surf.WaveRam(self.image, db=6, d=BODY)
                    p.put(BODY + 2, 0x0604, 2)
                    p.put(0x1E60, 1280, 2)
                    p.put(0x1F53, wave)
                    p.put(0x09E0, 1280 + height, 2)
                    p.put(0x0A03, flags, 2)
                    p.run(0x03B9DE)
                    result = 0x0604 if wave else 8 if height <= 160 and flags & 3 else 6
                    self.assertEqual((p.word(BODY + 2), p.m, p.ix), (result, 8, 8), (wave, height, flags))

    def test_edge_mask_counts_once_flips_once_and_increments_a_word(self):
        for pressed in (0, 15, 16, 0x3000, 0x0300, 0x0800, 0x4000, 0x8000, 0xCFF0):
            p = surf.WaveRam(self.image, db=6, d=BODY)
            p.put(0x0A78, pressed, 2)
            p.put(0x0A41, 0x55C0, 2)
            p.put(BODY + 57, 255, 2)
            p.run(0x03BB91, stop={0x03BBBE})
            self.assertEqual(p.word(BODY + 57), 255 + bool(pressed & 0xCFF0))
            self.assertEqual(p.word(0x0A41), 0x5580 if pressed & 0x0300 else 0x55C0)
            self.assertEqual(p.m, 8)

    def test_retry_center_boundary_keeps_fraction(self):
        for dx, expected in ((22, 118), (127, 223), (128, 32), (224, 128)):
            p = surf.WaveRam(self.image, db=6, d=BODY, m=16)
            p.put(0x1E5D, 3840, 2)
            p.put(0x09DD, 3840 + dx, 2)
            p.put(BODY + 4, 0xA1)
            p.run(0x03BBFD)
            self.assertEqual((p.word(BODY + 5), p.byte(BODY + 4)), (3840 + expected, 0xA1))
            self.assertEqual((p.word(BODY + 26), p.word(BODY + 28), p.word(BODY + 32)), (0, 2048, 0xD3A4))


if __name__ == "__main__":
    unittest.main()
