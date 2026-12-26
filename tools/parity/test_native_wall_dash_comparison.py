"""Keep native wall kick timing pinned even after a future engine correction."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_wall_dash_comparison as comparison


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set the X1 USA 1.0 image")
class WallChecks(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = comparison.asm.load_game("X1")
        cls.data = comparison.recorded(cls.image)

    def test_native_ticks_and_recorded_comparison(self):
        comparison.asm.verify(comparison.documents(self.data), comparison.DEST, False)
        self.assertEqual(sum(len(c["original"]) for c in self.data["cases"]), 42)
        for case in self.data["cases"]:
            last = case["original"][-1]
            self.assertEqual((last["x"], last["vy"]), (230*256, -1363))
            self.assertEqual((last["remaining"], last["vx"]), (1, -885) if case["delay"] == 3 else (0, -376))
            self.assertEqual([r["remaining"] for r in case["original"]], list(range(10, 3-case["delay"], -1)))
            self.assertEqual((case["player"][-1]["age"], case["player"][-1]["dash"]), (6, case["held"]))

    def test_a_corrected_implementation_can_match_and_earlier_divergence_is_detected(self):
        output = {f"{r['delay']}-{r['held']}": [dict(t) for t in r["original"]] for r in self.data["cases"]}
        self.assertFalse(any(r["differences"] for r in comparison.report(self.image, output)["cases"]))
        output["4-True"][2]["y"] += 1
        change, = comparison.report(self.image, output)["cases"][-1]["differences"]
        self.assertEqual((change["tick"], change["field"], change["managed"]-change["native"]), (3, "y", 1))
        output["4-True"].pop()
        with self.assertRaises(ValueError):
            comparison.report(self.image, output)


if __name__ == "__main__":
    unittest.main()
