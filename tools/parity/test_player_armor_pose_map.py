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

    def test_x1_uses_xy_tile_flags_instead_of_the_sequels_part_order(self):
        with tempfile.TemporaryDirectory() as temporary:
            root = Path(temporary)
            rom, row = self.fixture(root, True)
            offset = 13 * 32768 + 0x200
            rom[offset:offset + 5] = bytes([1, 248, 248, 0, 32])
            pixels, _, _ = poses.native_pixels(rom, row, root, x1=True)
            self.assertEqual(256, len(pixels))
            self.assertEqual(2, pixels[-8, -8])
            with self.assertRaisesRegex(ValueError, "absent from captured OAM"):
                poses.native_pixels(rom, row, root)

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

    def test_equipment_layers_must_match_their_own_source_assembly(self):
        with tempfile.TemporaryDirectory() as temporary:
            root = Path(temporary)
            rom, row = self.fixture(root, True)
            def write(address, data):
                offset = ((address >> 16) & 127) * 32768 + (address & 32767)
                rom[offset:offset + len(data)] = data
            write(0x8D8000 + 0x5D * 3, (0x8D8300).to_bytes(3, "little"))
            write(0x8D8300, (0x8D8400).to_bytes(3, "little"))
            write(0x8D8400, bytes([1, 0, 0, 240, 3]))
            oam = bytearray((root / "synthetic-OAM.bin").read_bytes())
            oam[60:64] = bytes([56, 48, 3, 0x62])
            (root / "synthetic-OAM.bin").write_bytes(oam)
            vram = bytearray((root / "synthetic-VRAM.bin").read_bytes())
            for y in range(8): vram[0xC000 + 3 * 32 + y * 2] = 255
            (root / "synthetic-VRAM.bin").write_bytes(vram)
            pixels, receipts, _ = poses.native_pixels(rom, row | {"armor": "2"}, root, True)
            self.assertEqual(320, len(pixels))
            self.assertEqual([0, 0x5D], [r["sheet"] for r in receipts])
            self.assertEqual(1, pixels[-8, -16])
            oam[60] += 1
            (root / "synthetic-OAM.bin").write_bytes(oam)
            with self.assertRaisesRegex(ValueError, "sheet 5D"):
                poses.native_pixels(rom, row | {"armor": "2"}, root, True)

    def test_duplicate_ghost_draws_do_not_replace_the_last_complete_body(self):
        with tempfile.TemporaryDirectory() as temporary:
            root = Path(temporary)
            rom, row = self.fixture(root, True)
            oam = bytearray((root / "synthetic-OAM.bin").read_bytes())
            oam[40:44] = oam[64:68]
            oam[514] = 2 << 4
            (root / "synthetic-OAM.bin").write_bytes(oam)
            pixels, receipts, _ = poses.native_pixels(rom, row, root)
            self.assertEqual([10, 16], receipts[0]["oamBodyStarts"])
            self.assertEqual(256, len(pixels))

    def test_normal_native_palette_preserves_the_atlas_white_color_identity(self):
        cgram = bytearray(512)
        cgram[290:292] = (30 | 30 << 5 | 30 << 10).to_bytes(2, "little")
        cgram[314:316] = (28 | 28 << 5 | 28 << 10).to_bytes(2, "little")
        colors = poses.player_palette(cgram)
        self.assertEqual(1, colors[240, 240, 240, 255])
        self.assertEqual(13, colors[224, 224, 224, 255])
        with self.assertRaises(ValueError): poses.player_palette(cgram[:-1])


if __name__ == "__main__":
    unittest.main()
