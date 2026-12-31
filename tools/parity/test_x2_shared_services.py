"""Additional X2 USA services. CPU probes use private scratch and explicit hooks."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import C, N, V, Z, Probe


ACTOR = 0x0D18
SELECTOR = 0x1E58
PREVIEW = 0x0D98
SMALL = 0x1818
OWNER = 0x1878


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2SharedServices(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=ACTOR, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_d2da_neutral_triplet_and_both_live_palette_programs(self):
        neutral = read(self.image, 0x05D01A, 6)
        self.assertTrue(neutral == read(self.image, 0x05E9F4, 6))
        for selector, header in ((0x1C, 0x80EE), (0x1D, 0x80FF)):
            with self.subTest(selector=selector):
                p = self.probe(SMALL, a=selector)
                p.run(0x08C956)
                self.assertEqual((p.word(SMALL + 0x14), p.byte(SMALL + 0x0F), p.byte(SMALL + 0x18)),
                                 (header + 2, 0xBA, 3))
                self.assertTrue(span(p, 0x3BA, 6) == neutral)
                for duration, next_offset in ((9, 5), (9, 8), (9, 11), (13, 2)):
                    self.assertEqual(p.byte(SMALL + 0x13), duration)
                    for _ in range(duration):
                        p.run(0x08C92B)
                    self.assertEqual(p.word(SMALL + 0x14), header + next_offset)
                self.assertTrue(span(p, 0x3BA, 6) == neutral)
                self.assertEqual(p.byte(0xA1), 5)
        p = self.probe(OWNER, y=0x56, p=C | V | N)
        p.put(0xA1, 0x5AFF, 2)
        p.run(0x29D2DA)
        self.assertTrue(span(p, 0x3BA, 6) == neutral)
        self.assertEqual([a & 65535 for a, v in p.writes],
                         [0x3BE, 0x3BF, 0x3BC, 0x3BD, 0x3BA, 0x3BB, 0xA1])
        self.assertEqual((p.word(0xA1), p.x, p.y, p.d, p.db, p.m, p.ix),
                         (0x5A00, 0xFE, 0x56, OWNER, 6, 8, 8))
        self.assertEqual(p.p & (N | V | C | Z), V | C | Z)

    def test_d2f1_null_links_identity_changes_and_word_order(self):
        for short in (0, SMALL):
            for large in (0, ACTOR):
                with self.subTest(short=short, large=large):
                    p = self.probe(OWNER, a=0xABCD, x=13, y=45, p=C | V | N)
                    p.put(OWNER + 0x1C, short, 2)
                    p.put(OWNER + 0x14, large, 2)
                    for slot in (SMALL, ACTOR):
                        p.put(slot, 0x1122, 2)
                        p.put(slot + 2, 0x3344, 2)
                        p.put(slot + 4, 0x55)
                        p.put(slot + 0x0A, 0xC0DE, 2)
                        p.put(slot + 0x0E, 0x41, 2)
                    p.run(0x29D2F1)
                    expected = []
                    for slot, pointer, offset in ((SMALL, short, 0x1C), (ACTOR, large, 0x14)):
                        if pointer:
                            expected.extend(range(slot, slot + 4))
                            expected.extend((OWNER + offset, OWNER + offset + 1))
                        self.assertEqual(p.word(OWNER + offset), 0)
                        self.assertEqual(p.word(slot), 0 if pointer else 0x1122)
                        self.assertEqual(p.word(slot + 2), 0 if pointer else 0x3344)
                        self.assertEqual((p.byte(slot + 4), p.word(slot + 10), p.word(slot + 14)),
                                         (0x55, 0xC0DE, 0x41))
                    self.assertEqual([(a & 65535, v) for a, v in p.writes], [(a, 0) for a in expected])
                    self.assertEqual((p.a, p.x, p.y, p.m, p.ix), (0xABCD, large & 255, 45, 8, 8))
                    self.assertEqual(p.p & (N | V | C | Z), C | V | (0 if large else Z))

    def test_d2f1_transition_retains_selector_and_gravity_until_next_writer(self):
        for retirement in (False, True):
            with self.subTest(retirement=retirement):
                p = self.probe(OWNER)
                p.put(OWNER, 0x0201, 2)
                p.put(OWNER + 2, 0x0204, 2)
                p.put(OWNER + 0x0A, 0x031B, 2)
                p.put(OWNER + 0x0C, 0x3080, 2)
                p.put(OWNER + 0x1A, 1, 2)
                p.put(OWNER + 0x1C, SMALL, 2)
                p.put(OWNER + 0x14, ACTOR, 2)
                p.put(0x7E3080, 1)
                p.put(SMALL, 1)
                p.put(ACTOR, 1)
                p.put(0x1F53, 1)
                p.put(0x09F6, 32)
                p.put(0x09DD, 4256 if retirement else 3900, 2)
                p.put(0x09E0, 1888, 2)
                p.run(0x29D01B)
                self.assertLess(p.trace.index(0x29D2F1), p.trace.index(0x29D2DA))
                self.assertEqual((p.word(SMALL), p.word(ACTOR), p.byte(0xA1)), (0, 0, 1))
                self.assertEqual(p.byte(0x09F6), 32)
                self.assertEqual((p.byte(0x7E3080), p.byte(0x1F53)), (0, 0) if retirement else (1, 1))
                if not retirement:
                    self.assertEqual((p.byte(OWNER + 3), p.word(OWNER + 0x1A)), (4, 600))
                    p.run(0x29D01B)
                    self.assertEqual((p.byte(0x1F53), p.byte(0x09F6), p.word(OWNER + 0x1A)), (0, 64, 599))

    def test_d2f1_allocator_exhaustion_exposes_the_owner_fraction_to_ldx(self):
        for phase, selector, duration in ((2, 0x1C, 176), (6, 0x1D, 224)):
            for fraction in (0, 1, 6):
                for failed in ("short", "large", None):
                    with self.subTest(phase=phase, fraction=fraction, exhausted=failed):
                        p = self.probe(OWNER)
                        p.put(OWNER, 0x0201, 2)
                        p.put(OWNER + 3, phase - 2)
                        p.put(OWNER + 4, fraction)
                        p.put(OWNER + 0x1A, 1, 2)
                        if failed == "short":
                            for slot in range(SMALL, 0x1D18, 0x20):
                                p.put(slot, 1)
                        elif failed == "large":
                            for slot in range(ACTOR, 0x10D8, 0x40):
                                p.put(slot, 1)
                        p.run(0x29D060)
                        timer = {0: 300, 1: duration, 6: 0}[fraction] if failed else 300
                        self.assertEqual((p.ix, p.x, p.word(OWNER + 0x1A)),
                                         (16 if failed else 8, phase + (fraction << 8 if failed else 0), timer))
                        self.assertEqual(p.word(OWNER + 0x1C), 0 if failed == "short" else SMALL)
                        self.assertEqual(p.word(OWNER + 0x14), 0 if failed else ACTOR)
                        if failed != "short":
                            self.assertEqual(p.word(SMALL + 0x0A), selector << 8 | 0x33)
                        if not failed:
                            self.assertEqual(p.word(ACTOR + 0x0A), 0x0702)
                        p.run(0x29D060, stop={0x29D06A})
                        self.assertEqual((p.ix, p.word(OWNER + 0x1A)), (8, (timer - 1) & 0xFFFF))

    def test_b650_all_selector_signs_and_callers_with_wide_indices(self):
        for ix in (8, 16):
            for timer in (0, 1, 60, 127, 128, 255):
                for script, cursor in ((0, 0xF0D7), (3, 0xF131), (6, 0xF14C)):
                    with self.subTest(ix=ix, timer=timer, script=script):
                        p = self.probe(ix=ix, a=0xAC00 | script, x=15, y=9, p=C | V)
                        p.put(ACTOR + 0x14, 0x1234, 2)
                        p.put(ACTOR + 0x16, 0x4E)
                        p.put(ACTOR + 0x35, timer)
                        p.put(ACTOR + 0x0C, 6)
                        p.run(0x03B650)
                        deferred = timer >= 128
                        self.assertEqual(p.byte(ACTOR + 0x3C), script)
                        self.assertEqual(p.word(ACTOR + 0x14), 0x1234 if deferred else cursor)
                        self.assertEqual((p.d, p.db, p.m, p.ix), (ACTOR, 6, 8, ix))
                        self.assertEqual((p.a & 255, p.x, p.y), (timer, 15, 9) if deferred else (128, 234, 2))
                        nz = N if deferred else (Z if script == 0 else 0)
                        self.assertEqual(p.p & (N | Z | V | C), nz | C | V)
        p = self.probe()
        p.put(ACTOR + 0x16, 0x4E)
        p.run(0x03AE29, stop={0x03AE31})
        self.assertEqual((p.ix, p.word(ACTOR + 0x14)), (16, 0xF0D7))

    def test_b650_positive_recovery_and_three_weakness_columns(self):
        for column in (0x0D, 0x0E, 0x17, 0x23, 0x24):
            with self.subTest(column=column):
                p = self.probe()
                p.put(ACTOR + 0x16, 0x4E)
                p.put(ACTOR + 0x3C, 3)
                p.put(0x1F2F, column)
                commands = []
                p.run(0x03B623, hooks={0x00851E: lambda cpu: commands.append(cpu.a & 255)})
                weak = column in (0x0E, 0x17, 0x23)
                self.assertEqual(p.byte(ACTOR + 0x35), 255 if weak else 60)
                self.assertEqual(p.byte(ACTOR + 0x3C), 3)
                self.assertEqual(commands, [] if weak else [0x21])
                self.assertEqual(p.word(ACTOR + 0x14), 0 if weak else 0xF144)
                p.a = 6
                p.run(0x03B650)
                self.assertEqual(p.byte(ACTOR + 0x3C), 6)
                self.assertEqual(p.word(ACTOR + 0x14), 0 if weak else 0xF14C)
                if not weak:
                    for i in range(60):
                        p.run(0x03B4F8)
                        self.assertEqual(0x08C690 in p.trace, i == 59)
                    self.assertEqual((p.byte(ACTOR + 0x28), p.word(ACTOR + 0x14)), (0x16, 0xF14C))

    def test_b650_recovery_can_select_twice_in_the_same_dispatch(self):
        p = self.probe()
        p.put(ACTOR + 0x16, 0x4E)
        p.put(ACTOR + 0x37, 4)
        p.put(ACTOR + 0x35, 255)
        p.put(0x09CC, 1)  # Skip the particle request on all visits.
        commands = []
        for visit in range(1, 127):
            if visit == 121:
                # A controlled coincidence of the real action and recovery selectors.
                p.put(ACTOR + 2, 6, 2)
            p.run(0x03ABC5 if visit == 121 else 0x03B4F8, stop={0x03ABCD},
                  hooks={0x00851E: lambda cpu: commands.append(cpu.a & 255)})
            phase = 2 if visit < 6 else 4 if visit <= 120 else 6 if visit < 126 else 0
            self.assertEqual(p.byte(ACTOR + 0x0C), phase)
            if visit == 121:
                self.assertEqual([v for a, v in p.writes if a == 0x06000E], [0, 6])
                self.assertEqual((p.byte(ACTOR + 0x35), p.word(ACTOR + 0x14)), (0, 0xF14C))
            # Isolate the clock, assuming the ordinary increment from the B364 probe.
            p.put(ACTOR + 0x37, (p.byte(ACTOR + 0x37) + 1) % 6)
            p.run(0x03ABE2, stop={0x00D859})
            if visit == 120:
                self.assertTrue(p.byte(ACTOR + 0x0F) & 128)
        self.assertEqual(commands, [0x5F, 0x70])

    def test_dd04_full_layer_masks_signed_window_and_stale_scroll(self):
        for gate in (0, 1, 0x80):
            for axis in (0, 1):
                for delta in (-32768, -96, -95, -1, 0, 1, 48, 49, 352, 353, 32767):
                    with self.subTest(gate=gate, axis=axis, delta=delta):
                        p = self.probe(x=0x5A, y=0xA5, p=C | N | V)
                        p.put(ACTOR + 0x3B, gate)
                        p.put(0xC1, 0xEF)
                        relative = (0, delta) if axis else (delta, 0)
                        for i, (camera, pos) in enumerate(((0x1E5D, 5), (0x1E60, 8))):
                            p.put(camera, 0xFFF0, 2)
                            p.put(ACTOR + pos, (0xFFF0 + relative[i]) & 0xFFFF, 2)
                            p.put(0xBD + 2*i, 0x9876, 2)
                        p.run(0x2ADD04)
                        visible = gate and -95 <= delta <= 352
                        tm = 0x17 if visible else 0x13
                        self.assertEqual((p.a & 255, p.byte(0xC1)), (tm, tm))
                        self.assertEqual((p.x, p.y, p.d, p.db, p.m, p.ix), (0x5A, 0xA5, ACTOR, 6, 8, 8))
                        self.assertEqual(0x2985ED in p.trace, bool(gate))
                        self.assertEqual(0x298605 in p.trace, bool(gate and (visible or axis)))
                        for i, value in enumerate(relative):
                            self.assertEqual(p.word(0xBD + 2*i), (48 - value) & 0xFFFF if visible else 0x9876)
                        if visible:
                            self.assertEqual(p.p & (N | V | Z | C), C if 1 <= relative[1] <= 48 else 0)
                        else:
                            self.assertEqual(p.p & (N | Z | C), C)
                            if not gate:
                                self.assertTrue(p.p & V)

    def test_d939_signed_triangle_reaches_both_records_with_carry_clear(self):
        for phase in range(64):
            index = phase >> 1
            bias = (8 - abs(8 - index % 16)) * (1 if index < 16 else -1)
            for channel in (0, 127, 128, 255):
                p = self.probe(p=C | N | V, y=0xBC)
                p.put(ACTOR + 0x3C, 0xA6)
                p.put(ACTOR + 0x3D, channel)
                p.put(ACTOR + 0x3E, 0x61)
                p.put(0x0880, 0x7F12, 2)
                p.put(0x0883, 0x56)
                p.put(0x0897, 0x78)
                p.put(0x1F73, 0xFFFF, 2)
                p.put(0x0898, 0xA0)
                p.put(0x089D, phase)
                p.put(0x1F69, 0xFA)
                seen = []
                data = p._data

                def watch(name, mode, arg, pc):
                    if pc not in (0x2AD94B, 0x2AD97E):
                        return data(name, mode, arg, pc)
                    self.assertEqual((name, p.x, p.a & 255, p.p & C), ("ADC", index, channel, 0))
                    seen.append((pc, p._effective(mode, arg), p.db, p.m, p.ix))
                    result = data(name, mode, arg, pc)
                    value = (channel + bias) & 255
                    signed = (channel if channel < 128 else channel - 256) + bias
                    flags = (value & N) | (0 if value else Z) | (V if not -128 <= signed <= 127 else 0)
                    flags |= C if channel + (bias & 255) > 255 else 0
                    self.assertEqual((p.a & 255, p.p & (N | Z | C | V)), (value, flags))
                    return result

                p._data = watch
                p.run(0x2AD939)
                with self.subTest(phase=phase, channel=channel):
                    self.assertEqual(seen, [(pc, 0x06DB27 + index, 6, 8, 8) for pc in (0x2AD94B, 0x2AD97E)])
                    biased = (channel + bias) & 255
                    self.assertEqual(span(p, 0x1E28, 8), bytes([4, 0xA6, biased, 0x61, 0x12, 0x7F, 16, 0x56]))
                    self.assertEqual(span(p, 0x1E30, 8), bytes([8, 0x46, biased, 0x61, 0x12, 0x7F, 16, 0x78]))
                    self.assertEqual(p.word(0x1F73), 0)
                    self.assertEqual(span(p, ACTOR + 0x3C, 3), bytes([0xA6, channel, 0x61]))
                    self.assertEqual((p.byte(0x089D), p.byte(0x1F69), p.a & 255), (phase, 10, 10))
                    self.assertEqual((p.x, p.y, p.d, p.db, p.m, p.ix, p.s), (index, 0xBC, ACTOR, 6, 8, 8, 0x1FF))
                    self.assertEqual(p.p & (N | Z | C | V), C)

    def test_db72_pause_and_wrap_before_publishing_the_same_phase_twice(self):
        for phase in range(64):
            for gate in (0, 1, 128):
                p = self.probe()
                p.put(0x089D, phase)
                p.put(0x089E, gate)
                p.run(0x2ADB72)
                after = (phase + bool(gate)) & 63
                self.assertEqual((p.byte(0x089D), p.byte(0x089E)), (after, gate))
                p.run(0x2AD939)
                self.assertEqual((p.x, p.byte(0x089D)), (after >> 1, after))
                self.assertEqual(p.byte(0x1E2A), p.byte(0x1E32))

    def test_dd04_phase_bias_order_and_terminal_bypass(self):
        for entry, stop, expected in ((0x2AD1CA, 0x2AD1D6, 0x20), (0x2AD67E, 0x2AD68F, 0x21)):
            with self.subTest(entry=entry):
                p = self.probe()
                p.put(ACTOR + 0x3D, 0x20)
                p.put(0x089D, 0x0101, 2)
                p.put(0x1F69, 0xFC)
                p.run(entry, stop={stop})
                self.assertLess(p.trace.index(0x2AD939), p.trace.index(0x2ADD04))
                self.assertEqual((p.byte(0x1E2A), p.byte(0x1E32)), (expected, expected))
                self.assertEqual((p.byte(0x089D), p.byte(0x1F69), p.byte(0xC1)), (2, 12, 0x13))

        p = self.probe()
        p.put(ACTOR + 2, 0x18)
        p.put(ACTOR + 5, 0x80, 2)
        p.put(ACTOR + 8, 0x80, 2)
        p.put(ACTOR + 0x3B, 1)
        p.put(0x0880, 2)
        p.put(0x1E5D, 0x80, 2)
        p.put(0x1E60, 0x80, 2)
        commands = []
        for visit in (1, 2):
            p.run(0x2AD679, stop={0x2AD68F}, hooks={0x00851E: lambda cpu: commands.append(cpu.a & 255)})
            self.assertEqual(0x2ADD04 in p.trace, visit == 1)
            self.assertEqual((p.byte(0x08A4), p.byte(0x1F69), p.byte(0xC1)),
                             (visit - 1, 16, 0x17 if visit == 1 else 0x13))
        self.assertEqual((p.byte(ACTOR + 2), p.byte(ACTOR + 0x39), commands), (0x1A, 240, [0x7C]))

    def test_dd04_hide_durations_and_low_byte_only_relocations(self):
        for first, step, timer in ((0x2AD31F, 6, 63), (0x2AD7AB, 2, 60)):
            for residual in (0, 1, step, step + 1):
                with self.subTest(first=first, residual=residual):
                    p = self.probe()
                    p.put(ACTOR + 2, 0x0206 if step == 6 else 8, 2)
                    p.put(ACTOR + 5, 0x0E80, 2)
                    p.put(ACTOR + 8, 0x0D80, 2)
                    p.put(ACTOR + 0x3B, 1)
                    p.put(0x0883, residual)
                    p.put(0x09DD, 0x90A1, 2)
                    p.put(0x09E0, 0x80A2, 2)
                    p.put(0x08A2, 0xC2C1, 2)
                    p.run(first)
                    if residual > step:
                        self.assertEqual((p.byte(ACTOR + 0x3B), p.byte(ACTOR + 0x39)), (1, 0))
                        p.run(first)
                    self.assertEqual((p.byte(0x0883), p.byte(ACTOR + 0x3B), p.byte(ACTOR + 0x39)), (1, 0, timer))
                    for i in range(timer):
                        p.run(0x2AD339 if step == 6 else 0x2AD7C5, stop={0x2AD365},
                              hooks={0x08CB42: lambda cpu: setattr(cpu, "a", 1)})
                        self.assertEqual(p.byte(ACTOR + 0x39), timer - i - 1)
                        self.assertEqual(p.byte(ACTOR + 0x3B), int(i + 1 == timer))
                    self.assertEqual((p.word(ACTOR + 5), p.word(ACTOR + 8)),
                                     (0x0EA1, 0x0DA2) if step == 6 else (0x0EC1, 0x0DC2))

    def test_e6ba_selector_is_an_unsigned_displacement_including_nonrows(self):
        for selector in range(256):
            p = self.probe(a=0xBE00 | selector, x=0xAC, y=0xCE, p=C | V | Z)
            p.run(0x2AE6BA)
            self.assertEqual((p.a, p.word(ACTOR + 0x20)), (0xDC2D + selector,) * 2)
            self.assertEqual((p.m, p.ix, p.x, p.y, p.d, p.db), (8, 8, 0xAC, 0xCE, ACTOR, 6))
            self.assertEqual(p.p & (N | Z | C | V), N)

    def test_e6ba_attack_corners_and_distinct_terrain_probes(self):
        # Signed center, unsigned half-size, minor fields checked separately.
        rows = [
            ((1, 6, 18, 26), (2, 5, 16, 27)),
            ((0, 8, 11, 22), (0, 8, 17, 22)),
            ((-26, 4, 24, 26), (0, 8, 16, 22)),
            ((-30, -1, 21, 33), (2, 5, 16, 27)),
            ((0, 0, 16, 54), (0, 0, 8, 31)),
        ]
        candidate = 0x10D8
        for row, (body, terrain) in enumerate(rows):
            for flip in (0, 0x40):
                with self.subTest(selector=row * 10, orientation=flip):
                    p = self.probe(a=row * 10, ix=16, x=candidate)
                    p.run(0x2AE6BA)
                    ptr = 0x060000 | p.word(ACTOR + 0x20)
                    self.assertEqual((p.byte(ptr + 4), p.byte(ptr + 9)), (0, 0))
                    p.put(ACTOR + 0x11, flip)
                    p.put(ACTOR + 5, 0xE80, 2)
                    p.put(ACTOR + 8, 0xD80, 2)
                    p.put(candidate + 0x20, 0x400, 2)  # Synthetic point at candidate center.
                    dx, dy, rx, ry = body
                    for direction in (-1, 1):
                        for extra_x, extra_y in ((0, 0), (1, 0), (0, 1)):
                            x = 0xE80 + (-dx if flip else dx) + direction * (rx + extra_x)
                            y = 0xD80 + dy + direction * (ry + extra_y)
                            p.put(candidate + 5, x, 2)
                            p.put(candidate + 8, y, 2)
                            p.run(0x08D865)
                            self.assertEqual(bool(p.p & C), not (extra_x or extra_y))
                    cx, cy, w, h = terrain
                    for step in (-1, 1):
                        q = self.probe(a=row * 10)
                        q.run(0x2AE6BA)
                        q.put(ACTOR + 0x11, flip)
                        q.put(ACTOR + 5, 64 + step, 2)
                        q.put(ACTOR + 0x22, 64, 2)
                        q.put(ACTOR + 8, 64 + step, 2)
                        q.put(ACTOR + 0x24, 64, 2)
                        side = []
                        def miss_side(cpu):
                            side.append((cpu.byte(ACTOR + 0x29), cpu.byte(ACTOR + 0x2A)))
                            cpu.p |= Z
                        q.run(0x08CD5E, stop={0x08CDAE, 0x08CE12}, hooks={0x08CEB5: miss_side})
                        tx = -cx if flip else cx
                        self.assertEqual(side, [((tx + step * w) & 255, sy & 255)
                                                for sy in (cy, cy - h, cy + h)])
                        self.assertEqual((q.byte(ACTOR + 0x29), q.byte(ACTOR + 0x2A)),
                                         (tx & 255, (cy + step * h) & 255))

    def test_e6ba_approach_followthrough_and_fan_dispatch(self):
        for action, base, shape, row in ((2, 0, 10, 27), (2, 255, 10, 27), (4, 1, 20, 0),
                                         (8, 0, 10, 27), (10, 0, 0, 27)):
            with self.subTest(action=action, previous_gate=base):
                p = self.probe()
                p.put(ACTOR + 0x16, 0x94)
                p.put(ACTOR + 0x28, 27)
                p.put(ACTOR + 0x36, base)
                p.put(ACTOR + 2, action)
                p.run(0x2AE1BF, stop={0x00D859}, hooks={0x00851E: lambda cpu: None})
                self.assertEqual((p.word(ACTOR + 0x20), p.byte(ACTOR + 3), p.byte(ACTOR + 0x28)),
                                 (0xDC2D + shape, 2, row))
                gate = (base + int(action == 2)) & 255
                self.assertEqual(p.byte(ACTOR + 0x36), gate)
                self.assertEqual(0x08D752 in p.trace, gate == 0)
                self.assertIn(0x08D79A, p.trace)
                self.assertLess(p.trace.index(0x2AE6BA), p.trace.index(0x08D79A))

    def test_e6ba_action_six_first_marker_changes_body_before_contact(self):
        p = self.probe()
        p.put(ACTOR + 0x16, 0x94)
        p.put(ACTOR + 2, 6)
        p.put(ACTOR + 0x37, 5)
        for visit in range(75):
            p.run(0x2AE1BF, stop={0x00D859})
            self.assertEqual(p.word(ACTOR + 0x20), 0xDC2D if visit < 74 else 0xDC4B)
            self.assertEqual(p.byte(ACTOR + 0x37), 0)
            self.assertEqual(p.byte(ACTOR + 0x28), 0 if visit < 47 else 27)
            self.assertEqual(0x2AE6BA in p.trace, visit in (0, 74))
            if 0x2AE6BA in p.trace:
                self.assertLess(p.trace.index(0x2AE6BA), p.trace.index(0x08D752))
        self.assertEqual((p.byte(ACTOR + 3), p.byte(ACTOR + 0x0F)), (8, 0))

    def test_e6ba_action_eight_relocation_and_landing_gate(self):
        for flags, correction in ((0, 0), (1, -16), (2, 16), (3, 16)):
            with self.subTest(side=flags):
                p = self.probe()
                p.put(ACTOR + 1, 2)
                p.put(ACTOR + 2, 0x0808, 2)
                p.put(ACTOR + 0x16, 0x94)
                p.put(ACTOR + 0x34, 1)
                p.put(0x09DD, 0x0E80, 2)
                seen = []
                def sides(cpu):
                    seen.append(cpu.word(ACTOR + 0x20))
                    cpu.put(ACTOR + 0x2B, flags)
                p.run(0x2AE1BF, stop={0x2AE47D}, hooks={0x08CD5E: sides})
                self.assertEqual((seen, p.word(ACTOR + 5)), ([0xDC55], 0x0E80 + correction))
                p.put(ACTOR + 3, 12)
                for floor in (False, True):
                    p.run(0x2AE1BF, stop={0x2AE644}, hooks={
                        0x00D919: lambda cpu: None,
                        0x08CD5E: lambda cpu: cpu.put(ACTOR + 0x2B, flags | (4 if floor else 0))})
                    self.assertEqual(p.word(ACTOR + 0x20), 0xDC2D if floor else 0xDC55)
                    self.assertEqual(p.byte(ACTOR + 3), 14 if floor else 12)
                    self.assertEqual(0x2AE6BA in p.trace, floor)

    def test_af38_activation_and_selector_gates(self):
        p = self.probe(SELECTOR)
        p.put(PREVIEW + 0x33, 9)
        calls = []
        hooks = {0x2AB170: lambda cpu: calls.append(cpu.d)}
        p.run(0x2AAF38, hooks=hooks)
        self.assertEqual((p.d, p.s, p.m, p.ix), (SELECTOR, 0x1FF, 8, 8))
        self.assertEqual((p.byte(PREVIEW + 1), p.byte(PREVIEW + 0x16), p.word(PREVIEW + 0x31),
                          p.byte(PREVIEW + 0x34), p.word(PREVIEW + 0x39), p.byte(PREVIEW + 0x3D)),
                         (2, 0x57, 0xA6D9, 9, 0x7FFF, 2))
        for i in range(14):
            p.run(0x2AAF38, hooks=hooks)
            self.assertEqual((p.byte(PREVIEW + 0x3D), p.byte(PREVIEW + 1)), (3 + i, 2))
        p.put(0x1E83, 0xFF)
        p.run(0x2AAF38, hooks=hooks)
        self.assertEqual(p.byte(PREVIEW + 0x3D), 16)
        self.assertEqual(calls, [PREVIEW] * 16)
        p.put(0x1E83, 0)
        p.run(0x2AAF38, stop={0x2AAF9D})
        self.assertEqual((p.pc, p.d), (0x2AAF9D, PREVIEW))

        for offset in (0x12, 0x3F):
            p = self.probe(SELECTOR)
            p.put(PREVIEW + 1, 2)
            p.put(PREVIEW + 0x33, offset)
            p.put(PREVIEW + 0x34, 9)
            p.put(PREVIEW + 0x3D, 13)
            p.run(0x2AAF38, hooks=hooks)
            self.assertIn(0x2AAFA8, p.trace)
            self.assertEqual((p.byte(PREVIEW + 1), p.byte(PREVIEW + 0x3D), p.byte(PREVIEW + 0x34)), (2, 0, 9))
        self.assertEqual(calls, [PREVIEW] * 18)

        p = self.probe(SELECTOR, m=16, ix=16, x=0xAB34, y=0xCD56, p=V | C | N | Z)
        p.put(PREVIEW + 1, 6)
        p.put(PREVIEW + 0x3E, 2)
        p.put(0x1EC1, 1)
        p.run(0x2AAF38)
        self.assertNotIn(0x2AB170, p.trace)
        self.assertEqual((p.byte(PREVIEW + 1), p.byte(PREVIEW + 0x3E)), (2, 2))
        self.assertEqual((p.d, p.m, p.ix, p.x, p.y, p.p & (N | V | C | Z)),
                         (SELECTOR, 8, 8, 0x34, 0x56, V | C))

    def test_af38_all_normal_rows_commands_scripts_and_arrival_times(self):
        # The returned Cx4 values are inputs. This fixture assumes components
        # of six times the signed displacement, with Y inverted by D9AF.
        rows = [(0x00, 0, 152, 112, 42), (0x09, 2, 176, 118, 42),
                (0x1B, 7, 198, 86, 43), (0x24, 6, 131, 96, 43),
                (0x2D, 3, 36, 100, 43), (0x36, 1, 224, 128, 42),
                (0x48, 5, 104, 128, 42), (0x51, 4, 72, 128, 42),
                (0x24, 6, 131, 96, 41)]
        for offset, pose, x, y, ticks in rows:
            with self.subTest(offset=offset, ticks=ticks):
                p = self.probe(SELECTOR)
                p.put(PREVIEW + 1, 2)
                p.put(PREVIEW + 0x16, 0x57)
                p.put(PREVIEW + 0x33, offset)
                p.put(PREVIEW + 0x34, 0xFF)
                p.put(PREVIEW + 7, 160 if ticks == 41 else 0)
                tx = 208 if x < 128 else 48
                dx, dy = tx - x, 112 - y
                commands, submits = [], []

                def vector(cpu):
                    args = dict(cpu.writes)
                    def value(base):
                        return sum(args[0x067F80 + base + i] << (i * 8) for i in range(3))
                    commands.append((cpu.a & 255, cpu.y, value(0), value(3)))
                    if cpu.y == 0x15:
                        cpu.put(0x7F80, 99, 2)
                    else:
                        # Arbitrary magnitude return above. Check its use independently of these components.
                        self.assertEqual(value(6), 594)
                        cpu.put(0x7F89, 6 * dx, 2)
                        cpu.put(0x7F8C, -6 * dy, 2)

                def next_strip(cpu):
                    cpu.put(PREVIEW + 0x3E, (cpu.byte(PREVIEW + 0x3E) + 1) % 3)

                hooks = {0x7E2683: vector, 0x2AB170: next_strip,
                         0x00D859: lambda cpu: submits.append(cpu.word(PREVIEW + 5))}
                p.run(0x2AAF38, hooks=hooks)
                self.assertEqual(commands, [(2, 0x15, dx & 65535, dy & 65535),
                                            (2, 0x0D, dx & 65535, -dy & 65535)])
                self.assertEqual((p.word(PREVIEW + 5), p.word(PREVIEW + 8),
                                  p.word(PREVIEW + 0x35), p.word(PREVIEW + 0x37)), (x, y, tx, 112))
                self.assertEqual((p.byte(PREVIEW + 0x17), p.word(PREVIEW + 0x14),
                                  p.byte(PREVIEW + 0x13)), (128 + pose, 0xD43B + 5 * pose, 16))
                self.assertTrue(span(p, 0x4A0, 32) == read(self.image, 0x05BE00 + 32 * pose, 32))
                self.assertEqual((p.byte(0xA1), p.word(PREVIEW + 0x39), p.word(PREVIEW + 0x3B)), (1, 0x7FFF, 0x740))
                for step in range(1, ticks + 7):
                    p.run(0x2AAF38, hooks=hooks)
                    final = step == ticks + 6
                    self.assertEqual(p.byte(PREVIEW + 1), 6 if final else 4)
                    self.assertEqual(len(submits), max(0, step - 6))
                    self.assertEqual(p.byte(PREVIEW + 0x13), 16 - step % 16)
                    expected = max(0x1002, 0x7FFF - (step // 3) * 0x740)
                    self.assertEqual(p.word(PREVIEW + 0x39), 0x1002 if final else expected)
                self.assertEqual((p.word(PREVIEW + 5), p.word(PREVIEW + 8), p.byte(PREVIEW + 0x3D)), (tx, 112, 6))
                self.assertEqual(submits[-1], x + ((ticks * 6 * dx) >> 8))
                self.assertEqual(p.byte(PREVIEW + 7), (6 * dy * ticks + (160 if ticks == 41 else 0)) & 255)

    def test_af38_strict_arrival_and_changed_cursor_order(self):
        for dx in range(-4, 5):
            for dy in range(-1, 2):
                p = self.probe(PREVIEW)
                p.put(PREVIEW + 0x27, 4, 2)
                p.put(PREVIEW + 0x29, 1, 2)
                p.put(PREVIEW + 5, dx, 2)
                p.put(PREVIEW + 8, dy, 2)
                p.run(0x2AB11B)
                self.assertEqual(bool(p.p & Z), abs(dx) < 4 and dy == 0)
                self.assertEqual(p.m, 8)

        for state, wait, new, expected_calls in ((4, 0, 9, [0x400]), (4, 1, 9, []),
                                                  (6, 6, 9, [0x3FE]), (6, 2, 0xFF, [])):
            p = self.probe(SELECTOR)
            p.put(PREVIEW + 1, state)
            p.put(PREVIEW + 5, 0x3FE, 2)
            p.put(PREVIEW + 0x1A, 512, 2)
            p.put(PREVIEW + 0x33, new)
            p.put(PREVIEW + 0x39, 0x6000, 2)
            p.put(PREVIEW + 0x3D, wait)
            p.put(PREVIEW + 0x3E, 2)
            calls, strips = [], []
            p.run(0x2AAF38, hooks={
                0x00D859: lambda cpu: calls.append(cpu.word(PREVIEW + 5)),
                0x2AB170: lambda cpu: strips.append((cpu.byte(PREVIEW + 0x3E), cpu.word(PREVIEW + 0x39)))})
            self.assertEqual(calls, expected_calls)
            self.assertEqual(strips, [(2, 0x6000)] if new == 255 else [(0, 0x1002)])
            self.assertEqual(p.byte(PREVIEW + 1), 6 if new == 255 else 2)

    def test_af38_three_slices_six_queue_records_and_map_pause(self):
        p = self.probe(SELECTOR)
        p.put(0xA4, 0xF0)
        p.put(0x1F38, 0xFC)
        p.put(0x1E83, 0xFF)  # Blocks new selection, permits projection.
        for strip in range(3):
            if strip == 1:
                p.put(0x1EC1, 1)
                p.run(0x2AAF38)
                self.assertEqual(p.byte(PREVIEW + 0x3E), 1)
                p.put(0x1EC1, 0)
            requests = []

            def transform(cpu):
                requests.append((cpu.a & 255, cpu.x, cpu.y))
                regs = dict(cpu.writes)
                words = [sum(regs[a + i] << (8 * i) for i in range(3))
                         for a in range(0x067F80, 0x067F98, 3)]
                self.assertEqual(words, [0, 32, 24, 64, 48, 0x7FFF, 0x7FFF, 0x1000 + strip * 16])
                for i in range(512):
                    cpu.put(0x6000 + strip * 512 + i, 0xA0 + strip)

            p.run(0x2AAF38, hooks={0x7E2689: lambda cpu: requests.append("upload"),
                                  0x7E2680: transform}, limit=2000)
            self.assertEqual(requests, ["upload", (3, 1, 0)])
            self.assertEqual(p.trace.count(0x08E3B0), 512)
            self.assertEqual((p.d, p.db, p.s, p.m, p.ix), (SELECTOR, 6, 0x1FF, 8, 8))
            self.assertEqual(p.byte(PREVIEW + 0x3E), (strip + 1) % 3)
            self.assertEqual(span(p, 0x7FC040 + 512 * strip, 512), bytes([0xA0 + strip]) * 512)
            self.assertEqual((p.byte(0xA4), p.byte(0x1F38)), (0x20, 0x2C) if strip == 2 else (0xF0, 0xFC))
        for i in range(6):
            addr = 0x500 + ((0xF0 + i * 8) & 255)
            self.assertEqual((p.byte(addr), p.word(addr + 1), p.word(addr + 3), p.word(addr + 5), p.byte(addr + 7)),
                             (0x80, 0x7000 + i * 256, 256, 0xC040 + i * 256, 0x7F))

    def test_af38_relocated_bridges_in_launch_order(self):
        p = self.probe(SELECTOR)
        p.run(0x00CE41, limit=1400)
        p.put(0x7F5E, 0)  # Ready on every poll.
        p.put(0xC3, 0xB1)
        p.put(PREVIEW + 1, 2)
        p.put(PREVIEW + 0x16, 0x57)
        p.put(PREVIEW + 0x31, 0xA6D9, 2)
        p.put(PREVIEW + 0x33, 9)
        p.put(0x7F80, 100, 2)
        p.put(0x7F89, -768, 2)
        p.put(0x7F8C, 36, 2)
        for i in range(512):
            p.put(0x6000 + i, 0xB0)
        p.run(0x2AAF38, limit=2000)
        self.assertEqual([pc for pc in p.trace if 0x7E2680 <= pc <= 0x7E2692],
                         [0x7E2683, 0x7E2683, 0x7E2689, 0x7E2680])
        self.assertEqual([value for addr, value in p.writes if addr & 65535 == 0x4200], [1, 0xB1] * 4)
        self.assertEqual([(a & 65535, v) for a, v in p.writes if 0x7F47 <= (a & 65535) <= 0x7F4F],
                         [(0x7F4D, 2), (0x7F4E, 0), (0x7F4F, 0x15),
                          (0x7F4D, 2), (0x7F4E, 0), (0x7F4F, 0x0D), (0x7F47, 0),
                          (0x7F4D, 3), (0x7F4E, 0), (0x7F48, 1), (0x7F4F, 0)])
        self.assertEqual((p.d, p.db, p.s, p.m, p.ix), (SELECTOR, 6, 0x1FF, 8, 8))
        self.assertEqual((p.word(PREVIEW + 0x1A), p.word(PREVIEW + 0x1C)), (0xFD00, 36))
        self.assertEqual(span(p, 0x7FC040, 512), bytes([0xB0]) * 512)

    def zero_actor(self, mode, action, step=0):
        p = self.probe()
        p.put(ACTOR, 1)
        p.put(ACTOR + 1, mode)
        p.put(ACTOR + 2, action)
        p.put(ACTOR + 3, step)
        p.put(ACTOR + 0x0A, 0x68)
        p.put(ACTOR + 0x16, 0x3A)
        p.put(ACTOR + 5, 0x0E80, 2)
        p.put(ACTOR + 8, 0x0180, 2)
        return p

    def test_c7a7_only_thirty_near_calls_in_bank_and_wrapper_contract(self):
        sites = [
            0xBBFB, 0xBC1A, 0xBC55, 0xBC78,
            0xBE24, 0xBE6D, 0xBE79, 0xBEAD, 0xBEBC, 0xBECB, 0xBED7, 0xBF35, 0xBFA4,
            0xBFE8, 0xC034, 0xC091, 0xC09D, 0xC0CA, 0xC147, 0xC276, 0xC285, 0xC29E,
            0xC2BC, 0xC354, 0xC3A0, 0xC48A, 0xC52B, 0xC542, 0xC6FD, 0xC732,
        ]
        bank = read(self.image, 0x298000, 0x8000)
        self.assertEqual([0x8000 + i for i in range(len(bank)) if bank.startswith(b"\x20\xa7\xc7", i)], sites)
        for site in sites:
            p = self.probe(a=0x1789, p=V | C | Z, x=55, y=77)
            p.put(ACTOR + 0x13, 2)
            p.put(ACTOR + 0x14, 0xE4CD, 2)
            p.run(0x290000 + site, stop={0x290003 + site})
            self.assertEqual(p.trace[1:3], [0x29C7A7, 0x08C673])
            self.assertEqual((p.byte(ACTOR + 0x13), p.word(ACTOR + 0x14)), (1, 0xE4CD))
            self.assertEqual((p.a, p.x, p.y, p.db, p.d, p.p & (C | Z | V | N)), (0x1789, 55, 77, 6, ACTOR, V | C | Z))

        for remaining in (0, 1):
            p = self.probe(a=0xBE01, p=C | Z | V, y=19, x=17)
            p.put(ACTOR + 0x13, remaining)
            p.put(ACTOR + 0x14, 0xE4CD, 2)
            p.run(0x29C7A7)
            self.assertEqual((p.a, p.y, p.byte(ACTOR + 0x13), p.word(ACTOR + 0x14)),
                             (0xE480, 2, 1, 0xE4D0) if remaining else (0xBE01, 19, 255, 0xE4CD))
            self.assertEqual((p.p & (N | V | Z | C), p.m, p.ix, p.db, p.d, p.x), (C | Z | V, 8, 8, 6, ACTOR, 17))

    def test_c7a7_actor_68_two_independent_part_checks_and_eight_floor_visits(self):
        for mask in range(8):
            for final_mask in (mask, mask ^ 7):
                with self.subTest(mask=mask, final_mask=final_mask):
                    p = self.zero_actor(0, 8, 2)
                    p.put(ACTOR + 0x33, 1)
                    p.put(ACTOR + 0x13, 144)
                    p.put(ACTOR + 0x14, 0xE4BD, 2)
                    for i in range(3):
                        p.put(0x1FD6 + i, (128 if mask >> i & 1 else 0) | (i + 1))
                    p.run(0x29BBA4)
                    self.assertEqual((p.byte(0x1F57), p.byte(ACTOR + 0x11)),
                                     (1, 2) if mask == 7 else (0, 0))
                    for bounce in range(8):
                        p.put(ACTOR + 0x2B, 4)  # Start after a synthetic qualifying floor probe.
                        p.run(0x29BBE4)
                        self.assertEqual(0x29C7A7 in p.trace, bounce < 7)
                        if bounce < 7:
                            self.assertEqual((p.byte(ACTOR + 3), p.byte(ACTOR + 0x3C)), (6, 20))
                            p.run(0x29BBFF)
                            self.assertEqual((p.byte(ACTOR + 3), p.byte(ACTOR + 0x3C)), (4, 19))
                            self.assertIn(0x29C7A7, p.trace)
                    self.assertEqual((p.byte(ACTOR + 3), p.byte(ACTOR + 0x13)), (8, 130))
                    for i in range(3):
                        p.put(0x1FD6 + i, (128 if final_mask >> i & 1 else 0) | (i + 1))
                    p.run(0x29BC1E)
                    self.assertEqual((p.byte(SMALL + 6), p.byte(0x1F3F)), (0x31, 128))
                    self.assertEqual((p.byte(ACTOR + 1), p.byte(ACTOR + 2), p.byte(ACTOR + 3)),
                                     (6, 0, 8) if final_mask == 7 else (0, 8, 10))
                    self.assertNotIn(0x29C7A7, p.trace)

    def test_c7a7_attack_markers_before_advancing_even_with_exhausted_pool(self):
        for mode, action, count, offsets in (
                (2, 2, 42, [13]), (2, 4, 94, [13, 40, 60]), (6, 12, 61, [14, 41, 61])):
            for exhausted in (False, True):
                with self.subTest(mode=mode, action=action, exhausted=exhausted):
                    p = self.zero_actor(mode, action)
                    if exhausted:
                        for slot in range(0x1318, 0x1518, 64):
                            p.put(slot, 1)
                    attempts = []
                    selectors = []
                    calls = []
                    entry = {(2, 2): 0x29BE28, (2, 4): 0x29BE7D, (6, 12): 0x29C249}[mode, action]
                    for visit in range(1, count + 1):
                        p.run(entry)
                        if 0x29C5C9 in p.trace:
                            attempts.append(visit)
                            selectors.append(p.byte(0))
                            self.assertLess(p.trace.index(0x29C5C9), p.trace.index(0x29C7A7))
                        calls.append(p.trace.count(0x29C7A7))
                    self.assertEqual(calls, ([0] + [1] * 60) if mode == 6 else [1] * count)
                    self.assertEqual(attempts, offsets)
                    self.assertEqual(selectors, [0] if action == 2 else [2, 2, 4])
                    if not exhausted:
                        self.assertEqual([p.word(0x1322 + 64 * i) for i in range(len(offsets))],
                                         [(selector << 8) | 0x2E for selector in selectors])
                    if mode == 6:
                        self.assertEqual((p.byte(ACTOR + 2), p.byte(ACTOR + 3), p.byte(ACTOR + 0x33)), (14, 0, 60))
                    else:
                        self.assertEqual((p.word(ACTOR + 2), p.byte(ACTOR + 0x0F)), (0, 0x80))

    def test_c7a7_dialogue_helpers_track_edges_differently_from_projectile(self):
        for service, quiet, active in ((0x29C6D6, 0xE4BD, 0xE4C5), (0x29C70B, 0xE57C, 0xE584)):
            with self.subTest(service=service):
                p = self.zero_actor(6, 12)
                p.put(0x1F50, 1)
                p.run(service)
                self.assertEqual((p.word(ACTOR + 0x14), p.byte(ACTOR + 0x13)), (active, 4))
                p.run(service)
                self.assertEqual(p.byte(ACTOR + 0x13), 3)
                p.put(0x1F51, 1)
                p.run(service)
                self.assertEqual((p.byte(0x1F50), p.byte(ACTOR + 0x3D), p.byte(ACTOR + 0x3E)), (0, 0, 1))
                self.assertEqual((p.word(ACTOR + 0x14), p.byte(ACTOR + 0x13)), (quiet, 143))
                p.put(0x1F50, 2)
                p.run(service)
                self.assertEqual((p.byte(ACTOR + 0x3D), p.byte(ACTOR + 0x13)), (2, 142))
                p.put(0x1F51, 0)
                p.put(0x1F50, 3)
                p.run(service)
                self.assertEqual(p.byte(ACTOR + 0x13), 143)
                self.assertEqual(p.byte(ACTOR + 0x3D), 3 if service == 0x29C6D6 else 0)
        p = self.probe(0x1318)
        p.put(0x1F51, 1)
        p.put(0x1318 + 0x13, 4)
        p.run(0x2AEA18)
        self.assertEqual(p.byte(0x1318 + 0x13), 4)
        self.assertNotIn(0x08C673, p.trace)

    def test_c7a7_mode_eight_script_four_is_selected_but_does_not_tick(self):
        for flags in (0, 0x80, 0x40):
            p = self.zero_actor(8, 8)
            p.put(ACTOR + 0x33, 1)
            p.put(0x09DB, 8)
            p.run(0x29BA44, hooks={0x00D859: lambda cpu: None})
            self.assertEqual((p.byte(ACTOR + 2), p.word(ACTOR + 0x14), p.byte(ACTOR + 0x13)), (10, 0xE528, 3))
            self.assertEqual(p.byte(ACTOR + 0x0F), 0)
            self.assertNotIn(0x29C7A7, p.trace)
            p.put(ACTOR + 0x0F, flags)
            p.run(0x29BA44, hooks={0x00D859: lambda cpu: None})
            self.assertIn(0x29C4D0, p.trace)
            self.assertNotIn(0x29C7A7, p.trace)
            self.assertEqual((p.byte(ACTOR + 2), p.word(ACTOR + 0x14), p.byte(ACTOR + 0x13)),
                             (10, 0xE528, 3) if flags == 64 else (12, 0xE547, 16))


if __name__ == "__main__":
    unittest.main()
