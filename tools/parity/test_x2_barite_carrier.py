"""B51 companion. Motion and support on X2 USA's type 3 $2C carrier.

Each case starts at a real placement. The camera follows the previous position
to keep drawing eligible. Only the carrier gets a turn after initialization.
The rider does not run a separate physics pass. This is not a gameplay trace.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from native_probe import M, X
from test_x2_strike_receivers import BODY, PLAYER, _scan, admit, clear, foreground, fork, load_game, placements, point


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the approved X2 USA image")
class BariteCarrier(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.stages = placements.decode_directory(cls.image, placements.DIRECTORIES["X2"])
        cls.rooms = {}

    def start(self, stage, index, height=40):
        if stage not in self.rooms:
            base = foreground(self.image, stage)
            base.run(0x00CE41, limit=1400)
            base.put(0x7F5E, 0)
            self.rooms[stage] = base
        p = fork(self.rooms[stage])
        event = self.stages[stage][2][index]
        self.assertEqual((event.kind, event.selector), (3, 0x2C))
        admit(p, event, event.x, event.y - height)
        _scan(p, 0, -1)
        self.assertEqual((p.word(BODY + 0x35), p.word(BODY + 0x1E)), (event.y, 4))
        p.put(PLAYER + 4, 0x55)
        p.put(PLAYER + 7, 0x9E)
        return p

    def step(self, p, tick, supported=True):
        before = point(p, BODY)
        clear(p, tick)
        p.d = BODY
        p.put(0x1E5D, before[0] - 128, 2)
        p.put(0x1E60, before[1] - 128, 2)
        p.run(0x00D211, limit=5000)
        self.assertEqual((p.word(BODY + 0x22), p.word(BODY + 0x24)), before)
        self.assertEqual((0x07DDF7 in p.trace, 0x08CD2E in p.trace), (supported, supported))
        if supported:
            self.assertEqual(p.byte(BODY + 0x2C), 0x81)
            x, y = point(p, BODY)
            self.assertEqual(point(p, PLAYER), (x, y - 40), tick)
            self.assertEqual((p.byte(PLAYER + 4), p.byte(PLAYER + 7)), (0x55, 0x9E), tick)

    def test_contact_decides_transport_before_ascent_with_both_index_widths(self):
        p = self.start(9, 78)
        for tick in range(1, 12):
            self.step(p, tick)
            mask = M if tick == 8 else M | X
            for pc in (0x07DDF7, 0x08CD2E, 0x07DDFB):
                self.assertIn((pc, mask), p.executed)
            self.assertIn((0x08CD46, mask & X), p.executed)
            self.assertEqual(p.trace.count(0x07DDC9), int(tick == 8))
            self.assertLess(p.trace.index(0x07DCAE), p.trace.index(0x07DCD6))
            self.assertLess(p.trace.index(0x07DCD6), p.trace.index(0x07DDF7))
            self.assertLess(p.trace.index(0x08CD46), p.trace.index(0x07DCBE))
        # The integer handoff on tick 11 follows nine changes only to +$07.
        self.assertEqual(point(p, PLAYER), (1912, 1254))
        other = self.start(9, 78, 60)
        self.step(other, 1, supported=False)
        self.assertEqual((other.byte(BODY + 0x2C), point(other, PLAYER)), (128, (1912, 1236)))

    def test_each_vertical_wait_through_both_zero_crossings(self):
        # $06:CD80 is indexed by the low six bits. $04 is a word-sized wait.
        for stage, index, parameter, duration in (
                (9, 78, 0, 16), (2, 24, 1, 32), (3, 40, 2, 48), (2, 26, 3, 64), (10, 39, 4, 480)):
            with self.subTest(stage=stage, index=index):
                p = self.start(stage, index)
                self.assertEqual(p.byte(BODY + 11), parameter)
                start = p.word(BODY + 8)
                rows = []
                for t in range(1, 258 + 2 * duration):
                    phase = p.byte(BODY + 2)
                    self.step(p, t)
                    if phase != p.byte(BODY + 2):
                        rows.append((t, p.byte(BODY + 2), p.word(BODY + 0x33),
                                     p.word(BODY + 0x1C), p.word(BODY + 8) - start, p.byte(BODY + 7)))
                    if phase in (2, 8):
                        self.assertEqual(0x00DA02 in p.trace, p.word(BODY + 0x33) != 0)
                        self.assertIn((0x07DE9B, X), p.executed)
                n = duration
                self.assertEqual(rows, [
                    (65, 2, n, 256, -34, 124),
                    (65 + n, 4, 0, 256, -33 - n, 124),
                    (130 + n, 6, 0, 65532, -64 - n, 0),
                    (193 + n, 8, n, 65280, -32 - n, 124),
                    (193 + 2*n, 10, 0, 65280, -33, 124),
                    (257 + 2*n, 0, 0, 0, 0, 252),
                ])
                # The second departure retains the fraction left behind by the integer restore.
                self.step(p, 258 + 2*n)
                self.assertEqual((p.word(BODY + 8), p.byte(BODY + 7)), (start, 248))

    def test_horizontal_direction_flips_after_the_last_quarter_step(self):
        p = self.start(10, 34)
        self.assertEqual((p.byte(BODY + 11), p.byte(BODY + 2)), (32, 12))
        for t in range(1, 769):
            self.step(p, t)
            delta = min(t, 768 - t)
            self.assertEqual((p.word(BODY + 5), p.byte(BODY + 4), p.word(BODY + 8)),
                             (1448 + delta // 4, delta % 4 * 64, 809))
            self.assertEqual((p.byte(BODY + 2), p.byte(BODY + 3), p.word(BODY + 0x33)),
                             (14 if 384 <= t < 768 else 12, int(t % 384 != 0), (-t) % 384))
            self.assertEqual(p.word(BODY + 0x1A), 64 if t <= 384 else 0xFFC0)
            self.assertIn(0x00D9E3, p.trace)


if __name__ == "__main__":
    unittest.main()
