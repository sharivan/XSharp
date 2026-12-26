"""Check that movement and shake requests are compared as separate outputs."""
from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_armadillo_visits as arm


class ArmadilloVisits(unittest.TestCase):
    def setUp(self):
        self.rows = arm.decode((arm.DEST / "managed.csv").read_text(encoding="utf-8"))

    def test_exactly_one_row_for_each_scenario_and_visit(self):
        self.assertEqual(arm.decode(arm.encode(self.rows)), self.rows)
        self.assertEqual(len(self.rows), 4)
        for kind in ("case", "visit", "order", "shape", "sequence", "header"):
            data = deepcopy(self.rows)
            if kind == "case":
                del data[3, 9]
            elif kind == "visit":
                data[11, 0].pop()
            elif kind == "order":
                data[3, 0][0]["order"] = "Z"
            elif kind == "sequence":
                data[3, 0][7]["visit"] = 7
            text = arm.encode(data) if kind != "case" else arm.encode(self.rows)
            if kind == "header":
                text = text.replace("stage,seed", "seed,stage")
            if kind == "shape":
                text = text.replace("\n", "\n0,2,1\n", 1)
            with self.subTest(kind=kind), self.assertRaises(ValueError):
                if kind == "case":
                    arm.validate(data, controller=True)
                else:
                    arm.decode(text)

    def test_entity_projection_stops_before_unrelated_code(self):
        code = """void IArmadilloFrame.Impact(int dx, int dy) {
            PlayCue(0x48);
            ArmadilloFragment.BreakRock(Origin + (dx, dy));
            if (dx != 0) horizontal.Begin(8, 3, 1);
        }"""
        self.assertEqual(arm.impact_gate(code), "if (dx != 0) horizontal.Begin(8, 3, 1);")
        for malformed in ("", code*2, code.replace("BreakRock", "Other"),
                          code.replace("horizontal.Begin", "Engine.Begin")):
            with self.assertRaises(ValueError):
                arm.impact_gate(malformed)
        with self.assertRaises(ValueError):
            arm.entry_triggers(code)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set X1 USA v1.0")
    def test_traces_are_reproducible_and_a_corrected_shake_can_match(self):
        info = json.loads((arm.DEST/"comparison.json").read_text(encoding="utf-8"))
        self.assertEqual(set(info["inputs"]), set(arm.WATCH))
        traces = arm.native(arm.asm.load_game("X1"))
        docs = arm.documents(traces, self.rows, info["inputs"])
        arm.asm.verify(docs, arm.DEST)
        for (stage, seed), rows in traces.items():
            self.assertEqual((rows[359]["impactX"], rows[359]["shakeX"]), (-16, 8 if seed else 0))
            self.assertEqual((rows[329]["probeTerrain"], rows[329]["contacts"]), (0, 2))
            for i, r in enumerate(rows):
                self.rows[stage, seed][i]["shakeX"] = r["shakeX"]
        revised = arm.comparison(traces, self.rows, info["inputs"])
        self.assertTrue(all(all(item["field"] != "shakeX" for item in case["changes"])
                            for case in revised["scenarios"]))


if __name__ == "__main__":
    unittest.main()
