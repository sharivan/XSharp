import importlib.util
from pathlib import Path
import tempfile
import unittest

spec = importlib.util.spec_from_file_location("armor_pose_map", Path(__file__).with_name("extract_player_armor_pose_map.py"))
poses = importlib.util.module_from_spec(spec)
spec.loader.exec_module(poses)


class PlayerArmorPoseTests(unittest.TestCase):
    def fixture(self, root, right):
        rom = bytearray(0x80000)
        def write(address, data):
            offset = ((address >> 16) & 127) * 32768 + (address & 32767)
            rom[offset:offset + len(data)] = data
        write(0x8D8000, (0x8D8100).to_bytes(3, "little"))
        write(0x8D8100, (0x8D8200).to_bytes(3, "little"))
        write(0x8D8200, bytes([1, 32, 248, 248, 0]))
        row = dict(name="synthetic", cpu_frame="10", ppu_frame="11", sheet="0", image="0",
                   attributes=str(0x62 if right else 0x22), tile_offset="0", x=str(64 * 256), y=str(64 * 256),
                   camera_x="0", camera_y="0")
        vram = bytearray(65536)
        for tile, color in [(0, 1), (1, 2), (16, 3), (17, 4)]:
            for y in range(8):
                for plane in range(4):
                    vram[0xC000 + tile * 32 + y * 2 + plane // 2 * 16 + plane % 2] = 255 if color & (1 << plane) else 0
        oam = bytearray(544)
        for i in range(128):
            oam[i * 4 + 1] = 240
        oam[64:68] = bytes([56, 56, 0, int(row["attributes"])])
        oam[516] = 2
        for domain, buffer in [("VRAM", vram), ("CGRAM", bytes(512)), ("OAM", oam)]:
            (root / f"synthetic-{domain}.bin").write_bytes(buffer)
        return rom, row

    def test_source_validated_sixteen_pixel_tiles_use_the_nmi_mirroring(self):
        with tempfile.TemporaryDirectory() as temporary:
            root = Path(temporary)
            for right in (False, True):
                rom, row = self.fixture(root, right)
                pixels, receipts, hashes = poses.native_pixels(rom, row, root)
                self.assertEqual(256, len(pixels))
                self.assertEqual(2 if right else 1, pixels[-8, -8])
                self.assertEqual(1 if right else 2, pixels[0, -8])
                self.assertEqual(4 if right else 3, pixels[-8, 0])
                self.assertEqual("8D8200", receipts[0]["address"])
                self.assertEqual({"VRAM", "CGRAM", "OAM"}, set(hashes))

    def test_wrong_cpu_origin_or_frame_is_rejected_before_tiles_are_used(self):
        with tempfile.TemporaryDirectory() as temporary:
            root = Path(temporary)
            rom, row = self.fixture(root, True)
            with self.assertRaisesRegex(ValueError, "absent from captured OAM"):
                poses.native_pixels(rom, row | {"x": str(65 * 256)}, root)
            with self.assertRaisesRegex(ValueError, "one frame"):
                poses.native_pixels(rom, row | {"ppu_frame": "12"}, root)

    def test_matching_keeps_the_native_pivot_and_reports_inexact_art(self):
        native = {(-2, -1): 1, (-1, -1): 2, (-2, 0): 3}
        atlas = {(x + 10, y + 8): color for (x, y), color in native.items()}
        match = poses.best_match(native, atlas, (0, 0, 20, 20))
        self.assertEqual([10, 8], match["origin"])
        self.assertEqual([8, 7, 2, 2], match["sourceBox"])
        self.assertEqual(1, match["exactCandidates"])
        atlas[8, 8] = 4
        match = poses.best_match(native, atlas, (0, 0, 20, 20))
        self.assertGreater(match["mismatchedPixels"], 0)
        self.assertEqual(0, match["exactCandidates"])


if __name__ == "__main__":
    unittest.main()
