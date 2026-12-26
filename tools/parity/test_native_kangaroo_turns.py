"""Keep input coverage complete and the state comparison independent of physics."""
from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_kangaroo_turns as turns


class KangarooTurns(unittest.TestCase):
    def setUp(self):
        self.rows, self.hashes = turns.recorded()

    def test_reject_missing_facing_or_sample_and_non_numeric_values(self):
        for mutation in (lambda r: r.pop((0, 3, 128)), lambda r: r[0, 1, 0].pop(),
                         lambda r: r[64, 2, 64][2].__setitem__(2, True),
                         lambda r: r[0, 1, 128][1].__setitem__(0, 0)):
            rows = deepcopy(self.rows)
            mutation(rows)
            with self.assertRaises(ValueError):
                turns.validate(rows, True)

    def test_accept_full_agreement_and_isolate_late_turn_without_comparing_position_to_speed(self):
        baseline = {k: [[a, 1, d, 4224*256] for a, d, *_ in rows] for k, rows in self.rows.items()}
        self.assertTrue(all(row["firstDifference"] is None
                            for row in turns.report(baseline, self.rows, {})["cases"]))
        baseline[0, 1, 0][2][2] ^= 64
        case = turns.report(baseline, self.rows, {})["cases"][0]
        self.assertEqual(case["firstDifference"], 3)
        self.assertEqual(case["visits"][2]["different"], ["facing"])

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Set X3 USA")
    def test_complete_comparison_including_shot_and_jump_on_both_turns(self):
        observed = turns.native(turns.asm.load_game("X3"))
        docs = turns.documents(observed, self.rows, self.hashes)
        self.assertEqual(set(self.hashes), set(turns.FILES))
        cases = json.loads(docs["comparison.json"])["cases"]
        self.assertEqual(len(cases), 18)
        self.assertEqual(sum(len(r["visits"]) for r in cases), 54)
        self.assertEqual([r[0] for r in observed[0, 1, 0]], [2, 4, 4])
        self.assertEqual([observed[0, 1, a][0][0] for a in (64, 128)], [6, 8])
        self.assertEqual([observed[64, 2, a][0][0] for a in (64, 128)], [4, 4])
        turns.asm.verify(docs, turns.DEST)


if __name__ == "__main__":
    unittest.main()
