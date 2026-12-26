"""Check layout boundaries and package evidence without emitting game resources."""
import json
import os
from pathlib import Path
from struct import pack
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_layouts as layout
from native_layouts import asm


def sample():
    info = layout.Layout(1, 1, 1, 6, b"\0")
    return layout.Layer((0x8000, 0x8100, 0x8200, 0x8300), info,
                        ((0,) * 64,), {0: (0, 1, 2, 1024)}, {}, {})


class LayoutTests(unittest.TestCase):
    def test_two_run_types_and_stop_before_adjacent_bytes(self):
        data = bytes.fromhex("03 02 04 03 01 83 00 FF 01 55")
        self.assertEqual(layout.decode(data, 0x8000), layout.Layout(3, 2, 4, 8, bytes([1, 2, 3, 0, 0, 0])))

    def test_unsupported_shape_zero_count_overrun_and_unbounded_input(self):
        for stream in ("00 01 01 01 00 FF", "21 01 01", "01 01 00", "01 01 01 80 00 FF",
                       "01 01 01 00 00 FF", "01 01 01 82 00 FF", "01 01 01 FF",
                       "02 01 01 02 00 FF", "01 01 01 01 00", "01 01 01 01"):
            with self.subTest(stream=stream), self.assertRaises(ValueError):
                layout.decode(bytes.fromhex(stream), 0x8000)

    def test_footprint_distinguishes_overlap_gaps_repetition_and_adjacency(self):
        proof = layout.Footprint(bytes(40))
        for i in (16, 0, 4, 4):
            proof.read("scene", 0x8000 + i, 4)
        self.assertEqual([(r["address"], r["length"]) for r in proof.ranges()],
                         [("00:8000", 8), ("00:8010", 4)])
        with self.assertRaisesRegex(ValueError, "Conflicting"):
            proof.read("scene", 0x8004, 3)
        proof.read("scene", 0x8002, 4)
        with self.assertRaisesRegex(ValueError, "Overlapping"):
            list(proof.ranges())

    def test_interleaving_and_exact_out_of_cache_coordinates(self):
        src = sample()
        words = src.map_words(0)
        self.assertEqual(words[:16], [0, 1] * 8)
        self.assertEqual(words[16:32], [2, 1024] * 8)
        self.assertEqual(src.expanded()[-8:], pack("<4H", 2, 1024, 2, 1024))
        errors = layout.exception_rows(layout.GAMES["X2"], src, False)
        self.assertEqual((len(errors), errors[-1]["pixels"], errors[-1]["source"], errors[-1]["wram"]),
                         (64, [[240, 240]], "00:8206", "7E:29FE"))

    def test_package_map_holes_are_explicit_and_negative_indices_do_not_wrap(self):
        grid = dict(width=1, height=1, scenes=[[0]])
        scenes = [dict(id=0, blocks=[[0] * 8 for _ in range(8)])]
        blocks = [dict(id=0, tilemap="A", maps=[[0, 1], [2, -1]])]
        self.assertEqual(layout.compare_grid(grid, scenes, blocks, "A", sample()), 64)
        with self.assertRaisesRegex(ValueError, "another layer"):
            layout.compare_grid(grid, scenes, blocks, "B", sample())
        blocks[0]["maps"][1][1] = 0
        with self.assertRaisesRegex(ValueError, "word"):
            layout.compare_grid(grid, scenes, blocks, "A", sample())
        grid["scenes"][0][0] = -1
        with self.assertRaisesRegex(ValueError, "scene index"):
            layout.compare_grid(grid, scenes, blocks, "A", sample())

    def test_map_attributes_deduplication_and_collision(self):
        layer = sample()
        layer.maps = {0: (0xFC01, 0xFC02, 0xFC02, 0xFC01)}
        layer.materials = {0: 0x81}
        cells = [[dict(tile=3, palette=7, upLayer=True, mirrored=True, flipped=True) for _ in range(2)]
                 for _ in range(2)]
        items = [dict(id=0, collision=0x81, cells=cells)] + [None] * (layout.MAP_COUNT - 1)
        self.assertEqual(layout.compare_descriptors(items, layer), 2)
        for key, value in (("tile", 6), ("palette", 2), ("mirrored", False), ("flipped", False), ("upLayer", False)):
            old = cells[1][1][key]
            cells[1][1][key] = value
            with self.assertRaises(ValueError):
                layout.compare_descriptors(items, layer)
            cells[1][1][key] = old
        items[0]["collision"] = 1
        with self.assertRaisesRegex(ValueError, "Material"):
            layout.compare_descriptors(items, layer)

    def test_declared_copies_of_the_grid_keep_full_words(self):
        layer = sample()
        variant = dict(width=1, height=1, grid=[0], scenes={"0": layer.map_words(0)})
        layout.check_variant(variant, layer)
        variant["scenes"]["0"][-1] = -1
        with self.assertRaisesRegex(ValueError, "definitions"):
            layout.check_variant(variant, layer)

    @unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + g) for g in layout.GAMES),
                         "Requires the three headerless USA images")
    def test_all_expansions_receipts_packages_and_variants(self):
        files = layout.build({g: asm.load_game(g) for g in layout.GAMES}, execute=True)
        asm.verify(files, layout.DEST)
        for game, size, programs, positions, omissions, variants in [
                ("x1", 240515, 32, 820736, 104, 3), ("x2", 239402, 26, 1073920, 2, 0),
                ("x3", 385729, 31, 1057536, 0, 6)]:
            data = json.loads(files[game + ".json"])
            totals = data["packageTotals"]
            self.assertEqual(sum(s["length"] for s in data["ranges"]), size)
            self.assertEqual((len(data["rows"]), data["distinctExpansions"]), (37, programs))
            self.assertEqual((totals["positions"], totals["omitted"], totals["equalIds"]),
                             (positions, omissions, positions - omissions))
            self.assertEqual(sum(len(p["checkedVariantRows"]) for p in data["packages"]), variants)
            self.assertEqual([i for i, r in enumerate(data["rows"]) if r["pointers"]["map"] != r["pointers"]["backMap"]],
                             [] if game == "x3" else [0x0D, 0x24])
        x2 = json.loads(files["x2.json"])["rows"]
        self.assertEqual(x2[14]["hypotheticalMaterialBytesInsideStage04Blocks"], 386)
        self.assertEqual([r["index"] for r in x2 if "rejectedHeaders" in r], ["1B", "23", "24"])
        self.assertFalse(any("layers" in r for r in x2[0x1B:]))


if __name__ == "__main__":
    unittest.main()
