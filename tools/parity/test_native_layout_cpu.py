"""Exercise both layers with the original expansion and unpack subroutines."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_layouts as layouts
from native_layouts import asm


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + g) for g in layouts.GAMES),
                     "Requires the three headerless USA images")
class LayerProbes(unittest.TestCase):
    def probe(self, game, row):
        spec = layouts.GAMES[game]
        image = asm.load_game(game)
        ptrs = layouts.pointer_rows(image, spec)[row]
        proof = layouts.Footprint(image)
        probes = []
        for back in (False, True):
            src = layouts.read_layer(proof, spec, ptrs, back)
            cpu = layouts.run_layer(image, spec, src, back)
            self.assertEqual(cpu.word(spec.layer_dp), 2 * int(back))
            self.assertEqual(cpu.word(0), 0)
            self.assertEqual(cpu.trace.count(spec.expand), 1)
            self.assertEqual(cpu.trace.count(spec.unpack), 1)
            probes.append(cpu)
        return probes

    def test_x1_forest_preserves_large_map_words_before_the_variant(self):
        foreground, background = self.probe("X1", 2)
        self.assertEqual(foreground.word(0x7E2400), 0x9FB6)
        self.assertEqual(foreground.byte(0x7EE812), 2)
        self.assertEqual(sum(foreground.word(0x7E2000 + 2*i) >= 1024 for i in range(61 * 256)), 104)
        self.assertEqual(background.byte(0x7EF000), 27)

    def test_x2_stage_nine_keeps_the_two_unmasked_words(self):
        fg, _ = self.probe("X2", 9)
        for scene, row, value in [(26, 7, 0x04FE), (49, 14, 0x0BFE)]:
            self.assertEqual(fg.byte(0x7EE800 + row * 32 + 6), scene)
            self.assertEqual(fg.word(0x7E2800 + scene * 512 + 15 * 32 + 14 * 2), value)

    def test_x3_route_sixteen_takes_both_preselected_layers(self):
        fg, bg = self.probe("X3", 16)
        self.assertEqual((fg.byte(0x7EF000), fg.byte(0x7EF001), fg.byte(0x7EF002)), (21, 10, 48))
        self.assertEqual((bg.byte(0x7EF000), bg.byte(0x7EF001), bg.byte(0x7EF002)), (12, 5, 7))


if __name__ == "__main__":
    unittest.main()
