"""X2 USA terrain bounds and fresh Jump under a stopped field."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_slidame_ceiling import parked, state
from test_x2_slidame_closed import start_drop
from test_x2_slidame_contact import PLAYER, fork
from test_x2_slidame_exit import CLOCK, RISE, encounter, visit
from test_x2_slidame_kick import falling, update
from test_x2_slidame_pressure import markers, point


def materials(machine, x, y):
    """All map cells in the standing probe rectangle, including head and feet."""
    table = machine.word(0x09C2) | machine.byte(0x09C4) << 16
    result = set()
    for u in range((x - 6) & ~15, x + 7, 16):
        for v in range((y - 18) & ~15, y + 17, 16):
            page = machine.byte(0x7EE800 + 32 * (v >> 8) + (u >> 8))
            tile = machine.word(0x7E2800 + 512 * page + 32 * (v >> 4 & 15) + 2 * (u >> 4 & 15))
            result.add(machine.byte(table + tile) & 63)
    return result


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SlidameReachability(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.placements = markers(cls.image)

    def test_uninterrupted_neutral_approach_reaches_the_crush_before_parking(self):
        for variant, dx, dy, last in ((0, 0, 63, 290), (1, -40, 15, 339), (2, -40, 31, 360)):
            placement = self.placements[variant]
            _, marker = placement
            p = encounter(self.image, placement)
            x, y = marker.x + dx, marker.y + dy
            self.assertEqual(materials(p, x, y), {0})
            falling(p, x, 0)
            p.put(PLAYER + 8, y, 2)
            p.put(PLAYER + 0x24, y, 2)
            p.put(PLAYER + 0x2F, 8)
            p.put(0x1E68, marker.x + 128, 2)
            p.put(0x1E6C, marker.y + 112, 2)
            p.put(0x1E60, marker.y - 112, 2)
            for tick in range(last + 1):
                for addr in (0x09D3, 0xA4, 0xA5, 0xA6, 0xA7, *range(0xE8, 0xEE), 0x1F38):
                    p.put(addr, 0)
                p.put(0x09CC, (tick + CLOCK[variant]) & 255)
                p.put(PLAYER + 0x37, 0, 2)
                p.put(PLAYER + 0x3B, 0, 2)
                p.run(0x00CE73, limit=90000)
                self.assertEqual(point(p, PLAYER)[1], y)
                self.assertEqual(p.byte(PLAYER + 0x27), 0x80 if tick == last else 16)
            self.assertEqual(point(p, PLAYER)[0], marker.x)
            self.assertEqual(p.byte(PLAYER + 0x2C), 0x83)
            self.assertIn(0x08DBE4, p.trace)

    def check_delayed_edge(self, seated, contact):
        for wait in range(1, 8):
            update(seated, False, False)
            q = fork(seated)
            update(q, True, True)
            if wait == 3:
                # The landing timer expired before Jump. The held input
                # has no fresh edge when the idle action runs next.
                self.assertEqual(state(q), (*contact, -704, 0, 0x8B))
                self.assertNotIn(0x08B9C8, q.trace)
                update(q, True, False)
                self.assertEqual(state(q), (*contact, 0, 0, 0x8B))
                continue
            if wait < 3:
                self.assertIn(0x0899B9, q.trace)
                self.assertNotIn(0x08D5B5, q.trace)
            else:
                self.assertIn(0x08D5B5, q.trace)
                self.assertIn(0x0896F8, q.trace)
            self.assertEqual(state(q), (*contact, 1363, 6, 0x8B))
            update(q, True, False)
            self.assertEqual(state(q), (*contact, 1363, 8, 0x8B))

    def test_land_accepts_an_edge_before_the_head_check(self):
        placement = self.placements[1]
        _, marker = placement
        p = parked(self.image, placement, 1)
        self.assertEqual(materials(p, marker.x, marker.y + 24), {0, 0x3B})
        # $08:BA25 requests ordinary falling with +$2F = 8. Leaving
        # this unset in a synthetic drop enables a six-pixel lookahead.
        p.put(PLAYER + 0x2F, 8)
        for dy, count, fraction in ((0, 11, 128), (7, 8, 0), (11, 6, 64), (13, 5, 192), (14, 4, 128), (15, 3, 128)):
            with self.subTest(dy=dy):
                self.assertEqual(materials(p, marker.x, marker.y + dy), {0})
                q = start_drop(p, marker, 0, marker.y + dy, marker.y - 112)
                for _ in range(1, count):
                    self.assertEqual(q.byte(PLAYER + 0x2F), 8)
                    self.assertFalse(q.byte(PLAYER + 0x2B) & 4)
                    update(q, False, False)
                self.assertIn(0x08D261, q.trace)
                self.assertEqual((q.byte(PLAYER + 0x2F), q.byte(PLAYER + 0x2B)), (0, 4))
                contact = (1408, 3759, 0, fraction)
                self.assertEqual(state(q), (*contact, -count * 64, 8, 0x8B))

                if dy == 0:
                    self.check_delayed_edge(fork(q), contact)
                for held in (True, False):
                    neutral = fork(q)
                    for _ in range(3):
                        update(neutral, held, False)
                        self.assertEqual(state(neutral), (*contact, -count * 64, 10, 0x8B))
                update(q, True, True)
                for pc in (0x0898DC, 0x08BA31, 0x0899B9, 0x08B9C8):
                    self.assertIn(pc, q.trace)
                self.assertEqual(state(q), (*contact, 1363, 6, 0x8B))
                update(q, True, False)
                self.assertIn(0x089856, q.trace)
                self.assertIn(0x08BA25, q.trace)
                self.assertEqual(state(q), (*contact, 1363, 8, 0x8B))
                update(q, True, False)
                self.assertEqual(state(q), (1408, 3759, 0, (fraction + 64) & 255, -64, 8, 0x8B))

        p.put(PLAYER + 0x2F, 0)
        for dy in (9, 10):
            q = start_drop(p, marker, 0, marker.y + dy, marker.y - 112)
            self.assertEqual(bool(q.byte(PLAYER + 0x2B) & 4), dy == 10)

    def test_rewritten_foreground_excludes_deep_overlap_and_leaves_a_narrow_column(self):
        for variant, rewrite, lane in ((0, 307, []), (2, 345, [918, 919, 920, 921])):
            placement = self.placements[variant]
            _, marker = placement
            p = encounter(self.image, placement)
            x, y = marker.x - 8, marker.y - 147
            self.assertEqual(materials(p, x, y), {0})
            for tick in range(RISE[variant] + 215):
                _, maps = visit(p, CLOCK[variant] + tick)
                if maps:
                    self.assertEqual(materials(p, x, y), {0x3B} if tick >= rewrite else {0})
            self.assertEqual(materials(p, x, y), {0x3B})
            clear = [u for u in range(marker.x - 64, marker.x + 65) if materials(p, u, y) == {0}]
            self.assertEqual(clear, lane)
            p.put(PLAYER + 0x2F, 8)
            for u in clear:
                q = start_drop(p, marker, u - marker.x, y, marker.y - 112)
                self.assertEqual(state(q), (918, 2777, 0, 64, -64, 8, 0x85 if u == 921 else 0x87))
                for tick, sample in enumerate(((2773, 64, 1363, 0x87), (2767, 45, 1299, 0x84), (2762, 90, 1235, 0))):
                    update(q, True, tick == 0)
                    row, fraction, upward, contact = sample
                    self.assertEqual(state(q), (918, row, 0, fraction, upward, 6, contact))


if __name__ == "__main__":
    unittest.main()
