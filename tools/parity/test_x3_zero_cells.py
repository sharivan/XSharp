"""B445/B448. Active Zero and blade DMA, palette dispatch and opaque pixels."""
from hashlib import sha256
from pathlib import Path
import json
import os
from struct import unpack
import sys
import unittest

import annotated_routines as asm
from native_probe import Probe
from native_obj_order import Submission, project
from native_object_pixels import opaque_points
from test_x3_saber_motion import PLAYER, BLADE, action_rows, player


RECEIPT = Path(__file__).resolve().parents[2] / "docs/parity/cloud-reviews/b445-zero-cells.json"
PAGES = [(0x4A, 112, 0xD6A8), (0x4B, 14, 0xDB47), (0x50, 14, 0xE6E0)]


def transfers(image, slot, table, pose):
    p = Probe(image, db=6, d=slot)
    p.put(slot + 16, 0xFF)
    p.put(slot + 49, table, 2)
    p.put(slot + 23, pose | 128)
    p.run(0x04BCA2)
    if p.byte(slot + 23) != pose or p.byte(0xA4) % 8:
        raise AssertionError(("Dynamic DMA", slot, pose))
    for a in range(0x500, 0x500 + p.byte(0xA4), 8):
        header = bytes(p.byte(j) for j in range(a, a + 8))
        mode, address, length, offset, bank = unpack("<BHHHB", header)
        if mode != 128 or length % 32 or address % 16:
            raise AssertionError(("Object transfer", slot, pose))
        yield 2 * address, asm.read(image, offset + (bank << 16), length)


def pixels(image, slot, group, pose, right, page):
    attr = (0x26 if slot == BLADE else 0x22) | (64 if right else 0)
    row = Submission(slot, 0, 128, 112, attr, group, pose, 0)
    objects = project("X3", image, [row], (0, 0), 0)
    dots = opaque_points(objects, *page)
    plane = bytearray(128 * 128)
    for (x, y), hits in dots.items():
        top, color = hits[0]
        if top.entry.attr & 0x3E != attr & 0x3E or not (64 <= x < 192 and 48 <= y < 176):
            raise AssertionError(("Pivot or palette", group, pose, x, y, hex(top.entry.attr)))
        plane[(y - 48) * 128 + x - 64] = color & 15
    return len(dots), sum(len(hits) > 1 for hits in dots.values()), sha256(plane).hexdigest().upper()


def palette(image, weapon):
    p = Probe(image, d=PLAYER, db=6)
    p.put(PLAYER + 0xB6, 2)
    p.run(0x048E49 if weapon else 0x04B6C3)
    dest = 0x460 if weapon else 0x420
    raw = bytes(p.byte(dest + i) for i in range(32))
    if raw != asm.read(image, 0x0CB5A0 if weapon else 0x0CB580, 32):
        raise AssertionError(("Palette selection", weapon))
    return raw


def signature(data):
    return sha256(data).hexdigest().upper()


