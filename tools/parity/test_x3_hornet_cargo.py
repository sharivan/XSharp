"""Private, unmodified X3 BSNES capture checks for the aircraft in Blast Hornet."""

from collections import Counter
import os
from pathlib import Path
import struct
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))


class X3HornetCargo(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        if not os.getenv("XSHARP_TEST_HORNET_CARGO") or not os.getenv("XSHARP_TEST_HORNET_SHOTS"):
            raise unittest.SkipTest("Requires both private Blast Hornet cargo captures")
        cls.scene = Path(os.environ["XSHARP_TEST_HORNET_CARGO"])
        cls.shots = Path(os.environ["XSHARP_TEST_HORNET_SHOTS"])
        cls.objects = Path(__file__).resolve().parents[2] / "XSharp.Enemies.X3/obj/Release/net9.0"

    def read(self, i, domain):
        return (self.scene / f"{i}-{domain}.bin").read_bytes()

    def art(self, key):
        from linux_x3_tunnel import u16, tile_pixel
        data = (self.objects / f"CarryArm{key}.bin").read_bytes()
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
        return art

    def test_parts(self):
        from linux_x3_tunnel import u16, object_colors
        deck, rotor = self.art("Deck"), self.art("Carrier")
        # Lower OAM entries win. $1318 is submitted before $F18 and
        # $F58, $1858 before $E98. BG1 splits the two priority groups.
        groups = [(2, 6, 6, [(0x1858, deck, 0), (0xE98, deck, 0)]),
                  (3, 6, 4, [(0x1318, deck, 0)]),
                  (3, 5, 4, [(0xF18, rotor, 0), (0xF58, rotor, 0), (0x1838, rotor, 0)])]
        counts = Counter()
        failures = []
        for i in range(27135, 27668):
            oam = self.read(i, "OAM")
            cgram = self.read(i, "CGRAM")
            state = self.read(i-1, "WRAM")
            vram = self.read(i-i%12, "VRAM")
            for priority, palette, queue, parts in groups:
                expected = {}
                for slot, frames, offset in parts:
                    if not state[slot] or state[slot+14] != 0x81:
                        continue
                    self.assertEqual(8 if slot == 0xE98 else queue, state[slot+18])
                    x = u16(state, slot+5) - u16(state, 0x1E5D)
                    y = u16(state, slot+8) - u16(state, 0x1E60)
                    pose = (state[slot+23] & 127) - offset
                    for (dx, dy), color in frames[pose].items():
                        if 0 <= x+dx < 256 and 0 <= y+dy < 224:
                            expected.setdefault((x+dx, y+dy), color)
                attr = (priority << 4) | (palette << 1) | 1
                slots = [n for n in range(128) if oam[4*n+1] != 240 and oam[4*n+3] & 63 == attr]
                actual = object_colors(vram, oam, cgram, slots, priority, palette)
                if actual != expected:
                    failures.append((i, attr, len(expected), len(actual), len(actual.items() ^ expected.items())))
                counts[attr] += len(actual)
        self.assertFalse(failures[:8])
        self.assertEqual({45: 1734564, 61: 534872, 59: 171652}, counts)

    def test_hull(self):
        from linux_x3_tunnel import u16, tile_pixel, visible_objects, pixels
        data = (self.objects / "CarryArmHull.bin").read_bytes()
        tiles = u16(data, 96)
        opaque = {}
        for cell in range(384):
            word = u16(data, 98 + tiles*32 + 2*cell)
            base = (0, 3, 7).index(word >> 10 & 7) * 32
            for py in range(8):
                for px in range(8):
                    x = 7-px if word & 0x4000 else px
                    y = 7-py if word & 0x8000 else py
                    index = tile_pixel(data, 98, word & 1023, x, y, 4)
                    if index:
                        opaque[cell%32*8+px, cell//32*8+py] = bool(word & 8192), u16(data, base+2*index) & 32767
        counts = Counter()
        for i in [27060, 27096, 27132, 27156, 27240, 27300, 27468, 27504, 27540, 27600]:
            obj = visible_objects(*(self.read(i, k) for k in ("VRAM", "OAM", "CGRAM")))
            scroll = self.read(i-1, "WRAM")[0x973]
            rgba = pixels(self.scene/f"{i}.png")
            bad = []
            for (x, sy), (high, color) in opaque.items():
                y = sy - scroll - 1
                if y < 0:
                    continue
                if (x, y) in obj:
                    priority, value, slot = obj[x, y]
                    if priority >= (3 if high else 2):
                        color = value
                        counts["sprite"] += 1
                    else:
                        counts["hidden"] += 1
                offset = (y*256+x)*4
                actual = sum((rgba[offset+c] >> 3) << (5*c) for c in range(3))
                if color != actual:
                    bad.append((x,y,color,actual))
                counts[high] += 1
            if bad:
                self.fail(f'Hull at {i} with scroll {scroll}, {len(bad)} discrepancies, first {bad[0]}')
        self.assertEqual({True: 162593, False: 468, 'sprite': 4914, 'hidden': 2852}, counts)

    def test_shots_do_not_destroy_carrier(self):
        health = []
        for i in range(27531, 27592):
            state = (self.shots/f"{i}-WRAM.bin").read_bytes()
            self.assertEqual(18, state[0xF18+39])
            self.assertEqual(18, state[0xF58+39])
            hp = state[0x1318+39] & 127
            if not health or hp != health[-1]:
                health.append(hp)
            self.assertEqual(0x30 if i == 27591 else 0, state[0xF18+53] & 0x30)
            self.assertEqual(i < 27574, bool(state[0x1F54] & 1))
        self.assertEqual([18, 15, 12, 9, 6, 3, 0], health)
