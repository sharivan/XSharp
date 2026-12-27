"""X2 USA Croaker Hopper volleys, native projectile admission and the last 15 display visits."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Z
from test_x2_croaker_weather import BODY, CHILD, SCENE, SMALL, advance, aim, clear, fork, markers, place, stage, Watch
from test_x2_croaker_toss import ready
from test_x2_croaker_hop import coordinate, signed


SLOTS = tuple(range(0x1318, 0x1518, 64))
SPEEDS = ((195, 473), (425, 284), (512, 0))


def start(base, sign):
    p = fork(base)
    image = p.image
    events, controller, _ = markers(image)
    e = events[0]
    aim(p, e.x, e.y, e.x+sign*50, e.y)
    p.put(0x1E5D, 304+sign*64, 2)
    p.put(0x1E60, 752, 2)
    place(p, SMALL, controller)
    place(p, BODY, e)
    return p

CASES = tuple((sign, mask, fraction, bias) for sign in (-1, 1) for mask, fraction, bias in (
    (254, 0, 0), (254, 0, 1), (0, 1, 0), (16, 1, 0), (66, 1, 0), (146, 1, 0)))
FIELDS = "visit logic cues admitted free".split() + [
    f"{key}{i}" for i in range(3) for key in "vx vy x y timer alive draw".split()]


def vacancies(p):
    return sum(1 << i for i, slot in enumerate(SLOTS) if not p.word(slot))


def reserve(p, mask, fraction, start_slot=1):
    for i in range(start_slot, 8):
        slot = SLOTS[i]
        p.put(slot, 0 if mask & (1 << i) else 0x0200, 2)
        if fraction:
            p.put(slot+4, 16 + 16*i)
            p.put(slot+7, 240 - 16*i)


def prefix(p, bias):
    markers = []
    for t in range(87):
        trace, _ = advance(p, t+bias)
        if t < 4 or t >= 84:
            markers.append((p.word(BODY+2), p.byte(BODY+23) & 127, p.byte(BODY+15), p.byte(CHILD+60)))
        if 0x07A99B in trace:
            raise AssertionError("Early shot")
    return markers


def launch(p, direct=False):
    requests, reads, cues, widths = [], [], [], []

    def watch(pc):
        if pc == 0x07A9A0:
            widths.append((p.m, p.ix))
        if pc == 0x07A9A4:
            requests.append((p.x, p.y, p.m, p.ix, bool(p.p & Z)))
        if pc in (0x07A9B6, 0x07A9C3, 0x07A9CD):
            reads.append((pc, p.d, p.db, p.m, p.ix, p.x, p.y))
        if pc == 0x00851E:
            cues.append((p.a & 255, p.m, p.ix, p.y))

    p.trace = Watch(watch)
    if direct:
        p.d = BODY
        p.run(0x07A99B)
    else:
        p.run(0x00CEAB, stop={0x00CF10}, limit=17000)
    p.trace = list(p.trace)
    return requests, reads, cues, widths


def row(p, t, slots, count, draw):
    values = [t, p.byte(0x09CC), count, len(slots), vacancies(p)]
    for slot in slots:
        values.extend([signed(p.word(slot+26)), -signed(p.word(slot+28)), coordinate(p, slot, 5),
                       coordinate(p, slot, 8), p.byte(slot+55), int(bool(p.byte(slot))), draw.get(slot, -1)])
    return values + [-1] * (len(FIELDS) - len(values))


def flight(p, bias, second):
    clear(p, 87+bias)
    requests, reads, cues, widths = launch(p)
    slots = [s for s in SLOTS if p.byte(s) and p.byte(s+10) == 5]
    rows = [row(p, 87, slots, len(cues), {})]
    order = p.trace
    routes, frames = [], {}
    if second:
        p.trace = []
        p.run(0x00D008, limit=18000)
    for t in range(88, 225 if second else 185):
        clear(p, t+bias)
        draw = {}

        def watch(pc):
            if pc in (0x01CEA6, 0x01CEA5):
                draw[p.d] = int(pc == 0x01CEA6)
            if pc == 0x00851E and p.d == BODY:
                cues.append((p.a & 255, p.m, p.ix, p.y))

        p.trace = Watch(watch)
        if second:
            p.run(0x00CEAB, stop={0x00CF10}, limit=17000)
            if t > 184:
                slots = [s for s in SLOTS if p.byte(s) and p.byte(s+10) == 5]
        else:
            p.run(0x00D15A, limit=10000)
        rows.append(row(p, t, slots, len(cues), draw))
        routes.append(tuple(p.trace.count(pc) for pc in (0x01CE5A, 0x01CE85, 0x01CE8F, 0x01CEAA)))
        if t in (88, 89, 136, 137, 168, 169, 170, 183, 184, 221, 222, 223, 224):
            frames[t] = fork(p)
        if second:
            p.trace = []
            p.run(0x00D008, limit=18000)
    return rows, (order, requests, reads, cues, widths, routes, frames)


def volley_samples(image):
    base = stage(image)
    samples, details = {}, {}
    for sign in (-1, 1):
        for bias in (0, 1):
            p = start(base, sign)
            markers = prefix(p, bias)
            if vacancies(p) != 254 or p.byte(SLOTS[0]+10) != 25:
                raise AssertionError("Expected only the weather actor")
            for case in CASES:
                s, mask, fraction, b = case
                if (s, b) != (sign, bias):
                    continue
                q = fork(p)
                reserve(q, mask, fraction)
                samples[case], controls = flight(q, bias, mask == 254 and bias == 0)
                details[case] = (markers, *controls)
    return samples, details


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class CroakerVolleyTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def assert_launch(self, sign, mask, requests, reads, cues, widths):
        free = [i for i in range(8) if mask & (1 << i)][:3]
        self.assertEqual(widths, [(16, 16), (8, 16), (8, 16)])
        self.assertEqual(requests, [(SLOTS[free[i]] if i < len(free) else 0x1518,
                                     8-4*i, 8, 16, i < len(free)) for i in range(3)])
        pcs = (0x07A9B6, 0x07A9C3, 0x07A9CD) if sign < 0 else (0x07A9B6, 0x07A9CD)
        self.assertEqual(reads, [(pc, BODY, 6, 16, 16, SLOTS[index], 8-4*i)
                                 for i, index in enumerate(free) for pc in pcs])
        self.assertEqual(cues, [(46, 8, 8, 252)])
        return free

    def test_weather_admission_two_complete_releases_and_sparse_controls(self):
        samples, details = volley_samples(self.image)
        for case, rows in samples.items():
            with self.subTest(case=case):
                sign, mask, fraction, bias = case
                markers, order, requests, reads, cues, widths, routes, frames = details[case]
                self.assertEqual(markers, [(0, 20, 0, 0), (2, 20, 0, 255), (10, 20, 0, 0), (522, 20, 0, 1),
                                           (522, 25, 0, 1), (522, 26, 1, 1), (1034, 26, 0, 1)])
                self.assertLess(order.index(0x00D15A), order.index(0x00D1C1))
                self.assertLess(order.index(0x00D1C1), order.index(0x07A99B))
                self.assertNotIn(0x01CE56, order)
                free = self.assert_launch(sign, mask, requests, reads, cues[:1], widths)
                n = len(free)
                self.assertEqual(routes[:97], [(n, 0, 0, 0)] + [(0, n, n, 0)]*95 + [(0, n, n, n)])
                for i, index in enumerate(free):
                    slot = SLOTS[index]
                    q = frames[88]
                    self.assertEqual((q.word(slot), q.byte(slot+10), q.byte(slot+22), q.word(slot+32),
                                      q.byte(slot+38), q.byte(slot+39), q.byte(slot+48), q.byte(slot+55)),
                                     (257, 5, 28, 0xDE4E, 1, 255, 255, 96))
                    for t in (89, 168, 169, 170, 183):
                        self.assertEqual(frames[t].byte(slot+14), 129 if t <= 168 or not (t+bias) % 2 else 1)
                    self.assertEqual([frames[184].word(slot+off) for off in (0, 2, 14, 44)], [0]*4)
                for r in rows[:98]:
                    t = r[0]
                    vacancies = mask if t == 184 else mask - sum(1 << i for i in free)
                    self.assertEqual(r[1:5], [t+bias, 1, n, vacancies])
                    for j, i in enumerate(free):
                        vx, vy = SPEEDS[j]
                        moves = max(0, t-88)
                        draw = -1 if t < 89 or t == 184 else int(t <= 168 or not (t+bias) % 2)
                        self.assertEqual(r[5+7*j:12+7*j], [sign*vx, -vy,
                            432*256 + (16+16*i)*fraction + sign*moves*vx,
                            938*256 + (240-16*i)*fraction - moves*vy, 184-t if t > 87 else 0,
                            int(t < 184), draw])
                    self.assertEqual(r[5+7*n:], [-1]*(7*(3-n)))
                if mask != 254 or bias:
                    self.assertEqual((len(rows), len(cues)), (98, 1))
                    continue
                self.assertEqual((len(rows), cues), (138, [(46, 8, 8, 252)]*2))
                self.assertIn(0x07AA0F, frames[136].trace)
                self.assertEqual((frames[136].word(BODY+59), frames[137].byte(BODY+2)), (0xC4BB, 10))
                self.assertIn(0x07A998, frames[221].trace)
                self.assertIn(0x07A99B, frames[222].trace)
                self.assertEqual(routes[97:], [(0, 0, 0, 0)]*38 + [(3, 0, 0, 0), (0, 3, 3, 0)])
                for k, slot in enumerate(SLOTS[1:4]):
                    x, y = ((32*sign & 255, 160), (96*sign & 255, 128), (0, 0))[k]
                    for t in (184, 221, 222, 223):
                        self.assertEqual((frames[t].byte(slot+4), frames[t].byte(slot+7)), (x, y))
                    vx, vy = SPEEDS[k]
                    self.assertEqual(rows[-1][7+7*k:12+7*k],
                                     [432*256+x+sign*vx, 938*256+y-vy, 95, 1, 1])
                if sign > 0:
                    self.check_pause(frames)
                    self.check_cull(frames[88])

    def check_pause(self, frames):
        slot = SLOTS[1]
        for t in (168, 169):
            p = fork(frames[t])
            p.put(0x1F26, 1)
            p.put(0x1F27, 1)
            clear(p, t+1)
            p.run(0x00CEAB, stop={0x00CF10}, limit=17000)
            self.assertIn(0x00D17C, p.trace)
            self.assertIn(0x00D1E3, p.trace)
            self.assertNotIn(0x01CE56, p.trace)
            self.assertNotIn(0x07A653, p.trace)
            self.assertEqual(p.trace.count(0x00D193), 3 if t == 168 else 0)
            self.assertEqual((p.byte(slot+55), p.byte(slot+14)), (184-t, 129 if t == 168 else 1))
            p.put(0x1F26, 0)
            clear(p, t+2)
            p.run(0x00CEAB, stop={0x00CF10}, limit=17000)
            self.assertEqual((p.byte(slot+55), p.byte(slot+14)), (183-t, 129 if t == 168 else 1))

    def check_cull(self, initial):
        slot = SLOTS[1]
        for dx, dy, live in ((-65, 0, False), (-64, 0, True), (319, 0, True), (320, 0, False),
                             (0, -65, False), (0, -64, True), (0, 287, True), (0, 288, False)):
            p = fork(initial)
            p.put(0x1E5D, 432-dx, 2)
            p.put(0x1E60, 938-dy, 2)
            p.d = slot
            p.run(0x01CE56)
            self.assertEqual((p.byte(slot), p.byte(slot+55), p.byte(slot+14)), (int(live), 96-int(live), 0))
            self.assertEqual((0x00D9AF in p.trace, 0x08D752 in p.trace, 0x01CEA6 in p.trace), (live,)*3)
            self.assertEqual(coordinate(p, slot, 5), 432*256 + 195*int(live))

    def test_all_vacancy_masks_and_nonzero_high_byte_control(self):
        p = start(stage(self.image), 1)
        prefix(p, 0)
        for mask in range(256):
            with self.subTest(mask=mask):
                q = fork(p)
                reserve(q, mask, 1, start_slot=0)
                slots = self.assert_launch(1, mask, *launch(q, direct=True))
                self.assertEqual(vacancies(q), mask - sum(1 << i for i in slots))
                self.assertEqual(q.byte(BODY+3), 6)
                for i, slot in enumerate(SLOTS):
                    if i in slots:
                        self.assertEqual((q.word(slot), q.byte(slot+10)), (1, 5))
                        self.assertEqual((q.word(slot+26), q.word(slot+28)), SPEEDS[slots.index(i)])
                    else:
                        self.assertEqual(q.word(slot), 0 if mask & (1 << i) else 512)
                    self.assertEqual((q.byte(slot+4), q.byte(slot+7)), (16+16*i, 240-16*i))

    def test_unpaired_pose_after_child_loss(self):
        # A controlled material-64 sample retires the companion. Select weather 1 at the next decision.
        p = ready(stage(self.image), markers(self.image)[0][2], 64)
        p.put(0x09C2, 0x7F0000, 3)
        for i in range(1024):
            p.put(0x7F0000+i, 64)
        p.put(SCENE, 1)
        for t in range(9, 146):
            clear(p, t)
            p.run(0x00D1C1, limit=8000)
            if t == 12:
                self.assertEqual((p.word(BODY+55), p.byte(BODY+63), p.byte(BODY+23) & 127), (0, 0, 3))
                self.assertNotIn(0x07A982, p.trace)
            if t == 94:
                self.assertEqual((p.byte(BODY+23) & 127, p.byte(BODY+15)), (18, 1))
            self.assertEqual(0x07A99B in p.trace, t == 96)
        self.assertIn(0x07AA0F, p.trace)
        self.assertEqual([p.byte(slot+10) for slot in SLOTS[:3]], [5, 5, 5])


if __name__ == "__main__":
    unittest.main()
