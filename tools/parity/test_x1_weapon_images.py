"""X1 directional missile flags and Fire Wave OBJ indices from the USA 1.0 writer."""
import hashlib
import os
import struct
import unittest
from pathlib import Path
import sys

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_x1_oam_order as oam
from test_x1_bank83_weapons import WEAPON, visit, weapon
from test_x1_fire_wave import wave


def resident_fire_data(image):
    """Apply the ordinary weapon selection uploads and the weapon OBJ palette."""
    def word(a):
        return int.from_bytes(asm.read(image, a, 2), "little")

    addr = 0x860000 | word(0x8698C5 + 0x3E + 8)
    vram = bytearray(4096)
    while not word(addr) & 1:
        size = word(addr)
        dst = 2 * (word(addr + 2) - 0x6000)
        src = int.from_bytes(asm.read(image, addr + 4, 3), "little")
        vram[dst:dst + size] = asm.read(image, src, size)
        addr += 7
    base = 0x850000 | word((0x860000 | word(0x868133 + 8 + 0x40)) + 1)
    colors = []
    for i in range(16):
        bgr = word(base + 2 * i)
        colors.append(0xFF000000 | ((bgr & 31) << 19) | ((bgr >> 5 & 31) << 11) | ((bgr >> 10 & 31) << 3))
    return vram, colors


def composite(parts, vram, colors, x0, y0):
    # Match the managed frame signature format. Geometries, tile numbers and
    # flip bits come from the hardware OAM assembled by the original CPU.
    left = min(a.x for a in parts)
    top = min(a.y for a in parts)
    width = max(a.x for a in parts) + 8 - left
    height = max(a.y for a in parts) + 8 - top
    pixels = [0] * (width * height)
    for part in reversed(parts):
        for y in range(8):
            row = 32 * part.name + 2 * (7 - y if part.attr & 128 else y)
            for x in range(8):
                bit = x if part.attr & 64 else 7 - x
                color = sum(((vram[row + k] >> bit) & 1) << j for j, k in enumerate((0, 1, 16, 17)))
                if color:
                    pixels[(part.y - top + y) * width + part.x - left + x] = colors[color]
    return struct.pack("<4i", x0 - left, y0 - top, width, height) + struct.pack(f"<{len(pixels)}I", *pixels)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 to X1 USA 1.0")
class WeaponImages(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_torpedo_uses_the_image_flip_only_even_on_rightward_launch(self):
        for charged in (False, True):
            for right in (False, True):
                p = weapon(self.image, 16 if charged else 7, right)
                visit(p, sweep=True)
                parts = oam.pack(p).accepted
                self.assertEqual(len(parts), 5 if charged else 1)
                center = 12 if right else 4
                self.assertEqual([p.byte(a.owner + 23) & 127 for a in parts],
                                 [center + delta for delta in ((0, -1, 1, 0, 0) if charged else (0,))])
                for a in parts:
                    self.assertEqual(p.byte(a.owner + 17), 6)
                    self.assertEqual(a.attr, (0xC6 if charged else 0x46) if right else 6)
                    self.assertEqual(a.name, 0x20 + p.byte(a.owner + 24))

    def test_fire_wave_includes_the_ordinary_and_charged_slot_offsets(self):
        tiles, colors = resident_fire_data(self.image)
        digest = hashlib.sha256()
        for charged, count, offset in ((False, 6, 2), (True, 20, 8)):
            p = wave(self.image, charged, right=False)
            visit(p, sweep=True)
            self.assertEqual(p.byte(WEAPON + 24), offset)
            # Review even the alternate water/impact poses. Keep the real
            # weapon's initialized slot and vary only the assembly image.
            for i in range(count):
                p.put(WEAPON + 23, i)
                oam.submit(p, [WEAPON])
                parts = oam.pack(p).parts(WEAPON)
                self.assertTrue(parts)
                self.assertTrue(all(a.size == 8 and a.palette == 3 for a in parts))
                digest.update(composite(parts, tiles, colors, p.word(WEAPON + 5), p.word(WEAPON + 8)))
        self.assertEqual(digest.hexdigest().upper(),
                         "3D21581EC3938F8D541E931342A32D11D4D69F5EBD87D1355385F7A66E3FDF85")
