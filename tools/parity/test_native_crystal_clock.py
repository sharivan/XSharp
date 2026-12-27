"""Boundaries for X2 charged Crystal Hunter clock and buffer comparisons."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_crystal_clock as study


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class CrystalClockComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.samples = study.native()
        cls.records, cls.hashes = study.visits.recorded(study.DEST, study.CASES)

    def test_reproduction_and_late_spawn_offset(self):
        docs = study.documents(self.samples, self.records, self.hashes)
        study.asm.verify(docs, study.DEST)
        report = study.analyze(self.samples, self.records)
        clock = report["crystal2-clock"]
        self.assertEqual(clock["cpu"], dict(lock=1, slow=180, skip=181, pending=660, retired=662, advances=423))
        self.assertEqual(clock["managed"], dict(lock=0, slow=179, skip=180, pending=659, retired=661, advances=423))
        self.assertEqual(clock["changedRows"], 662)
        self.assertEqual(clock["different"], dict(t=0, admitted=482, advances=241, present=1,
                                                  transition=180, slow=241, gate=483, cleanup=2,
                                                  playerFree=2, cameraFree=2))
        self.assertEqual(report["crystal2-delayed"]["changedRows"], 0)

    def test_row_223_changes_only_when_the_offset_crosses_a_page(self):
        report = study.analyze(self.samples, self.records)
        self.assertEqual(report["crystal2-warp-784"]["changedRows"], 0)
        observed = report["crystal2-warp-768"]
        self.assertEqual(observed["prefixChanges"], [])
        self.assertEqual(observed["changedRows"], 52)
        self.assertEqual(observed["different"], dict(build=0, remaining=0, parity=0, pulse=0, spread=0,
                                                     first223=44, second223=45))
        self.assertEqual(observed["active223"], [[t, 1015 + (t - 66) % 16, 759 + (t - 66) % 16]
                                                  for t in range(66, 181) if (t - 66) % 16 < 6])

    def test_truncated_or_inconsistent_trials_are_rejected(self):
        for case, index, column, value in (("crystal2-clock", 0, 0, 1), ("crystal2-clock", 2, 1, 2),
                                            ("crystal2-delayed", 4, 2, 3), ("crystal2-delayed", 6, 6, 256),
                                            ("crystal2-warp-768", 17, 2, 3), ("crystal2-warp-768", 4, 3, True),
                                            ("crystal2-warp-784", 2, 6, -1), ("crystal2-warp-784", 0, 8, 1 << 31)):
            with self.subTest(case=case, column=column), self.assertRaises(ValueError):
                records = deepcopy(self.records)
                records[case][index][column] = value
                study.analyze(self.samples, records)
        for key in study.CASES:
            with self.subTest(truncated=key), self.assertRaises(ValueError):
                study.analyze(self.samples, {**self.records, key: self.records[key][:-1]})
        with self.assertRaises(ValueError):
            study.analyze({}, self.records)


if __name__ == "__main__":
    unittest.main()
