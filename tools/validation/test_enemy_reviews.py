import json
from pathlib import Path
import re
import unittest


class EnemyReviewTests(unittest.TestCase):
    def test_each_controller_review_has_one_index_entry_and_a_real_source_note(self):
        native = Path(__file__).resolve().parents[2] / "docs/enemies/native"
        progress = json.loads((native / "conversion-progress.json").read_text(encoding="utf-8"))
        notes = [entry["ControllerReview"] for entry in progress["Entries"] if "ControllerReview" in entry]
        notes.extend(progress["AdditionalControllerReviews"])
        self.assertTrue(notes)
        self.assertEqual(len(notes), len(set(notes)))
        index = (native / "review/index.md").read_text(encoding="utf-8")
        listed = re.findall(r"^\| \[[^]]+\]\(([^)]+)\)", index, re.MULTILINE)
        self.assertCountEqual(notes, ["review/" + name for name in listed])
        self.assertIn(f"The {len(notes)} actor reviews", index)
        for game in ("X1", "X2", "X3"):
            count = sum(name.startswith(game + "-") for name in listed)
            self.assertIn(f"## {game} ({count})", index)
        for path in re.findall(r"\]\(([^)]+)\)", index):
            with self.subTest(path=path):
                self.assertTrue((native / "review" / path).is_file())
