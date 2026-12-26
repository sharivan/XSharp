"""Bounded USA X1 probes for actor actions in banks 07 and 08. Tests model CPU state and queue metadata only.

Use the verified images as read-only input. No task switching, external audio
processing, interrupt scheduling or hardware rendering is performed.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, M, N, V, X, Z, Probe


def ignore(cpu):
    """Hook a dependency outside the reviewed contract."""


def values(cpu, addr, count):
    return tuple(cpu.byte(addr + i) for i in range(count))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for the X1 USA cases")
class X1Banks07And08(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rom = asm.load_game("X1")

    def probe(self, **registers):
        return Probe(self.rom, db=0x86, **registers)

    def test_8000_editor_inserts_one_cursor_between_figures_and_digits(self):
        for editing in (False, True):
            cpu = self.probe(d=0x1E48)
            cpu.put(0x1E48, 0x401, 2)
            cpu.put(0x1E4C, 3)
            cpu.put(0x1E4F, 3)
            cpu.put(0xA8, 0x10)
            if editing:
                cpu.run(0x80EEA8, stop=(0x80EEBF,), limit=5000)
            else:
                cpu.run(0x80EFD4, stop=(0x80EFF1,), limit=5000)
                self.assertEqual(cpu.byte(0x1E49), 6)
            expected = list(range(0x1628, 0x1868, 48)) + ([0xE68] if editing else []) + list(range(0x1928, 0x1AA8, 32))
            self.assertEqual((cpu.d, cpu.db, cpu.byte(0xE8)), (0, 0x86, len(expected)))
            self.assertEqual([cpu.word(0x960 + 2 * i) for i in range(len(expected))], expected)

    def test_8000_display_selectors_all_cells_warm_positions_and_queue_limit(self):
        for digit in range(8):
            cpu = self.probe(d=0x1E48, p=C | V | Z)
            for cell in range(12):
                cpu.put(0x1E60 + cell, digit)
            cpu.run(0x80F2FF)
            for cell in range(12):
                index = cpu.byte(0x1E54 + cell)
                self.assertLess(index, 8)
                self.assertEqual(cpu.byte(0x86BD6F + 8 * cell + index), digit)
            cpu.put(0xE8, 31)
            status = cpu.p
            cpu.run(0x878000, limit=2500)
            self.assertEqual((cpu.a, cpu.d, cpu.db, cpu.p, cpu.s), (0x1AA8, 0x1E48, 0x86, status, 0x1FF))
            self.assertEqual((cpu.byte(0xE8), cpu.word(0x99E)), (32, 0x1928))
            self.assertEqual(cpu.trace.count(0x8280B4), 12)
            for cell in range(12):
                addr = 0x1928 + cell * 32
                self.assertEqual((cpu.byte(addr + 1), cpu.byte(addr + 11), cpu.byte(addr + 22)), (1, cell, 0x55))
                self.assertEqual((cpu.word(addr + 5), cpu.word(addr + 8)), (53 + 48 * (cell % 4), 34 + 48 * (cell // 4)))
                self.assertEqual(cpu.byte(addr + 17), 0x32 if digit in (0, 4, 5, 7) else 0x30)
                self.assertEqual((cpu.word(addr + 20), cpu.byte(addr + 19)), (0xC96F + 5 * digit, 8))
            cpu.put(0x192D, 17)
            cpu.put(0x193B, 2)
            cpu.run(0x878000, limit=2500)
            self.assertEqual((cpu.word(0x192D), cpu.byte(0x193B)), (17, 8))
            self.assertNotIn(0x878020, cpu.trace)

    def test_8000_cursor_wrap_priority_and_duration_on_row_change(self):
        cpu = self.probe(d=0x1E48)
        for directions, row, col, x, y, selector, duration in (
            (15, 3, 3, 48, 171, 8, 5),
            (5, 0, 0, 56, 38, 9, 5),
            (5, 1, 1, 104, 86, 9, 4),
            (5, 2, 2, 152, 134, 9, 3),
            (4, 3, 2, 48, 171, 8, 5),
            (1, 3, 3, 48, 171, 8, 4),
        ):
            cpu.put(0xAC, directions)
            cpu.run(0x80EF4A, stop=(0x80EF64,))
            self.assertEqual((cpu.byte(0x1E4F), cpu.byte(0x1E4C)), (row, col))
            cpu.run(0x87807E)
            self.assertEqual((cpu.d, cpu.byte(0xE6F), cpu.byte(0xE6C)), (0x1E48, row, col))
            self.assertEqual((cpu.word(0xE6D), cpu.word(0xE70)), (x, y))
            self.assertEqual((cpu.byte(0xE73), cpu.byte(0xE7B)), (selector, duration))

    def test_813b_initialization_reverses_logical_positions_in_rng_order(self):
        for caller_d in (0, 0x1E48):
            cpu = self.probe(d=caller_d, p=N | V | C)
            status = cpu.p
            cpu.put(0xBA6, 0x76FF, 2)
            cpu.run(0x87813B, limit=2500)
            self.assertEqual((cpu.a, cpu.y, cpu.d, cpu.p, cpu.s), (0x1868, 255, caller_d, status, 0x1FF))
            self.assertEqual((cpu.word(0xBA6), cpu.trace.count(0x849086)), (0x3B1E, 12))
            for index in range(12):
                slot = 0x1628 + 48 * (11 - index)
                self.assertEqual((cpu.byte(slot + 1), cpu.byte(slot + 11), cpu.byte(slot + 22)), (2, index, 0x4D))
                self.assertEqual((cpu.word(slot + 5), cpu.word(slot + 8)), (60 + 48 * (index % 4), 55 + 48 * (index // 4)))
                self.assertEqual(cpu.byte(slot + 17), 0x78 if index in (1, 2, 3, 4, 5, 6, 7, 11) else 0x38)

    def test_813b_match_short_circuits_rng_and_nonmatches_require_both_draws(self):
        for seed, selected, draws, phase in ((1, False, 1, 2), (0x3A, False, 2, 2),
                                             (0x234, False, 2, 4), (1, True, 0, 4)):
            cpu = self.probe(d=0x1628, y=7)
            cpu.run(0x87815C)
            cpu.put(0x1E4C, 3)
            cpu.put(0x1E4F, 1 if selected else 3)
            cpu.put(0xBA6, seed, 2)
            cpu.run(0x87815C)
            self.assertEqual(cpu.trace.count(0x849086), draws)
            self.assertEqual((cpu.byte(cpu.d + 1), cpu.byte(cpu.d + 19)), (phase, 4 if phase == 4 else 18))

    def test_813b_selection_at_marker_and_hold_release(self):
        for enter in (None, 28, 29):
            cpu = self.probe(d=0x1628, y=0)
            cpu.run(0x87815C)
            cpu.put(0xBA6, 0x234, 2)
            for visit in range(1, 51 if enter == 28 else 41):
                cpu.put(0xE8, 0)
                cpu.put(0x1E4C, 0 if enter and enter <= visit < 38 else 1)
                cpu.run(0x87815C)
                if visit < 28:
                    expected = 4
                elif enter == 28 and visit < 38:
                    expected = 6
                elif visit < (50 if enter == 28 else 40):
                    expected = 8
                else:
                    expected = 2
                self.assertEqual(cpu.byte(cpu.d + 1), expected)
                self.assertEqual(cpu.trace.count(0x849086), 2 if visit == 1 else 0)
                if visit == 28:
                    self.assertEqual(cpu.word(cpu.d + 20), 0xC54E if enter == 28 else 0xC55C)

    def test_813b_held_confirmation_masks_and_phase_six_deactivation(self):
        for bit in range(16):
            cpu = self.probe(d=0x1E48)
            cpu.put(cpu.d, 0x401, 2)
            cpu.put(0xA7, 1 << bit, 2)
            cpu.run(0x80F074)
            self.assertEqual(cpu.byte(cpu.d + 1), 6 if (1 << bit) & 0xD0C0 else 4)
        cpu = self.probe(d=0x1E48)
        cpu.put(cpu.d, 0x601, 2)
        cpu.run(0x80F087, hooks={0x808873: ignore, 0x808995: ignore, 0x808100: ignore})
        self.assertEqual((cpu.d, cpu.word(0x1E48), cpu.byte(0xA2)), (0x1E48, 0, 7))

    def factory(self, variant=0, phase=4):
        cpu = self.probe(d=0xE68)
        for offset, value in ((0, 1), (5, 128), (8, 112), (10, 42), (11, variant), (14, 0x81)):
            cpu.put(cpu.d + offset, value)
        cpu.put(0xBAD, 128, 2)
        cpu.put(0xBB0, 100, 2)
        cpu.run(0x879B70, stop=(0x879B75,))
        self.assertEqual(cpu.byte(cpu.d + 22), 0x45 if variant else 0x42)
        cpu.put(cpu.d + 1, phase)
        return cpu

    def factory_visit(self, cpu, response=1):
        cpu.run(0x879B70, stop=(0x879B75,), hooks={0x8491BE: lambda p: p.put(p.d + 46, response)}, limit=3000)

    def test_9d6a_and_9e43_carry_integer_deltas_only_after_mask(self):
        for entry in (0x879D6A, 0x879E43, 0x879E3F):
            for latch in (0, 0x80, 1, 2, 0x40, 0x81, 0xFF):
                cpu = self.probe(d=0xE68, p=C | V)
                cpu.put(0xBAC, 123)
                cpu.put(0xBAD, 1, 2)
                cpu.put(0xBAF, 231)
                cpu.put(0xBB0, 0xFFFE, 2)
                cpu.put(cpu.d + 5, 125)
                cpu.put(cpu.d + 8, 115)
                cpu.put(cpu.d + 34, 128)
                cpu.put(cpu.d + 36, 112)
                cpu.put(cpu.d + 44, latch)
                cpu.put(cpu.d + 19, 2)
                cpu.run(entry)
                moved = bool(latch & 127)
                self.assertEqual((cpu.byte(0xBAC), cpu.byte(0xBAF)), (123, 231))
                self.assertEqual((cpu.word(0xBAD), cpu.word(0xBB0)), (0xFFFE, 1) if moved else (1, 0xFFFE))
                self.assertEqual((cpu.a & 255, cpu.p & (N | Z | C | V)), (1 if moved else 0, C | V | (0 if moved else Z)))
                self.assertEqual(cpu.byte(cpu.d + 19), 1 if entry == 0x879E3F else 2)

    def test_9d6a_ordinary_first_landing_then_thirteen_quarter_pixel_steps(self):
        for face in (0, 64):
            cpu = self.factory(phase=8)
            cpu.put(cpu.d + 17, face)
            self.factory_visit(cpu)
            self.assertEqual((cpu.byte(cpu.d + 1), cpu.word(cpu.d + 20)), (4, 0xC0F9))
            for visit in range(1, 54):
                self.factory_visit(cpu)
                self.assertEqual(0x82823E in cpu.trace, 40 <= visit <= 52)
                steps = min(13, max(0, visit - 39))
                self.assertEqual(cpu.word(cpu.d + 4), 128 * 256 + (64 if face else -64) * steps)
            self.assertEqual((cpu.byte(cpu.d + 1), cpu.byte(cpu.d + 55), cpu.byte(cpu.d + 19)), (6, 1, 10))
        for variant, completed in ((1, 0), (0, 1), (1, 1)):
            cpu = self.factory(variant, phase=8)
            cpu.put(cpu.d + 55, completed)
            self.factory_visit(cpu)
            self.assertEqual(cpu.byte(cpu.d + 1), 6)

    def test_9d6a_surface_lost_special_response_and_exact_marker_override(self):
        for code in (0, 0x32, 0x33, 0x3E, 0x3F):
            for marker in (0, 0x80, 0x82):
                cpu = self.factory()
                cpu.put(cpu.d + 15, marker)
                self.factory_visit(cpu, code)
                special = code in (0x33, 0x3E, 0x3F)
                self.assertEqual(cpu.byte(cpu.d + 1), 2 if code == 0 else 6 if marker == 0x80 else 10 if special else 4)
                self.assertEqual(cpu.byte(cpu.d + 56), int(special))
                self.assertEqual(0x82823E in cpu.trace, code != 0 and marker == 0x82)
                if special:
                    self.assertEqual((cpu.word(cpu.d + 28), cpu.byte(cpu.d + 30), cpu.byte(cpu.d + 51)), (0xFFA0, 16, 7))
                if code == 0:
                    self.assertNotIn(0x849B7E, cpu.trace)
                    self.assertEqual((cpu.word(cpu.d + 26), cpu.word(cpu.d + 28), cpu.byte(cpu.d + 30)), (0, 0xFE80, 48))

    def test_9d6a_descending_phase_reads_scratch_even_on_zero_player_hp(self):
        for vertical, amount, correction in ((0, 0, 0), (0, 1, 1), (0, 3, 3), (0, 4, 3),
                                              (0, 7, 3), (0, 8, 0), (0xFFFF, 3, 0)):
            cpu = self.factory(1, phase=2)
            cpu.put(2, vertical, 2)
            cpu.put(6, amount, 2)
            self.factory_visit(cpu, 0)
            self.assertIn(0x82D7D0, cpu.trace)
            self.assertNotIn(0x849C0E, cpu.trace)
            self.assertEqual(cpu.word(0xBB0), 100 - correction)

    def test_9d6a_special_limited_effect_burst_draws_before_failure_once(self):
        for count in range(4):
            cpu = self.factory()
            cpu.put(cpu.d + 15, 0)
            self.factory_visit(cpu, 0x3E)
            for i, slot in enumerate(range(0x1928, 0x1D08, 32)):
                cpu.put(slot, int(i >= count))
            for visit in range(1, 10):
                y = cpu.word(cpu.d + 8)
                self.factory_visit(cpu)
                attempts = min(count + 1, 3) if visit == 7 else 0
                self.assertEqual((cpu.trace.count(0x849086), cpu.trace.count(0x8282D3)), (attempts, attempts))
                if visit == 7:
                    for i in range(count):
                        slot = 0x1928 + 32 * i
                        self.assertEqual((cpu.word(slot + 10), cpu.word(slot + 5)), (49, 116 + 12 * i))
                        self.assertIn(cpu.word(slot + 8), (y + 8, y + 16))
            self.assertEqual((cpu.byte(cpu.d + 51), cpu.byte(cpu.d + 58)), (1, 1))
            cpu.put(0x1F96, 64)
            self.factory_visit(cpu)
            self.assertEqual(cpu.byte(cpu.d + 59), 1)
            self.assertNotIn(0x8281E8, cpu.trace)

    def test_9e3f_platform_contact_propagates_real_integer_displacement(self):
        for y, carried in ((82, False), (83, True), (89, True), (90, False)):
            cpu = self.factory(1, phase=6)
            cpu.put(cpu.d + 34, 127)
            cpu.put(cpu.d + 36, 110)
            cpu.put(0xBB0, y, 2)
            cpu.put(0xBCF, 16)
            cpu.put(0xBC8, 0xA552, 2)
            self.factory_visit(cpu)
            self.assertEqual(cpu.byte(cpu.d + 44), 0x81 if carried else 0x80)
            self.assertEqual(cpu.word(0xBAD), 129 if carried else 122 if y == 90 else 128)
            self.assertEqual(cpu.byte(0xBD4), 4 if carried else 1 if y == 90 else 0)
            self.assertEqual(0x82C70E in cpu.trace, carried)
            self.assertIn(0x879E3F, cpu.trace)
            self.assertNotIn(0x828358, cpu.trace)

    def test_9e3f_conversion_skips_one_tick_only_and_requires_first_matching_contact(self):
        for variant in (0, 1):
            for other_id, other_phase in ((0x39, 6), (0x39, 4), (0x38, 6)):
                cpu = self.factory(variant, phase=6)
                for slot, kind, phase in ((0xEA8, other_id, other_phase), (0xEE8, 0x39, 6)):
                    cpu.put(slot, 1)
                    cpu.put(slot + 1, phase)
                    cpu.put(slot + 10, kind)
                    cpu.put(slot + 5, 128)
                    cpu.put(slot + 8, 112)
                    cpu.put(slot + 32, 0xCE16, 2)
                self.factory_visit(cpu)
                converted = other_id == 0x39 and other_phase == 6
                self.assertEqual((cpu.byte(cpu.d + 53), cpu.byte(cpu.d + 57)), (int(converted),) * 2)
                self.assertEqual(cpu.trace.count(0x8282D3), 4 if converted else 0)
                self.assertEqual(0x879E3F in cpu.trace, not converted)
                if converted:
                    self.assertEqual(cpu.word(cpu.d + 32), 0xCE34 if variant else 0xCE20)
                    self.assertEqual(cpu.byte(cpu.d + 19), 2)
                    self.factory_visit(cpu)
                    self.assertNotIn(0x849B7E, cpu.trace)
                    self.assertEqual(cpu.byte(cpu.d + 19), 1)
            cpu = self.factory(variant, phase=6)
            self.factory_visit(cpu, 0)
            self.assertIn(0x879E43, cpu.trace)
            self.assertNotIn(0x879E3F, cpu.trace)

    def test_9e3f_facing_latched_on_arming_pool_failure_spends_same_interval(self):
        for old_x in (127, 128):
            for full in (False, True):
                cpu = self.factory(phase=6)
                cpu.put(0xBAD, old_x)
                cpu.put(0x7F8245, 14)
                cpu.put(0x7F8345, 0x37)
                for slot in range(0x1428, 0x1628, 64):
                    cpu.put(slot, 0x100 if full else 0, 2)
                    cpu.put(slot + 4, 9)
                    cpu.put(slot + 7, 17)
                for visit in range(1, 128):
                    if visit == 2:
                        cpu.put(0xBAD, 255 - old_x)
                    self.factory_visit(cpu)
                    self.assertEqual(0x828358 in cpu.trace, visit in (24, 127))
                    self.assertEqual(0x8088A2 in cpu.trace, not full and visit in (24, 127))
                    if visit in (23, 126):
                        self.assertEqual((cpu.byte(cpu.d + 15), cpu.byte(cpu.d + 54)), (128, 1))
                    if visit in (24, 127):
                        self.assertEqual((cpu.byte(cpu.d + 51), cpu.byte(cpu.d + 54)), (80, 0))
                if full:
                    continue
                for slot, direction in ((0x1428, 1 if old_x == 128 else -1), (0x1468, 1 if old_x == 127 else -1)):
                    origin = 128 + direction * 25
                    self.assertEqual((cpu.word(slot), cpu.word(slot + 10)), (1, 0x913))
                    self.assertEqual((cpu.word(slot + 5), cpu.word(slot + 8)), (origin, 108))
                    self.assertEqual((cpu.byte(slot + 4), cpu.byte(slot + 7)), (9, 17))
                    self.assertEqual((cpu.byte(slot + 17), cpu.byte(slot + 24)), (0x31, 14))
                    self.assertEqual((cpu.word(slot + 26), cpu.word(slot + 32)), ((1024 * direction) % 65536, 0xCE3E))
                    cpu.d = slot
                    cpu.run(0x80F853)
                    self.assertEqual((cpu.word(slot + 5), cpu.byte(slot + 57), cpu.word(slot + 20)), (origin, 96, 0xC161))
                    cpu.run(0x80F853)
                    self.assertEqual((cpu.word(slot + 5), cpu.byte(slot + 57)), (origin + 4 * direction, 95))

    def test_c242_player_priority_mask_unsigned_boundaries_and_registers(self):
        for x in (0, 0x14FF, 0x1500, 0x191F, 0x1920, 0xFFFF):
            for old in (0, 0x10, 0x20, 0x30, 0x4F, 0x89, 255):
                cpu = self.probe(d=0xE68, p=V | N | Z | C, y=0x71)
                cpu.put(0xBAD, x, 2)
                cpu.put(0xBB9, old)
                cpu.run(0x87C0D6)
                new = 0x30 if 0x1500 <= x < 0x1920 else 0x20
                attrs = old & 0xCF | new
                self.assertIn(0x87C242, cpu.trace)
                self.assertEqual((cpu.byte(0xBB9), cpu.a & 255, cpu.x, cpu.y), (attrs, attrs, new, 0x71))
                self.assertEqual(cpu.p, M | X | V | (old & N) | (C if x >= 0x1920 else 0))
                self.assertEqual((cpu.byte(0x1F81), cpu.d, cpu.db), (0, 0xE68, 0x86))

    def test_c242_stage_five_contact_path_motion_predecrement_and_handoff(self):
        cpu = self.probe(d=0xE68)
        cpu.put(cpu.d, 1)
        cpu.put(cpu.d + 10, 0x48)
        cpu.put(cpu.d + 5, 5632, 2)
        cpu.put(cpu.d + 8, 208, 2)
        cpu.run(0x87C07A)
        self.assertEqual((cpu.m, cpu.ix, cpu.byte(cpu.d + 22), cpu.word(cpu.d + 32)), (16, 8, 0x29, 0xD29C))
        self.assertEqual((cpu.word(cpu.d + 5), cpu.word(cpu.d + 8)), (0x1840, 352))
        cpu.p |= M
        cpu.put(0xBAD, 0x1840, 2)
        cpu.put(cpu.d + 44, 1)
        cpu.run(0x87C0D6, limit=3000)
        self.assertIn(0x87C242, cpu.trace)
        self.assertEqual((cpu.byte(0x1F81), cpu.byte(0xC0C), cpu.byte(0xBB9), cpu.word(cpu.d + 51)), (2, 2, 48, 352))
        maps, groups = [], []
        hooks = {0x82D7D0: ignore, 0x848000: lambda p: maps.append((visit, p.a & 255)),
                 0x80B087: lambda p: groups.append((visit, p.byte(0x1F08)))}
        for visit in range(1, 412):
            cpu.put(0xE8, 0)
            cpu.put(0x40, 1)
            cpu.run(0x87C07A, hooks=hooks, limit=5000)
            expected_x = 0x1840 - 2 * min(80, max(0, visit - 79))
            expected_y = 352 - min(63, max(0, visit - 16)) - min(68, max(0, visit - 159))
            self.assertEqual((cpu.word(cpu.d + 5), cpu.word(cpu.d + 8)), (expected_x, expected_y))
            self.assertEqual(0x82808F in cpu.trace, expected_y >= 288)
            self.assertEqual(0x87C215 in cpu.trace, visit in (16, 80, 160, 228))
            self.assertEqual(cpu.byte(0xBB9), 32 if visit < 350 else 48)
            self.assertEqual(cpu.byte(0xC0C), 2 if visit < 350 else 0)
            if visit <= 16:
                self.assertEqual(cpu.word(0xBB0), 352 - (0, 5, 9, 13)[min(visit // 4, 3)])
                self.assertEqual(cpu.word(cpu.d + 32), 0xD29C if visit < 16 else 0xD2A0)
            if visit == 16:
                self.assertEqual((cpu.word(0x1E5E), cpu.word(0x1E60)), (0x1760,) * 2)
            if visit == 229:
                self.assertEqual((cpu.word(0x1E68), cpu.word(0x1E6E)), (47, 47))
            self.assertNotIn(0x828321, cpu.trace)
        self.assertEqual(maps, [(290 + i * 6, 10 + i) for i in range(11)])
        self.assertEqual(groups, [(410, 7)])
        self.assertEqual(values(cpu, cpu.d + 1, 3), (2, 4, 8))
        cpu.put(0x40, 0)
        cpu.run(0x87C07A, hooks=hooks)
        self.assertEqual((cpu.byte(cpu.d + 1), cpu.byte(0xEA8), cpu.byte(0xEB2)), (4, 1, 0x52))
        cpu.run(0x87C07A)
        self.assertEqual(cpu.word(cpu.d), 0)

    def test_c242_small_effect_prefix_two_draws_even_for_fixed_positions(self):
        for command in range(10, 21):
            for space in range(9):
                cpu = self.probe(d=0xE68)
                cpu.put(cpu.d + 51, command * 256 + 1, 2)
                cpu.put(0xBA6, 0x5678, 2)
                for i, slot in enumerate(range(0x1928, 0x1D08, 32)):
                    cpu.put(slot, int(i >= space))
                    cpu.put(slot + 4, 9)
                    cpu.put(slot + 7, 17)
                called = []
                cpu.run(0x87C1B2, hooks={0x848000: lambda p: called.append(p.a & 255)}, limit=5000)
                self.assertEqual((called, cpu.byte(0x7F830A)), ([command], 4))
                self.assertEqual(cpu.trace.count(0x849086), 2 * space + min(space, 2))
                self.assertEqual(cpu.trace.count(0x8282D3), space + (space < 4) + (space < 8))
                for i in range(space):
                    slot = 0x1928 + 32 * i
                    base = 0x17E0 + 16 * (command - 10) if i % 2 == 0 else 0x17D0 - 16 * (command - 10)
                    self.assertEqual((cpu.word(slot), cpu.byte(slot + 17)), (1, 48))
                    self.assertEqual((cpu.byte(slot + 4), cpu.byte(slot + 7)), (9, 17))
                    if i < 2:
                        self.assertEqual(cpu.byte(slot + 10), 0x2B)
                        self.assertIn(cpu.byte(slot + 11), range(0xBC, 0xC4))
                    else:
                        self.assertEqual(cpu.word(slot + 10), 0x2010 if i < 4 else 0x1C10)
                    if i in (2, 3):
                        self.assertEqual((cpu.word(slot + 5), cpu.word(slot + 8)), (base, 0xB0))
                    else:
                        self.assertIn(cpu.word(slot + 5) - base, range(16))
                        self.assertIn(cpu.word(slot + 8), range(0x70, 0xF0))

    def test_c242_main_slot_failure_does_not_retry(self):
        cpu = self.probe(d=0xE68)
        for slot in range(0xE68, 0x1228, 64):
            cpu.put(slot, 0x100, 2)
        cpu.run(0x87C1F7)
        self.assertEqual((cpu.byte(cpu.d + 1), cpu.ix), (4, 8))
        self.assertIn(0x828321, cpu.trace)
        cpu.put(0xEA8, 0, 2)
        cpu.run(0x87C07A)
        self.assertNotIn(0x828321, cpu.trace)
        self.assertEqual((cpu.word(cpu.d), cpu.word(0xEA8)), (0, 0))

    def test_c646_fragments_stop_on_first_failed_claim_and_only_chips_draw(self):
        for space in range(9):
            for flags in (0, 0x41):
                cpu = self.probe(d=0xE68)
                cpu.put(cpu.d + 5, 144)
                cpu.put(cpu.d + 8, 104)
                cpu.put(cpu.d + 17, flags)
                cpu.put(0xBA6, 0x4BC1, 2)
                for i, slot in enumerate(range(0x1928, 0x1D08, 32)):
                    cpu.put(slot, 0x100 if i >= space else 0, 2)
                    cpu.put(slot + 4, 254)
                    cpu.put(slot + 7, 33)
                    cpu.put(slot + 12, 555, 2)
                cpu.run(0x87C646)
                self.assertEqual(cpu.trace.count(0x8282D3), min(8, space + 1))
                self.assertEqual(cpu.trace.count(0x849086), max(0, space - 2))
                self.assertEqual((cpu.p & (N | Z | C | V), cpu.ix, cpu.m), (N if space == 8 else C, 8, 8))
                for i in range(space):
                    slot = 0x1928 + 32 * i
                    self.assertEqual((cpu.word(slot), cpu.byte(slot + 10), cpu.word(slot + 12)), (1, 0x2B, 0))
                    self.assertEqual((cpu.word(slot + 5), cpu.word(slot + 8)), (144, 104))
                    self.assertEqual((cpu.byte(slot + 4), cpu.byte(slot + 7)), (254, 33))
                    self.assertEqual(cpu.byte(slot + 17), (flags | (112 if i == 0 else 48)) if i < 2 else 48)
                    self.assertIn(cpu.byte(slot + 11), (187,) if i < 2 else (185, 186))
                if space != 8:
                    self.assertEqual(cpu.word(0x1928 + 32 * space + 12), 555)

    def test_c646_odd_anchor_release_even_when_fragment_pool_is_full(self):
        for anchor in (12, 13):
            for parameter in (0, 128):
                cpu = self.probe(d=0xE68)
                for slot in range(0x1928, 0x1D08, 32):
                    cpu.put(slot, 1)
                cpu.put(cpu.d, 1)
                cpu.put(cpu.d + 1, 4)
                cpu.put(cpu.d + 2, 4)
                cpu.put(cpu.d + 11, parameter)
                cpu.put(cpu.d + 12, 0x2345, 2)
                cpu.put(cpu.d + 55, anchor)
                cpu.put(0x7E2345, 1)
                cpu.put(0xC26, 0x85)
                cpu.run(0x87C387)
                self.assertIn(0x87C646, cpu.trace)
                self.assertEqual((cpu.word(cpu.d), cpu.byte(0xC26)), (0, 0x85 - (anchor & 1)))
                self.assertEqual(cpu.byte(0x7E2345), int(bool(parameter)))

    def test_c646_children_draw_velocities_later_and_take_turns_presenting(self):
        cpu = self.probe(d=0xE68)
        cpu.put(cpu.d + 5, 140)
        cpu.put(cpu.d + 8, 120)
        cpu.put(0xBA6, 0x4BC1, 2)
        cpu.run(0x87C646)
        slots = range(0x1928, 0x1A28, 32)
        for i, slot in enumerate(slots):
            cpu.d = slot
            cpu.run(0x80F522)
            self.assertEqual((cpu.m, cpu.ix, cpu.trace.count(0x849086)), (8, 16, 2))
            self.assertEqual((cpu.byte(slot + 11), cpu.byte(slot + 22), cpu.word(slot + 30)), ((i & 1) * 32, 128, 48))
            self.assertIn(cpu.word(slot + 26), (0xFE00, 0xFF00, 128, 384, 0xFD80, 0xFE80, 256, 512))
            self.assertIn(cpu.word(slot + 28), (768, 1024, 1408, 640, 896, 1152, 1280, 512))
            self.assertEqual((cpu.word(slot + 5), cpu.word(slot + 8)), (140, 120))
            cpu.p |= X
        for tick in (1, 2, 3, 4):
            for i, slot in enumerate(slots):
                cpu.d = slot
                upward = cpu.word(slot + 28)
                cpu.run(0x80F522)
                self.assertEqual(cpu.word(slot + 28), upward - 48)
                self.assertEqual(0x8280B4 in cpu.trace, i % 2 != tick % 2)
                self.assertNotIn(0x849086, cpu.trace)

    def capsule(self, stage, owned=0, space=1):
        cpu = self.probe(d=0xE68)
        cpu.put(cpu.d, 1)
        cpu.put(cpu.d + 10, 0x4D)
        cpu.put(0x1F7A, stage)
        cpu.put(0x1F99, owned)
        for i, slot in enumerate(range(0x1928, 0x1D08, 32)):
            cpu.put(slot, 0x100 if i >= space else 0, 2)
            cpu.put(slot + 4, 99)
            cpu.put(slot + 7, 128)
            cpu.put(slot + 17, 0x75)
        cpu.run(0x87CA7B)
        return cpu

    def test_cf38_one_emergence_attempt_only_for_unowned_rising_capsules(self):
        for stage, mask, x, y in ((2, 4, 1752, 496), (4, 2, 2363, 659), (5, 1, 4040, 721), (8, 8, 2528, 624)):
            owned = self.capsule(stage, mask)
            self.assertNotIn(0x87CF38, owned.trace)
            self.assertEqual(owned.word(owned.d), 0)
            for space in (0, 1):
                cpu = self.capsule(stage, 255 ^ mask, space)
                rising = stage in (2, 5)
                self.assertEqual(cpu.trace.count(0x87CF38), int(rising))
                self.assertEqual((cpu.word(cpu.d + 5), cpu.word(cpu.d + 8)), (x, y))
                self.assertEqual((cpu.byte(cpu.d + 1), cpu.byte(cpu.d + 2)), (2, 0 if rising else 2))
                self.assertEqual((cpu.m, cpu.ix, cpu.d, cpu.db), (8, 8, 0xE68, 0x86))
                if not rising or not space:
                    self.assertEqual((cpu.word(0x1932), cpu.byte(0x1939)), (0, 0x75))
                    continue
                self.assertEqual((cpu.word(0x1932), cpu.word(0x192D), cpu.word(0x1930)), (0x1D10, x, y))
                self.assertEqual((cpu.byte(0x192C), cpu.byte(0x192F), cpu.byte(0x1939)), (99, 128, 0))

    def test_cf38_subtype_1d_uses_broad_gate_then_releases_on_prior_sign(self):
        for dx in (-97, -96, -33, 287, 351, 352):
            cpu = self.capsule(2)
            cpu.d = 0x1928
            cpu.put(0x1E4D, 1752 - dx, 2)
            cpu.put(0x1E50, 496, 2)
            cpu.run(0x80F4A7)
            self.assertEqual((cpu.byte(cpu.d + 22), cpu.byte(cpu.d + 19), cpu.word(cpu.d + 20)), (38, 48, 0xB71D))
            self.assertNotIn(0x82808F, cpu.trace)
            for visit in range(2, 51):
                cpu.put(0xE8, 0)
                cpu.run(0x80F4A7)
                self.assertNotIn(0x8280B4, cpu.trace)
                self.assertEqual(0x82808F in cpu.trace, visit < 50)
                self.assertEqual(cpu.byte(cpu.d + 14), 0x81 if visit < 50 and -96 <= dx < 352 else 0)
                self.assertEqual(cpu.byte(cpu.d), int(visit < 50))
                self.assertEqual(bool(cpu.byte(cpu.d + 15) & 128), visit == 49)

    def test_cf38_actual_material_byte_at_y_plus_44_before_final_motion(self):
        for stage, x, y in ((2, 1752, 496), (5, 4040, 721)):
            for material in (0, 0x33, 0x34, 0x40, 0x80, 0xFF):
                cpu = self.capsule(stage, space=0)
                cpu.put(0xB92, 0x7E5000, 3)
                cpu.put(0x7E5000, material)
                cpu.put(0xB9C, 1)
                cpu.run(0x87CB6A)
                self.assertEqual((cpu.word(0), cpu.word(2), cpu.word(cpu.d + 8)), (x, y + 44, y - 2))
                self.assertEqual(values(cpu, cpu.d + 2, 2), (2, 0) if material < 0x34 else (0, 1))
                self.assertEqual(0x8088A2 in cpu.trace, stage == 2)
                self.assertNotIn(0x8282D3, cpu.trace)
                self.assertEqual((cpu.m, cpu.ix), (8, 8))

    def test_cf38_rise_debris_uses_fixed_base_y_after_motion_and_spends_successes_only(self):
        for stage in (2, 5):
            for clock in (0, 1, 4, 12, 16, 255):
                for space in range(6):
                    cpu = self.capsule(stage, space=space + 1)
                    cpu.put(0xB92, 0x7E5000, 3)
                    cpu.put(0x7E5000, 0x34)
                    cpu.put(0xB9C, 1)
                    cpu.put(0xBA6, 0x6159, 2)
                    cpu.run(0x87CB6A)
                    cpu.put(0xB9C, clock)
                    cpu.run(0x87CB6A)
                    spark = stage == 2 and clock % 4 == 0
                    large = stage == 2 and clock % 16 == 0
                    accepted = min(space, 4 * large + spark)
                    self.assertEqual(cpu.trace.count(0x8282D3), (min(space + 1, 4) if large else 0) + spark)
                    self.assertEqual(cpu.trace.count(0x849086), accepted)
                    self.assertEqual(cpu.ix, 16 if spark else 8)
                    self.assertNotIn(0x8088A2, cpu.trace)
                    self.assertNotIn(0x87CF38, cpu.trace)
                    for i in range(accepted):
                        slot = 0x1948 + 32 * i
                        expected = (0xAD - i) * 256 + 0x2B if large and i < 4 else 0x31
                        self.assertEqual((cpu.word(slot + 10), cpu.word(slot + 8), cpu.byte(slot + 17)), (expected, 448, 48))
                        self.assertIn(cpu.word(slot + 5), range(1736, 1768))

    def test_de3f_freshness_consumption_precedes_marker_and_selector_checks(self):
        for fresh in (False, True):
            for marker in (0, 127, 128, 255):
                for selector in (0, 1, 2, 5, 11):
                    cpu = self.probe(d=0xE68, x=19, y=88)
                    cpu.put(cpu.d + 5, 100, 2)
                    cpu.put(cpu.d + 23, 0x7D | int(fresh) * 128)
                    cpu.put(cpu.d + 15, marker)
                    cpu.put(cpu.d + 56, selector)
                    cpu.put(0xBAD, 110, 2)
                    cpu.put(0xBA3, 30)
                    cpu.run(0x87DE3F)
                    issued = fresh and marker >= 128 and selector in (1, 5)
                    self.assertEqual(0x8088A2 in cpu.trace, issued)
                    self.assertEqual(cpu.byte(0xBA3), 0 if issued else 30)
                    if issued:
                        self.assertEqual(values(cpu, 0xB90, 2), (0x59 if selector == 1 else 0x58, 251))
                    self.assertEqual((cpu.byte(cpu.d + 23), cpu.byte(cpu.d + 15)), (0x7D, marker))
                    self.assertEqual((cpu.x, cpu.y, cpu.d, cpu.db), (19, 88, 0xE68, 0x86))
                    cpu.run(0x87DE3F)
                    self.assertNotIn(0x8088A2, cpu.trace)

    def test_de3f_actual_pose_loops_publish_exactly_once_per_new_signed_row(self):
        for group, selector, command, ticks in ((137, 1, 0x59, [18, 40, 62, 84]),
                                                 (137, 5, 0x58, [26, 58, 90]), (138, 2, 0, [])):
            cpu = self.probe(d=0xE68, a=selector)
            cpu.put(cpu.d + 22, group)
            cpu.put(cpu.d + 56, selector)
            cpu.run(0x848F07)
            cpu.run(0x87DE3F)
            seen = []
            for tick in range(1, 97):
                cpu.run(0x848EEA)
                cpu.run(0x87DE3F)
                if 0x8088A2 in cpu.trace:
                    self.assertEqual(cpu.byte(0xB72 + 2 * len(seen)), command)
                    seen.append(tick)
            self.assertEqual(seen, ticks)

    def test_de3f_entrance_issues_before_landing_combat_replaces_selector_first(self):
        for combat in (False, True):
            cpu = self.probe(d=0xE68)
            cpu.put(cpu.d, 1)
            cpu.put(cpu.d + 10, 0x52)
            cpu.put(0x1F7A, 5)
            for visit in range(60):
                cpu.run(0x80FB61)
                self.assertEqual(cpu.byte(cpu.d + 1), 2 if visit == 59 else 0)
            self.assertEqual(cpu.byte(cpu.d + 22), 137)
            cpu.run(0x80FB61)
            self.assertEqual((cpu.byte(cpu.d + 56), cpu.word(cpu.d + 5)), (5, 208))
            if combat:
                cpu.put(cpu.d + 1, 4)
                cpu.put(cpu.d + 2, 0)
                cpu.put(cpu.d + 3, 2)
            for tick in range(1, 27):
                cpu.put(0xE8, 0)
                cpu.put(cpu.d + 43, 4 if tick == 26 else 0)
                cpu.run(0x80FB61, hooks={0x8491BE: ignore}, stop=(0x87D9AD,))
                self.assertEqual(0x87DE3F in cpu.trace, combat)
                self.assertEqual(0x8088A2 in cpu.trace, tick == 26 and not combat)
            self.assertEqual(cpu.byte(cpu.d + 56), 1 if combat else 11)
            self.assertEqual(cpu.byte(0xBA3), 0 if combat else 2)
            if combat:
                self.assertEqual(cpu.byte(cpu.d + 23) & 128, 0)
            else:
                self.assertEqual((cpu.byte(0xB72), cpu.word(0x1F0E)), (0x58, cpu.d))

    def test_de3f_actor_52_stage_five_admission_bit_and_fortress_override(self):
        for stage, bit, suppressed in ((5, 64, True), (5, 32, False), (10, 64, False)):
            cpu = self.probe(d=0xE68)
            cpu.put(cpu.d, 1)
            cpu.put(cpu.d + 10, 0x52)
            cpu.put(0x1F7A, stage)
            cpu.put(0x1F86 + 2 * stage, bit)
            cpu.run(0x80FB61)
            self.assertEqual((cpu.byte(cpu.d), cpu.byte(0x1F23)), (int(not suppressed), int(suppressed)))
            self.assertEqual(cpu.byte(cpu.d + 52), 0 if suppressed else 59)

    def test_de3f_authored_wind_durations_do_not_drop_the_last_command(self):
        for seed, duration in ((0, 120), (1, 240), (2, 360), (3, 240)):
            cpu = self.probe(d=0xE68)
            cpu.put(cpu.d, 1)
            cpu.put(cpu.d + 1, 4)
            cpu.put(cpu.d + 22, 137)
            cpu.put(0xBA6, seed, 2)
            cpu.run(0x87D9A1, stop=(0x87D9AD,))
            self.assertEqual((cpu.word(cpu.d + 52), cpu.byte(cpu.d + 56)), (duration, 1))
            ticks = []
            for tick in range(1, duration + 1):
                cpu.run(0x87D9A1, stop=(0x87D9AD,))
                if 0x8088A2 in cpu.trace:
                    ticks.append(tick)
            self.assertEqual(ticks, list(range(18, duration, 22)))
            self.assertEqual((cpu.byte(cpu.d + 3), cpu.word(cpu.d + 52), cpu.byte(cpu.d + 56)), (6, 40, 0))

    def chameleon(self, dx, dy):
        cpu = self.probe(d=0xE68)
        cpu.put(cpu.d + 5, 128)
        cpu.put(cpu.d + 8, 96)
        cpu.put(cpu.d + 22, 0x23)
        cpu.put(0xBAD, 128 + dx, 2)
        cpu.put(0xBB0, 96 + dy, 2)
        cpu.put(0xBC8, 0xA552, 2)
        return cpu

    def test_8e4f_mirrored_aim_order_all_inclusive_edges_and_ground_test(self):
        # Player descriptor $86:A552 has center (0, -1) and radii (6, 14).
        air = ((13, 45, -3, 69), (19, 67, -3, 53), (16, 88, -12, 36), (16, 88, -33, 11))
        for lo, hi, top, bottom in (*air, (7, 85, -19, 17)):
            for dx in (0, lo - 1, lo, hi, hi + 1):
                for dy in (top - 1, top, bottom, bottom + 1):
                    for sign in (-1, 1):
                        cpu = self.chameleon(dx * sign, dy)
                        cpu.run(0x888E4F)
                        direction = next((i for i, (a, b, c, d) in enumerate(air, 1) if a <= dx <= b and c <= dy <= d), 0)
                        self.assertEqual((cpu.a & 255, cpu.trace.count(0x849C0E)), (direction, direction or 4))
                        self.assertEqual(cpu.p & (N | Z | C), C if direction else Z)
                        self.assertEqual(cpu.word(cpu.d + 32), 0xC79B + 4 * (direction or 4))
                        self.assertEqual(bool(cpu.byte(cpu.d + 17) & 64), dx * sign >= 0)
                        self.assertEqual((cpu.m, cpu.ix, cpu.d, cpu.db), (8, 8, 0xE68, 0x86))
                        cpu.run(0x888EA4)
                        self.assertEqual(bool(cpu.p & C), 7 <= dx <= 85 and -19 <= dy <= 17)
                        self.assertEqual(cpu.word(cpu.d + 32), 0xC77B)
        cpu = self.chameleon(30, 32)
        cpu.put(0xBC8, 0, 2)
        cpu.run(0x888E4F)
        self.assertEqual((cpu.a & 255, cpu.trace.count(0x849C0E)), (0, 4))

    def chameleon_visit(self, cpu):
        cpu.run(0x88870E, stop=(0x888713,), hooks={0x8491BE: ignore, 0x849B03: ignore}, limit=2000)

    def test_8e4f_first_match_jumps_to_hold_then_retargets_at_32_not_64(self):
        for dx, dy, direction in ((-90, 90, 1), (-60, 40, 2), (-80, 11, 3), (-80, -20, 4)):
            cpu = self.chameleon(29, 32)
            cpu.put(cpu.d + 2, 0x804, 2)
            cpu.put(cpu.d + 47, 1)
            cpu.put(cpu.d + 52, 32)
            cpu.put(cpu.d + 55, 1)
            self.chameleon_visit(cpu)
            self.assertEqual((cpu.byte(cpu.d + 3), cpu.byte(cpu.d + 52), cpu.byte(cpu.d + 57)), (12, 32, 1))
            self.assertIn(0x888AAF, cpu.trace)
            cpu.put(0xBAD, 128 + dx, 2)
            cpu.put(0xBB0, 96 + dy, 2)
            for tick in range(1, 33):
                self.chameleon_visit(cpu)
                self.assertIn(0x888AC0, cpu.trace)
                self.assertNotIn(0x888A44, cpu.trace)
                self.assertEqual(0x888E4F in cpu.trace, tick == 32)
                self.assertEqual(cpu.byte(cpu.d + 52), 32 - tick)
                self.assertEqual(values(cpu, cpu.d + 2, 2), (4, 12) if tick < 32 else (10, 0))
            self.assertEqual((cpu.byte(cpu.d + 57), cpu.byte(cpu.d + 17) & 64), (direction, 0))
            self.chameleon_visit(cpu)
            self.assertEqual(cpu.word(cpu.d + 20), 0xB576 + 35 * (direction - 1))
            self.assertEqual(cpu.byte(cpu.d + 3), 2)

    def test_8e4f_markers_select_actual_contact_shapes_and_third_attempt_skips_aim(self):
        for direction, (dx, dy) in enumerate(((46, -2), (29, 32), (60, 40), (80, 11), (80, -20))):
            cpu = self.chameleon(dx, dy)
            cpu.put(cpu.d + 2, 10)
            cpu.put(cpu.d + 47, int(direction != 0))
            cpu.put(cpu.d + 57, direction)
            self.chameleon_visit(cpu)
            duration = 22 if direction else 56
            for tick in range(1, 3 * duration + 1):
                self.chameleon_visit(cpu)
                phase = (tick - 1) % duration + 1
                active = 8 <= phase <= 13 if direction else 17 <= phase <= 20
                self.assertEqual(0x888C52 in cpu.trace or 0x888C8A in cpu.trace, active)
                if active:
                    offset = 2 * direction - (phase < 10) if direction else 0
                    self.assertEqual(cpu.word(cpu.d + 32), 0xC77B + 4 * offset)
                self.assertEqual((0x888E4F if direction else 0x888EA4) in cpu.trace, tick in (duration, 2 * duration))
                self.assertEqual(0x849086 in cpu.trace, bool(direction) and tick == 3 * duration)
            self.assertEqual(values(cpu, cpu.d + 2, 2), (0, 0))
            self.assertEqual(cpu.byte(cpu.d + 56), 3)

    def test_8e4f_aerial_retry_selects_new_direction_without_mutating_initial_mirror(self):
        for dx, draw in ((-80, 1), (-105, 7), (-105, 8)):
            cpu = self.chameleon(29, 32)
            cpu.put(cpu.d + 2, 10)
            cpu.put(cpu.d + 47, 1)
            cpu.put(cpu.d + 57, 1)
            self.chameleon_visit(cpu)
            cpu.put(0xBAD, 128 + dx, 2)
            cpu.put(0xBB0, 76)
            cpu.put(0xBA6, draw, 2)
            for _ in range(22):
                self.chameleon_visit(cpu)
            self.assertEqual(cpu.byte(cpu.d + 57), 1)
            if dx == -80:
                self.assertEqual((cpu.byte(cpu.d + 2), cpu.word(cpu.d + 20)), (10, 0xB5DF))
                self.assertNotIn(0x849086, cpu.trace)
            else:
                self.assertEqual(cpu.byte(cpu.d + 2), 0 if draw < 8 else 2)
                self.assertIn(0x849086, cpu.trace)

    def test_8ea4_ground_overlap_until_landing_expires_then_jump_has_priority(self):
        for approach in (15, 16):
            cpu = self.chameleon(110, 0)
            cpu.put(cpu.d + 3, 2)
            cpu.put(cpu.d + 43, 4)
            cpu.put(0xBA6, 3, 2)
            self.chameleon_visit(cpu)
            self.assertEqual(cpu.byte(cpu.d + 3), 4)
            for tick in range(1, approach + 1):
                if tick == approach:
                    cpu.put(0xBAD, 174)
                self.chameleon_visit(cpu)
                self.assertEqual(0x888EA4 in cpu.trace, tick < 16)
            self.assertEqual(values(cpu, cpu.d + 2, 2), (10, 0) if approach == 15 else (0, 8))

    def test_8ea4_missed_landing_jump_preserves_gravity_only_for_volley(self):
        for seed, gravity in ((0, 64), (3, 48), (4, 64), (15, 48)):
            for x in (127, 128, 129):
                cpu = self.chameleon(0, 0)
                cpu.put(cpu.d + 5, x)
                cpu.put(cpu.d + 30, gravity)
                cpu.put(0xBA6, seed, 2)
                self.chameleon_visit(cpu)
                volley = seed < 4
                target = (208 if x <= 128 else 48) if volley else (192 if x <= 128 else 64)
                self.assertEqual(cpu.word(cpu.d + 26), (target - x) * 8 & 65535)
                self.assertEqual(cpu.word(cpu.d + 28), 0x740 if volley else 0x593)
                self.assertEqual(cpu.byte(cpu.d + 30), gravity if volley else 48)
                self.assertEqual(bool(cpu.byte(cpu.d + 17) & 64), x <= 128)
                duration = (0x740 // gravity if volley else 0x593 // 48) + 1
                for tick in range(1, duration + 1):
                    self.chameleon_visit(cpu)
                    self.assertEqual(cpu.word(cpu.d + 28), ((0x740 - tick * gravity) if volley else (0x593 - tick * 48)) & 65535)
                self.assertEqual(values(cpu, cpu.d + 2, 2), (0, 10) if volley else (6, 0))
                if volley:
                    for tick in range(1, 13):
                        self.chameleon_visit(cpu)
                        self.assertEqual(values(cpu, cpu.d + 2, 2), (8, 0) if tick == 12 else (0, 10))

    def cart(self, vx=256, x=128, y=96, slots=31):
        cpu = self.probe(d=0xE68)
        cpu.put(cpu.d, 1)
        cpu.put(cpu.d + 10, 0x2B)
        cpu.put(cpu.d + 5, x, 2)
        cpu.put(cpu.d + 8, y, 2)
        cpu.run(0x8897BA)
        cpu.put(cpu.d + 26, vx & 65535, 2)
        cpu.put(0xBA6, 0x9D0A, 2)
        for i, slot in enumerate(range(0x1928, 0x1D08, 32)):
            cpu.put(slot, 0x100 if i >= slots else 0, 2)
            cpu.put(slot + 4, 12)
            cpu.put(slot + 7, 11)
        return cpu

    def test_9aad_unconditional_three_word_erase_crosses_scene_and_precedes_each_refresh(self):
        for vx in (0, 0x0500, -1, -0x0500):
            for side in (1, 2, 3):
                cpu = self.cart(vx, x=240, y=256)
                cpu.put(cpu.d + 43, side)
                cpu.put(cpu.d + 45, 0x3C)
                cpu.put(0x1E50, 128, 2)
                cpu.put(0xB95, 0x7E3000, 3)
                addresses = []
                for i, y in enumerate((272, 256, 240)):
                    x = 240 + (27 if vx >= 0 else -27)
                    scene = 1 + (x >> 8) + 2 * (y >> 8)
                    cpu.put(0x7EE800 + (x >> 8) + 32 * (y >> 8), scene)
                    addr = 0x7E2000 + scene * 512 + (y & 240) * 2 + (x & 240) // 8
                    addresses.append(addr)
                    cpu.put(addr, 0x0101 + i, 2)
                    cpu.put(addr + 2, 0x0F0F, 2)
                cpu.run(0x889A67, limit=3000)
                self.assertEqual([pc for pc in cpu.trace if pc in (0x849111, 0x80B8D7)], [0x849111, 0x80B8D7] * 3)
                writes = [(addr, v) for addr, v in cpu.writes if 0x7E2000 <= addr < 0x7E3000]
                self.assertEqual(writes, [(a + i, 0) for a in addresses for i in range(2)])
                self.assertEqual([cpu.word(addr + 2) for addr in addresses], [0x0F0F] * 3)
                self.assertEqual((cpu.word(cpu.d + 57), cpu.word(0xA5)), (0xFFE0, 48))
                self.assertEqual((cpu.a, cpu.m, cpu.ix, cpu.p & (C | N | V | Z)), (0xFFE0, 8, 8, C | Z))
                self.assertEqual(cpu.word(cpu.d + 26), vx & 65535)

    def test_9aad_screen_rejection_limits_display_queue_only(self):
        for dx, dy, count in ((-17, 0, 0), (-16, 0, 3), (271, 0, 3), (272, 0, 0),
                              (1, -33, 0), (1, -32, 1), (1, -16, 2), (1, 223, 3),
                              (1, 224, 2), (1, 255, 1), (1, 256, 0)):
            cpu = self.cart(x=512 - 27, y=512)
            cpu.put(0x1E4D, 512 - dx, 2)
            cpu.put(0x1E50, 512 - dy, 2)
            cpu.put(0xB95, 0x7E3000, 3)
            cpu.run(0x889AAD, limit=3000)
            self.assertEqual(cpu.word(0xA5), 16 * count)
            self.assertEqual(cpu.trace.count(0x849122), 3)
            self.assertEqual(cpu.trace.count(0x80B9C4), count)

    def test_9aad_other_side_materials_reverse_only_with_nonzero_lateral_contact(self):
        for bits in (0, 1, 2, 3, 4, 12):
            for material in (0, 0x33, 0x35, 0x3B, 0x3D, 0xBC):
                cpu = self.cart()
                cpu.put(cpu.d + 43, bits)
                cpu.put(cpu.d + 45, material)
                cpu.run(0x889A67)
                self.assertEqual((cpu.word(cpu.d + 26), cpu.byte(cpu.d + 51)), (0xFF00, 0) if bits & 3 else (256, 64))
                self.assertNotIn(0x889AAD, cpu.trace)
                self.assertNotIn(0x889B70, cpu.trace)

    def test_9ae7_landing_effect_optional_rebound_and_camera_shake_independent(self):
        for speed in (0, -1, -767, -768, -771, -772):
            for slots in (0, 1):
                for flags in (0, 64):
                    cpu = self.cart(slots=slots)
                    cpu.put(cpu.d + 2, 6)
                    cpu.put(cpu.d + 28, speed & 65535, 2)
                    cpu.put(cpu.d + 43, 4)
                    cpu.put(cpu.d + 51, flags)
                    cpu.run(0x8899BC)
                    self.assertIn(0x889AE7, cpu.trace)
                    self.assertEqual(cpu.trace.count(0x8282D3), 1)
                    self.assertEqual((cpu.byte(0x1E7A), cpu.byte(0x1E83), cpu.byte(0x1E7F)), (8, 3, 1))
                    self.assertEqual((cpu.word(cpu.d + 5), cpu.word(cpu.d + 8)), (128, 96))
                    bounce = -speed // 4
                    self.assertEqual((cpu.byte(cpu.d + 2), cpu.word(cpu.d + 28)),
                                     (4, bounce) if bounce >= 192 else (2, speed & 65535))
                    if not slots:
                        self.assertEqual((cpu.word(0x1928), cpu.word(0x1932)), (256, 0))
                        continue
                    self.assertEqual((cpu.word(0x1928), cpu.word(0x1932), cpu.byte(0x1939)), (1, 0xA10, flags | 48))
                    self.assertEqual((cpu.word(0x192D), cpu.word(0x1930), cpu.byte(0x192C), cpu.byte(0x192F)), (128, 96, 12, 11))
                    cpu.d = 0x1928
                    for visit in range(1, 15):
                        cpu.run(0x80F4A7)
                        self.assertEqual(cpu.byte(cpu.d), int(visit < 14))
                        self.assertEqual(0x8280B4 in cpu.trace, 1 < visit < 14)

    def test_9ae7_descent_moves_before_speed_limit_and_side_crash_does_not_short_circuit_floor(self):
        cpu = self.cart()
        cpu.put(cpu.d + 2, 6)
        cpu.put(cpu.d + 28, 0xFD00, 2)
        cpu.put(cpu.d + 30, 13)
        cpu.run(0x8899BC)
        self.assertNotIn(0x889AE7, cpu.trace)
        self.assertEqual((cpu.word(cpu.d + 7), cpu.word(cpu.d + 28)), (99 * 256 + 13, 0xFD00))
        for speed, state in ((0xFD01, 2), (0xFD00, 4)):
            cpu = self.cart(slots=0)
            cpu.put(cpu.d + 2, 6)
            cpu.put(cpu.d + 28, speed, 2)
            cpu.put(cpu.d + 43, 5)
            cpu.put(cpu.d + 45, 0x34)
            cpu.run(0x8899BC, limit=5000)
            self.assertLess(cpu.trace.index(0x889B70), cpu.trace.index(0x889AE7))
            self.assertEqual(values(cpu, cpu.d + 1, 2), (4, state))

    def test_9b12_wreck_fragment_order_successful_prefix_and_later_child_velocity(self):
        vx = (256, -512, 256, 768, -256, -256, -256, 256)
        vy = (768, 1280, 1280, 384, 512, 512, 384, 1280)
        variants = (1, 1, 3, 3, 2, 1, 2, 0)
        for space in range(9):
            cpu = self.cart(slots=space)
            cpu.put(cpu.d + 17, 0x71)
            cpu.run(0x889B12, limit=3000)
            self.assertEqual(cpu.trace.count(0x8282D3), min(space + 1, 8))
            self.assertEqual((cpu.trace.count(0x849086), cpu.ix, cpu.m), (2 * space, 8, 8))
            self.assertEqual(cpu.y, 255 if space == 8 else 7 - space)
            for i in range(space):
                slot = 0x1928 + i * 32
                self.assertEqual((cpu.word(slot + 10), cpu.byte(slot + 17)), (variants[i] * 256 + 43, 0x71))
                self.assertEqual((cpu.word(slot + 12), cpu.word(slot + 30)), (3200, 64))
                self.assertEqual((cpu.word(slot + 5), cpu.word(slot + 8), cpu.byte(slot + 4), cpu.byte(slot + 7)), (128, 96, 12, 11))
                cpu.d = slot
                cpu.p |= X
                cpu.run(0x80F522)
                self.assertNotIn(0x849086, cpu.trace)
                self.assertEqual((cpu.word(slot + 26), cpu.word(slot + 28)), (vx[i] & 65535, vy[i]))
                cpu.p |= X
                cpu.run(0x80F522)
                self.assertEqual(cpu.word(slot + 28), vy[i] - 64)

    def test_9b12_wreck_checks_previous_marker_even_when_pool_is_full(self):
        for space in (0, 8):
            for sign in (-1, 1):
                cpu = self.cart(sign * 768, slots=space)
                cpu.put(cpu.d + 1, 4)
                for visit in range(1, 11):
                    cpu.put(0xB9C, visit)
                    cpu.run(0x8897BA, hooks={0x84A4AB: ignore}, limit=3000)
                    self.assertEqual(0x889B12 in cpu.trace, visit == 9)
                    self.assertEqual(0x8280B4 in cpu.trace, bool(visit & 1))
                    self.assertEqual(cpu.byte(cpu.d + 2), 2 if visit < 9 else 4)
                    self.assertEqual(cpu.byte(cpu.d + 15), 0 if visit < 8 else 128)
                    self.assertEqual(cpu.word(cpu.d + 26), (sign * 256) & 65535)
                    self.assertEqual(cpu.word(cpu.d + 5), 128 + sign if visit == 10 else 128)
                    self.assertEqual(cpu.word(cpu.d + 7), 96 * 256 - (960 if visit == 10 else 0))
                cpu.put(cpu.d + 5, 320, 2)
                cpu.run(0x8897BA)
                self.assertEqual(cpu.word(cpu.d), 0)
                self.assertNotIn(0x828174, cpu.trace)

    def test_9b70_side_dust_attempts_eight_slots_even_when_all_are_full(self):
        for speed in (-256, 0, 256):
            for space in range(9):
                cpu = self.cart(speed, slots=space)
                cpu.put(cpu.d + 2, 6)
                cpu.put(cpu.d + 43, 2)
                cpu.put(cpu.d + 45, 0x34)
                cpu.run(0x889A67, limit=5000)
                self.assertEqual((cpu.trace.count(0x8282D3), cpu.trace.count(0x849086)), (8, space * 2))
                self.assertEqual(values(cpu, cpu.d + 1, 2), (4, 0))
                self.assertEqual(cpu.y, 255)
                self.assertEqual(cpu.word(cpu.d + 26), speed & 65535)
                for i in range(space):
                    slot = 0x1928 + 32 * i
                    expected_x = 128 + (-22 if speed < 0 else 22) + (1, 6, 0, 2, 4, 4, 5, 1)[i]
                    expected_y = (96, 90, 114, 116, 118, 110, 108, 98)[i]
                    self.assertEqual((cpu.word(slot), cpu.word(slot + 10)), (1, 9))
                    self.assertEqual((cpu.word(slot + 5), cpu.word(slot + 8)), (expected_x, expected_y))
                    self.assertEqual((cpu.byte(slot + 4), cpu.byte(slot + 7)), (12, 11))

    def test_9b70_stationary_child_takes_player_attributes_and_advances_immediately(self):
        cpu = self.cart(slots=1)
        cpu.put(0xBB9, 0x7F)
        cpu.run(0x889B70, limit=5000)
        self.assertEqual((cpu.m, cpu.ix, cpu.y, cpu.p & (N | Z)), (8, 8, 255, N))
        cpu.d = 0x1928
        for visit in range(1, 26):
            cpu.run(0x80F484)
            if visit == 1:
                self.assertEqual((cpu.byte(cpu.d + 17), cpu.byte(cpu.d + 19), cpu.byte(cpu.d + 22)), (52, 5, 23))
            self.assertIn(0x848EEA, cpu.trace)
            self.assertEqual(cpu.byte(cpu.d), int(visit < 25))
            self.assertEqual((cpu.word(cpu.d + 5), cpu.word(cpu.d + 8)), (151, 96))

    def encounter_partner(self, progress=0):
        cpu = self.probe(d=0xE68)
        cpu.put(0x1F7D, progress)
        cpu.run(0x88D808)
        self.assertEqual((cpu.byte(cpu.d + 10), cpu.word(cpu.d + 5), cpu.word(cpu.d + 8)), (0x69, 0xB30, 0x59B))
        cpu.put(0x1E4D, 0xB00, 2)
        cpu.put(0x1E50, 0x500, 2)
        cpu.run(0x80FBD4)
        self.assertEqual((cpu.byte(cpu.d + 1), cpu.byte(cpu.d + 22), cpu.byte(0x1F81)), (2, 0xA8, 1))
        return cpu

    def test_db7e_initial_delay_is_word_later_delays_are_bytes(self):
        cpu = self.encounter_partner()
        cpu.put(cpu.d + 12, 0x100, 2)
        cpu.run(0x80FBD4)
        self.assertEqual((cpu.word(cpu.d + 12), cpu.byte(cpu.d + 2)), (255, 0))
        self.assertIn(0x88DB7A, cpu.trace)
        self.assertIn(0x88DB7E, cpu.trace)
        cpu.put(cpu.d + 2, 2)
        cpu.put(cpu.d + 12, 0x100, 2)
        cpu.run(0x80FBD4)
        self.assertEqual((cpu.word(cpu.d + 12), cpu.byte(cpu.d + 2), cpu.byte(0xBAA)), (0x150, 4, 62))

    def test_db7e_long_intro_windows_and_portraits_use_independent_slots(self):
        for small in (True, False):
            for main in (True, False):
                cpu = self.encounter_partner()
                for slot in range(0xEA8, 0x1228, 64):
                    cpu.put(slot, 0 if main else 1)
                for slot in range(0x1928, 0x1D08, 32):
                    cpu.put(slot, 0 if small else 1)
                for visit in range(1, 246):
                    cpu.put(0xEA, 0)
                    cpu.run(0x80FBD4, limit=2000)
                    self.assertEqual((cpu.byte(0xEA), cpu.word(0x9E0)), (1, cpu.d))
                    self.assertEqual(0x88DB7E in cpu.trace, visit <= 101)
                    self.assertEqual(0x83F74A in cpu.trace, visit in (101, 243))
                    self.assertEqual(0x88D838 in cpu.trace, visit in (101, 243))
                    if visit in (101, 243):
                        i = int(visit == 243)
                        self.assertLess(cpu.trace.index(0x83F74A), cpu.trace.index(0x88D838))
                        self.assertEqual(cpu.byte(0x1F2C), 128 if small else 0)
                        self.assertEqual(cpu.byte(0x1F3B), 0x2A if small else 0)
                        self.assertEqual(cpu.word(0xEB2 + i * 64), 0x093C if main else 0)
                        self.assertEqual(values(cpu, 0x192C + i * 32, 5), (128, 80, 26 + i, 88, 48) if small else (0,) * 5)
                        self.assertEqual(cpu.byte(cpu.d + 12), 255 if i else 60)
                        cpu.put(0x1F2C, 0)
                    if visit in (100, 161, 242):
                        self.assertEqual(cpu.byte(cpu.d + 12), 0)
                    if visit == 162:
                        self.assertEqual((cpu.byte(cpu.d + 2), cpu.byte(cpu.d + 12), cpu.byte(0xBAA)), (4, 80, 0x3E))
                    if visit == 244:
                        self.assertEqual((cpu.byte(cpu.d + 2), cpu.byte(cpu.d + 12), cpu.byte(0x1F7D)), (8, 0, 2))
                self.assertEqual((cpu.byte(cpu.d + 2), cpu.word(0x1F0E), cpu.byte(0xBAA)), (10, cpu.d, 30))

    def test_db7e_window_busy_sign_pauses_only_later_substates(self):
        for substep in (0, 2, 4, 6):
            cpu = self.encounter_partner()
            cpu.put(cpu.d + 2, substep)
            cpu.put(cpu.d + 12, 2)
            cpu.put(0x1F2C, 0x81)
            cpu.run(0x80FBD4)
            self.assertEqual(cpu.byte(cpu.d + 12), 1 if substep == 0 else 2)
            self.assertEqual(cpu.byte(cpu.d + 2), substep)
            self.assertEqual(cpu.word(0x9E0), cpu.d)
            cpu.put(0x1F2C, 1)
            cpu.run(0x80FBD4)
            self.assertEqual(cpu.byte(cpu.d + 12), 0 if substep in (0, 6) else 1)
            self.assertEqual(cpu.byte(cpu.d + 2), 8 if substep == 6 else substep)

    def test_db7e_reentry_camera_and_ground_gates_before_combat(self):
        cpu = self.encounter_partner(2)
        self.assertEqual((cpu.byte(cpu.d + 2), cpu.word(cpu.d + 12)), (8, 46))
        cpu.put(0x1E60, 1)
        cpu.run(0x80FBD4)
        self.assertEqual((cpu.byte(cpu.d + 12), cpu.byte(0xBAA)), (46, 0))
        cpu.put(0x1E5E, 1)
        for tick in range(1, 48):
            cpu.run(0x80FBD4)
            self.assertEqual(cpu.byte(cpu.d + 2), 8 if tick < 47 else 10)
            self.assertNotIn(0x83F74A, cpu.trace)
        self.assertEqual((cpu.byte(0xBAA), cpu.word(0x1F0E), cpu.byte(cpu.d + 39)), (30, cpu.d, 0))
        for tick in range(1, 67):
            cpu.put(0xB9C, tick)
            cpu.run(0x80FBD4)
            self.assertEqual(0x8088CD in cpu.trace, tick <= 63 and tick % 2 == 1)
            self.assertEqual(cpu.byte(cpu.d + 2), 10)
        self.assertEqual(cpu.byte(cpu.d + 39), 160)
        cpu.put(0xBD3, 4)
        cpu.run(0x80FBD4)
        self.assertEqual(cpu.byte(cpu.d + 2), 10)
        cpu.put(0xB9C, 67)
        cpu.run(0x80FBD4)
        self.assertEqual((cpu.byte(cpu.d + 2), cpu.byte(cpu.d + 12)), (12, 16))
        for tick in range(1, 18):
            cpu.run(0x80FBD4)
            self.assertEqual(cpu.byte(cpu.d + 1), 2 if tick <= 16 else 4)
        self.assertEqual((cpu.byte(0xBAA), cpu.byte(0xC16), cpu.byte(cpu.d + 48)), (0, 0, 0))

    def test_db7e_presentation_queue_bounds_and_capacity_preserve_the_intro(self):
        for dx, dy, visible in ((-33, 0, False), (-32, 0, True), (287, 0, True), (288, 0, False),
                                (0, -17, False), (0, -16, True), (0, 239, True), (0, 240, False)):
            for count in (31, 32):
                cpu = self.encounter_partner()
                cpu.put(0x1E4D, 0xB30 - dx, 2)
                cpu.put(0x1E50, 0x59B - dy, 2)
                cpu.put(0xEA, count)
                cpu.run(0x80FBD4)
                self.assertEqual(cpu.byte(cpu.d + 14), 0x81 if visible else 0)
                self.assertEqual(cpu.byte(0xEA), min(32, count + visible))
                self.assertEqual(cpu.word(0xA1E), cpu.d if visible and count == 31 else 0)
                self.assertEqual((cpu.word(cpu.d + 12), cpu.s), (99, 0x1FF))


if __name__ == "__main__":
    unittest.main()
