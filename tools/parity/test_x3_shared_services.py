"""X3 USA helper contracts beyond the original 41-call review queue.

Fixtures supply WRAM and device inputs only. They run original instructions
against the configured image without claiming scene or rendering parity.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, N, V, Z, Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3SharedServicesTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def probe(self, **kw):
        return Probe(self.image, db=6, **kw)

    def test_carrier_speed_clone_inherits_facing_and_preserves_vertical_motion(self):
        self.assertEqual(asm.read(self.image, 0x3CB082, 21), asm.read(self.image, 0x3CB097, 21))
        for flags in (0x80, 0xC0, 0x3F, 0x7F):
            p = self.probe(d=0xD18, x=0x25, y=0x78, p=C | V | Z)
            p.put(0xD29, flags)
            p.put(0xD34, 0xFD00, 2)
            p.run(0x3CB082)
            speed = 0x80 if flags & 64 else 0xFF80
            self.assertEqual((p.a, p.x, p.y, p.word(0xD32), p.word(0xD34)), (speed, 0x25, 0x78, speed, 0xFD00))
            self.assertEqual(p.p & (N | Z | C | V), C | V | (0 if flags & 64 else N))

    def test_carrier_all_deployments_and_independent_pool_failures(self):
        for mode in range(5):
            for full in ("none", "cargo", "effects", "mount"):
                for player in (199, 200):
                    p = self.probe(d=0xD18)
                    p.put(0xD18, 1)
                    p.put(0xD22, 0x35)
                    p.put(0xD23, mode)
                    p.put(0xD1D, 200, 2)
                    p.put(0xD20, 160, 2)
                    p.put(0x9DD, player, 2)
                    p.put(0xD4C, 0x55)
                    occupied = {"none": (), "cargo": range(0xD58, 0x10D8, 64),
                                "effects": range(0x1818, 0x1D18, 32), "mount": range(0x1318, 0x1518, 64)}
                    for slot in occupied[full]:
                        p.put(slot, 1)
                    p.run(0x3CAB55, limit=2000)
                    expected = (2 if full == "cargo" else 0) if mode < 2 else (4, 2, 14)[mode - 2]
                    self.assertEqual(p.byte(0xD1A), expected)
                    self.assertEqual(0x3CB082 in p.trace, mode in (0, 1, 3))
                    self.assertEqual(0x3CB097 in p.trace, mode == 4)
                    self.assertEqual(p.word(0xD32), 0 if mode == 2 else 0x80 if player == 200 else 0xFF80)
                    self.assertEqual(p.byte(0xD4C), 1 if mode == 2 else 0x55)
                    if mode != 4:
                        self.assertEqual((p.word(0xD4D), p.word(0xD34)), (200, 0))
                    if mode in (0, 1, 3):
                        self.assertEqual(p.trace.index(0x3CB082) < p.trace.index(0x3CB027), expected == 2)

    def carrier_map(self, speed, material):
        p = self.probe(d=0xD18, x=0x56, y=0x78, p=C | V)
        p.put(0xD1D, 0xF5, 2)
        p.put(0xD20, 0x1A4, 2)
        p.put(0xD29, 0x40 if speed & 0x8000 else 0)  # Deliberately opposite the sign.
        p.put(0xD32, speed, 2)
        p.put(0x9C2, 0x7EC400, 3)
        if speed & 0x8000:
            p.put(0x7EE820, 3)
            p.put(0x7E2F5C, 0x105, 2)
        else:
            p.put(0x7EE821, 3)
            p.put(0x7E2F40, 0x105, 2)
        p.put(0x7EC505, material)
        return p

    def test_carrier_material_probe_follows_speed_not_facing_across_a_scene_edge(self):
        for speed in (0, 0x80, 0xFF80, 0x8000):
            for material in (0x00, 0x80, 0x81, 0xFF):
                p = self.carrier_map(speed, material)
                p.run(0x3CB069)
                dx = -19 if speed & 0x8000 else 19
                self.assertEqual((p.word(0), p.word(2), p.word(0xD41)), (0xF5 + dx, 0x1A4, dx & 255))
                self.assertEqual((p.a, p.x, p.y, p.d, p.db), (material & 127, 0x56, 5, 0xD18, 6))
                self.assertEqual(p.p & (N | Z | V | C), V | C | (0 if material & 127 else Z))

    def test_carrier_terrain_precedes_range_and_cargo_retirement_precedes_both(self):
        p = self.carrier_map(0x80, 0x81)
        p.put(0xD4C, 1)
        p.run(0x3CAD6E)
        self.assertNotIn(0x3CB0C1, p.trace)
        self.assertEqual((p.word(0xD32), p.byte(0xD4C), p.byte(0xD1C)), (0xFF80, 1, 0x80))
        p = self.carrier_map(0x80, 0x81)
        p.put(0xD51, 0xD58, 2)
        p.put(0xD59, 4)
        p.run(0x3CAD1A, stop=(0x3CAD4C,))
        self.assertNotIn(0x3CB069, p.trace)
        self.assertEqual((p.pc, p.word(0xD5D), p.word(0xD60)), (0x3CAD4C, 0xF5, 0x1B4))

    def test_carrier_turn_negates_word_and_replaces_all_cached_bits(self):
        for speed in (0, 0x80, 0x0123, 0x8000, 0xFF80):
            p = self.probe(d=0xD18, p=C | V)
            p.put(0xD28, 0xA155, 2)
            p.put(0xD32, speed, 2)
            p.put(0xD34, 0xFF22, 2)
            for flags, vx in ((0xE1, -speed & 0xFFFF), (0xA1, speed)):
                p.run(0x3CB0AC)
                self.assertEqual((p.word(0xD28), p.word(0xD32), p.word(0xD34)), (flags * 0x101, vx, 0xFF22))
                self.assertEqual((p.a, p.p & (N | Z | C | V)),
                                 (vx, C | V | (N if vx >= 0x8000 else 0 if vx else Z)))

    def test_carrier_range_on_both_sides_turns_before_decrement(self):
        for delta in (-128, -127, 127, 128):
            p = self.carrier_map(0x80, 0x80)
            p.put(0xD1C, 0xFE)
            p.put(0xD4D, 0xF5 - delta, 2)
            p.put(0xD4C, 1)
            p.run(0x3CAD72)
            turn = abs(delta) == 128
            self.assertEqual(0x3CB0AC in p.trace, turn)
            self.assertEqual((p.byte(0xD4C), p.byte(0xD1A)), (1, 0) if turn else (0, 6))
            self.assertEqual(p.byte(0xD1C), 0xFE)
            for anchor in (5, 0xFFF5):
                p.put(0xD4D, anchor, 2)
                p.put(0xD1D, anchor + delta, 2)
                p.run(0x3CB0C1)
                self.assertEqual((p.a & 255, p.p & Z), (1, 0) if turn else (0, Z))

    def crusher_child(self, body_x):
        p = self.probe(d=0xD98, p=C)
        p.put(0xDD6, 0xD58, 2)
        p.put(0xD5D, body_x, 2)
        p.put(0xD60, 74, 2)
        p.put(0xD5C, 0xA5)
        p.put(0xD9C, 0x55)
        p.put(0xD9D, 9, 2)
        p.put(0xD9F, 0x77)
        p.put(0xDA0, 118, 2)
        p.put(0xDAB, 10)
        return p

    def test_crusher_word_follow_and_arithmetic_flags(self):
        for x, result, flags in ((1, 0xFFFF, N), (2, 0, Z | C), (0x8000, 0x7FFE, V | C), (100, 98, C)):
            p = self.crusher_child(x)
            p.run(0x3CA805)
            self.assertEqual((p.a, p.x, p.y, p.word(0xD9D), p.p & (N | V | C | Z)), (result, 0x58, 0, result, flags))
            self.assertEqual((p.byte(0xD9C), p.byte(0xD9F), p.word(0xDA0)), (0x55, 0x77, 118))

    def test_crusher_arm_and_tracks_sample_the_same_signal_on_opposite_sides_of_follow(self):
        for signal in (0, 1, 2, 3):
            arm = self.crusher_child(100)
            arm.put(0x7FCD91, signal)
            arm.run(0x3CA41E, stop=(0x3CA43C,))
            self.assertEqual((arm.word(0xD9D), arm.word(0xDA0)),
                             (9, 118) if signal in (1, 3) else (98, 74))
            self.assertEqual((arm.byte(0xD9C), arm.byte(0xD9F)), (0x55, 0x77))
            track = self.crusher_child(100)
            track.put(0x7FCD91, signal)
            track.run(0x3CA52E)
            self.assertEqual((track.word(0xD9D), track.word(0xDA0)), (100, 118))
            self.assertEqual(track.byte(0x7FCD91), 5 if signal == 2 else signal)
            self.assertEqual((track.byte(0xD9B), track.byte(0xDD1)), (2, 96) if signal == 3 else (0, 0))
        for i in range(96):
            track.run(0x3CA550)
            self.assertEqual((track.byte(0xD9B), track.word(0xDB2)), (4, 0xFD00) if i == 95 else (2, 0))

    @staticmethod
    def fill_effects(p, free):
        for i in range(40):
            if i not in free:
                p.put(0x1818 + 32 * i, 1)

    def test_atareeter_pass_gate_and_two_trails_precede_eating(self):
        for clock in (0, 7, 8, 9):
            for flags in (0, 64):
                for free in ([], [5], [5, 39]):
                    p = self.probe(d=0xD18)
                    self.fill_effects(p, free)
                    p.put(0x9CB, clock)
                    p.put(0xD29, flags)
                    p.put(0xD1D, 100, 2)
                    p.put(0xD20, 120, 2)
                    for i in free:
                        slot = 0x1818 + 32 * i
                        p.put(slot + 4, 0x41)
                        p.put(slot + 7, 0x80)
                        p.put(slot + 18, 12)
                    p.run(0x07DD03, stop=(0x07DD26,), limit=1500)
                    eligible = clock % 8 == 0
                    self.assertEqual(p.trace.count(0x02D859), 2 if eligible else 0)
                    self.assertNotIn(0x07DE0D, p.trace)
                    if eligible:
                        self.assertLess(p.trace.index(0x07DD11), p.trace.index(0x07DD14))
                    for order, i in enumerate(free):
                        slot = 0x1818 + 32 * i
                        if not eligible:
                            self.assertEqual(p.word(slot), 0)
                            continue
                        dx = 0 if order else 10 if flags else -10
                        self.assertEqual((p.word(slot + 5), p.word(slot + 8)), (100 + dx, 124))
                        self.assertEqual((p.byte(slot + 4), p.byte(slot + 7), p.byte(slot + 18)), (0x41, 0x80, 2))
                        self.assertEqual((p.word(slot + 26), p.word(slot + 28)), (0, 64))
                        p.d = slot
                        p.run(0x02F35B)
                        self.assertEqual((p.byte(slot + 7), p.word(slot + 8)), (0x40, 124))

    def test_atareeter_trail_status_is_not_an_allocation_result(self):
        for status in (0, N | C | Z | V):
            for full in (False, True):
                p = self.probe(d=0xD18, y=1, p=status)
                if full:
                    self.fill_effects(p, [])
                saved = p.p
                p.run(0x07DE18)
                self.assertEqual((p.p, p.db, p.d), (saved, 6, 0xD18))
                self.assertEqual((p.a & 255, p.x, p.y), (1, 0x18, 1) if full else (0x80, 0x45, 2))

    def devoux(self, seed):
        p = self.probe(d=0xD18, y=0x7A, p=V)
        p.put(0xD22, 0x29)
        p.put(0xD2E, 0x5A)
        p.put(0xD29, 0x0F)
        p.put(0xD1D, 100, 2)
        p.put(0xD20, 0x1EF, 2)
        p.put(0x9D6, seed, 2)
        return p

    def test_devoux_impact_matches_managed_seed_cases_and_accounts_for_failed_bus_writes(self):
        for seed, final, speeds in ((0x7777, 35215, [(-17, 928), (-1, 640)]),
                                    (0x0D37, 37242, [(208, 48), (224, -881)])):
            for free in ([], [0], [0, 39]):
                p = self.devoux(seed)
                self.fill_effects(p, free)
                p.run(0x07EE2E, limit=2000)
                self.assertEqual((p.word(0x9D6), p.trace.count(0x04BE35), p.trace.count(0x02D859)), (final, 6, 2))
                self.assertEqual((p.word(0xD20), p.byte(0xD50), p.y), (0x1EF, 0xEF, 0x7A))
                self.assertEqual(p.p & (N | Z | C | V), N | (0 if len(free) == 2 else C))
                self.assertEqual(p.word(2), 0x1CF8 if len(free) == 2 else 0x2B85)
                failed_writes = []
                for vx, vy in speeds[len(free):]:
                    payload = [vx & 255, (vx >> 8) & 255, vy & 255, (vy >> 8) & 255, 32, 0]
                    failed_writes.extend((0x062B9F + i, v) for i, v in enumerate(payload))
                self.assertEqual([(a, b) for a, b in p.writes if (a & 0xFFFF) >= 0x2000], failed_writes)
                for i, idx in enumerate(free):
                    slot = 0x1818 + idx * 32
                    self.assertEqual((p.word(slot + 10), p.word(slot + 8)), (0x852B, 0x105))
                    expected = [n & 0xFFFF for n in speeds[i]] + [32]
                    self.assertEqual([p.word(slot + n) for n in (26, 28, 30)], expected)
                    p.d = slot
                    p.run(0x02FD2B)
                    self.assertNotIn(0x04BE35, p.trace)
                    self.assertEqual([p.word(slot + n) for n in (26, 28, 30)], expected)
                    self.assertEqual((p.byte(slot + 23), p.byte(slot + 11)), (0x87, (idx & 1) * 32))

    def test_devoux_both_spike_paths_skip_the_burst_but_only_one_skips_the_command(self):
        for start in (0x07EB85, 0x07EBF0):
            for material in (0x01, 0x3F, 0xBF):
                p = self.devoux(0x1234)
                p.put(0x9C2, 0x7EC400, 3)
                p.put(0x7EC400, material)
                p.run(start)
                spike = (material & 127) == 63
                self.assertEqual(p.trace.count(0x04BE35), 0 if spike else 6)
                self.assertEqual(0x01802B in p.trace, not spike or start == 0x07EB85)
                if spike:
                    self.assertEqual((p.byte(0xD1A), p.byte(0xD4E)), (10, 120))
                elif start == 0x07EB85:
                    self.assertEqual((p.byte(0xD1A), p.word(0xD34)), (8, 0))
                else:
                    self.assertEqual((p.word(0xD34), p.byte(0xD36)), (0x380, 32))

    def test_devoux_low_byte_addition_controls_overflow_and_wrap(self):
        for original in (0, 0x69, 0x6A, 0x7F, 0x80, 0xE9, 0xEA, 0xEF):
            p = self.devoux(0x7777)
            p.put(0xD20, original)
            p.run(0x07EE2E)
            expected = (original + 22) & 255
            self.assertEqual([p.word(a) for a in (0x1820, 0x1840)], [0x100 + expected] * 2)
            self.assertEqual(p.word(0xD20), 0x100 + original)
            self.assertEqual(bool(p.p & V), 0x6A <= original <= 0x7F)
            self.assertEqual(bool(p.p & Z), original == 0)
            self.assertEqual(bool(p.p & N), bool(original & 128))

    def test_capsule_pulse_first_seven_transfers_match_managed_boundaries(self):
        for stage, base in ((2, 0x162), (1, 0xD6), (10, 0xD6)):
            p = self.probe(d=0xD18)
            p.put(0x1FAE, stage)
            p.run(0x13C313)
            self.assertEqual((p.word(0xD50), p.word(0xD52)), (0x808, 0x300))
            pulses = []
            for tick in range(1, 54):
                p.run(0x13C34D)
                if 0x01805B in p.trace:
                    # The program pointer advances by two four-byte records.
                    program = p.word(0x10) - 8
                    pulses.append((tick, program))
            selectors = (2, 4, 6, 0, 2, 4, 6)
            programs = [p.word(0x068180 + base + phase) for phase in selectors]
            self.assertEqual(pulses, list(zip((8, 16, 24, 32, 39, 46, 53), programs)))

    def test_capsule_stage_classification_aliases_and_two_pending_rows(self):
        ordinary = (0x8693, 0x869C, 0x86A5, 0x869C)
        enhanced = (0x86B3, 0x86BC, 0x86C5, 0x86BC)
        for stage in range(15):
            for phase in range(4):
                p = self.probe(d=0xD18, p=C | V)
                p.put(0xD50, 0x401, 2)
                p.put(0xD52, 0x200 | ((phase - 1) & 3), 2)
                p.put(0x1FAE, stage)
                p.run(0x13C34D)
                directory = ordinary if stage in (2, 5, 7, 8) else enhanced
                self.assertEqual(p.word(0x10), directory[phase] + 8)
                self.assertEqual((p.word(0xD50), p.word(0xD52)), (0x404, 0x100 | phase))
                self.assertEqual((p.m, p.ix, p.db, p.d), (8, 8, 6, 0xD18))
                self.assertEqual((p.a & 255, p.x, p.y, p.p & (N | Z | C | V)), (1, 64, 0, 0))
                stores = [a & 0xFFFF for a, _ in p.writes if 0x300 <= (a & 0xFFFF) < 0x500]
                self.assertEqual(stores, [*range(0x4E0, 0x500), *range(0x420, 0x440)])
                self.assertEqual((p.word(0), p.word(2), p.writes[-1]), (0, 0, (0xA1, 1)))

    def test_capsule_adjustments_follow_reload_and_only_guard_equality(self):
        for direction, expected in ((0, [255, 1, 3, 7, 8]), (1, [1, 2, 5, 8, 10]), (2, [1, 2, 5, 8, 10])):
            for old, after in zip((0, 1, 4, 8, 9), expected):
                p = self.probe(d=0xD18, x=direction)
                p.put(0xD50, old * 256 + 1, 2)
                p.put(0xD52, 0x103, 2)
                p.run(0x13C520, stop=(0x13C56F,))
                self.assertEqual((p.word(0xD50), p.word(0xD52), p.y), (after * 256 + old, 0x300, 0xD6))
        p = self.probe(d=0xD18, x=1, y=66, a=0x1234, p=V | C)
        p.run(0x13C520)
        self.assertEqual(p.writes, [(0xD50, 255)])
        self.assertEqual((p.a, p.x, p.y, p.p & (V | C | Z | N)), (0x1234, 1, 66, V | C | N))

    def test_capsule_terminal_charge_skips_pulse_and_wait_exit_forces_base(self):
        for charge, child in ((True, 0), (False, 0), (False, 0x101), (False, 0x201)):
            p = self.probe(d=0xD18)
            p.put(0x1FAE, 2)
            p.put(0x7FCFFC, 0xE18, 2)
            p.put(0xE18, child, 2)
            p.put(0xD4C, 1)
            p.put(0xD50, 0x201, 2)
            p.put(0xD52, 0x101, 2)
            p.run(0x13C335 if charge else 0x13C357, stop=(0x13C394,))
            if child == 0x201:
                self.assertEqual((p.word(0xD50), p.word(0xD52), p.word(0x10)), (0x302, 0x302, 0x86AD))
            else:
                self.assertEqual((p.word(0xD50), p.word(0xD52)), (0x201, 0x101))
                if charge:
                    self.assertEqual((p.byte(0xD1B), p.byte(0xD4C), p.byte(0xA1)), (6, 128, 0))
                else:
                    self.assertEqual((p.byte(0xD1B), p.byte(0xD4C), p.word(0x10)), (8, 30, 0x869B))

    def window(self):
        # Both real boot copies. MMIO here supplies synthetic ready status and
        # distinguishable edge samples. No chip arithmetic or timing is assumed.
        p = Probe(self.image, db=0)
        p.run(0x008016, stop=(0x008047,), limit=6000)
        p.put(0x7F5E, 0)
        p.put(0xC3, 0x81)
        for i in range(256):
            p.put(0x6800 + i, i)
            p.put(0x6900 + i, 255 - i)
        p.put(0xB9, 0x1FF, 2)
        p.put(0xBB, 0x7C, 2)
        return p

    def test_window_setup_inactive_descriptors_page_limits_and_channel_two(self):
        p = self.window()
        p.put(0x8F4, 0x55)
        p.put(0xC8, 0x3B)
        p.put(0x7FDFFF, 0x5A)
        p.put(0x7FE400, 0xD4)
        p.d = 0x8000
        p.run(0x08D53F, limit=1500)
        self.assertEqual((p.m, p.ix, p.db, p.d, p.p & (N | Z)), (8, 8, 6, 0x8000, N))
        self.assertEqual((p.a, p.x, p.y, p.byte(0x1519), p.byte(0x1547)), (0x102, 0xFE, 0xF4, 2, 0))
        self.assertEqual(bytes(p.byte(0x8E6 + i) for i in range(14)), asm.read(self.image, 0x06D4E3, 14))
        self.assertEqual((p.byte(0x8F4), p.byte(0x7FDFFF), p.byte(0x7FE400)), (0x55, 0x5A, 0xD4))
        for page in range(4):
            self.assertEqual({p.byte(0x7FE000 + 256 * page + i) for i in range(256)}, {0 if page & 1 else 255})
        self.assertEqual([p.word(0x1518 + i) for i in (0x1A, 0x1C, 0x22, 0x28, 0x2A, 0x2D)],
                         [511, 511, 511, 911, 220, 96])
        self.assertEqual([p.byte(i) for i in (0xCB, 0xCC, 0xCD)], [30, 30, 19])
        p.run(0x08D53F)
        self.assertEqual([p.byte(i) for i in (0x8E6, 0x8ED, 0x8F4, 0xC8, 0xC9, 0xCA)], [0, 0, 0, 187, 16, 66])
        self.assertEqual((p.byte(0x1519), p.word(0x153E), p.word(0x1FA9)), (4, 0xFF00, 0x1717))
        self.assertEqual([(a, b) for a, b in p.writes if 0x062100 <= a <= 0x0621FF], [
            (0x062128, 255), (0x062129, 0), (0x06212E, 23), (0x06212F, 23), (0x062130, 16), (0x062131, 66)])

    def test_window_checkpoint_calls_use_post_scroll_x_and_keep_a_separate_origin(self):
        p = self.window()
        p.put(0x9C8, 0x7E4000, 3)
        p.put(0xD8, 0x8004, 2)
        p.put(0x3B, 4)
        for visit in range(1, 5):
            p.put(0x9CB, visit)
            p.put(0x60, int(visit == 1))
            p.run(0x009163, limit=3000)
            self.assertLess(p.trace.index(0x009619), p.trace.index(0x08D53F))
            self.assertEqual((p.d, p.db, p.m, p.ix), (0, 6, 8, 8))
            self.assertIn(0x0091A0 if visit < 3 else 0x0091B1, p.trace)
            self.assertEqual((p.byte(0x3B), p.byte(0xD9)), (4 if visit == 1 else 6, 128 - max(0, visit - 2)))
            self.assertEqual((p.word(0xA6), p.word(0xB9)), (136 * visit, 511 if visit < 4 else 0))
            self.assertEqual((p.byte(0x8E6), p.byte(0x8ED)), (int(visit == 4),) * 2)
            if visit < 3:
                continue
            self.assertIn(0x7E26A3, p.trace)
            ports = {a: b for a, b in p.writes if 0x067F80 <= a <= 0x067F94}
            slots = [sum(ports[base + j] << (8 * j) for j in range(3)) for base in range(0x067F80, 0x067F95, 3)]
            self.assertEqual(slots, [508 + visit, 124, 911, 220, 242 - visit, 274 - visit, 0])
            self.assertEqual([(a, b) for a, b in p.writes if a in (0x7F4D, 0x7F4E, 0x7F4F, 0x4200, 0x064200)],
                             [(0x7F4D, 2), (0x7F4E, 0), (0x4200, 1), (0x7F4F, 0x22), (0x064200, 0x81)])
        self.assertEqual([p.word(i) for i in (0x1532, 0x1534, 0x153A)], [512, 0, 511])
        p.put(0xB9, 90, 2)
        p.run(0x08D53F, limit=1800)
        self.assertEqual([p.word(i) for i in (0x1532, 0x1534, 0x153A)], [513, 90, 511])

    def test_window_parity_reverses_192_samples_then_nmi_consumes_both_indirect_lists(self):
        for first in (0, 1):
            p = self.window()
            p.run(0x08D53F, limit=1500)
            p.run(0x08D53F)
            for update in range(2):
                odd = first ^ update
                p.put(0x9CB, odd)
                p.run(0x08D53F, limit=1800)
                self.assertEqual((p.a, p.x, p.y, p.p & (N | Z | C | V)), (0xFF00 + update, 192, 0, Z | C))
                base = 0x7FE000 + odd * 512
                stores = [(a, v) for a, v in p.writes if 0x7FE000 <= a <= 0x7FE3FF]
                expected = []
                for i in range(192):
                    expected.extend([(base + i, 192 - i), (base + 256 + i, 63 + i)])
                self.assertEqual(stores, expected)
                self.assertEqual((p.byte(base + 192), p.byte(base + 448)), (255, 0))
                self.assertEqual((p.word(0x973), p.word(0x977)), (base & 65535, (base + 256) & 65535))
                # Run only the descriptor and guarded table-copy parts of NMI.
                p.db = 0
                p.run(0x7E2156)
                self.assertEqual(p.byte(0xC4), 0x18 if update else 0)
                channel_writes = [(a, v) for a, v in p.writes if 0x4300 <= a <= 0x437F]
                requested = [(0x4340, 64), (0x4341, 40), (0x4342, 34), (0x4343, 9), (0x4344, 0), (0x4347, 127),
                             (0x4330, 64), (0x4331, 41), (0x4332, 38), (0x4333, 9), (0x4334, 0), (0x4337, 127)]
                self.assertEqual(channel_writes, requested if update else [])
                p.run(0x7E2314, stop=(0x7E232B,))
                self.assertEqual(p.trace.count(0x7E2326), 80 if update else 0)
                self.assertEqual(bytes(p.byte(0x922 + i) for i in range(8)),
                                 asm.read(self.image, 0x06D4F1 + odd * 8, 8) if update else bytes(8))
                p.db = 6

    def test_window_byte_angle_turns_at_negative_97_and_positive_96(self):
        p = self.probe(d=0x1518)
        p.put(0x153F, 255)
        turns = []
        for tick in range(1, 484):
            old = p.byte(0x153F)
            p.run(0x08D613)
            if old != p.byte(0x153F):
                turns.append((tick, p.byte(0x153E), p.byte(0x153F)))
        self.assertEqual(turns, [(97, 159, 1), (290, 96, 255), (483, 159, 1)])


if __name__ == "__main__":
    unittest.main()
