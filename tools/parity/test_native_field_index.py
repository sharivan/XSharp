"""Keep the field report handoff verifiable without a fetch, ROM or movie."""
from copy import deepcopy
from hashlib import sha256
import json
import os
import unittest

import native_field_index as index


class FieldEvidence(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data = json.loads(index.DATA.read_bytes())
        cls.rows = cls.data["rows"]

    def test_render_and_pin_all_ids_lines_and_labels(self):
        page = index.render(self.data)
        self.assertEqual(index.PAGE.read_text(encoding="utf-8"), page)
        self.assertEqual(len(self.rows), 186)
        self.assertEqual(sum("next" in r for r in self.rows), 38)
        ordered = "".join(f"{r['line']} {r['id']} {r['status']}\n" for r in self.rows)
        self.assertEqual(sha256(ordered.encode()).hexdigest(),
                         "6f5e85ec7be6c85292ac470e791d68cf1c45b869ca29ef0ef69e4b28cb52204b")
        for row in self.rows:
            link = f"[{row['id']}]({index.BASE}{index.REPORT}#L{row['line']})"
            self.assertEqual(page.count(link), int(row["status"] != "Covered"), row["id"])

    def test_follow_up_is_linked_without_inventing_rows(self):
        page = index.render(self.data)
        self.assertIn(index.BASE + index.REPORT + "#L52-L61", page)
        self.assertEqual(len(index.FOLLOW_UP), 3)
        for name, path, action in index.FOLLOW_UP:
            self.assertIn(f"[{name}]({index.BASE}{path}). {action}", page)
        self.assertEqual([r["status"] for r in self.rows if r["id"] in ("G03", "B41")],
                         ["Covered", "Covered"])

    def test_parse_only_source_prefixes(self):
        self.assertEqual(index.parse(
            "| ID | Request | Status |\n"
            "| P01 | READY | Partial. Covered by a later control. |\n"
            "| B90 | Receiver | Testing. |\n"
            "| A03 | Marker | Covered for one route. |\n"
            "| G12 | Facing | Open. |\n"
            "| B128 | Room | [Note](note.md) leaves replay open. |\n"),
            [dict(id=key, line=offset, status=status) for offset, (key, status) in enumerate([
                ("P01", "Partial"), ("B90", "Testing"), ("A03", "Covered"),
                ("G12", "Open"), ("B128", "Unlabelled")], 2)])

    def test_no_unreachable_evidence_or_erased_next_check(self):
        for key, bad in (
            ("next", " "), ("topic", "A | B"), ("basis", "Passed"),
            ("evidence", []), ("evidence", ["../../../../AGENTS.md"]),
            ("evidence", ["@docs/../test.md"]), ("evidence", ["README.md", "README.md"]),
            ("evidence", ["field-evidence.md"]), ("evidence", ["missing-file-for-test.md"]),
        ):
            with self.subTest(key=key, bad=bad), self.assertRaises(ValueError):
                data = deepcopy(self.data)
                next(r for r in data["rows"] if r["id"] == "B90")[key] = bad
                index.render(data)

    def test_missing_duplicate_moved_and_unlabelled_cases(self):
        for mutation in ("missing", "duplicate", "moved", "unlabelled", "pin"):
            with self.subTest(mutation=mutation), self.assertRaises(ValueError):
                data = deepcopy(self.data)
                rows = data["rows"]
                if mutation == "missing":
                    rows.pop()
                elif mutation == "duplicate":
                    rows[1]["id"] = rows[0]["id"]
                elif mutation == "moved":
                    rows[0]["line"] = rows[1]["line"]
                elif mutation == "unlabelled":
                    next(r for r in rows if r["id"] == "B128")["id"] = "B999"
                else:
                    data["revision"] = "master"
                index.render(data)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_FIELD_SOURCE"), "Requires the pinned implementation tree")
    def test_against_local_git_objects(self):
        index.check_reference(self.rows)
        changed = deepcopy(self.rows)
        changed[-1]["line"] += 1
        with self.assertRaisesRegex(ValueError, "Register mismatch"):
            index.check_reference(changed)


if __name__ == "__main__":
    unittest.main()
