"""Consecutive REX-2000 captures are optional and stay outside the repository."""
import os
from pathlib import Path
import sys
import tempfile
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_x3_rex as live


class RexRoomCapture(unittest.TestCase):
    def test_capture_modes_share_all_inputs_and_hooks(self):
        with tempfile.TemporaryDirectory() as folder:
            normal, paused = [live.script(Path(folder), mode) for mode in live.MODES]
            self.assertEqual(normal, paused.replace("local STEP=true", "local STEP=false"))
            self.assertIn("client.SetSoundOn(false)", normal)
            self.assertIn("client.speedmode(100)", normal)
            self.assertIn("BSNESv115+", normal)
            self.assertIn("obj.bin", normal)
            self.assertIn("assert(emu.framecount()==n", normal)
            self.assertNotIn("@SITES@", normal)
            self.assertNotIn("@LAST@", normal)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_X3_REX"), "Requires private BSNESv115+ recordings")
    def test_capture_pair(self):
        base = live.private(Path(os.environ["XSHARP_TEST_X3_REX"]))
        normal, paused = [base / mode for mode in live.MODES]
        result = live.compare(normal, paused)
        self.assertEqual(1281, result["count"])
        self.assertEqual("419c437b33477549f09e77d93f3de6e75ddbb18699454d5c76b171e9795cb049", result["rgba"])
        self.assertEqual({
            "samples.csv": "c8fcf6d9997156fb352ff4b49ee05c9ab19fdf396428e0224ef9b9fff742e018",
            "calls.csv": "409c94991fc881d66c36ab0357e960e76b6f3fab46cf043d1df3d7c25797a83c",
            "low.bin": "84fccf8f69e5c1e9cc90fbba45eca4b594420c4ce9435b568250fe01c276a9dc",
        }, result["hashes"])
        room = live.check_room(normal)
        self.assertEqual(1448, room["start"])
        self.assertEqual((927, "8028015a180bb04b6bdfe97f60055c4129b89adbe3cbd53a7fd98f288658ee77"),
                         room["clocks"])
        if (normal / "obj.bin").is_file():
            self.assertEqual({
                "visits": 927,
                "pixels": {"body": 3079260, "pilot": 96492, "partner": 435138, "message": 129748, "covered": 20},
                "indices": "11db3dc89429fb6d84c292c0f91d2452ce04a0ec266d6b95a46d7acaca2e145f",
                "bgra": "61571f904c6e73ab73497435bcf06034e073922aad973f9b6aa951a6604eaf79",
                "obj": "2e382eee97821011f5457221d69759dd3787b84f96465fec314731115751b4a3",
            }, room["actors"])
            self.assertEqual({
                "panel": "89A6F1526F23BE10015BF0509AEDAAB0F5C59DA0033569A385EDACE5B1525DD5",
                "pixels": 49056,
                "visits": 426,
                "dialogue": "3ADEA9E7BE39E16940BBBBFF3FC0051E8FCCB5521F1834EB209F53C92AC83AAB",
                "glyphs": 145267,
                "opaque": 5954656,
            }, room["overlays"])


if __name__ == "__main__":
    unittest.main()
