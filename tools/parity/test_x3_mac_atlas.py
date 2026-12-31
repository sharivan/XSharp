"""B361. Compare decoded Mac character uploads with the shipped atlas layout."""
import hashlib
import os
from pathlib import Path
import struct
import sys
import unittest
from zipfile import ZipFile

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x3_mac_room as room


def atlas(page, image, maps, art):
    # Distinct native IDs can use the same entrance character. Edit by
    # quadrant of the original map, retaining the palette and flip bits.
    out = bytearray(512 * 512)
    for i, descriptor in enumerate(maps):
        words = struct.unpack("<4H", room.asm.read(image, 0x188000 + i * 8, 8))
        for j, word in enumerate(words):
            key = word & 1023
            cell = descriptor["cells"][j // 2][j % 2]
            if page and room.START <= key < room.END:
                tile = page[key - room.START]
            else:
                tile = art[cell["tile"]]["data"]
            x = (i % 32) * 16 + (j % 2) * 8
            y = (i // 32) * 16 + (j // 2) * 8
            for v in range(8):
                row = tile[7-v if word & 32768 else v]
                if word & 16384:
                    row = row[::-1]
                start = (y+v)*512 + x
                out[start:start+8] = bytes((word >> 6 & 112) | color for color in row)
    return out


def prepare(image):
    source = 0x188000
    records = bytearray()
    for i in range(1024):
        words = struct.unpack("<4H", room.asm.read(image, source + 8*i, 8))
        cells = [w if room.START <= (w & 1023) < room.END else 0 for w in words]
        if any(cells):
            records.extend(struct.pack("<5H", i, *cells))
    cpu, _ = room.streams.probe("X3", image, 0x81)
    writes = [(a, b) for a, b in cpu.writes if 0x7F0000 <= a < 0x7F8000]
    if [a for a, _ in writes] != list(range(0x7F0000, 0x7F0000 + room.LENGTH)):
        raise AssertionError("Unexpected character transfer addresses")
    return records, bytes(b for _, b in writes)


def stamp(data):
    return hashlib.sha256(data).hexdigest().upper()


def screen(raw, layer, col, row):
    indices = layer.map_words(layer.layout.grid[row*layer.layout.width + col])
    pixels = bytearray(256 * 256)
    for k, index in enumerate(indices):
        for v in range(16):
            start = (index//32*16 + v)*512 + index%32*16
            target = (k//16*16 + v)*256 + k%16*16
            pixels[target:target+16] = raw[start:start+16]
    return pixels


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the pinned X3 USA image")
class MacAtlas(unittest.TestCase):
    def test_native_replacements_reach_both_maps_without_sharing_entrance_aliases(self):
        image = room.asm.load_game("X3")
        records, characters = prepare(image)
        self.assertEqual((len(records), len(characters)), (3440, 6496))
        self.assertEqual(stamp(records + characters),
                         "49C6E6B69877FAC0BCFD67420EE5ED77716951176428E55E66AC7C71D5DD2742")
        replacement = room.indices(characters)
        with ZipFile(room.PACKAGE) as archive:
            for back, prefix, x, y, count, expected in (
                (False, "Foreground", 24, 2, 30752,
                 "1B942FFB3AC937489295C96A471B0AC9402E2398D8029A558BB06769306FE86E"),
                (True, "Background", 14, 5, 12338,
                 "F92D503F9392F86CE3DE5AF40E931FA543119E8AEF77C97E531E8118CE791003")
            ):
                layer = room.layer(image, back)
                self.assertEqual(layer.pointers[-1], 0x188000)
                maps = room.read(archive, "tilemaps/" + prefix + "Tilemap")["maps"]
                tiles = room.read(archive, "tilesets/" + prefix + "Tileset")["tiles"]
                entry = atlas(None, image, maps, tiles)
                actual = atlas(replacement, image, maps, tiles)
                self.assertEqual(stamp(entry), "B81C2F518D98D02EB426A2F5D47B1C25478547ED4C42FB34A0A96D7A47714339")
                self.assertEqual(stamp(actual), "B1CEC3F489251A66535831A28EBE64A4C6F9B6B6FA112C7DBF50EC6B0D1654BD")
                a, b = screen(entry, layer, x, y), screen(actual, layer, x, y)
                self.assertEqual(stamp(b), expected)
                self.assertEqual(sum(old != new for old, new in zip(a, b)), count)


if __name__ == "__main__":
    unittest.main()
