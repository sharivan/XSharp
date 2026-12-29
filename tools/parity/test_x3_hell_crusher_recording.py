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

    def test_visible_high_bg2_hides_the_cab_but_not_the_arm(self):
        from linux_x3_tunnel import pixels, stage_cell, u16, visible_objects

        run = "hcParts1"
        ram = self.data(run, 26233, "WRAM")
        vram, oam, cgram = [self.data(run, 26234, domain) for domain in ("VRAM", "OAM", "CGRAM")]
        x1, y1, x2, y2 = (u16(ram, address) for address in range(0xB5, 0xBD, 2))
        screen = pixels(self.root/run/"26234.png")
        # Count only cases where the two possible colors differ. Resolve
        # the OBJ at each pixel in OAM order before testing its priority.
        counts = {2: 0, 3: 0}
        for (x, y), (priority, obj, slot) in visible_objects(vram, oam, cgram).items():
            high, index = stage_cell(vram, 2, x+x2, y+y2+1)
            if not high or not index or stage_cell(vram, 1, x+x1, y+y1+1)[0]:
                continue
            track = u16(cgram, 2*index) & 0x7FFF
            if obj == track:
                continue
            self.assertIn(slot, range(38, 61) if priority == 2 else range(18, 30))
            counts[priority] += 1
            offset = (256*y+x)*4
            color = sum((screen[offset+c] >> 3) << (5*c) for c in range(3))
            self.assertEqual(color, track if priority == 2 else obj, (x, y, slot))
        self.assertEqual(counts, {2: 505, 3: 524})

    def test_treads_follow_the_reused_record_and_keep_the_bg_palette_on_hits(self):
        from linux_x3_tunnel import stage_cell, u16

        # The cab bobs on a separate animation. The BG2 strip advances
        # only on a change to the tread record's integer X coordinate.
        for name, end in (("hcParts1", 26550), ("hcUp1", 26400)):
            flashes = moves = 0
            previous = None
            for frame in range(26126, end+1):
                ram = self.data(name, frame, "WRAM")
                x, y = u16(ram, 0xD9D), u16(ram, 0xDA0)
                self.assertEqual((u16(ram, 0xB9), u16(ram, 0xBB)),
                                 (u16(ram, 0xB5)+0xB80-x, u16(ram, 0xB7)+0x1B0-y))
                if previous is not None:
                    old_x, pose = previous
                    moves += int(x != old_x)
                    self.assertEqual(ram[0xDCE], (pose + (x < old_x) - (x > old_x)) % 3)
                previous = (x, ram[0xDCE])
                flashes += int(ram[0xD29] == 0x21)
                palette = self.data(name, min(frame+1, end), "CGRAM")[98:128]
                self.assertEqual(sha256(palette).hexdigest().upper(),
                                 "D69F94732DBF7E16483AE75A79DD995ABBE41BFE6B312E5CE0B8E756CAF87AFA")
            self.assertEqual((moves, flashes), (108, 89 if name == "hcParts1" else 0))

        for frame, expected in enumerate((
                "E04CFF187460FDBFCBD08D0E37CDADADFC991C83870426582EE2AF9354291106",
                "AA9054188A50D26660160B292753B574A1E1911EBD51ECA0E9CFFEA9DAF234E3",
                "E9F3E043E64E3056DCFF5D4B28BF2DF7004E281B8D136F63EA6DFC3C7C9F462B"), 26230):
            vram = self.data("hcParts1", frame, "VRAM")
            indices = bytearray()
            for row in range(3):
                for col in range(6):
                    for y in range(16):
                        for x in range(16):
                            high, index = stage_cell(vram, 2, 336+16*col+x, 144+16*row+y)
                            if index:
                                self.assertTrue(high)
                                self.assertEqual(index // 16, 3)
                            indices.append(index)
            self.assertEqual(sha256(indices).hexdigest().upper(), expected)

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
