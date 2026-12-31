"""Guard the fields in the pinned registers independently of the current checkout."""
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
                                                   "Testing": 76, "Unlabelled": 132})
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
                         "b1a3ba2d631f54986c1db21628c3981c1608f8c2062c94a1e71320bd0a81a37e")

    def test_inline_dispositions_remain_findable_after_a_link_moves(self):
        statuses = {r["id"]: r["status"] for r in self.data["rows"]}
        page = progress.render(self.data)
        delta = page.split("## Edits since ")[1].split("## Research controls")[0]
        self.assertIn(progress.PRIOR, delta)
        for key in progress.REVISED:
            self.assertIn(f"[{key}](", delta)
        self.assertIn("B355 explicitly remains partial", delta)
        self.assertEqual([statuses[k] for k in progress.MOVED], ["Unlabelled"] * 10)

    def test_offline_revision_diff_rejects_lost_text_and_misassigned_status(self):
        old, new = [], []
        for key in progress.CASES:
            old.append(f"| {key} | Actor | " + ("Testing. " if key in progress.MOVED else "") + "Base. |")
            if key in progress.REVISED:
                status = "Partial" if key == "B355" else "Testing"
                new.append(f"| {key} | Actor | [Field report](doc.md). {status}. Revised. |")
            else:
                new.append(old[-1])
        a, b = "\n".join(old), "\n".join(new)
        progress.check_revision(a, b)
        for bad in (b.replace("Partial.", "Testing."), b.replace("Base.", "New.", 1),
                    b.replace("[Field report]", "[Ref]", 1)):
            with self.assertRaises(ValueError):
                progress.check_revision(a, bad)

    def test_changed_results_with_unchanged_labels(self):
        before, after = [], []
        for key in progress.CASES:
            row = f"| {key} | Actor | Testing. Base. |"
            before.append(row)
            after.append(row.replace("Base.", "Updated.") if key in progress.LATEST else row)
        a, b = "\n".join(before), "\n".join(after)
        progress.check_latest(a, b)
        for bad in (b.replace("Updated.", "Base.", 1), b.replace("Base.", "Updated.", 1),
                    b.replace("Testing.", "Partial.", 1), b.replace("Actor", "Other", 1), "\n" + b):
            with self.assertRaises(ValueError):
                progress.check_latest(a, bad)
        section = progress.render(self.data).split("## Edits since ")[1].split("## Earlier edits")[0]
        recent, prior = section.split("## Previous edits")
        self.assertIn(progress.BEFORE_TURN, recent)
        self.assertIn(progress.BEFORE_SUPPORT, recent)
        self.assertIn("1,880", recent)
        self.assertIn("5,510", recent)
        self.assertIn("2,544", recent)
        self.assertIn("field-addendum-2026-12-31.md", recent)
        self.assertIn(progress.BEFORE_DASH, prior)
        self.assertIn("1,840", recent)
        self.assertIn("525", recent)
        self.assertIn("1,760", prior)
        self.assertEqual(progress.LATEST, ("P01", "P02"))
        self.assertIn("8,824", recent)
        for key in progress.LATEST:
            self.assertIn(f"[{key}](", recent)
            self.assertIn(f"[{key}](", prior)

    def test_historical_changes_cannot_substitute_for_the_current_pair(self):
        earlier = [f"| {k} | Actor | Testing. Base. |" for k in progress.CASES]
        changes = [s.replace("Base.", "Initial.") if k in progress.PRIOR_EDITS else s
                   for k, s in zip(progress.CASES, earlier)]
        a, b = "\n".join(earlier), "\n".join(changes)
        progress.check_latest(a, b, progress.PRIOR_EDITS)
        with self.assertRaises(ValueError):
            progress.check_latest(a, b)
        section = progress.render(self.data).split("## Earlier edits")[1]
        self.assertIn(progress.INTERMEDIATE, section)
        self.assertEqual(len(progress.PRIOR_EDITS), 15)
        for key in progress.PRIOR_EDITS:
            self.assertIn(f"[{key}](", section)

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
