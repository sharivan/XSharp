"""Validate X2 Strike Chain receiver order and reflection against the pinned host."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_solar_chain as study


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SolarChainComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.samples = study.native()
        cls.managed, cls.hashes = study.visits.recorded(study.DEST, study.CASES)
        cls.results = study.analyze(cls.samples, cls.managed)

    def test_host_damage_and_eligibility_are_independent(self):
        study.asm.verify(study.documents(self.samples, self.managed, self.hashes), study.DEST)
        self.assertEqual(len(self.results), 14)
        for key, (age, hp, body, unit) in study.TRIALS.items():
            with self.subTest(trial=key):
                item = self.results[key]
                a, b = item["cpu"], item["managed"]
                self.assertEqual((b["baseDamage"], b["inputDamage"]), (4, 1 if unit else 4))
                self.assertFalse({"age", "tipX", "tipY", "debit", "routine", "phase",
                                  "savedPhase", "movedX", "timer", "bodyAlone"} & set(item["differingFields"]))
                self.assertEqual((a["debit"], b["debit"]), (16, 16))
                self.assertEqual((a["firstHit"], b["firstHit"]), (int(bool(hp)),)*2)
                self.assertEqual(a["seekerLeft"], max(0, hp-1))
                self.assertEqual(b["seekerLeft"], max(0, hp-b["inputDamage"]))
                self.assertEqual((a["openAfterFirst"], b["openAfterFirst"]), (int(hp <= 1), int(hp == 0)))
                self.assertEqual((a["bodyAlone"], b["bodyAlone"]), (int(age == 24),)*2)
                self.assertEqual((a["secondHit"], b["secondHit"]), (int(age == 24 and hp <= 1), int(hp == 0)))
                self.assertEqual(a["bodyLeft"], body-int(age == 24 and hp <= 1))
                self.assertEqual(b["bodyLeft"], body-(b["inputDamage"] if hp == 0 else 0))
                self.assertEqual((b["lastRoutine"], b["impactPhase"], b["drops"]), (4, 2, 0))
                self.assertEqual(a["drops"], int(age == 19 or body == 1))

    def test_old_reflection_and_launch_marker_order(self):
        for key, charged in study.REFLECTIONS.items():
            item = self.results[key]
            a, b = item["cpu"], item["managed"]
            self.assertEqual((a["impactRoutine"], b["impactRoutine"]), (4, 6))
            self.assertEqual((a["launchSaved"], b["launchSaved"]), (2*charged, 0))
            self.assertEqual((a["impactPhase"], b["impactPhase"]), (0, 2))
            self.assertEqual((a["routine"], b["routine"]), (2 if charged else 10, 2))
            self.assertEqual((a["movedX"], b["movedX"]), (131 if charged else 125, 125))
            self.assertEqual((a["recoveryCommand"], b["recoveryCommand"]), (0, 7*charged))
            self.assertEqual((a["debit"], b["debit"]), (16 if charged else 128,)*2)

    def test_reject_incomplete_or_impossible_receipts(self):
        contact = "solar-chain-24-1-8-1"
        mirror = "solar-chain-reflect-1"
        for key, i, value in ((contact, 0, 18), (contact, 1, -1), (contact, 4, 2),
                              (contact, 7, 1), (contact, 8, 9), (contact, 9, 7), (contact, 11, 4),
                              (contact, 13, 2), (contact, 18, True), (contact, 20, 4),
                              (mirror, 1, 3), (mirror, 2, 5), (mirror, 7, -1), (mirror, 11, 256)):
            data = deepcopy(self.managed)
            data[key][0][i] = value
            with self.assertRaises(ValueError):
                study.analyze(self.samples, data)
        data = deepcopy(self.managed)
        data[contact].pop()
        with self.assertRaises(ValueError):
            study.analyze(self.samples, data)
        del data[contact]
        with self.assertRaises(ValueError):
            study.analyze(self.samples, data)


if __name__ == "__main__":
    unittest.main()
