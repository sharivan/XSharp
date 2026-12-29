"""Bounded USA X1 probes for actor, player and inspection routines. Tests model CPU state and queue metadata only.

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
class X1Bank03(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rom = asm.load_game("X1")

    def probe(self, **registers):
        return Probe(self.rom, db=0x86, **registers)

    def vehicle(self, action=2, flags=0x40, x=128, y=112, face=0x40, magnitude=0x178):
        cpu = self.probe(d=0xE18)
        for pos, val in ((0, 1), (1, 2), (2, action), (3, 1), (10, flags), (18, 2), (19, 20), (22, 0x4A),
                         (30, 64), (39, 16), (43, 4), (44, 64), (51, face)):
            cpu.put(cpu.d + pos, val)
        for pos, val in ((5, x), (8, y), (52, magnitude)):
            cpu.put(cpu.d + pos, val, 2)
        return cpu

    def test_875b_twelve_additional_opportunities_without_refresh(self):
        for first in (1, 2, 3):
            for second in range(4):
                for misses in (0, 10, 11, 12):
                    cpu = self.vehicle()
                    cpu.put(cpu.d + 59, first)
                    cpu.run(0x83875B)
                    self.assertEqual((cpu.word(cpu.d + 12), cpu.byte(cpu.d + 16)), (first * 256 + 12, 1))
                    for i in range(misses):
                        cpu.put(cpu.d + 59, 3 ^ first)
                        cpu.run(0x83875B)
                        self.assertEqual(cpu.byte(cpu.d + 12), 11 - i)
                        self.assertEqual(cpu.byte(cpu.d + 13), first)
                    cpu.put(cpu.d + 59, second)
                    cpu.run(0x83875B)
                    accepted = misses < 12 and first & second != 0
                    self.assertEqual(cpu.word(cpu.d + 2), 14 if accepted else 0x102)
                    if accepted:
                        self.assertEqual(cpu.byte(cpu.d + 12), 12 - misses)
                    if misses == 12 and second:
                        self.assertEqual(cpu.word(cpu.d + 12), second * 256 + 12)

    def test_875b_button_and_tap_arbitration_for_all_actions(self):
        for action in range(0, 26, 2):
            for armed in (False, True):
                for flags in (0, 2, 0x40, 0x42, 0x80, 0xC0):
                    cpu = self.vehicle(action=action, flags=flags)
                    cpu.put(cpu.d + 58, 0x180, 2)
                    if armed:
                        cpu.put(cpu.d + 12, 0x105, 2)
                        cpu.put(cpu.d + 16, 1)
                    cpu.run(0x8380DB, stop=(0x8380E1,))
                    eligible = action in (2, 4, 10) and not flags & 0x82
                    self.assertEqual(cpu.word(cpu.d + 2), 14 if eligible else 0x100 | action)
                    self.assertEqual(cpu.byte(cpu.d + 10), flags | (8 if eligible and not armed else 0))
                    if flags & 0x82:
                        count = 5 if armed else 0
                    elif armed:
                        count = 5 if eligible else 4
                    else:
                        count = 12
                    self.assertEqual(cpu.byte(cpu.d + 12), count)
                    self.assertEqual((cpu.m, cpu.ix, cpu.s), (8, 8, 0x1FF))

    def test_879e_pending_release_precedes_both_dash_inputs(self):
        cpu = self.vehicle(flags=0x41)
        cpu.put(cpu.d + 58, 0x180, 2)
        cpu.run(0x8380CA, stop=(0x8380E1,))
        self.assertEqual((cpu.word(cpu.d + 2), cpu.byte(cpu.d + 10)), (0x16, 0x40))
        self.assertEqual((cpu.word(cpu.d + 12), cpu.byte(cpu.d + 16)), (0x10C, 1))
        self.assertIn(0x83879E, cpu.trace)

    def test_8969_continuation_truth_table_and_no_stores(self):
        for right in (False, True):
            for button in (False, True):
                for held in range(4):
                    for dash in (0, 128):
                        cpu = self.vehicle(flags=8 if button else 0, face=64 if right else 0)
                        cpu.p |= C
                        cpu.put(cpu.d + 54, held * 256 + dash, 2)
                        cpu.run(0x838969)
                        opposite = held & (2 if right else 1)
                        allowed = dash and not opposite if button else held & (1 if right else 2)
                        self.assertEqual(cpu.p & (C | Z), C if allowed else C | Z)
                        self.assertEqual(cpu.writes, [])

    def test_8969_dash_moves_65_times_and_miss_precedes_motion(self):
        for face, step in ((0, -4), (64, 4)):
            cpu = self.vehicle(action=14, flags=0x48, face=face, x=500)
            cpu.put(cpu.d + 3, 0)
            cpu.put(cpu.d + 54, 128)
            for i in range(1, 66):
                cpu.run(0x8383BB, hooks={0x83CDB3: ignore})
                self.assertEqual(cpu.word(cpu.d + 5), 500 + step * i)
                self.assertEqual(cpu.byte(cpu.d + 44), (64 - i) % 256)
                self.assertEqual(cpu.trace.count(0x848EEA), int(i < 65))
            self.assertEqual((cpu.word(cpu.d + 2), cpu.word(cpu.d + 52)), (16, 0x400))
            cpu = self.vehicle(action=14, flags=0x48, face=face)
            cpu.run(0x8383BB, hooks={0x83CDB3: ignore})
            self.assertNotIn(0x82823E, cpu.trace)
            self.assertEqual((cpu.word(cpu.d + 2), cpu.byte(cpu.d + 44)), (16, 64))

    def test_8969_dash_punch_keeps_entry_and_skips_unheld_movement(self):
        for timer in (2, 1, 0):
            for mask, marker in ((4, 0), (5, 0), (4, 128)):
                for direction in (0, 1):
                    cpu = self.vehicle(action=18, magnitude=0x400)
                    cpu.put(cpu.d + 15, marker)
                    cpu.put(cpu.d + 26, 0x400, 2)
                    cpu.put(cpu.d + 43, mask)
                    cpu.put(cpu.d + 44, timer)
                    cpu.put(cpu.d + 55, direction)
                    cpu.run(0x83848D)
                    end = mask == 5 or marker != 0
                    self.assertEqual(cpu.byte(cpu.d + 44), (timer - 1) % 256)
                    self.assertEqual(cpu.byte(cpu.d + 3), 1)
                    self.assertEqual(cpu.byte(cpu.d + 2), (14 if timer else 16) if end else 18)
                    self.assertEqual(cpu.trace.count(0x848EEA), int(not end))
                    self.assertEqual(cpu.word(cpu.d + 5), 132 if not end and direction else 128)

    def test_871d_air_punch_never_turns_and_both_inputs_choose_left(self):
        for magnitude in (0x178, 0x400):
            for pressed in range(4):
                for face in (0, 64):
                    cpu = self.vehicle(face=face, magnitude=magnitude)
                    cpu.x = 0xA6
                    cpu.put(cpu.d + 55, pressed)
                    cpu.put(cpu.d + 26, 0x5A55, 2)
                    cpu.run(0x83871D)
                    expected = magnitude if pressed == 1 else (-magnitude & 0xFFFF) if pressed else 0x5A55
                    self.assertEqual((cpu.word(cpu.d + 26), cpu.byte(cpu.d + 51)), (expected, face))
                    self.assertEqual((cpu.x, cpu.p & (C | Z | N)),
                                     (pressed or 0xA6, Z if not pressed else C | (Z if pressed == 1 else N)))
                    cpu.run(0x838707)
                    self.assertEqual(cpu.word(cpu.d + 26), expected)
                    self.assertEqual(cpu.byte(cpu.d + 51), (64 if pressed == 1 else 0) if pressed else face)
                    cpu.run(0x8386F6)
                    self.assertEqual(cpu.word(cpu.d + 26), 0x178 if cpu.byte(cpu.d + 51) else 0xFE88)

    def test_871d_floor_and_ceiling_paths_and_fall_preclamp(self):
        for action, start in ((12, 0x838350), (24, 0x83857C)):
            for speed in (-0x541, -0x580, -0x581, -0x5C0, -0x620):
                cpu = self.vehicle(action=action)
                cpu.put(cpu.d + 43, 0)
                cpu.put(cpu.d + 28, speed, 2)
                cpu.run(start)
                final = max(-0x580, speed) - 0x40
                self.assertEqual(cpu.word(cpu.d + 28), final % 65536)
                self.assertEqual(cpu.word(cpu.d + 7), (112 * 256 - final) % 65536)
                self.assertEqual(cpu.trace.count(0x848EEA), int(action == 12))
        for mask, jump, speed, target in ((4, 0, -256, 10), (8, 128, -256, 8), (0, 0, 256, 8), (0, 0, -256, 24)):
            cpu = self.vehicle(action=12)
            cpu.put(cpu.d + 15, 128)
            cpu.put(cpu.d + 28, speed, 2)
            cpu.put(cpu.d + 43, mask)
            cpu.put(cpu.d + 55, jump)
            cpu.run(0x838350)
            self.assertEqual(cpu.word(cpu.d + 2), target | (0 if mask == 4 else 0x100))
            self.assertNotIn(0x828174, cpu.trace)
            if target == 8:
                self.assertEqual(cpu.word(cpu.d + 28), 0)

    def test_871d_jump_setup_inherits_magnitude_and_release_skips_move(self):
        cpu = self.vehicle(action=8, face=64, magnitude=0x400)
        cpu.put(cpu.d + 3, 0)
        cpu.put(cpu.d + 55, 0x83)
        cpu.run(0x83826F)
        self.assertEqual((cpu.word(cpu.d + 26), cpu.word(cpu.d + 28), cpu.byte(cpu.d + 51)), (0xFC00, 0x513, 0))
        self.assertEqual((cpu.word(cpu.d + 5), cpu.word(cpu.d + 7)), (124, 0x6AED))
        cpu.put(cpu.d + 55, 1)
        cpu.run(0x83826F)
        self.assertEqual((cpu.word(cpu.d + 2), cpu.word(cpu.d + 5)), (24, 124))
        cpu.put(cpu.d + 43, 0)
        cpu.run(0x83857C)
        self.assertEqual((cpu.word(cpu.d + 5), cpu.word(cpu.d + 28), cpu.byte(cpu.d + 51)), (128, 0xFFC0, 64))

    def test_8948_pre_action_half_open_camera_bounds_and_immediate_removal(self):
        for x in (-129, -128, 383, 384):
            for y in (-129, -128, 351, 352):
                cpu = self.vehicle(x=500+x, y=500+y)
                cpu.put(0x1E4D, 500, 2)
                cpu.put(0x1E50, 500, 2)
                cpu.run(0x838948)
                in_x = -128 <= x < 384
                inside = in_x and -128 <= y < 352
                self.assertEqual((cpu.a, cpu.p & C, cpu.writes), (((y if in_x else x) + 128) % 65536,
                                                                  0 if inside else C, []))
                cpu.run(0x838000, stop=(0x838076,))
                self.assertEqual(cpu.byte(cpu.d), int(inside))
                self.assertEqual(cpu.pc, 0x838076 if inside else 0x838027)

    def test_87bb_rider_receives_preclamp_x_and_retirement_takes_another_dispatch(self):
        # A zero terrain descriptor leaves the seeded contact byte intact.
        for mounted in (False, True):
            for x in (15, 16, 240, 241):
                for y in (255, 256):
                    cpu = self.vehicle(flags=0x40 if mounted else 0, x=x, y=y)
                    cpu.put(cpu.d + 4, 0x57)
                    cpu.put(0xBAC, 0xD7)
                    cpu.run(0x838000)
                    self.assertIn(0x8387BB, cpu.trace)
                    self.assertEqual((cpu.byte(cpu.d), cpu.byte(cpu.d + 1), cpu.byte(cpu.d + 2), cpu.byte(cpu.d + 3)),
                                     (1, 2, 2, 1) if y == 255 else (1, 4, 0, 1))
                    self.assertEqual(cpu.word(cpu.d + 5), max(16, min(240, x)) if mounted else x)
                    self.assertEqual((cpu.word(0xBAD), cpu.word(0xBB0)), (x, y) if mounted else (0, 0))
                    self.assertEqual((cpu.byte(cpu.d + 4), cpu.byte(0xBAC)), (0x57, 0xD7))
                    self.assertEqual((cpu.byte(0xE9), cpu.word(0x9A0)), (1, cpu.d))
                    if y == 256:
                        cpu.run(0x838000)
                        self.assertEqual(cpu.word(cpu.d), 0)
                        self.assertNotIn(0x8387BB, cpu.trace)
        cpu = self.vehicle(x=500)
        cpu.put(0x1E56, 290, 2)
        cpu.run(0x8387BB)
        self.assertEqual(cpu.word(cpu.d + 5), 306)

    def test_8810_odd_visibility_writes_one_then_zero_even_shows_once(self):
        for occupied in (False, True):
            for count in range(256):
                cpu = self.vehicle(flags=0x40 if occupied else 0)
                cpu.put(cpu.d + 38, count)
                cpu.put(0xBB6, 7)
                cpu.run(0x838810)
                if occupied and count:
                    self.assertEqual((cpu.a, cpu.x, cpu.p & (C | Z)),
                                     (count >> 1, 1, count % 2 | (Z if count == 1 else 0)))
                    self.assertEqual(cpu.writes, [(0x860BB6, 1)] + ([(0x860BB6, 0)] if count % 2 else []))
                else:
                    self.assertEqual((cpu.byte(0xBB6), cpu.writes), (7, []))

    def strike_vehicle(self, damage, attacker_x=128):
        cpu = self.vehicle()
        vehicle = cpu.d
        cpu.d = 0xE68
        cpu.put(cpu.d + 5, attacker_x, 2)
        cpu.put(cpu.d + 38, damage)
        cpu.p &= ~X
        cpu.run(0x849D7E)
        cpu.d = vehicle
        return cpu

    def test_88c4_hit_caps_only_the_recoil_and_restores_x_after_last_move(self):
        for attacker in (110, 128, 130):
            for damage in (2, 7, 8):
                cpu = self.strike_vehicle(damage, attacker)
                strength = min(7, damage)
                direction = 1 if attacker < 128 else -1
                self.assertEqual(cpu.byte(cpu.d + 39), 0x80 | (16 - damage))
                self.assertEqual(cpu.byte(cpu.d + 38), 121)
                cpu.put(cpu.d + 26, 0x400, 2)
                cpu.put(cpu.d + 28, 0x1234, 2)
                cpu.put(cpu.d + 30, 0x3050, 2)
                cpu.put(cpu.d + 43, 0)
                cpu.run(0x838000)
                self.assertEqual((cpu.byte(cpu.d + 38), cpu.byte(cpu.d + 64)), (120, 4))
                self.assertEqual((cpu.word(cpu.d + 65), cpu.word(cpu.d + 67), cpu.word(cpu.d + 69)),
                                 (0x400, 0x1234, 0x3050))
                self.assertEqual((cpu.word(cpu.d + 26), cpu.word(cpu.d + 28), cpu.word(cpu.d + 30)),
                                 (direction * strength * 256 % 65536, 0, 0x4040))
                self.assertEqual(cpu.word(cpu.d + 5), 128)
                x = 128 * 256
                for frames in range(1, 4 * strength + 1):
                    delta = direction * (strength * 256 - frames * 64)
                    x += delta
                    cpu.run(0x8388C4)
                    self.assertEqual(cpu.word(cpu.d + 4), x % 65536)
                    self.assertEqual(cpu.word(cpu.d + 26), delta % 65536 if delta else 0x400)
                    self.assertEqual(cpu.word(cpu.d + 28), (-frames * 64) % 65536)
                self.assertEqual((cpu.word(cpu.d + 30), cpu.byte(cpu.d + 64), cpu.byte(cpu.d + 10)),
                                 (0x3050, 0, 0x40))

    def test_88c4_occupied_cooldown_expiry_does_not_depend_on_effect_admission(self):
        for occupied in (False, True):
            cpu = self.vehicle(flags=0x40 if occupied else 0)
            cpu.put(cpu.d + 38, 1)
            cpu.put(cpu.d + 48, 5)
            cpu.put(0xBB6, 6)
            cpu.run(0x838000)
            self.assertEqual(cpu.byte(cpu.d + 38), 0)
            self.assertEqual((cpu.byte(0xBB6), cpu.byte(cpu.d + 48)), (1, 0) if occupied else (6, 5))
            self.assertEqual(cpu.trace.count(0x82808F), 1)

    def test_88c4_depletion_countdown_scatter_and_slot_retirement(self):
        cpu = self.strike_vehicle(16)
        for slot in range(0x1928, 0x1D08, 32):
            cpu.put(slot, 1)
        pulses = []
        # Preserve floor contact with a null terrain descriptor. Intercept the
        # material read used solely by the separate recoil dust request.
        for visit in range(1, 526):
            cpu.put(0xB9C, visit)
            cpu.run(0x838000, hooks={0x83CDB3: ignore}, limit=3000)
            if 0x838832 in cpu.trace:
                pulses.append(visit)
            if visit < 494:
                self.assertTrue(cpu.byte(cpu.d + 10) & 0x40)
            elif visit == 494:
                self.assertEqual((cpu.byte(cpu.d + 10) & 0x44, cpu.byte(cpu.d + 44)), (4, 30))
                self.assertEqual((cpu.byte(cpu.d + 62), cpu.word(0xBAA)), (4, 6))
                self.assertLess(cpu.trace.index(0x83CC52), cpu.trace.index(0x83CCBD))
            elif visit < 524:
                if visit == 495:
                    self.assertEqual((cpu.byte(cpu.d + 50), cpu.byte(cpu.d + 71)), (0, 255))
                self.assertIn(0x838890, cpu.trace)
                self.assertEqual(cpu.trace.count(0x849086), 0 if visit % 8 else 3)
            elif visit == 524:
                self.assertIn(0x84A4AB, cpu.trace)
                self.assertEqual(cpu.word(cpu.d), 0x0401)
            else:
                self.assertEqual(cpu.word(cpu.d), 0)
        self.assertEqual(pulses, [30 + sum(range(i, 31)) for i in range(31, 0, -1)])

    def shield(self):
        cpu = self.probe(d=0x1228)
        for addr, value in ((0xBAD, 128), (0xBB0, 112), (0xBCF, 16), (0xBDD, 2),
                            (cpu.d, 1), (cpu.d + 10, 18), (cpu.d + 4, 0xA5), (cpu.d + 7, 0x5A)):
            cpu.put(addr, value)
        return cpu

    def test_9dc5_preserves_fractions_and_uses_word_nz(self):
        for y, flag in ((0, Z), (128, 0), (0x8000, N), (0xFFFF, N)):
            cpu = self.shield()
            cpu.p |= C | V
            cpu.x, cpu.y = 31, 47
            cpu.put(0xBAD, 0xA5FE, 2)
            cpu.put(0xBB0, y, 2)
            cpu.run(0x839DC5)
            self.assertEqual((cpu.word(cpu.d + 5), cpu.word(cpu.d + 8)), (0xA5FE, y))
            self.assertEqual((cpu.byte(cpu.d + 4), cpu.byte(cpu.d + 7)), (0xA5, 0x5A))
            self.assertEqual((cpu.a, cpu.x, cpu.y, cpu.p), (y, 31, 47, M | X | C | V | flag))

    def test_9dc5_sustain_divider_and_retraction_still_copy_after_retirement(self):
        cpu = self.shield()
        for visit in range(1, 63):
            cpu.put(0xB9C, visit)
            cpu.put(0xBAD, 100 + visit, 2)
            if visit == 50:
                cpu.put(0xBCF, 0x80)
            cpu.run(0x839C53, stop=(0x848FCA,))
            self.assertEqual(cpu.trace.count(0x839DC5), int(visit > 1))
            self.assertEqual(cpu.word(cpu.d + 5), 100 + visit if visit > 1 else 0)
            self.assertEqual(cpu.byte(0xC30), 0xFF if visit < 62 else 0)
            self.assertEqual(cpu.byte(0xC25), int(visit < 62))
            if visit == 37:
                self.assertEqual((cpu.byte(cpu.d + 15), cpu.word(cpu.d + 2)), (128, 0x100))
            if visit == 38:
                self.assertEqual(cpu.word(cpu.d + 2), 2)
            if 39 <= visit <= 50:
                self.assertEqual(cpu.trace.count(0x8280B4), int(visit % 2 == 0))
                self.assertEqual(cpu.trace.count(0x828011), int(visit % 2 == 0))
                self.assertEqual(cpu.trace.count(0x8088CD), int(visit == 48))
                self.assertEqual(cpu.word(cpu.d + 58), 0x184 + 2 * (((visit - 38) // 2 + 1) % 5))
                self.assertEqual(cpu.byte(cpu.d + 19), 16)
            if visit == 50:
                self.assertEqual(cpu.word(cpu.d + 1), 8)
            if 51 <= visit <= 62:
                self.assertEqual(cpu.trace.count(0x8280B4), int(visit < 62))
                self.assertEqual(cpu.trace.count(0x828000), int(visit == 51))
        self.assertLess(cpu.trace.index(0x8283A3), cpu.trace.index(0x839DC5))
        self.assertEqual((cpu.word(cpu.d), cpu.byte(0xBDD)), (0, 1))

    def test_9dc5_active_scan_and_visibility_use_previous_position(self):
        for old in (128, 500):
            for removable in (0, 1):
                cpu = self.shield()
                cpu.put(cpu.d + 1, 2)
                cpu.put(cpu.d + 5, old, 2)
                cpu.put(cpu.d + 8, 112, 2)
                cpu.put(cpu.d + 14, 0x81)
                cpu.put(cpu.d + 22, 0x8E)
                cpu.put(0x1428, 1)
                cpu.put(0x1428 + 5, 128, 2)
                cpu.put(0x1428 + 8, 112, 2)
                cpu.put(0x1428 + 32, 0xBFAE, 2)
                cpu.put(0x1428 + 40, removable)
                cpu.run(0x839CA8)
                self.assertEqual(cpu.byte(cpu.d + 1), 8 if old == 128 and not removable else 2)
                self.assertEqual(cpu.byte(0x1428), int(old != 128 or not removable))
                self.assertEqual(cpu.byte(cpu.d + 14), 0x81 if old == 128 else 0)
                self.assertEqual((cpu.word(cpu.d + 5), cpu.word(cpu.d + 32)), (128, 0xBFAE))

    def sled(self, free, flags=0x35):
        cpu = self.probe(d=0x1228)
        for pos, value in ((0, 1), (1, 4), (5, 128), (8, 112), (17, flags)):
            cpu.put(cpu.d + pos, value)
        for i in range(12):
            slot = 0xC98 + i * 32
            cpu.put(slot, 0 if i in free else 0x100, 2)
            cpu.put(slot + 4, i + 1)
            cpu.put(slot + 7, i + 2)
        cpu.put(0xC25, 1)
        cpu.put(0xBDD, 2)
        return cpu

    def test_a55b_allocation_prefix_mirrors_and_preserved_fractions(self):
        for count in range(7):
            free = range(1, 2 * count, 2)
            for flags in (0x35, 0x75):
                cpu = self.sled(free, flags)
                cpu.run(0x83A55B)
                self.assertEqual((cpu.m, cpu.ix, cpu.byte(cpu.d + 56)), (8, 8, 6 - count))
                self.assertEqual(bool(cpu.p & Z), count == 6)
                self.assertEqual(cpu.trace.count(0x8282ED), min(count + 1, 6))
                self.assertNotIn(0x849086, cpu.trace)
                for j, i in enumerate(free):
                    slot = 0xC98 + i * 32
                    self.assertEqual(cpu.word(slot), 1)
                    self.assertEqual(cpu.byte(slot + 17), flags ^ (0x40 if j % 2 else 0))
                    self.assertEqual(cpu.word(slot + 10), 0x102 if j < 4 else 0x202)
                    self.assertEqual((cpu.word(slot + 5), cpu.word(slot + 8)), (128, 112))
                    self.assertEqual((cpu.byte(slot + 4), cpu.byte(slot + 7)), (i + 1, i + 2))

    def test_a55b_actual_effect_pass_draws_twice_per_admission(self):
        cpu = self.sled((0, 2, 4, 7, 11))
        cpu.run(0x83A391)
        self.assertEqual((cpu.word(cpu.d), cpu.byte(0xC25), cpu.byte(0xBDD)), (0, 0, 1))
        self.assertEqual(cpu.byte(0xB72), 0x4C)
        self.assertNotIn(0x849086, cpu.trace)
        draws = []

        def draw(probe):
            draws.append((probe.d, probe.m))
            probe.a = 14 if probe.m == 16 else 0

        cpu.p &= ~M
        cpu.run(0x80D452, hooks={0x849086: draw}, limit=3000)
        slots = [0xC98 + i * 32 for i in (0, 2, 4, 7, 11)]
        self.assertEqual(draws, [(slot, mode) for slot in slots for mode in (8, 16)])
        self.assertEqual(cpu.byte(0x1F31), 5)
        for j, slot in enumerate(slots):
            self.assertEqual((cpu.byte(slot + 1), cpu.byte(slot + 30)), (4, 0x30))
            self.assertEqual((cpu.word(slot + 26), cpu.word(slot + 28)), (128 if j % 2 else 0xFF80, 0x580))
            self.assertEqual((cpu.word(slot + 5), cpu.word(slot + 8)), (128, 112))
        cpu.p &= ~M
        cpu.run(0x80D452)
        self.assertEqual((cpu.word(slots[0] + 4), cpu.word(slots[0] + 7)), (0x7F81, 0x6AB2))

    def test_a55b_external_override_and_extra_break_path(self):
        for state, override, extra in ((8, 0, True), (8, 1, False), (2, 1, False)):
            cpu = self.sled(())
            cpu.put(cpu.d + 1, state)
            cpu.put(0x1F49, override)
            cpu.run(0x83A391)
            self.assertEqual(cpu.trace.count(0x84A51A), int(extra))
            self.assertEqual(cpu.trace.count(0x83A55B), 1)
            self.assertEqual((cpu.byte(cpu.d + 56), cpu.word(cpu.d), cpu.byte(0xC25)), (6, 0, 0))

    def armadillo(self, hp=32, player=8, face=0, armor_lost=0):
        cpu = self.probe(d=0xE68)
        for pos, value in ((0, 1), (1, 4), (2, 4), (5, 128), (8, 112), (10, 20), (14, 0x81),
                           (17, face), (30, 64), (38, 6), (39, hp), (40, 11), (51, armor_lost)):
            cpu.put(cpu.d + pos, value)
        cpu.put(cpu.d + 32, 0xC94F, 2)
        cpu.put(0xBCF, player)
        cpu.put(0xC32, 1)
        return cpu

    def hit_armadillo(self, cpu, weapon=12):
        for pos, value in ((0, 1), (5, 128), (8, 112), (10, weapon)):
            cpu.put(0x1228 + pos, value)
        cpu.put(0x1228 + 32, 0xBFAE, 2)
        cpu.run(0x83B2ED)

    def test_b3c7_native_weapon_overlap_immunity_expiry_and_lethal_bypass(self):
        for column, damage in ((1, 1), (12, 3), (21, 6)):
            for lost in (0, 1):
                for timer in (0, 1, 2):
                    cpu = self.armadillo(armor_lost=lost)
                    cpu.put(cpu.d + 56, timer)
                    self.hit_armadillo(cpu, column)
                    self.assertEqual((cpu.byte(0x1F1D), cpu.word(0x1F1E)), (column, 0x1228))
                    self.assertIn(0x83B3C7, cpu.trace)
                    shock = not lost and column in (12, 21)
                    self.assertEqual(cpu.byte(cpu.d + 56), 1 if timer == 2 else 180 if shock else 60)
                    self.assertEqual(cpu.word(cpu.d + 2), 4 if timer == 2 else 0x208 if shock else 8)
                    self.assertEqual(cpu.byte(cpu.d + 39), 32 if timer == 2 else 0x80 | (32 - damage))
            cpu = self.armadillo(hp=damage)
            self.hit_armadillo(cpu, column)
            self.assertNotIn(0x83B3C7, cpu.trace)
            self.assertEqual(values(cpu, cpu.d + 1, 3), (6, 0, 0))
            self.assertEqual((cpu.byte(0xBD8), cpu.byte(0x1F0C)), (1, 1))

    def test_b3c7_contact_samples_player_after_call_and_preserves_nonzero_gate(self):
        for hp in (0, 0x80, 1, 0x81):
            for old in (0, 7):
                cpu = self.armadillo()
                cpu.put(cpu.d + 48, old)
                cpu.run(0x83B3C7, hooks={0x849B03: lambda p: p.put(0xBCF, hp)})
                self.assertEqual(cpu.byte(cpu.d + 48), old if hp & 127 else 1)
                self.assertIn(0x8280B4, cpu.trace)
        cpu = self.armadillo()
        cpu.put(0xC32, 0)
        cpu.put(0xBAD, 128)
        cpu.put(0xBB0, 112)
        cpu.put(0xBC8, 0xA552, 2)
        cpu.run(0x83B3C7, stop=(0x849D07,))
        self.assertEqual(cpu.pc, 0x849D07)  # cartridge write boundary

    def test_b3c7_actual_deflections_and_early_v_flag(self):
        for guard in (1, 128):
            for column in (1, 2, 3, 12):
                cpu = self.armadillo()
                cpu.put(cpu.d + 55, guard)
                cpu.put(cpu.d + 60, 255)
                self.hit_armadillo(cpu, column)
                self.assertEqual(cpu.word(cpu.d + 59), 0x101)
                self.assertEqual(cpu.word(cpu.d + 2), 6 if guard == 1 and column < 4 else 4)
                self.assertIn(0x83B3C7, cpu.trace)
        for flag in (0, V):
            cpu = self.armadillo()
            cpu.put(cpu.d + 48, 1)
            cpu.p |= flag
            cpu.run(0x83B32A)
            self.assertEqual(cpu.byte(cpu.d + 60), 2 if flag else 0)

    def test_baca_six_pool_capacities_both_directions_and_first_effect_steps(self):
        xs = (7, 17, -5, -12, -12)
        ys = (-6, 8, -6, 5, 5)
        vxs = (291, 840, -252, -488, -848)
        vys = (1334, 599, 1074, 800, 768)
        selectors = (16, 17, 19, 20, 18)
        for face in (0, 64):
            sign = -1 if face else 1
            for count in range(6):
                cpu = self.armadillo(face=face | 0x8E)
                free = [0x1928 + 32 * i for i in (0, 3, 16, 29, 30)[:count]]
                for slot in range(0x1928, 0x1D08, 32):
                    cpu.put(slot, 0 if slot in free else 0x100, 2)
                    cpu.put(slot + 4, 13)
                    cpu.put(slot + 7, 19)
                cpu.run(0x83BACA, limit=3000)
                self.assertEqual((cpu.m, cpu.ix, cpu.byte(cpu.d + 61)), (8, 8, (4 - count) % 256))
                self.assertEqual(cpu.trace.count(0x8282D3), min(count + 1, 5))
                self.assertEqual(cpu.trace.count(0x849086), 0)
                for i, slot in enumerate(free):
                    self.assertEqual((cpu.word(slot), cpu.byte(slot + 10), cpu.byte(slot + 11)), (1, 43, 34 - i))
                    self.assertEqual(cpu.byte(slot + 17), face)
                    self.assertEqual((cpu.word(slot + 5), cpu.word(slot + 8)), (128 + sign * xs[i], 112 + ys[i]))
                    self.assertEqual((cpu.word(slot + 26), cpu.word(slot + 28)), (sign * vxs[i] % 65536, vys[i]))
                    self.assertEqual((cpu.word(slot + 12), cpu.word(slot + 30)), (0, 64))
                    cpu.d = slot
                    cpu.p |= X
                    cpu.run(0x80F522)
                    table = cpu.word(0xAFA000 + 3 * 98) | 0xAF0000
                    self.assertEqual(cpu.word(slot + 20), (table + cpu.word(table + 2 * selectors[i])) % 65536)
                    self.assertEqual(cpu.trace.count(0x849086), 0)
                    self.assertEqual((cpu.word(slot + 26), cpu.word(slot + 28)), (sign * vxs[i] % 65536, vys[i]))
                    cpu.p |= X
                    cpu.run(0x80F522)
                    x = (128 + sign * xs[i]) * 256 + 13 + sign * vxs[i]
                    y = (112 + ys[i]) * 256 + 19 - vys[i] + 64
                    self.assertEqual((cpu.word(slot + 4), cpu.word(slot + 7)), (x, y))
                    self.assertEqual(cpu.trace.count(0x8280B4), int((slot - 0x1928) % 64 == 0))

    def test_baca_shock_holds_before_gravity_and_loss_survives_pool_exhaustion(self):
        for landing in (1, 8, 22):
            cpu = self.armadillo()
            self.hit_armadillo(cpu)
            for slot in range(0x1928, 0x1D08, 32):
                cpu.put(slot, 1)
            expected = 92 + max(20, landing + 1)
            for visit in range(1, expected + 1):
                cpu.put(cpu.d + 43, 4 if visit == 92 + landing else 0)
                cpu.run(0x83B826, hooks={0x8491BE: ignore}, limit=3000)
                if visit == 1:
                    self.assertEqual((cpu.byte(cpu.d + 3), cpu.byte(cpu.d + 58)), (8, 90))
                if visit == 92:
                    self.assertEqual((cpu.byte(cpu.d + 3), cpu.byte(cpu.d + 58)), (10, 19))
                if visit <= 92:
                    self.assertNotIn(0x8281E8, cpu.trace)
                    self.assertEqual(cpu.word(cpu.d + 5), 128)
                if visit < expected:
                    self.assertEqual(cpu.byte(cpu.d + 51), 0)
            self.assertLess(cpu.trace.index(0x83BACA), cpu.trace.index(0x83B8D3))
            self.assertEqual((cpu.word(cpu.d + 2), cpu.byte(cpu.d + 51), cpu.byte(cpu.d + 61)), (4, 1, 4))
            self.assertEqual(cpu.word(cpu.d + 5), 128 - (expected - 92))
            self.assertEqual(cpu.trace.count(0x8282D3), 1)

    def test_b479_landing_consumes_two_visits_per_amplitude(self):
        cpu = self.probe(d=0xE68, m=16, ix=16)
        cpu.run(0x84AEFA, stop=(0x84AF0A,))
        self.assertEqual(values(cpu, 0xAA1, 7), (0, 0x42, 0x10, 0xD2, 10, 0, 0x7F))
        self.assertEqual((cpu.db, cpu.m, cpu.ix), (0x86, 8, 8))
        cpu.put(cpu.d + 43, 4)
        cpu.run(0x84B26B, stop=(0x84B275,))
        cpu.put(cpu.d + 8, 112, 2)
        cpu.put(cpu.d + 51, 0x80)
        cpu.put(0x1E90, 22, 2)
        self.assertEqual(cpu.byte(cpu.d + 16), 2)
        for visit in range(127):
            cpu.run(0x84AF1D, stop=(0x84AF26,), limit=2000)
            self.assertEqual((cpu.db, cpu.m, cpu.ix), (0x86, 8, 8))
            self.assertEqual(cpu.trace.count(0x8088A2), int(visit == 0))
            self.assertEqual(cpu.byte(cpu.d + 51), 0x80 | ((visit + 1) % 2) * 0x40)
            self.assertEqual(cpu.byte(cpu.d + 23), visit // 2)
            self.assertEqual(cpu.byte(cpu.d + 22), 2 - visit % 2)
            if visit < 126:
                self.assertEqual((cpu.byte(0xAA1), cpu.byte(cpu.d + 16)), (1, 4))
                self.assertEqual(cpu.word(0xB26), 0xD000 + visit % 2 * 194)
                self.assertEqual(cpu.trace.count(0x84B4BB), 7 * cpu.byte(0x86C4F7 + visit // 2))
                self.assertEqual(cpu.trace.count(0x84B4BB), cpu.trace.count(0x84B4F6))
                self.assertEqual(sum(0x7FD000 <= a < 0x7FD184 for a, _ in cpu.writes), 194)
            else:
                self.assertEqual((cpu.byte(0xAA1), cpu.byte(cpu.d + 16)), (0, 0))
                self.assertNotIn(0x84B479, cpu.trace)
                self.assertNotIn(0x84B514, cpu.trace)

    def test_b479_each_seven_line_step_and_word_wrap(self):
        for n in range(7):
            for flags in (0x80, 0x40):
                for q in (0, 1000, 0xFFFF):
                    cpu = self.probe(d=0xE68)
                    base = 0 if flags == 0x80 else 194
                    cpu.put(cpu.d + 23, n)
                    cpu.put(cpu.d + 24, 0xFF)
                    cpu.put(cpu.d + 50, 0xFF)
                    cpu.put(cpu.d + 51, flags)
                    cpu.put(0x1E90, q, 2)
                    cpu.run(0x84B479)
                    self.assertEqual((cpu.a, cpu.x, cpu.y), (q, base + 192, 0xFFFF))
                    self.assertEqual((cpu.m, cpu.ix, cpu.p & N), (16, 16, N))
                    profile = [q] * n
                    for i in range(-n, 0):
                        profile.extend([(q + i) % 65536] * 7)
                    profile.extend([q] * ((6 - n) * 16))
                    for i in range(1, n + 1):
                        profile.extend([(q + i) % 65536] * 7)
                    profile.extend([q] * (n + 1))
                    self.assertEqual([cpu.word(0x7FD000 + base + i * 2) for i in range(97)], profile)
                    self.assertEqual({a for a, _ in cpu.writes if a >> 16 == 0x7F},
                                     set(range(0x7FD000 + base, 0x7FD000 + base + 194)))

    def test_b514_explicit_zero_counts_can_precede_the_center_or_the_final_word(self):
        for relative_y, above, below in (
            (-60, (0,), (127, 97)), (47, (0,), (127, 2)), (48, (0,), (127, 1)), (49, (1,), (127, 0)),
            (50, (2,), (126,)), (112, (64,), (64,)), (174, (126,), (2,)), (175, (127, 0), (1,)),
            (176, (127, 1), (0,)), (177, (127, 2), ()), (273, (127, 97), ()),
        ):
            for alt in (0, 1):
                cpu = self.probe(d=0xE68, m=16, ix=16)
                cpu.put(0x1E50, 1024, 2)
                cpu.put(cpu.d + 8, 1024 + relative_y, 2)
                cpu.put(cpu.d + 51, alt * 0x40)
                for i in range(16):
                    cpu.put(0xB22 + i, 0xAA)
                cpu.run(0x84B514)
                base = 0xD000 + alt * 194
                expected = [(v, base + 192) for v in above] + [(224, base)] + [(v, base + 192) for v in below]
                self.assertEqual((cpu.m, cpu.ix, cpu.x), (8, 8, 3 * len(expected)))
                self.assertEqual([(cpu.byte(0xB22 + i), cpu.word(0xB23 + i)) for i in range(0, cpu.x, 3)], expected)
                self.assertEqual(values(cpu, 0xB22 + cpu.x, 3), (0, 0, 0xAA))

    def test_8705_samples_old_point_before_pickup_and_paint_at_new_point(self):
        cpu = self.probe(d=0x1E08)
        cpu.put(cpu.d + 1, 2)
        cpu.put(cpu.d + 22, 0x7F0000, 3)
        cpu.put(cpu.d + 27, 15, 2)
        cpu.put(cpu.d + 31, 15)
        cpu.put(cpu.d + 20, 0x1FFF, 2)
        cpu.put(0xAE, 1)
        cpu.put(0xB1, 0x40A0, 2)
        cpu.put(0x7E2000, 0xCD7A, 2)
        cpu.put(0x7FCD7A, 0xF5)
        cpu.put(0x7F0D7A, 0xDA)
        seen = []
        cpu.run(0x84839B, stop=(0x8483A0,), hooks={0x80B8D7: lambda p: seen.append(p.word(0x7E2002))})
        self.assertEqual(seen, [0xCD7A])
        self.assertEqual((cpu.word(0x7E2000), cpu.word(cpu.d + 33), cpu.word(cpu.d + 20)), (0xCD7A,) * 3)
        self.assertEqual((cpu.word(cpu.d + 27), cpu.byte(0xA4)), (17, 60))
        self.assertEqual((cpu.d, cpu.db, cpu.m, cpu.ix), (0x1E08, 0x86, 8, 8))
        records = ((0x84A, 15), (0x86A, 0), (0x88F, 0x1FFF), (0x857, 0xCD7A), (0x877, 0xF5))
        for i, (addr, value) in enumerate(records):
            offset = 0x600 + i * 12
            self.assertEqual(values(cpu, offset, 4), (128, addr & 255, addr >> 8, 8))
            self.assertEqual(values(cpu, offset + 4, 8), tuple(v for digit in f"{value:04X}" for v in (ord(digit), 40)))

    def test_8705_five_bit_scene_aliases_and_per_record_queue_wrap(self):
        for origin in (0, 0x2000, 0xE000):
            for cursor in (0x44, 0xC4, 0xFA):
                cpu = self.probe(d=0x1E08)
                cpu.put(cpu.d + 22, 0x7F4000, 3)
                cpu.put(cpu.d + 27, origin + 0x039D, 2)
                cpu.put(cpu.d + 29, origin + 0x05CA, 2)
                cpu.put(0x7EE800 + 5 * 32 + 3, 6)
                cpu.put(0x7E2000 + 6 * 512 + 12 * 32 + 9 * 2, 0x1234, 2)
                cpu.put(0x7F5234, 0x3A)
                cpu.put(0xA4, cursor)
                cpu.put(0xA5, 0x75)
                cpu.run(0x848705)
                self.assertEqual(cpu.word(cpu.d + 33), 0x1234)
                self.assertEqual((cpu.byte(0xA4), cpu.byte(0xA5)), ((cursor + 60) & 255, 0x75))
                self.assertEqual((cpu.a & 255, cpu.x, cpu.y), ((cursor + 60) & 255, (cursor + 48) & 255, 10))
                self.assertEqual(cpu.p & (N | Z | C | V), {0x44: N | V, 0xC4: C | Z, 0xFA: 0}[cursor])
                if cursor == 0xFA:
                    self.assertEqual(cpu.byte(0x705), 40)
                    self.assertEqual(cpu.byte(0x606), 128)

    def test_8705_viewport_and_cursor_ties_saturation_selection_wrap(self):
        for directions, start, expected in (
            (0x0F, (3, 4), (1, 2)), (0x8F, (7, 5), (0, 0)),
            (0x85, (250, 216), (255, 223)), (0x05, (254, 222), (255, 223)),
        ):
            for selection, buttons, new in ((0, 0x10, 0x1FFF), (0x1FFF, 0x30, 0), (0x20, 0x20, 0x21)):
                cpu = self.probe(d=0x1E08)
                cpu.put(cpu.d + 4, 3, 2)
                cpu.put(cpu.d + 7, 16, 2)
                cpu.put(cpu.d + 31, start[0])
                cpu.put(cpu.d + 32, start[1])
                cpu.put(cpu.d + 20, selection, 2)
                cpu.put(0xA8, 0x8F)
                cpu.put(0xAE, directions)
                cpu.put(0xB1, buttons)
                cpu.run(0x848692)
                self.assertEqual((cpu.m, cpu.ix, cpu.word(cpu.d + 4), cpu.word(cpu.d + 7)), (16, 8, 0, 8))
                cpu.p |= M
                cpu.run(0x848822)
                self.assertEqual(values(cpu, cpu.d + 31, 2), expected)
                self.assertEqual((cpu.word(cpu.d + 27), cpu.word(cpu.d + 29)), (expected[0], 8 + expected[1]))
                self.assertEqual(cpu.word(cpu.d + 20), new)
                self.assertNotIn(0x849111, cpu.trace)

    def test_9ff2_contact_only_latches_low_byte_then_resets_before_attribute_tail(self):
        for latch in (0, 0x100, 1, 0x80):
            cpu = self.probe(d=0xE68)
            cpu.put(cpu.d, 0x201, 2)
            cpu.put(cpu.d + 10, 0x48)
            cpu.put(cpu.d + 8, 208, 2)
            cpu.put(cpu.d + 44, latch, 2)
            cpu.put(0xBAA, 0x403, 2)
            cpu.put(0xC16, 0x12)
            cpu.put(0x1F81, 1)
            cpu.run(0x87C0D6, stop=(0x87C242,))
            self.assertEqual((cpu.d, cpu.db, cpu.m, cpu.ix), (0xE68, 0x86, 8, 8))
            if latch & 255:
                self.assertEqual((cpu.word(0xBAA), cpu.byte(0xC16)), (0x46, 0x46))
                self.assertEqual((cpu.byte(0x1F81), cpu.byte(0xC0C), cpu.byte(cpu.d + 2)), (2, 2, 2))
                self.assertEqual((cpu.byte(0x1F41), cpu.word(cpu.d + 51)), (1, 208))
                sites = [0x87C0E3, 0x849FF2, 0x87C35F, 0x84A28B, 0x84A2A7, 0x87C0F5]
                self.assertEqual([addr for addr in cpu.trace if addr in sites], sites)
            else:
                self.assertEqual((cpu.word(0xBAA), cpu.byte(0xC16), cpu.byte(0x1F81)), (0x403, 0x12, 1))
                self.assertNotIn(0x849FF2, cpu.trace)

    def test_ccc9_capsule_capture_clears_input_but_keeps_the_old_pose_until_player_dispatch(self):
        slots = (0xA7, 0xA9, 0xAB, 0xBDE, 0xBE0)
        for pad in (0x0100, 0x4100, 0x8A00):
            for floor, phase, image, ticks in ((0, 2, 0x1B, 4), (4, 4, 0, 80)):
                with self.subTest(pad=pad, floor=floor):
                    cpu = self.probe(d=0xE68)
                    cpu.put(cpu.d + 5, 1789, 2)
                    cpu.put(0xBAA, 0x0204, 2)
                    cpu.put(0xBAC, 0xA1)
                    cpu.put(0xBAD, 1723, 2)
                    cpu.put(0xBBB, 3)
                    cpu.put(0xBBF, 0x91)
                    cpu.put(0xC06, floor)
                    for port in slots:
                        cpu.put(port, pad, 2)
                    cpu.run(0x87CCC9, hooks={0x8088CD: ignore, 0x808A7B: ignore}, limit=12000)
                    self.assertIn(0x849FE6, cpu.trace)
                    self.assertEqual([cpu.word(port) for port in slots], [0] * len(slots))
                    self.assertEqual((cpu.byte(0x1F48), cpu.word(0xBAD), cpu.byte(0xBAC)), (20, 1789, 0xA1))
                    self.assertEqual((cpu.word(0xBAA), cpu.byte(0xBBF), cpu.byte(0xBBB)), (0x1E, 0x91, 3))
                    cpu.d = 0xBA8
                    cpu.run(0x81829C)
                    self.assertEqual((cpu.word(0xBAA), cpu.byte(0xBBF) & 0x7F, cpu.byte(0xBBB)),
                                     (phase << 8 | 0x1E, image, ticks))

    def test_9ff2_shared_wait_action_indexes_two_different_motion_records(self):
        for action, call, upward, gravity in ((0x46, 0x849FF2, 1, 0), (0x1E, 0x849FE6, 0, 64)):
            for face in (0, 0x40):
                for deceleration in (0, 0x20):
                    cpu = self.probe(d=0xE68)
                    cpu.run(call)
                    cpu.d = 0xBA8
                    vx = (256 if face else -256) if action == 0x46 else 0
                    cpu.put(cpu.d + 5, 100, 2)
                    cpu.put(cpu.d + 8, 112, 2)
                    cpu.put(cpu.d + 31, deceleration)
                    cpu.put(cpu.d + 105, face)
                    cpu.run(0x81829C)
                    self.assertEqual((cpu.byte(cpu.d + 3), cpu.word(cpu.d + 20)), (2, 0xA3D7))
                    self.assertEqual(cpu.word(cpu.d + 26), vx % 65536)
                    self.assertEqual((cpu.word(cpu.d + 28), cpu.byte(cpu.d + 30)), (upward, gravity))
                    self.assertEqual((cpu.word(cpu.d + 4), cpu.word(cpu.d + 7)), (100 * 256, 112 * 256))
                    cpu.run(0x81829C)
                    self.assertEqual((cpu.word(cpu.d + 4), cpu.word(cpu.d + 7)),
                                     (100 * 256 + vx - deceleration, 112 * 256 - upward + gravity))
                    self.assertNotIn(0x848EEA, cpu.trace)
                    cpu.put(cpu.d + 94, 4)
                    cpu.run(0x81829C)
                    self.assertEqual((cpu.byte(cpu.d + 3), cpu.word(cpu.d + 20)), (4, 0xA378))
                    cpu.put(cpu.d + 94, 0)
                    cpu.run(0x81829C)
                    self.assertEqual(cpu.byte(cpu.d + 3), 4 if action == 0x46 else 0)
                    self.assertIn(0x848EEA, cpu.trace)

    def test_actor_player_setters_preserve_indices_bank_and_unrelated_status_bits(self):
        for caller, action in ((0x849FF2, 0x46), (0x84A014, 0x34), (0x84A01D, 0x38),
                               (0x84A026, 0x3C), (0x84A038, 0x40)):
            for status in (0, C | N | V | Z):
                cpu = self.probe(a=0xF0A5, x=0x81, y=0x17, p=status, d=0xE68)
                cpu.put(0xBAA, 0xFFFF, 2)
                cpu.put(0xC16, 0xAA)
                cpu.run(caller)
                self.assertEqual((cpu.a, cpu.x, cpu.y), (0xF000 | action, 0x81, 0x17))
                self.assertEqual((cpu.p & (C | N | V | Z), cpu.d, cpu.db), (status & (C | V), 0xE68, 0x86))
                self.assertEqual(cpu.word(0xBAA), action)
                self.assertEqual(cpu.byte(0xC16), action if action == 0x46 else 0xAA)

    def test_a014_sigma_ramp_uses_clock_parity_and_post_increment_equality(self):
        for initial_clock in (0, 1):
            cpu = self.probe(d=0xE68)
            cpu.put(cpu.d + 2, 14)
            cpu.put(0x1F2C, 0x80)
            cpu.run(0x88CD30, stop=(0x88CE81,))
            self.assertEqual(cpu.byte(cpu.d + 2), 14)
            cpu.put(0x1F2C, 0)
            cpu.run(0x88CD30, stop=(0x88CE81,))
            self.assertEqual((cpu.byte(cpu.d + 2), cpu.byte(0x1F7B)), (16, 4))
            for visit in range(1, 66):
                cpu.put(0xB9C, initial_clock + visit - 1)
                cpu.run(0x88CD30, stop=(0x88CEAA,))
                self.assertEqual(values(cpu, 0xCB, 3), (min(31, (initial_clock + visit) // 2),) * 3)
                self.assertEqual(0x84A014 in cpu.trace, visit == 48 - initial_clock)
                self.assertEqual(cpu.word(0xBAA), 0x34 if visit >= 48 - initial_clock else 0)

    def test_a014_negative_marker_is_consumed_one_visit_after_publication(self):
        for group in (0, 24):
            cpu = self.probe(d=0xBA8)
            cpu.put(cpu.d + 22, group)
            cpu.put(cpu.d + 5, 1152, 2)
            cpu.put(cpu.d + 8, 368, 2)
            cpu.put(0x1E4D, 1024, 2)
            cpu.put(0x1E50, 256, 2)
            cpu.run(0x84A014)
            for visit in range(1, 27):
                cpu.run(0x81829C)
                if visit == 8:
                    self.assertEqual((cpu.byte(cpu.d + 15), cpu.byte(cpu.d + 3)), (128, 2))
                if visit == 9:
                    self.assertEqual([cpu.word(pos) for pos in (0x1E5E, 0x1E60, 0x1E68, 0x1E6E)],
                                     [1024, 1024, 256, 256])
                    self.assertEqual((cpu.byte(cpu.d + 19), cpu.word(cpu.d + 20)), (254, 0xA345))
                    self.assertEqual((cpu.word(cpu.d + 26), cpu.word(cpu.d + 28)), (0, 2726))
                    self.assertEqual((cpu.byte(cpu.d + 48), cpu.byte(cpu.d + 100)), (4, 4))
                self.assertEqual(cpu.trace.count(0x8088CD), int(visit == 9))
                self.assertEqual(cpu.byte(cpu.d + 7) + 256 * cpu.word(cpu.d + 8), 368 * 256 - 2726 * max(0, visit - 9))
                if visit < 26:
                    self.assertEqual(cpu.byte(cpu.d + 2), 0x34)
                    self.assertEqual(cpu.byte(0x1F23), 0)
            self.assertEqual((cpu.word(cpu.d + 2), cpu.byte(0x1F23), cpu.p & C), (0x18, 255, C))

    def test_a014_exit_window_limits_are_checked_after_vertical_movement(self):
        for x, y, outside in ((-65, 0, True), (-64, 0, False), (319, 0, False), (320, 0, True),
                              (0, -65, True), (0, -64, False), (0, 287, False), (0, 288, True)):
            cpu = self.probe(d=0xBA8)
            cpu.put(cpu.d + 2, 0x434, 2)
            cpu.put(cpu.d + 5, x % 65536, 2)
            cpu.put(cpu.d + 8, (y + 1) % 65536, 2)
            cpu.put(cpu.d + 28, 256, 2)
            cpu.run(0x81829C)
            self.assertEqual(cpu.word(cpu.d + 8), y % 65536)
            self.assertEqual(cpu.word(cpu.d + 2), 0x18 if outside else 0x434)
            self.assertEqual(bool(cpu.p & C), outside)

    def test_a01d_parent_release_delays_survive_outgoing_overlay_failure(self):
        for full in (False, True):
            cpu = self.probe(d=0xE68)
            cpu.put(cpu.d + 3, 8)
            cpu.put(cpu.d + 51, 1)
            cpu.put(0xBD8, 1)
            cpu.put(0x1F3B, 2)
            cpu.put(0x1F7A, 5)
            for slot in range(0xE68, 0x1228, 64):
                cpu.put(slot, int(full or cpu.d == slot))
            for i in range(6):
                cpu.put(0x7EFFC0 + i, 100 + i)
            cpu.run(0x87CCB2)
            self.assertEqual(cpu.byte(cpu.d + 3), 10)
            self.assertEqual(cpu.byte(0xEB2), 0 if full else 0x4E)
            for step in range(1, 91):
                cpu.run(0x87CCB2)
                self.assertEqual(0x84A01D in cpu.trace, step == 30)
                self.assertEqual(cpu.byte(cpu.d + 3), 10 if step < 30 else 12 if step < 90 else 14)
                self.assertEqual(cpu.byte(cpu.d + 51), 30 - step if step < 30 else 90 - step)
                self.assertEqual((cpu.byte(0xBD8), cpu.byte(0x1F3B)), (1, 2) if step < 90 else (0, 0))
            self.assertEqual(values(cpu, 0x7FF008, 6), tuple(range(100, 106)))
            self.assertEqual(values(cpu, 0x7EFFC0, 6), values(cpu, 0x86EE20, 6))

    def test_a01d_player_exit_and_single_crystal_marker_with_full_pool(self):
        for group in (0, 24):
            for full in (False, True):
                cpu = self.probe(d=0xBA8)
                cpu.put(cpu.d + 22, group)
                cpu.put(cpu.d + 5, 443, 2)
                cpu.put(cpu.d + 8, 224, 2)
                cpu.put(cpu.d + 26, 47, 2)
                if full:
                    for slot in range(0x1928, 0x1D08, 32):
                        cpu.put(slot, 0x100, 2)
                cpu.run(0x84A01D)
                for visit in range(1, 60):
                    cpu.run(0x81829C)
                    self.assertEqual(cpu.word(cpu.d + 2), 0x138 if visit < 59 else 0)
                    self.assertEqual(cpu.byte(cpu.d + 15), 1 if visit == 9 else 128 if visit >= 58 else 0)
                    self.assertEqual(cpu.trace.count(0x819A89), int(visit == 10))
                    if visit == 10:
                        sites = [0x8088CD, 0x819A89, 0x808A7B, 0x8282D3, 0x848EEA]
                        self.assertEqual([a for a in cpu.trace if a in sites], sites)
                        self.assertEqual(cpu.word(0x1932), 0 if full else 0x2D10)
                        self.assertEqual(values(cpu, 0x7F839B, 1), (0 if full else 48,))
                        self.assertEqual(cpu.byte(0x7F829B), 0 if full else 8)
                        if not full:
                            self.assertEqual((cpu.word(0x192D), cpu.word(0x1930)), (443, 224))
                self.assertEqual((cpu.word(cpu.d + 5), cpu.word(cpu.d + 26)), (443, 47))

    def test_a026_floor_request_checks_only_primary_bit_and_player_does_not_retick(self):
        for helmet in (0, 1):
            for primary in (0, 2, 4, 0x84):
                cpu = self.probe(d=0xE68)
                cpu.put(cpu.d + 3, 4)
                cpu.put(0x1F99, helmet)
                cpu.put(0x1F49, 4)
                cpu.put(0xBD3, primary)
                cpu.put(0xBD4, 4)
                cpu.put(0xC16, 0x1E)
                cpu.run(0x88D672)
                if not primary & 4:
                    self.assertEqual((cpu.byte(cpu.d + 3), cpu.byte(0x1F49), cpu.word(0xBAA)), (4, 4, 0))
                    continue
                self.assertEqual((cpu.byte(cpu.d + 3), cpu.byte(0x1F49), cpu.word(0xBAA)), (6, 0, 0x3C))
                cpu.d = 0xBA8
                for visit in (1, 2, 3):
                    cpu.run(0x81829C)
                    self.assertEqual(cpu.trace.count(0x8195AA), int(visit == 1))
                    self.assertEqual((cpu.byte(cpu.d + 3), cpu.byte(cpu.d + 22)), (1, 0xA4 if helmet else 0x66))
                    self.assertEqual((cpu.word(cpu.d + 49), cpu.byte(0xC16)), (0xA886, 0x1E))
                    self.assertEqual((cpu.byte(cpu.d + 19), cpu.word(cpu.d + 20)), (8, 0xCFA0))
                    self.assertEqual([cpu.byte(a) for a in (0xC48, 0xC68, 0xC88)], [0xA5] * 3)

    def test_a026_actor_67_actual_sequence_requests_once_then_signals_partner(self):
        cpu = self.probe(d=0xE68)
        cpu.put(cpu.d + 10, 0x67)
        cpu.run(0x82827D)
        self.assertEqual(cpu.byte(cpu.d + 22), 0x52)
        cpu.put(cpu.d + 2, 0x16)
        cpu.put(cpu.d + 5, 0xAF0, 2)
        cpu.put(cpu.d + 8, 0x480, 2)
        cpu.put(0xBAD, 0xAD0, 2)
        cpu.put(0xBAC, 9)
        cpu.put(0xBAF, 11)
        markers = set()
        for tick in range(1, 323):
            cpu.run(0x83E866, stop=(0x83E86B,))
            self.assertEqual(0x84A061 in cpu.trace, 136 <= tick <= 147)
            self.assertEqual(0x84A026 in cpu.trace, tick == 182)
            if 0x83EECE in cpu.trace:
                markers.add(cpu.byte(cpu.d + 15) & 15)
            if tick == 182:
                self.assertLess(cpu.trace.index(0x84A026), cpu.trace.index(0x83EECE))
                self.assertEqual((cpu.byte(cpu.d + 15), cpu.byte(cpu.d + 19)), (0x50, 1))
                self.assertEqual((cpu.word(0xBAA), cpu.byte(0xBD8), cpu.byte(0xC16)), (0x3C, 0x30, 0x30))
                self.assertEqual((cpu.word(0xBAD), cpu.word(0xBB0)), (2721, 1161))
                self.assertEqual((cpu.byte(0xBAC), cpu.byte(0xBAF)), (9, 11))
            if tick == 262:
                self.assertEqual((cpu.byte(cpu.d + 3), cpu.byte(cpu.d + 52), cpu.word(cpu.d + 5)), (14, 60, 2865))
            self.assertEqual(cpu.byte(0x1F40), 16 if tick == 322 else 0)
        self.assertEqual(markers, set(range(0, 12, 2)))
        cpu.run(0x83E866, stop=(0x83E86B,))
        self.assertEqual(cpu.byte(cpu.d + 1), 2)
        cpu.put(0x1F42, 1)
        cpu.run(0x83E866, stop=(0x83E86B,))
        self.assertEqual(cpu.byte(cpu.d + 1), 4)

    def test_a026_actor_67_approach_edges_and_grip_signs(self):
        for x in (2735, 2736):
            cpu = self.probe(d=0xE68)
            cpu.put(cpu.d + 22, 0x52)
            cpu.put(0xBAD, x, 2)
            cpu.run(0x83EC91)
            self.assertEqual(cpu.byte(cpu.d + 3), 12 if x == 2735 else 2)
        for delta in (-9, -8, 7, 8):
            cpu = self.probe(d=0xE68)
            cpu.put(cpu.d + 3, 4)
            cpu.put(cpu.d + 5, 2800, 2)
            cpu.put(cpu.d + 22, 0x52)
            cpu.put(cpu.d + 19, 2)
            cpu.put(0xBAD, 2768 + delta, 2)
            cpu.run(0x83EC91)
            self.assertEqual(cpu.byte(cpu.d + 3), 6 if -8 <= delta < 8 else 4)
        for flags in (0x80, 0xC0):
            for i, (dx, dy) in enumerate(((45, 9), (41, 3), (22, -4), (46, 21), (22, -5), (22, -6))):
                cpu = self.probe(d=0xE68, p=C)
                cpu.put(cpu.d + 15, 0x40 + 2 * i)
                cpu.put(cpu.d + 51, flags)
                cpu.put(cpu.d + 5, 123, 2)
                cpu.put(cpu.d + 8, 4, 2)
                cpu.run(0x83EECE)
                self.assertEqual(cpu.word(0xBAD), 123 + (dx if flags & 0x40 else -dx))
                self.assertEqual(cpu.word(0xBB0), (4 + dy) % 65536)
                self.assertEqual((cpu.m, cpu.ix, cpu.x), (8, 8, 2 * i))

    def test_a026_actor_67_sign_precedes_exact_marker_and_grip(self):
        for marker in (0x10, 0x40, 0x50, 0x52, 0xD0):
            cpu = self.probe(d=0xE68)
            cpu.put(cpu.d + 3, 10)
            cpu.put(cpu.d + 22, 0x52)
            cpu.put(cpu.d + 19, 2)
            cpu.put(cpu.d + 15, marker)
            cpu.run(0x83EC91)
            self.assertEqual(0x84A026 in cpu.trace, marker == 0x50)
            self.assertEqual(0x83EECE in cpu.trace, marker in (0x40, 0x50, 0x52))
            self.assertEqual(cpu.byte(cpu.d + 3), 12 if marker == 0xD0 else 10)

    def test_a038_award_rechecks_ownership_only_on_the_sixtieth_visit(self):
        for old, final in ((0, 2), (3, 1), (0, 0), (2, 2)):
            cpu = self.probe(d=0xE68)
            cpu.put(cpu.d + 3, 10)
            cpu.put(cpu.d + 15, 128)
            cpu.put(0x1F99, old)
            cpu.put(0x1F31, 1)
            cpu.put(0x1F3B, 1)
            cpu.put(0xBAA, 0x13C, 2)
            cpu.put(0xC16, 0x1E)
            cpu.put(0xC38, 0x12FF, 2)
            cpu.put(0xC42, 0x1314, 2)
            for slot in range(0x1928, 0x1D08, 32):
                cpu.put(slot, 1)
            cpu.run(0x88D672)
            self.assertIn(0x8282D3, cpu.trace)
            self.assertEqual((cpu.byte(cpu.d + 3), cpu.byte(cpu.d + 52)), (12, 60))
            for visit in range(1, 60):
                cpu.run(0x88D672)
                self.assertEqual(cpu.byte(cpu.d + 52), 60 - visit)
                self.assertEqual((cpu.word(0xBAA), cpu.byte(0x1F99)), (0x13C, old))
            cpu.put(0x1F99, final)
            cpu.run(0x88D672, hooks={0x8087A2: ignore})
            self.assertEqual((cpu.byte(cpu.d + 1), cpu.byte(0x1F7D), cpu.byte(0x1F81)), (4, 3, 2))
            self.assertEqual(cpu.byte(0x1F99), final | 2)
            if final & 2:
                self.assertNotIn(0x84A038, cpu.trace)
                self.assertEqual((cpu.word(0xBAA), cpu.byte(0xC16), cpu.byte(0x1F31), cpu.byte(0x1F3B)), (0, 0, 0, 0))
                self.assertEqual((cpu.word(0xC38), cpu.word(0xC42)), (0x12FF, 0x1314))
            else:
                self.assertIn(0x84A038, cpu.trace)
                self.assertEqual((cpu.word(0xBAA), cpu.byte(0xC16), cpu.byte(0x1F31), cpu.byte(0x1F3B)), (64, 30, 1, 1))
                self.assertEqual((cpu.word(0xC38), cpu.word(0xC42), cpu.byte(0xC48)), (0, 0, 0x5D))

    def test_a038_forced_input_persists_one_merge_after_the_last_set(self):
        for old in (0, 0x81):
            cpu = self.probe(d=0xBA8)
            cpu.put(cpu.d + 140, old)
            cpu.put(0x1F99, old & 1 | 2)
            cpu.put(0x1F31, 1)
            cpu.put(0x1F3B, 1)
            cpu.put(0xC16, 0x1E)
            cpu.put(cpu.d + 53, 3)
            cpu.put(cpu.d + 103, 3)
            cpu.run(0x84A038)
            for visit in range(1, 262):
                cpu.put(cpu.d + 55, 0x3F)
                cpu.run(0x818154, stop=(0x818160,))
                self.assertEqual(cpu.byte(cpu.d + 55), old if visit < 3 else old | 64 if visit <= 201 else 0)
                if visit >= 260:
                    cpu.put(cpu.d + 89, 3)
                cpu.run(0x81829C)
                self.assertEqual(cpu.byte(cpu.d + 22), 24 if old else 0)
                self.assertEqual(cpu.byte(0xC16), 0)
                self.assertEqual(cpu.byte(cpu.d + 140), old if visit == 1 else old | 64 if visit < 201 else 0)
                self.assertEqual(cpu.byte(cpu.d + 139), 201 - visit if visit < 201 else 261 - visit)
                self.assertEqual((cpu.byte(0x1F31), cpu.byte(0x1F3B)), (1, 1) if visit < 261 else (0, 0))
                self.assertEqual(0x81942B in cpu.trace, visit == 260)
                if visit >= 260:
                    self.assertEqual(cpu.byte(cpu.d + 89), 0 if visit == 260 else 3)
            self.assertEqual(cpu.word(0xBAA), 0)


if __name__ == "__main__":
    unittest.main()
