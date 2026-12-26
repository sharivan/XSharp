"""X1 map inspection mode, invoked directly without assuming retail reachability.

Use the CPU routines to queue metadata in private WRAM. Inject the frame latch
and reset queue cursors between visits. No interrupts, playback or display.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_layouts as layouts
from native_probe import Probe
from test_x1_bank81_effects import foreground


MODE = 0x1E08
LABELS = ("POS X.", "POS Y.", "CH CELL NO.", "CELL NO.", "HIT  NO.")


def values(p, addr, n):
    return tuple(p.byte(addr + i) for i in range(n))


def plane(value, attribute):
    return ord(f"{value:02X}"[0]), attribute, ord(f"{value:02X}"[1]), attribute


def enter(p, x, y):
    p.d = 0x0E68
    p.put(0x1E4D, x, 2)
    p.put(0x1E50, y, 2)
    p.put(0x00C0, 0xB6A7, 2)
    p.run(0x84833D, stop=(0x848396,), limit=12000)


def tick(p, cycle=0, advance=0, leave=0):
    p.put(0x0B9D, 1)
    p.put(0x00AB, cycle)
    p.put(0x00AC, advance)
    p.put(0x00A7, leave)
    p.put(0x00A3, 0, 2)
    p.run(0x848396, stop=(0x848393, 0x8483BA), limit=8000)


def row_source(p, stage, words, materials):
    # One scene directly addressed through the usual foreground lookup.
    # A synthetic table in WRAM includes both zeros and adjacent nonzero
    # bytes. Only the first byte of the 16-bit material load can contribute.
    p.put(p.d + 22, 0x7F0000, 3)
    p.put(0x7EE800, 1)
    for i, (word, material) in enumerate(zip(words, materials, strict=True)):
        p.put(stage + 0x200 + i * 2, word, 2)
        p.put(0x7F0000 + word, material | 0xD200, 2)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for X1 USA")
class MapInspectorTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_entry_preserves_caller_and_restores_display_after_wait(self):
        p = Probe(self.image, db=0x86)
        p.put(0x0B92, 0x7F4000, 3)
        enter(p, 0x0123, 0x0234)
        self.assertIn(0x848373, p.trace)
        self.assertIn(0x80D1F1, p.trace)
        self.assertIn((0x862105, 9), p.writes)
        self.assertEqual((MODE, 0x86, 8, 8, 0x1FD), (p.d, p.db, p.m, p.ix, p.s))
        self.assertEqual((0, 4, 23), (p.byte(0x0B9D), p.byte(0xA2), p.word(0xC0)))
        self.assertEqual((1, 0, 0x0123, 0x0234, 0xB6A7, 0x0123, 0x0234, 0, 0x7080, 0),
                         tuple(p.word(MODE + i) for i in (0, 2, 4, 7, 14, 16, 18, 20, 31, 33)))
        self.assertEqual((0, 64, 127), values(p, MODE + 22, 3))
        tick(p, cycle=128, leave=0x60)
        self.assertIn(0x8483A0, p.trace)
        self.assertEqual((0x848393, 20), (p.pc, p.byte(0xC0)))
        tick(p, cycle=128, leave=0xF0)
        self.assertEqual((0x8483BA, 0x0E68, 0x1FF, 0xB6A7, 0),
                         (p.pc, p.d, p.s, p.word(0xC0), p.byte(0x0B9D)))
        p.put(0x0B9D, 1)
        p.run(0x8483BA)
        self.assertEqual((0x8483C4, 4), (p.pc, p.byte(0xA2)))

    def test_label_records_and_display_cycle(self):
        p = Probe(self.image, db=0x86)
        enter(p, 0, 0)
        for value in (20, 21, 22, 23):
            p.put(MODE + 1, 0)
            tick(p, cycle=128)
            self.assertEqual(value, p.byte(0xC0))
            self.assertEqual(98, p.byte(0xA4))
            self.assertEqual(5, p.trace.count(0x84865B))
            cursor = 0x600
            for address, text in zip((0x844, 0x864, 0x884, 0x84F, 0x86F), LABELS, strict=True):
                self.assertEqual((128, address & 255, address >> 8, len(text) * 2), values(p, cursor, 4))
                self.assertEqual(tuple(v for c in text for v in (ord(c), 32)), values(p, cursor + 4, len(text) * 2))
                cursor += 4 + 2 * len(text)
        p.put(0xA4, 0xFC)
        p.put(0xA5, 31)
        p.run(0x8483D7)
        self.assertEqual((94, 31), (p.byte(0xA4), p.byte(0xA5)))
        self.assertEqual((128, 68, 8, 12), values(p, 0x6FC, 4))
        self.assertEqual((80, 32), values(p, 0x600, 2))

    def test_signed_nibbles_in_both_row_modes_and_anchor_wrap(self):
        for phase in (4, 10):
            for nibble in range(16):
                p = Probe(self.image, db=0x86, d=MODE)
                x, y = 0xFFF0 + nibble, 0x120F - nibble
                p.put(MODE + 1, phase)
                p.put(MODE + 4, x, 2)
                p.put(MODE + 7, y, 2)
                p.put(0xC0, 0x17)
                tick(p)
                self.assertIn(0x8484CD, p.trace)
                self.assertEqual((x + 24) & 0xFFFF, p.word(MODE + 37))
                self.assertEqual(y + 24, p.word(MODE + 39))
                self.assertEqual(((nibble + 8) % 16 - 8) & 65535, p.word(0xBC))
                self.assertEqual(((23 - nibble) % 16 - 8) & 65535, p.word(0xBE))
                self.assertEqual((phase + 2, 0, 48, 7),
                                 (p.byte(MODE + 1), p.byte(MODE + 41), p.byte(MODE + 43), p.byte(0xC0)))

    def test_first_stage_one_scene_full_cycle_and_fifteenth_read(self):
        spec = layouts.GAMES["X1"]
        row = layouts.pointer_rows(self.image, spec)[1]
        layer = layouts.read_layer(layouts.Footprint(self.image), spec, row, False)
        scene = layer.layout.grid[layer.layout.width + 1]
        words = layer.map_words(scene)
        self.assertEqual(3, scene)
        p = foreground(self.image, 1)
        enter(p, 248, 248)
        tick(p)
        tick(p, advance=64)
        self.assertEqual(4, p.byte(MODE + 1))
        observed = set()
        for mode, head in ((6, 0x84851B), (12, 0x8485C7)):
            tick(p)
            self.assertEqual(mode, p.byte(MODE + 1))
            for r in range(12):
                tick(p)
                self.assertIn(head, p.trace)
                self.assertEqual(15, p.trace.count(0x849156))
                self.assertEqual((28, 56, 16), (p.word(MODE + 35), p.word(0x10), p.byte(0xA3)))
                start = 16 * (r + 1) + 1
                ids = words[start:start + 15]
                self.assertEqual(ids, [p.word(0x7EF0C8 + 2 * i) for i in range(15)])
                self.assertEqual((0x842 + 64 * r, 0x862 + 64 * r), (p.word(0x501), p.word(0x509)))
                self.assertEqual((56, 56), (p.word(0x503), p.word(0x50B)))
                calls = 0
                for c, word in enumerate(ids[:14]):
                    material = layer.materials[word]
                    observed.add(material)
                    attr = 0x3C if (r + c) & 1 else 0x30
                    top = bottom = (0, 0, 0, 0)
                    if material:
                        top = plane(word >> 8 if mode == 6 else material, attr)
                        bottom = plane(word & 255, attr) if mode == 6 else bottom
                        calls += 2 if mode == 6 else 1
                    self.assertEqual(top, values(p, 0x7EF000 + 4 * c, 4))
                    self.assertEqual(bottom, values(p, 0x7EF100 + 4 * c, 4))
                self.assertEqual(calls, p.trace.count(0x8487F4))
            self.assertEqual((mode + 2, 12), (p.byte(MODE + 1), p.byte(MODE + 41)))
            tick(p)
            self.assertEqual(mode + 2, p.byte(MODE + 1))
            tick(p, advance=64)
            self.assertEqual((mode + 4, 23), (p.byte(MODE + 1), p.byte(0xC0)))
        self.assertEqual({0, 1, 2, 3, 4, 10, 11, 12, 13, 14, 57, 58, 59}, observed)
        tick(p)
        self.assertEqual((2, 98), (p.byte(MODE + 1), p.byte(0xA4)))

    def test_indexed_material_read_full_word_and_boundary_sentinels(self):
        for phase in (6, 12):
            p = Probe(self.image, db=0x86, d=MODE)
            words = [0xCD7A, 0x037A] + [0x1200 + 16 * i for i in range(13)]
            row_source(p, 0x7E2000, words, [0xF5, 0] + [0xAB] * 13)
            p.put(MODE + 1, phase)
            p.put(MODE + 43, 0x30)
            for addr in (0x7EF038, 0x7EF138):
                p.put(addr, 0xBEEF, 2)
            tick(p)
            self.assertEqual(plane(0xCD if phase == 6 else 0xF5, 0x30), values(p, 0x7EF000, 4))
            self.assertEqual(plane(0x7A, 0x30) if phase == 6 else (0,) * 4, values(p, 0x7EF100, 4))
            self.assertEqual((0,) * 4, values(p, 0x7EF004, 4))
            self.assertEqual((0,) * 4, values(p, 0x7EF104, 4))
            self.assertEqual((0xBEEF, 0xBEEF), (p.word(0x7EF038), p.word(0x7EF138)))
            self.assertEqual(words[-1], p.word(0x7EF0E4))

    def test_all_byte_values_format_ascii_preserving_b_and_y(self):
        p = Probe(self.image, db=0x86, d=MODE)
        for i in range(256):
            p.a = 0xA500 | i
            p.y = 37
            p.run(0x8487F4)
            self.assertEqual((0xA5, 37, i & 15), (p.a >> 8, p.y, p.x))
            self.assertEqual(f"{i:02X}", chr(p.byte(1)) + chr(p.byte(0)))
            self.assertEqual(i, p.byte(2))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2") and os.environ.get("XSHARP_TEST_ROM_X3"),
                         "Set XSHARP_TEST_ROM_X2 and XSHARP_TEST_ROM_X3 for label comparison")
    def test_five_ascii_labels_and_digits_survive_in_all_three_images(self):
        reference = ("".join(LABELS) + "0123456789ABCDEF").encode("ascii")
        for game, start in (("X1", 0x86A568), ("X2", 0x06A2A9), ("X3", 0x06A5F2)):
            image = asm.load_game(game)
            self.assertEqual(1, image.count(reference))
            self.assertEqual(reference, asm.read(image, start, 55))
            self.assertEqual(game != "X2", bytes.fromhex("8d 02 00 4a 4a 4a 4a aa") in image)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Set XSHARP_TEST_ROM_X3 for CPU comparison")
    def test_x3_label_publication_and_both_row_handlers_shift_ram_addresses(self):
        words = [0xCD7A, 0x037A] + [0x1234 + 16 * i for i in range(13)]
        materials = [0xF5, 0] + [0xAB] * 13
        samples = []
        for game, d, db, cursor, latch, dispatch, stop, map_base in (
                ("X1", MODE, 0x86, 0xA3, 0x0B9D, 0x848396, 0x848393, 0x7E2000),
                ("X3", 0x1E18, 6, 0xA4, 0x09CE, 0x0387AC, 0x0387A9, 0x7E2800)):
            p = Probe(asm.load_game(game), d=d, db=db)
            row_source(p, map_base, words, materials)
            p.put(latch, 1)
            p.run(dispatch, stop=(stop,))
            self.assertEqual(98, p.byte(cursor + 1))
            labels = values(p, 0x600, 98)
            for phase in (6, 12):
                p.put(d + 1, phase)
                p.put(d + 41, 0)
                p.put(d + 43, 0x30)
                p.put(cursor, 0)
                p.run(dispatch, stop=(stop,), limit=4000)
                self.assertEqual((8, 8, d, 16), (p.m, p.ix, p.d, p.byte(cursor)))
                self.assertEqual(words, [p.word(0x7EF0C8 + i * 2) for i in range(15)])
                samples.append((labels, values(p, 0x500, 16), values(p, 0x7EF000, 56), values(p, 0x7EF100, 56)))
        self.assertNotEqual(samples[0][2:], samples[1][2:])
        self.assertEqual(samples[:2], samples[2:])


if __name__ == "__main__":
    unittest.main()
