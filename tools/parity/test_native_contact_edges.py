"""Single-rectangle controls. Never promote a synthetic edge to a placement or a damage event."""
from copy import deepcopy
import csv
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_contact_edges as edges
import native_visit_reports as visits


class ContactEdges(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.original = {name: [] for name in edges.CASES}
        with (edges.DEST/"native.csv").open(encoding="utf-8", newline="") as source:
            reader = csv.reader(source)
            if next(reader) != ["case", "row", "address", "flags", "x", "y", "carry"]:
                raise ValueError("Unexpected CPU record")
            for name, *item in reader:
                cls.original[name].append(list(map(int, item)))
        cls.observed, cls.hashes = visits.recorded(edges.DEST, edges.CASES)

    def test_three_readers_and_two_buster_paths(self):
        summary = edges.contrasts(self.original, self.observed)
        for game, expected in (("X1", 48), ("X2", 56), ("X3", 41)):
            with self.subTest(game=game):
                report = summary[game]
                self.assertEqual((expected, expected*96), (report["testedBoxes"], report["positions"]))
                for key in ("touch", "intersects", "swapped"):
                    row = report[key]
                    self.assertEqual((0, expected*32, 0), (row["inside"], row["edge"], row["outside"]))
                    self.assertEqual((-1, 0), tuple(row["first"]["direction"]))
                    self.assertEqual((0, 1, 0), tuple(row["first"][v] for v in ("offset", "native", "managed")))
                if game == "X1":
                    self.assertNotIn("buster", report)
                else:
                    self.assertEqual(dict(inside=0, edge=0, outside=0, first=None), report["buster"])
        asm.verify(edges.documents(self.original, self.observed, self.hashes), edges.DEST)

    def test_player_versus_sea_attacker_centered_at_exact_distance(self):
        rows = self.original["x1_contact_edges"]
        zero, = [row for row in rows if row[1:3] == [0x86CB29, 0]]
        self.assertEqual([256, 256, 65535], zero[3:])
        self.assertEqual([255, 255, 255, -1], self.observed["x1_contact_edges"][zero[0]][5:])

    def test_a_changed_outcome_does_not_shift_subsequent_cases(self):
        trial = deepcopy(self.observed)
        trial["x2_contact_edges"][0][-1] ^= 1 << 22
        outcome = edges.contrasts(self.original, trial)["X2"]["buster"]
        self.assertEqual((0, 0, 1), (outcome["inside"], outcome["edge"], outcome["outside"]))
        self.assertEqual([-1, 1], outcome["first"]["direction"])
        self.assertEqual(1, outcome["first"]["offset"])

    def test_inconsistent_order_or_masks_are_errors(self):
        for column, value in ((0, 1), (1, 4), (2, 1), (3, 0), (4, 0), (5, -1), (6, 1 << 24), (7, True), (8, 0)):
            trial = deepcopy(self.observed)
            trial["x1_contact_edges"][0][column] = value
            with self.subTest(column=column), self.assertRaises(ValueError):
                edges.contrasts(self.original, trial)
        with self.assertRaises(ValueError):
            edges.contrasts(self.original, {"x3_contact_edges": []})

    @unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_"+g) for g in edges.GAMES),
                         "Requires all three approved USA revisions")
    def test_every_original_edge_and_corner(self):
        samples = edges.native()
        self.assertEqual(samples, self.original)
        self.assertEqual(13920, sum(24*len(record) for record in samples.values()))
        self.assertTrue(all(row[-1] == 0xFFFF for record in samples.values() for row in record))


if __name__ == "__main__":
    unittest.main()
