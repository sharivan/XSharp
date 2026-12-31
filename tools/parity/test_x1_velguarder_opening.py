"""Regression gates for B353 on the private project image."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_velguarder_opening as probe


class Scope(unittest.TestCase):
    def test_isolated_paths_and_descriptor_offsets(self):
        self.assertEqual(probe.DEST.name, "b353-velguarder-opening.md")
        self.assertEqual([probe.asm.offset(a) for a in (0x85A576, 0x86CD11, 0x86CD1B)],
                         [0x2A576, 0x34D11, 0x34D1B])
        self.assertEqual(probe.READY, (1, 1, 7, 2))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 to the approved image")
class Velguarder(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = probe.asm.load_game("X1")
        cls.result = probe.describe(cls.image)
        cls.clocks, cls.blocked, cls.hits, _, cls.saves = cls.result

    def test_two_pools_retry_and_release(self):
        self.assertEqual(self.blocked,
                         [(0x0602, 1, 0, 0)] + [(4, 0, 0x1CE8, 0)] * 3 + [(0x204, 0, 0x1CE8, 0x11E8)])
        self.assertEqual(self.saves[109].word(probe.ROOT + 12), 0x1928)
        self.assertEqual(self.saves[110].word(probe.ROOT + 32), 0x0EA8)

    def test_dog_counts_its_first_visit(self):
        dog = probe.CHILD
        self.assertEqual([self.saves[t].byte(dog + 53) for t in (110, 124, 125)], [15, 1, 0])
        p = self.saves[125]
        self.assertEqual((p.word(dog + 1), p.word(dog + 32), p.byte(dog + 38), p.byte(dog + 39)),
                         (2, 0xCD11, 6, 32))
        self.assertEqual([probe.signed(self.saves[t].word(dog + 8)) for t in (110, 124, 125, 200, 215)],
                         [-1, 31, 47, 191, 191])

    def test_prompt_sign_and_launch(self):
        for value in (0, 1, 127, 128, 255):
            p = probe.fork(self.saves[200])
            p.put(0x1F2C, value)
            probe.sigma._step(p, 201)
            self.assertEqual((p.byte(probe.ROOT + 2), p.byte(probe.ROOT + 51)),
                             (6, 14) if value < 128 else (4, 0))
        self.assertEqual(self.saves[215].byte(0xBAA), 30)
        self.assertEqual(self.saves[361].byte(0xBAA), 0)

    def test_slot_order_and_odd_clock(self):
        self.assertEqual(self.clocks, [
            (0xE68, 0xEA8, 0, 110, 125, 215, 215, 296, 297, 359, 361, 362),
            (0xEA8, 0xE68, 0, 111, 126, 215, 216, 297, 299, 361, 363, 364),
            (0xE68, 0xEA8, 1, 110, 125, 216, 216, 297, 299, 361, 363, 364),
            (0xE68, 0xEA8, 2, 110, 125, 217, 217, 298, 299, 361, 363, 364)])

    def test_terminal_marker_precedes_source(self):
        before, after = self.saves[295], self.saves[296]
        dog = probe.CHILD
        self.assertEqual((before.byte(dog + 15), before.byte(dog + 39), before.word(0x1F0E)), (128, 32, 0))
        self.assertEqual((after.byte(dog + 15), after.byte(dog + 39), after.word(0x1F0E)), (0, 0, dog))
        self.assertEqual([(self.saves[t].byte(dog + 39), self.saves[t].byte(dog + 1))
                          for t in (359, 360, 361)], [(160, 2), (160, 2), (160, 4)])

    def test_shots_at_the_first_possible_scan(self):
        self.assertEqual(len(self.hits), 26)
        for selector, hp in enumerate((159, 158, 157, 157)):
            shots = [h for h in self.hits if h.selector == selector]
            edge = 25 if selector else 20
            self.assertEqual(sorted(h.dx for h in shots if h.hit), [-edge, 0, edge])
            for shot in shots:
                if shot.t == 361:
                    self.assertEqual(shot[4:], (False, 160, 0, 0, 0))
                elif not shot.hit:
                    self.assertEqual(shot[5:], (32, 0, 2, 255))
                else:
                    self.assertEqual(shot[5:], (hp, 12, 0, 33) if selector >= 2 else (hp, 0, 2, 23))

    def test_regeneration(self):
        self.assertEqual(probe.DEST.read_text(encoding="utf-8"), probe.render(self.image, self.result))


if __name__ == "__main__":
    unittest.main()
