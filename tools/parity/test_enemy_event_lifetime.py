"""Event marker release and camera re-admission on the three USA cartridges."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_placements
from native_probe import Probe


class EnemyEventLifetime(unittest.TestCase):
    def check_release(self, game, d, release, retire):
        if not os.environ.get("XSHARP_TEST_ROM_" + game):
            self.skipTest("Requires the " + game + " USA image")
        image = load_game(game)
        for entry in (release, retire):
            for link in (0, 0xFA34):
                with self.subTest(game=game, entry=entry, link=link):
                    p = Probe(image, db=6, d=d)
                    for off in (0, 2, 14, 44):
                        p.put(d + off, 0x8181, 2)
                    p.put(d + 12, link, 2)
                    p.put(0x7EFA33, 0xCC01DD, 3)
                    p.put(0x7E0000, 0x55)
                    p.run(entry)
                    self.assertEqual((0, 0, 0, 0x8181), tuple(p.word(d+k) for k in (0, 2, 14, 44)))
                    self.assertEqual((0xDD, int(entry != release or not link), 0xCC),
                                     tuple(p.byte(0x7EFA33+k) for k in range(3)))
                    self.assertEqual(0x55, p.byte(0x7E0000))

    def test_x1_linked_and_local_releases(self):
        self.check_release("X1", 0xE68, 0x828387, 0x828398)

    def test_x2_linked_and_local_releases(self):
        self.check_release("X2", 0xD18, 0x00DB4B, 0x00DB5C)

    def test_x3_linked_and_local_releases(self):
        self.check_release("X3", 0xD18, 0x02D917, 0x02D928)

    @staticmethod
    def scan_column(p, event, marker):
        # Cross the left edge from the right. Hold camera Y steady so
        # the newly exposed column is the only opportunity to allocate.
        left = (event.x & ~31) + 31
        for a, v in [(0x1E7A, left+1), (0x1E5D, left),
                     (0x1E60, event.y-100), (0x1E7C, event.y-100)]:
            p.put(a, v, 2)
        p.run(0x00DC50, limit=1800)
        return [j for j in range(0xD18, 0x10D8, 64) if p.byte(j) and p.word(j+12) == marker]

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the X2 USA image")
    def test_blecker_consumes_only_its_own_row_until_the_next_stage_build(self):
        image = load_game("X2")
        stages = native_placements.decode_directory(image, native_placements.DIRECTORIES["X2"])
        rows = [(stage, e) for stage, (_, _, events) in enumerate(stages)
                for e in events if e.kind == 3 and e.selector == 0x37]
        self.assertEqual([(5, i) for i in (10, 13, 19, 23, 27, 28, 103, 104)],
                         [(stage, e.index) for stage, e in rows])
        for stage, e in rows:
            with self.subTest(index=e.index):
                p = Probe(image, db=6, d=0xD18)
                p.put(0x1FAD, stage)
                p.run(0x00DB8B, limit=20000)
                marker = 0xFA02 + 5*e.index
                status = 0x7E0000 + marker
                self.assertEqual((0, e.address & 0xFFFF), (p.byte(status), p.word(status+3)))
                j, = self.scan_column(p, e, marker)
                self.assertEqual((e.x, e.y, 0x37, 1),
                                 (p.word(j+5), p.word(j+8), p.byte(j+10), p.byte(status)))
                # Mode six (retirement) and four (destruction) both use
                # the actual actor dispatch table and release services.
                for mode, handler, flag in [(6, 0x03A7A4, 0), (4, 0x03A7A0, 1)]:
                    p.d = j
                    p.put(j+1, mode)
                    p.run(0x03A64B)
                    self.assertIn(handler, p.trace)
                    self.assertEqual((0, flag), (p.word(j), p.byte(status)))
                    p.put(0x1F57, 1)
                    self.assertEqual([] if flag else [j], self.scan_column(p, e, marker))
                    self.assertEqual(1, p.byte(status))

                # Ordinary consumed rows reset on the stage rebuild. The
                # separate $87 status is deliberately retained at $00:DC07.
                p.put(status + 5, 0x87)
                p.run(0x00DB8B, limit=20000)
                self.assertEqual((0, 0x87), (p.byte(status), p.byte(status+5)))
                self.assertEqual([j], self.scan_column(p, e, marker))


if __name__ == "__main__":
    unittest.main()
