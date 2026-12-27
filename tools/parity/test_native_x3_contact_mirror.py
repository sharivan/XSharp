"""Validate X3 box, player and private callback comparisons separately."""
from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_x3_contact_mirror as movie
import native_x3_contact_mirror as report


def recorded():
    source = {k: [] for k in report.CASES}
    for row in (report.DEST/"native.csv").read_text(encoding="utf-8").splitlines():
        key, *values = row.split(",")
        source[key].append(list(map(int, values)))
    return source, *report.visits.recorded(report.DEST, report.CASES)


class X3ContactMirror(unittest.TestCase):
    def test_rebuild_every_column_and_isolate_the_horizontal_change(self):
        native, managed, hashes = recorded()
        docs = report.documents(native, managed, hashes)
        for k, content in docs.items():
            self.assertEqual((report.DEST/k).read_text(encoding="utf-8"), content)
        result = json.loads(docs["comparison.json"])["outcomes"]
        for k in report.MIRRORS:
            self.assertEqual(result[k], dict(count=4, changedRows=0, differences={}))
        for k in report.ARCS:
            self.assertEqual(result[k]["changedRows"], 9)
            self.assertEqual(set(result[k]["differences"]),
                             {"cx", "pointLeft", "minusOne", "plusOne", "pointRight", "request"})
            self.assertEqual([r[0] for r in result[k]["differences"]["request"]], [3, 4, 6, 7])
            for a, b in zip(native[k], managed[k], strict=True):
                self.assertEqual(a[5], -b[5])
                self.assertEqual(a[9:14], b[9:14][::-1])
                self.assertEqual(a[16:20], [0, -1, 6, 14])
        self.assertEqual(result["arc_left_81"]["playerChecks"],
                         [[2, -31, 0, 0], [3, -30, 0, 3], [4, -12, 0, 3], [5, 0, 3, 3],
                          [6, 12, 3, 0], [7, 30, 3, 0], [8, 31, 0, 0]])

    def test_truncated_rows_and_reused_visits_are_rejected(self):
        a, b, _ = recorded()
        for damaged in (b["arc_right_80"][:-1], [b["arc_right_80"][0]]*9):
            with self.assertRaises(ValueError):
                report.analyze(a, dict(b, arc_right_80=damaged))
        bad = deepcopy(b)
        bad["mirror_spark"][1][1] = True
        with self.assertRaises(ValueError):
            report.analyze(a, bad)

    def test_movie_totals_separate_frame_end_candidates_and_comparator_calls(self):
        data = json.loads((report.DEST/"movie.json").read_bytes())
        for name, content in movie.documents(data).items():
            self.assertEqual((report.DEST/name).read_text(encoding="utf-8"), content)
        self.assertEqual(data["selected"], dict(calls=2852, reflected=955, vertical=174,
                                                hits=32, changes=147, changedHits=12, carryChanges=0))
        self.assertEqual((data["pairs"], data["calls"]), (3463, 14522))
        for name, window in data["windows"].items():
            ref = movie.reference(name)
            self.assertEqual((window["movieSha256"], window["inputs"], window["pairs"]-1), movie.WINDOWS[name])
            self.assertEqual(window["movieSha256"], ref["movie_sha256"])
            self.assertEqual(window["warnings"], [dict(waterboxHashMismatch=1, x11BadMatch=2)]*2)
            self.assertEqual(sum(window["changedFields"].values()),
                             sum(v["changes"] for v in window["receivers"].values()))
        for key, total in data["selected"].items():
            self.assertEqual(total, sum(r[key] for w in data["windows"].values() for r in w["receivers"].values()))
        flips = data["windows"]["shield"]["arcSignCheck"]
        self.assertEqual([(r["depth"], r["flippedDepth"], r["count"]) for r in flips], [(-68, -44, 2), (-69, -45, 11)])
        self.assertTrue(all(r["carry"] == r["flippedCarry"] == 0 for r in flips))
        self.assertEqual(sum(r["frames"] for r in data["survey"].values()), 38091)
        self.assertEqual(data["survey"]["X2"]["candidates"], 0)
        self.assertEqual(data["survey"]["X3"]["phaseZero"], 7)
        self.assertEqual(sum(data["survey"]["X3"]["records"].values()), 1099)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Requires the pinned X3 image")
    def test_native_box_and_actor_records_come_from_the_reviewed_cartridge(self):
        self.assertEqual(report.native(), recorded()[0])

    @unittest.skipUnless(all(os.getenv("XSHARP_TEST_X3_MIRROR_"+tag.upper()) for tag in ("full", *movie.WINDOWS))
                         and os.getenv("XSHARP_TEST_ROM_X2") and os.getenv("XSHARP_TEST_ROM_X3"),
                         "Requires the private X3 pairs and previous low WRAM scans")
    def test_both_processes_and_all_sixteen_bit_offsets(self):
        sources = {key: Path(os.environ["XSHARP_TEST_X3_MIRROR_"+key.upper()]) for key in movie.WINDOWS}
        observed = movie.verify(sources, Path(os.environ["XSHARP_TEST_X3_MIRROR_FULL"]))
        self.assertEqual(observed, json.loads((report.DEST/"movie.json").read_bytes()))


if __name__ == "__main__":
    unittest.main()
