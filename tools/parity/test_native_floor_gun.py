"""X2 floor contact and the recorded controller-side gun reservation."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_floor_gun as gun


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2FloorGunComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.samples = gun.native()
        cls.records, cls.hashes = gun.visits.recorded(gun.DEST, gun.CASES)

    def test_recorded_documents(self):
        gun.asm.verify(gun.documents(self.samples, self.records, self.hashes), gun.DEST)

    def test_two_independent_changes_on_the_recorded_landing(self):
        report = gun.analyze(self.samples, self.records)
        self.assertEqual(len(report), 24)
        self.assertEqual(sum(bool(row["differentVisits"]) for row in report.values()), 7)
        for key, row in report.items():
            tick = row["tick"]
            with self.subTest(key=key):
                expected = {}
                if tick == 80:
                    expected.update(pose=[80], shotY=[80])
                    self.assertEqual((row["cpu"]["pose"], row["managed"]["pose"]), (12, 14))
                    self.assertEqual((row["cpu"]["shotY"], row["managed"]["shotY"]), (937, 938))
                if row["buttons"] == "C200" and tick in (80, 81, 82, 84):
                    expected.update(facing=[tick], shotRight=[tick], shotX=[tick])
                    self.assertEqual((row["cpu"]["shotRight"], row["managed"]["shotRight"]), (1, 0))
                    self.assertEqual((row["cpu"]["shotX"], row["managed"]["shotX"]),
                                     (144, 112) if tick == 84 else (153, 103))
                self.assertEqual(row["differentVisits"], expected)
                self.assertEqual(row["cpu"]["sourceY"], 242083 if tick == 79 else 241571)
        self.assertEqual(report["x2floor-80-1"]["attempts"], 3)
        self.assertEqual(report["x2floor-83-3"]["attempts"], 1)

    def test_reject_missing_or_bad_evidence(self):
        for column, index, value, reason in (
            ("visit", 1, 40, "visit"), ("vy", 0, -1, "initial"), ("facing", 1, 3, "facing"),
            ("state", 7, 77, "state"), ("allocations", -1, 0, "request"), ("pose", -1, 15, "pose"),
            ("shotX", -1, 100, "shot"),
        ):
            with self.subTest(column=column):
                invalid = deepcopy(self.records)
                invalid["x2floor-80-0"][index][gun.MANAGED.index(column)] = value
                with self.assertRaisesRegex(ValueError, reason):
                    gun.analyze(self.samples, invalid)
        with self.assertRaisesRegex(ValueError, "timing"):
            gun.analyze(self.samples, {})
