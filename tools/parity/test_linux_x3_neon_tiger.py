"""Checks for the Neon Tiger charge reference. Private recordings stay outside Git."""
import os
from pathlib import Path
import sys
import tempfile
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_x3_neon_tiger as live


class TigerChargeCapture(unittest.TestCase):
    def test_modes_have_identical_controls_and_starting_health(self):
        with tempfile.TemporaryDirectory() as folder:
            normal, paused = [live.TRACE.script(Path(folder), mode) for mode in live.MODES]
            self.assertEqual(normal, paused.replace("local STEP=true", "local STEP=false"))
            self.assertIn("client.SetSoundOn(false)", normal)
            self.assertIn("client.speedmode(100)", normal)
            self.assertIn("BSNESv115+", normal)
            self.assertIn("assert(emu.framecount()==n", normal)
            self.assertIn("memory.write_u8(d+0x27,0x89", normal)
            self.assertIn("encounter==1806 and armed==2077", normal)
            self.assertNotRegex(normal, r"@[A-Z]+@")

    def test_object_coordinates_use_the_high_x_and_size_bits(self):
        oam = bytearray(544)
        for i in range(128):
            oam[4*i+1] = 224
        oam[4:8] = bytes((246, 100, 0, 8))
        oam[8:12] = bytes((11, 90, 0, 12))
        oam[512] = 3 << 2
        self.assertEqual([(-10, 100, 4, 16), (11, 90, 6, 8)], list(live.objects(oam)))
        self.assertEqual((255, 132, 8), live.rgb(31 | 16 << 5 | 1 << 10))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_X3_TIGER"), "Requires private BSNESv115+ recordings")
    def test_palette_and_body_pixels_on_every_display_update(self):
        base = live.private(Path(os.environ["XSHARP_TEST_X3_TIGER"]))
        normal, paused = [base / mode for mode in live.MODES]
        result = live.TRACE.compare(normal, paused)
        self.assertEqual(271, result["count"])
        self.assertEqual("ec9c2bccc2108a30cfd661842443ae555912394c14156266edbd512554932c57", result["rgba"])
        self.assertEqual({
            "samples.csv": "057aeed611210784fcdd4614b0589aa73177c132c32392687316cdae5f4aefe6",
            "calls.csv": "e39c8484621f757cca3b78d4af0085b132837919ffe4b92f7a81e4088e81c341",
            "low.bin": "4edb3e3f71b1847bb9952fe6df527fd4bb960cdc6e9e6e0df8cc084856d2d4a0",
        }, result["hashes"])
        self.assertEqual({"updates": 236, "compared": 400231, "masked": 7626}, live.check_room(normal))


if __name__ == "__main__":
    unittest.main()
