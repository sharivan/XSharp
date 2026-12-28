"""Check both facings and retained bytes of the three X weapon origins.

The fixture contains the right-facing integer displacement by selector (X1/2)
or player image (X3). An X3 null is a rejected image, not a zero offset.
"""
import json
import os
from pathlib import Path
import re
import runpy
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from audit_common_armor_crops import integer_expression
import native_pose_programs as poses
import native_sprite_assemblies as sprites
from native_probe import C, Probe

TABLE = Path(__file__).resolve().parents[2] / "XSharp.Tests/Fixtures/Armor/weapon-origins.json"
SLOT = 0x10D8


def launch(image, game, selector, right, keep_y=False):
    player = 0xBA8 if game == "X1" else 0x9D8
    p = Probe(image, db=6, d=SLOT)
    p.put(player + 5, 0x1C20, 2)
    p.put(player + 8, 0x0352, 2)
    p.put(SLOT + 4, 0x6C539A, 3)
    p.put(SLOT + 7, 0x170F6B, 3)
    p.put(SLOT + 0x11, 0x42 if right else 2)
    p.put(SLOT + 0x3C, selector)
    p.put(0x9EF, selector)
    if keep_y:
        p.put(4, 0x80)
    start, stop = {"X1": (0x839518, 0x83954F), "X2": (0x01892B, 0x018962),
                   "X3": (0x018BA0, 0x018C23)}[game]
    p.run(start, stop={stop})
    return p


class WeaponOrigins(unittest.TestCase):
    def verify(self, game, size):
        if not os.environ.get("XSHARP_TEST_ROM_" + game):
            self.skipTest("Supply the " + game + " image")
        image = asm.load_game(game)
        table = json.loads(TABLE.read_text())[game]
        self.assertEqual(size, len(table))
        for index, entry in enumerate(table):
            for right in (False, True):
                for modifier in ((0, 0x80) if game == "X3" else (0,)):
                    selector = index | modifier if game == "X3" else index * 2
                    with self.subTest(game=game, selector=selector, right=right):
                        p = launch(image, game, selector, right)
                        if game == "X3":
                            self.assertEqual(entry is None, bool(p.p & C))
                        x, y = (0x6C53, 0x170F) if entry is None else (
                            0x1C20 + (entry[0] if right else -entry[0]), 0x352 + entry[1])
                        self.assertEqual((x, y), (p.word(SLOT + 5), p.word(SLOT + 8)))
                        self.assertEqual((0x9A, 0x6B), (p.byte(SLOT + 4), p.byte(SLOT + 7)))
                        if game == "X2":
                            # $01:9A7E re-reads the live pose while the chain is out.
                            p.put(0x1F44, selector)
                            p.put(SLOT + 8, 0x170F, 2)
                            p.run(0x019A7E, stop={0x019A9C})
                            self.assertEqual((x, y, 0x6B), (p.word(SLOT + 5), p.word(SLOT + 8), p.byte(SLOT + 7)))
                        if game == "X3" and entry:
                            p = launch(image, game, selector, right, keep_y=True)
                            self.assertEqual((x, 0x170F), (p.word(SLOT + 5), p.word(SLOT + 8)))

    def test_x1(self):
        self.verify("X1", 34)

    def test_x2(self):
        self.verify("X2", 73)

    def test_x3(self):
        self.verify("X3", 100)


def silhouette(game, image, request, assembly, mirror):
    """Use OBJ geometry and its DMA tiles, independent of the engine's pivot."""
    transfers, _ = poses.descriptors(image, request, poses.PROFILES[game].stride)
    tiles = bytearray(16384)
    for row in transfers:
        offset = (int(row["destinationWord"], 16) - 0x6000) * 2
        source = int(row["source"].replace(":", ""), 16)
        if row["role"] != "ROM" or offset < 0:
            raise ValueError("Unexpected pose transfer")
        tiles[offset:offset + row["size"]] = asm.read(image, source, row["size"])
    visible = set()
    for left, top, tile, flags, size in sprites.parts(game, image, assembly):
        for y in range(size):
            for x in range(size):
                index = tile + 16 * (y // 8) + x // 8
                start = index * 32 + 2 * (y & 7)
                mask = 128 >> (x & 7)
                if any(tiles[start + k] & mask for k in (0, 1, 16, 17)):
                    dx = left + (size - 1 - x if flags & 64 else x)
                    dy = top + (size - 1 - y if flags & 128 else y)
                    visible.add((dx if mirror else -1 - dx, dy))
    return visible


class PlayerPivots(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        read_png = runpy.run_path(str(asm.ROOT / "tools/Compare-NativeSpritePixels.py"))["read_png"]
        cls.width, _, cls.pixels = read_png(asm.ROOT / "XSharp/Assets/Sprites/X/X[small].png", max_rows=369)

    def test_common_cells(self):
        frames = json.loads(TABLE.with_name("weapon-frame-origins.json").read_text())
        # Width and height are taken from the registered rectangle, never
        # inferred from the original's outline. Small design differences in
        # the authored sheet are counted exactly and separately by game.
        rects = {(x, y): (w, h) for x, y, w, h in registered_rectangles()}
        for game, table, differences in (("X1", 0x85A597, {}),
                                         ("X2", 0x059609, {33: 4, 39: 1, 44: 2}),
                                         ("X3", 0x05CE45, {33: 1, 39: 1, 44: 1})):
            with self.subTest(game=game):
                if not os.environ.get("XSHARP_TEST_ROM_" + game):
                    self.skipTest("Supply the " + game + " image")
                image = asm.load_game(game)
                requests, _ = poses.directory(image, table)
                blue = sprites.pointer(image, 0x8D8000)
                for identifier, (x, y, ox, oy, flipped) in frames.items():
                    index = int(identifier)
                    # X1 dashes use a separate leg assembly. They are already
                    # exercised with their own indexed layers in the host tests.
                    if game == "X1" and 54 <= index <= 59:
                        continue
                    assembly = sprites.pointer(image, blue + index * 3)
                    expected = silhouette(game, image, requests[index], assembly, flipped)
                    width, height = rects[x, y]
                    actual = {(a - ox, b - oy) for b in range(height) for a in range(width)
                              if self.pixels[(y + b) * self.width + x + a][3]}
                    self.assertEqual(len(expected ^ actual), differences.get(index, 0), (game, index))


def registered_rectangles():
    source = (asm.ROOT / "XSharp/Engine/Entities/Player.cs").read_text(encoding="utf-8")
    source = source.split('sequence = spriteSheet.AddFrameSquence("DyingExplosion")')[0]
    for match in re.finditer(r"sequence.AddFrame\(([^)]+)\)", source):
        yield tuple(integer_expression(a) for a in match.group(1).split(",")[2:6])
