"""Check event $18 placements, palettes and actor pixels against the local X3 USA image."""
import hashlib
import json
import os
from pathlib import Path
import re
import runpy
import struct
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_placements as placements
from annotated_routines import ROOT, load_game, offset, read

SHEETS = ROOT / "XSharp.Enemies.X3/Assets/Enemies"
ROWS = (("HeadGunner", 0x86, 0x84CC, 0xE6E8), ("HeadGunnerCustomer", 0x1D2, 0x8781, 0xE708))


def tile_references(image, source, size):
    """Follow X3 LZ references back to literal ROM bytes without writing any graphics."""
    cursor = offset(source)
    refs = []
    while len(refs) < size:
        control = image[cursor]
        cursor += 1
        for bit in range(7, -1, -1):
            if len(refs) == size:
                break
            if control & (1 << bit):
                code = int.from_bytes(image[cursor:cursor + 2], "big")
                cursor += 2
                length, distance = code >> 10, code & 1023
                if not (0 < distance <= len(refs) and 0 < length <= size - len(refs)):
                    raise ValueError("Invalid X3 tile reference")
                for _ in range(length):
                    refs.append(refs[-distance])
            else:
                refs.append(cursor)
                cursor += 1
    return refs


def source_pose(image, refs, record, right):
    """Return part bounds and opaque (dy, dx) indices in sprite priority order."""
    count = read(image, record, 1)[0]
    parts = struct.iter_unpack("<BbbB", read(image, record + 1, count * 4))
    opaque = {}
    bounds = []
    for flags, x, y, tile in parts:
        size = 16 if flags & 32 else 8
        if right:
            x, flags = -x - size, flags ^ 64
        bounds.append((x, y, x + size, y + size))
        for v in range(size):
            for u in range(size):
                sx = size - 1 - u if flags & 64 else u
                sy = size - 1 - v if flags & 128 else v
                row = 32 * (tile + sx // 8 + 16 * (sy // 8)) + 2 * (sy % 8)
                mask = 128 >> (sx % 8)
                index = sum(1 << plane for plane, delta in enumerate((0, 1, 16, 17))
                            if image[refs[row + delta]] & mask)
                if index:
                    opaque.setdefault((y + v, x + u), index)  # First opaque OAM part wins.
    left, top, end_x, end_y = zip(*bounds)
    return (min(left), min(top), max(end_x), max(end_y)), opaque


def visible_digest(pixels, palette):
    # Match the DX9 probe's scanline order relative to the integer actor origin.
    digest = hashlib.sha256()
    for (dy, dx), index in sorted(pixels.items()):
        digest.update(bytes((dx + 128, dy + 128, *palette[index][:3])))
    return digest.hexdigest().upper()


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Local X3 USA image required")
class HeadGunnerSource(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X3")

    def word(self, address):
        return int.from_bytes(read(self.image, address, 2), "little")

    def pointer(self, address):
        return int.from_bytes(read(self.image, address, 3), "little")

    def palette(self, source):
        colors = []
        for i in range(16):
            word = self.word(0x0C0000 + source + 2 * i)
            rgb = tuple(((word >> shift) & 31) << 3 for shift in (0, 5, 10))
            colors.append((*rgb, 255 if i else 0))
        return colors

    def test_placements_and_initial_graphics_palettes(self):
        sections = placements.decode_directory(self.image, placements.DIRECTORIES["X3"])
        expected = {0: 3, 1: 8, 3: 12, 4: 4, 5: 9, 10: 9}
        directory = 0x088623
        sets = {}
        for stage, (_, _, rows) in enumerate(sections):
            guns = [row for row in rows if row.kind == 3 and row.selector == 0x18]
            self.assertEqual(len(guns), expected.get(stage, 0), stage)
            for gun in guns:
                self.assertIn(gun.parameter, {0x80} if stage == 10 else {0, 1, 2})
            if guns:
                placements.verify_events("X3", stage, rows, placements.read_events(placements.LEVELS, "X3", stage))

            start = self.word(directory + stage * 2)
            end = self.word(directory + stage * 2 + 2)
            for entry in range(start, end, 2):
                address = directory + self.word(directory + entry)
                for _ in range(64):
                    graphics = read(self.image, address, 1)[0]
                    if graphics == 0xFF:
                        break
                    if graphics == 0x28:
                        self.assertEqual(self.word(address + 3), 0x01D2 if stage == 10 else 0x0086)
                        sets.setdefault(stage, []).append((entry - start) // 2)
                    address += 6
                else:
                    self.fail(f"Unterminated graphics list at stage {stage}, entry {entry:04X}")
        self.assertEqual(sets, {0: [3], 1: [0, 11], 3: [0, 6, 9], 4: [9], 5: [0, 2, 10], 10: [0, 1]})

    def test_initial_status_reinforcement_and_both_color_rows(self):
        # New game clears the stage number and each weapon word, including $1FBE.
        self.assertEqual(read(self.image, 0x009995, 3), bytes.fromhex("9C AE 1F"))
        self.assertEqual(read(self.image, 0x0099D3, 3), bytes.fromhex("20 AE A3"))
        self.assertEqual(read(self.image, 0x00A3AE, 11), bytes.fromhex("C2 20 A2 14 9E BB 1F CA CA 10 F9"))
        self.assertEqual(read(self.image, 0x07C475, 11), bytes.fromhex("A5 0B 30 07 AD BE 1F 89 40 D0 25"))
        self.assertEqual(read(self.image, 0x07C498, 7), bytes.fromhex("A0 D2 01 22 4A 80 01"))
        for name, selector, record, source in ROWS:
            self.assertEqual(self.word(0x068180 + selector), record)
            self.assertEqual(read(self.image, 0x060000 + record, 5), bytes([16, source & 255, source >> 8, 128, 0]))
            path = SHEETS / (name + ".json")
            colors = json.loads(path.read_text(encoding="utf-8-sig"))["Palette"]
            self.assertEqual(list(map(tuple, colors)), self.palette(source), name)

    def test_source_geometry_and_dx9_readback_expectations(self):
        assembly, graphics = read(self.image, 0x06E301, 2)
        self.assertEqual((assembly, graphics), (0x2A, 0x28))
        # Actor +11 supplies Cx4 orientation. Flip each native part independently.
        self.assertEqual(read(self.image, 0x038F85, 7), bytes.fromhex("B5 11 29 C0 99 26 62"))
        entry = 0x0D8000 + 3 * assembly
        table = self.pointer(entry)
        self.assertEqual((table, self.pointer(entry + 3)), (0x0D91BB, 0x0D91BB + 29 * 3))
        descriptor = 0x06F730 + 5 * graphics
        source, size = self.pointer(descriptor + 2), self.word(descriptor + 5)
        self.assertEqual((source, size), (0x208BC2, 2560))
        refs = tile_references(self.image, source, size)
        poses = {(i, right): source_pose(self.image, refs, self.pointer(table + i * 3), right)
                 for i in range(29) for right in (False, True)}
        self.assertEqual(sum(len(pixels) for _, pixels in poses.values()), 37898)

        read_png = runpy.run_path(str(ROOT / "tools/Compare-NativeSpritePixels.py"))["read_png"]
        for name, _, _, row in ROWS:
            frames = json.loads((SHEETS / (name + ".json")).read_text(encoding="utf-8-sig"))["Frames"]
            self.assertEqual(len(frames), 29)
            width, height, atlas = read_png(SHEETS / (name + ".png"))
            indices = {color: i for i, color in enumerate(self.palette(row))}
            for i, frame in enumerate(frames):
                with self.subTest(sheet=name, pose=i):
                    x, y = frame["Left"], frame["Top"]
                    w, h = frame["Width"], frame["Height"]
                    ox, oy = frame["OriginX"], frame["OriginY"]
                    self.assertTrue(0 <= x <= width - w and 0 <= y <= height - h)
                    samples = {}
                    for v in range(h):
                        for u in range(w):
                            color = atlas[(y + v) * width + x + u]
                            if color[3]:
                                samples[v - oy, u - ox] = indices[color]
                    self.assertEqual(poses[i, False], ((-ox, -oy, w - ox, h - oy), samples))
                    flipped = {(dy, -dx - 1): index for (dy, dx), index in samples.items()}
                    self.assertEqual(poses[i, True], ((ox - w, -oy, ox, h - oy), flipped))

        # Recompute the six right-facing body / projectile signatures from the
        # ROM alone. Keep their literals in the actual LevelSmoke calls only.
        smoke = (ROOT / "tests/XSharp.LevelSmoke/HeadGunnerSmoke.cs").read_text(encoding="utf-8-sig")
        checks = re.findall(r'checkRenderedSprite\(\s*(gun|shot)\s*,\s*customer\s*'
                            r'\?\s*"([A-F0-9]{64})"\s*:\s*"([A-F0-9]{64})"\s*\)', smoke)
        masspro, customer = (self.palette(row) for _, _, _, row in ROWS)
        self.assertEqual(checks, [
            (actor, visible_digest(poses[red, True][1], customer), visible_digest(poses[green, True][1], masspro))
            for actor, red, green in (("gun", 1, 0), ("shot", 19, 19), ("shot", 20, 20))
        ])
