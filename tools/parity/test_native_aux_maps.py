"""Regression checks for auxiliary map coverage and the two-layer pointer contract."""
from hashlib import sha256
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_aux_maps as aux
from native_aux_maps import asm


class AuxMapRangeTests(unittest.TestCase):
    def test_receipts_deduplicate_mirrors_without_spanning_a_gap(self):
        image = bytes(64)
        spans = aux._ranges(image, {0x008000, 0x808000, 0x008008, 0x008010, 0x008020}, {0x10})
        self.assertEqual([(r["address"], r["length"]) for r in spans], [("00:8000", 16), ("00:8020", 8)])
        with self.assertRaisesRegex(ValueError, "overlap"):
            aux._ranges(image, {0x008004}, {0})
        with self.assertRaisesRegex(ValueError, "overlap"):
            aux._ranges(image, {0x008000, 0x808004}, set())

    def test_unsupported_map_words_and_bank_wrap_are_never_masked(self):
        self.assertEqual(aux._descriptor(0x958000, 1023), 0x959FF8)
        for number in (-1, 1024, 0x8000):
            with self.assertRaisesRegex(ValueError, "map number"):
                aux._descriptor(0x958000, number)
        self.assertEqual(aux._descriptor(0x95FFF8, 0), 0x95FFF8)
        with self.assertRaisesRegex(ValueError, "wrap"):
            aux._descriptor(0x95FFF8, 1)
        with self.assertRaisesRegex(ValueError, "revision"):
            aux._partition("X1", bytes(32))


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + game) for game in aux.GAMES),
                     "Requires the three approved USA images")
class AuxMapReaderTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        images = {game: asm.load_game(game) for game in aux.GAMES}
        cls.image = images["X1"]
        cls.files = aux.documents(images)
        cls.report = json.loads(cls.files["x1.json"])
        cls.selectors = {r["selector"]: r for r in cls.report["selectors"]}

    def test_source_ranges_stop_before_unread_64_and_cover_all_four_armor_cells(self):
        spans = self.report["ranges"]
        self.assertEqual(self.report["bytes"], 2672)
        self.assertEqual([(s["address"], s["length"]) for s in spans],
                         [("95:B230", 1344), ("98:FCC0", 448), ("99:E418", 800), ("99:E740", 80)])
        for span in spans:
            offset = int(span["fileOffset"], 16)
            self.assertEqual(asm.offset(int(span["address"].replace(":", ""), 16)), offset)
            self.assertEqual(sha256(self.image[offset:offset + span["length"]]).hexdigest(), span["sha256"])
        self.assertEqual(set(self.files), {"x1.json", "README.md"})
        self.assertIn("2,672 additional ROM bytes", self.files["README.md"])

    def test_cross_title_aliases_and_unsupported_x2_rows_receive_no_credit(self):
        x1, x2, x3 = self.report["comparison"]
        self.assertEqual([r["additional"] for r in (x1, x2, x3)], [330, 0, 0])
        self.assertEqual([r["shared"] for r in (x1, x2, x3)], [778, 1140, 0])
        self.assertEqual(x2["rejected"], [f"{i:02X}" for i in range(27, 37)])
        self.assertEqual(x3["auxiliary"], [])
        self.assertEqual([a["canonical"] for a in x3["aliases"]], ["01"] * 20)

    def test_distinct_initial_reads_and_camera_sweep_sizes(self):
        entries = list(self.selectors.values())
        self.assertEqual(list(self.selectors), ["0D", "0E", "1B", "23", "24"])
        self.assertIsNone(entries[0]["preload"])
        self.assertEqual([r["preload"]["waits"] for r in entries[1:]], [14, 14, 14, 7])
        self.assertEqual([[a["unique"] for a in r["preload"]["layers"]] for r in entries[1:]],
                         [[1, 1], [1, 1], [63, 1], [3]])
        self.assertEqual(sum(a["requiredColumns"] for r in entries for a in r["layers"]), 514)
        self.assertEqual(sum(a["scenes"] for r in entries for a in r["layers"]), 96)

    def test_scripted_armor_replacement_survives_to_both_camera_columns(self):
        transition = self.report["weaponTransition"]
        self.assertEqual(transition["firstStep0A"], 82)
        rows = [(r["address"], r["visit"], r["cameraX"], r["cameraY"], r["original"], r["patched"], r["after"])
                for r in transition["changes"]]
        self.assertEqual(rows, [("7E:2556", 76, 176, 256, "44", "6A", "99:E768"),
                                ("7E:255A", 78, 208, 256, "46", "6B", "99:E770"),
                                ("7E:2576", 76, 176, 256, "4E", "68", "99:E758"),
                                ("7E:257A", 78, 208, 256, "50", "69", "99:E760")])

    def test_retained_foreground_pointer_changes_the_first_shared_background_witness(self):
        summary = self.selectors["24"]["retainedPointer"]
        self.assertEqual((summary["compared"], summary["different"], summary["differentCells"]), (22, 21, 215))
        self.assertEqual(summary["first"], dict(x=0, y=256, number="001", native="99:E420", retained="95:B238"))
        spec = aux.layouts.GAMES["X1"]
        row = aux.layouts.pointer_rows(self.image, spec)[0x24]
        layers = tuple(aux.layouts.read_layer(aux.layouts.Footprint(self.image), spec, row, back, descriptors=False)
                       for back in (False, True))
        cpu = aux._loaded(self.image, 0x24, layers)
        column = layers[1].map_words(1)[::16]
        self.assertEqual(aux.column(cpu, True, (0, 256), 1, column, row[8])[0], 0x99E420)
        # Isolate the managed pointer assumption in WRAM. The original ROM remains read-only.
        cpu.put(0x0B98, row[3], 3)
        with self.assertRaisesRegex(ValueError, "interleaving"):
            aux.column(cpu, True, (0, 256), 1, column, row[8])

    def test_wrong_descriptor_source_is_detected_even_when_the_words_agree(self):
        spec = aux.layouts.GAMES["X1"]
        row = aux.layouts.pointer_rows(self.image, spec)[0x24]
        layers = tuple(aux.layouts.read_layer(aux.layouts.Footprint(self.image), spec, row, back, descriptors=False)
                       for back in (False, True))
        cpu = aux._loaded(self.image, 0x24, layers)
        cpu.put(0x0B98, row[3], 3)
        # Both layers have the same zero descriptor. The read PC and address pair still differ.
        column = layers[1].map_words(0)[::16]
        self.assertEqual(set(column), {0})
        with self.assertRaisesRegex(ValueError, "provenance"):
            aux.column(cpu, True, (0, 0), 0, column, row[8])


if __name__ == "__main__":
    unittest.main()
