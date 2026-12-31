"""B309 controls for the X1 stage 04 pipe crawlers and neighboring emitters."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_factory_colors as colors


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 to the approved image")
class FactoryColors(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.scene = colors.Factory(colors.asm.load_game("X1"))
        cls.result = colors.describe(cls.scene)

    def test_splitters_trigger_only_on_crossings(self):
        objects, bg = self.result["crossings"]
        self.assertEqual(objects, [(2, 2, 0, 0), (3, 2, 1, 0), (3, 2, 0, 0), (2, 2, 1, 0)])
        self.assertEqual(bg, [(2, 2, 0, 0), (2, 3, 0, 1), (2, 3, 0, 0), (2, 2, 0, 1)])

    def test_material_above_and_below_each_owner(self):
        self.assertEqual(self.result["samples"], {
            **dict.fromkeys((70, 71, 76, 77, 81, 83, 84), (0, 0x3B, 0)),
            **dict.fromkeys((69, 72, 73, 78, 80, 82), (0x3B, 0, 0))})
        self.assertEqual([(r.x, r.y) for r in self.scene.rows[69:73]],
                         [(5760, 591), (5885, 679), (5897, 566), (5952, 591)])

    def test_native_palette_and_diagnostic_gray(self):
        rgb = self.result["colors"]
        self.assertEqual(len(set(rgb)), 16)
        self.assertEqual([i for i, value in enumerate(rgb) if len(set(value)) == 1], [1])
        for original, _ in self.result["models"].values():
            self.assertFalse(any(rgb[i] == (i * 16,) * 3 for i in original.values()))

    def test_compare_geometry_and_shared_opaque_indices_independently(self):
        summary = {i: item[:5] for i, item in self.result["frames"].items()}
        self.assertEqual(summary, {
            0: (4, 308, 326, 202, 30), 1: (4, 328, 180, 148, 0), 2: (4, 302, 12, 290, 0),
            3: (4, 328, 180, 148, 0), 4: (2, 210, 98, 112, 0), 5: (2, 210, 98, 112, 0),
            6: (1, 0, 0, 0, 0), 7: (4, 308, 326, 202, 30)})
        original, flat = self.result["models"][2]
        self.assertLess(flat.items(), original.items())
        self.assertEqual(set(flat.values()), {15})

    def test_short_long_and_transparent_pose_in_each_direction(self):
        self.assertEqual(self.result["phases"], [(0, 2, 0), (40, 4, 0), (41, 4, 2), (70, 2, 0),
                                                 (110, 4, 0), (111, 4, 6), (239, 4, 8), (259, 2, 0)])
        for owner in (70, 71):
            for flip, expected in ((False, [0, 60, 52, 45, 175, 164, 170, 41]),
                                   (True, [69, 65, 142, 135, 126, 115, 121, 130])):
                self.assertEqual([self.result["seen"][owner, i, flip] for i in range(8)], expected)

    def test_emitter_direct_pages_and_first_hostile_visit(self):
        self.assertEqual(self.result["births"], [
            (t, parent, slot) for t in (58, 155, 252)
            for parent, slot in ((0xE68, 0x1428), (0xF28, 0x1468))])
        self.assertEqual(self.result["drops"][:7], [(0, -1, -1), (58, 0, 0), (59, 2, 2), (84, 2, 4),
                                                   (89, 4, 4), (119, 4, -1), (124, -1, -1)])
        self.assertEqual(self.result["counts"], {0x4F: 1870, 0x4C: 980, 0x1F: 572})

    def test_generated_report(self):
        self.assertEqual(colors.render(self.scene, self.result), colors.DEST.read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()
