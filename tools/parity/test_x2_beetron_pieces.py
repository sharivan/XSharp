"""B60. Fragment ownership and visibility after the wall edit or timed fall."""
from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_beetron_pieces as art


class BeetronPieces(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data = json.loads(art.DEST.with_suffix(".json").read_bytes())

    def test_two_bindings_and_five_fatal_paths(self):
        self.assertEqual(art.render(self.data), art.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        trials = self.data["trials"]
        self.assertEqual([t["totals"]["actors"] for t in trials], [708, 708, 180, 160, 0, 0, 216])
        self.assertEqual([t["totals"]["cells"] for t in trials], [1141, 1141, 568, 490, 0, 0, 680])
        self.assertEqual([t["totals"].get("dots", 0) for t in trials], [43383, 43383, 19461, 17957, 0, 0, 25504])
        self.assertEqual([t["totals"].get("index", 0) for t in trials], [413, 413, 312, 363, 0, 0, 62])
        self.assertEqual([t["end"] for t in trials], [84, 84, 74, 68, 17, 1, 82])
        self.assertEqual(trials[0]["digest"], "9a70d0c09b4415ba935be418a9d1f66f95ef84f6432a0aa067948ffc62213ee7")
        self.assertEqual(trials[6]["opening"][1], [1, 7, 4, 10, 4, 442, 6, 3])

    def test_negative_controls(self):
        for label in ("queue", "palette", "phase", "winner", "terminal", "camera"):
            data = deepcopy(self.data)
            cases = data["trials"]
            if label == "queue":
                data["selectors"][0][-1] = 0
            elif label == "palette":
                data["colors"].reverse()
            elif label == "phase":
                cases[1]["opening"][1][2] -= 1
            elif label == "winner":
                cases[0]["swap"][5] = 33
            elif label == "terminal":
                cases[4]["initial"][2] = 7
            else:
                cases[5]["slotDigest"] = cases[4]["slotDigest"]
            with self.subTest(label=label), self.assertRaisesRegex(ValueError, label):
                art.verify(data)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Private X2 USA image required")
    def test_all_ages_on_hardware_programs(self):
        self.assertEqual(art.study(art.asm.load_game("X2")), self.data)


if __name__ == "__main__":
    unittest.main()
