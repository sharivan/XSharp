"""Validate the X2 weather and Croaker Hopper observations."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_croaker_weather as study


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class CroakerWeatherComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.samples = study.native()
        cls.managed, cls.hashes = study.visits.recorded(study.DEST, study.CASES)
        cls.results = study.analyze(cls.samples, cls.managed)

    def test_candidate_agreement_and_admission_timing(self):
        study.asm.verify(study.documents(self.samples, self.managed, self.hashes), study.DEST)
        for key, (path, entry, mode) in study.TRIALS.items():
            with self.subTest(case=key):
                result = self.results[key]
                rom, host = result["cpu"], result["managed"]
                self.assertEqual([row[:3] for row in rom], [row[:3] for row in host])
                differences = result["differences"]
                removed = path == "crystal" and entry == 223
                if mode == 0:
                    self.assertEqual(host[-1][4:], [12, 1])
                    if removed:
                        self.assertEqual([d["visit"] for d in differences], [223, 224, 225])
                    elif rom[-1][4] in (10, 14):
                        self.assertEqual(differences, [dict(visit=entry+2, fields=["action"])])
                    else:
                        self.assertEqual(differences, [])
                elif mode == 1:
                    self.assertEqual(differences, [dict(visit=223, fields=["live", "action"])] if removed else [])
                else:
                    self.assertEqual((path, entry, mode), ("crystal", 222, 2))
                    self.assertEqual([d["visit"] for d in differences], [223, 224])
                    self.assertEqual((rom[-1][3:], host[-1][3:]), ([1, 12, 1], [0, -1, 0]))

    def test_invalid_visits_and_discontinuous_applied_values(self):
        key = "croaker-weather-crystal-223-1"
        with self.assertRaises(ValueError):
            study.analyze(self.samples, {k: v for k, v in self.managed.items() if k != key})
        for column, value in ((0, 224), (1, 4), (2, 2), (3, False), (3, 0), (4, 11), (5, 2)):
            with self.subTest(column=column), self.assertRaises(ValueError):
                bad = deepcopy(self.managed)
                bad[key][0][column] = value
                study.analyze(self.samples, bad)
        for pair in ((2, 3), (4, 2), (2,)):
            with self.subTest(pair=pair), self.assertRaises(ValueError):
                bad = deepcopy(self.samples)
                bad[key][1][0] = pair
                study.analyze(bad, self.managed)
