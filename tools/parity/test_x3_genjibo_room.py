"""Check the two Blast Hornet room captures without changing emulated state."""

from collections import Counter
import os
from pathlib import Path
import struct
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))


class X3GenjiboRoom(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        if not os.getenv("XSHARP_TEST_GENJIBO_ENTRY") or not os.getenv("XSHARP_TEST_GENJIBO_CLEAR"):
            raise unittest.SkipTest("Requires both private Blast Hornet room captures")
        cls.entry = Path(os.environ["XSHARP_TEST_GENJIBO_ENTRY"])
        cls.clear = Path(os.environ["XSHARP_TEST_GENJIBO_CLEAR"])
        cls.objects = Path(__file__).resolve().parents[2] / "XSharp.Enemies.X3/obj/Release/net9.0"

    def read(self, i, domain):
        folder = self.entry if i <= 22200 else self.clear
        return (folder / f"{i}-{domain}.bin").read_bytes()

    def test_carrier_and_beam(self):
        from linux_x3_tunnel import u16, object_colors, tile_pixel
        data = (self.objects / "Genjibo.bin").read_bytes()
        start = 4 + u16(data, 2)
        pos = start + 32
        art = []
        for _ in range(u16(data, 0)):
            frame = {}
            for j in range(data[pos]):
                flags, x, y, tile = struct.unpack_from("<BbbB", data, pos + 1 + 4*j)
                side = 16 if flags & 32 else 8
                for py in range(side):
                    for px in range(side):
                        u = side-1-px if flags & 64 else px
                        v = side-1-py if flags & 128 else py
                        index = tile_pixel(data, 4, tile+u//8+16*(v//8), u%8, v%8, 4)
                        if index:
                            frame.setdefault((x+px, y+py), u16(data, start+2*index) & 32767)
            pos += 1 + 4*data[pos]
            art.append(frame)

        self.assertEqual(pos, len(data))
        poses = set()
        total = 0
        for i in range(21594, 22016):
            state = self.read(i-1, "WRAM")
            k = 0xD18
            if state[k+14] != 0x81:
                continue
            self.assertEqual((0x2C, 4), (state[k+10], state[k+18]))
            x = u16(state, k+5) - u16(state, 0x1E5D)
            y = u16(state, k+8) - u16(state, 0x1E60)
            pose = state[k+23] & 127
            expected = {(x+dx, y+dy): color for (dx, dy), color in art[pose].items() if 0 <= y+dy < 224}
            oam = self.read(i, "OAM")
            slots = [n for n in range(128) if oam[4*n+1] != 240 and oam[4*n+3] & 62 == 44]
            vram = self.read(i-i%60, "VRAM")
            actual = object_colors(vram, oam, self.read(i, "CGRAM"), slots, 2, 6)
            self.assertEqual(expected, actual, f"Projector OBJ at {i}")
            if expected:
                poses.add(pose)
            total += len(actual)
        self.assertEqual(set(range(11)), poses)
        self.assertEqual(130626, total)

    @staticmethod
    def project(firmware, geometry, command):
        from native_cx4_geometry import project, path
        angles = int.from_bytes(command[:3], "little")
        scale = command[3]
        vertices = []
        for j in range(48*5, len(geometry), 6):
            vector = [v << 8 for v in struct.unpack_from(">3h", geometry, j)]
            x, y, _ = project(firmware, angles, scale << 8, 16 << 8, vector)
            vertices.append((x, y))
        planes = bytearray(2304)
        end = None
        for j in range(0, 48*5, 5):
            first, last, index = struct.unpack_from(">HHB", geometry, j)
            start = end if first == 65535 else vertices[first//6]
            end = vertices[last//6]
            mask = (128 if index & 1 else 0) | (32768 if index & 2 else 0)
            for address, value in path(firmware, start, end, mask):
                planes[address-768] |= value & 255
                planes[address-767] |= value >> 8
        points = [(x, y) for y in range(96) for x in range(96)
                  if (planes[y//8*192+x//8*16+(y%8)*2] >> (7-x%8)) & 1]
        return planes, points

    def test_bg3_submission_and_room_bit(self):
        from PIL import Image
        from linux_x3_tunnel import object_colors, u16
        from native_cx4_segments import data_rom
        firmware = data_rom(os.environ["XSHARP_TEST_CX4"])
        geometry = (self.objects / "ShurikeinGeometry.bin").read_bytes()
        cache = {}
        total = shown = transfers = 0
        overlap = Counter()
        for i in range(21896, 23645):
            folder = self.entry if i <= 22200 else self.clear
            state = self.read(i-1, "WRAM")
            self.assertEqual(1, state[0x1F5F] & 1)
            self.assertEqual(0x4F, state[0xD62])
            key = state[0x1E29:0x1E2D]
            if key not in cache:
                cache[key] = self.project(firmware, geometry, key)
            planes, points = cache[key]
            if i % 60 == 0:
                vram = self.read(i, "VRAM")
                self.assertEqual(planes, vram[:2304], f"BG3 transfer at {i}")
                transfers += 1

            # BG3 scroll positions the CX4 surface one scanline above the
            # actor origin. The PPU consumes the previous command and color.
            left = u16(state, 0xD5D) - u16(state, 0x1E5D) - 48
            top = u16(state, 0xD60) - u16(state, 0x1E60) - 49
            active = bool(state[0xC1] & 4)
            expected = {(left+x, top+y) for x, y in points} if active else set()
            with Image.open(folder / f"{i}.png") as image:
                self.assertEqual((256, 224), image.size)
                rgb = image.convert("RGB")
                colors = dict((color, count) for count, color in rgb.getcolors(65536))
                normal, hit = (66, 66, 255), (247, 82, 82)
                self.assertEqual(len(expected), colors.get(normal, 0) + colors.get(hit, 0), f"BG3 count at {i}")
                color = hit if u16(state, 0x302) == 0x295E else normal
                pixels = rgb.load()
                self.assertTrue(all(pixels[point] == color for point in expected), f"BG3 color/position at {i}")
            total += len(expected)
            shown += active
            if i % 60 == 0 and active:
                oam = self.read(i, "OAM")
                cgram = self.read(i, "CGRAM")
                for n in range(128):
                    if oam[4*n+1] == 240 or oam[4*n+3] & 48 != 32:
                        continue
                    palette = (oam[4*n+3] >> 1) & 7
                    colors = object_colors(vram, oam, cgram, [n], 2, palette)
                    overlap[palette] += len(expected.intersection(colors))
        self.assertEqual((574070, 1628, 30), (total, shown, transfers))
        self.assertEqual(Counter({1: 3, 2: 67, 6: 32}), overlap)
        self.assertEqual(0, self.read(23644, "WRAM")[0x1F5F] & 1)