def collect(image):
    body, blade = (bytearray(palette(image, weapon)) for weapon in (False, True))
    frames = []
    opaque = overlapping = 0
    for group, count, table in PAGES:
        slot = BLADE if group == 0x50 else PLAYER
        bank = blade if slot == BLADE else body
        base = int.from_bytes(asm.read(image, 0x0D8000 + group * 3, 3), "little")
        inherited = None
        for pose in range(count):
            # An empty row retains the previous DMA page. The package can
            # start from any pose and needs an independent copy in each cell.
            uploads = list(transfers(image, slot, table, pose))
            if uploads:
                inherited = uploads
            if not inherited:
                raise AssertionError(("Missing upload", group, pose))
            vram, valid = bytearray(65536), bytearray(65536)
            for start, raw in inherited:
                vram[start:start + len(raw)] = raw
                valid[start:start + len(raw)] = bytes([1]) * len(raw)
                bank.extend((len(raw) // 32, (start - 0xC000) // 32))
                bank.extend(raw)
            bank.append(0)
            addr = int.from_bytes(asm.read(image, base + 3 * pose, 3), "little")
            bank.extend(asm.read(image, addr, 1 + 4 * asm.read(image, addr, 1)[0]))
            views = []
            for right in (False, True):
                size, overlap, digest = pixels(image, slot, group, pose, right, (vram, valid))
                opaque += size
                overlapping += overlap
                views.append(digest)
            frames.append(views)
    body.extend(asm.read(image, 0x3FCC74, 0x3FD0E8 - 0x3FCC74))
    return dict(body=signature(body), blade=signature(blade), opaque=opaque,
                overlapping=overlapping, frames=frames)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Requires the supplied X3 USA revision")
class ZeroCells(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_body_group_switch(self):
        for entry, (group, _, table) in zip((0x04A63C, 0x04A68A), PAGES):
            p = Probe(self.image, d=PLAYER, db=6)
            p.put(PLAYER + 0xB6, 2)
            p.run(entry)
            self.assertEqual((p.byte(PLAYER + 22), p.word(PLAYER + 49)), (group, table))

    def test_blade_keeps_the_player_pivot_and_palette_in_both_directions(self):
        for right in (False, True):
            for air in (False, True):
                p = Probe(self.image, d=BLADE, db=6)
                for offset, data in ((0, 1), (10, 2), (11, 2), (0x3C, 7 if air else 0)):
                    p.put(BLADE + offset, data)
                for offset, data in ((0, 1), (1, 2), (2, 0x5E if air else 0x5C),
                                     (17, 0x62 if right else 0x22), (0xB6, 2), (0x35, 1)):
                    p.put(PLAYER + offset, data)
                p.put(0x1F44, 7 if air else 0)
                for i in range(25):
                    p.d = BLADE
                    for address in (0xA4, 0x1F38, 0xE8, 0xE9, 0xEA, 0xEB, 0xEC, 0xED):
                        p.put(address, 0)
                    p.put(PLAYER + 5, 128 - i, 2)
                    p.put(PLAYER + 8, 112 + i, 2)
                    p.run(0x018CC2, limit=12000)
                    self.assertEqual(p.byte(BLADE + 1), 2 if i < 24 else 10)
                    if i == 24:
                        break
                    self.assertEqual((p.word(BLADE + 5), p.word(BLADE + 8)), (128 - i, 112 + i))
                    self.assertEqual((p.byte(BLADE + 22), p.word(BLADE + 49)), (0x50, 0xE6E0))
                    self.assertEqual((p.byte(BLADE + 17), p.byte(BLADE + 18)), (0x66 if right else 0x26, 0))
                    index = sum(i >= start for start in (2, 5, 8, 11, 18, 21))
                    self.assertEqual(p.byte(BLADE + 23) & 127, (7 if air else 0) + index)

    def test_release_and_recovery_when_the_floor_arrives_before_the_last_image(self):
        # Enter with the actual reserve used for Zero and vary support
        # while the action is in progress. Visits start with the attack.
        for air, floor, last in ((False, None, 44), (True, None, 45), (True, 43, 47)):
            rows = action_rows(player(self.image, air, zero=True), air, None, floor)
            self.assertEqual(len(rows), last)
            self.assertEqual([r["visit"] for r in rows if r["emit"]], [7 + air])
            for row in rows:
                visit = row["visit"]
                age = visit - air
                image = sum(age >= first for first in (3, 6, 9, 12, 15, 21))
                if age >= 37:
                    image = 4 if age < 40 else (1 if visit < last - 1 else 0)
                if air and (floor is None or visit <= floor):
                    image += 7
                self.assertEqual((row["assembly"], row["image"], row["complete"]),
                                 (0x4B, image, visit == last))

    def test_all_dynamic_pages_and_both_directions(self):
        self.assertEqual(json.loads(RECEIPT.read_text()), collect(self.image))


if __name__ == "__main__":
    if sys.argv[1:] == ["--write"]:
        RECEIPT.write_text(json.dumps(collect(asm.load_game("X3")), indent=2) + "\n")
    else:
        unittest.main()
