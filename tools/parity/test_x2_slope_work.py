"""X2 USA. Isolate $00:CF1A with a dash descriptor and a three-pixel step."""
import os
import unittest

from annotated_routines import load_game
from native_probe import Probe
from test_x2_airborne_buster_work import PlayerTrace, cost
import test_x2_bank08_player as player
from test_x2_bank08_spikes import prepare


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the supplied X2 USA image")
class FloorWork(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def sweep(self, x, y, cells):
        p = Probe(self.image, db=6)
        prepare(p, x, y, x - 3, y, 0, 0)
        p.put(0x09E9, 0x62)
        p.put(0x1F2E, 0x80)
        p.put(0x09F8, 0xB045, 2)
        player.X2Bank08Player.terrain(p, cells)
        p.trace = PlayerTrace(p)
        p.run(0x00CF1A, stop={0x00CF1E}, limit=12000)
        ops = p.trace
        work = sum(cost(*op, after) for op, after in zip(ops.operations, ops[1:] + [0]))
        self.assertEqual(x, p.word(0x09DD))
        return work, p.word(0x09E0), p.byte(0x0A03)

    def test_only_the_center_can_land_even_when_the_edge_is_inside_the_slope(self):
        hit = (16738, 16768, 16672, 16620, 16828, 16828, 16828, 16806, 16758, 16758, 16758, 16736)
        miss = (23652, 23682, 23568, 23538, 23872, 23872, 23872, 23806, 23848, 23848, 23848, 23782)
        side = (23806, 23806, 23788, 23788, 23874, 23874, 23874, 23852, 23874, 23874, 23874, 23852)
        y = (151, 143, 151, 143, 155, 151, 147, 143, 155, 151, 147, 143)
        for i, (contact, above, edge, height) in enumerate(zip(hit, miss, side, y)):
            tile = i + 1
            x = 143 if tile <= 2 or 5 <= tile <= 8 else 128
            with self.subTest(tile=tile):
                floor = [(column, 160, tile) for column in (112, 128, 144)]
                self.assertEqual((contact, height, 4), self.sweep(x, 153, floor))
                self.assertEqual((above, 138, 0), self.sweep(271 - x, 138, floor))
                self.assertEqual((edge, 153, 0), self.sweep(128, 153, [(122, 160, tile)]))
                self.assertEqual((edge, 153, 0), self.sweep(143, 153, [(149, 160, tile)]))
                for support in (0x39, 0x3A):
                    cells = [(x, 160, tile), (x, 176, support)]
                    self.assertEqual((contact + 3958, height, 4), self.sweep(x, 154, cells))


if __name__ == "__main__":
    unittest.main()
