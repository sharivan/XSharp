"""X2 USA Sky Farmer. Compare stage weather before and after allocation."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_bank02_actors import BODY, ANCHOR, enemy_visit, farmer


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2WeatherSeedSource(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_weather_two_retires_before_allocating_and_three_selects_a_rightod(self):
        for scene in (0, 1, 2, 3, 4):
            with self.subTest(scene=scene):
                cpu, event = farmer(self.image)
                self.assertEqual((event.kind, event.selector), (3, 0x21))
                cpu.put(0x1F53, scene)
                enemy_visit(cpu, 0)
                self.assertIn(0x02BCCA, cpu.trace)
                if scene == 2:
                    self.assertNotIn(0x02BD18, cpu.trace)
                    self.assertEqual((cpu.word(BODY), cpu.word(ANCHOR)), (0, 0))
                    continue
                self.assertIn(0x02BD18, cpu.trace)
                self.assertEqual(cpu.byte(BODY), 1)
                self.assertEqual(cpu.byte(ANCHOR + 10), 0x24)
                subtype = 0 if scene == 3 else 1
                self.assertEqual(cpu.byte(ANCHOR + 11), subtype)
                cpu.put(0x1F53, 2)
                enemy_visit(cpu, 1)
                self.assertNotIn(0x02BCCA, cpu.trace)
                self.assertEqual((cpu.byte(BODY), cpu.byte(ANCHOR), cpu.byte(ANCHOR + 11)), (1, 1, subtype))


if __name__ == "__main__":
    unittest.main()
