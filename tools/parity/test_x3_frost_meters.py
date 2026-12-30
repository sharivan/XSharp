"""P02. X3 USA common sprite setup through both meter calls."""
import os
import unittest

import annotated_routines as asm
from native_probe import Probe
from native_x3_frost_post import Trace


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the private X3 USA image")
class FrostMeters(unittest.TestCase):
    def test_selectors_have_independent_costs_despite_the_same_reservation(self):
        image = asm.load_game("X3")
        for selectors, total, hp, weapon, stores in (
            (0x0000, 14326, 8046, 6002, 130),
            (0x0002, 6912, 632, 6002, 50),
            (0x0200, 8664, 8046, 340, 80),
            (0x0202, 1250, 632, 340, 0),
        ):
            with self.subTest(selectors=selectors):
                p = Probe(image, db=6, s=0x139)
                for a, v in ((0x9FF, 21), (0x1FD2, 22), (0x1FC8, 89), (0xA0B, 14), (0x1F64, 1)):
                    p.put(a, v)
                p.put(0x1F22, selectors, 2)
                p.trace = Trace(p)
                p.run(0x00DD59, stop=(0x038DAE,), limit=1000)
                marks = p.trace.start
                self.assertEqual(p.trace.elapsed, total)
                self.assertEqual(marks[0x038DA8] - marks[0x038DA5], hp)
                self.assertEqual(marks[0x038DAB] - marks[0x038DA8], weapon)
                self.assertEqual(sum(0x066000 <= a < 0x066204 for a, _ in p.writes), stores)
                self.assertEqual((p.word(0xE4), p.byte(0xE6)), (16, 4))
                self.assertEqual((p.word(0x1F22), p.byte(0x9FF), p.byte(0x1FC8)), (selectors, 21, 89))


if __name__ == "__main__":
    unittest.main()
