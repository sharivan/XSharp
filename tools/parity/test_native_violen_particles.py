"""Check the two X2 impact capacities and the explicit family/argument control."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_violen_particles as study


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2ImpactParticleComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.samples = study.native()
        cls.records, cls.hashes = study.visits.recorded(study.DEST, study.CASES)

    def test_rejection_precedes_random_draws_in_both_capacities(self):
        docs = study.documents(self.samples, self.records, self.hashes)
        study.asm.verify(docs, study.DEST)
        report = study.analyze(self.samples, self.records)
        for n, seed, requests in ((5, 0x6E54, 3), (2, 0x8A01, 2)):
            impact = report[f"violen-157-{n}"]
            self.assertEqual(impact["cpu"], dict(accepted=n, draws=2 * n, seed=seed, requests=requests))
            self.assertEqual(impact["managed"], dict(accepted=0, draws=0, seed=0x7666, requests=0))
            self.assertEqual(next(iter(impact["differentSlots"])), "accepted")
            self.assertEqual(impact["differentSlots"]["accepted"],
                             [study.SMALL[i] for i in study.VACANT[n][:5]])
            self.assertEqual(report[f"violen-150-{n}"]["differentSlots"], {})

    def test_paired_control_shares_native_first_motion_and_draw_order(self):
        for n in (2, 5):
            impact = self.samples[f"violen-157-{n}"]
            control = self.samples[f"violen-150-{n}"]
            for a, b in zip(impact, control):
                self.assertEqual(a[:1] + a[2:], b[:1] + b[2:])
                self.assertEqual((a[10], a[11]), (a[2] + a[8], a[3] - a[9] + 48))
                self.assertEqual(a[12], a[9] - 48)
            self.assertEqual(impact[0][4:10], [0x7666, 1, 2, 0x2BF4, -640, 1408])

    def test_reject_incomplete_samples_and_stale_inputs(self):
        for change in range(8):
            data = deepcopy(self.records)
            rows = data["violen-157-5"]
            if change == 0:
                del data["violen-150-2"]
            elif change == 1:
                rows.pop()
            elif change == 2:
                rows[0][2] += 1
            elif change == 3:
                rows[0][6] = 1
            elif change == 4:
                rows[1][4] += 1
            elif change == 5:
                rows[2][-1] = 2
            elif change == 6:
                rows[2][7] = 65536
            else:
                rows[0].pop()
            with self.subTest(change=change):
                with self.assertRaises(ValueError):
                    study.analyze(self.samples, data)
