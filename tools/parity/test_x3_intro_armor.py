"""B440/B441. Compare native X3 player transfers, assembly offsets and both facings."""
import json
import os
from pathlib import Path
import sys
import unittest

import annotated_routines as asm
from test_x3_zero_cells import PLAYER, pixels, signature, transfers


RECEIPT = Path(__file__).resolve().parents[2] / "docs/parity/cloud-reviews/b440-b441-x3-intro-armor.json"
# The flight uses $00. The fixed record also switches to the secondary
# action set, where poses have independent indices and different equipment.
TABLES = [
    (0x06B268, (0x18, 0x5D, 0x5F, 0x5E), (0, 1, 2, 25, 27, 35, 36, 39, 40, 41, 46, 51, 52)),
    (0x06B26C, (0x34, 0x35, 0x37, 0x36), (0, 1, 3, 4, 5)),
]


def collect(image):
    bank = bytearray(asm.read(image, 0x0CA400, 32))
    frames = []
    opaque = overlapping = 0
    for selector, groups, poses in TABLES:
        table = int.from_bytes(asm.read(image, selector, 2), "little")
        inherited = None
        for pose in poses:
            uploads = list(transfers(image, PLAYER, table, pose))
            if uploads:
                inherited = uploads
            elif pose != 2 or not inherited:
                raise AssertionError(("Missing page", selector, pose))
            vram, valid, packet = bytearray(65536), bytearray(65536), bytearray()
            for start, raw in inherited:
                vram[start:start + len(raw)] = raw
                valid[start:start + len(raw)] = bytes([1]) * len(raw)
                packet.extend((len(raw) // 32, (start - 0xC000) // 32))
                packet.extend(raw)
            packet.append(0)
            for group in groups:
                bank.extend(packet)
                base = int.from_bytes(asm.read(image, 0x0D8000 + group * 3, 3), "little")
                addr = int.from_bytes(asm.read(image, base + 3 * pose, 3), "little")
                bank.extend(asm.read(image, addr, 1 + 4 * asm.read(image, addr, 1)[0]))
                views = []
                for right in (False, True):
                    size, overlap, digest = pixels(image, PLAYER, group, pose, right, (vram, valid))
                    opaque += size
                    overlapping += overlap
                    views.append(digest)
                frames.append(views)
    return dict(bank=signature(bank), opaque=opaque, overlapping=overlapping, frames=frames)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Requires the supplied X3 USA revision")
class IntroArmor(unittest.TestCase):
    def test_the_secondary_bank_reuses_both_lift_poses(self):
        image = asm.load_game("X3")
        for first, second in ((51, 42), (52, 43)):
            self.assertEqual(list(transfers(image, PLAYER, 0xCE45, first)),
                             list(transfers(image, PLAYER, 0xD334, second)))
            def pointer(address):
                return int.from_bytes(asm.read(image, address, 3), "little")
            self.assertEqual(pointer(pointer(0x0D8000) + 3 * first),
                             pointer(pointer(0x0D8000 + 3 * 0x33) + 3 * second))

        # The unused secondary helmet for pose 43 names tiles $24..$27
        # beyond this transfer. Use the primary equipment for these aliases.
        base = pointer(pointer(0x0D8000 + 3 * 0x34) + 3 * 43)
        self.assertEqual(asm.read(image, base + 4, 13)[::4], bytes.fromhex("27 26 25 24"))

    def test_native_assembly_and_both_directions(self):
        self.assertEqual(json.loads(RECEIPT.read_text()), collect(asm.load_game("X3")))


if __name__ == "__main__":
    if sys.argv[1:] == ["--write"]:
        RECEIPT.write_text(json.dumps(collect(asm.load_game("X3")), indent=2) + "\n")
    else:
        unittest.main()
