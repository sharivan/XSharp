"""Tests of X2 rendering controls with artificial memory and the public receipt."""
from importlib.util import find_spec
import json
from pathlib import Path
import sys
from tempfile import TemporaryDirectory
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_x2_water as water


def write(data, address, value):
    data[address:address+2] = value.to_bytes(2, "little")


class WaterLayout(unittest.TestCase):
    def test_halving_does_not_carry_into_the_next_channel(self):
        for shift in (0, 5, 10):
            for first in range(32):
                for second in range(32):
                    self.assertEqual(water.half(first << shift, second << shift),
                                     ((first+second)//2) << shift)
        self.assertEqual(water.half(0x7E00, 0x1840), 0x4920)
        self.assertEqual(water.half(0x7FFF, 0x1840), 0x4A0F)
        self.assertEqual(water.rgb5((123, 132, 148)), 0x4A0F)

    def test_bg3_page_wrap_flips_palette_and_transparency(self):
        v = bytearray(65536)
        v[0x20], v[0x21] = 0xA0, 0x60
        write(v, 0x1000, 0x2802)
        self.assertEqual([water.background(v, x, 0)[1] for x in range(4)], [9, 10, 11, 0])
        self.assertEqual(water.background(v, 258, 512), (0x2802, 11))
        write(v, 0x1800, 0xEC02)
        self.assertEqual(water.background(v, 5, -249), (0xEC02, 15))
        self.assertEqual(water.background(v, 5, -1), (0, 0))

    def test_obj_page_and_16_pixel_bounds(self):
        oam, v = bytearray(544), bytearray(65536)
        oam[:4] = bytes((8, 80, 0x0F, 0x34))
        oam[512] = 2
        v[0xC000+0x10*32+17] = 128
        self.assertEqual(water.object_index(oam, v, 0, 16, 88), (0x10, 0x34, 0xA8))
        oam[3] |= 0xC0
        self.assertEqual(water.object_index(oam, v, 0, 15, 87), (0x10, 0xF4, 0xA8))
        with self.assertRaisesRegex(ValueError, "outside"):
            water.object_index(oam, v, 0, 24, 87)
        with self.assertRaisesRegex(ValueError, "Transparent"):
            water.object_index(oam, v, 0, 16, 88)
        oam[512] = 0
        with self.assertRaisesRegex(ValueError, "16×16"):
            water.object_index(oam, v, 0, 15, 87)

    def test_line_zero_uses_ppu_row_one(self):
        self.assertEqual([water.first_wet(k) for k in (-224, -96, -92, -1, 0, 8)], [223, 95, 91, 0, 0, 0])
        with self.assertRaisesRegex(ValueError, "layout"):
            water.first_wet(-225)

    def test_scripts_and_layer_order(self):
        for mode, mask in water.PLANES.items():
            lua = water.script(Path("/private/run"), mode)
            self.assertIn("local LAST = 6021", lua)
            self.assertIn("movie.getreadonly()", lua)
            self.assertIn("cfg.FrameSkip==0", lua)
            self.assertNotIn("memory.write", lua)
            self.assertNotIn("joypad", lua)
            if mask is None:
                self.assertNotIn("emu.setrenderplanes", lua)
                self.assertIn('dump(i,"OAM",544)', lua)
            else:
                flags = ",".join("true" if n == "1" else "false" for n in mask)
                self.assertIn(f"emu.setrenderplanes({flags})", lua)
                self.assertNotIn('dump(i,"OAM",544)', lua)

    def test_capture_paths_and_unmatched_logs(self):
        with TemporaryDirectory() as temp:
            root = Path(temp)
            (root/".git").mkdir()
            with self.assertRaisesRegex(ValueError, "private"):
                water.private(root/"capture")
            folders = {k: root/k for k in water.PLANES}
            for key, d in folders.items():
                d.mkdir()
                (d/"frames.csv").write_text("frame\n" if key != "obj" else "changed\n")
            with self.assertRaisesRegex(ValueError, "Planes changed"):
                water.read_tables(folders)

    @unittest.skipUnless(find_spec("PIL"), "Install Pillow for the RGB comparison")
    def test_only_lower_operand_used_and_one_channel_failure_is_located(self):
        from PIL import Image
        bottom = Image.new("RGB", (256, 224), (255, 255, 255))
        normal = bottom.copy()
        normal.paste((123, 132, 148), (0, 91, 256, 224))
        screens = {"normal": normal, "bg12obj": bottom}
        pattern = [bytes([13 if j < 256 else 0])*256 for j in range(512)]
        cgram = bytearray(512)
        write(cgram, 26, 0x1840)
        first, counts = water.scan(screens, pattern, cgram, 0, -92, 5968)
        self.assertEqual((first, counts[0], counts[13]), (91, 23296, 34048))
        with self.assertRaisesRegex(ValueError, "changed row"):
            water.scan(screens, pattern, cgram, 0, -96, 5968)
        normal.putpixel((3, 123), (115, 132, 148))
        with self.assertRaisesRegex(ValueError, r"5968, \(3,123\)"):
            water.scan(screens, pattern, cgram, 0, -92, 5968)


    def test_checked_in_receipt_preserves_paired_rows_and_layer_controls(self):
        path = water.ROOT / "docs/parity/cloud-reviews"
        data = json.loads((path / "linux-x2-water.json").read_bytes())
        earlier = json.loads((path / "linux-wram.json").read_bytes())
        for key in ("core", "cx4Sha1", "emuhawkSha256", "waterboxFileSha256"):
            self.assertEqual(data[key], earlier[key])
        self.assertEqual(data["movieSha256"], earlier["seaCanthller"]["movieSha256"])
        self.assertEqual(data["romSha1"], earlier["romSha1"]["X2"])
        self.assertEqual(data["sceneCrlfSha256"], water.sea_reference()["captureFiles"]["scene.csv"])
        self.assertEqual(data["windows"], [list(w) for w in water.WINDOWS])
        self.assertEqual(data["planeSettings"], water.PLANES)
        self.assertEqual(data["capturedPerProcess"], 110)
        self.assertEqual((data["comparedImages"], data["matchedRgb5Pixels"]), (105, 6021120))
        self.assertEqual(sum(data["pixelsByIndex"].values()), 6021120)
        self.assertEqual(data["pixelsByIndex"]["0"], 1329664)
        self.assertEqual(len(set(data["sequenceRgbaSha256"].values())), 4)
        rows = {k[0]: k for k in data["rows"]}
        self.assertEqual(list(rows), [i for i in water.INDICES if i-1 in water.INDICES])
        self.assertEqual(rows[5968], [5968, 1, 610, 706, 127, -96, -92, 91, 0x3482, 0x1840, 0x2882])
        mismatches = []
        for i, row in rows.items():
            self.assertEqual(row[5], min(8, row[2]-row[3]))
            self.assertEqual(row[7], water.first_wet(row[6]))
            if i-1 in rows:
                self.assertEqual(row[6], rows[i-1][5])
            if water.first_wet(row[5]) != row[7]:
                mismatches.append(i)
        self.assertEqual(mismatches, data["differentRowsWithCurrentScroll"])
        self.assertEqual(len(mismatches), 13)
        self.assertEqual([(p["frame"], p["x"], p["y"], p["slot"]) for p in data["samples"]],
                         list(water.POINTS))
        self.assertEqual([p["final"] for p in data["samples"]], [0x4A0F, 0x7FFF, 0x7E00, 0x4920])
        for p in data["samples"]:
            self.assertNotEqual(p["withoutOBJ"], p["final"])
            self.assertEqual((p["action"], p["step"], p["imageSet"], p["image"], p["marker"]),
                             (0x10, 4, 0, 0x2B, 0x81))
            if p["frame"] == 5968:
                self.assertEqual((p["playerX256"], p["playerY256"], p["cameraX"], p["cameraY"]),
                                 (814616, 180880, 3072, 610))
            if p["bgCgram"] is not None:
                self.assertEqual((p["bgCgram"], p["mapWord"], p["bgColor"]), (10, 0x2803, 0x1840))
                self.assertEqual(water.half(p["objColor"], p["bgColor"]), p["final"])
            else:
                self.assertEqual(p["objColor"], p["final"])


if __name__ == "__main__":
    unittest.main()
