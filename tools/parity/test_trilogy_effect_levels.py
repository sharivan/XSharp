"""Check the SFX gain path with the original SPC tables. No playback or audio files."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game


def word(data, pos, order="little"):
    return int.from_bytes(data[pos:pos + 2], order)


def effect_banks(image, context):
    """Resolve an X2 stage's static overlays, without loading a song sequence."""
    dispatch = image[:32768].index(bytes.fromhex("E230A8B9"))
    indices = 0x30000 + (word(image, dispatch + 4) & 0x7FFF)
    presets = 0x30000 + (word(image, dispatch + 8) & 0x7FFF)
    start = presets + image[indices + context] + 1
    return image[start:image.index(0xFF, start, start + 32)]


def upload(image, banks):
    loader = image[:32768].index(bytes.fromhex("8402C23029FF0085000A6500AA"))
    directory = int.from_bytes(image[loader + 14:loader + 17], "little")
    table = ((directory & 0x7F0000) >> 1) + (directory & 0x7FFF)
    ram = bytearray(65536)
    base = None
    for bank in (0, 1, 2, *banks):
        index = table + 3 * bank
        source = (((directory >> 16) + image[index + 2]) & 127) * 32768 + (word(image, index) & 0x7FFF)
        if bank == 1:
            base = word(image, source + 2)
        for _ in range(128):
            size = word(image, source)
            dest = word(image, source + 2)
            source += 4
            if not size:
                break
            if dest + size > len(ram) or source + size > len(image):
                raise ValueError("Bad SPC upload range")
            ram[dest:dest + size] = image[source:source + size]
            source += size
        else:
            raise ValueError("Unterminated SPC bank")
    return ram, base


def initial_levels(game, context, command):
    """Read only the reviewed volume prefix and the voice mask of these effects."""
    image = load_game(game)
    ram, directory = upload(image, effect_banks(image, context) if context else ())
    control = 0x0954 if game == "X1" else 0x095B
    table = 0x0C51 if game == "X1" else 0x0C6B
    mix = 0x0BCA if game == "X1" else 0x0BE4
    if (ram[control:control + 2] != bytes.fromhex("FD3F") or word(ram, control + 2) != table - 33
            or ram[control + 4:control + 7] != bytes.fromhex("E3B00A")
            or ram[control + 17:control + 20] != bytes.fromhex("D52802")):
        raise ValueError("Unreviewed volume command")
    if ram[mix:mix + 3] != bytes.fromhex("E3B01E") or ram[mix + 33:mix + 37] != bytes.fromhex("F52802CF"):
        raise ValueError("Unreviewed effect branch around the music fade")
    header = word(ram, directory + 2 + 2 * command, "big")
    result = {}
    for voice in range(8):
        start = word(ram, header + 1 + 2 * (7 - voice), "big")
        if ram[start] == 0x17:
            continue
        if ram[start] == 0x1C:
            start += 2
        if tuple(ram[start + i] for i in (0, 3, 5)) != (5, 6, 7):
            raise ValueError("Unreviewed effect prefix")
        raw = ram[start + 6]
        # The SPC starts with YA = (volume << 8) | 255 and shifts the pair three times.
        index, fraction = divmod(((raw << 8) | 255) >> 3, 256)
        if index > 15:
            raise ValueError("Unreviewed effect gain range")
        low, high = ram[table + index:table + index + 2]
        result[voice] = (raw, low + ((high - low) * fraction >> 8))
    return result


class TrilogyEffectLevels(unittest.TestCase):
    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1")
    def test_x1_charge(self):
        self.assertEqual(initial_levels("X1", None, 3), {0: (36, 59)})

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Set XSHARP_TEST_ROM_X3")
    def test_x3_charge(self):
        self.assertEqual(initial_levels("X3", None, 2), {0: (30, 49)})

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2")
    def test_x2_factory_slope_plate_and_floor_next_to_the_shaft(self):
        import native_layouts as layouts

        image = load_game("X2")
        spec = layouts.GAMES["X2"]
        row = layouts.pointer_rows(image, spec)[0]
        front = layouts.read_layer(layouts.Footprint(image), spec, row, False)

        def material(x, y):
            scene = front.layout.grid[(y // 256) * front.layout.width + x // 256]
            word = front.map_words(scene)[(y % 256) // 16 * 16 + (x % 256) // 16]
            return front.materials[word]

        self.assertEqual([material(x, 944) for x in range(5984, 6048, 16)], [12, 11, 10, 9])
        self.assertEqual([material(x, 896) for x in range(6096, 6192, 16)], [0] + [0x3B] * 4 + [0])
        self.assertEqual([material(6144, y) for y in range(768, 976, 16)],
                         [0x3B] * 4 + [0] * 4 + [0x3B] + [0] * 3 + [0x3B])
        self.assertEqual([material(6528, y) for y in range(352, 768, 16)], [0] * 26)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2")
    def test_x2_intro_and_fortress_share_movement_but_not_the_belt_program(self):
        movement = {0: (85, 136), 2: (105, 185)}
        for bank in (None, 0x19, 0x29):
            self.assertEqual(initial_levels("X2", bank, 2), {0: (30, 49)})
            self.assertEqual(initial_levels("X2", bank, 0x5D), {1: (100, 169), 2: (115, 216)})
        self.assertEqual(initial_levels("X2", 0x19, 0x71), movement)
        self.assertEqual(initial_levels("X2", 0x19, 0x72), {2: (15, 24)})
        self.assertEqual(initial_levels("X2", 0x29, 0x72), movement)
        for bank in (0x19, 0x29):
            self.assertEqual(initial_levels("X2", bank, 0x73), {1: (90, 144)})


if __name__ == "__main__":
    unittest.main()
