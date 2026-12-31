"""Prevent double counting of the late X2 rematch and finale reports."""
from copy import deepcopy
from hashlib import sha256
import json
import os
import unittest

import native_field_addendum as study


class Addendum(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rows = json.loads(study.DEST.read_bytes())

    def test_source_and_local_links(self):
        payload = study.DEST.read_text(encoding="utf-8").encode()
        self.assertEqual(sha256(payload).hexdigest(), "8b9595ae326eef09aca32117bd712f35213046953c5b7bfceb73557667529deb")
        page = study.render(self.rows)
        self.assertEqual(page, study.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for item in self.rows["rows"]:
            self.assertEqual(page.count(f"[{item['id']}]({study.BASE}{study.SOURCE}#L{item['line']})"), 1)

    def test_union_preserves_the_old_register_and_three_shared_ids(self):
        old = set(study.CASES)
        new = {x["id"] for x in self.rows["rows"]}
        self.assertEqual((len(old), len(new), len(old | new)), (430, 13, 440))
        self.assertEqual(old & new, {"B220", "B227", "B275"})
        self.assertEqual(new-old, {f"B{i}" for i in range(400, 410)})

    def test_wrong_revision_or_shifted_cells(self):
        for change in ({"revision": "master"}, {"blob": "0"*40}, {"rows": self.rows["rows"][:-1]}):
            with self.assertRaises(ValueError):
                study.validate(dict(self.rows, **change))
        for attr, replacement in (("id", "B220"), ("line", 788), ("resultSHA256", "a"), ("topic", " ")):
            rows = deepcopy(self.rows)
            rows["rows"][2][attr] = replacement
            with self.assertRaises(ValueError):
                study.validate(rows)

    def test_fail_on_shifted_or_newly_added_reports(self):
        source = "\n"*788 + "\n".join(f"| {case} | Subject | To verify |" for case in study.ORDER)
        self.assertEqual(len(study.parse(source)["rows"]), 13)
        for wrong in ("\n"+source, source+"\n| B410 | Subject | More |", source.replace("B405", "B404")):
            with self.assertRaises(ValueError):
                study.parse(wrong)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_FIELD_SOURCE"), "Full source history required")
    def test_pinned_git_object(self):
        self.assertEqual(study.from_git(), self.rows)


if __name__ == "__main__":
    unittest.main()
