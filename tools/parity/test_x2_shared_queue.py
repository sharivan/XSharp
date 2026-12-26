"""X2 USA shared services, with isolated CPU inputs and no playback claims.

All instructions come from the configured image. A probe starts at the
documented entry with the gameplay bank, a private low-WRAM image and byte
registers unless specified. Tests name every mocked hardware or game boundary.
"""
import hashlib
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import C, N, V, Z, Probe


RIDER = 0x0D18
VEHICLE = 0x0CC8
PLAYER = 0x09D8
SMALL = range(0x1818, 0x1D18, 0x20)


def long_word(p, addr):
    return p.word(addr) | p.byte(addr + 2) << 16


def byte_run(p, addr, count):
    return bytes(p.byte(addr + i) for i in range(count))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2SharedQueue(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=RIDER, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_a381_crest_gates_and_cx4_operands(self):
        for grade, previous, flag in [(4, 4, 4), (1, 2, 4), (4, 0, 0)]:
            with self.subTest(grade=grade, previous=previous, flag=flag):
                p = self.probe(p=V)
                p.put(RIDER + 0x35, grade | previous << 8, 2)
                p.put(RIDER + 0x10, flag)
                p.put(RIDER + 0x1C, 0xABCD, 2)
                p.put(RIDER + 2, 0x0500, 2)
                p.run(0x02A381)
                self.assertEqual(p.pc, 0x02A3C9)
                self.assertEqual(p.word(RIDER + 0x1C), 0xABCD)
                self.assertEqual(p.word(RIDER + 2), 0x0500)
                self.assertEqual(p.writes, [])
                self.assertEqual(p.p & (Z | C | V), (Z | C | V) if grade == 4 else V)

        for previous, divisor in enumerate((236, 236, 251, 251)):
            for speed in (0, -0x380, 0x380, -0x8000):
                with self.subTest(previous=previous, speed=speed):
                    p = self.probe(p=C | V)
                    p.put(RIDER + 0x35, 4 | previous << 8, 2)
                    p.put(RIDER + 0x37, 0x93)  # Must not turn into a high index byte.
                    p.put(RIDER + 0x10, 0xA4)
                    p.put(RIDER + 0x1A, speed, 2)
                    p.put(RIDER + 2, 0x0700, 2)
                    commands = []

                    def result(cpu):
                        commands.append((cpu.a & 255, cpu.x, cpu.y, cpu.m, cpu.ix))
                        # Controlled result, independent of real Cx4 rounding.
                        cpu.put(0x067F80, 0x0389, 2)

                    p.run(0x02A381, hooks={0x7E2683: result})
                    self.assertEqual(commands, [(2, previous * 2, 5, 8, 8)])
                    self.assertEqual([v for a, v in p.writes if 0x067F80 <= a <= 0x067F85],
                                     [divisor, 0, abs(speed) & 255, abs(speed) >> 8, 0, 0])
                    self.assertEqual(p.word(RIDER + 2), 6)
                    self.assertEqual(p.word(RIDER + 0x1C), 0x0389)
                    self.assertEqual(p.word(RIDER + 0x1A), speed & 65535)
                    self.assertEqual((p.a & 255, p.d, p.db, p.m, p.ix), (6, RIDER, 6, 8, 8))
                    self.assertEqual(p.p & (N | V | C | Z), V)

    def test_a381_simultaneous_vehicle_jump_replaces_the_crest_before_motion(self):
        for edge, controlled, timer in ((0, 0x40, 0), (0x80, 0, 9), (0x80, 0x40, 0)):
            with self.subTest(edge=edge, controlled=controlled, timer=timer):
                p = self.probe(VEHICLE)
                p.put(VEHICLE + 0x35, 0x0204, 2)
                p.put(VEHICLE + 0x10, 4 | controlled)
                p.put(VEHICLE + 0x3A, edge)
                p.put(VEHICLE + 0x3C, timer)
                p.put(0x7F80, 0x0300, 2)
                selections = []
                p.run(0x02A182, stop={0x02A188}, hooks={
                    0x7E2683: lambda cpu: None,
                    0x02A619: lambda cpu: selections.append(cpu.a & 255),
                })
                self.assertIn(0x02A3C0, p.trace)
                self.assertEqual(p.word(VEHICLE + 0x1C), 0x056A if edge else 0x0300)
                self.assertEqual(p.word(VEHICLE + 2), 6)
                self.assertEqual(p.byte(VEHICLE + 0x10), 4 | controlled | (2 if edge else 0))
                self.assertEqual(p.byte(0x0A53), 0x7F if edge and controlled else 0)
                self.assertEqual(selections, [0x13 if timer else 0x10] if edge else [])

    def test_a4ca_both_columns_all_grades_both_directions_and_limit_neighbors(self):
        # There is no symmetric >= clamp. Positive descent equality accelerates.
        for grade, terrain in enumerate((1, 3, 5, 9, 0)):
            for sign in (-1, 1):
                uphill = grade < 4 and (grade % 2 == 0) == (sign > 0)
                for column in (0, 2):
                    if column:
                        magnitude = 0x600
                    elif grade == 4:
                        magnitude = 0x400
                    elif uphill:
                        magnitude = 0x380 if grade < 2 else 0x3C0
                    else:
                        magnitude = 0x480 if grade < 2 else 0x440
                    threshold = sign * magnitude
                    for vx in (threshold - 1, threshold, threshold + 1):
                        with self.subTest(grade=grade, sign=sign, column=column, vx=vx):
                            p = self.probe()
                            p.put(RIDER + 0x2E, terrain)
                            p.put(RIDER + 0x33, 0x40 if sign > 0 else 0)
                            p.put(RIDER + 0x3D, column)
                            p.put(RIDER + 0x10, 0x86)
                            p.put(RIDER + 0x1A, vx, 2)
                            p.put(RIDER + 0x1C, 0x103, 2)
                            p.put(RIDER + 0x1E, 0x2000, 2)
                            p.put(RIDER + 4, 0x11001A, 3)
                            p.put(RIDER + 7, 0x250037, 3)
                            p.run(0x02A4CA)

                            horizontal_only = False
                            if grade == 4:
                                displacement = vx + sign * 0x20
                                stored = threshold
                            elif uphill:
                                displacement = stored = vx + (0x20 if vx < threshold else -0x20)
                            else:
                                horizontal_only = vx > threshold if sign > 0 else vx <= threshold
                                displacement = stored = threshold if horizontal_only else vx + sign * 0x20
                            self.assertEqual(long_word(p, RIDER + 4), 0x11001A + displacement)
                            self.assertEqual(long_word(p, RIDER + 7), 0x250037 - (0 if horizontal_only else 0x103))
                            self.assertEqual(p.word(RIDER + 0x1A), stored & 65535)
                            self.assertEqual(p.word(RIDER + 0x1C), 0x103)
                            self.assertEqual(p.byte(RIDER + 0x10), 0x86 if uphill else 0x82)
                            self.assertEqual((p.x, p.y, p.m, p.ix), (2 * grade, column, 8, 8))
                            self.assertEqual(0x00D9E3 in p.trace, horizontal_only)

    def test_a4ca_right_descent_equality_and_the_next_visit(self):
        p = self.probe()
        p.put(RIDER + 0x1A, 0x0480, 2)
        p.put(RIDER + 0x1F, 0x20)
        p.put(RIDER + 0x2E, 3)
        p.put(RIDER + 0x33, 0x40)
        p.run(0x02A4CA)
        self.assertEqual((long_word(p, RIDER + 4), p.word(RIDER + 0x1A)), (0x4A0, 0x4A0))
        p.run(0x02A4CA)
        self.assertEqual((long_word(p, RIDER + 4), p.word(RIDER + 0x1A)), (0x920, 0x480))

    def test_a339_vehicle_boost_interval_and_effect_precede_crest(self):
        for speed in (-0x601, -0x600, -0x5FF, 0x5FF, 0x600):
            for sign in (-1, 1):
                with self.subTest(speed=speed, sign=sign):
                    p = self.probe(VEHICLE)
                    p.put(VEHICLE + 0x37, 0x80)
                    p.put(VEHICLE + 0x33, 0x40 if sign > 0 else 0)
                    p.put(VEHICLE + 0x1A, speed, 2)
                    p.put(0x09CC, 8)  # Effect yes, command no.
                    p.run(0x02A339)
                    delta = sign * 0x80 if -0x600 <= speed < 0x600 else 0
                    self.assertEqual(p.word(VEHICLE + 0x1A), (speed + delta) & 65535)
                    self.assertEqual(p.byte(VEHICLE + 0x3D), 2)
                    self.assertEqual(p.word(SMALL[0] + 0x0A), 0x1F10)

    def slots(self, free):
        p = self.probe()
        p.put(RIDER + 5, 0x0123, 2)
        p.put(RIDER + 8, 0x4567, 2)
        p.put(RIDER + 0x11, 0xED)
        p.put(RIDER + 0x33, 0x40)
        for i, slot in enumerate(SMALL):
            # Only the high byte is set in occupied headers.
            p.put(slot, 0 if i < free else 0x0100, 2)
            p.put(slot + 4, 0x98)
            p.put(slot + 7, 0x76)
            p.put(slot + 0x0C, 0x3456, 2)
        return p

    def test_a6b2_two_batches_then_the_rider_suffix_under_slot_pressure(self):
        for free in (0, 1, 2, 3, 4, 18, 19, 20, 21, 22, 40):
            with self.subTest(free=free):
                p = self.slots(free)
                seed = 0xA527
                p.put(0x09D6, seed, 2)
                p.run(0x02A6B2, limit=10000)
                draws = min(16, max(0, free - 3))
                expected = [0xA4, 0xA3, 0xA2][:free]
                for _ in range(draws):
                    high = (3 * seed >> 8) & 255
                    seed = high << 8 | ((seed + high) & 255)
                    expected.append(0xA0 | (seed & 1))
                self.assertEqual(p.word(0x09D6), seed)
                self.assertEqual(p.trace.count(0x08CB42), draws)
                self.assertEqual(p.trace.count(0x00DA97), len(expected) + (free < 3) + (free < 19))
                self.assertEqual((p.m, p.ix, p.d, p.db), (8, 8, RIDER, 6))
                self.assertEqual(p.p & (Z | N), N if free >= 19 else 0)
                if free < 19:
                    self.assertEqual((p.a & 255, p.x), (1, 0x18))
                else:
                    self.assertEqual(p.y, 255)
                p.run(0x02AA73, limit=3000)
                expected += [0xF9, 0xF8, 0xF7][:max(0, free - 19)]
                self.assertEqual(p.word(0x09D6), seed)
                for i, slot in enumerate(SMALL):
                    if i >= len(expected):
                        self.assertEqual(p.word(slot), 0 if i < free else 0x0100)
                        continue
                    self.assertEqual(p.word(slot), 1)
                    self.assertEqual(p.word(slot + 0x0A), 0x2B | expected[i] << 8)
                    self.assertEqual(p.byte(slot + 0x11), 0x60 if i < 19 else 0xE0)
                    self.assertEqual(long_word(p, slot + 4), 0x012398)
                    self.assertEqual(long_word(p, slot + 7), 0x456776)
                    self.assertEqual(p.word(slot + 0x0C), 0x3456)

    def test_a82b_independent_requests_and_scratch_even_when_skipped(self):
        for count in (0, 7, 8, 0xF8, 0xFF):
            for free in range(3):
                with self.subTest(count=count, free=free):
                    p = self.slots(free)
                    p.put(0x09CC, count)
                    phase = count % 8 == 0
                    for i, (entry, subtype) in enumerate(((0x02A82B, 0x20), (0x02A832, 0x1F))):
                        p.run(entry)
                        self.assertEqual(p.byte(0), subtype)
                        self.assertEqual(p.trace.count(0x00DA97), int(phase))
                        self.assertEqual((p.m, p.ix, p.d, p.db), (8, 8, RIDER, 6))
                        slot = SMALL[i]
                        if not phase or free <= i:
                            self.assertEqual(p.word(slot), 0 if free > i else 0x0100)
                            continue
                        self.assertEqual(p.word(slot), 1)
                        self.assertEqual(p.byte(slot + 2), 0x14)
                        self.assertEqual(p.word(slot + 0x0A), subtype << 8 | 0x10)
                        self.assertEqual(p.word(slot + 0x0C), RIDER)
                        self.assertEqual(p.byte(slot + 0x11), 0x6D)
                        self.assertEqual(long_word(p, slot + 4), 0x012398)
                        self.assertEqual(long_word(p, slot + 7), 0x456776)

    def test_a82b_first_request_even_on_support_loss_and_child_delta(self):
        p = self.slots(2)
        p.put(RIDER + 0x19, 0)
        p.run(0x02A978)
        self.assertEqual(p.word(RIDER + 2), 4)
        self.assertEqual(p.word(SMALL[0] + 0x0A), 0x2010)
        self.assertEqual(p.word(SMALL[1]), 0)

        p.d = SMALL[0]
        p.put(RIDER + 0x22, 0x011E, 2)
        p.put(RIDER + 0x24, 0x456B, 2)
        p.put(p.d + 0x0F, 0x80)
        p.run(0x03EB03)
        self.assertEqual(long_word(p, p.d + 4), 0x012898)
        self.assertEqual(long_word(p, p.d + 7), 0x456376)
        self.assertEqual(p.word(p.d), 0)
        self.assertEqual(p.word(p.d + 0x0C), RIDER)


    def test_a3c4_word_walk_returns_unchanged_carry_without_marking_dma(self):
        p = self.probe(y=0x73, p=V | C | Z)
        p.put(0xA1, 0xC9FF, 2)
        for i in range(32):
            p.put(0x400 + i, i + 1)
        p.run(0x07A3C4)
        self.assertEqual(p.writes, [(0x0603A0 + i + high, i + high + 1)
                                    for i in range(30, -1, -2) for high in range(2)])
        self.assertEqual((p.a, p.x, p.y, p.d, p.db), (0x0201, 0xFE, 0x73, RIDER, 6))
        self.assertEqual((p.m, p.ix, p.p & (Z | N | V | C)), (8, 8, N | V | C))
        self.assertEqual(p.word(0xA1), 0xC9FF)

    def test_a3c4_base_reload_then_pulse_through_both_cf0_phases(self):
        p = self.probe()
        p.put(RIDER + 2, 6)
        p.put(RIDER + 0x33, 0x1414, 2)
        p.put(0x1F5A, 0x8B)
        p.put(0x1F1A, 5)  # Stage 0 from zeroed RAM.
        p.put(0xA1, 0xFF, 2)
        base = read(self.image, 0x05D3C0, 32)
        live = bytes(i ^ 0xFF for i in base)
        for i, value in enumerate(live):
            p.put(0x400 + i, value)
        commands = []
        pulses = []
        for visit in range(1, 290):
            p.put(0x09CC, visit)
            p.run(0x079927 if visit <= 229 else 0x079953,
                  hooks={0x00851E: lambda cpu: commands.append(cpu.a & 255)})
            self.assertEqual((p.m, p.ix, p.d, p.db), (8, 8, RIDER, 6))
            self.assertEqual(p.word(0xA1), 0xFF + visit)
            pulse = 0x07A3C4 in p.trace
            if pulse:
                pulses.append(visit)
            self.assertEqual(p.byte(0x1F5A), 0x8B if pulse else 0x0B)
            self.assertEqual(byte_run(p, 0x3A0, 32), live if pulse else base)
            self.assertEqual(byte_run(p, 0x400, 32), live)
            if visit == 229:
                self.assertEqual((p.byte(RIDER + 2), p.word(RIDER + 0x33)), (0x10, 60))
        self.assertEqual(p.byte(RIDER + 2), 8)
        self.assertEqual(pulses, [20 + sum(range(21 - i, 21)) for i in range(20)]
                         + list(range(231, 290, 2)))
        self.assertEqual(commands, [0x75] * 50 + [0x29])

    def test_c615_packed_y_preserves_status_across_both_sign_paths(self):
        for y in (0, 0x120000, 0x12FEFF, 0xFFFFFF):
            for speed in (-32768, -376, -1, 0, 1, 376, 32767):
                with self.subTest(y=y, speed=speed):
                    p = self.probe(PLAYER, p=(N | V | Z | C) if speed & 1 else 0, x=42, y=63)
                    before = p.p
                    p.put(PLAYER + 7, y, 3)
                    p.put(PLAYER + 0x1C, speed, 2)
                    p.run(0x08C615)
                    result = (y - speed) & 0xFFFFFF
                    self.assertEqual(long_word(p, PLAYER + 7), result)
                    self.assertEqual(p.a, (result & 0xFF00) | (result >> 16))
                    self.assertEqual((p.p, p.d, p.db, p.x, p.y), (before, PLAYER, 6, 42, 63))
                    self.assertEqual(0x00DA1C in p.trace, speed < 0)

    def test_c615_four_top_steps_then_a_stationary_visit_and_timer_expiry(self):
        p = self.probe(PLAYER)
        p.put(PLAYER + 7, 0x013FAB, 3)
        for step in range(1, 6):
            p.run(0x08B282)
            self.assertEqual(long_word(p, PLAYER + 7), 0x0129AB - min(step, 4) * 0x200)
            self.assertEqual(p.byte(PLAYER + 0x4E), max(0, 4 - step))
            self.assertEqual(p.byte(PLAYER + 0x50), 0 if step <= 4 else 0xFF)
            self.assertEqual(0x08C615 in p.trace, step <= 4)
            self.assertEqual(0x08B957 in p.trace, step == 5)

        for timer, speed, moves, service in [
                (0, 0, False, True), (1, 0x178, False, True), (127, -0x178, False, True),
                (128, 0, False, False), (255, 0xFF, False, False), (255, -1, True, True),
                (255, 0x178, True, True), (128, -0x178, True, True)]:
            with self.subTest(timer=timer, speed=speed):
                p = self.probe(PLAYER)
                p.put(PLAYER + 0x50, timer)
                p.put(PLAYER + 0x1C, speed, 2)
                p.put(PLAYER + 0x13, 4)
                p.run(0x08B393)
                self.assertEqual(0x08B957 in p.trace, service)
                self.assertEqual(0x08C615 in p.trace, moves)
                self.assertEqual(0x08C690 in p.trace, timer == 0)
                self.assertEqual(p.byte(PLAYER + 0x50), (timer - (timer < 128)) & 255)
                self.assertEqual(long_word(p, PLAYER + 7), (-speed if moves else 0) & 0xFFFFFF)

    def test_c615_actor_41_request_to_player_exit_via_the_real_sheet_zero(self):
        # Keep the 03/4 coordinates fixed until the movement routine under test.
        p = self.probe(SMALL[0])
        p.put(p.d + 2, 2)
        p.put(0x1F3F, 0x80)
        p.put(PLAYER + 0xA5, 0xF9)
        p.run(0x2AF1E7, stop={0x2AF1EC})
        self.assertEqual((p.byte(p.d + 2), p.byte(PLAYER + 0xA3)), (2, 0))
        p.put(0x1F3F, 0x7F)
        p.run(0x2AF1E7, stop={0x2AF1EC})
        self.assertEqual((p.byte(p.d + 2), p.byte(PLAYER + 0xA3), p.byte(PLAYER + 0xA5)),
                         (6, 0xB4, 0x79))

        p.d = PLAYER
        p.put(PLAYER + 5, 1344, 2)
        p.put(PLAYER + 8, 288, 2)
        p.put(0x1E5D, 1280, 2)
        p.put(0x1E60, 288, 2)
        for rejected in (0x0C, 0x58):
            p.put(PLAYER + 2, rejected)
            p.run(0x089611, stop={0x08962F})
            self.assertEqual((p.byte(PLAYER + 2), p.byte(PLAYER + 0xA3)), (rejected, 0xB4))
        p.put(PLAYER + 2, 0)
        commands = []
        for visit in range(1, 17):
            p.run(0x089611, hooks={0x008549: lambda cpu: commands.append((visit, cpu.a & 255))})
            self.assertEqual(p.byte(PLAYER + 0xA3), 0)
            self.assertEqual(p.word(PLAYER + 2), 0x0234 if visit < 9 else 0x0434 if visit < 16 else 0x18)
            self.assertEqual(long_word(p, PLAYER + 7), 288 * 256 - 0x0AA6 * max(0, visit - 9))
            self.assertEqual(0x08B601 in p.trace, visit >= 10)
            self.assertEqual(p.byte(0x1F36), 0xFF if visit == 16 else 0)
            if visit in (1, 8, 9):
                self.assertEqual(p.word(PLAYER + 0x14), {1: 0xA4BA, 8: 0xA4CC, 9: 0xA49E}[visit])
            if visit >= 9:
                self.assertEqual(p.byte(PLAYER + 0x13), 0xFE)
                self.assertEqual([p.word(a) for a in (0x1E6E, 0x1E70, 0x1E78, 0x1E7E)],
                                 [1280, 1280, 288, 288])
        self.assertEqual(commands, [(9, 0x11)])
        p.d = 0
        p.run(0x009BC8, stop={0x009BCD, 0x009C0A})
        self.assertEqual(p.pc, 0x009BCD)

    def test_c615_exit_margin_samples_after_the_step(self):
        for x, y in [(-65, 0), (-64, -64), (319, 287), (320, 0), (0, 288), (0, -65)]:
            with self.subTest(x=x, y=y):
                p = self.probe(PLAYER)
                p.put(PLAYER + 2, 0x0434, 2)
                p.put(PLAYER + 5, x, 2)
                p.put(PLAYER + 8, y + 1, 2)
                p.put(PLAYER + 0x1C, 0x100, 2)
                p.run(0x08B601)
                inside = -64 <= x < 320 and -64 <= y < 288
                self.assertEqual(p.word(PLAYER + 8), y & 65535)
                self.assertEqual(p.word(PLAYER + 2), 0x0434 if inside else 0x18)
                self.assertEqual(p.byte(0x1F36), 0 if inside else 0xFF)

    def test_cb8e_pair_is_fixed_in_wram_but_count_adds_modulo_256(self):
        for pending, flags in ((0, 0), (0x70, V | N), (0xF0, C | Z), (0xFF, C)):
            with self.subTest(pending=pending):
                p = self.probe(x=0x35, y=0x13, a=0xD000, p=C | V | Z)
                for i, offset in enumerate((0x34, 0x36, 0x38, 0x3A, 0x3B)):
                    p.put(RIDER + offset, i + 1)
                p.put(0x1F69, pending)
                p.put(0x1E38, 0xD3)
                p.run(0x04CB8E)
                expected = (pending + 16) & 255
                self.assertEqual((p.a, p.x, p.y, p.d, p.db, p.m, p.ix),
                                 (0xD000 | expected, 0x35, 0x13, RIDER, 6, 8, 8))
                self.assertEqual(p.p & (N | Z | C | V), flags)
                self.assertEqual(p.byte(0x1F69), expected)
                self.assertEqual(p.word(0x1F73), 0x1000)
                self.assertEqual(byte_run(p, 0x1E28, 17), bytes([
                    16, 1, 2, 3, 4, 5, 16, 0x0D, 12, 1, 2, 3, 4, 5, 16, 0xCC, 0xD3]))
                if expected == 0:
                    p.run(0x08E48E)
                    self.assertEqual((p.pc, p.writes), (0x08E48D, []))

    def test_cb8e_row_ports_cross_the_record_boundary_then_enable_one_dma(self):
        for request in (0, 5, 0xFF):
            with self.subTest(request=request):
                p = self.probe()
                p.put(RIDER + 0x34, 0x39)
                p.put(RIDER + 0x36, 0x8A)
                p.put(RIDER + 0x38, 0xA5)
                p.put(RIDER + 0x3A, 0x2345, 2)
                p.put(0x1E38, 0xDB)
                p.put(0x1F67, request)
                p.run(0x04CB8E)
                p.d = 0
                commands = []

                def command(cpu):
                    commands.append((cpu.a & 255, cpu.x, cpu.y, cpu.m, cpu.ix))

                p.run(0x08E48E, hooks={0x7E2680: command, 0x7E2686: command})
                self.assertEqual(commands, [(8, 1, 1, 8, 8), (8, 1, 0, 8, 8), (2, 0, 16, 8, 8)])
                ports = [(a & 65535, v) for a, v in p.writes if 0x066000 <= a < 0x068000]
                expected = [(0x7F4C, 0)]
                for source, tail in ((0xEECA, 0x0C0D), (0xE7DA, 0xDBCC)):
                    expected.extend([(0x7F80, source & 255), (0x7F81, source >> 8),
                                     (0x7F82, 0x28), (0x7F83, 0),
                                     (0x6295, tail & 255), (0x6296, tail >> 8),
                                     (0x7F86, 0x39), (0x7F87, 0x8A), (0x7F88, 0xA5),
                                     (0x7F8F, 0), (0x7F90, 0x45), (0x7F91, 0x23),
                                     (0x7FA4, 0), (0x7FA5, 0x10), (0x7FA6, 0)])
                self.assertEqual(ports, expected + [(0x7F4C, 1)])
                self.assertEqual((p.byte(0x1F69), p.byte(0x1F67)), (0, (request + 1) & 255))

                # ROM source of $7E:2388. No calls or absolute code references.
                p.run(0x088388)
                expected = [(0x2115, 0x80), (0x2116, 0), (0x2117, 0x10), (0x4300, 1),
                            (0x4301, 0x18), (0x4302, 0), (0x4303, 0x63), (0x4304, 0),
                            (0x4305, 0), (0x4306, 9), (0x420B, 1)]
                self.assertEqual([(a & 65535, v) for a, v in p.writes if (a & 65535) >= 0x2000],
                                 expected if request != 255 else [])
                self.assertEqual((p.byte(0x1F67), p.ix), (0, 8))
                p.run(0x088388)
                self.assertEqual(p.writes, [])

    def test_cb8e_actor_6d_exposes_the_reset_and_all_three_holds(self):
        p = self.probe()
        p.put(RIDER + 5, 256, 2)
        p.run(0x02D526)
        self.assertEqual((p.word(RIDER + 1), p.byte(0x1F69)), (2, 16))
        requests = []
        for action, duration in ((0, 1), (2, 128), (4, 48), (6, 64), (8, 48),
                                 (10, 64), (12, 48), (14, 1), (16, 31)):
            for index in range(1, duration + 1):
                p.put(0x1F69, 0)  # Assume a drain between successive publications.
                self.assertEqual(p.byte(RIDER + 2), action)
                p.run(0x02D4B4, hooks={0x00EA07: lambda cpu: requests.append(cpu.a & 255)})
                self.assertEqual(p.byte(0x1F69), 16)
                self.assertEqual(p.byte(0x1E2A), (index * 2) % 128 if action == 6 else 0)
                self.assertEqual(p.byte(0x1E29), (index * 2) % 128 if action == 10 else 0)
                if action == 2:
                    self.assertEqual(p.byte(0x1E2C), min(0x7A, index))
        self.assertEqual(requests, [0x95])
        self.assertEqual(p.byte(RIDER + 1), 4)
        self.assertEqual((p.word(RIDER + 5), p.word(RIDER + 8)), (128, 96))
        self.assertEqual((p.word(0x992), p.word(0x994)), (0xFFB0, 0xFFD0))

    def test_cb8e_offset_rejection_does_not_cancel_the_rows(self):
        for x, y in [(-96, 0), (-95, 352), (352, -95), (353, 0), (0, -96), (0, 353)]:
            with self.subTest(x=x, y=y):
                p = self.probe()
                p.put(RIDER + 5, x, 2)
                p.put(RIDER + 8, y, 2)
                p.put(0x992, 1234, 2)
                p.put(0x994, 2345, 2)
                p.run(0x02D536)
                inside = -95 <= x <= 352 and -95 <= y <= 352
                self.assertEqual((p.word(0x992), p.word(0x994)),
                                 ((48 - x) & 65535, (48 - y) & 65535) if inside else (1234, 2345))
                self.assertEqual(p.byte(0x1F69), 16)

    @staticmethod
    def upload_writes(source, size, target):
        return [(0x057F42, source >> 16), (0x057F43, size & 255), (0x057F44, size >> 8),
                (0x057F40, source & 255), (0x057F41, (source >> 8) & 255),
                (0x057F45, target & 255), (0x057F46, target >> 8)]

    def test_ca5c_seven_directories_restore_bank_six_and_upload_repeated_poses(self):
        # Only the source addresses are inspected. No transfer reads their payloads.
        directories = (
            (0xA4B1, 0x460, [0x28CC80, 0x28D0E0]),
            (0xA4C1, 0x200, [0x2AA580]),
            (0xA4C9, 0x480, [0x2B9B00]),
            (0xA4D1, 0x480, [0x2BF700]),
            (0xA4D9, 0x480, [0x28DB40, 0x2BFB80, 0x2A8600, 0x2A8A80, 0x2A8F00,
                            0x2A9380, 0x2A9800, 0x2A9C80, 0x2A9800, 0x2AA100]),
            (0xA548, 0x5A0, [0x28B600, 0x28BBA0, 0x28C140, 0x28C6E0]),
            (0xA6D9, 0x600, [0x0CE800, 0x0CEE00, 0x0CF400, 0x0CFA00,
                            0x2A8000, 0x28D540, 0x2F9940, 0x2B9500]),
        )
        for table, amount, sources in directories:
            for pose, source in enumerate(sources):
                with self.subTest(table=hex(table), pose=pose):
                    p = Probe(self.image, db=0, d=RIDER, p=N | V | Z | C)
                    status = p.p
                    p.put(RIDER + 0x31, table, 2)
                    p.put(RIDER + 0x17, 0xA780 | pose, 2)
                    for _ in range(2):
                        commands = []

                        def command(cpu):
                            commands.append((cpu.a & 255, cpu.m, cpu.ix, cpu.db, cpu.y))

                        p.run(0x08CA5C, hooks={0x7E2689: command})
                        self.assertEqual(commands, [(0, 8, 8, 5, pose * 2)])
                        self.assertEqual((p.p, p.d, p.db, p.s), (status, RIDER, 6, 0x1FF))
                        self.assertEqual(p.word(RIDER + 0x17), 0xA700 | pose)
                        self.assertEqual([row for row in p.writes if 0x057F40 <= row[0] <= 0x057F46],
                                         self.upload_writes(source, amount, 0x6600))

    def test_ca5c_empty_head_and_zero_length_later_in_a_synthetic_list(self):
        # Point the DB=$05 reader into mirrored low WRAM for this fixture.
        p = Probe(self.image, db=2, d=RIDER, m=16, ix=16, p=V | C)
        status = p.p
        p.put(RIDER + 0x17, 0xFF)
        p.put(RIDER + 0x31, 0x1000, 2)
        p.put(0x10FE, 0x100, 2)
        p.run(0x08CA5C)
        self.assertEqual((p.p, p.db, p.x, p.y, p.byte(RIDER + 0x17)), (status, 6, 0x1100, 254, 127))
        self.assertFalse(any(a >= 0x057F40 for a, _ in p.writes))
        p.put(0x1100, 0xFF)
        p.put(0x1101, 0x012345, 3)
        p.put(0x1104, 0x67FF, 2)
        p.put(0x1106, 0)
        p.put(0x1107, 0x023456, 3)
        p.put(0x110A, 0x8001, 2)
        commands = []

        def command(cpu):
            commands.append((cpu.a & 255, cpu.x, cpu.ix, cpu.m, cpu.db))

        p.run(0x08CA5C, hooks={0x7E2689: command})
        self.assertEqual(p.trace.count(0x08CA7A), 1)
        self.assertEqual(commands, [(0, 0x1100, 16, 8, 5), (0, 6, 8, 8, 5)])
        self.assertEqual((p.p, p.db, p.x, p.y, p.s), (status, 6, 6, 254, 0x1FF))
        self.assertEqual([row for row in p.writes if 0x057F40 <= row[0] <= 0x057F46],
                         self.upload_writes(0x012345, 0xFF0, 0x67FF)
                         + self.upload_writes(0x023456, 0, 1))

    def cocoon(self):
        p = self.probe()
        p.put(RIDER + 0x31, 0xA4D9, 2)
        p.put(RIDER + 0x17, 0x86)
        p.put(RIDER + 0x3E, 0x1000, 2)
        p.put(0x1F53, 0x8123, 2)
        p.put(0xA4, 0xF0)
        p.put(0x1F38, 0xF8)
        return p

    def rotate(self, p, strip, entry=0x03B364):
        commands = []

        def transform(cpu):
            commands.append((cpu.a & 255, cpu.x, cpu.y, cpu.db, cpu.m, cpu.ix))
            # A distinct byte per strip, without reading any game graphics.
            for index in range(0xC0):
                cpu.put(0x6000 + strip * 0xC0 + index, 0xA0 + strip)

        def link_vector(cpu):
            cpu.put(0x7F87, 0, 2)
            cpu.put(0x7F8A, 0, 2)

        p.run(entry, stop={0x00D859}, hooks={
            0x7E2689: lambda cpu: commands.append(("upload", cpu.a & 255, cpu.db)),
            0x7E2680: transform,
            0x7E2683: link_vector,
            0x08D752: lambda cpu: None,
        })
        self.assertEqual(commands, [("upload", 0, 5), (3, 1, 0, 6, 8, 8)])
        self.assertEqual(p.trace.count(0x08E3B0), 0xC0)
        self.assertEqual([a for a, _ in p.writes if a >> 16 == 0x7F],
                         list(range(0x7FC040 + strip * 0xC0, 0x7FC100 + strip * 0xC0)))
        self.assertEqual((p.m, p.ix, p.db, p.d, p.s), (8, 8, 6, RIDER, 0x1FF))

    def check_cocoon_queue(self, p):
        self.assertEqual((p.byte(0xA4), p.byte(0x1F38)), (0x20, 0x1C))
        for i in range(6):
            record = 0x500 + ((0xF0 + 8 * i) & 255)
            self.assertEqual((p.byte(record), p.word(record + 1), p.word(record + 3), long_word(p, record + 5)),
                             (0x80, 0x7000 + 0x100 * i, 0xC0, 0x7FC040 + 0xC0 * i))

    def test_b364_symbol_and_six_strips_latch_only_the_angle(self):
        root = Path(__file__).resolve().parents[2]
        metadata = json.loads((root / "MegaEDXCore/Research/mmx2-morph-moth.json").read_text(encoding="utf-8"))
        symbol, = [s for s in metadata["symbols"] if s["name"] == "MorphMoth.Rotate"]
        self.assertEqual((symbol["address"], symbol["bytes"]), ("03:B364", 0x9B))
        self.assertEqual(hashlib.sha256(read(self.image, 0x03B364, 0x9B)).hexdigest().upper(), symbol["sha256"])

        p = self.cocoon()
        for i in range(6):
            p.put(0x1F53, 0x8123 + i * 0x0100, 2)
            p.put(RIDER + 0x3E, 0x1000 + i, 2)
            self.rotate(p, i)
            self.assertEqual(p.word(RIDER + 0x3A), 0x8123)
            self.assertEqual(p.byte(RIDER + 0x37), (i + 1) % 6)
            self.assertEqual(p.byte(RIDER + 0x17), 6)
            registers = dict(p.writes)
            arguments = [sum(registers[a + b] << (8 * b) for b in range(3))
                         for a in range(0x067F80, 0x067F98, 3)]
            self.assertEqual(arguments, [0x1FF, 25, 24, 48, 48, 0x1000 + i, 0x1000 + i, 8 * i + 0x800])
            self.assertEqual(p.trace.count(0x08E303), int(i == 5))
            if i != 5:
                self.assertEqual((p.byte(0xA4), p.byte(0x1F38)), (0xF0, 0xF8))
                self.assertEqual(p.p & (N | Z | C), N)
            else:
                self.assertTrue(p.p & Z)
        self.check_cocoon_queue(p)
        for i in range(6):
            self.assertEqual(byte_run(p, 0x7FC040 + 0xC0 * i, 0xC0), bytes([0xA0 + i]) * 0xC0)

    def test_b364_override_enqueues_all_six_after_only_one_copy(self):
        p = self.cocoon()
        p.put(RIDER + 0x37, 2)
        p.put(RIDER + 0x0D, 1)
        p.put(RIDER + 0x3A, 0x7FFF, 2)
        self.rotate(p, 2)
        self.assertEqual((p.byte(RIDER + 0x37), p.byte(RIDER + 0x0D)), (0, 0))
        self.assertNotIn(0x03B3F0, p.trace)
        self.assertEqual([dict(p.writes)[a] for a in (0x067F80, 0x067F81)], [1, 0])
        self.assertEqual([p.byte(0x7FC040 + 0xC0 * i) for i in range(6)], [0, 0, 0xA2, 0, 0, 0])
        self.check_cocoon_queue(p)

    def test_b364_caller_script_cadence_and_independent_link_angle(self):
        for caller in (0x03AB75, 0x03ABAA, 0x03ABD8, 0x03B046):
            for strip in (1, 5):
                with self.subTest(caller=hex(caller), strip=strip):
                    p = self.cocoon()
                    p.put(RIDER + 0x37, strip)
                    p.put(RIDER + 0x3A, 0x8000, 2)
                    p.put(RIDER + 0x13, 3)
                    self.rotate(p, strip, caller)
                    self.assertEqual(p.pc, 0x00D859)
                    advances = caller == 0x03B046 or (caller == 0x03ABD8 and strip == 5)
                    self.assertEqual(p.byte(RIDER + 0x13), 3 - advances)
                    self.assertEqual([v for a, v in p.writes if a == 0x067F80],
                                     [0] if caller == 0x03B046 else [0, 0x81])


if __name__ == "__main__":
    unittest.main()
