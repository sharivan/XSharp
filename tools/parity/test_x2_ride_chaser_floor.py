"""Ride Chaser. Check the two recessed support materials in X2 USA."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe
from test_x2_bank02_vehicle import VEHICLE


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class RideChaserFloor(unittest.TestCase):
    def test_losing_support_holds_the_hull_countdown_until_the_fall(self):
        image = load_game("X2")
        for contact in (0, 1, 2, 4, 5, 6):
            with self.subTest(contact=contact):
                p = Probe(image, db=6, d=VEHICLE)
                p.put(0x09CC, 1)
                p.put(VEHICLE + 2, 4)
                p.put(VEHICLE + 0x13, 8)
                p.put(VEHICLE + 0x19, contact)
                p.run(0x02A16B, stop={0x02A4CA})
                supported = bool(contact & 4)
                self.assertEqual(4 if supported else 8, p.byte(VEHICLE + 2))
                self.assertEqual(7 if supported else 8, p.byte(VEHICLE + 0x13))
                self.assertEqual(supported, 0x08C673 in p.trace)
                if not supported:
                    p.run(0x02A1C2)
                    self.assertEqual(7, p.byte(VEHICLE + 0x13))
                    self.assertIn(0x08C673, p.trace)

    def test_the_extended_foot_cannot_land_on_a_shallow_spike(self):
        image = load_game("X2")
        for material, start in ((0x3E, 0x08D509), (0x3F, 0x08D515)):
            for extension in (0, 4):
                for depth in range(16):
                    with self.subTest(material=material, extension=extension, depth=depth):
                        p = Probe(image, db=8, ix=16)
                        offset = 5600 + depth - 12 - extension
                        p.put(0x2C, VEHICLE, 2)
                        p.put(0x08, extension)
                        p.put(0x0E, depth + 1)
                        p.put(VEHICLE + 7, 0x40)
                        p.put(VEHICLE + 8, offset, 2)
                        p.run(start)
                        supported = depth > extension
                        self.assertEqual(supported, bool(p.a & 255))
                        self.assertEqual(5589 if supported else offset, p.word(VEHICLE + 8))
                        self.assertEqual(0x40, p.byte(VEHICLE + 7))


if __name__ == "__main__":
    unittest.main()
