"""Keep the stage restoration context separate from the unavailable-Zero menu preset."""
from copy import deepcopy
import json
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x3_pause_clock as study


class MenuClock(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.native = study.native()
        cls.rows, cls.inputs = study.visits.recorded(study.DEST, study.CASES)

    def test_rebuild_using_both_recorded_contexts_and_the_actual_package(self):
        self.assertEqual(study.timing(), [59, 142, 205])
        self.assertEqual(set(self.inputs), {*study.FILES, *study.visits.SUPPORT})
        for k, text in study.documents(self.native, self.rows, self.inputs).items():
            self.assertEqual((study.DEST/k).read_text(encoding="utf-8"), text)
        for name in (study.PACKAGE, study.TABLE, study.OBSERVATION,
                     "tools/parity/native_x3_pause_clock.py", "tools/parity/linux_x3_pause_staging.py"):
            self.assertEqual(self.inputs[name], study.asm.source_sha256(study.asm.ROOT/name))

    def test_blocked_matches_each_common_step_and_preserves_forced_blank(self):
        result = study.analyze(self.native, self.rows)["x3_blocked"]
        self.assertEqual(result["original"], [125, 126, 126, 186, 195])
        self.assertEqual(result["original"], result["managed"])
        self.assertTrue(all(not v for v in result["differences"].values()))
        self.assertEqual(result["keySampleFrames"], [80, 91, 117, 126, 127, 186, 195])
        self.assertEqual(result["forcedBlank"], [88, 89, 90, 135])
        self.assertEqual(result["commonSteps"], 116)

    def test_next_eligible_step_keeps_the_normal_close_in_sync(self):
        single = study.analyze(self.native, self.rows)["x3_single"]
        self.assertEqual(single["original"], [126, 127, 127, 187, 196])
        self.assertEqual(single["managed"], [125, 126, 127, 187, 196])
        self.assertEqual(single["differences"], dict(pad=[], history=[[117, 117]], pressed=[],
                                                    brightness=[[117, 124]], accept=[[126, 126]]))

    def test_one_lost_edge_ends_at_next_supplied_press(self):
        self.assertEqual(self.rows["x3_pulse"], self.rows["x3_blocked"])
        pulse = study.analyze(self.native, self.rows)["x3_pulse"]
        self.assertEqual(pulse["original"], [126, 127, 160, 220, 229])
        self.assertEqual(pulse["managed"], [125, 126, 126, 186, 195])
        self.assertEqual(pulse["closeDelta"], -34)
        self.assertEqual(pulse["differences"]["pressed"], [[126, 126], [160, 160]])
        self.assertEqual(pulse["differences"]["accept"], [[126, 160]])

    def test_malformed_case_early_stop_and_changed_button_are_rejected(self):
        for failure in ("end", "visit", "pad", "width", "bool", "close"):
            rows = deepcopy(self.rows)
            trial = rows["x3_pulse"]
            if failure == "end":
                trial.pop()
            elif failure == "visit":
                trial[3][0] = 90
            elif failure == "pad":
                trial[46][1] = 0
            elif failure == "width":
                trial[9].append(0)
            elif failure == "bool":
                trial[9][2] = False
            else:
                trial[46][7] = 0
            with self.subTest(failure=failure), self.assertRaises(ValueError):
                study.analyze(self.native, rows)


if __name__ == "__main__":
    unittest.main()
