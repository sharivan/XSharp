"""B289. X1 USA stage 01, before the ship takes ownership of BG2.
Compare tile pixels and attributes, not deduplicated package ordinals.
"""
from io import BytesIO
import json
import os
from pathlib import Path
import sys
import unittest
from zipfile import ZipFile

sys.path.insert(0, str(Path(__file__).resolve().parent))
from test_x1_launch_ocean import LEVEL, Probe, asm, transfers


def ocean_tiles(image):
    def word(a, n=2):
        return int.from_bytes(asm.read(image, a, n), "little")

    # $80:8B90 builds the flat colors. Then the stage and selector zero
    # populate $0200 and $6000 in the 4bpp plane.
    data = bytearray(32768)
    for i in range(16):
        for k, offset in enumerate((0, 1, 16, 17)):
            for y in range(8):
                data[32 * i + offset + 2*y] = 255 if (i >> k) & 1 else 0
    config = 0x860000 + word(0x86F575)
    desc = 0x86F6F7 + 5 * word(config, 1)
    if word(desc) != 0x5E00 or word(config + 1) != word(desc) or word(config + 3) != 0x9100:
        raise ValueError("Unexpected stage graphics descriptor")
    stream = iter(memoryview(image)[asm.offset(word(desc + 2, 3)):])
    for start in range(0x200, 0x6000, 8):
        control, fill = next(stream), next(stream)
        for bit in range(8):
            data[start + bit] = next(stream) if control & (128 >> bit) else fill
    table = 0x86A1D5
    record = table + word(table + word(table + 2))
    while word(record):
        dest = (2 * word(record + 2) - 0x2000) & 65535
        data[dest:dest + word(record)] = asm.read(image, word(record + 4, 3), word(record))
        record += 9
    return [bytes(sum(((data[i + 2*y + off] >> (7-x)) & 1) << k for k, off in enumerate((0, 1, 16, 17)))
                  for y in range(8) for x in range(8)) for i in range(0, len(data), 32)]


def cells(level, resources, plane, background):
    layout = json.loads(level.read("layouts/layouts.json"))[int(background)]
    scenes = json.loads(level.read("scenes/scenes.json"))
    blocks = json.loads(level.read("blocks/blocks.json"))
    maps = json.loads(resources.read(f"tilemaps/{plane}Tilemap.json"))["maps"]
    tiles = [bytes(sum(t["data"], [])) for t in json.loads(resources.read(f"tilesets/{plane}Tileset.json"))["tiles"]]

    def lookup(x, y):
        if y >= 256 * layout["height"]:
            return bytes(64), 0
        scene = scenes[layout["scenes"][y // 256][x // 256]]
        block = blocks[scene["blocks"][y // 32 % 8][x // 32 % 8]]
        tilemap = maps[block["maps"][y // 16 % 2][x // 16 % 2]]
        cell = tilemap["cells"][y // 8 % 2][x // 8 % 2]
        return tiles[cell["tile"]], (cell["palette"] | cell["upLayer"] << 3 |
                                    cell["mirrored"] << 4 | cell["flipped"] << 5)
    return lookup


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires X1 USA")
class Reef(unittest.TestCase):
    def test_submerged_camera_neighbors_before_the_ship(self):
        image = asm.load_game("X1")
        tiles = ocean_tiles(image)
        p = Probe(image, db=0x86)
        p.put(0x1F7A, 1)
        p.run(0x80BAD7, limit=250000)
        p.put(0x1F81, 1)
        p.run(0x80E60D, limit=4200)
        p.put(0x1E88, 1)
        with ZipFile(LEVEL) as level:
            index = json.loads(level.read("resources/index.json"))
            path, = [r["path"] for r in index if (r["objectTile"], r["backgroundTile"], r["palette"]) == (0, 0, 1)]
            with ZipFile(BytesIO(level.read(path))) as second:
                planes = [[cells(level, resource, name, back) for back, name in enumerate(("Foreground", "Background"))]
                          for resource in (level, second)]
        for camera in (1488, 1675, 1784, 1896, 2200, 2500, 2722, 2800, 3200, 3300, 3500, 3584, 3999, 4400):
            for dx, y in ((-1, 511), (0, 543), (1, 544)):
                x = camera + dx
                screen = transfers.Screen()
                for addr, v in ((0x1E4D, x), (0x1E50, y), (0x1E8D, x // 2 - 1), (0x1E90, y + 303)):
                    p.put(addr, v, 2)
                p.run(0x80DEF1, stop=transfers.STOP, limit=15000)
                screen.drain(p)
                bx, by = p.word(0xB8), p.word(0xBA)
                self.assertEqual((bx, by), (x // 2, y + 304))
                for routine in (0x80B584, 0x80B58D):
                    p.run(routine, hooks={0x808100: screen.wait}, limit=170000)
                    screen.drain(p)
                for back, left, top in ((False, x, y), (True, bx, by)):
                    lookup = planes[x + 128 >= 3712][back]
                    for u in range(left & ~7, left + 256, 8):
                        for v in range(top & ~7, top + 224, 8):
                            word = screen.read(u, v, back)[0]
                            self.assertEqual(lookup(u, v), (tiles[word & 1023], word >> 10), (x, y, back, u, v))
