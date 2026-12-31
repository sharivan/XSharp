"""B58. Native camera admission, displayed OBJ4 and X2 stage asset checks."""
from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_x2_stag_pillar as pillar


class StagPillar(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.result = json.loads(pillar.DEST.with_suffix(".json").read_bytes())

    def test_displays_and_gate_edges(self):
        data = self.result
        self.assertEqual(pillar.render(data), pillar.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        self.assertEqual((len(pillar.LIVE), len(pillar.FRAMES)), (321, 333))
        self.assertEqual([row["display"] for row in data["markers"]], [844, 1022, 1107, 1144, 2402, 2505])
        self.assertEqual([row["opaque"] for row in data["markers"]], [659, 236, 268, 236, 163, 221])
        self.assertEqual(data["markers"][0]["point"], [23, 219, 35, 196, 11799, 6372])
        self.assertEqual(data["markers"][4]["point"], [0, 215, 26, 197, 10675, 5351])
        self.assertEqual(sum(row["totals"]["different"] for row in data["spans"]), 439735)
        self.assertEqual(sum(row["totals"]["cells"] for row in data["spans"]), 2628)
        self.assertEqual(data["trace"], "F35BBC8562C295ED4C4276A1957EEAC81F5E7A76DF9C65F3BA6EE55080E9B688")

    def test_changed_camera_and_mask_are_detected(self):
        for label in ("background", "camera", "tally", "witness"):
            data = deepcopy(self.result)
            if label == "background":
                data["black"] = 1
            elif label == "camera":
                data["edges"][0][-1] = 1
            elif label == "tally":
                data["spans"][0]["totals"]["masked"] = 1
            else:
                data["markers"][0]["point"][2] = 34
            with self.subTest(label=label), self.assertRaisesRegex(ValueError, label):
                pillar.verify(data)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the private X2 USA image")
    def test_three_stage_selectors_match_host_reference(self):
        image = pillar.vents.asm.load_game("X2")
        source, palette = pillar.room(image)
        self.assertEqual(pillar.frame_hash(image, source, palette), self.result["shape"])
        damaged = bytearray(source)
        damaged[0xC900:0xCA80] = bytes(384)
        with self.assertRaisesRegex(ValueError, "Different host frame"):
            pillar.frame_hash(image, damaged, palette)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2") and os.environ.get("XSHARP_TEST_SCENE_DIR"),
                         "Requires the original scene directory and X2")
    def test_camera_dispatch_on_both_lives(self):
        memory = pillar.vents.samples(Path(os.environ["XSHARP_TEST_SCENE_DIR"]))
        self.assertEqual(pillar.eligible(memory), self.result["edges"])
        self.assertEqual(pillar.dispatch(pillar.vents.asm.load_game("X2"), memory), self.result["calls"])

    @unittest.skipUnless(all(os.environ.get(key) for key in ("XSHARP_TEST_X2_STAG_PILLAR", "XSHARP_TEST_SCENE_DIR",
                                                              "XSHARP_TEST_ROM_X2")), "Requires the three private views")
    def test_three_views(self):
        self.assertEqual(pillar.study(Path(os.environ["XSHARP_TEST_X2_STAG_PILLAR"]),
                                     Path(os.environ["XSHARP_TEST_SCENE_DIR"]),
                                     pillar.vents.asm.load_game("X2")), self.result)


if __name__ == "__main__":
    unittest.main()
