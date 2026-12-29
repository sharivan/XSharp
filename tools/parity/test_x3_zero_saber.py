"""X3 $01:8CC2. Test both player blade records with identical arm flags."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe
from test_x3_saber_motion import BLADE, PLAYER


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the private X3 USA image")
class ZeroSaber(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X3")

    def test_player_subtype_changes_the_sweep_damage_window_and_beam(self):
        for zero in (False, True):
            for air in (False, True):
                with self.subTest(zero=zero, air=air):
                    self.blade(zero, air)

    def blade(self, zero, air):
        p = Probe(self.image, db=6, d=BLADE)
        for offset, value in ((0, 1), (10, 2), (11, 2 if zero else 0), (0x3C, 7 if air else 0)):
            p.put(BLADE + offset, value)
        for address, value in ((PLAYER, 1), (PLAYER + 1, 2), (PLAYER + 2, 0x5E if air else 0x5C),
                               (PLAYER + 0x11, 0x40), (0x1F44, 7 if air else 0), (0x0A0D, 1), (0x1FD1, 2)):
            p.put(address, value)
        p.put(PLAYER + 5, 150, 2)
        p.put(PLAYER + 8, 146, 2)
        first = (0xB84B if air else 0xB837) if zero else (0xB827 if air else 0xB817)
        starts = (0, 2, 5, 8, 11, 18, 21) if zero else (0, 1, 3, 5, 7, 9)
        retire = 24 if zero else 11
        active = 18 if zero else 7
        for tick in range(retire + 2):
            for a in (0xA4, 0x1F38, 0xE8, 0xE9, 0xEA, 0xEB, 0xEC, 0xED):
                p.put(a, 0)
            p.d = BLADE
            p.run(0x018CC2, limit=12000)
            self.assertEqual(p.byte(0x0A0D), int(tick <= retire))
            self.assertEqual(p.byte(BLADE + 1), 2 if tick < retire else 10 if tick == retire else 0)
            self.assertEqual(p.byte(BLADE + 0x3A), int(not zero and tick >= 8))
            if tick >= retire:
                continue
            index = sum(tick >= start for start in starts) - 1
            self.assertEqual(p.byte(BLADE + 0x16), 0x50 if zero else 0x4F)
            self.assertEqual(p.byte(BLADE + 0x17) & 127, air * len(starts) + index)
            self.assertEqual(p.byte(BLADE + 0x30), 0 if tick < active else 0x10)
            self.assertEqual(p.word(BLADE + 0x20), first + 4 * min(index, 4 if zero else 3))


if __name__ == "__main__":
    unittest.main()
