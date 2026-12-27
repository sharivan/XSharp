"""X2 USA Croaker Hopper vertical return, carried fractions and overlap controls."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe
from test_x2_croaker_weather import (
    BODY, CHILD, SCENE, SHOT, SMALL, admit_weapon, advance, aim, clear, fork, markers, place, point, stage,
)
from test_x2_slidame_contact import Watch
from test_x2_croaker_hop import coordinate, material


X, Y = 1416, 900
FIELDS = "visit action frame marker childX childY returned recovering seed".split()
MODES = ("base", "clear", "carry", "lower")


def toss_row(p, t):
    action = p.byte(BODY+2)
    returned = p.byte(CHILD+58) == 8 and p.byte(CHILD+2) == 0
    return [t, action, p.byte(BODY+23) & 127, p.byte(BODY+15) & 1, coordinate(p, CHILD, 5),
            coordinate(p, CHILD, 8), int(returned), int(action == 6 and p.byte(BODY+3) == 6), p.word(0x09D6)]


def ready(base, e, dx):
    p = fork(base)
    aim(p, e.x, e.y, e.x+dx, e.y, 0x50)
    place(p, BODY, e)
    p.put(SCENE, 3)
    for t in range(9):
        clear(p, t)
        p.run(0x00D1C1, limit=10000)
    if p.byte(CHILD+3) != 4 or p.byte(BODY+15) != 1:
        raise AssertionError("Did not receive the vertical flight marker")
    return p


def put_descent(p, u, h):
    """After the native quarter-pixel downward step the center is exactly (X+u,Y-h)."""
    p.put(CHILD+5, X+u, 2)
    p.put(CHILD+8, Y-h-1, 2)
    p.put(CHILD+7, 192)
    p.put(CHILD+28, 0, 2)


def geometry(base, event):
    p = ready(base, event, 64)
    p.d = CHILD
    rows = []
    for u in range(-16, 17):
        near = returned = 0
        for h in range(-1, 25):
            q = fork(p)
            put_descent(q, u, h)
            q.run(0x07AD04)
            reply = q.byte(CHILD+58)
            if (coordinate(q, CHILD, 5), coordinate(q, CHILD, 8)) != ((X+u)*256, (Y-h)*256):
                raise AssertionError((u, h, reply))
            if reply in (6, 8):
                near |= 1 << (h+1)
            if reply == 8:
                returned |= 1 << (h+1)
            if reply not in (2, 6, 8):
                raise AssertionError("Unexpected reply")
        rows.append([u+16, u, near, returned])
    return rows


def replay(prefix, start, end, mode="base"):
    p, rows = fork(prefix[0]), prefix[1].copy()
    for t in range(start, end+1):
        if t == 130 and mode == "lower":
            p.put(CHILD+8, p.word(CHILD+8)+1, 2)
        trace, _ = advance(p, 105+t)
        if mode == "clear" and 0x07AC79 in trace:
            p.put(CHILD+7, 0)
        draws = [pc for pc in trace if pc in (0x07A7A7, 0x07FF29)]
        if draws != ([0x07A7A7, 0x07FF29] if t in (2, 91) else [0x07FF29]) or trace.count(0x08CB42) != len(draws):
            raise AssertionError((t, draws))
        if not t:
            continue
        if p.byte(SCENE) != 3 or p.byte(CHILD+1) != 2:
            raise AssertionError("Unexpected weather or child phase")
        rows.append(toss_row(p, t))
    return p, rows


def room_seed(image):
    """Use the reset seed store with A16/X8 and a controlled 21-draw prefix."""
    p = Probe(image, db=6, m=16, ix=8)
    p.run(0x00809F, stop={0x0080A5})
    for _ in range(21):
        p.run(0x08CB42)
    return p.word(0x09D6)


def toss_samples(image):
    base = stage(image)
    events, controller, _ = markers(image)
    event = events[2]
    results = {(64, "edges"): geometry(base, event)}
    for dx in (64, -64):
        p = fork(base)
        aim(p, X, Y, X+dx, Y, room_seed(image))
        place(p, SMALL, controller)
        for t in range(105):
            advance(p, t)
        place(p, BODY, event)
        first = replay((p, []), 0, 42)
        second = replay(first, 43, 129)
        results[dx, "base"] = replay(second, 130, 179)[1]
        results[dx, "carry"] = results[dx, "base"]
        results[dx, "clear"] = replay(first, 43, 179, "clear")[1]
        results[dx, "lower"] = replay(second, 130, 179, "lower")[1]
    return results


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class CroakerTossTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.events, cls.weather, _ = markers(cls.image)

    def test_boot_draw_prefix_reaches_the_second_return_boundary_in_both_directions(self):
        self.assertEqual(room_seed(self.image), 0xEAF9)
        samples = toss_samples(self.image)
        for dx in (-64, 64):
            with self.subTest(dx=dx):
                rows = samples[dx, "base"]
                self.assertEqual(rows[0][-1], 0x1A07)
                self.assertEqual(rows[89][-1], 0x469C)
                self.assertEqual([r[0] for r in rows if r[1] == 2], [1, 90, 179])
                self.assertEqual([r[0] for i, r in enumerate(rows) if r[6] and not rows[i-1][6]], [42, 130])
                self.assertEqual([r[0] for i, r in enumerate(rows) if r[7] and not rows[i-1][7]], [43, 131])
                self.assertEqual([rows[t-1][5] for t in (42, 43, 92, 98, 130, 131)],
                                 [891*256+128, 900*256+128, 900*256+128, 896*256+32, 888*256+32, 900*256+32])
                self.assertEqual(samples[dx, "clear"][129][5:7], [887*256+160, 0])
                self.assertEqual(samples[dx, "lower"][129][5:7], [889*256+32, 1])
                self.assertEqual(samples[dx, "clear"][130][6:8], [1, 0])
        for index, u, near, returned in samples[64, "edges"]:
            self.assertEqual(index, u+16)
            self.assertEqual((near, returned), ((1 << 25)-2, (1 << 14)-2 if abs(u) <= 15 else 0))

    def test_first_flight_and_integer_copy_at_all_twelve_placements(self):
        b = stage(self.image)
        for e in self.events:
            for dx in (-64, 64):
                with self.subTest(marker=(e.x, e.y), dx=dx):
                    p = ready(b, e, dx)
                    for t in range(9, 44):
                        clear(p, t)
                        p.run(0x00D1C1, limit=10000)
                        self.assertEqual(p.byte(CHILD+58), 2 if t < 38 else 6 if t < 42 else 8)
                        if t == 42:
                            self.assertIn(0x07AD63, p.trace)
                            self.assertEqual(coordinate(p, CHILD, 8), (e.y-9)*256+128)
                    self.assertIn(0x07AC79, p.trace)
                    self.assertEqual(coordinate(p, CHILD, 8), e.y*256+128)
                    self.assertEqual(p.byte(BODY+3), 6)

    def test_child_defeat_then_two_rejected_draws_in_the_scheduled_scan(self):
        p = stage(self.image)
        aim(p, X, Y, 1352, 870, room_seed(self.image))
        place(p, SMALL, self.weather)
        for tick in range(105):
            advance(p, tick)
        place(p, BODY, self.events[2])
        for t in range(7):
            advance(p, 105+t)
        for hit in (False, True):
            q = fork(p)
            if not hit:
                q.put(0x09E0, 800, 2)
            admit_weapon(q, False)
            for t in range(7, 20):
                trace, _ = advance(q, 105+t)
                if t == 17:
                    self.assertEqual((q.byte(SHOT+10), point(q, SHOT)), (1, (1383, 862 if hit else 792)))
                    self.assertEqual((0x08DAC9 in trace, 0x07AC43 in trace), (hit, hit))
                    self.assertEqual((point(q, CHILD), q.byte(CHILD+39)), ((1416, 869), 128 if hit else 3))
                if t == 18:
                    self.assertEqual(q.byte(CHILD+58), 255 if hit else 2)
            self.assertEqual((q.byte(BODY+39), q.word(BODY+55), q.byte(CHILD)), (12, 0 if hit else CHILD, int(not hit)))
            self.assertEqual(q.word(0x09D6), 0x8FAE)
            draws = []
            q.trace = Watch(lambda pc: draws.append((q.y, q.word(0x09D6))) if pc == 0x07A7B2 else None)
            trace, _ = advance(q, 125)
            self.assertEqual(draws, [(5, 0xAF5D), (6, 0x0E6B), (9, 0x2B96)] if hit else [])
            self.assertEqual(q.byte(BODY+2), 8 if hit else 6)
            self.assertEqual(trace.count(0x07A7BE), 3 if hit else 0)

    def test_terrain_can_remove_the_child_in_either_wait(self):
        p = ready(stage(self.image), self.events[2], 64)
        for hit, gate in ((9, 0x07A861), (39, 0x07A885)):
            q = fork(p)
            for t in range(9, hit+2):
                clear(q, t)
                if t == hit:
                    # Inject material $40 under one pre-motion sample through a RAM lookup table.
                    x, y = point(q, CHILD)
                    self.assertEqual(material(q, x-4, y-1), 0)
                    q.put(0x09C2, 0x7F0000, 3)
                    for index in range(1024):
                        q.put(0x7F0000+index, 64)
                q.run(0x00D1C1, limit=8000)
                if t == hit:
                    self.assertIn(0x07AD23, q.trace)
                    self.assertEqual((point(q, CHILD), q.byte(CHILD+58)), ((x, y), 255))
            self.assertIn(gate, q.trace)
            self.assertEqual((q.word(BODY+55), q.byte(BODY+2)), (0, 2))

    def test_direct_return_before_six_leaves_the_first_wait_pending(self):
        p = ready(stage(self.image), self.events[2], 64)
        put_descent(p, 0, 12)
        for t in range(9, 101):
            clear(p, t)
            p.run(0x00D1C1, limit=8000)
            self.assertIn(0x07A855, p.trace)
            self.assertEqual((p.byte(BODY+2), p.byte(BODY+3), p.byte(CHILD+58)), (6, 2, 8))


if __name__ == "__main__":
    unittest.main()
