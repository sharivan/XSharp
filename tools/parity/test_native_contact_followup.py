"""Address, role, attribution and inclusive-edge controls for the second contact sample."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_contact_followup as sample
from audit_research_symbols import evidence_ranges, verify


# Test methods, producers, distinct records, excluded rows, X loads, Y loads, records without Y.
EXPECTED = {
    "X1": (14, 26, 26, 77, 24580, 2753, 5),
    "X2": (17, 26, 23, 83, 16265, 2682, 4),
    "X3": (13, 10, 10, 48, 1074, 89, 3),
}


def cached(game):
    return sample.asm.read_note(sample.DEST / (game.lower()+".json"))


class Receipts(unittest.TestCase):
    def test_original_sample_disjoint_and_every_row_assigned(self):
        for game, expected in EXPECTED.items():
            data = cached(game)
            previous = sample.asm.read_note(sample.baseline(game))
            boxes = data["boxes"]
            old = {int(b["at"], 16)+i for b in previous["boxes"] for i in range(4)}
            new = {int(b["at"], 16)+i for b in boxes for i in range(4)}
            with self.subTest(game=game):
                self.assertFalse(old & new)
                self.assertEqual((len(new), len(boxes)*4), (data["distinctBytes"],)*2)
                self.assertEqual(data["hashes"], sample.hashes(game))
                self.assertEqual(data["rectangles"], len(boxes))
                self.assertEqual(expected, (data["cases"], data["producers"], len(boxes), len(data["controls"]),
                                            sum(b["calls"] for b in boxes), sum(b["vertical"] for b in boxes),
                                            sum(not b["vertical"] for b in boxes)))
                rows = data["witnesses"]
                credited = [i for b in boxes for i in b["witnesses"]]
                self.assertCountEqual(data["controls"]+credited, range(len(rows)))
                self.assertEqual({rows[i]["store"] for i in credited}, set(sample.ROUTES[game]["stores"]))
                self.assertEqual({rows[i]["test"] for i in credited}, set(sample.ROUTES[game]["cases"]))
                self.assertEqual({rows[i]["origin"] for i in credited}, {"immediate"})
                self.assertTrue(all(rows[i]["origin"] in {"input", "unresolved"} for i in data["controls"]))
                sample.asm.verify(sample.documents(data), sample.DEST)

    def test_integrated_slimer_and_pararoid_controls_reach_their_own_receivers(self):
        # The integrated CPU tests exercise an extra grounded jump and
        # previous-display forks. Attribute their reads before totaling games.
        for game, module, x, y, expected in (
            ("X1", "test_x1_slimer_goo", "849C4E", "849CCE",
             {"86C2FD": (858, 105), "86C4CB": (509, 102)}),
            ("X2", "test_x2_pararoid_receivers", "08D8A5", "08D925",
             {"06C33E": (448, 12), "06C41B": (442, 15)}),
        ):
            data = cached(game)
            for box, counts in expected.items():
                rows = [r["reads"] for r in data["witnesses"]
                        if r["test"].startswith(module + ".") and r["origin"] == "immediate" and r["at"] == box]
                with self.subTest(game=game, box=box):
                    self.assertEqual(counts, (sum(r[x] for r in rows), sum(r[y] for r in rows)))

    def test_independent_flags_and_role(self):
        for game in EXPECTED:
            boxes = cached(game)["boxes"]
            for box in boxes:
                with self.subTest(game=game, box=box["at"]):
                    self.assertEqual([r[0] for r in box["edges"]], [0, 64, 128, 192])
                    for flags, x, y, *masks in box["edges"]:
                        self.assertEqual(x, 256+box["x"]*(-1 if flags & 64 else 1))
                        self.assertEqual(y, 256+box["y"]*(-1 if game == "X3" and flags & 128 else 1))
                        self.assertEqual(masks, [255, 255, 0])


@unittest.skipUnless(all(os.getenv("XSHARP_TEST_ROM_"+g) for g in EXPECTED), "Requires the private USA images")
class Cartridges(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {g: sample.asm.load_game(g) for g in EXPECTED}

    def test_live_reader_masks_and_ranges(self):
        for game, image in self.images.items():
            data = sample.recorded(game, image)
            with self.subTest(game=game):
                self.assertEqual(data, cached(game))
                source = "docs/parity/native-contact-followup/"+game.lower()+".json"
                physical = set()
                for g, at, size, digest in evidence_ranges(data, source):
                    self.assertEqual((g, size), (game, 4))
                    span = set(verify(image, at, size, digest, source))
                    self.assertFalse(physical & span)
                    physical |= span
                self.assertEqual(len(physical), data["distinctBytes"])
                self.assertFalse(list(evidence_ranges(dict(data, romSha1="1"*40), source)))

    def test_reject_other_bank_bad_slot_wrong_load_or_duplicate(self):
        for game, image in self.images.items():
            original = cached(game)
            slot = original["boxes"][0]["witnesses"][0]
            wrong = "86A552" if game != "X1" else "06A153"
            for key, value in (("at", wrong), ("store", "00FFFF"), ("source", "008000"),
                               ("slot", "0D19"), ("index", "A"), ("reads", {}), ("origin", "input")):
                rows = deepcopy(original["witnesses"])
                rows[slot][key] = value
                with self.subTest(game=game, key=key), self.assertRaises(ValueError):
                    sample.report(game, image, rows)
            rows = original["witnesses"]
            with self.subTest(game=game), self.assertRaisesRegex(ValueError, "Repeated"):
                sample.report(game, image, rows+[rows[slot]])
            missing = rows[slot]["store"]
            with self.subTest(game=game), self.assertRaisesRegex(ValueError, "Unobserved"):
                sample.report(game, image, [r for r in rows if r["store"] != missing])

    def test_unequal_slot_steps_are_distinct_from_the_unattributed_column(self):
        data = cached("X1")
        door = [row for row in data["witnesses"] if row["slot"] == "1658" and row["origin"] == "immediate"]
        self.assertEqual([(r["store"], r["at"]) for r in door], [("81E6EE", "86D8C7")])
        columns = [n for n, row in enumerate(data["witnesses"]) if row["slot"] == "1988"]
        self.assertEqual(len(columns), 4)
        self.assertTrue(set(columns) <= set(data["controls"]))
        for key, value in (("origin", "immediate"), ("slot", "1989")):
            rows = deepcopy(data["witnesses"])
            rows[columns[0]][key] = value
            with self.subTest(field=key), self.assertRaises(ValueError):
                sample.report("X1", self.images["X1"], rows)
        self.assertFalse(sample.valid_slot("X1", 0x1659))
        self.assertFalse(sample.valid_slot("X1", 0x1668))

    def test_bounds_include_the_last_pixel_only(self):
        for game, image in self.images.items():
            box = cached(game)["boxes"][0]
            for field in ("x", "y", "halfWidth", "halfHeight"):
                changed = dict(box)
                changed[field] += 1
                with self.subTest(game=game, field=field), self.assertRaisesRegex(ValueError, "boundary"):
                    sample.edges(game, image, int(box["at"], 16), changed)


if __name__ == "__main__":
    unittest.main()
