"""X3 map inspection from direct CPU entry, without a gameplay reachability claim.

Load the original WRAM vectors and supply only an idle Cx4 status. Track CPU
writes and transient map words without drawing pixels or playing back media.
Each mode update receives a frame signal and fresh queue cursors.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_layouts as layouts
from native_probe import Probe
from test_x3_bank01_03_hud import foreground


MODE = 0x1E18
CAMERA = 0x1E58


def enter(p, x, y, *, gate=0):
    p.d = 0x0D18
    p.db = 6
    p.run(0x00D8BF, limit=1400)
    p.put(0x7F5E, 0)
    p.put(0x1E5D, x, 2)
    p.put(0x1E60, y, 2)
    p.put(0x00C1, 0xB6A7, 2)
    p.put(0x00A8, gate)
    p.run(0x03874C, stop=(0x0387AC,), limit=20000)


def signal(p, *, viewport=0, cursor=0, change=0, write=0, advance=0, mask=0, leave=0):
    for address, value in ((0xA8, leave), (0xA9, viewport), (0xAC, mask), (0xAD, advance),
                           (0xAF, cursor), (0xB2, change), (0xB3, write), (0x09CE, 1)):
        p.put(address, value)
    p.put(0xA4, 0, 2)
    p.run(0x0387AC, stop=(0x0387A9, 0x0387D0), limit=12000)


def inline_numbers(p):
    return [(p.word(0x601 + offset), "".join(chr(p.byte(0x604 + offset + i))
                                             for i in (0, 2, 4, 6))) for offset in range(0, 60, 12)]


def plane(p, address):
    return tuple(p.byte(address + i) for i in range(4))


def digits(value, attr):
    word = f"{value:02X}"
    return ord(word[0]), attr, ord(word[1]), attr


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Set XSHARP_TEST_ROM_X3 for X3 USA")
class X3MapInspectorTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.spec = layouts.GAMES["X3"]
        cls.directory = layouts.pointer_rows(cls.image, cls.spec)

    def test_optional_setup_original_wram_vector_and_exit_wait(self):
        for gate in (0, 16):
            p = Probe(self.image, db=6)
            p.put(0x09C2, 0x7F6000, 3)
            p.put(0xC3, 0x81)
            enter(p, 0x123, 0x234, gate=gate)
            self.assertEqual(gate == 0, 0x01805B in p.trace)
            self.assertEqual([0x00D75E, 0x00DD59, 0x038DA0, 0x7E26A0],
                             [pc for pc in p.trace if pc in (0x00D75E, 0x00DD59, 0x038DA0, 0x7E26A0)])
            self.assertEqual([(0x062105, 9), (0x4200, 1), (0x7F4D, 0), (0x7F4E, 0),
                              (0x7F48, 1), (0x7F4F, 0), (0x064200, 0x81)],
                             [(addr, v) for addr, v in p.writes if (addr & 0xFFFF) in
                              (0x2105, 0x4200, 0x7F4D, 0x7F4E, 0x7F48, 0x7F4F)])
            self.assertEqual((MODE, 6, 8, 8, 0x1FD), (p.d, p.db, p.m, p.ix, p.s))
            self.assertEqual((1, 0, 0x123, 0x234, 0xB6A7, 0x123, 0x234, 0, 0x6000, 0x7080, 0),
                             tuple(p.word(MODE + i) for i in (0, 2, 4, 7, 14, 16, 18, 20, 22, 31, 33)))
            self.assertEqual((0, 4, 0x17, 0x7F), (p.byte(0x09CE), p.byte(0xA3), p.word(0xC1), p.byte(MODE + 24)))
            for mask in (20, 21, 22, 23):
                p.put(MODE + 1, 0)
                signal(p, mask=128, leave=0x60)
                self.assertEqual((0x0387A9, mask, 98, 2), (p.pc, p.byte(0xC1), p.byte(0xA5), p.byte(MODE + 1)))
            signal(p, mask=128, leave=0xF0)
            self.assertEqual((0x0387D0, 0x0D18, 0x1FF, 0xB6A7, 0),
                             (p.pc, p.d, p.s, p.word(0xC1), p.byte(0x09CE)))
            p.put(0x09CE, 1)
            p.run(0x0387D0)
            self.assertEqual((0x0387DA, 4), (p.pc, p.byte(0xA3)))

    def test_live_stage_two_sample_then_replacement_precedes_refresh(self):
        p = foreground(self.image, 2)
        enter(p, 704, 560)
        signal(p)
        signal(p)
        self.assertEqual((832, 672), (p.word(MODE + 27), p.word(MODE + 29)))
        self.assertEqual(["0000"] * 5, [v for _, v in inline_numbers(p)])
        signal(p, change=0xA0)
        self.assertEqual([(0x084A, "0340"), (0x086A, "02A0"), (0x088F, "0000"),
                          (0x0857, "00B4"), (0x0877, "008C")], inline_numbers(p))
        self.assertEqual((180, 180, 60), (p.word(MODE + 20), p.word(MODE + 33), p.byte(0xA5)))
        signal(p, cursor=0x81, change=0x20, write=0x40)
        self.assertLess(p.trace.index(0x038B1B), p.trace.index(0x038C38))
        self.assertLess(p.trace.index(0x04BEC0), p.trace.index(0x00BB6C))
        self.assertIn(0x00BC60, p.trace)
        self.assertEqual((180, 181, 181, 16), (p.word(MODE + 33), p.word(MODE + 20), p.word(0x7E3148), p.word(0xA6)))
        self.assertEqual(["0340", "02A0", "00B4", "00B4", "008C"], [v for _, v in inline_numbers(p)])
        self.assertEqual([(0x0661FE, 128), (0x0661FF, 48), (0x0661FC, 132), (0x0661FD, 108), (0x06621F, 0)],
                         [(a, v) for a, v in p.writes if 0x0661FC <= a <= 0x06621F])
        signal(p)
        self.assertEqual(["0348", "02A0", "00B5", "00B5", "008B"], [v for _, v in inline_numbers(p)])

    def test_first_point_is_retained_and_copy_can_cross_a_cell_boundary(self):
        p = Probe(self.image, db=6)
        p.put(0x09C2, 0x7F0000, 3)
        p.put(MODE + 27, 15, 2)
        p.put(MODE + 29, 0, 2)
        p.put(0x7E2800, 0xC123, 2)
        p.put(0x7E2802, 0x321, 2)
        p.put(0x7FC123, 0xAB)
        # Use a supported low map ID for the refresh. A high sampled word
        # can be copied as-is into the selection on the preceding visit.
        enter(p, 0, 0, gate=16)
        signal(p)
        signal(p, change=0xB0)
        self.assertEqual((0xC123, 0xC123), (p.word(MODE + 33), p.word(MODE + 20)))
        self.assertEqual(["000F", "0000", "0000", "C123", "00AB"], [v for _, v in inline_numbers(p)])
        p.put(MODE + 31, 15)
        p.put(MODE + 32, 0)
        p.put(MODE + 27, 15, 2)
        p.put(MODE + 29, 0, 2)
        p.put(0x7E2800, 0x123, 2)
        p.put(0x09C5, self.directory[2][3], 3)
        signal(p, cursor=1, change=128, write=64)
        self.assertEqual((17, 0x123, 0x123, 0x123),
                         (p.word(MODE + 27), p.word(MODE + 20), p.word(0x7E2800), p.word(0x7E2802)))
        self.assertEqual("000F", inline_numbers(p)[0][1])

    def test_reused_scene_and_out_of_view_write(self):
        p = Probe(self.image, db=6, d=MODE)
        p.put(0x09C5, self.directory[2][3], 3)
        p.put(MODE + 22, 0x7F0000, 3)
        p.put(0x7EE800, 3)
        p.put(0x7EE801, 3)
        p.put(0xB3, 64)
        for x, value, queued in ((0, 7, 16), (0x2000, 9, 0)):
            p.put(0xA6, 0, 2)
            p.put(MODE + 4, x, 2)
            p.put(MODE + 20, value, 2)
            p.run(0x038C38)
            self.assertEqual((value, queued), (p.word(0x7E2E00), p.word(0xA6)))
            self.assertEqual(queued != 0, 0x00BC60 in p.trace)
            p.put(MODE + 27, 0x100, 2)
            p.put(0xA5, 0)
            p.run(0x038B1B)
            self.assertEqual(value, p.word(MODE + 33))

    def test_refresh_uses_the_map_descriptor_bank_for_the_tail_cursor(self):
        banks = {row[3] >> 16 for row in self.directory[:17]}
        self.assertEqual({0x14, 0x18, 0x19, 0x33, 0x36}, banks)
        for pointer in [row[3] for row in self.directory[:17]] + [0x7F8000]:
            # $7F is a synthetic counterexample. It contains no low WRAM mirror.
            p = Probe(self.image, db=6, d=MODE)
            p.put(0x09C5, pointer, 3)
            p.put(0xB3, 64)
            p.run(0x038C38)
            self.assertIn((pointer & 0xFF0000 | 0xA6, 16), p.writes)
            self.assertEqual((0, 16) if pointer == 0x7F8000 else (16, 0), (p.word(0xA6), p.word(0x7F00A6)))
            self.assertEqual((6, MODE), (p.db, p.d))

    def test_cursor_bounds_priority_and_marker_wrap(self):
        for start, movement, expected in (((3, 5), 0x8F, (0, 0)), ((248, 221), 0x85, (255, 223)),
                                          ((12, 14), 0x0F, (10, 12)), ((17, 19), 5, (19, 21))):
            p = Probe(self.image, db=6, d=MODE)
            p.put(MODE + 31, start[0])
            p.put(MODE + 32, start[1])
            p.put(MODE + 4, 65534, 2)
            p.put(MODE + 7, 65535, 2)
            p.put(0xAF, movement)
            p.run(0x038C38)
            self.assertEqual(expected, (p.byte(MODE + 31), p.byte(MODE + 32)))
            self.assertEqual(((expected[0] - 2) & 65535, (expected[1] - 1) & 65535),
                             (p.word(MODE + 27), p.word(MODE + 29)))
            self.assertEqual([(0x0661FC, (expected[0] - 4) & 255), (0x0661FD, (expected[1] - 4) & 255)],
                             [(a, v) for a, v in p.writes if a in (0x0661FC, 0x0661FD)])
        for selected, command, expected in ((0, 16, 8191), (8191, 48, 0), (8191, 32, 0), (0xE123, 0, 0xE123)):
            p = Probe(self.image, db=6, d=MODE)
            p.put(MODE + 20, selected, 2)
            p.put(0xB2, command)
            p.run(0x038C38)
            self.assertEqual(expected, p.word(MODE + 20))

    def test_row_origins_signed_nibbles_and_viewport_order(self):
        for phase in (4, 10):
            for value in range(16):
                p = Probe(self.image, db=6, d=MODE)
                p.put(MODE + 1, phase)
                p.put(MODE + 4, 0xFFF0 | value, 2)
                p.put(MODE + 7, 0x010F - value, 2)
                p.put(0xC1, 0x17)
                signal(p)
                self.assertEqual((phase + 2, 0, 48, 7, 4), (p.byte(MODE + 1), p.byte(MODE + 41),
                                                             p.byte(MODE + 43), p.byte(0xC1), p.byte(0xA3)))
                self.assertEqual((8 + value, 0x127 - value), (p.word(MODE + 37), p.word(MODE + 39)))
                self.assertEqual((((value ^ 8) - 8) & 65535, (((15 - value) ^ 8) - 8) & 65535),
                                 (p.word(0xBD), p.word(0xBF)))
        p = Probe(self.image, db=6)
        p.put(0x09C2, 0x7F4000, 3)
        enter(p, 2, 3, gate=16)
        signal(p)
        signal(p, viewport=0x8F, cursor=5)
        self.assertLess(p.trace.index(0x038AD2), p.trace.index(0x038AF8))
        self.assertLess(p.trace.index(0x00D768), p.trace.index(0x00D76C))
        self.assertEqual((2, 3, 0, 0), tuple(p.word(CAMERA + i) for i in (34, 36, 5, 8)))
        self.assertEqual((0, 0, 130, 114), (p.word(0xB5), p.word(0xB7), p.word(MODE + 27), p.word(MODE + 29)))

    def test_original_directory_rows_and_fifteenth_read(self):
        # One scene from every base and alternate layout, selected for a
        # variety of ordinary material values. Populate only that scene
        # from the independent layout reader. The point test above runs
        # the original loader for the whole stage.
        scenes = ((18, 6, 32), (26, 8, 56), (5, 3, 19), (10, 10, 37), (11, 5, 42),
                  (4, 3, 3), (17, 8, 40), (21, 1, 2), (19, 2, 25), (2, 5, 30),
                  (17, 5, 24), (6, 8, 40), (1, 1, 1), (6, 13, 15),
                  (5, 3, 19), (10, 10, 37), (15, 1, 1))
        high = set()
        formatted = 0
        for index, (page_x, page_y, scene) in enumerate(scenes):
            pointers = self.directory[index]
            layer = layouts.read_layer(layouts.Footprint(self.image), self.spec, pointers, False)
            self.assertEqual(scene, layer.layout.grid[page_y * layer.layout.width + page_x])
            words = layer.map_words(scene)
            p = Probe(self.image, db=6, d=MODE)
            p.put(0x7EE800 + page_y * 32 + page_x, scene)
            for i, word in enumerate(words):
                p.put(self.spec.map_base + 512 * scene + i * 2, word, 2)
            p.put(MODE + 22, pointers[4], 3)
            p.put(MODE + 1, 4)
            p.put(MODE + 4, page_x * 256 - 8, 2)
            p.put(MODE + 7, page_y * 256 - 8, 2)
            for phase in (6, 12):
                signal(p)
                self.assertEqual(phase, p.byte(MODE + 1))
                for row in range(12):
                    signal(p)
                    self.assertEqual((8, 8, MODE, 28, 56, 16),
                                     (p.m, p.ix, p.d, p.word(MODE + 35), p.word(0x10), p.byte(0xA4)))
                    self.assertEqual((15, 1), (p.trace.count(0x04BF1B), p.trace.count(0x038D53)))
                    start = 16 * (row + 1) + 1
                    ids = words[start:start + 15]
                    self.assertEqual(ids, [p.word(0x7EF0C8 + 2 * c) for c in range(15)])
                    self.assertEqual((0x842 + row * 64, 0x862 + row * 64), (p.word(0x501), p.word(0x509)))
                    self.assertEqual((56, 56, 0xF000, 0xF100, 126, 126),
                                     (p.word(0x503), p.word(0x50B), p.word(0x505), p.word(0x50D),
                                      p.byte(0x507), p.byte(0x50F)))
                    calls = 0
                    for c, word in enumerate(ids[:14]):
                        material = layer.materials[word]
                        if material & 128:
                            high.add(index)
                        attr = 0x3C if (row + c) & 1 else 0x30
                        upper = lower = (0, 0, 0, 0)
                        if material:
                            upper = digits(word >> 8 if phase == 6 else material, attr)
                            if phase == 6:
                                lower = digits(word & 255, attr)
                            calls += 2 if phase == 6 else 1
                        self.assertEqual(upper, plane(p, 0x7EF000 + 4 * c))
                        self.assertEqual(lower, plane(p, 0x7EF100 + 4 * c))
                        formatted += 1
                    self.assertEqual(calls, p.trace.count(0x038C0A))
                signal(p)
                self.assertEqual((phase + 2, 12), (p.byte(MODE + 1), p.byte(MODE + 41)))
                signal(p, advance=64)
                self.assertEqual(phase + 4, p.byte(MODE + 1))
            signal(p)
            self.assertEqual((2, 98), (p.byte(MODE + 1), p.byte(0xA5)))
        self.assertEqual(({2, 14}, 5712), (high, formatted))

    def test_original_queue_reader_observes_labels_points_and_row_descriptors(self):
        # The reset copy makes $7E:2239 executable. Enter it directly
        # with interrupt-side D and DBR. Stop before the next service.
        p = Probe(self.image, db=0)
        p.run(0x008016, stop=(0x008047,), limit=6000)
        p.put(0x09C2, 0x7F4000, 3)
        enter(p, 0, 0, gate=16)
        for advance, destinations, lengths, source_hi in (
                (0, [0x844, 0x864, 0x884, 0x84F, 0x86F], [12, 12, 22, 16, 16], [6] * 5),
                (64, [0x84A, 0x86A, 0x88F, 0x857, 0x877], [8] * 5, [6] * 5),
                (0, [], [], []),
                (0, [0x842, 0x862], [56, 56], [240, 241])):
            signal(p, advance=advance)
            p.d = p.db = 0
            p.run(0x7E2239, stop=(0x7E22CC,))

            def writes(port):
                return [v for a, v in p.writes if a == port]

            self.assertEqual([v & 255 for v in destinations], writes(0x2116))
            self.assertEqual([v >> 8 for v in destinations], writes(0x2117))
            self.assertEqual(lengths, writes(0x4305))
            self.assertEqual(source_hi, writes(0x4303))
            self.assertEqual([1] * len(lengths), writes(0x420B))
            self.assertEqual(0, p.word(0xA4))
            p.d, p.db = MODE, 6

    def test_pair_ending_at_zero_is_invisible_to_the_original_consumer(self):
        p = Probe(self.image, db=0)
        p.run(0x008016, stop=(0x008047,), limit=6000)
        p.d = MODE
        p.put(MODE + 41, 11)
        p.put(0xA4, 0xF0)
        p.run(0x038D53)
        self.assertEqual((0, 0xB02, 0xB22), (p.byte(0xA4), p.word(0x5F1), p.word(0x5F9)))
        p.d = p.db = 0
        p.run(0x7E2239, stop=(0x7E22CC,))
        self.assertNotIn(0x7E2249, p.trace)
        self.assertNotIn((0x420B, 1), p.writes)

    def test_byte_formatter_retains_hidden_accumulator_and_y(self):
        p = Probe(self.image, db=6, d=MODE, y=0xCC)
        for value in range(256):
            p.a = 0x7A00 | value
            p.run(0x038C0A)
            self.assertEqual((0x7A, value & 15, 0xCC, value), (p.a >> 8, p.x, p.y, p.byte(2)))
            self.assertEqual(f"{value:02X}", chr(p.byte(1)) + chr(p.byte(0)))


if __name__ == "__main__":
    unittest.main()
