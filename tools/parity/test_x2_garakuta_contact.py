"""X2 USA. Controlled Garakuta player contacts, separate from the late effects."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe


def contact(image, slot, descriptor, right, dx, dy):
    p = Probe(image, d=slot, db=6)
    for address, value in ((0x09D8, 1), (0x09E6, 0x81), (0x09FF, 16),
                           (slot, 1), (slot + 14, 0x81), (slot + 17, 0x40 if right else 0),
                           (slot + 38, 1), (slot + 39, 1)):
        p.put(address, value)
    for address, value in ((0x09DD, 3862 + dx), (0x09E0, 1695 + dy), (0x09F8, 0xA153),
                           (slot + 5, 3862), (slot + 8, 1695), (slot + 32, descriptor)):
        p.put(address, value, 2)
    p.run(0x08D752, limit=3500)
    return p.byte(0x09FF) & 127


@unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X2'), 'Requires the X2 USA image')
class GarakutaContact(unittest.TestCase):
    def test_bodies_and_returns_mirror_the_offset_once_and_include_the_last_pixel(self):
        image = load_game("X2")
        # $07:A3EA, $07:A55A..A55F and the $06:DE1E return table.
        for slot, address, x, y, w, h in (
                (0x0D18, 0xC491, 3, -12, 11, 22), (0x0D18, 0xC487, 1, -5, 12, 14),
                (0x1318, 0xDE26, 2, -33, 4, 4), (0x1358, 0xDE30, 8, -14, 6, 7),
                (0x1318, 0xDE3A, 2, -29, 6, 6), (0x1358, 0xDE44, 5, -13, 6, 6)):
            for right in (False, True):
                cx = -x if right else x
                cy = y + 1
                for sign in (-1, 1):
                    for delta in (-1, 0, 1):
                        for dx, dy in ((cx + sign * (6 + w + delta), cy), (cx, cy + sign * (14 + h + delta))):
                            with self.subTest(slot=slot, descriptor=address, right=right, x=dx, y=dy):
                                self.assertEqual(15 if delta <= 0 else 16, contact(image, slot, address, right, dx, dy))


if __name__ == '__main__':
    unittest.main()
