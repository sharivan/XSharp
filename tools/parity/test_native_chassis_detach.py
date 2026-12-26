"""Recorded X2 controller observations and the corresponding ROM replay."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_chassis_detach as study


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class ChassisDetachComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.samples = study.native()
        cls.recorded, cls.inputs = study.visits.recorded(study.DEST, study.CASES)

    def test_release_is_tied_to_the_move_in_progress(self):
        study.asm.verify(study.documents(self.samples, self.recorded, self.inputs), study.DEST)
        report = study.analyze(self.samples, self.recorded)
        for action, release in ((4, 253), (6, 269), (14, 132)):
            with self.subTest(action=action):
                row = report[f"chassis-{action}-10"]
                self.assertEqual((row["cpuGate"], row["cpuRequest"], row["cpuRelease"]),
                                 (release - 131, release - 1, release))
                self.assertEqual((row["managedRelease"], row["managedDetached"], row["managedRemoval"],
                                  row["managedVulnerable"]), (225, 225, 225, 225))
                self.assertEqual(row["differentHandoffVisits"], abs(225 - release))
                self.assertEqual(row["firstHandoffDifference"], min(release, 225))
                self.assertEqual(row["lastHandoffDifference"], max(release, 225) - 1)
                self.assertEqual(row["differentHealthVisits"], 0)
        survivor = report["chassis-14-11"]
        self.assertIsNone(survivor["cpuGate"])
        self.assertIsNone(survivor["cpuRelease"])
        self.assertIsNone(survivor["managedRelease"])
        self.assertEqual((survivor["differentHandoffVisits"], survivor["differentHealthVisits"]), (0, 0))

    def test_reject_missing_rows_wrong_decisions_and_impossible_flags(self):
        for i in range(8):
            observations = deepcopy(self.recorded)
            live = observations["chassis-14-10"]
            if i == 0:
                del observations["chassis-14-11"]
            elif i == 1:
                live.pop()
            elif i in (2, 3, 4):
                live[0][i - 1] += 1
            elif i == 5:
                live[1][0] = 0
            elif i == 6:
                live[225][9] = 3
            else:
                live[225][6] = True
            with self.assertRaises(ValueError):
                study.analyze(self.samples, observations)
