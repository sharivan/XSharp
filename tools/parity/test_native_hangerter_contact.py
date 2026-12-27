"""Regress eleven X3 Hangerter pellet offsets without requiring the emulator."""
from copy import deepcopy
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_hangerter_contact as study


class HangerterContact(unittest.TestCase):
    def setUp(self):
        self.reference = study.native()
        self.rows, self.inputs = study.visits.recorded(study.DEST, study.CASES)

    def test_report_and_native_input_fingerprints(self):
        for file in study.FILES:
            if file.startswith(("tools/parity/native_hangerter_contact", "tools/parity/native_column_contacts",
                                "tools/parity/test_x3_column_contacts", "docs/parity/")):
                self.assertEqual(study.asm.source_sha256(study.asm.ROOT/file), self.inputs[file])
        study.asm.verify(study.documents(self.reference, self.rows, self.inputs), study.DEST)

    def test_contact_is_eligible_one_visit_before_damage(self):
        outcomes = study.analyze(self.reference, self.rows)
        self.assertEqual(len(outcomes), 11)
        for key, result in outcomes.items():
            with self.subTest(offset=key):
                self.assertEqual(result["differences"], [])
                self.assertEqual(result["original"], result["controller"])
                if key in ("center", "right", "left", "top", "bottom", "corner"):
                    self.assertEqual(result["eligibility"], [1, 1, 1, 0])
                    self.assertEqual(result["age"], [1, 2, 2, 2])
                    self.assertEqual(result["controller"], [[5, 0, 0, 0], [2, 0, 0, 0], [0, 1, 0, 0], [0, 0, 1, 1]])
                else:
                    self.assertEqual(result["eligibility"], [0]*4)
                    self.assertEqual(result["age"], [1, 2, 3, 4])
                    self.assertEqual(result["controller"], [[5, 0, 0, 0]]*4)

    def test_detect_early_release_and_reject_a_shifted_pellet(self):
        trial = deepcopy(self.rows)
        trial["hangerter_corner"][2][6] = 1
        self.assertEqual(study.analyze(self.reference, trial)["corner"]["differences"], [3])
        trial["hangerter_corner"][2][1] += 1
        with self.assertRaises(ValueError):
            study.analyze(self.reference, trial)
        with self.assertRaises(ValueError):
            study.analyze(self.reference, {k: r[:-1] for k, r in self.rows.items()})


if __name__ == "__main__":
    unittest.main()
