"""Recorded controller comparisons for the X2 Overdrive Ostrich handoff."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_ostrich_runner as audit


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2RunnerComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.samples = audit.native()
        cls.records, cls.hashes = audit.visits.recorded(audit.DEST, audit.CASES)

    def test_replay_recording(self):
        audit.asm.verify(audit.documents(self.samples, self.records, self.hashes), audit.DEST)

    def test_host_admission_and_signal_are_independent(self):
        result = audit.analyze(self.samples, self.records)
        for case, wait, signal, fall, delta in (("cpu", 142, 172, 173, 0), ("host", 144, 174, 174, 91),
                                                ("jump-now", 143, 173, 173, 90), ("slot-order", 142, 172, 173, 0)):
            r = result[case]
            self.assertEqual((wait, signal, fall, [6226, 775, -768]),
                             (r["firstWait"], r["signal"], r["fall"], r["body"]))
            if case != "cpu":
                self.assertEqual(delta, r["different"]["x"])
        self.assertEqual({"marker": dict(t=172, cpu=0, managed=128)}, result["slot-order"]["first"])
        self.assertEqual(2, result["slot-order"]["different"]["marker"])

    def test_reject_missing_or_repeated_visits_and_changed_host_order(self):
        changed = deepcopy(self.records)
        changed["host"][7][0] = 6
        with self.assertRaisesRegex(ValueError, "visit"):
            audit.analyze(self.samples, changed)
        lost = deepcopy(self.records)
        lost["slot-order"][172][audit.COLUMNS.index("signal")] = 0
        with self.assertRaisesRegex(ValueError, "publication"):
            audit.analyze(self.samples, lost)
        with self.assertRaisesRegex(ValueError, "order"):
            audit.check_order("Runner.Initialize(result)")


if __name__ == "__main__":
    unittest.main()
