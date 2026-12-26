"""Real X2 slope probes against the recorded device-free managed player."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_snail_slide as audit


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2SnailSlideComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.samples = audit.native()
        cls.records, cls.hashes = audit.visits.recorded(audit.DEST, audit.CASES)

    def test_recorded_documents(self):
        audit.asm.verify(audit.documents(self.samples, self.records, self.hashes), audit.DEST)

    def test_prior_sample_changes_cpu_start_and_left_base_changes_final_position(self):
        result = audit.analyze(self.samples, self.records)
        for key, entry in result.items():
            with self.subTest(case=key):
                cpu, host = entry["cpu"], entry["managed"]
                armed = entry["preSampled"]
                self.assertEqual((cpu["firstMove"], host["firstMove"]), (1 if armed else 2, 1))
                self.assertEqual((entry["differentVisits"]["vx"], entry["differentVisits"]["vy"]), ([], []))
                self.assertEqual(host["dx"][1], entry["direction"] * 1016)
                if entry["direction"] > 0:
                    self.assertEqual(cpu["bases"], [5, 13] if armed else [6])
                    self.assertEqual(entry["differentVisits"]["x"], [] if armed else list(range(1, 14)))
                    self.assertEqual(cpu["x13"] - host["x13"], 0 if armed else -1016)
                    self.assertEqual(cpu["slope"][1:], [1024] * 13)
                    self.assertEqual(host["slope"][1:], [1016] * 13)
                else:
                    self.assertEqual(cpu["bases"], [5, 6] if armed else [6, 7])
                    self.assertEqual(entry["differentVisits"]["x"], list(range(7 if armed else 1, 14)))
                    self.assertEqual((cpu["x13"], host["x13"]), (1852 * 256 + 120, 1852 * 256 + 136))
                    self.assertEqual(host["material"][6:8], [0xB9, 0x3B])
                    self.assertEqual(host["flat"][6:9], [0, -1000, 0])
                    self.assertEqual(host["dx"][6:9], [-1016, -1000, 0])
                    base = 6 if armed else 7
                    self.assertEqual(cpu["material"][base:base + 2], [0x81, 0x3B])
                    self.assertEqual(cpu["dx"][base:base + 3], [-1016, -1016, 0])

    def test_evidence_guards(self):
        for column, index, message in (("x", 0, "initial"), ("flat", 0, "initial"), ("visit", 2, "visit"),
                                       ("dx", 7, "displacement"), ("standing", 6, "contact")):
            with self.subTest(column=column):
                bad = deepcopy(self.records)
                bad["snail--1-1"][index][audit.MANAGED.index(column)] += 1
                with self.assertRaisesRegex(ValueError, message):
                    audit.analyze(self.samples, bad)
        with self.assertRaisesRegex(ValueError, "directions"):
            audit.analyze(self.samples, {})


if __name__ == "__main__":
    unittest.main()
