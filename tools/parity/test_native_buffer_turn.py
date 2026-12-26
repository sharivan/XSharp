"""Recorded .NET observations and the ground-stock CPU comparison."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_buffer_turn as arm


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2BufferTurnComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.samples = arm.native()
        cls.records, cls.hashes = arm.visits.recorded(arm.DEST, arm.CASES)

    def test_recorded_documents(self):
        arm.asm.verify(arm.documents(self.samples, self.records, self.hashes), arm.DEST)

    def test_only_buffered_left_at_the_terminal_visit_changes_facing_and_origin(self):
        outcomes = arm.analyze(self.samples, self.records)
        self.assertEqual(sum(bool(r["differentVisits"]) for r in outcomes.values()), 3)
        for name, r in outcomes.items():
            with self.subTest(case=name):
                buffered = r["edge"] <= 16
                turns = buffered and r["turn"] == 16
                self.assertEqual(r["directionRead"], [16] if buffered else [])
                self.assertEqual(r["deferred"], r["directionRead"])
                self.assertEqual(r["differentVisits"], {"facing": list(range(16, 45)), "secondX": [24]}
                                 if turns else {})
                self.assertEqual(r["cpu"]["first"], dict(t=7, firstId=1 if r["held"] == 141 else 3,
                                                        firstPose=82, firstX=152, firstY=940))
                self.assertEqual(r["cpu"]["second"], dict(t=24 if buffered else 26, parts=3, secondPose=94,
                                                         secondX=104 if turns else 152, secondY=940))
                self.assertEqual(r["managed"]["second"]["secondX"], 152)

    def test_missing_or_inconsistent_observations(self):
        for column, tick, value, reason in (
            ("t", 2, 1, "visit"), ("first", 0, 2, "release"), ("facing", 16, 1, "facing"),
            ("second", 25, 2, "consumption"), ("parts", 24, 2, "parts"), ("pending", 16, 41, "selector"),
        ):
            with self.subTest(column=column):
                records = deepcopy(self.records)
                records[arm.CASES[0]][tick][arm.MANAGED.index(column)] = value
                with self.assertRaisesRegex(ValueError, reason):
                    arm.analyze(self.samples, records)
        samples = deepcopy(self.samples)
        samples[arm.SEQUENCES[1]][15]["raw"] = 0
        with self.assertRaisesRegex(ValueError, "input"):
            arm.analyze(samples, self.records)
        with self.assertRaisesRegex(ValueError, "sequences"):
            arm.analyze(self.samples, {})
