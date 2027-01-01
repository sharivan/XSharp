"""Offline checks for the input-only X3 stage 07 graphics reference."""
from hashlib import sha256
from io import BytesIO
import json
import os
from pathlib import Path
import sys
from tempfile import TemporaryDirectory
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_x3_tunnel as live


class TunnelReference(unittest.TestCase):
    def test_observer_only_uses_the_controller_and_checks_both_modes(self):
        with TemporaryDirectory() as directory:
            scripts = [live.script(Path(directory), mode) for mode in live.MODES]
        self.assertIn("local paused = false", scripts[0])
        self.assertEqual(scripts[0].replace("local paused = false", "local paused = true"), scripts[1])
        for token in ("memory.write", "savestate.", "movie.load", "memory.usememorydomain"):
            self.assertNotIn(token, scripts[0])
        for token in ("not movie.isloaded()", "joypad.set(keys,1)", "emu.frameadvance()", "client.speedmode(100)",
                      "emu.framecount()==n", "client.ispaused()==paused", "client.screenshot(",
                      "client.bufferwidth()==256 and client.bufferheight()==224", live.read_pad()):
            self.assertIn(token, scripts[0])
        self.assertEqual(30839, live.LENGTH)
        self.assertEqual(live.CONTROLLER, sha256(live.read_pad().encode("ascii")).hexdigest())

    def test_matching_bytes_decode_once_and_different_compression_checks_both_images(self):
        from PIL import Image

        domains = [sha256(b"sample").digest()] * len(live.DOMAINS)

        def check():
            images = sha256()
            result = live.check_frame(left, right, 1, domains, domains,
                                      {key: sha256() for key in live.DOMAINS}, images)
            self.assertEqual(sha256(result).digest(), images.digest())
            return result

        with TemporaryDirectory() as directory:
            left, right = (Path(directory)/m for m in live.MODES)
            left.mkdir()
            right.mkdir()
            one, two = left/"1.png", right/"1.png"
            image = Image.new("RGBA", (256, 224), (17, 18, 19, 20))
            image.save(one, compress_level=1)
            two.write_bytes(one.read_bytes())
            with patch.object(live, "pixels", wraps=live.pixels) as decode:
                self.assertEqual(image.tobytes(), check())
                self.assertEqual(1, decode.call_count)
                image.save(two, compress_level=9)
                self.assertNotEqual(one.read_bytes(), two.read_bytes())
                self.assertEqual(image.tobytes(), check())
                self.assertEqual(3, decode.call_count)
            image.putpixel((255, 223), (17, 18, 19, 21))
            image.save(two)
            with self.assertRaisesRegex(ValueError, "RGBA mismatch at 1"):
                check()
            Image.new("RGBA", (256, 223)).save(one)
            two.write_bytes(one.read_bytes())
            with self.assertRaisesRegex(ValueError, "Different SNES output size"):
                check()
            one.write_bytes(b"broken")
            two.write_bytes(b"broken")
            with self.assertRaises(OSError):
                check()

    def test_every_update_must_have_matching_state_domains_and_pixels(self):
        with TemporaryDirectory() as directory:
            roots = [Path(directory)/name for name in live.MODES]
            domains = "frame," + ",".join(live.DOMAINS) + "\n"
            trace = ",".join(live.FIELDS) + "\n"
            for n in (1, 2):
                domains += str(n) + ("," + "AB"*32)*len(live.DOMAINS) + "\n"
                trace += str(n) + ",0"*(len(live.FIELDS)-1) + "\n"
            for root in roots:
                root.mkdir()
                (root/"domains.csv").write_text(domains)
                (root/"trace.csv").write_text(trace)
                (root/"1.png").write_bytes(b"a")
                (root/"2.png").write_bytes(b"b")
            with patch.object(live, "pixels", BytesIO.read):
                result, _ = live.compare_frames(*roots, 2)
                self.assertEqual(result["rgba"], sha256(b"ab").hexdigest())
                for file, modified, reason in (
                    ("1.png", b"c", "RGBA mismatch at 1"),
                    ("domains.csv", domains.replace("AB", "09", 1).encode(), "WRAM:131072 mismatch"),
                    ("trace.csv", trace.replace("1,0", "1,1", 1).encode(), "State mismatch"),
                    ("trace.csv", trace.replace("\n2,", "\n1,").encode(), "Missing or extra"),
                    ("domains.csv", domains[:domains.index("\n2,")+1].encode(), "Incomplete"),
                ):
                    with self.subTest(file=file, reason=reason):
                        target = roots[1]/file
                        target.write_bytes(modified)
                        with self.assertRaisesRegex(ValueError, reason):
                            live.compare_frames(*roots, 2)
                        target.write_bytes((roots[0]/file).read_bytes())
                (roots[1]/"3.png").touch()
                with self.assertRaisesRegex(ValueError, "image count"):
                    live.compare_frames(*roots, 2)

    def test_low_oam_index_wins_a_tie_and_zero_is_transparent(self):
        oam, vram, cgram = bytearray(544), bytearray(65536), bytearray(512)
        oam[:8] = bytes((10, 20, 0, 0x2C, 10, 20, 1, 0x2C))
        vram[0xC000] = 128
        vram[0xC021] = 192
        cgram[450:454] = b"\x1f\x00\x00\x7c"
        self.assertEqual({(10, 20): 31, (11, 20): 31744},
                         live.object_colors(vram, oam, cgram, range(2), 2, 6))
        with self.assertRaisesRegex(ValueError, "attributes"):
            live.object_colors(vram, oam, cgram, range(2), 3, 6)

    def test_priority_and_transparency_after_oam_selection(self):
        high, low, clear = (True, 3), (False, 2), (True, 0)
        self.assertEqual(("OBJ3", 8), live.visible_source(high, high, (3, 8)))
        self.assertEqual(("BG1H", 3), live.visible_source(high, high, (2, 8)))
        self.assertEqual(("BG2H", 3), live.visible_source(low, high, (2, 8)))
        self.assertEqual(("OBJ2", 8), live.visible_source(low, low, (2, 8)))
        self.assertEqual(("BG1L", 2), live.visible_source(low, low, (1, 8)))
        self.assertEqual(("BG2L", 2), live.visible_source(clear, low, (1, 8)))
        self.assertEqual(("OBJ0", 8), live.visible_source(clear, clear, (0, 8)))
        self.assertEqual(("backdrop", 0), live.visible_source(clear, clear, None))

        oam, vram, cgram = bytearray(544), bytearray(65536), bytearray(512)
        oam[:8] = bytes((0, 0, 1, 0x20, 0, 0, 1, 0x32))
        vram[0xC020] = 128
        cgram[258], cgram[290] = 1, 2
        first = live.visible_objects(vram, oam, cgram)[0, 0]
        self.assertEqual((2, 1, 0), first)
        self.assertEqual(("BG1H", 3), live.visible_source(high, clear, first))

    def test_thirty_third_object_drops_only_on_full_lines(self):
        oam, vram, cgram = bytearray(544), bytearray(65536), bytearray(512)
        oam[1:512:4] = bytes([240]) * 128
        for slot in range(32):
            oam[4*slot:4*slot+4] = bytes((100, 1, 0, 0x20))
        # A transparent row still takes up space in the 32-entry list.
        oam[128:132] = bytes((10, 8, 1, 0x30))
        vram[0xC020] = vram[0xC022] = 128
        cgram[258] = 9
        found = live.visible_objects(vram, oam, cgram)
        self.assertNotIn((10, 8), found)
        self.assertEqual((3, 9, 32), found[10, 9])
        oam[1] = 240
        self.assertEqual((3, 9, 32), live.visible_objects(vram, oam, cgram)[10, 8])

    def test_scanline_fetches_thirty_four_tiles_starting_at_the_last_object(self):
        oam, vram, cgram = bytearray(544), bytearray(65536), bytearray(512)
        oam[1:512:4] = bytes([240]) * 128
        for slot in range(17):
            oam[4*slot:4*slot+4] = bytes((100, 20, 3, 0x20))
            oam[512+slot//4] |= 2 << (2*(slot % 4))
        oam[:4] = bytes((40, 20, 0, 0x20))
        vram[0xC000] = vram[0xC020] = 128
        cgram[258] = 9
        self.assertEqual({(40, 20), (48, 20)}, set(live.visible_objects(vram, oam, cgram)))
        # Tile 35 costs the first object's right half, regardless of flip.
        oam[68:72] = bytes((180, 20, 3, 0x30))
        self.assertEqual({(40, 20)}, set(live.visible_objects(vram, oam, cgram)))
        oam[3] |= 0x40
        self.assertEqual({(47, 20)}, set(live.visible_objects(vram, oam, cgram)))
        # A completely clipped half does not normally occupy a fetch.
        oam[4] = 248
        oam[512] |= 4
        self.assertEqual({(47, 20), (55, 20)}, set(live.visible_objects(vram, oam, cgram)))
        # Raw X = 256 is counted even though none of its pixels are on screen.
        oam[4] = 0
        self.assertEqual({(47, 20)}, set(live.visible_objects(vram, oam, cgram)))

    def test_maps_have_separate_pages_and_honor_tile_flips(self):
        ram = bytearray(65536)
        ram[0xA800:0xA802] = bytes((1, 0xEC))
        ram[0x2020+14] = 1
        self.assertEqual((True, 49), live.stage_cell(ram, 1, 256, 0))
        self.assertEqual((True, 49), live.stage_cell(ram, 1, 768, 256))
        self.assertEqual((True, 0), live.stage_cell(ram, 1, 263, 7))
        self.assertEqual((False, 0), live.stage_cell(ram, 1, 0, 0))
        self.assertEqual((False, 0), live.stage_cell(ram, 2, 256, 0))

    def test_rejects_stage_with_intro_graphics(self):
        with TemporaryDirectory() as directory:
            folder = Path(directory)
            for n in (14400, 23100):
                (folder/f"{n}-VRAM.bin").write_bytes(bytes(65536))
            with self.assertRaisesRegex(ValueError, "intro tiles"):
                live.graphics_banks(folder)

    def test_published_evidence_covers_every_input_and_all_seven_composites(self):
        ref = json.loads((live.ROOT/"paired.json").read_text(encoding="utf-8"))
        self.assertEqual((live.CONTROLLER, live.LENGTH, "BSNESv115+", [256, 224], 100),
                         (ref["controller"], ref["paired"]["frames"], ref["core"], ref["size"], ref["speed"]))
        self.assertEqual(set(live.DOMAINS), set(ref["paired"]["domains"]))
        self.assertEqual(set(map(str, live.KEYS)), ref["paired"]["samples"].keys())
        self.assertEqual(ref["paired"]["samples"].keys(), ref["milestones"].keys())
        self.assertEqual((23456, 20544), (ref["banks"]["length"], ref["banks"]["differentBytes"]))
        self.assertEqual("1cb6e16f7eb0cc202e7102bb70608b424b4ac37112da3fa43815c39af464144e", ref["banks"]["intro"])
        self.assertNotEqual(ref["banks"]["intro"], ref["banks"]["cave"])
        self.assertEqual({23040, 23100, 23160, 23220, 23280, 26220, 26234}, set(map(int, ref["planes"])))
        for i, entry in ref["planes"].items():
            self.assertEqual(256*224, sum(entry["pixels"].values()))
            self.assertLess(entry["scrollFrom"], int(i))
            self.assertGreater(entry["coveredObj2"], 0)
        for frame, values in [(23100, (7, 2969, 1711, 2841, 1536, 0x2B)),
                              (26234, (7, 4122, 1455, 4096, 1280, 0x30))]:
            row = ref["milestones"][str(frame)]
            self.assertEqual(values, tuple(row[k] for k in ("stage", "x", "y", "left", "top", "id")))
        self.assertEqual({"23100": 107, "23280": 139}, ref["drill"])
        self.assertEqual(dict(frame=26234, pixels=1387, overlap=425, distinct=385), ref["arm"])
        self.assertEqual(43, len(ref["defeat"]["explosionStart"]))
        self.assertEqual(list(range(96, 337, 4)), ref["defeat"]["smokeStart"])
        self.assertEqual(675, ref["defeat"]["visits"]["30744"])

    def test_private_rejection_of_stale_captures_when_available(self):
        import struct
        import zlib

        directory = os.environ.get("XSHARP_TEST_X3_LEGACY_PPU")
        if not directory:
            self.skipTest("Requires archived Mercury diagnostics")
        folder = live.private(Path(directory))
        bank = json.loads((live.ROOT/"paired.json").read_text(encoding="utf-8"))["banks"]
        start = 12 + 131072 + bank["startByte"]
        cases = (("rhino-drill", 205, 579, 7, 1), ("rhino-hc", 270, 1269, 7, 1),
                 ("rhino-def", 0, 1059, 7, 1), ("beetle-hp0", 0, 804, 3, 2),
                 ("beetle-hp6", 0, 537, 3, 2), ("cat-laser", 68, 379, 5, 0),
                 ("cat-reboot", 68, 204, 5, 0), ("lift01", 390, 2159, 1, 0))
        for trial, first, last, stage, checkpoint in cases:
            for number in range(first, last+1):
                path = folder/trial/f"{number}.fr"
                data = zlib.decompress(path.read_bytes())
                self.assertEqual((512, 224, 2048), struct.unpack_from("<III", data), path)
                self.assertEqual((stage, checkpoint), (data[12+0x1FAE], data[12+0x1FB5]), path)
                self.assertEqual(bank["intro"], sha256(data[start:start+bank["length"]]).hexdigest(), path)
                if number == first:
                    samples = memoryview(data)[12+131072+65536+544+512+256:].cast("I")
                    self.assertEqual(len(samples), 512*224)
                    self.assertEqual(samples[::2], samples[1::2], path)

    def test_private_evidence_when_available(self):
        directory = os.environ.get("XSHARP_TEST_X3_TUNNEL")
        if not directory:
            self.skipTest("Requires both private stage 07 BizHawk runs")
        parent = Path(directory)
        result = live.compare(*((parent/mode).resolve(strict=True) for mode in live.MODES))
        reviewed = json.loads((live.ROOT/"paired.json").read_text(encoding="utf-8"))
        for name in result.keys() - {"warnings"}:
            self.assertEqual(reviewed[name], result[name])


if __name__ == "__main__":
    unittest.main()
