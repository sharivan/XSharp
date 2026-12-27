from collections import Counter
from itertools import groupby
import json
import unittest
from zipfile import ZipFile

import stage_palette_writes as tool


class StagePaletteWriteTests(unittest.TestCase):
    def test_recorded_crossings_and_controls(self):
        data = json.loads(tool.FIXTURE.read_text(encoding="utf-8"))
        cases = data["cases"]
        by_id = {case["id"]: case for case in cases}
        self.assertEqual(292, len(by_id))
        self.assertEqual(Counter(X1=78, X2=116, X3=98), Counter(case["game"] for case in cases))
        self.assertEqual(Counter(X1=11, X2=18, X3=12), Counter(
            case["game"] for case in cases if case["nativeSha256"] != case["packageSha256"]))
        for case in cases:
            with self.subTest(case=case["id"]):
                axis = case["axis"].lower()
                self.assertEqual({case[axis] - 1, case[axis]}, {case["axisBefore"], case["axisAfter"]})
                reverse = case["axisAfter"] < case["axisBefore"]
                other = by_id[case["id"][:-2] + ("F" if reverse else "R") + case["id"][-1]]
                self.assertEqual(case["fromPalette"], other["toPalette"])
                self.assertEqual(case["beforeSha256"], other["packageSha256"])
        for key in ("X1-06-004-R0", "X2-03-013-R0", "X3-01-046-R0"):
            self.assertNotEqual(by_id[key]["packageSha256"], by_id[key]["nativeSha256"])
        # Aliased X1 lists rewrite row seven with the same values.
        self.assertEqual(by_id["X1-06-004-F0"]["beforeSha256"], by_id["X1-06-004-F0"]["nativeSha256"])

    def test_row_selection_reproduces_native_digests_without_a_rom(self):
        data = json.loads(tool.FIXTURE.read_text(encoding="utf-8"))
        differences = Counter()
        for (game, stage), cases in groupby(data["cases"], lambda c: (c["game"], c["stage"])):
            path = tool.ROOT / f"XSharp.LevelSandbox/Assets/Levels/{game}/{stage:02}.xlevel"
            with ZipFile(path) as package:
                palettes, pairs = tool.bindings(package, game, stage)
            for case in cases:
                with self.subTest(case=case["id"]):
                    old = case["fromPalette"], case["alternate"]
                    new = case["toPalette"], case["alternate"]
                    self.assertIn((case["objectTile"], case["backgroundTile"]), pairs[old] & pairs[new])
                    incoming, target = palettes[old], palettes[new]
                    merged = tuple(target[i] if case["rows"] & (1 << (i // 16)) else incoming[i]
                                   for i in range(128))
                    self.assertEqual(case["beforeSha256"], tool.digest(incoming))
                    self.assertEqual(case["packageSha256"], tool.digest(target))
                    self.assertEqual(case["nativeSha256"], tool.digest(merged))
                    differences[game] += sum(a != b for a, b in zip(merged, target))
        self.assertEqual(Counter(X1=201, X2=761, X3=218), differences)

    def test_mask_source_matches_reviewed_selector_receipts(self):
        data = json.loads(tool.FIXTURE.read_text(encoding="utf-8"))
        selectors = data["selectors"]
        self.assertEqual(Counter(X1=56, X2=58, X3=60), Counter(s["game"] for s in selectors))
        keys = {(s["game"], s["stage"], s["palette"], s["alternate"]): s for s in selectors}
        self.assertEqual(len(selectors), len(keys))
        for s in selectors:
            self.assertEqual(sum(1 << row for row in {w["row"] for w in s["writes"]}), s["rows"])
        self.assertEqual(0, keys["X1", 12, 0, False]["rows"])
        self.assertEqual(0, keys["X2", 6, 0, False]["rows"])
        self.assertEqual(2, sum(w["row"] == 2 for w in keys["X2", 11, 2, False]["writes"]))
        self.assertEqual("06:A1D4", keys["X3", 4, 7, False]["selectorWord"])
        self.assertNotIn(("X3", 4, 6, False), keys)
        self.assertNotIn(("X2", 3, 6, False), keys)
        for case in data["cases"]:
            key = (case["game"], case["stage"], case["toPalette"], case["alternate"])
            self.assertEqual(keys[key]["rows"], case["rows"])
        self.assertEqual(tool.SOURCE.read_text(encoding="utf-8"), tool.render_source(data))

    def test_supported_roms_reproduce_the_masks_and_all_package_comparisons(self):
        games = tool.games()
        for game, profile in games.items():
            with self.subTest(game=game):
                path = tool.rom_path(game, profile)
                if not path.is_file():
                    self.skipTest(f"Provide the supported {game} ROM")
                data = json.loads(tool.FIXTURE.read_text(encoding="utf-8"))
                selectors, cases = tool.measure(game, profile, path.read_bytes())
                self.assertEqual(profile["sha1"].lower(), data["revisions"][game])
                self.assertEqual([s for s in data["selectors"] if s["game"] == game], selectors)
                self.assertEqual([c for c in data["cases"] if c["game"] == game], cases)

    def test_rejects_an_unknown_revision_before_table_lookup(self):
        for game, profile in tool.games().items():
            with self.assertRaisesRegex(ValueError, f"Unsupported {game} revision"):
                tool.measure(game, profile, bytes(32768))
