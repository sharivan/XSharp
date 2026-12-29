"""X2 USA. First Moth enemy columns, before their first actor dispatch."""
import os
import unittest

from annotated_routines import load_game
from test_x2_life_allocation import scene, scan


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class ActorPlacement(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def sweep(self, old, x, y, busy=0):
        p = scene(self.image)
        for address, value in ((0x1E7A, old), (0x1E5D, x), (0x1E7C, y), (0x1E60, y)):
            p.put(address, value, 2)
        for i in range(busy):
            p.put(0x0D18 + i * 64, 256 if i & 1 else 1, 2)
        work = scan(p)
        rows = []
        for i in range(busy, 15):
            slot = 0x0D18 + i * 64
            if p.byte(slot):
                self.assertEqual(1, p.word(slot))
                rows.append((i, p.word(slot + 10), p.word(slot + 5), p.word(slot + 8), p.word(slot + 12)))
        return work, scan(p), rows

    def test_first_link_height_edges_and_full_headers(self):
        self.assertEqual((646, 646, []), self.sweep(92, 95, 760))
        for y in (616, 905):
            self.assertEqual((2114, 2114, []), self.sweep(95, 96, y))
        for y in (617, 904, 760):
            self.assertEqual((3850, 2174, [(0, 17, 373, 872, 0xFA0C)]), self.sweep(95, 96, y))
        for busy in (1, 2, 14):
            self.assertEqual((3850 + 174 * busy, 2174, [(busy, 17, 373, 872, 0xFA0C)]),
                             self.sweep(93, 96, 760, busy))
        self.assertEqual((5448, 5448, []), self.sweep(93, 96, 760, 15))

    def test_two_owners_then_disk_boy_in_directory_order(self):
        for busy in (0, 1, 2):
            self.assertEqual((6140 + 348 * busy, 2614, [(busy, 17, 661, 864, 0xFA11),
                                                       (busy + 1, 17, 643, 880, 0xFA16)]),
                             self.sweep(381, 384, 760, busy))
        self.assertEqual((10000, 5888, [(14, 17, 661, 864, 0xFA11)]), self.sweep(381, 384, 760, 14))
        self.assertEqual((9162, 9162, []), self.sweep(381, 384, 760, 15))
        self.assertEqual((3850, 2174, [(0, 73, 720, 896, 0xFA1B)]), self.sweep(447, 449, 760))


if __name__ == "__main__":
    unittest.main()
