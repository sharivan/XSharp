"""Offline integrity checks for the shared Cloud handoff. No game data required."""
from pathlib import Path
import re
import unittest

ROOT = Path(__file__).resolve().parents[2]
NOTES = ROOT / "docs/parity/cloud-reviews"
GUIDE = NOTES / "RETOMADA.md"
REPORTS = NOTES / "field-reports-2026-12-31.md"
LOG = NOTES / "engine-followup-2026-12-31.md"


def links(page):
    for uri in re.findall(r"\]\(([^)]+)\)", page.read_text(encoding="utf-8")):
        if not uri.startswith(("https://", "http://", "#")):
            yield (page.parent / uri.split("#")[0]).resolve()


class CloudResume(unittest.TestCase):
    def test_an_older_task_can_find_the_current_handoff(self):
        for page in (ROOT / "README.md", ROOT / "docs/development/cloud-resume.md", NOTES / "README.md"):
            self.assertIn(GUIDE, set(links(page)), page)
        self.assertIn("git show origin/master:docs/parity/cloud-reviews/RETOMADA.md",
                      (ROOT / "AGENTS.md").read_text(encoding="utf-8"))
        for page in (GUIDE, NOTES / "research-handoff.md"):
            text = page.read_text(encoding="utf-8")
            for root in ("docs", "docs/research/xsharp"):
                self.assertIn(f"git show origin/master:{root}/parity/cloud-reviews/RETOMADA.md", text)

    def test_the_handoff_covers_the_latest_reports_and_the_older_registers(self):
        destinations = set(links(GUIDE))
        for page in (LOG, REPORTS, NOTES / "field-progress.md", NOTES / "field-addendum-2026-12-31.md",
                     NOTES / "windows-evidence-2026-12-31.md"):
            self.assertIn(page, destinations, page)
        ids = set()
        for row in REPORTS.read_text(encoding="utf-8").splitlines():
            if not row.startswith("| B"):
                continue
            _, label, detail, follow_up, _ = row.split("|")
            self.assertTrue(detail.strip() and follow_up.strip(), row)
            for item in re.findall(r"\bB(\d+)\b", label):
                self.assertNotIn(int(item), ids, row)
                ids.add(int(item))
        self.assertEqual(ids, {361, 362, *range(416, 453)})

    def test_local_evidence_is_reachable_from_a_clean_checkout(self):
        for page in (GUIDE, REPORTS, LOG):
            for target in links(page):
                with self.subTest(page=page.name, target=target.name):
                    self.assertTrue(target.is_relative_to(ROOT), target)
                    self.assertTrue(target.is_file(), target)


if __name__ == "__main__":
    unittest.main()
