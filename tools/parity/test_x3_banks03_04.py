"""X3 USA Ride Armor, event and player service probes.

Inputs are synthetic and all code is read from the pinned cartridge.
CPU messages, table addresses and state changes are tested without media output.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, N, V, Z, Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3Banks0304Tests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def probe(self, **kw):
        return Probe(self.image, db=6, **kw)

    def test_recoil_applies_velocity_before_restoring_only_x_and_accelerations(self):
        for sign in (-1, 1):
            for wet in (0, 1):
                p = self.probe(d=0x0CC8)
                for offset, value in [(2, 0x28), (11, 2), (0x40, 2), (0x3F, sign & 255),
                                      (0x33, 0x40 if sign < 0 else 0), (0x31, 3), (0x4C, wet)]:
                    p.put(p.d + offset, value)
                for offset, value in [(5, 128), (8, 128), (26, 0x0120), (28, 0x0235), (30, 0x2213)]:
                    p.put(p.d + offset, value, 2)
                p.run(0x03A554)
                gravity = 32 if wet else 64
                self.assertEqual([p.word(p.d + off) for off in (0x41, 0x43, 0x45)], [0x120, 0x235, 0x2213])
                self.assertEqual((p.word(p.d + 26), p.word(p.d + 28)), (sign * 256 & 65535, 0))
                self.assertEqual((p.word(p.d + 30), p.byte(p.d + 49)), (0x4000 + gravity, 0))
                x = y = 0x8000
                for step in range(1, 5):
                    self.assertEqual((p.word(p.d + 4), p.word(p.d + 7)), (x, y))
                    p.run(0x03A554)
                    speed = sign * (256 - step * 64)
                    x += speed
                    y += step * gravity
                    self.assertEqual((p.word(p.d + 4), p.word(p.d + 7)), (x, y))
                    self.assertEqual(p.word(p.d + 28), (-step * gravity) & 65535)
                    self.assertEqual((p.byte(p.d + 0x40), p.byte(p.d + 11)), (4, 2) if speed else (0, 0))
                    self.assertEqual(p.word(p.d + 26), (speed & 65535) if speed else 0x120)
                    self.assertEqual(p.word(p.d + 30), 0x4000 + gravity if speed else 0x2213)
                    self.assertEqual((p.m, p.ix, p.d, p.db), (8, 8, 0x0CC8, 6))
                self.assertEqual(p.word(p.d + 0x43), 0x0235)

    def test_recoil_action_26_skips_restore_and_ground_path_zeroes_vertical_speed(self):
        p = self.probe(d=0x0CC8)
        for offset, value in [(2, 0x26), (11, 0x42), (0x40, 4), (0x2C, 4)]:
            p.put(p.d + offset, value)
        p.put(p.d + 26, 64, 2)
        p.put(p.d + 28, 0xFF80, 2)
        p.put(p.d + 30, 0x4040, 2)
        p.put(p.d + 0x41, 0x0220, 2)
        p.run(0x03A554)
        self.assertEqual((p.byte(p.d + 0x40), p.byte(p.d + 11)), (0, 0x40))
        self.assertEqual((p.word(p.d + 26), p.word(p.d + 28)), (64, 0xFF80))
        self.assertNotIn(0x03A71B, p.trace)
        p.put(p.d + 2, 2)
        p.put(p.d + 0x40, 4)
        p.run(0x03A554)
        self.assertEqual((p.word(p.d + 26), p.word(p.d + 28)), (0x0220, 0))
        self.assertIn(0x03A71B, p.trace)

    def test_vehicle_ground_effect_count_clock_and_refused_allocation(self):
        for count, clock, full in [(4, 0, False), (3, 3, False), (3, 4, True), (3, 4, False)]:
            p = self.probe(d=0x0CC8)
            p.put(p.d + 0x31, count)
            p.put(0x09CC, clock)
            p.put(p.d + 5, 0x1032, 2)
            p.put(p.d + 8, 0xFFFE, 2)
            if full:
                for slot in range(0x1818, 0x1D18, 32):
                    p.put(slot + 1, 1)
            p.put(0x181C, 0xBA)
            p.put(0x181F, 0x3E)
            p.run(0x03A71B)
            attempted = count < 4 and clock % 4 == 0
            self.assertEqual(0x02D859 in p.trace, attempted)
            self.assertEqual(p.byte(p.d + 0x31), count + int(attempted and not full))
            self.assertEqual((p.m, p.ix), (8, 8))
            if attempted and not full:
                self.assertEqual((p.byte(0x1818), p.word(0x1822)), (1, 9))
                self.assertEqual((p.word(0x181D), p.word(0x1820)), (0x1032, 26))
                self.assertEqual((p.byte(0x181C), p.byte(0x181F)), (0xBA, 0x3E))

    def test_vehicle_retention_limits_wrap_and_early_rejection(self):
        for camera in (0x0800, 0xFFF0):
            for dx in (-129, -128, 0, 383, 384):
                for dy in (-97, -96, 0, 319, 320):
                    for carry in (0, C):
                        p = self.probe(d=0x0CC8, p=carry, x=0x41, y=0x27)
                        p.put(0x1E5D, camera, 2)
                        p.put(0x1E60, camera, 2)
                        p.put(p.d + 4, 0xFF)
                        p.put(p.d + 5, (camera + dx) & 65535, 2)
                        p.put(p.d + 7, 1)
                        p.put(p.d + 8, (camera + dy) & 65535, 2)
                        p.run(0x03A5EC)
                        early = not -128 <= dx < 384
                        word = (dx + 128 if early else dy + 96) & 65535
                        threshold = 512 if early else 416
                        self.assertEqual((p.a, bool(p.p & C), bool(p.p & Z)),
                                         (word, word >= threshold, word == threshold))
                        self.assertEqual(0x03A5FE in p.trace, not early)
                        self.assertEqual((p.x, p.y, p.m, p.ix, p.db, p.d), (65, 39, 8, 8, 6, 0x0CC8))

    def test_vehicle_retention_retires_an_occupied_record_before_destruction(self):
        p = self.probe(d=0x0CC8)
        p.put(p.d, 0x0201, 2)
        p.put(p.d + 2, 0x011A, 2)
        p.put(p.d + 5, 384, 2)
        p.put(p.d + 11, 0x40)
        p.put(p.d + 0x3E, 2)
        p.run(0x0393ED)
        self.assertIn(0x02D928, p.trace)
        self.assertNotIn(0x03A4D0, p.trace)
        self.assertNotIn(0x03A44E, p.trace)
        self.assertEqual((p.word(p.d), p.word(p.d + 2), p.byte(p.d + 0x3E)), (0, 0, 2))

    def test_vehicle_charge_phase_counter_handshake_and_blocked_release(self):
        for model in range(4):
            p = self.probe(d=0x0CC8, p=V)
            p.put(p.d + 0x37, 0x40)
            p.put(p.d + 0x4B, model)
            p.run(0x03A74D)
            self.assertEqual(p.word(p.d + 0x48), 0x023C if model == 1 else 0)
            self.assertTrue(p.p & V)
        p = self.probe(d=0x0CC8)
        p.put(p.d + 0x37, 0x40)
        p.put(p.d + 0x4B, 1)
        for visit in range(1, 64):
            p.run(0x03A74D)
            self.assertEqual(p.byte(p.d + 0x48), max(0, 61 - visit))
            self.assertEqual(p.byte(p.d + 0x49), 2 if visit < 61 else 4)
            if visit == 32:
                p.put(p.d + 0x0B, 2)
                p.put(p.d + 0x37, 0)
                p.put(p.d + 0x4B, 3)
                p.run(0x03A74D)
                self.assertEqual((p.pc, p.word(p.d + 0x48)), (0x03A74C, 0x021D))
                p.put(p.d + 11, 0)
                p.put(p.d + 0x37, 0x40)
        p.put(p.d + 0x37, 0)
        p.put(p.d + 0x4C, 4)
        p.run(0x03A74D)
        self.assertEqual((p.word(p.d + 0x48), p.p & Z), (0, Z))
        p.put(p.d + 0x49, 2)
        p.put(p.d + 0x48, 7)
        p.run(0x03A74D)
        self.assertEqual(p.word(p.d + 0x48), 7)

    def test_vehicle_newly_ready_charge_precedes_flooded_action_gate(self):
        for action, bypass in [(2, 0x0396AD), (4, 0x039711)]:
            for flooded in (False, True):
                p = self.probe(d=0x0CC8)
                for offset, value in [(2, action), (3, 1), (11, 0x40), (0x37, 0x40), (0x48, 1),
                                      (0x49, 2), (0x4B, 1), (0x4C, 4 if flooded else 0)]:
                    p.put(p.d + offset, value)
                p.run(0x0394D3, stop=(0x0394ED, bypass))
                self.assertLess(p.trace.index(0x03A74D), p.trace.index(0x03A7BF))
                self.assertEqual(p.word(p.d + 0x48), 0x0400)
                self.assertEqual(p.pc, bypass if flooded else 0x0394ED)
                self.assertEqual(p.word(p.d + 2), 0x100 + action if flooded else 0x001A)

    def test_vehicle_water_threshold_wrap_gravity_and_preserved_status(self):
        for stage, camera, threshold in [(4, 0x1000, 0x03D0), (11, 0x0FFF, 0x0840),
                                         (11, 0x1000, 0x0210), (5, 0, 0x03D0)]:
            for enabled in (0xFE, 0xFF):
                for delta in (-1, 0, 1, 0x7FFF, 0x8000):
                    p = self.probe(d=0x0CC8, x=2, y=3, p=C | V)
                    p.put(0x1F53, enabled)
                    p.put(0x1FAE, stage)
                    p.put(0x1E5D, camera, 2)
                    p.put(p.d + 8, threshold + delta, 2)
                    p.put(p.d + 0x4C, 0xA5)
                    wet = int(stage != 5 and enabled & 1 and 0 <= delta < 0x8000)
                    p.run(0x03A7BF)
                    self.assertEqual((p.a & 255, p.p & C, p.byte(p.d + 0x4C)), (wet, wet, 0xA4 | wet))
                    self.assertEqual((p.x, p.y, p.p & N), (2, 3, N if threshold + delta - 16 >= 0x8000 else 0))
                    p.run(0x03A7B2)
                    self.assertEqual((p.x, p.byte(p.d + 30), p.p & (C | N | Z)), (wet, 64 >> wet, wet))
                    self.assertEqual((p.d, p.db, p.m, p.ix), (0x0CC8, 6, 8, 8))

    def test_vehicle_water_new_and_existing_flood_pause_and_exhaustion(self):
        for model, health, expected_hits, timer in [(0, 32, [0, 63, 127, 191], 64),
                                                    (1, 40, [0, 63, 127, 191, 255], 0),
                                                    (2, 48, [0, 63, 127, 191, 255], 0),
                                                    (3, 32, [], 0)]:
            p = self.probe(d=0x0CC8)
            p.put(0x1FAE, 4)
            p.put(0x1F53, 1)
            p.put(p.d + 8, 0x03E0, 2)
            p.put(p.d + 0x27, health)
            p.put(p.d + 0x4B, model)
            hits = []
            for t in range(300):
                if t == 63:
                    p.put(p.d + 8, 0x03CF, 2)
                    for _ in range(120):
                        p.run(0x0394E0, stop=(0x0394E8,))
                        self.assertNotIn(0x03A7D9, p.trace)
                        self.assertEqual(p.byte(p.d + 0x4E), 193 if model != 3 else 0)
                        self.assertEqual(p.byte(p.d + 0x4C) & 5, 4 if model != 3 else 0)
                    p.put(p.d + 8, 0x03E0, 2)
                p.run(0x0394E0, stop=(0x0394E8,))
                self.assertIn(0x03A7D9, p.trace)
                if 0x03A816 in p.trace:
                    hits.append(t)
            self.assertEqual(hits, expected_hits)
            self.assertEqual(p.byte(p.d + 0x4E), timer)
            self.assertEqual(p.byte(p.d + 0x27), health - len(hits) * 8)
            self.assertEqual(bool(p.byte(p.d + 11) & 128), health == len(hits) * 8)

    def test_vehicle_fatal_flood_starts_warning_same_pass_without_recoil(self):
        p = self.probe(d=0x0CC8)
        for off, val in [(0, 1), (1, 2), (2, 0x28), (3, 1), (5, 120), (11, 64),
                         (0x12, 4), (0x16, 0x1E), (0x27, 8)]:
            p.put(p.d + off, val)
        for addr, val in [(0x1E60, 0x380), (0x1E6C, 0x380), (p.d + 8, 0x3E0), (p.d + 0x20, 0xB50D)]:
            p.put(addr, val, 2)
        p.put(0x1FAE, 4)
        p.put(0x1F53, 1)
        for t in range(2):
            p.run(0x0393ED)
            if t == 0:
                self.assertLess(p.trace.index(0x03A81A), p.trace.index(0x03940A))
            self.assertNotIn(0x03949A, p.trace)
            self.assertEqual((p.pc, p.word(0x1822), p.word(0x1824)), (0x039414, 0x2C, 0x0CC8))
            self.assertEqual([p.byte(p.d + i) for i in (11, 0x27, 0x32, 0x47, 0x4C, 0x4E, 0x40)],
                             [0xC0, 0, 29 - t, 30, 5, 255, 0])
            self.assertEqual(p.byte(0x1FE1) & 4, 4)

    def test_alternate_saber_owner_two_ordered_rows_and_cache_reset(self):
        for action, step in [(0x64, 8), (0x66, 6), (0x66, 8)]:
            p = self.probe(d=0x0CC8)
            p.put(0x09DA, action | step << 8, 2)
            p.put(p.d + 2, 0x0E)
            p.put(p.d + 0x44, 0x1A57, 2)
            p.run(0x03B38E, stop=(0x03B3A3,))
            if action != 0x66 or step != 8:
                self.assertEqual((p.pc, p.writes), (0x03B39C, []))
                continue
            self.assertEqual(p.trace.count(0x01804A), 2)
            ordered = [(a & 65535, b) for a, b in p.writes if 0x0300 <= a & 65535 < 0x0500 or a == 0xA1]
            expected = []
            for dest, source in [(0x04E0, 0x0CB5A0), (0x04C0, 0x0CB580)]:
                expected.extend(enumerate(asm.read(self.image, source, 32), dest))
                expected.append((0xA1, 1))
            self.assertEqual(ordered, expected)
            self.assertEqual([v for a, v in p.writes if a == p.d + 0x44], [0xA8, 0])
            self.assertEqual((p.word(p.d + 0x31), p.word(p.d + 0x44)), (0xD6A8, 0xFF00))
            self.assertEqual((p.byte(p.d + 2), p.byte(p.d + 17)), (16, 0x2C))
            self.assertEqual((p.d, p.db, p.a, p.x, p.y, p.m, p.ix), (0x0CC8, 6, 0xB42C, 0xE0, 0, 8, 8))
            p.run(0x03B3A3, stop=(0x03B3AD,))
            self.assertEqual((p.byte(p.d + 17), p.byte(0x1F45), p.byte(0x1F4F)), (0x6C, 1, 1))

    def test_intro_assembly_setter_preserves_cache_before_selector(self):
        for width in (8, 16):
            p = self.probe(d=0x0CC8, m=width, ix=width, a=0x7E00, x=0x1281, y=0x4705, p=C | V)
            p.put(p.d + 0x44, 0xBEEF, 2)
            p.run(0x03BB75)
            self.assertEqual(p.writes, [(p.d + 0x16, 0x33), (p.d + 0x31, 0x34), (p.d + 0x32, 0xD3)])
            self.assertEqual((p.a, p.x, p.y, p.m, p.ix), (0x7ED3, 0x81, 5, 8, 8))
            self.assertEqual(p.p & (C | V | N | Z), C | V | N)
            p.put(p.d + 2, 2)
            p.run(0x03AA94, stop=(0x03AAA9,))
            self.assertEqual((p.byte(p.d + 2), p.byte(p.d + 0x3C)), (4, 120))
            self.assertEqual((p.byte(p.d + 15), p.byte(p.d + 19), p.word(p.d + 20)), (0, 3, 0xD1C6))
            self.assertEqual((p.byte(p.d + 23), p.word(p.d + 0x44)), (0x85, 0xBEEF))
            self.assertEqual((p.db, p.d, p.m, p.ix), (6, 0x0CC8, 8, 8))
            p.run(0x04BCA2, stop=(0x04BCD4,))
            self.assertEqual((p.db, p.x, p.y), (5, 0xD3B8, 10))

    def test_weapon_list_pointers_and_deltas_for_menu_and_pilot(self):
        changed = [0x998D, 0x99B8, 0x99C7, 0x99E4, 0x99F3, 0x9A09, 0x9A1F, 0x9A2E, 0x9A52, 0x9A61]
        unchanged = [0x99A9, 0x99B8, 0x99D5, 0x99E4, 0x99FA, 0x9A10, 0x9A1F, 0x9A43, 0x9A52, 0x9AAB]
        counts = [6, 2, 4, 2, 3, 3, 2, 5, 2, 2]
        for start, pointers, sizes in [(0x04DCC5, unchanged, [2] * 9 + [1]),
                                       (0x04DCD4, changed, counts), (0x03BB84, changed, counts)]:
            for weapon in range(0, 22, 2):
                direct = 0x0D18 if start == 0x03BB84 else 0x1ED8
                p = self.probe(d=direct)
                p.put(0x0A0B, weapon)
                p.put(0xA4, 8)
                if start == 0x03BB84:
                    p.put(0x0A8E, 2)
                    p.put(0x1F5D, 8)
                p.run(start)
                index = weapon // 2 - 1
                count = sizes[index] if weapon else 0
                self.assertEqual((p.d, p.db, p.m, p.ix), (direct, 6, 8, 8))
                self.assertEqual((p.byte(0xA4), p.word(16)), (8 + count * 8, pointers[index] if weapon else 0))
                self.assertEqual(p.trace.count(0x00872F), int(bool(weapon)))
                self.assertEqual(p.trace.count(0x008793), count)
                if count:
                    self.assertEqual((p.x, p.y), (8 + 8 * count, 7 * count))
                else:
                    self.assertTrue(p.p & Z)

    def test_weapon_close_priority_and_truncated_list_allow_new_requests_after_wrap(self):
        for character in (0, 2):
            for action in (2, 0x2C):
                for flag in (0x40, 0x48):
                    p = self.probe(d=0x1ED8)
                    p.put(0x0A8E, character)
                    p.put(0x09DA, action)
                    p.put(0x1F5D, flag)
                    p.put(0x0A0B, 2)
                    p.run(0x04DCE1)
                    first = [0x9AB3] if character else [0x9AC9] if action == 0x2C else []
                    sequence = first + ([0x9AD8] if flag & 8 else [])
                    lo = [v for a, v in p.writes if a == 0x10]
                    hi = [v for a, v in p.writes if a == 0x11]
                    self.assertEqual([l | h << 8 for l, h in zip(lo, hi)], sequence)
                    if not flag & 8:
                        self.assertEqual((p.a & 255, p.p & Z), (flag, Z))
        p = self.probe(d=0x1ED8)
        p.put(0x0A8E, 2)
        p.put(0x09DA, 0x2C)
        p.put(0x1F5D, 8)
        p.put(0x0A0B, 2)
        p.put(0xA4, 0xF8)
        p.run(0x04DCD4)
        self.assertEqual([v for a, v in p.writes if a == 0xA4], [0, 24, 40])
        self.assertEqual([v for a, v in p.writes if a == 0x10], [0x8D, 0xB3, 0xD8])
        self.assertEqual([a for a, _ in p.writes if 0x60500 <= a < 0x60600 and a % 8 == 0],
                         [0x605F8, 0x60500, 0x60508, 0x60510, 0x60518, 0x60520])

    def test_pilot_wait_and_weapon_requests_precede_counter_resets(self):
        for stage, task, weapon in [(9, 0, 2), (9, 0, 0), (9, 1, 2), (14, 0, 2)]:
            p = self.probe(d=0x0D18)
            for a, v in [(0x1FAE, stage), (0x40, task), (0x0A0B, weapon), (0x1F45, 9), (0x1F4F, 7)]:
                p.put(a, v)
            p.run(0x05A47D, stop=(0x05A494,))
            admitted = stage == 9 and task == 0
            self.assertEqual(p.pc, 0x05A489 if task else 0x05A494)
            self.assertEqual((p.byte(0x1F45), p.byte(0x1F4F)), (0, 0) if admitted else (9, 7))
            if admitted:
                self.assertEqual(p.writes[-2:], [(0x61F45, 0), (0x61F4F, 0)])
            self.assertEqual(p.byte(0xA4), 48 if admitted and weapon else 0)

    def display_probe(self):
        p = Probe(self.image, db=0)
        p.run(0x008016, stop=(0x008047,), limit=6000)
        p.d = 0x0D18
        return p

    def test_buffalo_two_unpublished_window_lists_are_independent_of_request_gate(self):
        for gate in (0, 1):
            for stage in (7, 12):
                p = self.display_probe()
                p.put(0x1F3F, 0x41)
                p.put(0x1F39, gate)
                p.put(0x1FAE, stage)
                for a in (0x08ED, 0x08F4, 0x7FE0FF, 0x7FE1F2, 0x7FE1FF, 0x7FE2F2):
                    p.put(a, 0x55)
                for off in range(242):
                    p.put(0x7FE200 + off, 0xA7)
                calls = []
                p.run(0x03C8D1, hooks={0x0084BC: lambda cpu: calls.append(cpu.a & 255),
                                      0x00B1DC: lambda cpu: calls.append(cpu.byte(0x1F18))})
                self.assertEqual(calls, ([0x27] if gate else []) + ([5] if stage == 12 else []))
                self.assertEqual([w for w in p.writes if 0x62100 <= w[0] < 0x62200],
                                 [(0x62126, 255), (0x62128, 255), (0x62127, 0), (0x62129, 0), (0x6212E, 3)])
                self.assertEqual((p.byte(0x1F3F), p.byte(0x1FA9), p.word(0x300)), (0xC1, 3, 0x7FF7))
                for src, dest in [(0x06EAAB, 0x08ED), (0x06EAB9, 0x7FE000)]:
                    self.assertEqual(bytes(p.byte(dest + j) for j in range(14)), asm.read(self.image, src, 14))
                for dest, edge in [(0x7FE100, 255), (0x7FE200, 0)]:
                    self.assertEqual((p.byte(dest - 1), p.byte(dest + 242)), (0x55, 0x55))
                    self.assertEqual({p.byte(dest + j) for j in range(242)}, {edge})
                p.db = p.d = 0
                p.run(0x7E2156)
                self.assertEqual(p.byte(0xC4), 0)

    def test_station_stages_then_activates_and_copies_the_window_table(self):
        p = self.display_probe()
        p.put(p.d + 2, 4)
        p.put(p.d + 5, 144, 2)
        p.put(p.d + 8, 128, 2)
        p.put(0x1FAE, 1)
        p.put(0x00C1, 0x5A)
        p.put(0x00C5, 0xB8)
        p.put(0x1FA9, 0x9C)
        p.put(0x0902, 0xCE)
        p.put(0x09A1, 0x7D)
        p.run(0x03D821, stop=(0x03DAA4,), limit=2000)
        self.assertEqual((p.byte(0x7FCD4B), p.byte(0x7FCD41), p.byte(0x7FCD42)), (0x5A, 0xB8, 0x9C))
        self.assertEqual((p.word(0xC1), p.word(0xC5), p.byte(0xC8), p.byte(0x1FA9)), (0x1313, 0x2222, 0, 23))
        self.assertEqual([w for w in p.writes if 0x62100 <= w[0] < 0x62200],
                         [(0x62126, 255), (0x62127, 0), (0x6212E, 23)])
        self.assertEqual([v for a, v in p.writes if a & 65535 == 0x08D1], [0, 1])
        self.assertLess(p.writes.index((0x095B, 0)), p.writes.index((0x608D1, 1)))
        self.assertEqual(p.byte(0x0902), 0xCE)
        self.assertEqual((p.word(p.d + 0x36), p.word(p.d + 0x38)), (0x5C5C, 0x5838))
        self.assertEqual([j for j in range(256) if p.word(0x7FB800 + j * 2) != 255], [92])
        for t in range(1, 53):
            p.run(0x03D87F, stop=(0x03DAA4,))
            self.assertEqual((p.byte(p.d + 2), p.byte(p.d + 0x35)), (6 if t < 52 else 8, 52 - t))
            self.assertEqual(p.byte(p.d + 0x3A), int(t == 52))
        self.assertEqual([p.word(0x7FB800 + j * 2) for j in range(256)],
                         [0x5838 if 41 <= j <= 143 else 255 for j in range(256)])
        p.d = p.db = 0
        p.run(0x7E2156)
        self.assertEqual(p.byte(0xC4), 0x80)
        self.assertEqual([w for w in p.writes if 0x4300 <= w[0] < 0x4380],
                         [(0x4370, 0x41), (0x4371, 0x26), (0x4372, 2), (0x4373, 9),
                          (0x4374, 0), (0x4377, 127)])
        p.run(0x7E2314, stop=(0x7E232B,))
        self.assertEqual(p.writes[0], (0x420C, 128))
        self.assertEqual(p.writes[1:], [(0x0902 + j, p.byte(0x0952 + j)) for j in range(80)])
        self.assertEqual(bytes(p.byte(0x0902 + j) for j in range(10)), asm.read(self.image, 0x06C478, 10))
        self.assertEqual(p.byte(0x0951), 0x7D)

    def test_station_packed_endpoint_limits_and_wrapped_row(self):
        for left, packed in [(-1, 0xFFFF), (0, 0x2000), (223, 0xFFDF), (224, 0x00E1)]:
            p = self.probe(d=0x0D18)
            p.put(p.d + 5, left + 88, 2)
            p.put(p.d + 8, 36, 2)
            p.put(0x1FAE, 1)
            p.run(0x03D835, stop=(0x03DAA4,))
            self.assertEqual((p.word(p.d + 0x38), p.word(0x7FB800)), (packed, packed))
            p.run(0x03D87F, stop=(0x03DAA4,))
            self.assertEqual((p.word(0x7FB9FE), p.word(0x7FB802)), (packed, packed))

    def test_palette_reverse_order_component_clamps_and_scene_expiry(self):
        p = self.probe(d=0x0CC8, y=0x55)
        expected = []
        for i in range(256):
            channels = (i % 32, (7 * i + 14) % 32, (31 - i) % 32)
            color = sum(v << (5 * j) for j, v in enumerate(channels)) | ((i >> 5 & 1) << 15)
            p.put(0x300 + 2 * i, color, 2)
            expected.append(sum(min(v + 1, 31) << (5 * j) for j, v in enumerate(channels)))
        p.put(p.d + 0x3C, 2)
        p.put(0xA1, 0xFF)
        p.run(0x03B965, limit=8000)
        self.assertEqual((p.pc, p.d, p.db, p.y, p.x), (0x04B4BF, 0x0CC8, 6, 0x55, 0xFE))
        self.assertEqual((p.byte(0xA1), p.p & (C | Z | N), p.a, p.word(2)), (0, C | Z, expected[0], expected[0]))
        self.assertEqual((p.byte(0x1F36), p.byte(0x1FAF), p.byte(p.d + 0x3C)), (0, 0, 1))
        self.assertEqual([p.word(0x300 + 2 * i) for i in range(256)], expected)
        stores = [a for a, _ in p.writes if 0x60300 <= a <= 0x604FF]
        self.assertEqual(stores, [a + off for a in range(0x604FE, 0x602FF, -2) for off in (0, 1)])
        p.put(0x300, 0, 2)
        p.run(0x03B965, limit=8000)
        self.assertLess(p.trace.index(0x03B975), p.trace.index(0x04B4BC))
        self.assertEqual((p.byte(0x1F36), p.byte(0x1FAF), p.byte(p.d + 0x3C)), (1, 5, 0))
        self.assertEqual((p.byte(0xA1), p.p & (C | Z | N), p.a), (1, 0, 0x0421))

    def test_player_repeat_interval_and_palette_cadence_with_no_free_effects(self):
        p = self.probe(d=0x09D8)
        for slot in range(0x1818, 0x1D18, 32):
            p.put(slot + 1, 1)
        p.run(0x0492DD, stop=(0x0492E8,))
        passes = []
        bursts = []
        for visit in range(1, 161):
            p.run(0x04931B, limit=8000)
            if 0x04B4C0 in p.trace:
                passes.append(visit)
            if 0x0492E8 in p.trace:
                bursts.append(visit)
            self.assertEqual(p.word(0x300), min(len(passes), 31) * 0x0421)
            self.assertEqual(p.byte(p.d + 0x8B), 160 - visit)
            self.assertEqual(p.byte(0xA1), len(passes))
        self.assertEqual(passes, list(range(60, 160, 3)))
        self.assertEqual(bursts, [1, 33, 65, 97, 129])
        self.assertEqual((p.byte(p.d + 3), p.byte(0x1F1C)), (6, 1))

    def test_effect_10_first_word_free_attribute_and_reused_fractions(self):
        p = self.probe(d=0x09D8)
        p.put(0x1818, 1)
        p.put(0x1839, 1)
        slot = 0x1858
        for off, v in [(2, 2), (3, 4), (4, 0xEA), (7, 0x0B), (0x18, 0x73)]:
            p.put(slot + off, v)
        p.put(p.d + 5, 0xFFFE, 2)
        p.put(p.d + 8, 0x807F, 2)
        p.put(p.d + 0x11, 0xBD)
        p.run(0x04B66B)
        self.assertEqual((p.d, p.db, p.m, p.ix, p.x, p.a), (0x09D8, 6, 8, 8, 0x58, 0x807F))
        self.assertEqual(p.p & (N | Z), N)
        self.assertEqual((p.word(slot), p.word(slot + 10), p.byte(slot + 17)), (255, 0x1110, 0xBD))
        self.assertEqual((p.word(slot + 5), p.word(slot + 8)), (0xFFFE, 0x807F))
        self.assertEqual([p.byte(slot + off) for off in (2, 3, 4, 7, 0x18)], [2, 4, 0xEA, 0x0B, 0x73])
        self.assertEqual([a & 65535 for a, _ in p.writes if 0x1818 <= a & 65535 < 0x1D18],
                         [slot + off for off in (0, 10, 11, 17, 5, 6, 8, 9)])

    def test_effect_10_clean_slot_retires_on_eighth_dispatch(self):
        slot = 0x1818
        for dispatcher in (0x00DB07, 0x00DB2C):
            p = self.probe(d=0x09D8)
            p.put(p.d + 5, 128, 2)
            p.put(p.d + 8, 128, 2)
            p.put(p.d + 17, 0xA1)
            p.put(slot + 0x18, 0x33)
            p.run(0x04B66B)
            for visit in range(1, 9):
                p.run(dispatcher)
                self.assertIn(0x02F263, p.trace)
                self.assertEqual(0x02D636 in p.trace, 2 <= visit <= 7)
                self.assertEqual(0x02D928 in p.trace, visit == 8)
                self.assertEqual((p.byte(slot + 11), p.byte(slot + 17), p.byte(slot + 0x18)), (0, 0xA1, 0x33))
                if visit == 8:
                    self.assertEqual((p.word(slot), p.word(slot + 2), p.word(slot + 14)), (0, 0, 0))
                else:
                    frame = (visit - 1) // 2
                    self.assertEqual((p.word(slot), p.byte(slot + 22)), (0x01FF, 11))
                    self.assertEqual((p.word(slot + 20), p.byte(slot + 23)), (0x87D0 + frame * 3, 0xA8 + frame))
                    self.assertEqual((p.byte(slot + 15), p.byte(slot + 19)), (128 if visit == 7 else 0, 2 if visit % 2 else 1))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the X2 USA image")
    def test_x2_effect_10_retires_on_second_dispatch(self):
        image = asm.load_game("X2")
        slot = 0x1818
        for dispatcher in (0x00D008, 0x00D02D):
            p = Probe(image, db=6, d=0x09D8)
            p.put(p.d + 5, 128, 2)
            p.put(p.d + 8, 128, 2)
            p.run(0x08C3C9)
            self.assertEqual((p.word(slot), p.word(slot + 10)), (255, 0x1110))
            p.run(dispatcher)
            self.assertIn(0x03EAC3, p.trace)
            self.assertNotIn(0x00D859, p.trace)
            self.assertEqual((p.word(slot + 20), p.byte(slot + 22)), (0xE7F7, 0x32))
            self.assertEqual((p.byte(slot + 15), p.byte(slot + 19), p.byte(slot + 23)), (128, 16, 0x8C))
            p.run(dispatcher)
            self.assertIn(0x03EB2C, p.trace)
            self.assertIn(0x00DB5C, p.trace)
            self.assertNotIn(0x00D859, p.trace)
            self.assertEqual((p.word(slot), p.byte(slot + 19)), (0, 16))

    def test_scene_final_action_rebuilds_capacity_and_selects_character_row(self):
        for character, source in [(0, 0x0CA460), (2, 0x0CB5A0)]:
            p = self.probe(d=0x0CC8)
            p.put(p.d, 0x0401, 2)
            p.put(p.d + 2, 16)
            p.put(p.d + 14, 1)
            p.put(0x0A8E, character)
            p.put(0x1FD4, 0xA5)
            p.put(0x0A54, 2)
            p.run(0x03A822, stop=(0x02D636,))
            self.assertNotIn(0x048E49, p.trace)
            self.assertEqual((p.byte(p.d), p.byte(0x0A54)), (1, 2))
            p.put(p.d + 14, 0)
            p.run(0x03A822, stop=(0x0084BC,))
            self.assertLess(p.trace.index(0x00872F), p.trace.index(0x048E49))
            self.assertEqual((p.pc, p.byte(p.d), p.byte(0x0A54), p.a & 255), (0x0084BC, 0, 1, 0x12))
            self.assertEqual((p.byte(0x09FF), p.byte(0x1FD2), p.byte(0xA1)), (24, 24, 1))
            self.assertEqual(bytes(p.byte(0x460 + j) for j in range(32)), asm.read(self.image, source, 32))

    def test_pause_preview_uses_cursor_preserves_equipped_and_restores_status(self):
        for character in (0, 2):
            for chips in (0xEF, 0xF0):
                for cursor in range(0, 22, 2):
                    p = self.probe(d=0x1ED8, p=N | V | C, m=16, ix=16, a=0xB500 | cursor)
                    p.put(0x0A8E, character)
                    p.put(0x1FD7, chips)
                    p.put(0x0A0B, 12)
                    p.put(5, 0xCC)
                    p.put(0xA2, 0xFF)
                    p.run(0x04B6C3)
                    extra = not character and chips == 0xF0 and cursor in (0, 0x12)
                    source = 0x0CB580 if character else 0x0CA580 if extra else (
                        0x0CA400 if cursor in (0, 0x12, 0x14) else 0x0CA460 + cursor * 16)
                    self.assertEqual(p.trace.count(0x01805B), 1 + extra)
                    self.assertEqual((p.word(4), p.word(0xA1), p.byte(0x0A0B)), (0xCC00 + cursor, 0, 12))
                    self.assertEqual((p.p, p.m, p.ix, p.db, p.d), (N | V | C, 16, 16, 6, 0x1ED8))
                    self.assertEqual(bytes(p.byte(0x420 + j) for j in range(32)), asm.read(self.image, source, 32))
        p = self.probe(d=0x1ED8, x=8)
        p.run(0x00C79D, stop=(0x00C7A6,))
        self.assertEqual((p.byte(p.d + 10), p.byte(4), p.word(0xA1)), (8, 8, 0x100))

    def test_beetle_anchored_displacement_gates_and_preserved_status(self):
        vetoes = (0x10, 0x12, 0x2C, 0x4A, 0x4C)
        for hp in (0, 0x80, 0x81, 32):
            for state in (0, 0x0F, 0x11, *vetoes):
                for terrain in (0, 3, 4, 8, 12):
                    p = self.probe(d=0x1318, p=N | V | Z | C, x=0x75, y=0x21)
                    p.put(0x09FF, hp)
                    p.put(0x09DA, state)
                    p.put(0x0A03, 0xF000 + terrain, 2)
                    p.put(0, 0xCAFE, 2)
                    p.put(0x09DF, 0x10, 3)
                    p.put(0x09F4, 0x024B, 2)
                    initial = p.p
                    p.run(0x04DBC6)
                    applied = hp & 127 and state not in vetoes and not terrain & 12
                    self.assertEqual((p.word(0x09DF), p.byte(0x09E1)), (0xFFF0, 255) if applied else (16, 0))
                    self.assertEqual(p.word(0), 0xCAFE if terrain & 4 else 0xFFE0)
                    self.assertEqual(p.p, initial & ~C if applied else initial)
                    self.assertEqual((p.word(0x09F4), p.d, p.db, p.x, p.y), (0x024B, 0x1318, 6, 0x75, 0x21))

    def test_anchored_pull_before_invisible_contact_and_negated_delta_entry(self):
        p = self.probe(d=0x1318)
        p.put(p.d + 2, 2)
        p.put(0x09FF, 16)
        p.put(0x09DF, 0x10000, 3)
        p.run(0x08A71F, stop=(0x08A724,))
        self.assertLess(p.trace.index(0x04DC1A), p.trace.index(0x04CB31))
        self.assertEqual((p.word(0x09DF), p.byte(0x09E1)), (0xFFE0, 0))
        for value, terrain, expected in [(32, 4, -32), (32, 8, 0), (0xFFE0, 8, 32), (0xFFE0, 4, 0)]:
            p = self.probe(d=0x1318, a=value, m=16, ix=16)
            p.put(0x09FF, 16)
            p.put(0x0A03, terrain)
            p.put(0x09DF, 0x01FFF0, 3)
            p.run(0x04DBD9)
            self.assertEqual((p.word(0x09DF) | p.byte(0x09E1) << 16), 0x01FFF0 + expected)
            self.assertEqual((p.p & C, p.m, p.ix), (int(not expected), 16, 16))

    def test_quarter_health_bias_and_first_recovery_only(self):
        for capacity in (16, 17, 23, 32):
            for hp in (0, capacity // 4, capacity // 4 + 1, 128):
                for action, inhibit in [(0, 1), (0x18, 0), (0x18, 1), (2, 0)]:
                    p = self.probe(d=0x09D8, p=V)
                    p.put(0x1FD2, capacity)
                    p.put(p.d + 0x27, hp)
                    p.put(p.d + 0x73, 0x25)
                    p.put(p.d + 2, 0x0600 | action, 2)
                    p.put(p.d + 0x6A, inhibit)
                    p.run(0x04B104)
                    tired = hp <= capacity // 4
                    reset = not tired and (action == 0 or action == 0x18 and not inhibit)
                    self.assertTrue(p.p & V)
                    self.assertEqual((p.byte(p.d + 0x73), p.byte(p.d + 3)),
                                     (0x25 if tired else 0, 0 if reset else 6))
                    if not tired:
                        p.put(p.d + 3, 8)
                        p.run(0x04B104)
                        self.assertEqual(p.byte(p.d + 3), 8)

    def test_gravity_latch_equality_and_wall_effect_gates(self):
        for line, gravity, eligible in [(0, 0x77, True), (127, 32, False), (128, 0x77, True), (129, 64, True)]:
            p = self.probe(d=0x09D8)
            p.put(0x1F40, line, 2)
            p.put(p.d + 8, 128)
            p.put(p.d + 30, 0x77)
            p.run(0x04B162)
            self.assertEqual((p.a, p.byte(p.d + 30), p.m, p.ix), (line, gravity, 8, 8))
            p.run(0x04B3C4)
            self.assertEqual(0x02D859 in p.trace, eligible)
        for address, mask in [(0x0A48, 1), (0x0A84, 8), (0x0A87, 1), (0x0A4F, 1), (0x09CC, 2)]:
            p = self.probe(d=0x09D8)
            p.put(address, mask)
            p.run(0x04B3C4)
            self.assertNotIn(0x02D859, p.trace)

    def test_wall_dust_uses_integrated_position_and_draws_only_after_allocation(self):
        for hold in (0, 1, 2):
            for full in (True, False):
                for side in (0, 0x40):
                    p = self.probe(d=0x09D8)
                    p.put(0x09D6, 0x53BB, 2)
                    p.put(p.d + 5, 128, 2)
                    p.put(p.d + 8, 128, 2)
                    p.put(p.d + 26, 256, 2)
                    p.put(p.d + 0x61, 0xFE00, 2)
                    p.put(p.d + 0x77, hold)
                    p.put(p.d + 0x4E, side)
                    p.put(p.d + 17, 0xFF)
                    if full:
                        for slot in range(0x1818, 0x1D18, 32):
                            p.put(slot, 1)
                    p.run(0x048A11)
                    spawned = hold < 2 and not full
                    self.assertEqual(p.word(0x09D6), 0xFBB6 if spawned else 0x53BB)
                    self.assertEqual(p.trace.count(0x04BE35), int(spawned))
                    self.assertEqual(0x02D859 in p.trace, hold < 2)
                    self.assertEqual((p.word(p.d + 5), p.word(p.d + 8)), (129, 128 if hold else 130))
                    if spawned:
                        self.assertEqual((p.word(0x1822), p.byte(0x1829)), (0x0D10, 0xF5))
                        self.assertEqual((p.word(0x181D), p.word(0x1820)), (143 if side else 119, 140 if hold else 142))

    def terrain_probe(self, x=0x87, y=0x83, health=32):
        p = self.probe(d=0x09D8)
        p.put(p.d + 5, x, 2)
        p.put(p.d + 8, y, 2)
        p.put(p.d + 17, 0xF7)
        p.put(p.d + 0x27, health)
        # Two pages, one of which allows the upper probe to carry past X=$FF.
        p.put(0x7EE801, 1)
        p.put(0x09C2, 0x7F6000, 3)
        for index, (cx, cy) in enumerate([(x, y + 8), (x, y - 8), (x + 8 + (x & 7), y - 8)], 1):
            p.put(0x7E2800 + (cx >> 8) * 512 + (cy >> 4) * 32 + ((cx >> 4) & 15) * 2, index * 2, 2)
        return p

    def test_terrain_effect_order_command_widths_and_occupied_edge_loss(self):
        for free in (0, 1, 2):
            p = self.terrain_probe(health=0x80)
            for slot in range(0x1818 + 32 * free, 0x1D18, 32):
                p.put(slot + 1, 1)
            for addr, kind in [(0x7F6002, 0x30), (0x7F6004, 0x31), (0x7F6006, 0x31)]:
                p.put(addr, kind)
            calls = []
            hooks = {0x01802B: lambda cpu: calls.append((cpu.a & 255, cpu.m, cpu.ix))}
            p.run(0x04801D, stop=(0x04802C,), hooks=hooks, limit=3000)
            self.assertEqual(calls, [(0x14, 16, 16), (0x14, 8, 16)][:free])
            self.assertEqual(p.word(p.d + 0xAE), 0x0101)
            if free:
                self.assertEqual((p.word(0x1822), p.word(0x181D), p.word(0x1820)), (0x1210, 0x87, 0x88))
            if free == 2:
                self.assertEqual((p.word(0x1842), p.word(0x183D), p.word(0x1840)), (0x1410, 0x80, 0x7B))
            calls.clear()
            p.put(0x1818, 0, 2)
            p.run(0x04801D, stop=(0x04802C,), hooks=hooks)
            self.assertEqual((calls, p.word(p.d + 0xAE)), ([], 0x0303))
            self.assertNotIn(0x02D859, p.trace)
            p.put(0x7F6002, 0)
            p.run(0x04B209, hooks=hooks)
            self.assertEqual((calls, p.byte(p.d + 0xAE)), ([], 6))
            p.put(0x7F6002, 0x30)
            p.run(0x04B209, hooks=hooks)
            self.assertEqual((calls, p.byte(p.d + 0xAE)), ([(0x14, 16, 16)], 13))

    def test_terrain_upper_edge_alignment_attribute_and_carry(self):
        for entry in (False, True):
            for second in (False, True):
                p = self.terrain_probe(x=0xFF)
                p.put(p.d + 0xAF, int(not entry))
                p.put(0x7F6004, 0x31 if entry else 0)
                p.put(0x7F6006, 0x31 if second else 0)
                p.run(0x04B264, hooks={0x01802B: lambda cpu: None})
                self.assertEqual(p.byte(p.d + 0xAF), 1 if entry else 2)
                self.assertEqual(p.word(0x181D), 0x100 if entry != second else 0xF0)
                self.assertEqual(p.byte(0x1829), 0x70 if second else 0x30)
                self.assertEqual((p.word(0x1822), p.word(0x1820)), (0x1410, 123))
                self.assertEqual((p.m, p.ix, p.d, p.db), (8, 8, 0x09D8, 6))

    def test_upper_probe_suppression_can_cause_exit_but_zero_hp_prevents_it(self):
        for health in (0, 1):
            p = self.terrain_probe(health=health)
            p.put(0x7F6004, 0x31)
            p.put(p.d + 0xAF, 1)
            p.put(p.d + 0x7E, 16)
            p.run(0x04B264, hooks={0x01802B: lambda cpu: None})
            self.assertNotIn(0x04BE4F, p.trace)
            self.assertEqual((p.byte(p.d + 0xAF), p.byte(0x1818)), (2, health))

    def test_ground_dash_admission_uses_old_facing_and_asymmetric_3f(self):
        for action in (0, 2, 4, 6, 8, 10, 12, 18, 20):
            for facing in (0, 0x40):
                for lower, upper in [(0x32, 0x32), (0x33, 0), (0x3E, 0), (0xFF, 0x33), (0, 0x7F), (0, 0xB3)]:
                    p = self.probe(d=0x09D8)
                    p.put(p.d + 2, action)
                    p.put(p.d + 17, facing)
                    p.put(p.d + 5, 128, 2)
                    p.put(p.d + 8, 136, 2)
                    p.put(p.d + 0x20, 0xB404, 2)
                    p.put(0x09C2, 0x7F6000, 3)
                    column = 16 if facing else 14
                    p.put(0x7E2920 + column, 2, 2)
                    p.put(0x7E28E0 + column, 4, 2)
                    p.put(0x7F6002, lower)
                    p.put(0x7F6004, upper)
                    p.run(0x04A93F)
                    tested = action in (0, 2, 4, 10)
                    allowed = tested and (lower & 63 == 63 or (lower & 63 < 51 and upper & 63 < 51))
                    self.assertEqual((p.a & 255, bool(p.p & Z)), (int(not allowed), allowed))
                    self.assertEqual(p.trace.count(0x04BE53), 0 if not tested else 2 if lower & 63 < 51 else 1)
                    if tested:
                        self.assertEqual(p.byte(p.d + 0x29), 7 if facing else 249)

    def test_ground_dash_wall_buffer_and_command_button_arbitration(self):
        for edge, button in [(1, 0), (0, 0x80), (1, 0x80)]:
            p = self.probe(d=0x09D8)
            for off, value in [(2, 2), (3, 4), (5, 128), (8, 136), (0x54, 2), (0x53, 1), (0x51, 3),
                               (0x37, 1), (0x3B, edge), (0x3A, button), (0x2C, 128)]:
                p.put(p.d + off, value)
            p.put(p.d + 0x20, 0xB404, 2)
            p.put(0x09C2, 0x7F6000, 3)
            p.run(0x04820A, stop=(0x048210,))
            self.assertEqual((p.word(p.d + 2), p.byte(p.d + 0x56)), (0x14, 10))
            self.assertEqual(p.trace.count(0x04A93F), edge + bool(button))
            self.assertEqual(p.trace.count(0x04A79A), 1)
            self.assertEqual((p.byte(p.d + 0x69), p.byte(p.d + 0x7E)), (64, 0) if edge else (0, 64))

    def test_helmet_admission_stage_checkpoint_and_consumed_override(self):
        for stage in range(15):
            for forced in (False, True):
                for checkpoint in (0, 3):
                    p = self.probe(d=0x09D8, p=V | N | Z | C)
                    for a, value in [(0x1FAE, stage), (0x1F18, checkpoint), (0x1F5F, 0x12 if forced else 2),
                                     (0xF2, 0xEE), (0xC1, 0x17)]:
                        p.put(a, value)
                    p.put(0xBD, 0x4545, 2)
                    p.put(0x40, 0x7777, 2)
                    flags = p.p
                    p.run(0x04DC40)
                    read_directory = forced or stage != 0 and checkpoint == 0
                    selector = [0x10, *range(0x9A, 0xAA, 2), *([0] * 6)][stage]
                    accept = bool(read_directory and selector)
                    self.assertEqual(p.p, flags & ~C if accept else flags)
                    self.assertEqual((p.d, p.db, p.byte(0x1F5F)), (0x09D8, 6, 2))
                    self.assertEqual(p.byte(0xF2), selector if read_directory else 0xEE)
                    self.assertEqual((p.word(0x40), p.word(0x42)), (0x0101, 0xB51C) if accept else (0x7777, 0))
                    self.assertEqual(p.word(0xBD), (0xFFF8 if stage == 1 else 0) if accept else 0x4545)
                    self.assertEqual((p.byte(0xC1), p.byte(0xA1)), (0x13, 1) if accept else (0x17, 0))
                    if accept and stage:
                        p.d = 0
                        p.run(0x00B51C, stop=(0x00B529,))
                        self.assertEqual(p.word(0xF3), 0xF65A + (stage - 1) * 6)

    def test_helmet_callback_temporarily_selects_player_and_bypass_retains_override(self):
        for helmet, old in [(0, 0), (1, 0), (1, 2)]:
            p = self.probe(d=0x0D18)
            for a, v in [(0x1FAE, 7), (0x1F18, 3), (0x1FD1, helmet), (0x1FE1, old)]:
                p.put(a, v)
            p.put(p.d + 2, 0xCAFE, 2)
            p.run(0x13C5BD)
            admitted = helmet and not old
            self.assertEqual((p.d, p.word(p.d + 2)), (0x0D18, 0xCAFE))
            self.assertEqual(p.word(0x09DA), 0x78 if admitted else 0)
            self.assertEqual([p.byte(a) for a in [0x1F45, 0x1F4F, 0x0A55]], [2 if admitted else 0] * 3)
            self.assertEqual(p.byte(0x1F5F), 0 if admitted else 16)
            if admitted:
                self.assertEqual((p.byte(0x1FE1), p.byte(0xF2)), (2, 0xA6))
                p.put(0xF2, 0x98)
                p.d = 0
                p.run(0x00B51C, stop=(0x00B529,))
                self.assertEqual(p.word(0xF3), 0xF654)

    def test_helmet_fallback_preserves_gates_only_at_stage_11_point_3(self):
        for stage, checkpoint in [(11, 2), (11, 3), (10, 3), (0, 0)]:
            p = self.probe(d=0x09D8)
            p.put(0x1FAE, stage)
            p.put(0x1F18, checkpoint)
            p.put(0x1FD1, 1)
            p.put(p.d + 2, 0x0410, 2)
            for a in (0x1F45, 0x1F4F, 0x0A55):
                p.put(a, 7)
            p.run(0x049245)
            expected = 7 if stage == 11 and checkpoint == 3 else 0
            self.assertEqual([p.byte(a) for a in [0x1F45, 0x1F4F, 0x0A55]], [expected] * 3)
            self.assertEqual((p.word(p.d + 2), p.byte(0x1FE1)), (0, 0))

    def test_helmet_map_all_nineteen_phases_and_stage_ramp_thresholds(self):
        for stage, ramp in enumerate((18, 22, 24, 15, 21, 18, 26, 20), 1):
            with self.subTest(stage=stage):
                p = self.probe(d=0x09D8)
                for a, value in [(0x1FAE, stage), (0x1FD1, 1), (0xC1, 23), (p.d + 0x11, 0x72),
                                 (p.d + 5, 128), (p.d + 8, 136), (p.d, 1), (p.d + 1, 2),
                                 (0x1F45, 2), (0x1F4F, 2), (p.d + 0x7D, 2)]:
                    p.put(a, value)
                p.run(0x04A63C)
                p.run(0x04A81C)
                phases = [0] * 19
                selectors = [p.byte(0xF2)]
                # Step only the current player action. Child slots and task work stay pending.
                while p.byte(p.d + 2):
                    state = p.byte(p.d + 3)
                    self.assertLess(sum(phases), 330)
                    phases[state // 2] += 1
                    if state == 0x1A:
                        visits = phases[state // 2]
                        p.put(0x09CC, visits)
                        p.put(p.d + 0x3B, 0x40 if visits == 3 else 0)
                    p.run(0x04823F, stop=(0x048244,), limit=3000)
                    self.assertEqual((p.m, p.ix, p.d, p.db), (8, 8, 0x09D8, 6))
                    if 0x00B4FF in p.trace:
                        selectors.append(p.byte(0xF2))
                    if state == 0:
                        self.assertEqual((p.word(0x0A93), p.word(0x0302)), (0x0101, 0))
                        self.assertEqual((p.word(p.d + 0x9A), p.word(p.d + 0x8B)), (0x03C0, 0x01E0))
                    elif state == 0x10:
                        self.assertEqual([p.byte(i) for i in (0xCB, 0xCC, 0xCD)], [phases[8]] * 3)
                    elif state == 0x18:
                        self.assertEqual(p.word(0x302), min(30, phases[12]) * 32)
                    elif state == 0x1A:
                        self.assertEqual(p.word(0x302), 0x1E0 if visits % 2 else 0x3C0)
                    elif state == 0x1C:
                        self.assertEqual((p.word(0x0302), p.word(0x0A93)), (0x03A0, 0))
                    elif state == 0x1E:
                        self.assertEqual(p.word(0x302), max(0, 29 - phases[15]) * 32)
                self.assertEqual(phases, [1, 20, 1, 20, 1, 20, 1, 48, ramp, 1, 60, 1, 31, 3, 1, 30, 30, ramp, 1])
                self.assertEqual(sum(phases), 270 + 2 * ramp)
                self.assertEqual((p.byte(p.d + 0x4E), p.byte(0x1FE1), p.byte(0xC1)), (29, 2, 19))
                self.assertEqual([p.byte(a) for a in [0x1F22, 0x1F45, 0x1F4F, p.d + 0x7D, 0xCB, 0xCC, 0xCD]], [0] * 7)
                tail = {2: [0x32], 3: [0x66], 4: [0x74]}.get(stage, [])
                self.assertEqual(selectors, [0x98 + 2 * stage, 0x98, 0xCE] + tail)
                self.assertEqual([p.byte(a + 11) for a in range(0x1818, 0x18D8, 32)],
                                 [8, 7, 9, 10, 10, 0 if stage == 7 else 10])

    def test_helmet_final_delay_exits_on_nonzero_and_wrap(self):
        p = self.probe(d=0x09D8)
        p.put(p.d + 2, 0x2478, 2)
        p.put(p.d + 0x4E, 1)
        p.run(0x048E9F)
        self.assertEqual((p.word(p.d + 2), p.byte(p.d + 0x4E)), (0x2478, 0))
        p.run(0x048E9F)
        self.assertEqual((p.word(p.d + 2), p.byte(p.d + 0x4E)), (0, 255))

    def test_helmet_markers_all_stage_rows_masks_and_camera_wrap(self):
        # X and Y offsets, ownership register, bit mask. Stage seven with bit zero
        # clear tests the scanner alone, bypassing the normal helmet admission.
        rows = [
            [(77, 43, 0x1FD7, 16), (181, 59, 0x1FD4, 1), (117, 83, 0x1FD7, 1)],
            [(85, 43, 0x1FD4, 2), (149, 43, 0x1FD1, 16), (197, 35, 0x1FD1, 8)],
            [(61, 123, 0x1FD4, 4), (101, 99, 0x1FD7, 8), (229, 59, 0x1FD7, 32)],
            [(77, 35, 0x1FD4, 8), (117, 51, 0x1FD7, 2), (165, 43, 0x1FD7, 128)],
            [(101, 35, 0x1FD1, 4), (117, 59, 0x1FD4, 16), (157, 75, 0x1FD1, 32)],
            [(53, 51, 0x1FD7, 4), (69, 75, 0x1FD7, 64), (77, 59, 0x1FD4, 32)],
            [(93, 83, 0x1FD4, 64), (101, 59, 0x1FD1, 64), (141, 43, 0x1FD1, 1)],
            [(69, 43, 0x1FD1, 128), (93, 35, 0x1FD1, 2), (221, 59, 0x1FD4, 128)],
        ]
        for stage, definitions in enumerate(rows, 1):
            for owned in range(8):
                p = self.probe(d=0x09D8)
                p.put(0x1FAE, stage)
                p.put(0x09E9, 0xEE)
                p.put(0x1E5D, 0xFFE0, 2)
                p.put(0x1E60, 0x07CD, 2)
                expected = []
                for i, (x, y, reg, bit) in enumerate(definitions):
                    if owned & (1 << i):
                        p.put(reg, p.byte(reg) | bit)
                    else:
                        expected.append(((x - 32) & 65535, y + 0x07CD))
                p.run(0x049036)
                self.assertEqual((p.d, p.db, p.m, p.ix), (0x09D8, 6, 8, 8))
                self.assertEqual((p.trace.count(0x04906B), p.trace.count(0x049080)), (4, 3))
                tail = 0x06B01C + (stage - 1) * 19 + 18
                self.assertEqual(p.word(16), int.from_bytes(asm.read(self.image, tail + 3, 2), "little"))
                self.assertEqual(p.trace.count(0x0490E5), len(expected))
                for i, pair in enumerate(expected):
                    slot = 0x1818 + 32 * i
                    self.assertEqual((p.word(slot + 5), p.word(slot + 8)), pair)
                    self.assertEqual((p.word(slot + 10), p.word(slot + 12), p.byte(slot + 17)), (0x0A10, 0x0A93, 0x60))
                self.assertEqual(p.word(0x1818 + 32 * len(expected)), 0)

    def test_helmet_effect_controls_are_independent_and_release_on_the_active_pass(self):
        p = self.probe(d=0x09D8)
        p.put(0x1FAE, 1)
        p.put(0x0A93, 0x0101, 2)
        p.put(p.d + 5, 128, 2)
        p.put(p.d + 8, 136, 2)
        p.run(0x048F43)
        p.run(0x048F8F)
        p.run(0x049036)
        slots = list(range(0x1818, 0x18D8, 32))
        self.assertEqual([p.word(s + 12) for s in slots], [0x0A93, 0x0A94] + [0x0A93] * 4)
        self.assertEqual([(p.word(s + 5), p.word(s + 8)) for s in slots[:3]], [(138, 123)] * 3)
        self.assertEqual([p.byte(s + 11) for s in slots], [8, 7, 9, 10, 10, 10])
        p.run(0x00DB07, limit=3000)
        self.assertEqual(p.trace.count(0x04B967), 6)
        self.assertEqual(p.trace.count(0x02D636), 0)
        self.assertEqual([p.byte(s + 22) for s in slots], [0x7E] * 6)
        p.put(0x0A94, 0)
        p.run(0x00DB07, limit=3000)
        self.assertEqual(p.trace.count(0x02D636), 5)
        self.assertEqual([p.word(s + 2) for s in slots], [0x1E1E, 0] + [0x1E1E] * 4)
        p.put(0x0A93, 0)
        p.run(0x00DB07, limit=3000)
        self.assertEqual([p.word(s) for s in slots], [0] * 6)
        self.assertEqual(p.trace.count(0x02D928), 5)

    def test_helmet_slot_failure_continues_scanning_and_advancing_phase(self):
        p = self.probe(d=0x09D8)
        for slot in range(0x1818, 0x1D18, 32):
            p.put(slot + 1, 1)
        p.put(0x1FAE, 1)
        p.put(p.d + 3, 12)
        p.run(0x048E9F, limit=2000)
        self.assertEqual((p.trace.count(0x02D859), p.byte(p.d + 3), p.byte(p.d + 0x4E)), (2, 14, 48))
        p.put(p.d + 3, 24)
        p.run(0x048E9F, limit=2500)
        self.assertEqual((p.trace.count(0x02D859), p.byte(p.d + 3)), (3, 26))
        self.assertFalse(any(0x1818 <= a & 65535 < 0x1D18 for a, _ in p.writes))

    def test_shoulder_vetoes_and_countdown_do_not_consume_a_switch(self):
        for offset, value in [(0xAB, 2), (0xAB, 1), (0xB6, 1), (0x1F36, 1), (0x6E, 1), (0x35, 1),
                              (0xAA, 1), (0x7E, 1), (0x1F45, 1), (2, 0x18), (2, 0x42), (0x3A, 0)]:
            p = self.probe(d=0x09D8)
            p.put(p.d + 0x33, 2)
            p.put(p.d + 0x36, 0x30)
            p.put(p.d + 0x3A, 0x10)
            p.put(p.d + offset if offset < 256 else offset, value)
            p.run(0x04AFBF)
            self.assertEqual(p.byte(p.d + 0x33), 2)
            self.assertEqual(p.writes, [(p.d + 0xAB, value - 1)] if offset == 0xAB else [])

    def test_shoulder_sparse_candidates_and_crossing_buster(self):
        # $14 is a synthetic candidate. Ordinary inventory leaves that ownership bit clear.
        for old, edge, held, owned, expected, passes in [
            (0, 16, 16, {2: 0xBF, 4: 0x40, 6: 0xFF}, 4, 1),
            (0, 32, 32, {20: 0x40}, 20, 1),
            (0, 48, 0, {4: 0x40, 12: 0x40}, 12, 1),
            (0, 32, 32, {}, 0, 2),
            (2, 32, 32, {20: 0x40}, 0, 2),
            (20, 16, 16, {2: 0x40}, 0, 2),
            (4, 16, 48, {6: 0x40}, 0, 1),
            (4, 32, 48, {2: 0x40}, 0, 1),
        ]:
            p = self.probe(d=0x09D8)
            for offset, value in [(0x33, old), (0x36, held), (0x3A, edge), (0x8E, 1),
                                  (0x7E, 2), (0x57, 250), (0x5B, 1), (0x8F, 5)]:
                p.put(p.d + offset, value)
            for delta, value in owned.items():
                p.put(0x1FBA + delta, value)
            p.put(0x1F38, 0xF0)
            p.put(0x1F64, 7)
            p.put(0xA1, 4)
            p.run(0x04AFBF)
            self.assertEqual((p.byte(p.d + 0x33), p.trace.count(0x04B0A5)), (expected, passes))
            self.assertEqual((p.byte(p.d + 0x57), p.byte(p.d + 0x5B), p.byte(p.d + 0x8F)),
                             (250 if expected else 201, 1, 5))
            self.assertEqual((p.byte(p.d + 0x11), p.byte(0x1F23), p.byte(0x1F38), 0x00872F in p.trace),
                             (2, 0, 16, True) if expected else (0, 4, 240, False))
            self.assertEqual((p.byte(0xA1), p.byte(0xA2), p.byte(0x1F64)), (0, 2, 0))
            self.assertEqual((p.d, p.db, p.m, p.ix), (0x09D8, 6, 8, 8))

    def test_shoulder_confirmation_uses_raw_index_and_repeats_palette_mark(self):
        for selected, setting in enumerate((3, 2, 1, 1, 1, 1, 1, 2, 3, 3, 1)):
            p = self.probe(d=0x09D8)
            p.put(p.d + 0x3A, 0x10)
            p.put(p.d + 0x5B, 1)
            p.put(p.d + 0x8F, 5)
            if selected:
                p.put(0x1FBA + 2 * selected, 0x40)
            commands = []
            p.run(0x04AFBF, hooks={0x01802B: lambda q: commands.append(q.a & 255)}, limit=1400)
            self.assertEqual((p.byte(p.d + 0x33), p.byte(p.d + 0x67)), (selected * 2, setting))
            self.assertEqual((p.byte(0xA2), commands), (3, [3]) if selected else (2, []))
            self.assertEqual((p.byte(p.d + 0x5B), p.byte(p.d + 0x8F)), (0, 0) if selected else (1, 5))

    def test_pause_retargets_player_for_old_hyper_selection_before_installing_cursor(self):
        for old in (0, 2, 18, 20):
            p = self.probe(d=0x1ED8)
            p.put(p.d + 10, 4)
            p.put(0x0A0B, old)
            p.put(0x09D8 + 0xAC, 0xFF)
            p.put(0x09D8 + 0x87, 0xFF)
            cleared = (0xBE, 0x8E, 0x8F, 0xB7, 0x58, 0x5B, 0x5A, 0x57)
            for offset in cleared:
                p.put(0x09D8 + offset, 2)
            snapshots = []
            p.run(0x00D651, stop=(0x00D660,), hooks={
                0x01802B: lambda q: snapshots.append((q.d, q.byte(0x0A0B), q.a & 255))})
            self.assertEqual((p.d, p.db, p.byte(0x0A0B), p.m, p.ix), (0x1ED8, 6, 4, 8, 8))
            self.assertEqual(snapshots, [(0x09D8, 18, 3)] if old == 18 else [])
            self.assertEqual((p.byte(0x09D8 + 0xAC), p.byte(0x09D8 + 0x87)),
                             (0x79, 0xBF) if old == 18 else (0xFF, 0xFF))
            self.assertEqual([p.byte(0x09D8 + offset) for offset in cleared],
                             [0 if old == 18 else 2] * len(cleared))

    def charged_fang(self, **kw):
        p = self.probe(d=0x09D8, **kw)
        for offset, value in [(0x33, 0x10), (0x58, 4), (0x5A, 7), (0x5B, 1),
                              (0x8E, 1), (0x8F, 2), (0xB7, 3)]:
            p.put(p.d + offset, value)
        p.put(0x1FC9, 0xC1AA, 2)
        return p

    def test_charged_fang_ineligible_retains_charge_and_does_not_search(self):
        for offset, value in [(2, 0x2C), (0x33, 0x12), (0x35, 1), (0x58, 0), (0x5B, 2),
                              (0x1FCA, 0xC0), (0x1FCA, 0x80), (0x1FCA, 0x40), (0x1FCA, 0)]:
            p = self.charged_fang()
            p.put(p.d + offset if offset < 256 else offset, value)
            p.run(0x04B7C5)
            self.assertEqual((p.pc, p.writes), (0x04B828, []))

    def test_charged_fang_bit_zero_bypasses_cancel_and_whole_energy_ignores_both_flags(self):
        for held, flag, allowed in [(0, 0, True), (0x40, 1, False), (0x41, 1, True), (1, 1, True)]:
            p = self.charged_fang()
            p.put(p.d + 0x37, held)
            p.put(0x1F71, flag)
            p.put(0x1FCA, 1)
            commands = []
            p.run(0x04B7C5, hooks={0x01802B: lambda q: commands.append(q.a & 255)})
            self.assertEqual((p.byte(0x10D8), commands), (1, [3]) if allowed else (0, []))
            self.assertEqual((p.word(0x1FC9), p.byte(0xA2)), (0x01AA, 1))
            self.assertEqual([p.byte(p.d + i) for i in (0x58, 0x5A, 0x5B, 0x8E, 0x8F, 0xB7)], [0] * 6)

    def test_charged_fang_allocates_even_last_slot_and_consumes_charge_on_exhaustion(self):
        for busy in range(10):
            p = self.charged_fang()
            p.put(p.d + 2, 0x68 if busy & 1 else 0x6A)
            p.put(p.d + 3, 4)
            for i in range(9):
                slot = 0x10D8 + i * 64
                if i < busy:
                    p.put(slot, 1 if i & 1 else 0x0100, 2)
                p.put(slot + 10, 0xEFDA, 2)
            at_command = []
            p.run(0x04B7C5, hooks={0x01802B: lambda q: at_command.append(
                (q.a & 255, q.byte(q.d + 0x35), q.byte(q.d + 0xC4), q.byte(q.d + 0x58)))})
            created = int(busy < 9)
            self.assertEqual(at_command, [(3, created, created, 4)])
            self.assertEqual(p.trace.count(0x02D8C9), min(9, busy + 1))
            self.assertEqual((p.word(p.d + 2), p.byte(p.d + 0x2F)), (8, 8))
            self.assertEqual((p.word(0x1FC9), p.byte(p.d + 0x58), p.byte(0xA2)), (0xC1AA, 0, 1))
            self.assertEqual((p.d, p.db, p.m, p.ix), (0x09D8, 6, 8, 8))
            for i in range(9):
                slot = 0x10D8 + i * 64
                status = (1 if i & 1 else 0x0100) if i < busy else int(i == busy)
                self.assertEqual((p.word(slot), p.word(slot + 10)), (status, 0x17 if i == busy else 0xEFDA))

    def test_charged_fang_existing_count_distinguishes_helper_z_and_partial_cancel(self):
        for action, held, reset, recheck in [(0, 0, True, False), (0x1E, 0x40, True, False),
                                             (0x3A, 0x40, False, False), (0x12, 0x40, False, True)]:
            p = self.charged_fang()
            p.put(p.d + 2, action)
            p.put(p.d + 0x37, held)
            p.put(p.d + 0xC4, 1)
            commands = []
            p.run(0x04B7C5, hooks={0x01802B: lambda q: commands.append(q.a & 255)})
            self.assertIn(0x01B163, p.trace)
            self.assertEqual((0x04B7F2 in p.trace, 0x02D8C4 in p.trace), (recheck, False))
            self.assertEqual((p.byte(p.d + 0xC4), p.byte(p.d + 0x8E), p.byte(p.d + 0xB7)), (1, 1, 3))
            self.assertEqual([p.byte(p.d + i) for i in (0x58, 0x5A, 0x5B, 0x8F)],
                             [0] * 4 if reset else [4, 7, 1, 2])
            self.assertEqual((commands, p.byte(0xA2)), ([3] if reset else [], 0))

    def test_pending_ec_restores_animation_only_with_negative_pose(self):
        for action, pose in [(0x0C, 0x80), (0x58, 0x80), (0, 0x80), (0, 0x7F)]:
            p = self.probe(d=0x09D8)
            for offset, value in [(2, action), (0xA3, 0xEC), (0x50, pose), (0xAD, 0x19), (0x6F, 3), (0x16, 0x18)]:
                p.put(p.d + offset, value)
            commands = []
            p.run(0x048213, stop=(0x04823C,), hooks={0x01802B: lambda q: commands.append(q.a & 255)})
            self.assertEqual((commands, p.byte(p.d + 0xA3)), ([], 0xEC) if action else ([3], 0))
            restored = action == 0 and pose == 0x80
            self.assertEqual([p.byte(p.d + i) for i in (0x50, 0xAD, 0x6F, 0x16)],
                             [0x10, 0x16, 0, 0] if restored else [pose, 0x19, 3, 0x18])
            if restored:
                self.assertEqual((p.word(p.d + 0x14), p.byte(p.d + 0x13), p.byte(p.d + 0x17)), (0xD06E, 2, 0xB9))

    def test_shoulder_switch_can_admit_fang_in_same_prepass_with_synthetic_first_stock(self):
        for stock in (0, 1):
            p = self.probe(d=0x09D8)
            for offset, value in [(0x36, 16), (0x3A, 16), (0x37, 64), (0x58, 8), (0x5B, 1), (0x8E, stock)]:
                p.put(p.d + offset, value)
            p.put(0x1FCA, 0x41)
            calls = []
            p.run(0x04804B, stop=(0x048054,), limit=1400,
                  hooks={0x01802B: lambda q: calls.append((q.trace[-1], q.a & 255))})
            self.assertEqual(calls, [(0x04A7D2 if stock else 0x04AD81, 3)])
            self.assertEqual([p.byte(p.d + i) for i in (0x33, 0x35, 0x58, 0x5B, 0x8E, 0xC4)],
                             [16, stock, 0 if stock else 8, 0, 0, stock])
            self.assertEqual(p.word(0x10E2), 0x17 if stock else 0)


if __name__ == "__main__":
    unittest.main()
