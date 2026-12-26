"""X1 stage 09 numeric admission, named registration and the Ball de Voux control."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_zero_admission as admission


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the pinned X1 cartridge")
class ZeroAdmission(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.measured, cls.hashes = admission.visits.recorded(admission.DEST, admission.CASES)

    def test_two_first_scan_claims_and_one_explicit_slot_rebuild_the_packet(self):
        native = admission.native()
        self.assertEqual(native["zero09_2"],
                         [[2, 51, 0, 160, 1296, 0x859CF8, 3, 0x88A382, 1, 2, 12, 0xD01A, 127]])
        self.assertEqual(native["zero09_3"],
                         [[3, 51, 0, 160, 2320, 0x859CFF, 0, 0x88A382, 1, 2, 12, 0xD01A, 127]])
        self.assertEqual(native["zero09_32"],
                         [[32, 39, 128, 2130, 1728, 0x859DE1, -1, 0x82D1DE, 1, 6, 0, 0xCD52, 4]])
        files = admission.documents(native, self.measured, self.hashes)
        admission.asm.verify(files, admission.DEST, False)

    def test_historical_registration_control_distinguishes_the_named_factory(self):
        result = admission.analyze(admission.native(), self.measured)
        self.assertTrue(all(row["managed"]["enabled"] == row["managed"]["zeroNamed"] == 1
                            for row in result.values()))
        for case in ("zero09_2", "zero09_3"):
            managed = result[case]["managed"]
            self.assertEqual([managed[k] for k in ("registered", "created", "zero", "direct", "registry", "actor")],
                             [0, 0, 0, 0, 0, 0])
        control = result["zero09_32"]["managed"]
        self.assertEqual([control[k] for k in ("registered", "created", "ball", "direct", "registry", "actor")],
                         [1, 2, 1, 1, 1, 1])

    def test_disallow_swapped_rows_missing_control_and_invalid_outcomes(self):
        native = admission.native()
        for column, value in (("index", 3), ("y", 2320), ("subtype", 128), ("zero", 1),
                              ("zeroNamed", 2), ("actor", 1), ("enabled", True)):
            changed = deepcopy(self.measured)
            changed["zero09_2"][0][admission.MANAGED.index(column)] = value
            with self.subTest(column=column), self.assertRaises(ValueError):
                admission.analyze(native, changed)
        changed = deepcopy(self.measured)
        del changed["zero09_32"]
        with self.assertRaises(ValueError):
            admission.analyze(native, changed)
        native["zero09_3"][0][admission.NATIVE.index("checkpoint")] = 3
        with self.assertRaises(ValueError):
            admission.analyze(native, self.measured)


if __name__ == "__main__":
    unittest.main()
