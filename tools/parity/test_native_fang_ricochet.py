"""Validate reflection, attachment and velocity independently of ROM access."""
from copy import deepcopy
import json
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_fang_ricochet as report


def samples():
    source = {name: [[t, 0, 0, 0, 0, 2, 1, 0] for t in range(14)] for name in report.CONTACT}
    measured = {name: [row + ([-1, 0] if name in report.FORCED else [1, 18])
                       for row in source[report.FORCED.get(name, name)]] for name in report.CASES}
    return source, measured


class FangRicochetReport(unittest.TestCase):
    def test_gate_agreement_is_independent_of_attachment_and_position(self):
        cpu, managed = samples()
        for row in managed["left25"]:
            row[7] = 1
            if row[0] > 0:
                row[1] = 768
        record = report.analyze(cpu, managed)
        self.assertTrue(record["left25"]["reflected"])
        self.assertEqual(record["left25"]["canHit"], 1)
        self.assertEqual(record["left25"]["attached"]["different"], 14)
        self.assertEqual(record["left25"]["position"]["first"]["t"], 1)
        self.assertEqual(record["detachLeft"]["source"], "left25")
        self.assertIsNone(record["detachLeft"]["position"]["first"])

    def test_reject_missing_or_inconsistent_contacts(self):
        for measured, name, i, value in ((True, "right25", 3, 32768), (False, "right28", 7, 3),
                                          (True, "left27", 9, -1), (True, "left25", 0, 7),
                                          (False, "right27", 4, True), (True, "detachLeft", 8, 0)):
            cpu, managed = samples()
            (managed if measured else cpu)[name][1][i] = value
            with self.assertRaises(ValueError):
                report.analyze(cpu, managed)
        cpu, managed = samples()
        bad = deepcopy(managed)
        bad["detachLeft"][0][2] = 17
        with self.assertRaises(ValueError):
            report.analyze(cpu, bad)
        del managed["right28"]
        with self.assertRaises(ValueError):
            report.analyze(cpu, managed)

    def test_replay_recorded_controls_and_first_detached_visit(self):
        measured, _ = report.visits.recorded(report.DEST, report.CASES)
        source = {name: [] for name in report.CONTACT}
        for row in (report.DEST / "native.csv").read_text(encoding="utf-8").splitlines():
            name, *values = row.split(",")
            source[name].append(list(map(int, values)))
        doc = json.loads((report.DEST / "comparison.json").read_text(encoding="utf-8"))
        self.assertEqual(report.analyze(source, measured), doc["outcomes"])
        self.assertEqual(sum(len(rows) for rows in source.values()), 84)
        self.assertEqual(source["left25"][1], [1, 7168, 832, 768, -704, 2, 1, 0])
        self.assertEqual(source["right25"][1], [1, -7168, 832, -768, -704, 2, 1, 0])
        for name, rows in source.items():
            self.assertEqual(rows[0][-1], int(name.endswith("28")))
