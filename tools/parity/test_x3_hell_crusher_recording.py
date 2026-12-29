"""Independent Hell Crusher pixel references from two controller-only BSNES branches."""
from hashlib import sha256
import os
from pathlib import Path
import struct
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))

import annotated_routines as asm


# One complete, unflashed example per pose of group $B5, in directory order.
# (run, video frame, actor WRAM offset, first slot, opaque pixels)
SAMPLES = (
    ("hcUp1", 26200, 0x0D18, 45, 2747),
    ("hcUp1", 26198, 0x0D18, 45, 2742),
    ("hcUp1", 26300, 0x0D18, 36, 2872),
    ("hcUp1", 26304, 0x0D18, 40, 2860),
    ("hcUp1", 26308, 0x0D18, 40, 2861),
    ("hcUp1", 26312, 0x0D18, 39, 2897),
    ("hcUp1", 26316, 0x0D18, 46, 2904),
    ("hcUp1", 26320, 0x0D18, 36, 2868),
    ("hcUp1", 26324, 0x0D18, 40, 2862),
    ("hcUp1", 26328, 0x0D18, 40, 2860),
    ("hcUp1", 26330, 0x0D18, 44, 2259),
    ("hcUp1", 26200, 0x0D58, 24, 1387),
    ("hcUp1", 26202, 0x0D58, 24, 1387),
    ("hcParts1", 26303, 0x0D58, 18, 1364),
    ("hcParts1", 26308, 0x0D58, 17, 1348),
    ("hcParts1", 26315, 0x0D58, 17, 1345),
    ("hcParts1", 26316, 0x0D58, 24, 747),
    ("hcParts1", 26318, 0x18B8, 33, 96),
    ("hcUp1", 26332, 0x1878, 72, 96),
    ("hcParts1", 26316, 0x1318, 17, 670),
    ("hcUp1", 26330, 0x1318, 37, 670),
    ("hcUp1", 26102, 0x1958, 74, 140),
    ("hcUp1", 26102, 0x1998, 76, 36),
    ("hcUp1", 26102, 0x1B58, 83, 42),
)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3") and os.environ.get("XSHARP_TEST_CRUSHER_POSES"),
                     "Requires X3 USA and the two private Tunnel Rhino pose exports")
class CrusherRecordingTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.root = Path(os.environ["XSHARP_TEST_CRUSHER_POSES"])
        rom = asm.load_game("X3")
        table = int.from_bytes(asm.read(rom, 0x0D8000 + 3*0xB5, 3), "little")
        cls.parts = []
        for pose in range(24):
            start = int.from_bytes(asm.read(rom, table + 3*pose, 3), "little")
            length = asm.read(rom, start, 1)[0]
            cls.parts.append(list(struct.iter_unpack("<BbbB", asm.read(rom, start+1, length*4))))

    def data(self, run, frame, domain):
        return (self.root/run/f"{frame}-{domain}.bin").read_bytes()

    def submission(self, ram, oam, base):
        from linux_x3_tunnel import object_bounds, u16

        self.assertEqual(ram[base+22], 0xB5)
        pose = ram[base+23] & 127
        x = u16(ram, base+5) - u16(ram, 0xB5)
        y = u16(ram, base+8) - u16(ram, 0xB7)
        attr = ram[base+17]
        assembly = [(x+dx, (y+dy) & 255, 16 if f & 32 else 8, tile, attr | (f & 192))
                    for f, dx, dy, tile in self.parts[pose]]
        actual = [(*object_bounds(oam, i), oam[4*i+2], oam[4*i+3]) for i in range(128)]
        indices = [i for i, part in enumerate(actual) if part == assembly[0]
                   and actual[i:i+len(assembly)] == assembly]
        self.assertEqual(len(indices), 1, (base, pose, x, y, assembly[0]))
        return indices[0], pose, x, y, attr

    def test_both_branches_keep_the_inputs_domains_and_rgba(self):
        from linux_x3_tunnel import pixels

        for name, end, expected in (
                ("hcParts", 26550, (
                    "db4adfa79130d348d128a1b2e13c83234026d5e75ddf8a480e2629dfa71db0d9",
                    "5bb58a34e0eb7c6aeac52c2a32a87b1ce8a2775f709115698bbdd73517af8ca4",
                    "9b8ee7a04617282d0fd6109ed6c1368a19083fdbfe49833922e539eec59b6f49")),
                ("hcUp", 26400, (
                    "9cff9733e0526ad0ae13a4256b74d07fe964e30e2ccf4fc37c96336a3662ed2d",
                    "2ee19dd78ec581d43df3ed4da1790386f379e7761e643995f0c3a41dfe22e487",
                    "00d1ff249e84099f2099470a9cd7f69d701e11c29066cb6929375e308ce4a41a")),
        ):
            for mode in ("1", "2"):
                run = self.root / (name + mode)
                controls = (run/"pad.tsv").read_bytes()
                domains = (run/"domains.csv").read_bytes().split(b"\n", 1)[1]
                video = sha256()
                for frame in range(26101, end+1):
                    video.update(pixels(run/f"{frame}.png"))
                self.assertEqual((sha256(controls).hexdigest(), sha256(domains).hexdigest(), video.hexdigest()),
                                 expected, (name, mode))

    def test_ordered_arm_and_cab_submissions(self):
        for run, end in (("hcUp1", 26400), ("hcParts1", 26550)):
            for frame in range(26220, end+1):
                ram = self.data(run, frame-1, "WRAM")
                oam = self.data(run, frame, "OAM")
                arm, a, _, _, arm_attr = self.submission(ram, oam, 0xD58)
                cab, c, _, _, cab_attr = self.submission(ram, oam, 0xD18)
                self.assertLessEqual(arm + len(self.parts[a]), cab, (run, frame))
                self.assertTrue(11 <= a <= 16 and 0 <= c <= 10)
                self.assertEqual((ram[0xD6A], ram[0xD2A]), (2, 8))
                self.assertIn((arm_attr, cab_attr), ((0x39, 0x29), (0x31, 0x21)))

    def test_original_pixels_at_actor_origin(self):
        from linux_x3_tunnel import object_colors

        # Render independently from the actual PPU, without reading engine assets.
        canvases = []
        for expected, (run, frame, base, index, count) in enumerate(SAMPLES):
            ram = self.data(run, frame-1, "WRAM")
            vram, oam, cgram = (self.data(run, frame, d) for d in ("VRAM", "OAM", "CGRAM"))
            first, pose, x, y, attr = self.submission(ram, oam, base)
            self.assertEqual((pose, first), (expected, index))
            slots = range(index, index+len(self.parts[pose]))
            colors = object_colors(vram, oam, cgram, slots, attr >> 4 & 3, 4)
            self.assertEqual(len(colors), count, pose)
            canvas = bytearray(160*160*4)
            for (px, py), value in colors.items():
                col, row = 80+px-x, 80+py-y
                self.assertTrue(0 <= col < 160 and 0 <= row < 160)
                struct.pack_into("<BBBB", canvas, (row*160+col)*4,
                                 (value >> 10 & 31)*8, (value >> 5 & 31)*8, (value & 31)*8, 255)
            canvases.append(canvas)
        for start, end, digest in (
                (0, 11, "4502EEAD58CC845BEB3AB13BFB2FA9121E3B8EAAD89DA352B068662C06098FCE"),
                (11, 17, "190045040D4277BCE409E80D9861ADF8341F5C0ECE260D83A96B6EC47455E7AD"),
                (17, 21, "4115234320BB908B8046E8DD15545B10E69E518D36DF6B6831D03B07E95A8BDE"),
                (21, 24, "198F5B1F3136C4809222939C4E182AE96A3C1FA2B2368ABC1D5DFAA3C88B0317"),
        ):
            self.assertEqual(sha256(b"".join(canvases[start:end])).hexdigest().upper(), digest)
