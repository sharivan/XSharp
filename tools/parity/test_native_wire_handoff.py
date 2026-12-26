"""Controlled X2 comparisons and invalid evidence checks."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_wire_handoff as probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set X2 USA")
class WireHandoffTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.native = probe.native()
        cls.rows, cls.hashes = probe.visits.recorded(probe.DEST, probe.CASES)

    def test_reproduce_reports(self):
        probe.asm.verify(probe.documents(self.native, self.rows, self.hashes), probe.DEST)

    def test_landing_acknowledgement_retains_twenty_subsequent_visits(self):
        report, entry, _ = probe.analyze(self.native, self.rows)
        self.assertEqual(report["entry"], dict(firstTimerDifference=[0, 20, 19, 0, 0, 0, 0],
                                                visibilityDifferences=[20, 79], removalDifferences=[79],
                                                positionDifferences=[], markerDifferences=[]))
        self.assertEqual([row[2] for row in entry[2:22]], list(range(20, 0, -1)))
        self.assertEqual([row[2] for row in entry[22:]], list(range(60, -1, -1)))
        self.assertEqual([r[0] for r in entry if r[5]], [0])

    def test_return_moves_every_link_without_displacing_the_hook(self):
        report, _, rows = probe.analyze(self.native, self.rows)
        self.assertEqual(report["hookDifferences"], [])
        self.assertEqual(report["linkDifferences"], 164)
        self.assertEqual([r["visit"] for r in report["linkChanges"]], list(range(21, 41)))
        self.assertEqual(rows[20][1:4], [41, 0, 1])
        self.assertEqual(rows[21][1:4], [48, 1, 1])
        self.assertEqual(rows[21][4:], [v+7 for v in rows[20][4:]])
        self.assertEqual([next(i for i, r in enumerate(rows) if r[j] == -1) for j in range(4, 14)],
                         list(range(23, 42, 2)))
        self.assertEqual(rows[40][4:], [-1]*9+[196])
        self.assertEqual(rows[41][1:], [-1, 11, 2]+[-1]*10)

    def test_projectile_first_order_keeps_the_initial_extension_and_releases_the_links_first(self):
        result, rows = probe.compare_guard(self.native["scheduled"], self.rows["wire-scheduled"])
        self.assertEqual(probe.analyze(self.native, self.rows)[0]["scheduled"], result)
        self.assertEqual(result["hookDifferences"], [0])
        self.assertEqual(result["linkDifferences"], 158)
        self.assertEqual([x["visit"] for x in result["linkChanges"]], list(range(22, 41)))
        self.assertEqual(rows[0], [0, 208, 10, 0]+[182]*10)
        self.assertEqual(self.rows["wire-scheduled"][0], [0, 208, 0, 0]+[182]*10)
        self.assertEqual(rows[40][4:], [-1]*9+[189])
        self.assertEqual(rows[41][1:], [174, 10, 2]+[-1]*10)
        self.assertEqual(rows[42][1:], [-1, 11, 2]+[-1]*10)

    def test_malformed_entry_or_link_sequence_is_rejected(self):
        for key, i, j, bad in (("wire-entry", 0, 0, -1), ("wire-entry", 12, 5, 2),
                               ("wire-guard", 1, 0, 0), ("wire-guard", 21, 4, -2),
                               ("wire-scheduled", 8, 0, 7), ("wire-scheduled", 9, 11, -2)):
            rows = deepcopy(self.rows)
            rows[key][i][j] = bad
            with self.assertRaises(ValueError):
                probe.analyze(self.native, rows)
        other = deepcopy(self.native)
        other["guard"].pop(21)
        with self.assertRaises(ValueError):
            probe.analyze(other, self.rows)

    def test_a_new_measurement_is_not_assumed_to_match_the_historical_result(self):
        rows = deepcopy(self.rows)
        rows["wire-guard"][21][4] += 7
        result = probe.analyze(self.native, rows)[0]
        self.assertEqual(result["linkDifferences"], 163)
        self.assertEqual(result["linkChanges"][0]["links"], list(range(1, 10)))


if __name__ == "__main__":
    unittest.main()
