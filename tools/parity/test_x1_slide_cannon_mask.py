"""B325. Stage 07 OAM order for the two regular children and their wall mask."""

import os
import unittest

from annotated_routines import load_game
from native_object_programs import catalogue, probe_set
import native_x1_oam_order as oam
from test_x1_bank81_effects import foreground
from test_x1_boss_victory import _queue_reset


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X1"), "Requires the supplied X1 USA revision")
class SlideCannonMask(unittest.TestCase):
    def test_stage_bindings_and_mask_precedence(self):
        image = load_game("X1")
        jobs = catalogue("X1", image)
        for selector in (5, 6, 7):
            with self.subTest(selector=selector):
                q, _ = probe_set("X1", image, jobs, 7, selector)
                p = foreground(image, 7)
                for address, value in q.writes:
                    if 0x7F8200 <= address < 0x7F8400:
                        p.put(address, value)
                owner, deck, gun, mask = 0x1D08, 0xE68, 0xEA8, 0x1928
                p.put(owner, 1)
                p.put(owner + 10, 0x011E, 2)
                p.put(owner + 5, 1564, 2)
                p.put(owner + 8, 1348, 2)
                p.put(0x1E4D, 1408, 2)
                p.put(0x1E50, 1296, 2)
                p.d = owner
                p.run(0x82FE74)
                for tick in (0, 1):
                    _queue_reset(p, tick)
                    for slot in (deck, gun):
                        p.d = slot
                        p.run(0x87B216)
                    p.d = mask
                    p.run(0x80F563)
                    packed = oam.pack(p)
                    oam.cross_check(p, packed)
                    self.assertEqual(packed.consumed, (mask, deck, gun) if tick else (deck, gun))
                    self.assertEqual({part.priority for part in packed.accepted if part.owner != mask}, {2})
                self.assertEqual((p.word(mask + 5), p.word(mask + 8)), (1528, 1340))
                self.assertEqual((p.byte(mask + 22), p.byte(mask + 23)), (0x69, 0x89))
                cover = [part for part in packed.accepted if part.owner == mask]
                self.assertEqual(len(cover), 10)
                self.assertEqual({(part.x, part.y) for part in cover},
                                 {(x, y) for x in range(80, 160, 16) for y in (28, 44)})
                self.assertEqual({(part.size, part.priority) for part in cover}, {(16, 0)})
