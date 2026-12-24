import hashlib
import json
from pathlib import Path
import tempfile
import unittest
from unittest.mock import patch

import build_regression_inventory as inventory


class RegressionInventoryTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.addCleanup(self.temp.cleanup)
        self.root = Path(self.temp.name)
        (self.root / "docs/development").mkdir(parents=True)
        (self.root / "Tests").mkdir()
        self.receipt = self.root / "docs/validation.json"
        self.receipt.write_bytes(b'{"verified":true}\n')
        self.source = self.root / "Tests/BehaviorTests.cs"
        self.source.write_bytes(b"void PreservesBehavior() {}\n")
        (self.root / "Tests/Tests.csproj").write_text(
            "<Project><PropertyGroup><IsTestProject>true</IsTestProject></PropertyGroup></Project>", encoding="utf-8")
        digest = lambda path: hashlib.sha256(path.read_bytes()).hexdigest().upper()
        review = dict(id="behavior", receipt="docs/validation.json", receiptSha256=digest(self.receipt),
                      testSource="Tests/BehaviorTests.cs", testSourceSha256=digest(self.source),
                      coverageReview="mapped-partial", methods=["PreservesBehavior"])
        (self.root / "docs/development/regression-coverage-review.json").write_text(
            json.dumps(dict(cases=[review])), encoding="utf-8")
        self.addCleanup(patch.stopall)
        patch.object(inventory, "ROOT", self.root).start()

    def test_line_endings_do_not_invalidate_an_unchanged_review(self):
        self.source.write_bytes(self.source.read_bytes().replace(b"\n", b"\r\n"))
        self.assertEqual("mapped-partial", inventory.build_inventory()["records"][0]["coverageReview"])

    def test_changed_assertion_source_requires_a_new_review(self):
        self.source.write_text("void RemovedBehavior() {}\n", encoding="utf-8")
        record = inventory.build_inventory()["records"][0]
        self.assertEqual("review-stale", record["coverageReview"])
        self.assertEqual([], record["automatedCases"])

    def change_reviews(self, mutate):
        path = self.root / "docs/development/regression-coverage-review.json"
        doc = json.loads(path.read_text(encoding="utf-8"))
        mutate(doc["cases"])
        path.write_text(json.dumps(doc), encoding="utf-8")

    def test_retired_policy_never_counts_as_a_current_test(self):
        self.change_reviews(lambda cases: cases[0].update(coverageReview="superseded-policy"))
        for source_exists in (True, False):
            if not source_exists:
                self.source.unlink()
            record = inventory.build_inventory()["records"][0]
            self.assertEqual("superseded-policy", record["coverageReview"])
            self.assertEqual([], record["automatedCases"])
        self.receipt.write_bytes(b"{}")
        self.assertEqual("review-stale", inventory.build_inventory()["records"][0]["coverageReview"])

    def test_retired_policy_cannot_hide_an_active_review_for_the_same_receipt(self):
        self.change_reviews(lambda cases: cases.append(dict(cases[0], id="old", coverageReview="superseded-policy")))
        record = inventory.build_inventory()["records"][0]
        self.assertEqual("mapped-partial", record["coverageReview"])
        self.assertEqual(["behavior"], record["automatedCases"])

    def test_a_typo_in_a_reviewed_method_is_stale_even_when_the_source_hash_matches(self):
        self.change_reviews(lambda cases: cases[0].update(methods=["PreservesBehavior", "MissingBehavior"]))
        record = inventory.build_inventory()["records"][0]
        self.assertEqual("review-stale", record["coverageReview"])
        self.assertEqual([], record["automatedCases"])

    def test_duplicate_review_ids_are_ambiguous(self):
        self.change_reviews(lambda cases: cases.append(dict(cases[0])))
        with self.assertRaisesRegex(ValueError, "Duplicate review id: behavior"):
            inventory.build_inventory()

    def test_new_historical_receipt_remains_explicitly_unreviewed(self):
        (self.root / "docs/other-validation.md").write_text("Manual evidence", encoding="utf-8")
        records = inventory.build_inventory()["records"]
        record = next(row for row in records if row["artifact"] == "docs/other-validation.md")
        self.assertEqual("pending", record["coverageReview"])

    def test_nested_test_projects_are_discovered_and_build_outputs_ignored(self):
        nested = self.root / "tools/Other.Tests"
        nested.mkdir(parents=True)
        (nested / "Other.Tests.csproj").write_bytes((self.root / "Tests/Tests.csproj").read_bytes())
        (nested / "OtherTests.cs").write_text("test", encoding="utf-8")
        (nested / "obj").mkdir()
        (nested / "obj/GeneratedTests.cs").write_text("generated", encoding="utf-8")
        result = inventory.build_inventory()
        self.assertEqual(2, result["managedTestProjectCount"])
        self.assertEqual(2, result["managedTestFileCount"])


if __name__ == "__main__":
    unittest.main()
