"""Verify the final coverage tables, every listing link and the limits of the counts."""
from copy import deepcopy
from pathlib import Path
import re
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_research_handoff as h


class Handoff(unittest.TestCase):
    def test_every_review_has_a_link_to_its_open_questions(self):
        data = h.documents()
        for root in ("docs", "docs/research/xsharp"):
            self.assertIn(f"git show origin/master:{root}/parity/cloud-reviews/RETOMADA.md",
                          data["research-handoff.md"])
        self.assertEqual(data["engine-checks.md"].count("](engine-findings.md#"), 59)
        self.assertEqual(data["engine-checks.md"].count(" | Sem menção | "), 3)
        self.assertEqual(data["engine-checks.md"].count(" | Em verificação | "), 2)
        self.assertEqual(data["engine-checks.md"].count(" | Adiado | "), 1)
        summary = h.ledgers()[0]["games"]
        anchors = {}
        for name, expected in data.items():
            self.assertEqual((h.DEST/name).read_text(encoding="utf-8"), expected, name)
            for link in re.findall(r"\[[^\]\n]*\]\(([^)\n ]+)\)", expected):
                path, _, fragment = link.partition("#")
                target = (h.DEST/path).resolve()
                self.assertTrue(target.is_relative_to(h.PARITY.parent) and target.is_file(), (name, link))
                # entries() already checks the literal heading on each assembly page.
                if not fragment or fragment == "open-questions":
                    continue
                if target not in anchors:
                    source = target.read_text(encoding="utf-8-sig")
                    anchors[target] = set(re.findall(r'<a id="([^"]+)">', source))
                    for heading in re.findall(r"^#+ (.*)$", source, re.MULTILINE):
                        anchors[target].add(re.sub(r"[^\w -]", "", heading.lower()).replace(" ", "-"))
                self.assertIn(fragment, anchors[target], (name, link))
        for game, row in summary.items():
            low = game.lower()
            text = data["routine-index-"+low+".md"]
            self.assertEqual(text.count("#open-questions)"), row["documents"])
            self.assertIn(row["sha1"], data["research-handoff.md"])
            self.assertIn(h.share(row["documentedBytes"], row["romBytes"]), data["research-handoff.md"])
        self.assertEqual(data["studies.md"].count("/README.md)"), len(list(h.PARITY.glob("native-*/README.md"))))

    def test_reject_mixed_revisions_overcounted_bytes_and_unobserved_paths(self):
        ledger, frontier, execution = h.ledgers()
        for mutations in ("byte", "outcome", "width", "revision", "coverage", "assignment"):
            status = deepcopy(ledger)
            paths = deepcopy(execution)
            view = paths["games"]["X2"]
            game = status["games"]["X2"]
            if mutations == "byte":
                game["documentedBytes"] += 1
            elif mutations == "outcome":
                view["bothDirections"] += 1
            elif mutations == "width":
                view["matchingWidths"] = view["reached"]+1
            elif mutations == "revision":
                view["romSha1"] = h.REVISIONS["X3"]
            elif mutations == "coverage":
                game["entriesReached"] -= 1
            else:
                status["assignments"][0]["tests"] = []
            with self.subTest(mutations), self.assertRaises(ValueError):
                h.verify(status, frontier, paths)


if __name__ == "__main__":
    unittest.main()
