"""Keep listener timing and uninstrumented results independent in X2."""

from copy import deepcopy
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_croaker_callbacks as study


class CroakerCallbackTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data = study.read()
        cls.summary = study.describe(cls.data)["observations"]

    def test_paired_instrumented_projections_and_five_inputs(self):
        study.asm.verify(study.documents(self.data), study.DEST)
        hashes = ("9a43723583bde73681ba43e7790cde8e858e4f16d85a728b2bc0ef721d913c89",
                  "6ba48bf2384d6255e139297f4703165da6d490618a5428a2006bf8154b52c72d")
        for tag, digest, total in zip((study.PARENT, study.CHANGE), hashes, (213, 246), strict=True):
            with self.subTest(commit=tag):
                plain, events = study.project(study.trial_rows(self.data, tag))
                self.assertEqual(study.replay.digest(events), digest)
                self.assertEqual(sum(map(len, events.values())), total)
                self.assertEqual(study.check_trial(self.data, (self.data["reports"][tag], plain, events)), tag)
        for tag in study.ORDER:
            self.assertEqual(self.data["reports"][tag]["changed"], 0 if tag in study.ORDER[:2] else 8)

    def test_zero_damage_can_span_the_first_eligible_visit(self):
        old, new = (self.summary[k] for k in (study.PARENT, study.CHANGE))
        self.assertEqual(old["timeline"][0], [4, "start", 8, 12, 0, 0, 4])
        self.assertEqual(new["timeline"], [[4, "start", 0, 12, 0, 0, 12],
                                          [5, "continuing", 0, 12, 8, 1, 12],
                                          [6, "continuing", 8, 12, 8, 1, 12]])
        for key, (_, dx, gate, _) in study.hit.TRIALS.items():
            case = new["trials"][key]
            positive = dx == -32 or gate == 5
            self.assertEqual(case["bodyLoss"], [6, 35] if positive else [35])
            self.assertEqual(case["bodyFinal"], 0 if positive else 7)
            self.assertEqual(case["childLoss"], [38] if dx == -32 else [])
            self.assertEqual(case["lastChild"], 37 if dx == -32 else 44 if gate == 5 else 50)
        events = self.data["events"][study.CHANGE]["croaker-hit-1--32-0-0"]
        self.assertEqual([e[1:] for e in events if e[2] and e[1] <= 38],
                         [[36, 1, 1, 0, 3], [37, 1, 3, 5, 3], [38, 1, 1, 5, 3]])

    def test_first_contacts_at_the_center_and_outer_edges(self):
        old, new = (self.summary[k]["sweep"] for k in (study.PARENT, study.CHANGE))
        center = list(range(-11, 14))
        edges = [*range(-23, -11), *range(14, 20)]
        self.assertEqual(old["4"]["start"], [[x, 8, 12] for x in range(-20, 23)])
        self.assertEqual(new["4"]["start"], [[x, 0, 12] for x in center])
        self.assertEqual(new["5"]["continuing"], [[x, 0, 12] for x in center])
        self.assertEqual(new["5"]["canHit"], list(range(-24, 21)))
        self.assertEqual(new["5"]["damaged"], [])
        self.assertEqual(new["6"]["continuing"], [[x, 8, 12] for x in center])
        self.assertEqual(new["6"]["start"], [[x, 8, 12] for x in edges])
        self.assertEqual(new["6"]["damaged"], edges)
        self.assertEqual(new["6"]["canHit"], [-24, *center, 20])

    def test_corrupt_listener_rows_and_source_mismatches_are_rejected(self):
        tag = study.CHANGE
        plain = self.data["visits"][tag]
        report = self.data["reports"][tag]
        events = self.data["events"][tag]
        for column, value in ((-6, 9), (-5, -1), (-4, 13), (-2, 2)):
            rows = study.trial_rows(self.data, tag)
            rows[study.CASES[0]][3][column] = value
            with self.assertRaises(ValueError):
                study.project(rows)
        for altered in (dict(report, inputs={}), self.data["reports"][study.PARENT]):
            with self.assertRaises(ValueError):
                study.check_trial(self.data, (altered, plain, events))
        missing = deepcopy(events)
        missing[study.hit.EDGES].pop()
        with self.assertRaises(ValueError):
            study.check_trial(self.data, (report, plain, missing))
        data = deepcopy(self.data)
        seen = data["events"][tag][study.hit.EDGES]
        seen.insert(0, seen[0])
        with self.assertRaises(ValueError):
            study.verify(data)


if __name__ == "__main__":
    unittest.main()
