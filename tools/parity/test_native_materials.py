"""Ensure controlled probes and the territory of each material report stay explicit."""
import json
import os
from pathlib import Path
from struct import pack
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_materials as mat
from native_materials import asm, layouts


class MaterialTests(unittest.TestCase):
    def test_decode_only_the_reviewed_indexed_call_and_all_64_near_words(self):
        image = bytearray(0x28000)
        spec = mat.SAMPLERS["X1"]
        pos = asm.offset(spec.call)
        image[pos:pos+3] = bytes.fromhex("FC 1C 96")
        base = asm.offset(spec.table)
        image[base:base+128] = pack("<64H", *range(0x8000, 0x8040))
        self.assertEqual(mat.slots(image, spec), list(range(0x848000, 0x848040)))
        image[base+127] = 0x7F
        with self.assertRaisesRegex(ValueError, "mapped LoROM"):
            mat.slots(image, spec)
        for bad in ("20 1C 96", "FC 1B 96", "FC 1C 95"):
            image[pos:pos+3] = bytes.fromhex(bad)
            with self.assertRaisesRegex(ValueError, "indexed floor call"):
                mat.slots(image, spec)

    def test_wram_and_its_mirrors_cannot_count_as_rom(self):
        for kind, cases in [("ROM", (0x95DC0E, 0x00FFFF, 0x008000)),
                            ("WRAM mirror", (0x17000D, 0x17070D, 0x801FFF)),
                            ("WRAM", (0x7E8000, 0x7FFFFF, 0x7E000D)),
                            ("outside ROM", (0x960000 + 0x6526, 0x9677B6, 0x002000, 0x400010))]:
            for addr in cases:
                self.assertEqual(mat.area(addr), kind)

    def test_count_placed_occurrences_not_unique_dictionary_slots(self):
        info = layouts.Layout(2, 1, 1, 6, bytes([0, 0]))
        layer = layouts.Layer((), info, ((0,) * 64,), {0: (1, 1, 2, 1024)}, {}, {1: 0, 2: 15})
        first, counts = mat.cell_samples(layer)
        self.assertEqual(first, {1: (0, 0), 2: (0, 16), 1024: (16, 16)})
        self.assertEqual(counts, {1: 256, 2: 128, 1024: 128})
        layer.materials[1024] = 0
        with self.assertRaisesRegex(ValueError, "occurrence"):
            mat.cell_samples(layer)

    @unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + g) for g in mat.SAMPLERS),
                         "Requires the three headerless USA images")
    def test_all_native_material_maps_and_indexed_floor_calls(self):
        files = mat.build({g: asm.load_game(g) for g in mat.SAMPLERS}, execute=True)
        asm.verify(files, mat.DEST)
        for game, total, codes, exceptions in [("x1", 6758, 39, {"outside ROM": 42, "ROM": 62}),
                                               ("x2", 5517, 33, {"WRAM mirror": 2}),
                                               ("x3", 8812, 39, {})]:
            data = json.loads(files[game + ".json"])
            self.assertEqual((data["mapLookups"], data["distinctValues"]), (total, codes))
            self.assertEqual(data["exceptionalPositions"], exceptions)
            self.assertEqual(data["exceptionalRomTargets"], 46 if game == "x1" else 0)
            self.assertEqual([r["length"] for r in data["ranges"]], [128])
            for slot, item in enumerate(data["floor"]):
                self.assertEqual(int(item["slot"], 16), slot)
                self.assertTrue(all(int(v["code"], 16) & 63 == slot for v in item["values"]))
            self.assertEqual(sum(x["positions"] for x in data["stages"]),
                             sum(v["positions"] for r in data["floor"] for v in r["values"]))


if __name__ == "__main__":
    unittest.main()
