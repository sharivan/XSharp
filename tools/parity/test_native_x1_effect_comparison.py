"""Check the recorded .NET samples independently of the ROM-backed replay."""
from copy import deepcopy
import json
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_effect_comparison as effects


class EffectComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data = json.loads((effects.DEST / "comparison.json").read_text(encoding="utf-8"))
        cls.native, cls.measured = cls.data["native"], cls.data["observed"]

    def test_fingerprints_observations_and_displayed_counts_are_current(self):
        report = effects.report(self.native, self.measured)
        self.assertEqual(self.data, report)
        for name, contents in effects.documents(report).items():
            self.assertEqual((effects.DEST / name).read_text(encoding="utf-8"), contents)

    def test_unarmored_and_body_recoil_match_in_both_directions_including_the_exit(self):
        for right in ("0", "1"):
            ordinary = "recoil-0-" + right
            armor = "recoil-1-" + right
            self.assertEqual(self.native[ordinary], self.measured[ordinary])
            self.assertEqual(self.native[ordinary][0][6], -512)
            self.assertEqual(self.native[ordinary][-1][0:3], [31, 0, 0])
            self.assertEqual(self.native[ordinary][-1][4:7:2], [38592, 1344])
            self.assertEqual(self.native[armor][0][6], -256)
            self.assertEqual(self.native[armor][-2][4:7:2], [44352, 1472])
            self.assertEqual(self.native[armor][-1][0:3], [30, 0, 0])
            self.assertEqual(self.native[armor][-1][4:7:2], [44352, 1408])
            self.assertEqual(self.native[armor], self.measured[armor])
            self.assertEqual(self.data["recoil"][armor]["mismatchedRows"], 0)
            self.assertEqual(self.data["recoil"][armor]["compared"], 30)

    def test_all_pulse_ages_and_both_continuation_checks(self):
        self.assertEqual(self.native["triggers"], [5])
        self.assertEqual(self.native["triggers"], self.measured["triggers"])
        self.assertEqual(self.native["pulses"], self.measured["pulses"])
        self.assertEqual(self.native["pulses"][-1], [16, 4, 4, 0xCB70, 128, 0, 0])
        for row in self.native["pulses"][:-1]:
            self.assertEqual(row[-2:], [1, 0])

    def test_one_slot_pair_sweep_then_three_complete_bursts(self):
        self.assertEqual(len(self.native["fragments"]), 304)
        self.assertEqual(self.native["endSeeds"], self.measured["endSeeds"])
        self.assertEqual(self.data["single"]["mismatchedRows"], 192)
        self.assertEqual(self.data["total"]["differentFields"],
                         dict(seed=0, ordinal=0, dx=12, dy=0, vx=148, up=147, selector=0))
        self.assertIn([1647, 15, 7, 16, 64, -17, 13], self.native["fragments"])
        self.assertIn([1647, 15, 7, 16, 64, 2031, 13], self.measured["fragments"])

    def test_missing_samples_or_an_ordinal_reordering_are_not_contact_differences(self):
        wrong = deepcopy(self.measured)
        wrong["fragments"][0][1] = 14
        with self.assertRaisesRegex(ValueError, "ordinal schedule"):
            effects.report(self.native, wrong)
        wrong = deepcopy(self.measured)
        wrong["recoil-1-1"].pop(10)
        with self.assertRaisesRegex(ValueError, "Non-consecutive"):
            effects.report(self.native, wrong)


if __name__ == "__main__":
    unittest.main()
