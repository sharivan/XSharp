import copy
import unittest

from run_x1_validated_replay import verify_contract


class ValidatedReplayContractTests(unittest.TestCase):
    def setUp(self):
        self.rows = [dict.fromkeys(("dy", "dvx", "dvy", "y_residue", "vx_residue", "vy_residue", "dx", "x_residue"), "0")
                     for _ in range(419)]
        for row in self.rows:
            row.update(original_rng="42", xsharp_rng="42", original_health="16", xsharp_health="16")
        self.report = dict(nativeCadenceAssistance=False, heldUpdates=0)

    def test_every_validated_axis_and_fraction_remains_required(self):
        for key in ("dy", "dvx", "dvy", "y_residue", "vx_residue", "vy_residue"):
            with self.subTest(key=key):
                rows = copy.deepcopy(self.rows)
                rows[418][key] = "1"
                with self.assertRaisesRegex(ValueError, "regressed"):
                    verify_contract(rows, self.report)

    def test_rng_health_and_source_assisted_holds_are_not_accepted(self):
        for key in ("xsharp_rng", "xsharp_health"):
            with self.subTest(key=key):
                rows = copy.deepcopy(self.rows)
                rows[200][key] = "15"
                with self.assertRaisesRegex(ValueError, "regressed"):
                    verify_contract(rows, self.report)
        for report in (dict(nativeCadenceAssistance=True, heldUpdates=0), dict(nativeCadenceAssistance=False, heldUpdates=1)):
            with self.assertRaisesRegex(ValueError, "cadence"):
                verify_contract(self.rows, report)

    def test_known_horizontal_gap_does_not_expand_the_proven_prefix(self):
        self.rows[319]["dx"] = "-256"
        verify_contract(self.rows, self.report)
        self.rows[318]["x_residue"] = "1"
        with self.assertRaisesRegex(ValueError, "horizontal"):
            verify_contract(self.rows, self.report)

    def test_missing_input_result_is_rejected(self):
        with self.assertRaisesRegex(ValueError, "418"):
            verify_contract(self.rows[:-1], self.report)


if __name__ == "__main__":
    unittest.main()
