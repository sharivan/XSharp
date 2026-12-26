"""Bounded CPU cases for the nine open X1 entries in the December handoff.

Use a pinned, read-only USA v1.0 image and private scratch RAM. Each hook below
marks an external boundary. No rendering, sound playback or live timing model.
"""
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, M, N, V, X, Z, Probe


ACTOR = 0x0E68
PLAYER = 0x0BA8
VEHICLE = 0x0E18
SLOTS = range(0x1928, 0x1D08, 0x20)
FLAGS = N | V | Z | C


def position(cpu, address):
    """Read a 16.8 coordinate beginning at the fractional byte."""
    return cpu.byte(address) | cpu.word(address + 1) << 8


def read_bytes(cpu, address, count):
    return tuple(cpu.byte(address + i) for i in range(count))


def occupy_except(cpu, free):
    # Even a zero status byte fails the search if the following latch is set.
    for slot in SLOTS:
        cpu.put(slot, 0 if slot in free else 0x0100, 2)


def terrain(cpu, x, y, number, material):
    """Place one live cell in scene zero and give its map number a material."""
    cpu.put(0x0B92, 0x7F4000, 3)
    cpu.put(0x7E2000 + 2 * ((y & 0xF0) + ((x >> 4) & 15)), number, 2)
    cpu.put(0x7F4000 + number, 0x7700 | material, 2)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 to the X1 USA v1.0 image")
