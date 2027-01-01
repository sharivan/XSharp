"""B333. Stage nine $0C writes the maximum horizontal scroll once."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X1"), "Requires X1 USA 1.0")
class FortressCorridor(unittest.TestCase):
    def test_coordinate_precedes_the_armor_latch(self):
        image = load_game("X1")
        for x in (2687, 2688, 2689):
            for progress in range(4):
                with self.subTest(x=x, progress=progress):
                    p = Probe(image, d=0x1D08, db=0x86)
                    p.put(0x1D08, 1)
                    p.put(0x0BAD, x, 2)
                    p.put(0x1E60, 2560, 2)
                    p.put(0x1F7D, progress)
                    requests = []
                    for _ in range(2 if x < 2688 else 1):
                        p.run(0x88EBBA, stop=(0x80B087,))
                        if p.pc == 0x80B087:
                            requests.append(p.byte(0x1F08))
                    self.assertEqual(p.byte(0x1D08), int(x < 2688))
                    self.assertEqual(p.word(0x1E60), 2560 if x < 2688 else 3840)
                    self.assertEqual(requests, [10] if x < 2688 and progress == 2 else [])
