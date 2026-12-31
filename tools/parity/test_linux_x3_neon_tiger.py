"""Checks for the Neon Tiger charge reference. Private recordings stay outside Git."""
from hashlib import sha256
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
            self.assertIn('memory.read_bytes_as_array(0xC000,16384,"VRAM")', normal)
            self.assertNotRegex(normal, r"@[A-Z]+@")
            dash = live.AIR.script(Path(folder), "normal")
            self.assertIn("A=n>=2155 and n<=2160", dash)
            self.assertIn("w(0x09DD)<7470 or n>=2155 and n<=2160", dash)

    def test_object_coordinates_use_the_high_x_and_size_bits(self):
        oam = bytearray(544)
        for i in range(128):
            oam[4*i+1] = 224
        oam[4:8] = bytes((246, 100, 0, 8))
        oam[8:12] = bytes((11, 90, 0, 12))
        oam[512] = 3 << 2
        self.assertEqual([(-10, 100, 4, 16), (11, 90, 6, 8)], list(live.objects(oam)))
        self.assertEqual((255, 132, 8), live.rgb(31 | 16 << 5 | 1 << 10))

    def test_transparent_player_points_expose_the_indexed_body(self):
        sample = bytearray(9248)
        for i in range(128):
            sample[8704+4*i+1] = 224
        sample[8704:8712] = bytes((5, 4, 0, 0x22, 5, 4, 1, 0x28))
        sample[8448+34] = 31
        sample[8448+130] = 3
        tiles = bytearray(16384)
        tiles[0], tiles[32] = 128, 192
        visible, body = live.composite(sample, tiles, 4)
        self.assertEqual({(5, 4): 1, (6, 4): 1}, body)
        self.assertEqual({(5, 4): (1, live.rgb(31)), (6, 4): (4, live.rgb(3))}, visible)

    def test_tile_limit_can_expose_gold_under_dash_dust(self):
        sample = bytearray(9248)
        for i in range(128):
            sample[8704+4*i+1] = 224
        # Eighteen large objects cover 36 columns. Fetch drops the first
        # object when all eighteen are active, even for transparent tiles.
        for i in range(18):
            sample[8704+i*4:8708+i*4] = bytes((5, 8, 2 if i else 0, 0x28 if i else 0x24))
            sample[9216+i//4] |= 2 << (2*(i % 4))
        tiles = bytearray(16384)
        tiles[0] = tiles[64] = 128
        self.assertEqual(4, live.composite(sample, tiles, 4)[0][5, 8][0])
        sample[8704+17*4+1] = 224
        self.assertEqual(2, live.composite(sample, tiles, 4)[0][5, 8][0])

    def assert_tiles(self, normal, paused, expected):
        obj = (normal / "obj.bin").read_bytes()
        self.assertEqual(obj, (paused / "obj.bin").read_bytes())
        self.assertEqual(expected, sha256(obj).hexdigest())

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
        checks = live.check_room(normal)
        if (normal / "obj.bin").exists() or (paused / "obj.bin").exists():
            self.assert_tiles(normal, paused, "2cc6e7410a24ab9e5d9360e63afb511983573bdac15b2b30647d6f5d490b9f71")
            self.assertEqual({"exposed": 403849, "player": 3868, "dust": 0, "outside": 140},
                             checks.pop("composition"))
        self.assertEqual({
            "updates": 236, "compared": 400231, "masked": 7626,
            "plane": "3913e87681c1bdb0534104d2b46dae0ee35a1b03d4a95b18318c901e86ee890f",
            "colors": "d71e838e0b585381cca3e77df27b705af3318c71f9f7c814977b9699365e525a",
            "charge": "d0b4e19be63abb7dfff97f5ed03345e474a2f1ccfeae477e350044f4cd637f54",
        }, checks)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_X3_TIGER_AIR"), "Requires the rising claw capture pair")
    def test_dash_puts_x_in_range_of_the_rising_claw(self):
        base = live.private(Path(os.environ["XSHARP_TEST_X3_TIGER_AIR"]))
        normal, paused = [base / mode for mode in live.MODES]
        result = live.AIR.compare(normal, paused)
        self.assertEqual(271, result["count"])
        self.assertEqual("6286caa22562eb6dffe03b49244967f8ef01bbbc9d5fe7f5c98a4c882a03fb06", result["rgba"])
        self.assertEqual({
            "samples.csv": "dd9aa773809e932273f1db66fe15d71d223595f368406c10c1ea6e1fb1cded95",
            "calls.csv": "517a54be31d5ab7d63043e057eccd25bb9fbadb39991ef0683284f115c5a3445",
            "low.bin": "275af2a09a36c3ec545a4a43a2ef7f68ee68d09ac248cae14a6e05bbc08f6d29",
        }, result["hashes"])
        self.assert_tiles(normal, paused, "916df3e3b0900e68a74a09106cbafa87f95f391193d0df2926d93a4832c3fc4c")
        self.assertEqual({
            "updates": 236, "compared": 393088, "masked": 21549,
            "plane": "c25132249add4a5ef52da0866e2ff7debc8493a4b69319704839d2b162131d8a",
            "colors": "ceed3a06bd96a41f73a322550a2826cbbae871ce6dd1734a83d99fc2e16be76e",
            "charge": "556deb6df5a5f12e5387b41bf297f50ed6ad143a4bb48dda4807883ea968dccb",
            "visitor": "a1e91aaca96f012e221e7b1e4ffefc27e60f5375bc5f16c96c8ceab657e286c4",
            "composition": {"exposed": 402380, "player": 11582, "dust": 675, "outside": 0},
        }, live.check_room(normal, air=True))


if __name__ == "__main__":
    unittest.main()
