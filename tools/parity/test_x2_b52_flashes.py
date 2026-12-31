"""B52 X2 USA. Verify stage clocks, the winning OBJ and the palette row."""
from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_b52_flashes as flashes


class X2DefeatFlashes(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data = json.loads(flashes.DEST.with_suffix(".json").read_text(encoding="utf-8"))

    def test_per_boss_overlap_and_color_counts(self):
        self.assertEqual(flashes.render(self.data), flashes.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        self.assertEqual(self.data["colors"], [
            [2, 0x3B9F, 0x7FB3], [3, 0x1EDE, 0x7B49], [4, 0x325E, 0x7A8D],
            [5, 0x1DDF, 0x7A27], [6, 0x087F, 0x7C62],
        ])
        self.assertEqual((len(flashes.TESTED), len(flashes.WINDOW)), (35, 32))
        self.assertEqual(sorted(flashes.WHITE), [162, 163, 172, 173, 182, 183])
        expected = (
            (23560, 10161, 9246, 2011, 5532), (23806, 13255, 9408, 2055, 5532),
            (23806, 13267, 7973, 2221, 6666), (23806, 13270, 7678, 2179, 6822),
            (23806, 13260, 7973, 2221, 6666), *((23806, 13267, 7973, 2221, 6666),)*3,
        )
        for row, counts in zip(self.data["stages"], expected, strict=True):
            a, b = row["cyan"], row["white"]
            self.assertEqual((a["burstDots"]+b["burstDots"], a["smokeDots"]+b["smokeDots"],
                              a["blue"], b["blue"], a["burstCover"]+b["burstCover"]), counts)
        self.assertEqual(self.data["stages"][3]["first"], [90, 121, 176, 0x1818, 5, 16, 0xA5])
        self.assertEqual(self.data["stages"][5]["contest"],
                         [154, 128, 69, 0x18D8, 8, 26, 0xA1, 0x18F8, 6, 30, 0xA2])

    def test_wrong_color_clock_or_physical_order_fails(self):
        for error in ("channel", "post", "order", "edges", "winners"):
            case = deepcopy(self.data)
            row = case["stages"][3]
            if error == "channel":
                case["colors"][0][2] = 0x3B9F
            elif error == "post":
                row["post"] = row["copy"]+1
            elif error == "order":
                row["contest"][5] = row["contest"][9]+1
            elif error == "edges":
                row["edges"][2][1] = 0x7FE0
            else:
                row["cyan"]["smokeCover"] = 1
            with self.subTest(error=error), self.assertRaisesRegex(ValueError, error):
                flashes.verify(case)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
    def test_crystal_snail_replay(self):
        replay = flashes.stage_result(flashes.asm.load_game("X2"), 6)
        self.assertEqual(replay, self.data["stages"][5])


if __name__ == "__main__":
    unittest.main()
