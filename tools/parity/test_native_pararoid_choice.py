"""Inspect the committed seed and returned choice separately."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_pararoid_choice as study


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class PararoidChoiceComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rows = study.native()
        cls.measured, cls.hashes = study.visits.recorded(study.DEST, study.CASES)
        cls.results = study.analyze(cls.rows, cls.measured)

    def test_original_choice_can_survive_two_mismatches(self):
        study.asm.verify(study.documents(self.rows, self.measured, self.hashes), study.DEST)
        stored, accumulator, emissions, combined = study.CASES[:4]
        self.assertEqual(self.rows[combined], self.measured[combined])
        expected = {stored: (12949, 12949, 0, 2), accumulator: (12949, 10645, 6, 6),
                    emissions: (958, 958, 0, 2), combined: (958, 12734, 0, 2)}
        for key, values in expected.items():
            row = self.measured[key][83]
            self.assertEqual((row[2], row[3], row[7], row[4]), values)
            self.assertEqual([r[0] for r in self.measured[key] if r[3] != -1], [19124])
        self.assertEqual((self.results[stored]["first"], self.results[stored]["firstAction"]), (19041, None))
        self.assertEqual(self.results[stored]["different"]["seed"], 148)
        self.assertEqual(self.results[emissions]["changedRows"], 1)
        self.assertEqual(self.results[emissions]["first"], 19124)
        change = self.results[accumulator]
        self.assertEqual(change["firstAction"], 19124)
        self.assertEqual((change["different"]["action"], change["different"]["y256"]), (65, 54))

    def test_synchronized_control_distinguishes_the_return_word(self):
        stored, accumulator = study.CASES[-2:]
        self.assertEqual(self.rows[accumulator], self.measured[accumulator])
        diff = self.results[stored]["different"]
        self.assertEqual({k: v for k, v in diff.items() if v}, dict(draw=1, action=11, script=11, upward=10))
        expected, observed = self.rows[stored], self.measured[stored]
        self.assertEqual(expected[0][:5], [19342, 41, 0x44F6, 0x16F6, 6])
        self.assertEqual(observed[0][:5], [19342, 41, 0x44F6, 0x44F6, 2])
        self.assertEqual((expected[1][13], observed[1][13]), (1280, 1024))

    def test_reject_incomplete_or_impossible_rows(self):
        for key in study.CASES:
            with self.subTest(case=key), self.assertRaises(ValueError):
                study.analyze(self.rows, {**self.measured, key: self.measured[key][:-1]})
        for index, bad in ((0, 19040), (1, 251), (2, 65536), (3, -2), (4, 3), (5, 8), (6, 1),
                           (7, 2), (8, 4), (9, 1), (10, -1), (11, 1 << 24), (12, 32768), (13, False)):
            with self.subTest(index=index), self.assertRaises(ValueError):
                malformed = deepcopy(self.measured)
                malformed[study.CASES[0]][0][index] = bad
                study.analyze(self.rows, malformed)
        with self.assertRaises(ValueError):
            study.analyze({}, self.measured)


if __name__ == "__main__":
    unittest.main()