class X1SharedQueue(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rom = asm.load_game("X1")

    def probe(self, d=ACTOR, **registers):
        return Probe(self.rom, db=0x86, d=d, **registers)

    def test_8147_clears_only_the_selected_header_and_restores_status(self):
        for d, offset, m, ix in [(0, 0x30, 8, 8), (0x400, 0x60, 16, 8), (0x400, 0x100, 8, 16)]:
            for flags in (0, C | V | N, Z):
                cpu = self.probe(d, a=0xBEEF, x=offset, y=9, m=m, ix=ix, p=flags)
                header = d + 0x30 + offset
                cpu.put(header - 1, 0xA5)
                cpu.put(header, 0x0702, 2)
                cpu.put(header + 2, 0xE6C7, 2)
                saved = cpu.p
                cpu.run(0x808147)
                self.assertEqual(read_bytes(cpu, header - 1, 5), (0xA5, 0, 0, 0xC7, 0xE6))
                self.assertEqual((cpu.a, cpu.x, cpu.y, cpu.d, cpu.p), (0xBEEF, offset, 9, d, saved))

    def test_8147_scene_borrows_page_zero_only_after_the_completion_store(self):
        cpu = self.probe()
        cpu.put(0x60, 0x0702, 2)
        cpu.put(0x62, 0xE6C7, 2)
        cpu.put(ACTOR + 0x60, 0xBEEF, 2)
        seen = []
        # The fade and scheduler yield end before this worker is cancelled.
        cpu.run(0x80A91B, hooks={0x808995: lambda c: seen.append(
            (c.d, c.byte(ACTOR + 0x35), c.word(0x60)))})
        self.assertEqual(seen, [(0, 1, 0x0702)])
        self.assertIn(0x808147, cpu.trace)
        self.assertEqual((cpu.d, cpu.byte(0x39), cpu.word(0x60), cpu.word(0x62)), (ACTOR, 4, 0, 0xE6C7))
        self.assertEqual(cpu.word(ACTOR + 0x60), 0xBEEF)

    def test_814e_all_low_masks_preserve_the_eighth_record_and_entry_words(self):
        for mask in range(256):
            value = 0xAB00 | mask
            cpu = self.probe(0, a=value, y=7, p=V | C | Z)
            for i in range(8):
                cpu.put(0x30 + 16 * i, 0x0702, 2)
                cpu.put(0x32 + 16 * i, 0xE6C7, 2)
            saved = cpu.p
            cpu.run(0x80814E)
            self.assertEqual((cpu.a, cpu.x, cpu.y, cpu.p), (value >> 7, 0x70, 7, saved))
            for i in range(8):
                self.assertEqual(cpu.word(0x30 + 16 * i), 0 if mask & (1 << i) and i < 7 else 0x0702)
                self.assertEqual(cpu.word(0x32 + 16 * i), 0xE6C7)

    def test_a452_both_variant_gates_compare_the_whole_marker(self):
        for start, stop, step in [(0x87A1AD, 0x87A210, 2), (0x87A2BE, 0x87A2D3, 0)]:
            for subtype in (0, 1, 2, 0x81):
                for marker in range(256):
                    cpu = self.probe(y=9, p=V)
                    cpu.put(ACTOR + 2, step)
                    cpu.put(ACTOR + 5, 199, 2)
                    cpu.put(ACTOR + 0x0B, subtype)
                    cpu.put(ACTOR + 0x0F, marker)
                    cpu.put(0x0BAD, 200, 2)
                    cpu.put(0x0BA3, 30)
                    cpu.run(start, stop=(stop,))
                    admitted = subtype & 1 == 0
                    sent = admitted and marker == 1
                    self.assertEqual(0x87A452 in cpu.trace, admitted)
                    self.assertEqual((cpu.x, cpu.y, cpu.d, cpu.byte(ACTOR + 0x0F)), (step, 9, ACTOR, marker))
                    self.assertEqual(cpu.word(0x0B90), 0xFF43 if sent else 0)
                    self.assertEqual(cpu.byte(0x0BA3), 0 if sent else 30)
                    if sent:
                        self.assertEqual(cpu.p & FLAGS, V | C | (Z if step == 0 else 0))
                    elif admitted:
                        self.assertEqual(cpu.a & 255, marker)
                        self.assertEqual(cpu.p & FLAGS, V | (C if marker else 0) | ((marker - 1) & N))

    def test_a452_an_unchanged_marker_can_enqueue_twice(self):
        cpu = self.probe()
        cpu.put(ACTOR + 0x0F, 1)
        for _ in range(2):
            cpu.run(0x87A452)
        self.assertEqual(read_bytes(cpu, 0x0B72, 4), (0x43, 0, 0x43, 0))
        self.assertEqual(cpu.byte(0x0BA3), 4)

    def test_cef3_countdown_wrap_and_actual_loader_return(self):
        cpu = self.probe(a=0xAB45, x=0, y=0x67, p=C | V)
        cpu.run(0x87CEF3)  # A zero countdown underflows.
        self.assertEqual(read_bytes(cpu, ACTOR + 0x37, 4), (255, 0, 0, 0))
        self.assertEqual((cpu.a, cpu.x, cpu.y, cpu.p & FLAGS), (0xAB45, 0, 0x67, N | V | C))
        for i, value in enumerate((1, 8, 0, 1)):
            cpu.put(ACTOR + 0x37 + i, value)
        cpu.run(0x87CEF3)
        self.assertIn(0x828011, cpu.trace)
        self.assertEqual(read_bytes(cpu, ACTOR + 0x37, 4), (8, 7, 1, 3))
        self.assertEqual((cpu.m, cpu.ix, cpu.d, cpu.db), (8, 8, ACTOR, 0x86))
        self.assertEqual((cpu.a & 255, cpu.x, cpu.y, cpu.p & FLAGS), (1, 0x40, 0, 0))

    def test_cef3_all_383_visits_keep_the_old_period_and_skip_both_terminals(self):
        # Keep the actual particle allocator and contact dispatch. Intercept
        # only palette service entry, which preserves P. Exercise both an
        # empty pool filling over time and a completely occupied pool.
        for full in (False, True):
            cpu = self.probe()
            cpu.put(ACTOR, 1)
            cpu.put(ACTOR + 2, 8)
            cpu.put(ACTOR + 0x33, 1)
            cpu.put(0x0BDB, 5)
            cpu.put(0x1F7A, 2)
            if full:
                occupy_except(cpu, ())
                for slot in range(ACTOR, 0x1228, 0x40):
                    cpu.put(slot, 1)
            cpu.run(0x87CD24)
            self.assertEqual(read_bytes(cpu, ACTOR + 0x37, 4), (8, 8, 0, 3))
            for phase, count in ((4, 255), (6, 128)):
                events = []

                def request(c):
                    self.assertEqual((c.m, c.ix, c.p & C), (16, 16, 0))
                    events.append((visit, c.y, *read_bytes(c, ACTOR + 0x37, 4)))

                for visit in range(1, count + 1):
                    self.assertEqual(cpu.byte(ACTOR + 3), phase)
                    cpu.p = (cpu.p & ~M) | C  # Word A and hostile incoming carry.
                    cpu.run(0x87CB3B, stop=(0x87CB58,), hooks={0x828011: request}, limit=3000)
                    self.assertEqual(0x87CEF3 in cpu.trace, visit != count)
                    self.assertEqual(0x87CECD in cpu.trace, phase == 4 and visit == 235)
                if phase == 4:
                    self.assertEqual(len(events), 163)
                    self.assertEqual(events[:5], [(8, 0x162, 8, 8, 1, 2), (16, 0x164, 8, 8, 2, 1),
                                                 (24, 0x166, 8, 7, 3, 3), (32, 0x160, 7, 7, 0, 2),
                                                 (39, 0x162, 7, 7, 1, 1)])
                    self.assertEqual(events[-1], (254, 0x166, 1, 1, 3, 2))
                    self.assertEqual(cpu.byte(ACTOR + 0x4A), 0 if full else 0x4E)
                else:
                    self.assertEqual(len(events), 26 + 2)
                    self.assertEqual([row[:2] for row in events[:4]], [(1, 0x160), (2, 0x162), (3, 0x164), (5, 0x166)])
                    self.assertEqual(events[-3:], [(124, 0x162, 8, 8, 1, 3), (128, 0x160, 5, 8, 1, 3),
                                                  (128, 0x105, 5, 8, 1, 3)])
                    self.assertEqual(read_bytes(cpu, ACTOR + 0x33, 4), (30, 1, 7, 1))
                    self.assertEqual(cpu.byte(ACTOR + 3), 8)

    def test_cef3_restore_carry_comes_from_the_descriptor_not_the_marker(self):
        for marker in range(16):
            cpu = self.probe(m=16, p=C)
            cpu.put(ACTOR + 2, 0x0608, 2)
            cpu.put(ACTOR + 0x0F, marker)
            cpu.put(ACTOR + 0x33, 1)
            cpu.put(ACTOR + 0x35, 8)
            cpu.put(0x0BDB, 7)
            cpu.put(0x0BCF, 1)
            cpu.put(0x0BC8, 0xD32A, 2)
            selectors = []
            hook = {0x828011: lambda c: selectors.append((c.y, c.p & C))}
            cpu.run(0x87CB3B, stop=(0x87CB58,), hooks=hook, limit=3000)
            self.assertEqual(cpu.word(ACTOR + 0x20), 0xD32A + marker)
            self.assertEqual(selectors, [(0x160, 0), (0x107, 0)])
            # Bypassing the descriptor update exposes the missing CLC.
            cpu.p |= C
            cpu.put(ACTOR + 0x33, 1)
            cpu.run(0x87CD6B, hooks=hook)
            self.assertEqual(selectors[-2:], [(0x160, C), (0x108, 0)])

    def test_9156_grid_and_scene_edges_alias_the_high_bits(self):
        for x, y in [(0, 0), (15, 16), (255, 255), (256, 511), (0x1FFF, 0x1FFF),
                     (0xFFFF, 0xFFFF), (0x2000, 0x4000), (0x0301, 0x921B)]:
            for scene in (0, 0x40, 0x7F, 0x80, 0xFF):
                with self.subTest(x=x, y=y, scene=scene):
                    cpu = self.probe(0, m=16, ix=16, p=FLAGS)
                    cpu.put(0, x, 2)
                    cpu.put(2, y, 2)
                    column = (x // 256) % 32
                    row = (y // 256) % 32
                    inside = 2 * (16 * ((y // 16) % 16) + (x // 16) % 16)
                    expected = (scene * 512 + inside) & 0xFFFF
                    cpu.put(0x7EE800 + row * 32 + column, 0xA500 | scene, 2)
                    cpu.put(0x13, 0xFF)
                    cpu.run(0x849156)
                    self.assertEqual((cpu.a, cpu.x, cpu.y), (expected, expected, scene))
                    self.assertEqual((cpu.d, cpu.m, cpu.ix), (0, 16, 16))
                    self.assertEqual((cpu.word(4), cpu.word(6)), (column, inside))
                    self.assertEqual(read_bytes(cpu, 0x10, 4), (0, 0xE8, 0x7E, 0))
                    self.assertEqual(cpu.p & FLAGS, N if expected >= 0x8000 else Z if expected == 0 else 0)

    def test_9156_gulpfer_and_moving_child_use_distinct_y_offsets(self):
        for start, y, expected_y in [(0x82EED9, 15, 0xFFFD), (0x81F19A, 15, 5)]:
            cpu = self.probe()
            cpu.put(ACTOR + 5, 211, 2)
            cpu.put(ACTOR + 8, y, 2)
            cpu.put(0x1F2D, 0x5607, 2)
            terrain(cpu, 211, expected_y, 0x02A1, 0x0E)
            cpu.run(start)
            self.assertIn(0x849156, cpu.trace)
            self.assertEqual((cpu.word(0), cpu.word(2)), (211, expected_y))
            self.assertEqual((cpu.d, cpu.a, cpu.m, cpu.ix), (ACTOR, 0x0E, 8, 8))
            self.assertEqual(cpu.p & Z, 0)

    def test_9156_scanner_uses_the_low_material_byte_after_real_contact(self):
        for material, end in ((0x34, 0x83BE9B), (0x33, 0x83BEBF)):
            cpu = self.probe(ix=16, x=0x1228)
            for slot, desc in [(ACTOR, 0xCAA6), (cpu.x, 0xBE1D)]:
                cpu.put(slot + 0x20, desc, 2)
                cpu.put(slot + 5, 1472, 2)
                cpu.put(slot + 8, 608, 2)
            cpu.put(ACTOR + 0x34, cpu.x, 2)
            terrain(cpu, 1472, 608, 0x0207, material)
            cpu.run(0x83BE72, stop=(0x83BE9B, 0x83BEBF))
            self.assertIn(0x84A544, cpu.trace)
            self.assertIn(0x849156, cpu.trace)
            self.assertEqual((cpu.pc, cpu.d, cpu.a, cpu.x, cpu.y), (end, ACTOR, 0x7700 | material, 0x1228, 0x0207))
            self.assertEqual((cpu.m, cpu.ix), (8, 16))

    def test_9156_row_reads_fifteen_cells_across_a_scene_boundary(self):
        cpu = self.probe(0x1E08, m=16, ix=16)
        cpu.put(cpu.d + 0x25, 0xF0, 2)
        cpu.put(cpu.d + 0x27, 0xE0, 2)
        cpu.put(cpu.d + 0x29, 0xFF03, 2)  # Only the low byte contributes.
        cpu.put(0x7EE820, 0x0402, 2)
        cpu.put(0x7EF0E6, 0xBEEF, 2)
        for i in range(15):
            cpu.put(0x7E243E if i == 0 else 0x7E2820 + 2 * (i - 1), 0x8000 + i, 2)
        cpu.run(0x8488F9)
        self.assertEqual(cpu.trace.count(0x849156), 15)
        self.assertEqual([cpu.word(0x7EF0C8 + 2 * i) for i in range(15)], list(range(0x8000, 0x800F)))
        self.assertEqual((cpu.word(0x7EF0E6), cpu.word(cpu.d + 0x23)), (0xBEEF, 28))
        self.assertEqual((cpu.a, cpu.x, cpu.y, cpu.p & C), (0x800E, 0x83A, 4, C))

    def test_a041_setter_and_sigma_handshake_preserve_the_callers_direct_page(self):
        cpu = self.probe(x=7, y=8, a=0x7700, p=FLAGS)
        cpu.put(PLAYER + 3, 8)
        cpu.run(0x84A041)
        self.assertEqual(cpu.writes, [(0x860BAA, 0x3A), (0x860BAB, 0), (0x860C16, 0x3A)])
        self.assertEqual((cpu.a, cpu.x, cpu.y, cpu.d, cpu.p & FLAGS), (0x773A, 7, 8, ACTOR, C | V))
        cpu.put(0x1F3F, 1)
        cpu.put(PLAYER + 3, 8)
        cpu.run(0x88C570)
        self.assertEqual((cpu.writes, cpu.byte(PLAYER + 3)), ([], 8))
        cpu.put(0x1F3F, 0)
        cpu.run(0x88C570)
        self.assertLess(cpu.trace.index(0x80887F), cpu.trace.index(0x84A041))
        self.assertEqual(cpu.word(0x0B72), 0x03F6)
        self.assertEqual((cpu.word(PLAYER + 2), cpu.word(ACTOR + 1), cpu.byte(ACTOR + 0x33)), (0x3A, 8, 120))

    def test_a041_first_countdown_and_stage_gates(self):
        # Stop at the previous-action and transition service boundaries.
        for timer in (0, 1, 2):
            cpu = self.probe()
            cpu.put(ACTOR + 0x33, timer)
            calls = []
            cpu.run(0x88C42C, hooks={0x848000: lambda c: calls.append(c.a & 255),
                                     0x849FAD: lambda c: calls.append("restore")})
            self.assertEqual(calls, [1, "restore"] if timer == 1 else [])
            self.assertEqual(cpu.byte(ACTOR + 0x33), 60 if timer == 1 else (timer - 1) & 255)
            self.assertEqual(cpu.word(PLAYER + 2), 0x3A if timer == 1 else 0)
        for hp, stage, expected in [(0x80, 12, 0), (0x81, 12, 0x3A), (1, 11, 0x1E)]:
            cpu = self.probe()
            cpu.put(0x0BCF, hp)
            cpu.put(0x1F7A, stage)
            cpu.run(0x84A751, stop=(0x84A76D,), hooks={0x849FAD: lambda c: None})
            self.assertEqual(cpu.byte(PLAYER + 2), expected)

    def test_a041_supported_player_chooses_direction_before_tolerance(self):
        for relative in (-1, 0, 46, 47, 48, 49, 50, 51):
            cpu = self.probe(PLAYER)
            cpu.run(0x84A041)
            selectors = []
            hooks = {0x848F07: lambda c: selectors.append(c.a & 255), 0x848EEA: lambda c: None}
            cpu.put(PLAYER + 0x5E, 4)
            cpu.put(PLAYER + 0x2F, 8)
            cpu.put(0x1E4D, 512, 2)
            initial = ((512 + relative) << 8) + 200
            cpu.put(PLAYER + 4, initial, 3)
            for step in (4, 6):
                cpu.run(0x81829C, hooks=hooks)
                self.assertEqual((cpu.byte(PLAYER + 3), position(cpu, PLAYER + 4)), (step, initial))
            speed = 376 if 0 <= relative < 48 else -376
            self.assertEqual(cpu.word(PLAYER + 0x1A), speed & 0xFFFF)
            self.assertEqual((cpu.byte(PLAYER + 0x2F), cpu.byte(PLAYER + 0x69)), (0, 64 if speed > 0 else 0))
            accepted = abs(relative - 48) <= 1
            cpu.run(0x81829C, hooks=hooks)
            self.assertEqual(cpu.byte(PLAYER + 3), 8 if accepted else 6)
            self.assertEqual(position(cpu, PLAYER + 4), initial if accepted else initial + speed)
            self.assertEqual(selectors, [0x2B, 0x22] if accepted else [0x2B])
            if accepted:
                self.assertEqual(cpu.byte(PLAYER + 0x69), 64)
                cpu.run(0x81829C, hooks=hooks)
                self.assertEqual((cpu.pc, cpu.writes), (0x8193A7, []))
                self.assertEqual(cpu.word(PLAYER + 0x1A), speed & 0xFFFF)

    def test_a041_air_path_integrates_until_support_and_holds_the_fraction(self):
        cpu = self.probe(PLAYER)
        cpu.run(0x84A041)
        cpu.put(PLAYER + 4, 0x22EC8, 3)
        cpu.put(PLAYER + 7, 0x0FF0, 3)
        cpu.put(0x1E4D, 512, 2)
        selectors = []
        hooks = {0x848F07: lambda c: selectors.append(c.a & 255), 0x848EEA: lambda c: None}
        for support, step in ((0, 2), (0, 2), (4, 4), (4, 6), (4, 6), (4, 8)):
            cpu.put(PLAYER + 0x5E, support)
            cpu.run(0x81829C, hooks=hooks)
            self.assertEqual(cpu.byte(PLAYER + 3), step)
        self.assertEqual(selectors, [0x28, 0x2B, 0x22])
        self.assertEqual((position(cpu, PLAYER + 4), position(cpu, PLAYER + 7)), (0x23040, 0x1030))
        self.assertEqual((cpu.word(PLAYER + 0x1C), cpu.byte(PLAYER + 0x1E)), (0xFFC0, 64))

    def test_cbb2_idle_and_health_difference_are_separate_steps(self):
        cpu = self.probe(a=0xBEEF, x=42, y=99, p=V | N | C)
        cpu.run(0x83CBB2)
        self.assertEqual((cpu.a, cpu.x, cpu.y, cpu.p & FLAGS, cpu.writes), (0xBEEF, 0, 99, V | C | Z, []))
        for old, current, delta in [(10, 0x89, 1), (10, 3, 7), (10, 2, 8), (2, 3, 255),
                                    (0x81, 1, 128), (0xAF, 0x30, 127), (5, 5, 0)]:
            for side in (0, 0x40):
                cpu = self.probe(a=0xABCD, y=70)
                cpu.put(ACTOR + 0x32, 2)
                cpu.put(ACTOR + 0x31, 4)
                cpu.put(ACTOR + 0x3A, side)
                cpu.put(ACTOR + 0x3B, old)
                cpu.put(ACTOR + 0x27, current)
                cpu.run(0x83CBB2)
                impulse = (min(7, delta) * (-256 if side else 256)) & 0xFFFF
                self.assertEqual((cpu.a, cpu.word(ACTOR + 0x36)), (impulse, impulse))
                self.assertEqual((cpu.x, cpu.y, cpu.m, cpu.ix), (2, 70, 8, 8))
                self.assertEqual(read_bytes(cpu, ACTOR + 0x31, 2), (0, 4))
                self.assertEqual(cpu.p & (V | C), (V if side else 0) | (C if delta >= 8 else 0))
                self.assertEqual(read_bytes(cpu, ACTOR + 4, 6), (0,) * 6)
                if delta == 0:
                    cpu.run(0x83CBB2)
                    self.assertEqual(cpu.word(ACTOR + 0x36), 64 if side else 0xFFC0)
                    self.assertEqual(cpu.byte(ACTOR + 0x32), 4)

    def test_cbb2_three_post_action_callers_arm_before_any_displacement(self):
        for start, stop, result in [(0x83C670, 0x83C6C8, 1), (0x83CFBD, 0x83D02E, 0xFF),
                                    (0x83E86F, 0x83E8B8, 0xFF)]:
            cpu = self.probe()
            cpu.put(ACTOR + 0x10, 0x40)
            cpu.put(ACTOR + 0x27, 0xFE)
            cpu.put(ACTOR + 0x3C, 3)
            cpu.put(0x1F1B, 0x40)

            def weapon_scan(c):
                # Only the external result and HP write are supplied here.
                c.put(ACTOR + 0x27, 0xFD if result == 1 else 0)
                c.a = result
                c.p = (c.p & ~(N | Z)) | (result & N)

            cpu.run(start, stop=(stop,), hooks={0x849B43: weapon_scan})
            self.assertIn(0x83CBB2, cpu.trace)
            self.assertEqual(cpu.byte(ACTOR + 0x32), 4)
            self.assertEqual(cpu.byte(ACTOR + 0x3B), 126 if result == 1 else 174)
            self.assertEqual(cpu.word(ACTOR + 0x36), 0xFF00 if result == 1 else 0xF900)
            timer, expected = (0x35, 5) if result == 1 else (0x3C, 2)
            self.assertEqual(cpu.byte(ACTOR + timer), expected)
            self.assertEqual(read_bytes(cpu, ACTOR + 4, 6), (0,) * 6)

    def test_cbb2_velocity_swap_and_equality_at_the_final_64(self):
        for sign, side in [(1, 0), (-1, 0x40)]:
            cpu = self.probe()
            cpu.put(ACTOR + 0x32, 4)
            cpu.put(ACTOR + 0x36, sign * 256, 2)
            cpu.put(ACTOR + 0x3A, side)
            cpu.put(ACTOR + 0x1A, 0x1234, 2)
            cpu.put(ACTOR + 0x1C, 0xFEDC, 2)
            cpu.put(ACTOR + 0x1E, 0xBAAC, 2)
            x, y = 0x10080, 0x1FFF0
            cpu.put(ACTOR + 4, x, 3)
            cpu.put(ACTOR + 7, y, 3)
            for magnitude in (192, 128, 64, 0):
                cpu.run(0x83CBB2)
                x += magnitude * sign
                y += 64
                self.assertEqual((position(cpu, ACTOR + 4), position(cpu, ACTOR + 7)), (x, y))
                self.assertEqual((cpu.word(ACTOR + 0x1A), cpu.word(ACTOR + 0x1C)), (0x1234, 0xFEDC))
                self.assertEqual((cpu.word(ACTOR + 0x1E), cpu.word(ACTOR + 0x38)), (64, 0xFEDC))
                self.assertEqual(cpu.word(ACTOR + 0x36), (sign * magnitude) & 0xFFFF)
                self.assertEqual(cpu.byte(ACTOR + 0x32), 4 if magnitude >= 64 else 0)
                self.assertEqual(cpu.byte(ACTOR + 0x33), side)
                self.assertEqual((cpu.a, cpu.x, cpu.m, cpu.ix), (64, 0x34, 8, 8))
                self.assertEqual(cpu.p & FLAGS, (C if magnitude else 0) | (V if side else 0))

    def test_cbb2_floor_gates_dust_but_never_the_vertical_step(self):
        for floor, phase, budget, full, mud, emitted in [
            (0, 0, 0, False, False, 0), (4, 0, 3, False, False, 1), (4, 3, 3, False, False, 0),
            (4, 4, 4, False, False, 0), (4, 4, 0, True, False, 0), (4, 4, 0, False, True, 0)
        ]:
            cpu = self.probe()
            cpu.put(ACTOR + 0x32, 4)
            cpu.put(ACTOR + 0x36, 256, 2)
            cpu.put(ACTOR + 0x2B, floor)
            cpu.put(ACTOR + 0x31, budget)
            cpu.put(0x0B9C, phase)
            if full:
                occupy_except(cpu, ())
            terrain(cpu, 0, 34, 0x0200, 0x11 if mud else 0)
            cpu.run(0x83CBB2)
            self.assertEqual(0x83CDB3 in cpu.trace, bool(floor))
            self.assertEqual(cpu.byte(ACTOR + 0x31), budget + emitted)
            self.assertEqual(cpu.word(SLOTS[0] + 10), 9 if emitted else 0)
            self.assertEqual((position(cpu, ACTOR + 4), position(cpu, ACTOR + 7)), (192, 64))

    def test_cc52_and_ccbd_speed_tables_match_the_pinned_engine_metadata(self):
        source = asm.ROOT / "XSharp.Objects.X1/Assets/Objects/RideArmor.control.json"
        data = json.loads(source.read_text(encoding="utf-8-sig"))
        self.assertEqual(data["RomSha1"].lower(), asm.REVISIONS["X1"])
        for base, key in [(0x86CF51, "DebrisX"), (0x86CF59, "DebrisY"), (0x86CF61, "ChipX"), (0x86CF69, "ChipY")]:
            values = [int.from_bytes(asm.read(self.rom, base + offset, 2), "little", signed=True)
                      for offset in (0, 2, 4, 6)]
            self.assertEqual(values, data[key])
        for i, selector in enumerate([*range(0x0E, 0x18), 0x1C, 0x1D]):
            self.assertEqual(tuple(asm.read(self.rom, 0x86E045 + i * 4, 4)), (0x49, 0x4F, selector, 2))

    def test_cc52_soldier_includes_the_halves_and_vehicle_skips_them(self):
        for d, start, count, seed in [(ACTOR, 0x83CAAB, 20, 0xF6EF), (VEHICLE, 0x838878, 18, 0xC6AB)]:
            cpu = self.probe(d, p=C | V)
            cpu.put(d + 0x10, 0x40)
            cpu.put(d + 0x11, 9)
            cpu.put(d + 0x33, 0x40)
            cpu.put(d + 5, 100, 2)
            cpu.put(d + 8, 180, 2)
            cpu.put(0x0BA6, 0x1234, 2)
            for slot in SLOTS:
                cpu.put(slot + 4, 0xA5)
                cpu.put(slot + 7, 0x5A)
                cpu.put(slot + 0x0C, 99, 2)
            cpu.run(start, limit=4000)
            self.assertEqual(cpu.trace.count(0x83CC46), int(d == ACTOR))
            self.assertEqual((cpu.trace.count(0x849086), cpu.word(0x0BA6)), (count * 2, seed))
            self.assertEqual((cpu.byte(0x0B72), cpu.byte(0x0BA3)), (0x21, 2))
            self.assertEqual((cpu.m, cpu.ix, cpu.d, cpu.y, cpu.p & FLAGS), (8, 8, d, 255, N))
            self.assertEqual(cpu.byte(d + (0x34 if d == ACTOR else 0x2C)), 30)
            types = [*range(8, count), 17, 16, 15, 14, 17, 16, 15, 14]
            for i, subtype in enumerate(types):
                slot = SLOTS[i]
                chip = i >= count - 8
                self.assertEqual((cpu.word(slot), cpu.word(slot + 10)), (1, 0x2B | subtype << 8))
                self.assertEqual((cpu.byte(slot + 0x11), cpu.word(slot + 0x0C)), (9, 99) if chip else (0x70, 0))
                self.assertEqual(read_bytes(cpu, slot + 4, 6), (0xA5, 100, 0, 0x5A, 180, 0))
                self.assertEqual(cpu.word(slot + 0x1E), 48)
            self.assertEqual(cpu.word(SLOTS[count]), 0)
            self.assertEqual((cpu.word(SLOTS[0] + 0x1A), cpu.word(SLOTS[0] + 0x1C)), (256, 384))

    def test_cc52_pool_pressure_preserves_previous_children_and_command(self):
        for free_count in (0, 1, 9, 10, 11, 12, 13):
            cpu = self.probe()
            free = SLOTS[-free_count:] if free_count else ()
            occupy_except(cpu, free)
            cpu.put(0x0BA6, 0x1234, 2)
            cpu.run(0x83CABD, limit=5000)
            self.assertEqual((cpu.trace.count(0x849086), cpu.trace.count(0x8088A2)), (free_count * 2, 1))
            self.assertLess(cpu.trace.index(0x8088A2), cpu.trace.index(0x8282D3))
            self.assertEqual(cpu.trace.count(0x8282D3), free_count + 1 + (free_count < 10) + (free_count < 12))
            self.assertEqual([cpu.byte(s + 11) for s in free], [*range(8, 20), 17][:free_count])
            self.assertEqual((cpu.x, cpu.y, cpu.a & 255, cpu.p & FLAGS), (8, 7 - max(0, free_count - 12), 1, C))

    def test_ccbd_reused_slot_bounces_once_on_a_strict_unsigned_crossing(self):
        for threshold, bounced in [(0, False), (99, True), (100, False), (0xFFFF, False)]:
            slot = SLOTS[0]
            cpu = self.probe(slot)
            cpu.put(slot, 0x0101, 2)
            cpu.put(slot + 0x0C, threshold, 2)
            cpu.put(slot + 7, 0x91)
            cpu.run(0x828398)
            self.assertEqual((cpu.word(slot), cpu.word(slot + 0x0C)), (0, threshold))
            cpu.d = ACTOR
            cpu.put(ACTOR + 8, 100, 2)
            cpu.put(0x0BA6, 0x1234, 2)
            cpu.run(0x83CCBD)
            self.assertEqual((cpu.word(slot + 0x1A), cpu.word(slot + 0x1C)), (512, 896))
            self.assertEqual(cpu.word(slot + 0x0C), threshold)
            cpu.d = slot
            cpu.run(0x83F945, stop=(0x848F07,))
            self.assertEqual(cpu.a & 255, 0x17)
            # Simulate the next dispatcher entry in byte mode.
            cpu.p |= X
            cpu.x = cpu.y = 0
            cpu.run(0x83F945, stop=(0x83F9CE,))
            self.assertEqual(cpu.word(slot + 0x0C), 0 if bounced else threshold)
            self.assertEqual((cpu.byte(slot + 7), cpu.word(slot + 8)), (0x91, 99 if bounced else 100))
            self.assertEqual(cpu.word(slot + 0x1C), 0x7E40 if bounced else 896)
            if bounced:
                cpu.put(slot + 8, 101, 2)
                cpu.run(0x83F9B5, stop=(0x83F9CE,))
                self.assertEqual(cpu.word(slot + 8), 101)

    def test_cd41_claim_and_child_initialization_mask_the_flags_in_order(self):
        for free in (SLOTS[0], SLOTS[-1], None):
            cpu = self.probe(y=0xAB, p=FLAGS)
            occupy_except(cpu, (free,))
            cpu.put(ACTOR + 0x11, 0x95)
            cpu.put(ACTOR + 0x33, 0x40)
            cpu.put(ACTOR + 5, 0x1234, 2)
            cpu.put(ACTOR + 8, 0x8000, 2)
            cpu.put(0x7F8349, 0xA9)
            if free:
                cpu.put(free + 4, 0xAB)
                cpu.put(free + 7, 0xCD)
                cpu.put(free + 0x0C, 0xAA55, 2)
            cpu.run(0x83CD41)
            self.assertEqual((cpu.d, cpu.m, cpu.ix, cpu.y), (ACTOR, 8, 8, 0xAB))
            self.assertNotIn(0x849086, cpu.trace)
            if not free:
                self.assertEqual((cpu.x, cpu.a & 255, cpu.p & FLAGS), (8, 1, C))
                self.assertTrue(all(cpu.word(s) == 0x100 for s in SLOTS))
                continue
            self.assertEqual((cpu.x, cpu.a), (free & 255, 0x8000))
            self.assertEqual(cpu.p & FLAGS, N | (V | C if free == SLOTS[0] else 0))
            self.assertEqual((cpu.word(free + 10), cpu.byte(free + 0x11)), (0x0B10, 0xD5))
            self.assertEqual((cpu.byte(free + 4), cpu.byte(free + 7), cpu.word(free + 0x0C)), (0xAB, 0xCD, 0xAA55))
            cpu.d = free
            cpu.run(0x82ED9E, stop=(0x848F07,))
            self.assertEqual((cpu.a & 255, cpu.byte(free + 0x16), cpu.byte(free + 0x11)), (11, 0x4A, 0x59))
            cpu.put(free + 15, 0x80)
            cpu.run(0x82ED9E)
            self.assertIn(0x828398, cpu.trace)
            self.assertEqual(cpu.word(free), 0)

    def test_cd41_boarding_sign_has_priority_over_marker_bit_zero(self):
        for d, start, advance, terminal in [(ACTOR, 0x83C7C2, 0x83C7D1, 0x8386F1),
                                             (VEHICLE, 0x8384EE, 0x838505, 0x8384FE)]:
            for marker in (0, 1, 0x40, 0x41, 0x7F, 0x80, 0x81, 0xFF):
                cpu = self.probe(d)
                cpu.put(d + 15, marker)
                cpu.run(start, stop=(advance, terminal))
                self.assertEqual(cpu.pc, terminal if marker & 128 else advance)
                self.assertEqual(0x83CD41 in cpu.trace, (marker & 0x81) == 1)
                self.assertNotIn(0x83CD6C, cpu.trace)

    def test_cd41_landing_slot_priority_across_all_five_call_pairs(self):
        for start in (0x83CA91, 0x8382F3, 0x83D3AB, 0x83D681, 0x83EC16):
            for free_count in range(4):
                cpu = self.probe(VEHICLE if start == 0x8382F3 else ACTOR)
                occupy_except(cpu, SLOTS[:free_count])
                cpu.put(cpu.d + 5, 100, 2)
                cpu.put(cpu.d + 8, 110, 2)
                cpu.put(0x0BA6, 0x1234, 2)
                terrain(cpu, 100, 144, 2, 0)
                terrain(cpu, 100, 126, 4, 0)
                cpu.run(start, stop=(start + 6,))
                self.assertLess(cpu.trace.index(0x83CD41), cpu.trace.index(0x83CD6C))
                self.assertEqual(cpu.trace.count(0x849086), max(0, free_count - 1))
                self.assertEqual([(cpu.word(s + 10), cpu.word(s + 5), cpu.word(s + 8))
                                  for s in SLOTS if cpu.word(s) == 1],
                                 [(0x0B10, 100, 110), (9, 110, 142), (9, 87, 142)][:free_count])

    def test_cd41_material_11_only_suppresses_dust_and_the_first_match_short_circuits(self):
        for lower, upper, probes in [(0x11, 0, 1), (0, 0x11, 2)]:
            cpu = self.probe()
            cpu.put(ACTOR + 5, 100, 2)
            cpu.put(ACTOR + 8, 110, 2)
            terrain(cpu, 100, 144, 2, lower)
            terrain(cpu, 100, 126, 4, upper)
            cpu.run(0x83CA91, stop=(0x83CA97,))
            self.assertEqual(cpu.trace.count(0x8490A0), probes)
            self.assertEqual((cpu.word(SLOTS[0] + 10), cpu.word(SLOTS[1])), (0x0B10, 0))
            self.assertEqual((cpu.byte(ACTOR + 0x2A), cpu.p & Z), (34 if lower else 16, Z))
            self.assertNotIn(0x849086, cpu.trace)


if __name__ == "__main__":
    unittest.main()
