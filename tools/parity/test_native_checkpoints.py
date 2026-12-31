import json
import os
from pathlib import Path
import sys
import unittest
from zipfile import ZipFile

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_checkpoints as cp
from audit_research_symbols import evidence_ranges, verify as verify_range


class PackagedCheckpointTests(unittest.TestCase):
    def test_catalog_counts_match_the_stored_points_before_menu_filters(self):
        root = asm.ROOT / "XSharp.LevelSandbox/Assets/Levels"
        entries = json.loads((root / "catalog.json").read_text(encoding="utf-8"))["levels"]
        self.assertTrue(entries)
        for entry in entries:
            with self.subTest(stage=entry["id"]), ZipFile(root / entry["asset"]) as package:
                points = json.loads(package.read("checkpoints/checkpoints.json"))
                self.assertEqual(entry["checkpoints"], len(points))
                self.assertEqual([p["id"] for p in points], list(range(len(points))))


class SyntheticCheckpointTests(unittest.TestCase):
    def setUp(self):
        self.spec = cp.Layout(0x808040, 2, 3, 31, 0x808000, 4, 0x1E99)
        self.image = bytearray(64 + 10 + 3 * 31)
        self.image[0:2] = bytes.fromhex("12 80")
        # Two byte writes and one word write, followed by a zero count.
        self.image[18:33] = bytes.fromhex("02 01 98 1E 07 99 1E 0C 01 02 20 00 EF BE 00")
        self.image[64:74] = bytes.fromhex("08 00 04 00 0A 00 29 00 48 00")
        self.image[74 + 10:74 + 12] = bytes.fromhex("34 12")

    def test_unsorted_row_offsets_and_variable_program_width(self):
        records, programs = cp.resolve(self.image, self.spec)
        self.assertEqual([(r["stage"], r["index"], r["entry"], r["address"]) for r in records],
                         [(0, 0, 0x808048, 0x808088), (1, 0, 0x808044, 0x80804A), (1, 1, 0x808046, 0x808069)])
        self.assertEqual(records[1]["initialTop"], 0x1234)
        self.assertEqual(records[1]["installedControl"], 12)
        self.assertEqual(programs[0], (0x808000, 0x808012, 15,
                                      [(0x1E98, 7), (0x1E99, 12), (0x20, 239), (0x21, 190)]))

    def test_bad_index_boundaries_are_rejected(self):
        for pos, value in [(64, 4), (64, 7), (64, 10), (68, 9), (68, 41), (68, 73)]:
            invalid = bytearray(self.image)
            invalid[pos] = value
            with self.subTest(pos=pos, value=value), self.assertRaises(ValueError):
                cp.directory(invalid, self.spec)

    def test_program_cannot_walk_into_the_directory(self):
        for selector in (-1, 1, 18):
            with self.assertRaises(ValueError):
                cp.write_program(self.image, self.spec, selector)
        for pos, value in [(0, 16), (0, 64), (18, 80), (19, 0), (19, 80)]:
            invalid = bytearray(self.image)
            invalid[pos] = value
            with self.subTest(pos=pos, value=value), self.assertRaises(ValueError):
                cp.write_program(invalid, self.spec, 0)


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + g) for g in asm.REVISIONS),
                     "Requires all three headerless USA images")
class LocalCheckpointTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {game: asm.load_game(game) for game in asm.REVISIONS}

    def test_pointer_resolution_and_programs_match_every_tracked_record(self):
        files = cp.reports(self.images)
        asm.verify(files, cp.DEST)
        spans = list(evidence_ranges(json.loads(files['ranges.json']), 'native-checkpoints'))
        self.assertEqual(len(spans), 19)
        for game, loc, length, digest in spans:
            verify_range(self.images[game], loc, length, digest, "native-checkpoints")

    def test_packaged_subsets_and_exceptional_routes(self):
        for game, count in (("X1", 41), ("X2", 42), ("X3", 40)):
            image = self.images[game]
            rows, _ = cp.resolve(image, cp.LAYOUTS[game])
            root = asm.ROOT / "XSharp.LevelSandbox/Assets/Levels" / game
            available = cp.packaged(game, image, rows, root)
            self.assertEqual(len(available), count)
            if game == "X1":
                keys = {(row["stage"], row["index"]) for row in rows}
                self.assertEqual(keys - available, {(0, 2), (0, 3), (5, 2)})
                rows[0]["guard"] += 1
                with self.assertRaisesRegex(ValueError, "differs in guard"):
                    cp.packaged(game, image, rows, root)

    def test_changed_camera_limits_and_reordered_lists(self):
        values = {}
        for game in self.images:
            rows, programs = cp.resolve(self.images[game], cp.LAYOUTS[game])
            values[game] = {(r["stage"], r["index"]): r for r in rows}
            self.assertEqual((len(rows), len(programs)), {"X1": (44, 4), "X2": (63, 3), "X3": (53, 1)}[game])
        # X1 Sigma III: the word following point 5 is Sigma IV's first
        # pointer, not a seventh destination for the D-Rex stage.
        x1 = values["X1"]
        self.assertEqual([i for stage, i in x1 if stage == 11], list(range(6)))
        self.assertEqual((x1[11, 5]["address"], x1[12, 0]["address"]), (0x86ACB4, 0x86ACD1))
        self.assertEqual(values["X1"][5, 1]["address"], 0x86A9DF)
        self.assertEqual(values["X1"][5, 2]["installedControl"], 12)
        self.assertEqual(values["X2"][0, 1]["background"], [-352, 256])
        self.assertLess(values["X2"][4, 0]["list"], values["X2"][3, 0]["list"])
        stag = values["X2"][4, 0]
        self.assertEqual((stag["address"], stag["initialTop"], stag["limits"][2]), (0x06A7C9, 0x09D0, 0x0800))
        changes = {g: {k for k, r in records.items() if r["initialTop"] != r["limits"][2]}
                   for g, records in values.items()}
        self.assertEqual(changes["X1"], set())
        self.assertEqual(len(changes["X2"]), 14)
        self.assertEqual(changes["X3"], {(0, 2), (0, 6), (5, 1)})


if __name__ == "__main__":
    unittest.main()
