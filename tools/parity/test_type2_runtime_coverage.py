"""Check the published route counts against the native type 2 inventory."""
from collections import Counter
import json
from pathlib import Path
import re
import unittest


LEVELS = Path(__file__).resolve().parents[2] / "docs/levels"


class Type2RuntimeCoverageTests(unittest.TestCase):
    def test_dispatch_and_placement_totals_match_the_reviewed_matrix(self):
        games = json.loads((LEVELS / "native-event-handlers-source.json").read_text(encoding="utf-8-sig"))["games"]
        report = (LEVELS / "type2-runtime-coverage.md").read_text(encoding="utf-8")
        sections = dict(re.findall(r"^## (X[123])\n(.*?)(?=^## |\Z)", report, re.M | re.S))
        self.assertEqual(set(sections), {game["game"] for game in games})
        totals = Counter()
        for game in games:
            name = game["game"]
            handlers = {row["eventId"]: row["entry"] for row in game["handlers"]}
            counts = Counter(row["eventId"] for level in game["levels"] for row in level["placements"])
            rows = re.findall(r"^\| `([\dA-F]{2})` \| `([\dA-F]{2}:[\dA-F]{4})` \| (\d+) "
                              r"\| (Direct|Shared|Partial|Open) \| [^|]+ \|$", sections[name], re.M)
            with self.subTest(game=name):
                self.assertEqual([row[0] for row in rows], sorted(counts))
                for selector, address, count, _ in rows:
                    self.assertEqual(address.replace(":", ""), handlers[selector])
                    self.assertEqual(int(count), counts[selector])
                unplaced = re.findall(r"`([\dA-F]{2})` → `([\dA-F]{2}):([\dA-F]{4})`", sections[name])
                self.assertEqual([(key, bank + addr) for key, bank, addr in unplaced],
                                 [(key, addr) for key, addr in handlers.items() if key not in counts and addr])
                returns = re.findall(r"^IDs (.*) return immediately", sections[name], re.M)
                self.assertEqual(re.findall(r"`([\dA-F]{2})`", " ".join(returns)),
                                 [key for key, addr in handlers.items() if addr is None])
                calls = [target for target in handlers.values() if target]
                stats = Counter(entries=len(handlers), calls=len(calls), returns=len(handlers) - len(calls),
                                targets=len(set(calls)), streams=len(game["levels"]),
                                placed=len(counts), placed_targets=len({handlers[key] for key in counts}),
                                records=sum(counts.values()))
                for selector, _, _, route in rows:
                    stats[route] += 1
                    stats[route + "_rows"] += counts[selector]
                totals.update(stats)
                bank = game["directory"]
                self.check_summary(report, name, f"`{bank[:2]}:{bank[2:]}`", stats)
        self.check_summary(report, "Total", "—", totals)

    def check_summary(self, report, name, directory, stats):
        dispatch = [stats[key] for key in ("entries", "calls", "returns", "targets", "streams", "placed", "placed_targets")]
        self.assertIn(f"| {name} | {directory} | " + " | ".join(map(str, dispatch)) + " |", report)
        routes = [f"{stats[key]} ({stats[key + '_rows']})" for key in ("Direct", "Shared", "Partial", "Open")]
        self.assertIn(f"| {name} | {stats['placed']} ({stats['records']}) | " + " | ".join(routes) + " |", report)
