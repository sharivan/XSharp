"""Guard the fields in the two pinned registers independently of the current checkout."""
from collections import Counter
from copy import deepcopy
from hashlib import sha256
import json
import os
import unittest

import native_field_progress as progress


class FieldProgress(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data = json.loads(progress.DEST.read_bytes())

    def test_counts_and_prior_ids_survive_the_insertion_before_b01(self):
        previous = progress.validate(self.data)
        latest = {row["id"]: row["status"] for row in self.data["rows"]}
        self.assertEqual(Counter(latest.values()), {"Covered": 193, "Partial": 29,
                                                   "Testing": 86, "Unlabelled": 122})
        self.assertEqual(len(previous), 199)
        self.assertEqual(latest.keys() - previous.keys(), {"A18"} | {f"B{i}" for i in range(170, 400)})
        self.assertEqual(Counter((v, latest[k]) for k, v in previous.items() if v != latest[k]),
                         {("Testing", "Covered"): 10, ("Testing", "Partial"): 7,
                          ("Testing", "Unlabelled"): 1})
        self.assertEqual((latest["B46"], latest["B128"], latest["B195"]),
                         ("Unlabelled", "Unlabelled", "Partial"))

    def test_offline_map_and_source_lines(self):
        page = progress.render(self.data)
        self.assertEqual(page, progress.PAGE.read_text(encoding="utf-8"))
        for row in self.data["rows"]:
            if row["status"] in ("Testing", "Partial"):
                self.assertIn(f"[{row['id']}]({progress.URL}#L{row['line']})", page)
        self.assertEqual(sha256(progress.DEST.read_text(encoding="utf-8").encode()).hexdigest(),
                         "a66a05e09fc443c2e5c5475a910f04079b63f8472c3f8b90d6650af0a6707b29")

    def test_reject_incomplete_reordered_and_ambiguous_inputs(self):
        for key, value in (("revision", "origin/master"), ("blob", "0" * 40), ("path", "other.md")):
            with self.assertRaises(ValueError):
                progress.validate(dict(self.data, **{key: value}))
        for field, value in (("status", "Fixed"), ("line", True), ("line", 0), ("id", "B400")):
            bad = deepcopy(self.data)
            bad["rows"][1][field] = value
            with self.assertRaises(ValueError):
                progress.validate(bad)
        with self.assertRaises(ValueError):
            progress.validate(dict(self.data, rows=self.data["rows"][:-1]))
        with self.assertRaisesRegex(ValueError, "Malformed"):
            progress.snapshot("| B17 | lost a separator |")

    def test_inline_notes_are_not_new_labels(self):
        source = ("| B01 | Body | Covered in tests. One probe. |\n"
                  "| B02 | Head | [Report](report.md). Covered in tests. |\n"
                  "| B03 | Tiles | Testing. Mixed outcome. |\n")
        self.assertEqual([r["status"] for r in progress.snapshot(source)["rows"]],
                         ["Covered", "Unlabelled", "Testing"])

    @unittest.skipUnless(os.getenv("XSHARP_TEST_FIELD_SOURCE"), "Requires the pinned Git object")
    def test_source_object_and_current_lines(self):
        self.assertEqual(progress.from_git(), self.data)


if __name__ == "__main__":
    unittest.main()
