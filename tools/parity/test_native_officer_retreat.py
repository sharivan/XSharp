"""Controlled X3 comparisons and invalid evidence checks."""
from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_officer_retreat as probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Set X3 USA")
class OfficerRetreatTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.native = probe.native()
        cls.rows, cls.hashes = probe.visits.recorded(probe.DEST, probe.CASES)

    def test_reproduce_reports(self):
        probe.asm.verify(probe.documents(self.native, self.rows, self.hashes), probe.DEST)

    def test_native_decision_and_actual_release_have_different_clocks(self):
        data = probe.analyze(self.native, self.rows)["officer-175"]
        for name, upper in (("Bit", 46), ("Byte", 44)):
            rows = data[name]
            self.assertEqual(len(rows), 8)
            for phase, record in enumerate(rows):
                self.assertEqual(record["nativeUpper"], upper-phase)
                self.assertEqual(record["nativeRelease"], upper-phase+32)
                self.assertEqual(record["controllerExit"], 46)
                self.assertTrue(-71 <= record["nativeY"] < -48)
        self.assertIsNone(data["Bit"][0]["firstY"])
        self.assertEqual(data["Bit"][0]["nativeY"], -70)
        self.assertEqual(data["Byte"][0]["nativeY"], -54)
        self.assertEqual(data["Byte"][0]["controllerAtUpper"], -54)
        self.assertEqual(data["Byte"][0]["controllerY"], -86)
        self.assertEqual(data["Byte"][3]["firstY"], [1, 134, 137])
        self.assertEqual(data["Byte"][3]["nativeRelease"], 73)

    def test_height_control_separates_the_initial_offset_from_motion(self):
        data = probe.analyze(self.native, self.rows)
        for actor, start in (("Bit", 151), ("Byte", 135)):
            a, b = (data[name][actor] for name in probe.CASES)
            self.assertEqual([r["firstMotion"] for r in a], [r["firstMotion"] for r in b])
            for row in b:
                self.assertEqual(row["firstY"], [0, start, start+1])
            self.assertEqual(a[0]["firstMotion"], None if actor == "Bit" else [45, -54, 356])
            self.assertEqual(a[1]["firstMotion"], [1, start-1, start+2])

    def test_detect_incomplete_reordered_or_perturbed_observations(self):
        for index in (0, 11, -1):
            rows = deepcopy(self.rows)
            rows[probe.CASES[0]].pop(index)
            with self.assertRaises(ValueError):
                probe.analyze(self.native, rows)
        samples = deepcopy(self.native)
        samples[probe.BYTE, 3].pop()
        with self.assertRaises(ValueError):
            probe.analyze(samples, self.rows)
        rows = deepcopy(self.rows)
        rows[probe.CASES[0]][7][2] += 1
        difference = probe.analyze(self.native, rows)[probe.CASES[0]]["Bit"][0]["firstY"]
        self.assertEqual(difference[0], 7)
        self.assertEqual(difference[2]-difference[1], 1)


if __name__ == "__main__":
    unittest.main()
