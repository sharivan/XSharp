"""X3 USA $04:E054 to $3F:EFBB, including slot pressure and the falling-rock scan."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from test_x3_bank01_pickups import foreground
from test_x3_victoroid_drop import _weapon


CAB, X, SEED = 0x0D18, 0x09D8, 0x09D6
SOURCE, ROCK = 0x1318, 0x1358
SHAFTS = ((1152, 1696), (3712, 1184))


def step(p, base):
    p.d = base
    for obj in (base, X):
        p.put(obj + 0x22, p.word(obj + 5), 2)
        p.put(obj + 0x24, p.word(obj + 8), 2)
    p.run(0x04E054 if base == CAB else 0x3FEFBB, limit=50000)


def pos(p, obj):
    return p.word(obj + 5), p.word(obj + 8)


def pieces(p):
    return [(p.byte(t + 10), p.byte(t + 11), p.byte(t + 17), p.byte(t + 18), pos(p, t))
            for t in range(0x1818, 0x1D18, 32) if p.byte(t)]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3VileRocks(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def placed(self, shaft=0, power=0x40):
        p = foreground(self.image, 9, 9)
        x, y = SHAFTS[shaft]
        for at, value in ((CAB, 1), (CAB + 10, 0x31), (CAB + 11, shaft), (CAB + 17, 0x2B), (CAB + 22, 0x72),
                          (X, 1), (X + 39, 32), (X + 1, 2), (0x1FC0, power)):
            p.put(at, value)
        for at, value in ((CAB + 5, x - 48), (CAB + 8, y), (0x1E5D, x - 128), (0x1E60, y - 360),
                          (X + 5, x), (X + 8, y - 202), (X + 16, 0x62FF), (X + 32, 0xB404), (SEED, 0x1234)):
            p.put(at, value, 2)
        return p

    def falling(self):
        p = self.placed()
        step(p, CAB)
        step(p, SOURCE)
        step(p, SOURCE)
        self.assertEqual((0xA30D, 90, (1130, 1366), CAB),
                         (p.word(SEED), p.byte(SOURCE + 52), pos(p, ROCK), p.word(ROCK + 62)))
        step(p, ROCK)
        self.assertEqual((2, 2, 0, 0x16, 1, 0x29, 4, 0x7F, 0x85, 1, 3, 3),
                         tuple(p.byte(ROCK + i) for i in (1, 2, 14, 10, 11, 17, 18, 22, 23, 38, 39, 40)))
        self.assertEqual((0xE9F6, 0, 0xFC00, 0xD3BB, (1130, 1366)),
                         (p.word(SEED), p.word(ROCK + 26), p.word(ROCK + 28), p.word(ROCK + 32), pos(p, ROCK)))
        return p

    def test_generator_placement_is_independent_of_power(self):
        for i, center in enumerate(SHAFTS):
            for power in (0, 0x40):
                p = self.placed(i, power)
                step(p, CAB)
                self.assertEqual((center, 0 if power else 6, center, 0x16, CAB),
                                 (pos(p, CAB), p.byte(CAB + 2), pos(p, SOURCE),
                                  p.word(SOURCE + 10), p.word(SOURCE + 62)))
                step(p, SOURCE)
                self.assertEqual((0x41, 2, 1, 1), tuple(p.byte(SOURCE + k) for k in (0, 1, 40, 52)))
                step(p, SOURCE)
                self.assertEqual((center[0] - 22, center[1] - 330), pos(p, ROCK))

    def test_gate_and_exhausted_requests(self):
        p = self.placed()
        full = deepcopy(p)
        for t in range(SOURCE, 0x1518, 64):
            full.put(t, 1)
        step(full, CAB)
        full.put(SOURCE, 0)
        step(full, CAB)
        self.assertEqual(0, full.word(SOURCE))
        step(p, CAB)
        step(p, SOURCE)
        for dx, dy, success in ((-81, 96, False), (-80, 96, True), (79, 671, True),
                                (80, 671, False), (0, 95, False), (0, 672, False)):
            q = deepcopy(p)
            q.put(X + 5, 1152 + dx, 2)
            q.put(X + 8, 1696 - dy, 2)
            q.put(CAB + 8, 1600, 2)
            step(q, SOURCE)
            self.assertEqual((90, 0xA30D, (1130, 1568 - dy)) if success else (1, 0x1234, (0, 0)),
                             (q.byte(SOURCE + 52), q.word(SEED), pos(q, ROCK)), (dx, dy))
        for t in range(ROCK, 0x1518, 64):
            p.put(t, 1)
        step(p, SOURCE)
        self.assertEqual((60, 0x366A), (p.byte(SOURCE + 52), p.word(SEED)))

    def test_next_launch_and_quiet_exit(self):
        p = self.falling()
        for i in range(1, 58):
            step(p, ROCK)
            self.assertEqual((2, 0x81, (1130, 1366 + 4 * i), 0xFC00),
                             (p.byte(ROCK + 1), p.byte(ROCK + 14), pos(p, ROCK), p.word(ROCK + 28)))
        step(p, ROCK)
        self.assertEqual((0x0404, (1130, 1594)), (p.word(ROCK + 1), pos(p, ROCK)))
        step(p, ROCK)
        self.assertEqual((0, []), (p.word(ROCK), pieces(p)))
        for t in range(1, 90):
            step(p, SOURCE)
            self.assertEqual((90 - t, 0xE9F6), (p.byte(SOURCE + 52), p.word(SEED)))
        step(p, SOURCE)
        self.assertEqual((45, 0x39EC, (1143, 1366)), (p.byte(SOURCE + 52), p.word(SEED), pos(p, ROCK)))

    def test_deck_player_and_terrain(self):
        p = self.falling()
        for dx, dy, hit in ((47, 2, True), (-47, -2, True), (48, 0, False),
                            (-48, 0, False), (0, 3, False), (0, -3, False)):
            q = deepcopy(p)
            q.put(CAB + 5, 1130 + dx, 2)
            q.put(CAB + 8, 1370 + 48 + dy, 2)
            step(q, ROCK)
            self.assertEqual((4 if hit else 2, (1130, 1370), []), (q.byte(ROCK + 1), pos(q, ROCK), pieces(q)))
            if hit:
                step(q, ROCK)
                self.assertEqual([(0x2B, k, 0x29, 2, (1130, 1370)) for k in (2, 3, 6, 7)], pieces(q))
        for x, steps, y, flags, hp in ((1143, 27, 1474, 0, 0x9F), (1182, 28, 1479, 4, 32)):
            q = deepcopy(p)
            q.put(ROCK + 5, x, 2)
            for _ in range(steps):
                self.assertEqual(2, q.byte(ROCK + 1))
                step(q, ROCK)
            self.assertEqual((4, (x, y), flags, hp),
                             (q.byte(ROCK + 1), pos(q, ROCK), q.byte(ROCK + 43), q.byte(X + 39)))

    def test_same_pellet_geometry_across_all_38_columns(self):
        p = self.falling()
        for column in range(38):
            q = deepcopy(p)
            _weapon(q, ROCK, column)
            step(q, ROCK)
            if column in (8, 12, 21):
                self.assertEqual((10 if column == 8 else 2, 0, 3),
                                 (q.byte(ROCK + 1), q.byte(ROCK + 3), q.byte(ROCK + 39)), column)
                continue
            self.assertEqual((4, 0, 1, 0x81 if column == 14 else 0x80),
                             tuple(q.byte(ROCK + i) for i in (1, 2, 3, 39)), column)
            step(q, ROCK)
            self.assertEqual([(0x2B, k) for k in (2, 3, 6, 7)] + [(2, 5)],
                             [item[:2] for item in pieces(q)], column)


if __name__ == "__main__":
    unittest.main()
