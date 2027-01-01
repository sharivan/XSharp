"""B237. Execute the device's page $0B and assemble the actual $42 objects.
Only counts and digests leave this control. The command and queue setup
are independently covered in test_x2_scene_services.
"""
from hashlib import sha256
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_cx4_segments import SegmentProbe


def assembly(image, pose):
    addr = int.from_bytes(read(image, 0x0D97BE + 3 * pose, 3), "little")
    count = read(image, addr, 1)[0]
    parts = read(image, addr + 1, count * 4)
    for k in range(len(parts) - 4, -1, -4):
        flags, x, y, tile = parts[k:k + 4]
        if flags not in (0, 32):
            raise ValueError("Unexpected orientation or tile page")
        yield (x + 7) & 255, (y + 35) & 255, tile, 16 if flags else 8


def frame(image, pose, sample):
    device = SegmentProbe(image, [])  # Page $0B does not read the data ROM.
    device.gpr[:6] = [20, 28, 256 + 30 * sample, 40, 56, 256 + 42 * sample]
    device.data[0x600:0xA60] = read(image, 0x28CC80 + 0x460 * pose, 0x460)
    device.run(0x0B00)
    pixels = bytearray(40 * 56)
    for left, top, tile, side in assembly(image, pose):
        for y in range(side):
            for x in range(side):
                row, col = divmod(tile + 16 * (y // 8) + x // 8, 16)
                if not (row < 7 and col < 5 and left + x < 40 and top + y < 56):
                    raise ValueError("Part outside the seven DMA rows")
                offset = (5 * row + col) * 32 + 2 * (y & 7)
                ink = sum((device.data[offset + i] >> (7 - x % 8) & 1) << bit
                          for bit, i in enumerate((0, 1, 16, 17)))
                pixels[(top + y) * 40 + left + x] = ink
    return pixels


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
class Teleport(unittest.TestCase):
    def test_both_transforms_and_the_assembly_mask(self):
        image = load_game("X2")
        digest = sha256()
        for pose in (0, 1):
            for sample in range(61):
                pixels = frame(image, pose, sample)
                if sample in (0, 59):
                    count = ((1054, 20), (796, 14))[pose][sample == 59]
                    self.assertEqual(len(pixels) - pixels.count(0), count)
                digest.update(pixels)
        self.assertEqual(digest.hexdigest(), "a01620a92aea6b466846a8b6e59d16d806d93786fcd3ff6f060eaa65a4ed7fef")
