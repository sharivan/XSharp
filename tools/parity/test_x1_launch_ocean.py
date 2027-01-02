"""Launch Octopus. Compare both planes at the two-shell crossing and its neighbors."""
from collections import Counter
from io import BytesIO
import json
import os
import struct
import unittest
from zipfile import ZipFile

import annotated_routines as asm
from native_probe import Probe
import native_stage_palettes as palettes
import test_x1_pool_transfers as transfers


LEVEL = asm.ROOT / "XSharp.LevelSandbox/Assets/Levels/X1/01.xlevel"


def crossing(level):
    """Resolve map IDs through the package's scene and block references."""
    layout = json.loads(level.read("layouts/layouts.json"))[0]
    scenes = json.loads(level.read("scenes/scenes.json"))
    blocks = json.loads(level.read("blocks/blocks.json"))

    def map_id(x, y):
        scene = scenes[layout["scenes"][y // 256][x // 256]]
        block = blocks[scene["blocks"][y // 32 % 8][x // 32 % 8]]
        return block["maps"][y // 16 % 2][x // 16 % 2]
    return map_id


class TwoShellCrossing(unittest.TestCase):
    def test_foreground_uses_a_solid_color_before_and_after_the_tile_switch(self):
        with ZipFile(LEVEL) as level:
            cell = crossing(level)
            self.assertEqual([[cell(x, y), cell(x + 16, y)] for x, y in ((5968, 672), (6096, 704))],
                             [[647, 648], [647, 648]])
            self.assertEqual([cell(6144, y) for y in (544, 560, 576)], [649, 665, 669])
            self.assertEqual(cell(6040, 576), 330)
            resources = json.loads(level.read("resources/index.json"))
            for selector in (1, 2):
                record, = (r for r in resources if (r["objectTile"], r["backgroundTile"], r["palette"])
                           == (5, selector, 2))
                with ZipFile(BytesIO(level.read(record["path"]))) as snapshot:
                    maps = json.loads(snapshot.read("tilemaps/ForegroundTilemap.json"))["maps"]
                    tiles = json.loads(snapshot.read("tilesets/ForegroundTileset.json"))["tiles"]
                    colors = json.loads(snapshot.read("palettes/ForegroundPalette.json"))["colors"]
                    for row in maps[330]["cells"]:
                        for part in row:
                            tile = tiles[part["tile"]]
                            self.assertEqual({v for line in tile["data"] for v in line}, {4})
                            self.assertEqual(part["palette"], 7)
                    self.assertEqual(colors[7 * 16 + 4], "#FFB06028")


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the supported X1 USA image")
class LaunchNativePlanes(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_solid_tile_and_color_are_written_by_the_original_stage_loader(self):
        # $80:9E03 supplies X=0, DB=$86. $80:8B90 generates 16 uniform tiles.
        cpu = Probe(self.image, db=0x86)
        cpu.run(0x808B90, limit=8000)
        self.assertEqual(cpu.pc, 0x808BCA)
        ports = {a & 65535: v for a, v in cpu.writes}
        self.assertEqual((ports[0x2115], ports[0x2116], ports[0x2117]), (128, 0, 16))
        data = bytes(v for a, v in cpu.writes if a & 65535 in (0x2118, 0x2119))
        self.assertEqual(len(data), 512)
        tile = data[4 * 32:5 * 32]
        self.assertEqual([{tile[i + offset] for i in range(0, 16, 2)} for offset in (0, 1, 16, 17)],
                         [{0}, {0}, {255}, {0}])

        def word(address):
            return int.from_bytes(asm.read(self.image, address, 2), "little")
        base = 0x860000 | word(0x868133 + 0x60 + 2)
        length, row = struct.unpack("<BH", asm.read(self.image, base, 3))
        self.assertEqual((length, row), (128, 0xD720))
        dot = word(0x850000 + row + 2 * 116)
        self.assertEqual(dot, 0x5985)
        for selector in (0, 1, 2):
            changes = palettes.resolve(self.image, palettes.GAMES["X1"], 1, selector, 0)
            self.assertFalse(any(dest <= 0x03E8 < dest + 32 for _, dest in changes.transfers))
        # The main water color and the opaque tile average back to the main color.
        water = 0x5565
        average = sum(((((dot >> n) & 31) + ((water >> n) & 31)) >> 1) << n for n in (0, 5, 10))
        self.assertEqual(average, water)

    def test_half_x_camera_and_both_native_transfer_queues_across_the_crossing(self):
        p = Probe(self.image, db=0x86)
        p.put(0x1F7A, 1)
        p.run(0x80BAD7, limit=250000)
        p.put(0x1F81, 1)
        p.run(0x80E60D, limit=4200)
        self.assertEqual((p.byte(0x1E89), p.word(0x1E92), p.word(0x1E94)), (14, 0, 304))
        p.put(0x1E88, 1)
        # Each case is an independent settled camera, without the ship hold.
        # Count every intersected tile, including partial rows and columns.
        for x, y, count, empty, total in ((4400, 511, 0, 64, 928),
                                          (5912, 511, 415, 903, 957),
                                          (5912, 512, 386, 872, 924),
                                          (6096, 511, 96, 577, 928),
                                          (6412, 511, 0, 66, 957)):
            with self.subTest(camera=(x, y)):
                screen = transfers.Screen()
                for address, value in ((0x1E4D, x), (0x1E50, y), (0x1E8D, x // 2 - 1), (0x1E90, y + 303)):
                    p.put(address, value, 2)
                p.run(0x80DEF1, stop=transfers.STOP, limit=15000)
                screen.drain(p)
                bx, by = p.word(0xB8), p.word(0xBA)
                self.assertEqual((bx, by), (x // 2, y + 304))
                for routine in (0x80B584, 0x80B58D):
                    p.run(routine, hooks={0x808100: screen.wait}, limit=170000)
                    screen.drain(p)

                def visible(left, top, back):
                    return Counter(screen.read(u, v, back)[0] for u in range(left & ~7, left + 256, 8)
                                   for v in range(top & ~7, top + 224, 8))
                foreground = visible(x, y, False)
                background = visible(bx, by, True)
                self.assertEqual(foreground[0x1C04], count)
                self.assertEqual(sum(c for k, c in background.items() if k & 1023 == 0), empty)
                self.assertEqual(sum(background.values()), total)

    def test_first_column_jump_and_release(self):
        from test_x1_bank81_successors import P, player_probe, position, velocity

        # Snes9x, controlled checkpoint 1 approach. Start on the last
        # falling visit before the jump. Supply the water material and
        # gravity normally written by the surrounding collision pass.
        for duration, final_y in ((1, 536 * 256 + 171), (10, 485 * 256 + 141)):
            p = player_probe(self.image, 8, 2)
            p.put(0x1F7A, 1)
            p.put(P + 5, 4592, 2)
            p.put(P + 7, 538 * 256 + 107, 3)
            p.put(P + 0x22, 4592, 2)
            p.put(0x7F0000, 13)
            for age in range(duration + 2):
                p.put(P + 0x1E, 33)
                p.put(P + 0x37, 128 if age < duration else 0)
                p.put(P + 0x3B, 128 if age == 0 else 0)
                p.put(P + 0x3C, 1 if age == 0 else 0)
                p.d = P
                entry = 0x818481 if p.byte(P + 2) == 6 else 0x81851D
                p.run(entry, stop=(0x818526,), limit=4000)
                if p.pc == 0x818526:
                    # Omit only the cartridge-bus counter update.
                    self.assertEqual(age, duration)
                    p.run(0x818542, limit=4000)
                up = 1363 - 33 * age if age < duration else -64 if age == duration else -33
                self.assertEqual(velocity(p)[1], up & 65535)
                self.assertEqual(p.word(P + 2), 6 if age == 0 else 0x206 if age < duration else 0x208)
                p.d = 0x1928
                p.run(0x81F567)
                self.assertEqual(velocity(p)[1], max(0, up))
                if age >= duration:
                    self.assertEqual(position(p)[1], final_y - (age - duration) * 223)
