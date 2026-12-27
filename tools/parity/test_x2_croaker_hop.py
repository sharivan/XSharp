"""X2 USA single and double hop clocks at two Croaker Hopper placements."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from test_x2_slidame_contact import Watch
from test_x2_croaker_weather import BODY, CHILD, SCENE, SMALL, advance, aim, clear, fork, markers, place, stage


CASES = tuple((x, dx) for x in (432, 1416) for dx in (0, -1, 64, -64))
FIELDS = "visit action frame marker x y vx vy companion childX childY".split()


def material(p, x, y):
    scene = p.byte(0x7EE800 + 32*(y//256) + x//256)
    cell = 16*((y//16) % 16) + (x//16) % 16
    index = p.word(0x7E2800 + 512*scene + 2*cell)
    address = (p.byte(0x09C4) << 16) | p.word(0x09C2)
    return read(p.image, address + index, 1)[0]


def coordinate(p, slot, off):
    return p.word(slot + off)*256 + p.byte(slot + off - 1)


def signed(word):
    return word-65536 if word >= 32768 else word


def state(p, t):
    child = p.byte(CHILD) != 0 and p.byte(CHILD+1) == 2
    return [t, p.byte(BODY+2), p.byte(BODY+23) & 127, p.byte(BODY+15) & 1,
            coordinate(p, BODY, 5), coordinate(p, BODY, 8), signed(p.word(BODY+26)), -signed(p.word(BODY+28)),
            int(child), coordinate(p, CHILD, 5) if child else 0, coordinate(p, CHILD, 8) if child else 0]


def follow(p, event, dx, *, live=False):
    if live:
        p.put(0x09DD, event.x + dx, 2)
    else:
        aim(p, event.x, event.y, event.x + dx, event.y, 128 if abs(dx) == 64 else 1)
        p.put(SCENE, 3)
    place(p, BODY, event)
    rows, observed, paths = [], [], []
    for t in range(100):
        if live:
            trace, _ = advance(p, 105+t)
        else:
            clear(p, t)
            p.run(0x00D1C1, limit=16000)
            trace = p.trace
        rows.append(state(p, t))
        observed.append((p.byte(BODY+3), p.byte(BODY+0x34), p.byte(BODY+0x35), p.byte(BODY+0x2B),
                         p.byte(BODY+0x3F), p.byte(CHILD+0x3A), p.byte(SCENE)))
        paths.append({pc for pc in trace if 0x07A653 <= pc < 0x07AE24})
        if t > 2 and p.byte(BODY+2) == 2:
            break
    return rows, observed, paths


def hop_samples(image):
    base = stage(image)
    events, _, _ = markers(image)
    by_x = {e.x: e for e in events}
    return {(x, dx): follow(fork(base), by_x[x], dx) for x, dx in CASES}


def admit(base, event, dx=64, dy=0):
    p = fork(base)
    aim(p, event.x, event.y, event.x+dx, event.y+dy)
    p.put(SCENE, 3)
    place(p, BODY, event)
    for t in range(2):
        clear(p, t)
        p.run(0x00D1C1, limit=8000)
        if t == 0 and (0x07A694 not in p.trace or p.word(BODY+59) != 0xC4BB):
            raise AssertionError("Missing normal action pointer")
    return p


def expected_material(x, y, east):
    if not east:
        return 59 if y == 960 else 0
    if y in (880, 896) and x in (1440, 1456):
        return 59
    if y == 928 and 1312 <= x < 1376:
        return 5 + (x-1312)//16
    if y == 944:
        return 57 if 1312 <= x < 1376 else 59
    return 59 if y == 960 or x >= 1376 and y in (784, 912, 928) else 0


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class CroakerHopTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.events, cls.small, _ = markers(cls.image)

    def test_foreground_cells_used_for_the_managed_terrain(self):
        p = stage(self.image)
        for east in (False, True):
            for y in range(784 if east else 848, 961, 16):
                for x in range(1280 if east else 336, 1521 if east else 529, 16):
                    self.assertEqual(material(p, x, y), expected_material(x, y, east), (x, y))

    def test_launch_landings_and_companion_replies(self):
        final = {
            (432, 0): (69, 502, 224, 948, 0), (432, -1): (69, 361, 32, 948, 0),
            (432, 64): (42, 465, 0, 948, 64), (432, -64): (42, 399, 0, 948, 64),
            (1416, 0): (69, 1425, 128, 900, 0), (1416, -1): (81, 1313, 160, 932, 128),
            (1416, 64): (42, 1425, 128, 900, 64), (1416, -64): (42, 1383, 0, 900, 64),
        }
        for key, (rows, flags, paths) in hop_samples(self.image).items():
            x, dx = key
            with self.subTest(marker=x, delta=dx):
                t, px, fx, py, fy = final[key]
                self.assertEqual((rows[-1][0], rows[-1][1], *rows[-1][4:6]), (t, 2, px*256+fx, py*256+fy))
                sign = -1 if dx < 0 else 1
                single = abs(dx) == 64
                self.assertEqual(rows[2][1], 8 if single else 12)
                self.assertEqual(0x07A7B2 in paths[2], single)
                markers_seen = [t for t, row in enumerate(rows) if row[3] and not rows[t-1][3]]
                self.assertEqual(markers_seen, [8] if single else [12, 43])
                self.assertEqual(next(r[0] for r in rows if r[4:6] != rows[0][4:6]), 10 if single else 14)
                self.assertEqual(next(r[0] for r in rows if r[8] and r[9:] != rows[0][4:6]), 10 if single else 13)
                releases = [t for t, trace in enumerate(paths) if 0x07AAFA in trace]
                if single:
                    self.assertEqual(releases, [9])
                    self.assertEqual(rows[3][6:8], [384*sign, -768])
                    self.assertIn(0x07A915, paths[10])
                    self.assertIn(0x07A92D, paths[31])
                    self.assertIn(0x07A93B, paths[42])
                    self.assertEqual(0x07A923 in set.union(*paths), key == (1416, 64))
                else:
                    self.assertEqual(releases, [13, 44])
                    self.assertEqual([f[1] for f in flags[3:8]], [4, 3, 2, 1, 0])
                    self.assertEqual(rows[7][6:8], [672*sign, -512])
                    self.assertEqual(rows[14][6:8], [672*sign, -448])
                    self.assertIn(0x07AA86, paths[45])
                    self.assertIn(0x07AAC2, paths[38])
                    self.assertEqual([t for t, tr in enumerate(paths) if 0x07AA9D in tr], [27, t-12])
                    self.assertEqual(0x07AA94 in paths[17], key == (1416, 0))
                    self.assertEqual(flags[60][5], 6)
                    if key == (1416, 0):
                        self.assertEqual((rows[38][6], rows[45][6]), (0, 0))
                        self.assertEqual((flags[64][5], flags[67][5]), (2, 255))
                        self.assertIn(0x07AADE, paths[69])
                        self.assertEqual(flags[-1][4], 0)
                    else:
                        self.assertIn(0x07AD63, paths[63 if x == 1416 else 62])
                        self.assertEqual(flags[-1][4], 1)

    def test_active_weather_handoff_runs_both_east_landings(self):
        p = stage(self.image)
        event = self.events[2]
        aim(p, 1416, 900, 1416, 900)
        place(p, SMALL, self.small)
        for t in range(105):
            advance(p, t)
        self.assertEqual(p.byte(SCENE), 1)
        for dx in (0, -1):
            with self.subTest(dx=dx):
                live = fork(p)
                rows, flags, _ = follow(live, event, dx, live=True)
                controlled, _, _ = follow(stage(self.image), event, dx)
                self.assertEqual([row[-1] for row in flags[:3]], [1, 3, 3])
                self.assertEqual(rows, controlled)

    def test_proximity_bounds_home_clamp_and_parameter_zero(self):
        base = stage(self.image)
        p0 = admit(base, self.events[0])
        for dx, dy in ((63, 47), (64, 47), (63, 48), (-63, -47), (-64, -47), (-63, -48)):
            p = fork(p0)
            p.put(0x09DD, 432+dx, 2)
            p.put(0x09E0, 948+dy, 2)
            p.run(0x00D1C1, limit=5000)
            self.assertEqual(p.byte(BODY+2), 12 if abs(dx) < 64 and abs(dy) < 48 else 4)
        for distance, dx, vx in ((128, -1, 384), (129, -1, 384), (-128, 0, 384),
                                 (-129, 0, -384), (127-432, -1, 384)):
            with self.subTest(home=432+distance):
                p = fork(p0)
                p.put(0x09DD, 432+dx, 2)
                p.put(BODY+57, 432+distance, 2)
                for _ in range(2):
                    p.run(0x00D1C1, limit=5000)
                self.assertEqual((p.byte(BODY+2), signed(p.word(BODY+26))), (8, vx))
        p = fork(p0)
        p.put(BODY+11, 0)  # No primary stage placement has this parameter.
        p.put(SCENE, 0)
        p.run(0x00D1C1, limit=5000)
        self.assertEqual(p.byte(BODY+2), 10)
        self.assertNotIn(0x07A74B, p.trace)

    def test_weighted_choices_rest_count_and_no_link_redraw(self):
        base = admit(stage(self.image), self.events[0])
        for seed in range(4):
            p = fork(base)
            p.put(0x09D6, seed, 2)
            ends = []
            for t in range(2, 132):
                clear(p, t)
                p.run(0x00D1C1, limit=7000)
                if t == 3:
                    self.assertEqual(p.byte(BODY+53), 1+seed)
                if 0x07A802 in p.trace:
                    ends.append(t)
                if p.byte(BODY+2) == 2:
                    break
            self.assertEqual(ends, [35+32*k for k in range(seed+1)])
            self.assertEqual(p.word(BODY+59), 0xC4CB)
            self.assertLess(p.trace.index(0x07A80F), p.trace.index(0x07A813))
        for prefix, ptr, actions in ((base, 0xC4BB, [4]*5+[6]*3+[8]*5+[10]*3),
                                     (p, 0xC4CB, [6]*4+[8]*8+[10]*4)):
            for index, expected in enumerate(actions):
                q = fork(prefix)
                q.put(0x09D6, index*16, 2)
                q.d = BODY
                reads = []

                def watch(pc):
                    if pc == 0x07A7B2:
                        reads.append((q.d, q.db, q.m, q.ix, q.word(q.d+59), q.y))

                q.trace = Watch(watch)
                q.run(0x07A745)
                self.assertEqual(reads, [(BODY, 6, 8, 8, ptr, index)])
                self.assertEqual(q.byte(BODY+2), expected)
        p = fork(base)
        p.d = BODY
        p.put(BODY+55, 0, 2)
        p.put(60, 165)
        p.put(0x09D6, 85, 2)
        p.run(0x07A745, stop={0x07A7A7})
        for _ in range(3):
            p.run(0x07A7A7, stop={0x07A7A5})
            self.assertEqual((p.pc, p.word(0x09D6), p.byte(BODY+2), p.byte(60)), (0x07A7A5, 85, 6, 165))
            p.run(0x07A7A5, stop={0x07A7A7})
        p.put(0x09D6, 86, 2)
        p.run(0x07A7A7)
        self.assertEqual((p.trace.count(0x08CB42), p.word(0x09D6), p.byte(BODY+2), p.byte(60)),
                         (4, 0x2890, 8, 0))


if __name__ == "__main__":
    unittest.main()
