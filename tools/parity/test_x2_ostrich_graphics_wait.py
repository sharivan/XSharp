"""Overdrive Ostrich checks the slot and upload counter in separate branches."""

from itertools import product
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Select a local X2 USA image")
class X2OstrichTransfer(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_slot_check_precedes_inventory_and_counter_follows_it(self):
        for stage, slot, cleared, uploads in product((7, 12), (0, 1, 0x80), (0, 0x40), (0, 1, 0xFF)):
            with self.subTest(stage=stage, slot=slot, cleared=cleared, uploads=uploads):
                p = Probe(self.image, db=6, d=0x0D18)
                point = 1 if stage == 7 else 8
                for address, value in ((0x1FAD, stage), (0x1FB4, point), (0x1FC3, cleared),
                                       (0x40, slot), (0x1F38, uploads), (0x0D1A, 2)):
                    p.put(address, value)
                p.run(0x08E74E, stop=(0x08E74D, 0x08F095, 0x08E775, 0x08E782))
                skip = stage == 7 and cleared != 0
                ready = not (slot or skip or uploads)
                self.assertEqual(not slot and stage == 7, 0x08E759 in p.trace)
                self.assertEqual(not slot and not skip, 0x08E761 in p.trace)
                self.assertEqual(ready and stage == 7, 0x08E77F in p.trace)
                expected = (0x08E74D if slot else 0x08F095 if skip else 0x08E74D if uploads else
                            0x08E782 if stage == 7 else 0x08E775)
                self.assertEqual(expected, p.pc)
                self.assertEqual((3 if ready and stage == 7 else point, slot, uploads),
                                 (p.byte(0x1FB4), p.byte(0x40), p.byte(0x1F38)))


if __name__ == "__main__":
    unittest.main()
