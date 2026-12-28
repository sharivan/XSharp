"""Exercise the sole X3 USA stage 06 $2A receiver and both sides of its transfer."""
import os
from pathlib import Path
import struct
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from test_x3_bank01_pickups import foreground

BODY = 0x0D18
GUN = 0x10D8
DISPATCH = 0x07EE88


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class CrawfishControlUnit(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def placed(self):
        p = foreground(self.image, 6, 6)
        p.d = BODY
        p.put(0x09FF, 16)
        for address, value in ((0x1E5D, 5376), (0x1E60, 2560), (0x1E66, 5376), (0x1E68, 5376),
                               (0x1E6E, 5376), (0x1E70, 5376), (0x09DD, 5466), (0x09E0, 2735),
                               (BODY+5, 5608), (BODY+8, 2688)):
            p.put(address, value, 2)
        p.put(BODY, 1)
        p.put(BODY+10, 0x2A)
        p.run(DISPATCH)
        self.assertEqual((2, 12, 16, 2, 1, 16), tuple(p.byte(BODY+i) for i in (1, 18, 39, 40, 52, 53)))
        self.assertEqual(0xC3A5, p.word(BODY+32))
        self.assertEqual((0, 0, 24, 48), tuple(asm.read(self.image, 0x06C3A5, 4)))
        return p

    def test_all_closed_edges_and_lethal_entry(self):
        p = self.placed()
        for x in (-29, -28, 0, 28, 29):
            for y in (-53, -52, 0, 52, 53):
                with self.subTest(x=x, y=y):
                    p.put(BODY+39, 16)
                    for address in range(GUN, GUN+64):
                        p.put(address, 0)
                    for offset, value in ((0, 1), (1, 2), (14, 0x81)):
                        p.put(GUN+offset, value)
                    for offset, value in ((5, 5608+x), (8, 2688+y), (32, 0xB7FB),
                                          (34, 5602+x), (36, 2688+y)):
                        p.put(GUN+offset, value, 2)
                    p.run(DISPATCH)
                    self.assertEqual(0x8D if abs(x) <= 28 and abs(y) <= 52 else 16, p.byte(BODY+39))
                    self.assertEqual(2, p.byte(BODY+1))
        p.put(BODY+39, 3)
        p.put(GUN+5, 5608, 2)
        p.put(GUN+8, 2688, 2)
        p.run(DISPATCH)
        self.assertEqual((4, 0, 128, 0), (p.byte(BODY+1), p.byte(BODY+2), p.byte(BODY+39), p.byte(0x1F1D)))

    def test_effects_two_batches_of_cells_bound_pairs_and_fade(self):
        p = self.placed()
        p.put(BODY+1, 4)
        p.put(BODY+39, 128)
        # No player dispatcher in this test. The initial fraction must survive all writes.
        p.put(0x09DC, 255)
        for slot in range(GUN, 0x1318, 64):
            p.put(slot, 1)
        for n, identity in enumerate((1, 7, 4, 0x20, 0x21, 0x30)):
            p.put(0x0B48+64*n, 1)
            p.put(0x0B48+64*n+10, identity)
        self.assertEqual([(x, y) for x in (5656, 5640, 5576, 5592, 5608, 5624)
                          for y in (2712, 2728, 2744) if x != 5576 or y == 2744],
                         list(struct.iter_unpack("<HH", asm.read(self.image, 0x06C329, 64))))
        self.assertEqual([993, 1009, 977, 1014, 1014, 1014],
                         [v for v, in struct.iter_unpack("<Hxx", asm.read(self.image, 0x06C369, 24))])
        self.assertEqual([(16, -16), (0, 48), (-8, 0), (-16, -24), (24, 8), (-8, 24), (8, -40), (-24, -8)],
                         list(struct.iter_unpack("<hh", asm.read(self.image, 0x06C381, 32))))
        calls = []
        for visit in range(1, 411):
            p.put(0xA4, 0)
            p.run(DISPATCH, limit=120000)
            if 0x04D6AE in p.trace:
                slot = 0x1818 + len(calls)*32
                self.assertEqual((2, 5, 8), tuple(p.byte(slot+j) for j in (10, 11, 22)))
                self.assertIn((p.word(slot+5)-5608, p.word(slot+8)-2688),
                              [(16, -16), (0, 48), (-8, 1), (-16, -23), (24, 8), (-8, 25), (8, -40), (-24, -7)])
                calls.append(visit)
            patch_size = {141: 16, 285: 6}.get(visit, 0)
            self.assertEqual(patch_size, p.trace.count(0x04BEC0))
            self.assertEqual(patch_size, p.trace.count(0x00BB6C))
            self.assertEqual(visit == 141, 0x04D4C9 in p.trace)
            if visit == 141:
                self.assertFalse(any(p.byte(slot) for slot in range(GUN, 0x1318, 64)))
                self.assertEqual([1, 1, 1, 0, 0, 0], [p.byte(0x0B48+64*n) for n in range(6)])
            self.assertEqual(visit < 285, bool(p.byte(0x1F1D)))
            self.assertEqual(0xE6 if visit < 285 else 0x80, p.byte(0x0A7B))
            dx = min(128, max(0, visit-157))*2
            self.assertEqual((5466+dx, 255), (p.word(0x09DD), p.byte(0x09DC)))
            self.assertEqual([5376+dx]*4, [p.word(i) for i in (0x1E66, 0x1E68, 0x1E6E, 0x1E70)])
            self.assertEqual(0x37 if 17 <= visit < 410 else 0, p.byte(0xCA))
            if 17 <= visit < 410:
                amount = min(124, visit-17, 127-(visit-285)) >> 2
                self.assertEqual(0xE0 | amount, p.byte(0xCB))
            self.assertEqual(visit < 410, bool(p.byte(BODY)))
        self.assertEqual([2, 12, 20, 26, 35, 45, 53, 59, 68, 78, 86, 92, 101, 111, 119, 125, 134], calls)


if __name__ == "__main__":
    unittest.main()
