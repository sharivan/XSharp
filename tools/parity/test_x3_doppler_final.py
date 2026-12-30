"""R48 / B195. Follow the slot allocated during the stage 13 hatch crossing.

Keep the first two event slots, placement links and ownership. After the
scene phase use the isolated opening and defeat clocks, including their
synthetic worker grants, one lethal contact and fixed player support.
"""
import os
import unittest

import annotated_routines as asm
from test_x3_sigma_defeat import sigma_timeline
from test_x3_sigma_opening import sigma_opening
from test_x3_doppler_hatch import CAP_SLOT, FIRST, entry, hatch_entry, scene_visit


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class DopplerFinal(unittest.TestCase):
    def test_opening_lethal_handoff_and_second_opening_keep_the_admitted_slot(self):
        p = hatch_entry(asm.load_game("X3"))
        for t in range(193):
            scene_visit(p, t)
        links = tuple(CAP_SLOT + n * 0x40 for n in (1, 2, 3))

        def owners():
            self.assertEqual(entry(p, FIRST), (0x0201, 0x0502, 1920, 2624, 0xFA6B))
            self.assertEqual((p.word(0x1F1F), p.word(CAP_SLOT + 12), p.byte(0x7EFA98)), (CAP_SLOT, 0xFA98, 1))

        owners()
        self.assertEqual((p.word(0x09DD), p.word(CAP_SLOT + 2)), (1856, 0x0404))
        cap = sigma_opening(p, body=CAP_SLOT, links=links)
        owners()
        self.assertEqual(cap["states"], [(0, 0, 4, 6), (32, 0, 4, 8), (500, 0, 4, 10), (566, 2, 0, 0)])
        self.assertEqual(cap["request"], [(32, 0x1818, 0x32, 128)])
        self.assertEqual(cap["jobs"], [(124, 0x30, 0xE624, 449, 326, 0x1FF, 0)])
        self.assertEqual(cap["releases"], [(566, 128, True)])
        self.assertEqual(entry(p, CAP_SLOT), (0x0201, 0x005E, 2000, 2720, 0xFA98))
        self.assertEqual((p.byte(CAP_SLOT + 39), p.byte(CAP_SLOT + 40), p.byte(0x1F57)), (0xA0, 31, 31))

        death = sigma_timeline(p, body=CAP_SLOT, links=links)
        owners()
        self.assertEqual(death["end"], (698, 1, 0x5F, 0x041E, 0))
        self.assertIn(0x0597F1, p.trace)
        self.assertEqual(entry(p, CAP_SLOT), (1, 0x085F, 2000, 2720, 0xFA98))
        self.assertEqual(p.word(CAP_SLOT + 2), 0)
        self.assertTrue(all(p.byte(a) == 0 for a in links))

        kaiser = sigma_opening(p, body=CAP_SLOT, links=links)
        owners()
        self.assertEqual(kaiser["states"], [
            (0, 0, 0, 1), (17, 0, 2, 0), (27, 0, 4, 0), (28, 0, 6, 0), (29, 0, 8, 0),
            (89, 0, 10, 0), (128, 0, 10, 2), (457, 0, 10, 4), (518, 0, 10, 6),
            (761, 0, 10, 8), (827, 2, 0, 0),
        ])
        self.assertEqual(kaiser["links"], [(a, pair, CAP_SLOT)
                                            for a, pair in zip(links, (0x0444, 0x0044, 0x0244), strict=True)])
        self.assertEqual(kaiser["request"], [(128, 0x1818, 0x33, 128)])
        self.assertEqual(kaiser["releases"], [(827, 128, True)])
        self.assertEqual(entry(p, CAP_SLOT), (0x0201, 0x085F, 1972, 2688, 0xFA98))
        self.assertEqual((p.byte(CAP_SLOT + 39), p.byte(CAP_SLOT + 40), p.byte(0x1F57)), (0xA0, 32, 32))
        for link in links:
            self.assertEqual((p.word(link), p.word(link + 62)), (0x0201, CAP_SLOT))


if __name__ == "__main__":
    unittest.main()
