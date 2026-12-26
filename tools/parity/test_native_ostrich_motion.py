"""Recorded .NET and CPU regressions for the Overdrive Ostrich charge."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_ostrich_motion as audit


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2ChargeComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.samples = audit.native(audit.asm.load_game("X2"))
        cls.records, cls.hashes = audit.visits.recorded(audit.DEST, audit.CASES)

    def test_replay_recording(self):
        audit.asm.verify(audit.documents(self.samples, self.records, self.hashes), audit.DEST)

    def test_positions_match_while_run_shape_and_coincident_commands_differ(self):
        result = audit.analyze(self.samples, self.records)
        self.assertEqual(1118, sum(v["compared"] for v in result.values()))
        double = {"hop-right": 86, "hop-left": 90, "marker-right": 61, "marker-left": 61}
        for key, entry in result.items():
            expected = {}
            self.assertEqual(entry["cpu"]["visits"], entry["managed"]["visits"])
            self.assertEqual(entry["cpu"]["transitions"], entry["managed"]["transitions"])
            if entry["action"] == 4:
                expected["shape"] = 42
                self.assertEqual(dict(t=1, cpu=0xCF10, managed=0xCF06), entry["first"]["shape"])
            if key in double:
                expected.update(commandCount=1, firstCommand=1, secondCommand=1)
                self.assertIn([double[key], 112, 114], entry["cpu"]["commands"])
                self.assertIn([double[key], 114], entry["managed"]["commands"])
            else:
                self.assertEqual(entry["cpu"]["commands"], entry["managed"]["commands"])
            self.assertEqual(expected, entry["differences"])

    def test_reject_missing_case_repeated_visit_or_inconsistent_queue(self):
        changed = dict(self.records)
        del changed["hop-left"]
        with self.assertRaisesRegex(ValueError, "eight cases"):
            audit.analyze(self.samples, changed)
        changed = deepcopy(self.records)
        changed["hop-right"][3][0] = 2
        with self.assertRaisesRegex(ValueError, "visit"):
            audit.analyze(self.samples, changed)
        changed = deepcopy(self.records)
        changed["hop-right"][86][audit.COLUMNS.index("commandCount")] = 2
        with self.assertRaisesRegex(ValueError, "command row"):
            audit.analyze(self.samples, changed)


if __name__ == "__main__":
    unittest.main()
