"""Read boundaries and guarded comparisons of placed stage palette changes."""
from collections import Counter
from hashlib import sha256
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_stage_palettes as palettes
from native_stage_palettes import asm, GAMES, Reader, Request, resolve


class StagePaletteBoundaries(unittest.TestCase):
    def test_three_byte_entries_read_overlapping_words_through_the_terminator(self):
        request = Request(0x008000, 0x008002, 0x008006, ((0x008010, 0x300), (0x008030, 0x320)))
        expected = [0x8000, 0x8001, 0x8002, 0x8003, 0x8006, 0x8007, 0x8008, 0x8009]
        expected += list(range(0x8010, 0x8030)) + [0x8009, 0x800A, 0x800B, 0x800C]
        expected += list(range(0x8030, 0x8050)) + [0x800C, 0x800D]
        self.assertEqual(palettes._ordered_reads(request), expected)
        self.assertEqual(request.length, 8)
        spans = palettes._sources(bytes(80), [request, request])
        self.assertEqual([(s["kind"], s["address"], s["length"]) for s in spans],
                         [("directory", "00:8000", 4), ("program", "00:8006", 8), ("source", "00:8010", 64)])
        with self.assertRaisesRegex(ValueError, "Overlapping"):
            palettes._sources(bytes(80), [request, Request(0x00800A, 0x00800C, 0x00800E, ())])

    def test_bank_offsets_and_unknown_revisions_are_rejected_before_evaluation(self):
        self.assertEqual(palettes._relative(0x069DD1, 0x622E), 0x06FFFF)
        for value in (-1, 0x622F, 0xFFFF):
            with self.assertRaisesRegex(ValueError, "directory bank"):
                palettes._relative(0x069DD1, value)
        for game in GAMES:
            for function in (palettes.describe, palettes.transition_cases):
                with self.assertRaisesRegex(ValueError, "revision"):
                    function(game, bytes(12))

    def test_map_projection_discards_bit_fifteen_and_each_rows_first_entry(self):
        p = palettes.Probe(bytes(1), db=6)
        colors = [palettes._rgba((i * 3079) & 65535, i) for i in range(128)]
        palettes._seed(p, colors)
        for i in range(128):
            self.assertEqual(p.word(0x300 + 2 * i), (i * 3079) & 32767 if i % 16 else 0)
            self.assertEqual(palettes._rgba(p.word(0x300 + 2 * i) | 0x8000, i), colors[i])
        colors[16] = colors[1]
        with self.assertRaisesRegex(ValueError, "projected"):
            palettes._seed(p, colors)


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + game) for game in GAMES),
                     "Requires the three approved USA images")
