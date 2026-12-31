"""B61. X2 USA Stag Final Climb, geometry and displayed layers."""
from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_x2_morgun_display as live


class MorgunDisplay(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data = json.loads(live.DEST.with_suffix(".json").read_bytes())

    def test_six_contacts_and_four_ignitions(self):
        self.assertEqual(live.render(self.data), live.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        hits, fires = self.data["hits"], self.data["fires"]
        self.assertEqual([r["overlap"] for r in hits], [[2, 13], [17, 4], [6, 31], [0, 13], [2, 20], [28, 2]])
        self.assertEqual([r["screens"][0][1] for r in hits], [36, 0, 804, 836, 804, 280])
        self.assertEqual([r["screens"][1][1] for r in hits], [36, 172, 836, 836, 836, 804])
        self.assertEqual([r["source"] for r in fires], [260, 420, 721, 1309])
        self.assertEqual([r["screens"][0][1] for r in fires], [88, 0, 88, 0])
        self.assertEqual([r["screens"][2][2] for r in fires], [0, 0, 26, 1])
        self.assertEqual(self.data["overlaps"][1], [723, 26, 25, 63, 64, 24, 239, 33, 245, 6342, 26587, 26587])
        self.assertEqual(self.data["trace"], "49CB1D0E5479CC89699C642615E539DBD8FCE30D449AAD354B6FF3527978BAA3")

    def test_negative_controls(self):
        for label in ("clock", "weapon", "gas", "layer"):
            data = deepcopy(self.data)
            if label == "clock":
                data["holds"][0] -= 1
            elif label == "weapon":
                data["hits"][3]["overlap"][0] -= 1
            elif label == "gas":
                data["fires"][2]["source"] -= 1
            else:
                data["overlaps"][1][-1] = 6342
            with self.subTest(label=label), self.assertRaisesRegex(ValueError, label):
                live.verify(data)

    def test_inclusive_rectangle_and_one_pixel_change(self):
        actor = (2748, 665, 10, 11)
        self.assertEqual(live.margin(actor, (2714, 649, 24, 18)), [0, 13])
        self.assertEqual(live.margin(actor, (2713, 649, 24, 18)), [-1, 13])
        self.assertTrue(live.inside(actor, 2738, 654))
        self.assertFalse(live.inside(actor, 2737, 654))

    @unittest.skipUnless(all(os.environ.get(k) for k in ("XSHARP_TEST_ROM_X2", "XSHARP_TEST_SCENE_DIR",
                                                          "XSHARP_TEST_X2_MORGUN")), "Requires three private views")
    def test_recording_and_instructions(self):
        result = live.study(Path(os.environ["XSHARP_TEST_X2_MORGUN"]), Path(os.environ["XSHARP_TEST_SCENE_DIR"]),
                            live.vents.asm.load_game("X2"))
        self.assertEqual(result, self.data)


if __name__ == "__main__":
    unittest.main()
