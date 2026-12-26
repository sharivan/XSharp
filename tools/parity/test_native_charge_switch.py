"""Check the held selection reports, including exact threshold effects."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_charge_switch as study


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2ChargeSwitchComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.samples = study.native()
        cls.records, cls.hashes = study.visits.recorded(study.DEST, study.CASES)

    def test_verified_recording(self):
        study.asm.verify(study.documents(self.samples, self.records, self.hashes), study.DEST)

    def test_visible_clock_markers_and_delivery(self):
        report = study.analyze(self.samples, self.records)
        self.assertEqual(18, len(report))
        self.assertEqual(6, sum("level" in r["differentVisits"] for r in report.values()))
        self.assertEqual(8, sum("first" in r["differentVisits"] for r in report.values()))
        for key, r in report.items():
            with self.subTest(case=key):
                cpu, managed, changes = r["cpu"], r["managed"], r["differentVisits"]
                self.assertFalse({"selection", "counter", "phase", "released"} & changes.keys())
                self.assertEqual(2, cpu["selection"])
                self.assertEqual(2 if r["count"] >= 139 else 1, cpu["released"])
                if r["source"] == 2 and r["count"] < 140:
                    self.assertEqual({}, changes)
                if r["source"] != 2 and r["count"] == 49:
                    self.assertEqual([0, 0, 2], cpu["blink"])
                    self.assertEqual([4, 2, 0], managed["blink"])
                    self.assertEqual(list(range(1, 7)), changes["timer"])
                if r["count"] == 79:
                    self.assertEqual({"index"}, set(changes))
                    self.assertEqual([2, 2, 0], cpu["blink"])
                    self.assertEqual([2, 2, 2], managed["blink"])
                if r["count"] == 140:
                    self.assertEqual(([1, 1], [0, 0]), (cpu["stock"], managed["stock"]))

    def test_reject_missing_case_bad_clock_or_invalid_shot(self):
        key = study.CASES[0]
        for i in range(3):
            records = deepcopy(self.records)
            if i == 0:
                del records[key]
            elif i == 1:
                records[key][1][0] = 0
            else:
                records[key][-1][study.MANAGED.index("released")] = 3
            with self.assertRaises(ValueError):
                study.analyze(self.samples, records)