class StagePaletteRequests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {game: asm.load_game(game) for game in GAMES}
        files = palettes.documents(cls.images)
        cls.reports = {game: json.loads(files[f"{game.lower()}.json"]) for game in GAMES}
        cls.manifest = json.loads(files["differences.json"])
        cls.all_cases = {game: palettes.transition_cases(game, image) for game, image in cls.images.items()}

    def test_only_distinct_executed_directory_list_and_source_bytes_receive_credit(self):
        self.assertEqual(self.manifest["revisions"], {g: asm.REVISIONS[g] for g in GAMES})
        for game, counts, sizes in (("X1", (13, 56, 56, 50), (138, 616, 4000)),
                                    ("X2", (13, 62, 62, 62), (150, 748, 4448)),
                                    ("X3", (15, 60, 62, 60), (150, 648, 4224))):
            image, report = self.images[game], self.reports[game]
            self.assertEqual((report["stageWords"], report["selectorWords"],
                              len(report["selectors"]), len(report["programs"])), counts)
            expected, offsets = Counter(), set()
            for r in report["ranges"]:
                start = int(r["fileOffset"], 16)
                self.assertEqual(asm.offset(int(r["address"].replace(":", ""), 16)), start)
                data = image[start:start + r["length"]]
                self.assertEqual(sha256(data).hexdigest(), r["sha256"])
                expected[r["kind"]] += len(data)
                offsets.update(range(start, start + len(data)))
            self.assertEqual((expected["directory"], expected["program"], expected["source"]), sizes)
            self.assertEqual(len(offsets), sum(sizes))
            for hole in report["unclaimedWords"]:
                address = asm.offset(int(hole.replace(":", ""), 16))
                self.assertTrue(offsets.isdisjoint((address, address + 1)))

    def test_checkpoint_crossing_and_owner_counts_are_independent_of_package_bindings(self):
        for game, requests, transfers, packages in (
                ("X1", (50, 39, 39, 0), (162, 133, 138, 0), (610, 56)),
                ("X2", (63, 58, 58, 1), (163, 194, 205, 1), (587, 58)),
                ("X3", (53, 49, 49, 0), (162, 151, 141, 0), (634, 60))):
            report = self.reports[game]
            order = ("checkpoint", "reverse", "forward", "cf0")
            self.assertEqual(tuple(report["requests"].get(route, 0) for route in order), requests)
            self.assertEqual(tuple(report["transfers"].get(route, 0) for route in order), transfers)
            self.assertEqual((report["bindings"], report["packageKeys"]), packages)
            self.assertEqual(sum(row["packaged"] for row in report["selectors"]), packages[1])
        x2 = [r for r in self.reports["X2"]["selectors"] if "cf0" in r["evidence"]]
        self.assertEqual([(r["stage"], r["selector"], r["program"], r["evidence"], r["packaged"]) for r in x2],
                         [(0, 5, "06:9E9A", {"cf0": ["07:935D"]}, False)])

    def test_empty_list_and_repeat_request_increment_the_full_word(self):
        for game, stage, program in (("X1", 12, 0x86A2EA), ("X2", 6, 0x069E67)):
            spec, image = GAMES[game], self.images[game]
            req = resolve(image, spec, stage, 0, 0)
            self.assertEqual((req.start, req.length, req.transfers), (program, 2, ()))
            p = Reader(image, spec, stage, 0)
            p.put(0x300, 0xCAFE, 2)
            p.put(spec.selector, 0x4100, 2)
            p.put(spec.stage + 1, 0xFF)
            for initial in (0xFE, 0xFF, 0xFFFF):
                p.put(0xA1, initial, 2)
                p.check(spec.call, 0, req, (spec.call + 3,))
                self.assertEqual((p.word(0xA1), p.word(0x300)), ((initial + 1) & 65535, 0xCAFE))
                self.assertEqual(len(p.reads), 6)
                self.assertNotIn(spec.copy, p.trace)

    def test_only_the_x1_inventory_bit_for_the_correct_stage_changes_the_table(self):
        spec, image = GAMES["X1"], self.images["X1"]
        for stage, word, programs in ((4, 0x1F95, (0x86A4FF, 0x86A50F)), (6, 0x1F8F, (0x86A38D, 0x86A3B0))):
            first = resolve(image, spec, stage, 0, 0)
            for value in (0x2000, 0x4000, 0x8000, 0xBFFF, 0xFFFF):
                p = Reader(image, spec, stage, 0)
                p.put(0x1F95 if stage == 6 else 0x1F8F, 0x4000, 2)
                p.put(word, value, 2)
                alternate = bool(value & 0x4000)
                req = resolve(image, spec, stage, 0, 5 * alternate)
                p.check(spec.call, 0, req, (spec.call + 3,))
                self.assertEqual((req.start, req.selector_word - first.selector_word),
                                 (programs[alternate], 10 * alternate))
        with self.assertRaisesRegex(ValueError, "displacement"):
            resolve(image, spec, 5, 0, 5)

    def test_later_games_skip_inventory_adjustments(self):
        for game, test in (("X2", 0x00B1B9), ("X3", 0x00B68B)):
            spec, image = GAMES[game], self.images[game]
            for stage in (4, 6):
                p = Reader(image, spec, stage, 0)
                for bank in (0x1FC2, 0x1FC8):
                    p.put(bank + int(game == "X3"), 0x4000, 2)
                p.check(spec.call, 0, resolve(image, spec, stage, 0, 0), (spec.call + 3,))
                self.assertNotIn(test, p.trace)
                with self.assertRaisesRegex(ValueError, "displacement"):
                    resolve(image, spec, stage, 0, 5)

    def test_x2_repeated_row_is_overwritten_by_the_fourth_entry(self):
        spec, image = GAMES["X2"], self.images["X2"]
        p = Reader(image, spec, 11, 0)
        p.put(spec.selector, 2)
        req = resolve(image, spec, 11, 2, 0)
        self.assertEqual(req.start, 0x06A11F)
        self.assertEqual([dest for _, dest in req.transfers], [0x340, 0x380, 0x3C0, 0x340, 0x360])
        p.check(spec.call, 2, req, (spec.call + 3,))
        observed = bytes(p.byte(0x340 + i) for i in range(32))
        self.assertTrue(observed == asm.read(image, 0x05E934, 32))
        self.assertFalse(observed == asm.read(image, 0x05FB2E, 32))
        self.assertEqual(p.trace.count(spec.copy), 80)

    def test_x3_checkpoint_alias_does_not_promote_unseen_words(self):
        spec, image = GAMES["X3"], self.images["X3"]
        a = resolve(image, spec, 4, 7, 0)
        b = resolve(image, spec, 5, 1, 0)
        self.assertNotEqual(a.stage_word, b.stage_word)
        self.assertEqual((a.selector_word, b.selector_word, a.start, b.start),
                         (0x06A1D4, 0x06A1D4, 0x06A387, 0x06A387))
        x3 = self.reports["X3"]
        self.assertEqual(x3["unclaimedWords"], ["06:A1D8", "06:A204", "06:A20C"])
        row = next(r for r in x3["selectors"] if r["stage"] == 4 and r["selector"] == 7)
        self.assertIn("06:ABAC", row["evidence"]["checkpoint"])
        with self.assertRaisesRegex(ValueError, "directory bank"):
            resolve(image, spec, 13, 2, 0)
        for stage, selector in ((-1, 0), (15, 0), (1, 16)):
            with self.assertRaisesRegex(ValueError, "Unsupported"):
                resolve(image, spec, stage, selector, 0)

    def test_difference_manifest_records_only_untouched_entries_and_replayable_crossings(self):
        different = [c for group in self.all_cases.values() for c in group if c["differentIndices"]]
        self.assertEqual(different, self.manifest["cases"])
        self.assertEqual(len({c["id"] for c in different}), 41)
        for game, expected, locations, totals in (
                ("X1", 78, {6: 8, 9: 3}, 201), ("X2", 116, {3: 15, 5: 3}, 761),
                ("X3", 98, {0: 1, 1: 4, 3: 1, 4: 1, 6: 3, 7: 2}, 218)):
            cases = self.all_cases[game]
            self.assertEqual(len(cases), expected)
            self.assertEqual(Counter(c["stage"] for c in cases if c["differentIndices"]), locations)
            self.assertEqual(sum(len(c["differentIndices"]) for c in cases), totals)
            for case in cases:
                reverse = case["direction"] == "reverse"
                delta = case["axisAfter"] - case["axisBefore"]
                self.assertEqual(delta, -1 if reverse else 1)
                self.assertEqual(max(case["axisAfter"], case["axisBefore"]), case[case["axis"].lower()])
                self.assertEqual(case["parameter"] >> 4 if reverse else case["parameter"] & 15, case["toPalette"])
                indices = case["differentIndices"]
                self.assertEqual(bool(indices), case["nativeSha256"] != case["packageSha256"])
                self.assertTrue(all(i % 16 and i // 16 not in case["writtenRows"] for i in indices))
                self.assertEqual(case["firstWram"], asm.label(0x7E0300 + 2 * indices[0]) if indices else None)

    def test_storm_tornado_and_ordinary_resource_controls(self):
        cases = {c["id"]: c for group in self.all_cases.values() for c in group}
        ordinary = cases["X1-06-004-F0"]
        alternate = cases["X1-06-004-F1"]
        self.assertEqual((ordinary["eventAddress"], ordinary["eventFileOffset"], ordinary["axisBefore"],
                          ordinary["axisAfter"], ordinary["y"]), ("85:94F4", "0294F4", 415, 416, 800))
        self.assertEqual((ordinary["program"], ordinary["writtenRows"], ordinary["firstWram"]),
                         ("86:A38D", [7], "7E:0344"))
        self.assertEqual(ordinary["beforeSha256"], ordinary["nativeSha256"])
        self.assertEqual((alternate["program"], alternate["weapon"], alternate["firstWram"]),
                         ("86:A3BB", "storm_tornado", "7E:03C2"))
        for prefix, count, case_id, event in (("X2-02-", 12, "X2-02-009-F0", "29:DB14"),
                                             ("X3-05-", 4, "X3-05-053-F0", "3C:E1F1")):
            group = [c for key, c in cases.items() if key.startswith(prefix)]
            self.assertEqual(cases[case_id]["eventAddress"], event)
            self.assertEqual(len(group), count)
            self.assertTrue(all(c["nativeSha256"] == c["packageSha256"] for c in group))


if __name__ == "__main__":
    unittest.main()
