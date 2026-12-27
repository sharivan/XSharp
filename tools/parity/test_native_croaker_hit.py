"""Validate X2 automatic buster contact, linked defeat and first damage timing."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_croaker_hit as study


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class CroakerHitComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.samples = study.native()
        cls.managed, cls.hashes = study.visits.recorded(study.DEST, study.CASES)
        cls.results = study.analyze(cls.samples, cls.managed)

    def test_replay_body_and_linked_child(self):
        study.asm.verify(study.documents(self.samples, self.managed, self.hashes), study.DEST)
        for key, (retreat, dx, through, early) in study.TRIALS.items():
            with self.subTest(case=key):
                data = self.results[key]
                native, host = data["cpu"], data["managed"]
                self.assertEqual(native["bodyLoss"], [5, 35])
                self.assertEqual(host["bodyLoss"], [(through+1) if through else 4, 35])
                self.assertEqual(native["childLoss"], ([35] if dx == -16 else [37]) if retreat else [])
                self.assertEqual(host["childLoss"], [36])
                self.assertEqual(native["lastChild"], (34 if dx == -16 else 36) if retreat else 44)
                self.assertEqual(host["lastChild"], 35)
                self.assertEqual(native["childFinal"], 0 if retreat else 3)
                self.assertEqual(host["childFinal"], 0)
                self.assertEqual((native["bodyFinal"], host["bodyFinal"]), (0, 0))
                first = data["firstDifference"]
                self.assertEqual(first["childGate"], dict(visit=2, cpu=1, managed=0))
                if through == 4:
                    self.assertNotIn("bodyHP", first)
                elif through == 5:
                    self.assertEqual(first["bodyHP"], dict(visit=5, cpu=4, managed=12))
                else:
                    self.assertEqual(first["bodyHP"], dict(visit=4, cpu=12, managed=4))
                self.assertEqual(host["weapon"]["4"]["touching"], int(not through))
                self.assertEqual(host["weapon"]["4"]["storedRoutine"], -1)
                self.assertEqual(len({tuple(row[-2:]) for row in self.managed[key]}) > 1, bool(early))

    def test_charged_muzzle_bounds(self):
        edges = self.results[study.EDGES]
        self.assertEqual(edges["cpu"]["4"]["damaged"], [])
        for t in ("4", "5", "6"):
            if t != "4":
                self.assertEqual(edges["cpu"][t]["damaged"], list(range(-24, 21)))
            data = edges["managed"][t]
            self.assertEqual(data["damaged"], list(range(-20, 23)))
            self.assertEqual(data["touching"], data["damaged"])
            self.assertEqual(data["canHit"], [])

    def test_reject_partial_sweeps_and_inconsistent_weapon_states(self):
        key = study.CASES[0]
        for col, value in ((0, 0), (1, 13), (2, 4), (5, True), (6, -1), (8, 0), (9, 8),
                           (10, 1), (11, 1), (12, 2), (14, 65536)):
            data = deepcopy(self.managed)
            data[key][0][col] = value
            with self.assertRaises(ValueError):
                study.analyze(self.samples, data)
        for k in (key, study.EDGES):
            data = deepcopy(self.managed)
            data[k].pop()
            with self.assertRaises(ValueError):
                study.analyze(self.samples, data)
            del data[k]
            with self.assertRaises(ValueError):
                study.analyze(self.samples, data)
        data = deepcopy(self.managed)
        data[study.EDGES][0][-1] = -1
        with self.assertRaises(ValueError):
            study.analyze(self.samples, data)


if __name__ == "__main__":
    unittest.main()
