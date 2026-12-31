"""Consecutive Toxic Seahorse captures are optional and stay outside the repository."""
import os
from pathlib import Path
import sys
import tempfile
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_x3_acid as live


class AcidImpactCapture(unittest.TestCase):
    def test_capture_modes_share_all_inputs_and_hooks(self):
        with tempfile.TemporaryDirectory() as folder:
            normal, paused = [live.script(Path(folder), mode) for mode in live.MODES]
            self.assertEqual(normal, paused.replace("local STEP=true", "local STEP=false"))
            self.assertIn("client.SetSoundOn(false)", normal)
            self.assertIn("client.speedmode(100)", normal)
            self.assertIn("BSNESv115+", normal)
            self.assertIn("assert(emu.framecount()==n", normal)
            self.assertNotIn("@SITES@", normal)
            self.assertNotIn("@LAST@", normal)
            self.assertIn("memory.write_u8(d+0x27,12", normal)
            self.assertIn("0x39A9EA", normal)
            self.assertIn("assert(applied and lowered)", normal)
            self.assertNotRegex(normal, r"@[A-Z]+@")

    @unittest.skipUnless(os.getenv("XSHARP_TEST_X3_ACID"), "Requires private BSNESv115+ recordings")
    def test_capture_pair(self):
        base = live.private(Path(os.environ["XSHARP_TEST_X3_ACID"]))
        normal, paused = [base / mode for mode in live.MODES]
        result = live.compare(normal, paused)
        self.assertEqual(831, result["count"])
        self.assertEqual("c8b49c0d21b38645e76f766d8b92a461ff444aa52cdbb2ef8bebba557c6710f8", result["rgba"])
        self.assertEqual({
            "samples.csv": "939323e5c7df1ea55194868f571f4bc5bdccd70d1797c8b517ffa11dee22832e",
            "calls.csv": "94a941d5d81659bb4e4eb0d8c700261c833e81b71bcda8279c42be7f5364dbf9",
            "low.bin": "cc484c630005a5bfceae6ce8601e8a92fbd7674183556f82a0a65be02c1b74c0",
        }, result["hashes"])
        self.assertEqual({"landings": 6, "sprays": 18, "first": 1945, "last": 2055}, live.check_room(normal))


if __name__ == "__main__":
    unittest.main()
