"""X2 USA banks 01 through 03 and tracked HUD probes."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_placements import DIRECTORIES, decode_directory
from native_probe import C, N, V, Z, Probe


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


def ports(cpu, first, last):
    return [(a & 65535, v) for a, v in cpu.writes if first <= a & 65535 <= last and a >> 16 < 0x40]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Banks0103(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def assert_segments(self, p, base, value, capacity):
        rows = [(64 - 16 * i, 0x80) for i in range(value // 8)]
        if value % 8:
            rows.append((80 - 2 * value, 0x80))
        empty = (capacity - value) // 8
        rows.extend((64 - 2 * value - 16 * i, 0x82) for i in range(empty))
        rows.extend(((80 - 2 * capacity, 0x82), (64 - 2 * capacity, 0x84)))
        expected = [(base + 5 + 4 * i + j, v) for i, row in enumerate(rows) for j, v in enumerate(row)]
        self.assertEqual(ports(p, base, base + 35), expected)
        self.assertEqual((p.x, p.a, p.byte(1), p.p & (N | Z)), (4 * len(rows), 0x84, 64 - 2 * capacity, N))

    def test_d4bb_hp_update_all_heart_capacities_and_low_seven_bit_values(self):
        for capacity in range(16, 33, 2):
            p = self.probe(ix=16)
            p.put(0x1F22, 2)
            p.put(0x1FD1, capacity)
            for raw in range(128):
                p.put(0x9FF, 0x80 | raw)
                p.run(0xD4A7)
                health = min(raw, capacity)
                self.assert_segments(p, 0x6000, health, capacity)
                self.assertEqual((p.byte(0x9FF), p.word(0xE4), p.byte(0xE6)), (health, 16, 4))
                self.assertEqual(0xD520 in p.trace, raw >= capacity)
                self.assertLessEqual(p.x, 0x18)
            p.run(0xD4A7)
            self.assertEqual((p.pc, ports(p, 0x6000, 0x6203)), (0xD5D0, []))

    def test_d4bb_hp_initialization_covers_weapon_records_and_forces_update(self):
        p = self.probe(ix=16)
        p.put(0x9FF, 9)
        p.put(0x1FD1, 16)
        p.run(0xD4A7)
        self.assertEqual(ports(p, 0x6200, 0x6203), list(enumerate([0xAA] * 4, 0x6200)))
        writes = ports(p, 0x6000, 0x603F)
        self.assertEqual(writes[:64], list(enumerate([8, 224, 128, 0x34] * 16, 0x6000)))
        self.assertEqual(writes[64:66], [(0x6001, 80), (0x6002, 0x86)])
        self.assertEqual([v for a, v in p.writes if a == 0x0609FF], [0x89, 9])
        self.assertEqual((p.byte(0x1F22), p.trace.count(0xD504)), (0, 1))

    def test_d4bb_inverse_hide_order_and_idle_modes_leave_different_reservations(self):
        for mode in (4, 6, 8):
            p = self.probe(ix=16)
            p.put(0x1F22, mode)
            p.put(0xE4, 0x1234, 2)
            p.put(0xE6, 8)
            p.run(0xD4A7)
            self.assertEqual(ports(p, 0x6000, 0x603F), [(a, 224) for a in range(0x601D, 0x6000, -4)] if mode == 4 else [])
            self.assertEqual((p.word(0xE4), p.byte(0xE6)), (0x1234, 8) if mode == 8 else (16, 4))
            self.assertEqual(p.byte(0x1F22), mode)

    def test_d5e3_packed_meter_corrects_ownership_and_preserves_every_fraction(self):
        p = self.probe(ix=16)
        p.put(0x1F23, 2)
        for raw in range(256):
            selection = 2 + 2 * (raw % 11)
            p.put(0xA0B, selection)
            p.put(0x1FB8 + selection, raw | (raw << 8), 2)
            p.run(0xD5D1)
            self.assertEqual((p.y, p.byte(0x1FB8 + selection)), (selection, raw))
            if raw & 128:
                amount = min(raw & 63, 28)
                self.assert_segments(p, 0x601C, amount, 28)
                self.assertEqual((p.byte(0x1FB9 + selection), p.byte(2)), (64 | amount, amount))
                self.assertEqual(0xD635 in p.trace, raw & 63 >= 28)
            else:
                self.assertEqual((p.byte(0x1FB9 + selection), ports(p, 0x601C, 0x603F)), (raw, []))

    def test_d5e3_zero_selection_guard_is_only_on_initialization(self):
        p = self.probe(ix=16)
        p.put(0x1FB9, 0x81)
        p.run(0xD5D1)
        self.assertEqual((p.byte(0x1F23), p.byte(0x1FB9), p.pc), (6, 0x81, 0xD5ED))
        p.run(0xD5D1)
        self.assertEqual((p.pc, p.writes), (0xD6D0, []))
        p.put(0x1F23, 2)
        p.run(0xD5D1)
        self.assertEqual((p.y, p.byte(0x1FB9)), (0, 0x41))
        self.assert_segments(p, 0x601C, 1, 28)

    def test_d5e3_weapon_icon_y_belongs_to_the_first_hide_loop(self):
        p = self.probe(ix=16)
        p.put(0xA0B, 2)
        p.put(0x1FBB, 17)
        p.run(0xD5D1)
        writes = ports(p, 0x601C, 0x603F)
        self.assertEqual(writes[:36], list(enumerate([24, 224, 128, 0x36] * 9, 0x601C)))
        self.assertEqual(writes[36:38], [(0x601D, 80), (0x601E, 0x28)])
        self.assertEqual([v for a, v in p.writes if a == 0x061FBB], [0x91, 0x51])
        self.assertEqual((p.byte(0x1F23), p.byte(0x1FBB)), (0, 0x51))
        p.put(0x1F23, 4)
        p.run(0xD5D1)
        self.assertEqual(ports(p, 0x601C, 0x603F), [(a, 224) for a in range(0x603D, 0x6020, -4)])
        self.assertEqual(p.byte(0x1F23), 4)
        p.put(0x1F22, 4)
        p.run(0xD4A7)
        self.assertIn((0x601D, 224), ports(p, 0x6000, 0x603F))

    def test_8115_constructor_then_descending_clear_and_following_restore(self):
        p = self.probe(0xD18)
        for i in range(0x37F, 0x401):
            p.put(i, 0xE7)
        p.put(0xA1, 0xFF)
        p.run(0xBA87, stop={0xBA8F})
        self.assertEqual([a for a in p.trace if a in (0x018098, 0x018115)], [0x018098, 0x018115])
        self.assertEqual([a for a, _ in p.writes if 0x060380 <= a < 0x060400], list(range(0x0603FF, 0x06037F, -1)))
        self.assertEqual(span(p, 0x37F, 130), bytes([0xE7]) + bytes(128) + bytes([0xE7]))
        self.assertEqual((p.d, p.x, p.m, p.ix, p.byte(0xA1), p.p & (N | Z)), (0xD18, 255, 8, 8, 0, Z))
        p.put(0xD4C, 1)
        p.run(0xBAF9, stop={0xBB01})
        self.assertEqual((p.db, p.m, p.ix, p.byte(0xA1)), (6, 8, 8, 1))
        self.assertEqual([a for a, _ in p.writes if 0x380 <= a < 0x400], list(range(0x380, 0x400)))
        self.assertTrue(span(p, 0x380, 128) == read(self.image, 0x05F60A, 128))
        self.assertEqual((p.byte(0x37F), p.byte(0x400)), (0xE7, 0xE7))

    def test_8115_forces_byte_widths_but_only_the_counter_supplies_final_nz(self):
        for count, nz in ((0, 0), (127, N), (255, Z)):
            p = self.probe(0xD18, m=16, ix=16, a=0xA5B6, y=0x1234, p=C | V | Z)
            p.put(0xA1, count)
            p.run(0x018115)
            self.assertEqual((p.a, p.x, p.y, p.d, p.db, p.m, p.ix), (0xA5B6, 255, 0x34, 0xD18, 6, 8, 8))
            self.assertEqual((p.p & (C | V | Z | N), p.byte(0xA1)), (C | V | nz, (count + 1) & 255))

    def test_c2f6_unscaled_intervals_include_two_reversed_pairs_and_unaligned_word_loads(self):
        bounds = ((928, 1728), (0xC003, 0x1806), (1728, 792), (0x1806, 0xC003))
        for i, (left, right) in enumerate(bounds):
            for mode, magnitude in enumerate((64, 32, 128)):
                for x in (0, left - 1, left, left + 1, right - 1, right, 65535):
                    p = self.probe(0xD18, y=0xFE, p=V | C)
                    p.put(0x1F54, i)
                    p.put(0x1F53, mode)
                    p.put(0xD1D, x, 2)
                    p.put(0xD36, 0x55EE, 2)
                    p.run(0x01C2F6)
                    inside = left <= x < right
                    self.assertEqual((p.word(0xD36), p.x, p.y), (0x5500 | (magnitude if inside else 64), mode if inside else i, 254))
                    self.assertEqual((p.d, p.db, p.m, p.ix, p.p & (C | V)),
                                     (0xD18, 6, 8, 8, V | (C if x >= left and x >= right else 0)))
                    self.assertEqual(0x01C312 in p.trace, inside)
                    if inside:
                        self.assertEqual(p.p & (N | Z), magnitude & N)

    def test_c2f6_stage_one_intersection_uses_current_actor_position(self):
        rows = decode_directory(self.image, DIRECTORIES["X2"])[1][2]
        actors = [row for row in rows if row.kind == 3 and row.selector == 0x11]
        fields = [row for row in rows if row.kind == 1 and row.selector == 0x1B]
        self.assertEqual((len(actors), {row.parameter for row in fields}), (15, set(range(4))))
        for field in fields:
            p = self.probe(0x1818)
            p.put(0x1823, field.parameter)
            p.run(0x29D003, stop={0x29D01B})
            self.assertEqual(p.byte(0x1F54), field.parameter)
            p.d = 0xD18
            p.put(0x1F53, 1)
            hits = []
            for row in actors:
                p.put(0xD1D, row.x, 2)
                p.put(0xD20, row.y, 2)
                p.run(0x01BE21, stop={0x01BE28})
                if p.byte(0xD36) == 32:
                    hits.append(row.index)
            self.assertEqual(hits, [13, 14, 17, 18, 37, 40, 41] if field.parameter == 0 else [])

    def test_c2f6_field_owner_can_leave_player_gravity_at_default_and_accelerate_actor(self):
        p = self.probe(0x1818)
        p.run(0x29D003, stop={0x29D01B})
        p.put(0x181B, 2)
        p.put(0x9DD, 1728, 2)
        p.run(0x29D02D, stop={0x29D0B8})
        self.assertEqual((p.byte(0x1F53), p.byte(0x9F6)), (1, 64))
        p.d = 0xD18
        p.put(0xD1D, 1696, 2)
        p.put(0xD1A, 0x0204, 2)
        p.run(0x01BE21, stop={0x01BF41}, hooks={0x08CD5E: lambda cpu: None})
        self.assertEqual(p.byte(0xD36), 32)
        self.assertEqual((p.word(0xD34), p.word(0xD1F), p.byte(0x9F6)), (0xFFE0, 32, 64))

    def test_dc7e_post_phase_descriptor_replaces_stale_data_even_after_release(self):
        for mode, owned, attached, active, descriptor in (
                (0, 0, 1, 1, 0xE357), (0, 0x10, 1, 0, 0xE282), (4, 0, 0, 0, 0xE357), (4, 0, 255, 0, 0xE282)):
            p = self.probe(0x1518)
            p.put(0x1518, 1)
            p.put(0x1519, mode)
            p.put(0x1523, 0x10)
            p.put(0x1538, 0xA55A, 2)
            p.put(0x1540, attached)
            p.put(0x1FD0, owned)
            p.run(0x01DA9E)
            self.assertEqual((p.byte(0x1518), p.word(0x1538)), (active, descriptor))
            self.assertEqual((p.d, p.db, p.m, p.ix, p.x, p.p & (N | Z)), (0x1518, 6, 8, 8, descriptor & 255, N))
            self.assertEqual(0x00DB5C in p.trace, not active)
            self.assertGreater(p.trace.index(0x01DC7E), p.trace.index(0x01DAA3))

    def test_dc7e_every_nonzero_attachment_uses_the_wider_shorter_descriptor(self):
        for flag in range(256):
            p = self.probe(0x1518, y=42, p=C | V)
            p.put(0x1540, flag)
            p.run(0x01DC7E)
            descriptor = p.word(0x1538)
            self.assertEqual((p.a, p.y, p.p & (C | V)), (flag, 42, C | V))
            self.assertEqual(read(self.image, 0x060000 | descriptor, 4),
                             bytes((0, 0, 16, 6)) if flag else bytes((0, 0, 6, 8)))

    def test_dc7e_following_contact_uses_inclusive_half_extents_and_player_gate(self):
        for flag, half_x, half_y in ((0, 6, 8), (1, 16, 6)):
            for side in (-1, 1):
                for dx, dy, health, stop, hit in ((0, 0, 1, 0, 1), (1, 0, 1, 0, 0), (0, 1, 1, 0, 0),
                                                   (0, 0, 128, 0, 0), (0, 0, 1, 1, 0)):
                    p = self.probe(0x1518)
                    p.put(0x1540, flag)
                    p.run(0x01DC7E)
                    p.put(0x9F8, 0x100, 2)  # Synthetic point in the low WRAM mirror.
                    p.put(0x9DD, 256, 2)
                    p.put(0x9E0, 256, 2)
                    p.put(0x151D, 256 + side * (half_x + dx), 2)
                    p.put(0x1520, 256 + side * (half_y + dy), 2)
                    p.put(0x9FF, health)
                    p.put(0x1F1D, stop)
                    p.run(0x01DBD7, stop={0x01DBE6})
                    self.assertEqual((p.byte(0x151A), p.byte(0x1F4F)), (hit * 6, hit * 6))
                    self.assertEqual(0x08D865 in p.trace, bool(health & 127 and not stop))

    def test_a305_no_grade_animation_during_turn_jump_or_equal_grades(self):
        for flags in (2, 0x40, 0x42, 0x80, 0x82, 0xC0):
            p = self.probe(0xCC8)
            p.put(0xCD8, flags)
            p.put(0xCFD, 0x0404 if flags == 0x40 else 0x0104, 2)
            p.put(0xCFC, 0x16)
            p.run(0x02A0A0, stop={0x02A0A6})
            self.assertEqual((p.byte(0xCFC), 0x02A619 in p.trace, p.byte(0xA53)), (0x16, False, 0))

    def test_a305_grade_targets_shift_the_current_pose_even_between_two_slopes(self):
        for grade, prior, base, pose in ((4, 0, 0x16, 0x10), (3, 4, 0x10, 0x16),
                                         (2, 1, 0x16, 0x1C), (4, 0, 0x19, 0x13), (1, 4, 0x13, 0x19)):
            for flags in (0, 0x40):
                p = self.probe(0xCC8)
                p.put(0xCD8, flags)
                p.put(0xCFD, grade | prior << 8, 2)
                p.put(0xCFC, base)
                p.put(0xCDE, 0x22)
                p.put(0x9DB, 0x71)
                p.run(0x02A305)
                pointer = p.word(0xCDC)
                self.assertEqual((p.byte(0xCFC), p.trace.count(0x08C690)), (pose, 1))
                self.assertEqual((p.byte(0xA53), p.byte(0x9DB)), ((0x7F if grade == 4 else 0x7B), 0) if flags else (0, 0x71))
                self.assertEqual((p.p & V, p.m, p.ix), (flags, 8, 8))
                p.a = pose
                p.run(0x08C690)
                self.assertEqual(p.word(0xCDC), pointer)

    def test_a305_pose_arithmetic_wraps_before_dispatch(self):
        for grade, pose, new_pose in ((4, 0, 250), (0, 255, 5)):
            p = self.probe(0xCC8, p=C)
            p.put(0xCFD, 0x0200 | grade, 2)
            p.put(0xCFC, pose)
            requests = []
            p.run(0x02A305, hooks={0x08C690: lambda c: requests.append((c.a & 255, c.byte(0xCFC)))})
            self.assertEqual(requests, [(new_pose, new_pose)])

    def test_a5e3_opposite_direction_and_asymmetric_turn_thresholds(self):
        for facing, mask, delta in ((0, 1, 96), (64, 2, -96)):
            for held in range(4):
                for airborne in (0, 1):
                    for speed in (-32768, -513, -512, -511, 0, 511, 512, 513, 32767):
                        p = self.probe(0xCC8, p=C | V)
                        p.put(0xCFB, facing)
                        p.put(0xD00, held)
                        p.put(0xCE2, speed, 2)
                        p.put(0xCF7, airborne)
                        p.put(0xCCA, 0x3404, 2)
                        p.run(0x02A5E3)
                        slow = -512 <= speed < 512
                        turn = held & mask and slow and not airborne
                        expected = speed + delta if held & mask and not slow else speed
                        self.assertEqual((p.word(0xCCA), p.word(0xCE2)), (10 if turn else 0x3404, expected & 65535))
                        self.assertEqual((p.d, p.db, p.m, p.ix), (0xCC8, 6, 8, 8))

    def test_a5e3_ground_turn_request_can_be_replaced_by_a_crest_and_then_a_jump(self):
        for edge in (0, 128):
            p = self.probe(0xCC8)
            p.run(0xCE41, limit=1400)
            p.put(0x7F5E, 0)
            p.put(0x7F80, 0x123, 2)  # Device output supplied separately.
            p.put(0xD00, 2)
            p.put(0xCFB, 64)
            p.put(0xCDE, 0x22)
            p.put(0xCFD, 0x0204, 2)
            p.put(0xCD8, 0x44)
            p.put(0xCE1, 4)
            p.put(0xD02, edge)
            p.run(0x02A179, stop={0x02A188})
            self.assertEqual([v for a, v in p.writes if a == 0xCCA], [10, 6, 6] if edge else [10, 6])
            self.assertEqual((p.word(0xCCA), p.word(0xCE4)), (6, 0x56A if edge else 0x123))
            self.assertIn(0x7E2683, p.trace)

    def test_a5e3_fall_and_rise_set_the_air_lock_but_landing_reopens_the_turn(self):
        for entry, flags, phase, lock in ((0x02A19D, 8, 8, 1), (0x02A1D1, 0, 8, 1), (0x02A1D1, 4, 10, 0)):
            p = self.probe(0xCC8)
            p.put(0xCCA, 0x0108, 2)
            p.put(0xD00, 1)
            p.put(0xCE1, flags)
            p.put(0xCDB, 5)
            p.run(entry)
            self.assertEqual((p.byte(0xCCA), p.byte(0xCF7), p.trace.count(0x02A5E3)), (phase, lock, 1))

    def test_road_rider_landing_subtracts_horizontal_acceleration_before_the_first_drive(self):
        for speed in (0, 768, -768):
            p = self.probe(0xD18)
            p.put(0xD1A, 4)
            p.put(0xD1B, 1)
            p.put(0xD31, 4)
            for offset, value in ((5, 2814), (8, 5043), (26, speed), (28, -448), (30, 64)):
                p.put(0xD18 + offset, value & 65535, 2)
            p.run(0x02A9E5, stop={0x02AA12})
            self.assertIn(0x00D919, p.trace)
            self.assertEqual((0, 0, 0x2000), (p.word(0xD1A), p.word(0xD34), p.word(0xD36)))
            self.assertEqual((speed - 32) & 65535, p.word(0xD32))
            self.assertEqual(2814 * 256 + speed - 32, p.word(0xD1D) * 256 + p.byte(0xD1C))
            self.assertEqual(5043, p.word(0xD20))

    def test_aa45_speed_correction_includes_the_tie_on_the_right_side(self):
        for facing in (0, 64):
            for player_x in (99, 100, 101):
                for vx in (-32768, -1025, -1024, -1023, 0, 1023, 1024, 1025, 32767):
                    p = self.probe(0xD18)
                    p.put(0xD1D, 100, 2)
                    p.put(0x9DD, player_x, 2)
                    p.put(0xD4B, facing)
                    p.put(0xD32, vx, 2)
                    p.run(0x02AA45)
                    side = 64 if player_x >= 100 else 0
                    change = side != facing and not -1024 <= vx < 1024
                    expected = vx + ((-96 if facing else 96) if change else 0)
                    self.assertEqual((p.word(0xD32), p.x, p.m, p.ix), (expected & 65535, side, 8, 8))
                    self.assertEqual(0x02AA6E in p.trace, change)

    def test_aa17_grade_reload_occurs_after_braking_and_before_the_crest(self):
        for grade in range(5):
            for previous in range(5):
                p = self.probe(0xD18)
                p.put(0xD1D, 100, 2)
                p.put(0x9DD, 99, 2)
                p.put(0xD4B, 64)
                p.put(0xD32, 1024, 2)
                p.put(0xD4D, grade | previous << 8, 2)
                p.put(0xD2E, 0x22)
                p.put(0xD4C, 0xAB)
                p.run(0x02A986, stop={0x02A98F})
                self.assertEqual((p.word(0xD32), p.byte(0xD4C)), (928, 0xAB))
                self.assertEqual(0x08C690 in p.trace, grade != previous)
                if grade != previous:
                    self.assertLess(p.trace.index(0x02AA6E), p.trace.index(0x08C690))
                    self.assertEqual(p.word(0xD2C), 0xB46F if grade == 4 else 0xB474)
                else:
                    self.assertEqual((p.word(0xD2C), p.p & Z), (0, Z))

    def test_refleczer_spends_the_first_visit_initializing_before_the_shot_clock(self):
        d = 0xD18
        for variant in range(8):
            p = self.probe(d)
            p.put(d, 1)
            p.put(d + 10, 0x44)
            p.put(d + 11, variant)
            p.run(0x2FF653)
            self.assertEqual((p.byte(d + 1), p.byte(d + 2), p.byte(d + 52)), (2, 0, 1))
            self.assertEqual((p.byte(d + 23) & 127, p.byte(d + 19)), (8 if variant >= 4 else 0, 16))
            shots = []
            for visit in range(2, 160):
                p.run(0x2FF6DE if not p.byte(d + 2) else 0x2FF6F2)
                if 0x2FF719 in p.trace:
                    shots.append(visit)
            self.assertEqual(shots, [50, 158], variant)

    def test_c11b_refleczer_six_descending_requests_with_zero_to_six_free_slots(self):
        slots = range(0x1818, 0x1D18, 32)
        for free in range(7):
            p = self.probe(0xD18)
            p.put(0x9D6, 0x1234, 2)
            p.put(0xD29, 0x4A)
            p.put(0xD1D, 0xFE12, 2)
            p.put(0xD20, 0x789A, 2)
            for i, d in enumerate(slots):
                p.put(d, 0 if i < free else 0x100, 2)
                p.put(d + 2, 0xAA)
                p.put(d + 4, 0xCC)
                p.put(d + 7, 0xBB)
                p.put(d + 12, 0xFFFF, 2)
            p.run(0x2FF6C1, stop={0x2FF6CF}, limit=3000)
            self.assertEqual([p.trace.count(a) for a in (0x02C11B, 0xDA97, 0x08CB42)], [6, 6, free])
            self.assertEqual((p.x, p.d, p.db, p.m, p.ix, p.word(0)), (255, 0xD18, 6, 8, 8, 0x3703))
            self.assertEqual([v for a, v in p.writes if a == 0x060000], [64, 64, 63, 63, 4, 3])
            for i, d in enumerate(slots[:free]):
                param = [0xC0, 0xC0, 0xBF, 0xBF, 0x84, 0x83][i]
                self.assertEqual((p.word(d), p.word(d + 10), p.word(d + 12)), (1, (param << 8) | 0x37, 0))
                self.assertEqual((p.word(d + 5), p.word(d + 8)), (0xFE12, 0x789A))
                self.assertEqual([p.byte(d + j) for j in (2, 4, 7, 17)], [0xAA, 0xCC, 0xBB, (10, 74, 10, 74, 10, 74)[i]])
            self.assertEqual((p.word(slots[free]), p.word(slots[free] + 12)), (0x100, 0xFFFF))

    def test_c11b_high_parameter_bit_survives_and_child_consumes_two_more_draws(self):
        for param in (0x40, 0xC0):
            p = self.probe(0xD18, a=param)
            p.run(0x02C11B)
            self.assertEqual((p.word(0x1822), p.trace.count(0x08CB42)), (0xC037, 1))
            p.d = 0x1818
            p.run(0x01F068, stop={0x01F0DF})
            self.assertEqual((p.word(0x1826), p.word(0x1836), p.trace.count(0x08CB42)), (0xED34, 0x30, 2))

    def test_a5e3_turn_entry_and_animation_sign_flip_facing_once(self):
        for grade, marker, pose in ((4, 0x80, 0x10), (2, 0x7B, 0x16)):
            p = self.probe(0xCC8)
            p.put(0xCD8, 0x40)
            p.put(0xCCA, 10)
            p.put(0xCDE, 0x22)
            p.put(0xD04, 12)
            requests = []
            p.run(0x02A208, stop={0x02A228}, hooks={0x8549: lambda c: requests.append(c.a & 255)})
            self.assertEqual((p.byte(0xCD8), p.byte(0xD04), p.byte(0xA53), p.byte(0xCCB)), (0xC0, 0, 0x80, 1))
            self.assertEqual(requests, [0x75])
            p.put(0xCD7, 0)
            p.run(0x02A208, stop={0x02A258})
            self.assertEqual((p.byte(0xCFB), p.byte(0xCD8)), (0, 0xC0))
            p.put(0xCD7, 128)
            p.run(0x02A208, stop={0x02A258}, hooks={0x08D6FA: lambda c: setattr(c, "a", grade)})
            self.assertEqual((p.byte(0xCFB), p.byte(0xCD8), p.word(0xCCA), p.byte(0xA53), p.byte(0xCFC)),
                             (0x40, 0x40, 4, marker, pose))

    def test_8ab1_wraparound_clear_gate_is_wider_than_the_sprite_queue(self):
        for cam in (0, 0xFFF0):
            for dx in (-129, -128, 0, 383, 384):
                for dy in (-129, -128, 0, 351, 352):
                    p = self.probe(0xCC8, x=0x17, y=0x29)
                    p.put(0x1E5D, cam, 2)
                    p.put(0x1E60, cam, 2)
                    p.put(0xCCD, cam + dx, 2)
                    p.put(0xCD0, cam + dy, 2)
                    p.put(0xCD6, 0x81)
                    p.run(0x038AB1)
                    reject_x = not -128 <= dx < 384
                    outside = reject_x or not -128 <= dy < 352
                    self.assertEqual((p.p & C, 0x038AC2 in p.trace), (int(outside), not reject_x))
                    self.assertEqual((p.a, p.m, p.ix, p.x, p.y), ((dx if reject_x else dy) + 128 & 65535, 8, 8, 23, 41))
                    self.assertEqual((p.byte(0xCD6), p.writes), (0x81, []))

    def test_8ab1_caller_retires_only_outside_the_extended_rectangle(self):
        for dx in (-129, -128, 383, 384):
            p = self.probe(0xCC8)
            for offset in (0, 2, 14):
                p.put(p.d + offset, 0x7777, 2)
            p.put(p.d + 5, dx, 2)
            p.run(0x038070, stop={0x03807A})
            outside = dx in (-129, 384)
            self.assertEqual((p.pc, 0xDB5C in p.trace), (0x038079 if outside else 0x03807A, outside))
            self.assertEqual([p.word(p.d + offset) for offset in (0, 2, 14)], [0 if outside else 0x7777] * 3)

    def test_8b11_mounted_effect_batches_abort_independently_and_preserve_last_link(self):
        expected = [(0x2B, n) for n in range(0x38, 0x41)] + [(0x37, 0), (0x37, 1)] + [(0x2B, 0x40), (0x2B, 0x3F)] * 4
        for free in range(20):
            p = self.probe(0xD18)
            p.put(0xD28, 64)
            p.put(0xD29, 0x51)
            p.put(0xD4B, 0x40)
            p.put(0xD1D, 0xABCD, 2)
            p.put(0xD20, 0x4321, 2)
            p.put(0x9D6, 0x1234, 2)
            for i, d in enumerate(range(0x1818, 0x1D18, 32)):
                p.put(d, 0 if i < free else 0x100, 2)
                p.put(d + 12, 0xABBA, 2)
                p.put(d + 31, 0xFF)
            commands = []
            p.run(0x039C9B, hooks={0x851E: lambda c: commands.append(c.a & 255)}, limit=6000)
            self.assertEqual((commands, p.byte(0xD4C), p.byte(0xD1A)), ([0x29], 30, 1))
            self.assertEqual([a for a in p.trace if a in (0x038B11, 0x038B02, 0x038B7C)], [0x038B11, 0x038B02, 0x038B7C])
            self.assertEqual(p.trace.count(0xDA97), free + sum(free < n for n in (9, 11, 19)))
            self.assertEqual((p.trace.count(0x08CB42), p.trace.count(0x08E2D4)), (2 * free, free))
            self.assertEqual((p.m, p.ix, p.d, p.db), (8, 8, 0xD18, 6))
            for i, (effect, param) in enumerate(expected[:free]):
                d = 0x1818 + 32 * i
                self.assertEqual((p.byte(d), p.byte(d + 10), p.byte(d + 11)), (1, effect, param))
                self.assertEqual((p.word(d + 5), p.word(d + 8), p.word(d + 30)), (0xABCD, 0x4321, 48))
                self.assertEqual((p.word(d + 12), p.byte(d + 17)), (0, 0x70) if i < 11 else (0xABBA, 0x51))

    def test_8b02_counter_and_8b7c_velocity_rows_take_two_separate_word_draws(self):
        for entry, count, first in ((0x038B11, 9, 0x06B2C8), (0x038B02, 2, 0x06B2C8), (0x038B7C, 8, 0x06B2D8)):
            for x in range(4):
                for y in range(4):
                    p = self.probe(0xD18)
                    draws = iter((2 * x, 2 * y) * count)

                    def choose(c):
                        self.assertEqual((c.m, c.ix), (16, 16))
                        c.a = 0xFFF9 | next(draws)

                    p.run(entry, hooks={0x851E: lambda c: None, 0x08CB42: choose}, limit=3000)
                    self.assertEqual((p.y, p.p & (N | Z), p.m, p.ix, next(draws, None)), (255, N, 8, 8, None))
                    for i in range(count):
                        d = 0x1818 + 32 * i
                        self.assertEqual(p.word(d + 26), p.word(first + 2 * x))
                        self.assertEqual(p.word(d + 28), p.word(first + 8 + 2 * y))

    def test_8b7c_unmounted_skip_and_alternate_caller_without_id_37(self):
        p = self.probe(0xD18)
        p.run(0x039C9B)
        self.assertEqual((p.byte(0xD4C), p.trace.count(0xDA97)), (1, 0))
        p = self.probe(0xCC8)
        p.run(0x0389E1, hooks={0x851E: lambda c: None}, limit=4500)
        self.assertEqual((p.byte(0xCF4), p.trace.count(0xDA97), p.trace.count(0x08CB42)), (30, 17, 34))
        self.assertEqual([p.byte(0x1822 + 32 * i) for i in range(17)], [0x2B] * 17)
        self.assertNotIn(0x038B02, p.trace)

    def searchlight(self, parity):
        p = self.probe()
        p.run(0x801A, stop={0x8047}, limit=4000)
        p.run(0xCE41, limit=1400)
        p.put(0x7F5E, 0)
        p.d = 0xD58
        p.run(0x039119)
        self.assertEqual(span(p, 0x8ED, 14), read(self.image, 0x06CD10, 14))
        p.put(0x9CC, parity)
        p.put(0x1E5D, 0x0142, 2)
        p.put(0x1E60, 0x0361, 2)
        p.put(p.d + 5, 0xFFF8, 2)
        p.put(p.d + 8, 0x07EC, 2)
        p.put(p.d + 0x1E, 1)
        p.put(p.d + 0x1F, 128)
        for i in range(226):
            p.put(0x6800 + i, i)
            p.put(0x6900 + i, 255 - i)
        for page in range(4):
            p.put(0x7FE000 + 256 * page, 0xA5)
            p.put(0x7FE0E2 + 256 * page, 0x27)
        return p

    def test_9671_mvn_counts_parity_destinations_and_status_restore(self):
        for parity in (0, 1):
            p = self.searchlight(parity)
            p.p |= C | V | Z
            saved = p.p
            p.run(0x039671)
            self.assertEqual((p.d, p.db, p.p, p.a, p.x, p.y), (0xD58, 6, saved, 0xFFFF, 0x2C + parity * 14, 0x6A))
            self.assertEqual([p.trace.count(pc + 0x26 * parity) for pc in (0x039686, 0x039692, 0x03969E)], [226, 226, 14])
            first = 0x7FE000 + 512 * parity
            self.assertEqual(span(p, first, 226), bytes(range(226)))
            self.assertEqual(span(p, first + 256, 226), bytes(255 - i for i in range(226)))
            self.assertEqual((p.byte(first + 226), p.byte(first + 482), p.byte(first ^ 512)), (0x27, 0x27, 0xA5))
            self.assertEqual(span(p, 0x95C, 14), read(self.image, 0x06CD1E + 14 * parity, 14))
            for i in range(2):
                row = 0x95C + 7 * i
                self.assertEqual((p.byte(row), p.byte(row + 3), p.byte(row + 6)), (0xF0, 0xF1, 0))
                self.assertEqual((p.word(row + 1), p.word(row + 4)), (first + 256 * i & 65535, first + 256 * i + 112 & 65535))

    def test_9671_active_paths_submit_command_before_copy_then_arm_two_indirect_channels(self):
        for narrow in (False, True):
            for parity in (0, 1):
                p = self.searchlight(parity)
                p.put(0xC9, 0x7F)
                p.put(0xCA, 0x10)
                p.put(0x1F3F, 0x4F)
                requests = []
                start, stop = (0x0392E9, 0x039331) if narrow else (0x039233, 0x03924F)
                p.run(start, stop={stop}, hooks={0x851E: lambda c: requests.append(c.a & 255)})
                self.assertEqual(requests, [0x2D] if narrow and not parity else [])
                self.assertLess(p.trace.index(0x7E2683), p.trace.index(0x039671))
                self.assertEqual((p.byte(0x8ED), p.byte(0x8F4), p.byte(0x1F3F)), (1, 1, 0xCF))
                self.assertEqual((p.byte(0xC5), p.byte(0xC6), p.byte(0xC8), p.byte(0xC9), p.byte(0xCA)),
                                 (0x22 if narrow else 0, 2, 0 if parity else 0x22, 0x83, 0x30))
                self.assertEqual(ports(p, 0x7F4D, 0x7F4F), [(0x7F4D, 2), (0x7F4E, 0), (0x7F4F, 0x22)])
                params = dict(ports(p, 0x7F80, 0x7F94))
                words = [params[i] | params[i + 1] << 8 for i in range(0x7F80, 0x7F95, 3)]
                self.assertEqual(words, [0x142, 0x361, 15, 0x804] + ([1, 1, 256] if narrow else [0xFFF1, 17, 0]))
                self.assertEqual([params[i] for i in range(0x7F82, 0x7F95, 3)], [0] * 7)
                p.d = 0
                p.run(0x7E2303, stop={0x7E2334})
                self.assertEqual(ports(p, 0x420C, 0x420C), [(0x420C, 0), (0x420C, 12)])
                self.assertEqual(span(p, 0x90C, 14), span(p, 0x95C, 14))
                for base, dest, low in ((0x4330, 0x26, 12), (0x4320, 0x27, 19)):
                    self.assertEqual(ports(p, base, base + 15),
                                     [(base + i, v) for i, v in zip((0, 1, 2, 3, 4, 7), (64, dest, low, 9, 0, 127))])

    def test_963f_retirement_copies_without_reenabling_and_restores_saved_color_bytes(self):
        for entry, stop, do_copy in ((0x03913D, 0x039155, True), (0x039219, 0x039233, False), (0x0392CF, 0x0392E9, False)):
            p = self.searchlight(0)
            for addr in (0x8ED, 0x8F4, 0xC5, 0xC6, 0xC8, 0xC9, 0x1F3F):
                p.put(addr, 0xBD)
            p.put(0xCA, 0x7C)
            p.put(0x1F5F, 0xA315EF, 3)
            p.run(entry, stop={stop})
            self.assertEqual(ports(p, 0x2126, 0x212F), [(0x2127, 0), (0x2126, 255), (0x212E, 23), (0x212F, 19)])
            self.assertEqual((p.byte(0x8ED), p.byte(0x8F4), p.byte(0xC5), p.byte(0xC6), p.byte(0xC8)), (0, 0, 0, 0, 0))
            self.assertEqual((p.byte(0xC9), p.byte(0xCA), p.byte(0x1F3F), p.word(0x1FA8)), (13, 0x7C, 0x3D, 0x1317))
            self.assertEqual(span(p, 0xCB, 3), span(p, 0x1F5F, 3))
            self.assertEqual(0x039671 in p.trace, do_copy)
            p.d = 0
            p.run(0x7E2303, stop={0x7E2334})
            self.assertEqual(ports(p, 0x420C, 0x420C), [(0x420C, 0), (0x420C, 0)])

    def test_9671_heading_reverses_at_upper_equality_or_strictly_below_lower(self):
        for old, turn, expected_turn in ((222, 1, 1), (223, 1, -1), (33, -1, -1), (32, -1, 1)):
            p = self.probe(0xD58)
            p.put(p.d + 0x1F, old)
            p.put(p.d + 0x1E, turn)
            p.put(p.d + 0x37, 255)
            p.run(0x039498)
            self.assertEqual((p.byte(p.d + 31), p.byte(p.d + 30)), (old + turn, expected_turn & 255))
            self.assertEqual(p.byte(p.d + 55), 255 if turn == expected_turn else 0)

    def test_b4ac_saved_high_byte_and_wrapping_word_steps(self):
        for angle in (0, 1, 0x7FFF, 0x8000, 0x80FE, 0xFFFF):
            for speed in (-32768, -17, -16, 0, 16, 17, 32767):
                p = self.probe(0xD18, p=C)
                p.put(0x1F53, angle, 2)
                p.put(0xD50, speed, 2)
                p.run(0x03B4AC)
                step = speed + (16 if angle < 0x8000 else -16) & 65535
                result = angle + step & 65535
                self.assertEqual((p.byte(0xD55), p.word(0xD50), p.word(0x1F53)), (angle >> 8, step, result))
                self.assertEqual((p.p & (N | Z | C), p.m, p.ix),
                                 ((N if result & 32768 else 0) | (Z if not result else 0) | (C if angle + step > 65535 else 0), 8, 8))

    def test_b4ac_seven_accelerating_crossings_and_deferred_draw(self):
        p = self.probe(0xD18)
        p.put(0xD4D, 128)
        p.run(0x03AC17)
        self.assertEqual((p.word(0x1F53), p.word(0xD50), p.byte(0xD4E), p.byte(0xD1B)), (32768, 0, 7, 2))
        crossings = []
        for visit in range(1, 350):
            p.run(0x03AC17, stop={0x03B309})
            self.assertNotIn(0x08CB42, p.trace)
            if 0x03B4F5 in p.trace:
                crossings.append((visit, p.word(0xD50)))
        self.assertEqual(crossings, [(1, -144 & 65535), (19, 272), (53, -400 & 65535), (103, 528),
                                     (169, -656 & 65535), (251, 784), (349, -912 & 65535)])
        self.assertEqual(p.byte(0xD4E), 0)
        before = p.word(0x1F53)
        for rng in range(4):
            p.put(0xD1B, 2)
            p.put(0xD4E, 0)
            p.run(0x03AC17, hooks={0x08CB42: lambda c: setattr(c, "a", 0xFC | rng)})
            self.assertEqual((p.byte(0xD4E), p.byte(0xD1B), p.word(0x1F53)), (rng + 2, 4, before))

    def test_b4ac_phase_four_consumes_the_previous_crossing_but_still_moves_and_sheds(self):
        for count, previous, rng, expected_count, phase in ((2, 0, 0, 2, 4), (2, 0x80, 0, 1, 4),
                                                           (1, 0x80, 0, 0, 6), (1, 0x80, 255, 0, 6)):
            p = self.probe(0xD18)
            p.put(0xD1B, 4)
            p.put(0xD4E, count)
            p.put(0xD55, previous)
            p.put(0x1F53, 0x7FFF, 2)
            p.put(0xD1D, 250, 2)
            p.put(0xD20, 450, 2)
            p.run(0x03AC17, stop={0x03B309}, hooks={0x08CB42: lambda c: setattr(c, "a", rng)})
            self.assertEqual((p.byte(0xD4E), p.byte(0xD1B), p.byte(0xD4C)),
                             (expected_count, phase, (rng & 31) + 1 if phase == 6 else 0))
            self.assertEqual((p.word(0x1F53), p.word(0xD50), p.byte(0xD55)), (0x800F, 16, 0x7F))
            self.assertEqual((p.byte(0x1322), p.word(0x131D), p.word(0x1320), p.word(0x1350)), (0x22, 250, 438, 0xD18))

    def test_b4ac_standalone_crossing_does_not_saturate_either_sign(self):
        for step, boosted in ((0, 128), (0x7FFF, 0x807F), (0x8000, 0x7F80)):
            p = self.probe(0xD18)
            p.put(0xD55, 128)
            p.put(0xD50, step, 2)
            p.run(0x03B4D7)
            self.assertEqual((p.word(0xD50), p.byte(0xD4E), p.p & (N | Z)), (boosted, 255, N))


if __name__ == "__main__":
    unittest.main()
