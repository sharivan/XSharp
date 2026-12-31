"""X2 USA bank 2A service probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import C, N, V, Z, Probe


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank2AServices(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_e5e4_signed_branch_unsigned_comparison_and_fraction_truncation(self):
        for velocity in (-32768, -32767, -0x0601, -0x0600, -0x05FF, -1, 0, 0x05FF, 0x0600, 0x0601, 32767):
            for threshold in (0, 0x0600, 0x0609, 0x8000, 0xFFFF):
                p = self.probe(0xD18, a=threshold, m=16, p=C | Z | N | V)
                initial = p.p
                p.put(0xD32, velocity, 2)
                p.run(0x2AE5E4)
                scratch = (-threshold if velocity < 0 else threshold) & 65535
                write = abs(velocity) >= scratch
                expected = (scratch & 0xFF00) if write else velocity & 65535
                self.assertEqual((p.word(0), p.word(0xD32)), (scratch, expected))
                self.assertEqual((p.p, p.m, p.ix, p.db, p.d), (initial, 16, 8, 6, 0xD18))
                self.assertEqual(p.a, scratch if write else abs(velocity))
                self.assertEqual([v for a, v in p.writes if a == 0xD32], [scratch & 255, 0] if write else [])

    def test_e5e4_neo_sigma_approach_applies_unclamped_displacement_first(self):
        # Retain the X coordinate and signed speed after a synthetic long approach.
        for sign in (-1, 1):
            p = self.probe(0xD18)
            p.put(0xD32, sign * 0x300, 2)
            p.put(0xD37, 8)
            p.put(0xD1C, 0x4100C9, 3)
            p.put(0x9DD, 0x5000, 2)
            p.put(0x9CC, 1)  # Skip the periodic shot.
            x = 0x4100C9
            v = sign * 0x300
            for visit in range(1, 101):
                v += sign * 8
                x = (x + v) & 0xFFFFFF
                v = min(v, 0x600)
                p.run(0x2AE27F, stop={0x08CD5E})
                self.assertEqual(p.pc, 0x08CD5E)
                self.assertLess(p.trace.index(0x00D9B0), p.trace.index(0x2AE5E4))
                self.assertEqual((p.word(0xD1D) * 256 + p.byte(0xD1C), p.word(0xD32)), (x, v & 65535))
                if visit == 97:
                    self.assertEqual(p.word(0xD32), 0xF9F8 if sign < 0 else 0x0600)
            self.assertEqual(p.word(0xD32), 0xF9E0 if sign < 0 else 0x0600)

    def test_e5e4_post_move_distance_gate_and_projectile_order(self):
        for dx in (-40, -39, 39, 40):
            p = self.probe(0xD18)
            p.put(0xD1A, 0x0202, 2)
            p.put(0xD32, 0x603, 2)
            p.put(0xD1D, 0xFFF8, 2)
            p.put(0x9DD, 0xFFFE + dx, 2)
            p.run(0x2AE27F, stop={0x08CD5E})
            close = abs(dx) == 39
            self.assertEqual((p.word(0xD32), p.word(0xD1D), p.byte(0xD1C)), (0x0600, 0xFFFE, 3))
            self.assertEqual((p.word(0xD1A), p.word(0x1322), p.word(0x1362)),
                             (4 if close else 0x0202, 0x022F, 0x0030 if close else 0))
            self.assertEqual((p.pc, p.trace.count(0xDB1C)), (0x2AE2B1, 2) if close else (0x08CD5E, 1))

    def mobile_shot(self, dx, dy, x=0xE80, y=0xD80):
        p = self.probe(0x1318)
        p.run(0xCE41, limit=1400)
        p.put(0x7F5E, 0)
        p.put(0xC3, 0xB1)
        # Synthetic signed 24-bit results. No Cx4 command execution is assumed.
        p.put(0x7F86, dx, 3)
        p.put(0x7F89, dy, 3)
        p.put(0x1318, 1)
        p.put(0x1322, 0x2C)
        p.put(0x131D, x, 2)
        p.put(0x1320, y, 2)
        p.put(0x134B, 0x157, 2)
        p.run(0x29CED2)
        self.assertEqual((p.word(0x1318), p.byte(0x134D)), (0x201, 50))
        return p

    def test_d9df_long_wrapper_relocated_cx4_and_independent_carries(self):
        for x, y, dx, dy in ((0, 0, -1, 0), (1, 1, -1, -1), (0xFFFFFF, 0xFFFFFF, 1, 1),
                             (0xABFF08, 0xEF0101, 0x7FFFFF, -0x800000)):
            p = self.mobile_shot(dx, dy)
            p.put(0x131C, x, 3)
            p.put(0x131F, y, 3)
            p.run(0x29CF25, stop={0x29CF3C})
            self.assertLess(p.trace.index(0x08C673), p.trace.index(0x2AD9DF))
            self.assertEqual(p.trace.count(0x7E2683), 1)
            self.assertEqual([(addr & 65535, value) for addr, value in p.writes
                              if addr >> 16 < 0x40 and (0x7F00 <= addr & 65535 < 0x8000 or addr & 65535 == 0x4200)],
                             [(0x7F80, 0x57), (0x7F81, 1), (0x7F83, 0), (0x7F84, 3), (0x7F4D, 2),
                              (0x7F4E, 0), (0x4200, 1), (0x7F4F, 0x10), (0x4200, 0xB1)])
            self.assertEqual(int.from_bytes(span(p, 0x131C, 3), "little"), (x + dx) & 0xFFFFFF)
            self.assertEqual(int.from_bytes(span(p, 0x131F, 3), "little"), (y + dy) & 0xFFFFFF)
            self.assertEqual((p.d, p.db, p.s, p.m, p.ix, p.y), (0x1318, 6, 0x1FF, 8, 8, 0x10))
            self.assertEqual(bool(p.p & C), y + (dy & 0xFFFFFF) > 0xFFFFFF)

    def test_d9df_equality_clamps_only_lower_edges_and_preserves_fraction(self):
        for x, y, hits in ((0xE20, 0xD20, 2), (0xE21, 0xD21, 0), (0xEE0, 0xDB8, 0),
                           (0xEE1, 0xDB8, 1), (0xEE0, 0xDB9, 1), (0xE1F, 0xD1F, 2)):
            p = self.mobile_shot(51, 22, x, y)
            p.run(0x29CF25)
            self.assertEqual((p.word(0x131D), p.word(0x1320)),
                             (min(0xEE0, max(0xE20, x)), min(0xDB8, max(0xD20, y))))
            self.assertEqual((p.byte(0x131C), p.byte(0x131F), p.x), (51, 22, hits))
            self.assertEqual((p.byte(0x134D), p.byte(0x131A)), (15, 2) if hits else (49, 0))
            self.assertEqual(0x29CF41 in p.trace, hits == 0)

    def test_d9df_projectile_to_fishern_after_fifty_plus_fifteen_visits(self):
        p = self.mobile_shot(1, -1)
        p.put(0x9FF, 2)
        p.put(0x9D6, 2, 2)  # First low two bits equal two.
        p.put(0xD1C, 0xCA)
        p.put(0xD1F, 0xFE)
        for visit in range(1, 66):
            # At conversion the native code pulls two JSR addresses explicitly.
            # Stop before the tail RTL, after the actual record clear.
            p.run(0x29CED2, stop={0xDB73})
            self.assertEqual(0x2AD9DF in p.trace, visit <= 50)
            self.assertEqual(p.byte(0x134D), 50 - visit if visit < 50 else 65 - visit)
            if visit < 65:
                self.assertEqual((p.word(0x1318), p.byte(0x131A), p.word(0xD18)), (0x0201, 2 if visit >= 50 else 0, 0))
        self.assertEqual((p.pc, p.s, p.word(0x1318), p.word(0x131A)), (0xDB73, 0x1FF, 0, 0))
        self.assertEqual((p.word(0xD18), p.word(0xD22), p.word(0xD49)), (1, 0x19, 378))
        self.assertEqual((p.word(0xD1D), p.word(0xD20), p.byte(0xD1C), p.byte(0xD1F)), (0xE80, 0xD7F, 0xCA, 0xFE))
        self.assertEqual((p.byte(0x131C), p.byte(0x131F)), (50, 206))

    def test_d9df_conversion_requires_masked_player_health_and_a_free_body(self):
        for health, full, expected in ((0x80, False, False), (0x81, False, True), (1, True, False)):
            p = self.mobile_shot(0, 0, x=0xE20)
            p.put(0x9FF, health)
            p.put(0x9D6, 2, 2)
            if full:
                for addr in range(0xD18, 0x10D8, 64):
                    p.put(addr, 0x0100, 2)
            for _ in range(16):
                p.run(0x29CED2, stop={0xDB73})
            self.assertEqual((0xDAE5 in p.trace, p.word(0x1318), p.byte(0xD22)), (bool(health & 127), 0, 25 if expected else 0))

    def virus(self, relocated=False):
        p = self.probe()
        if relocated:
            p.run(0x801A, stop={0x8047}, limit=4000)
        p.d = 0xD18
        p.put(0xD1D, 128, 2)
        p.put(0xD20, 128, 2)
        p.put(0xD19, 2)
        p.run(0x2AD127, stop={0x2AD162})
        self.assertEqual((p.byte(0xD3F), p.byte(0xD40), p.word(0xD38)), (64, 28, 0xDADE))
        self.assertEqual((p.byte(0x895), p.byte(0xA1), span(p, 0x302, 6)), (1, 1, read(self.image, 0x06DAE3, 6)))
        return p

    def test_dcb8_shoryuken_reenters_damage_row_five_on_even_ticks(self):
        # Fixed positions, no player body descriptor. The weapon and receiver use their own real descriptors.
        p = self.virus()
        p.put(0x895, 0)
        p.put(0x10D8, 1)
        p.put(0x10E2, 4)
        p.put(0x9FF, 8)
        p.put(0x9DA, 0x42)
        p.put(0x9DD, 128, 2)
        p.put(0x9E0, 128, 2)
        for tick in range(17):
            p.put(0x9CC, tick)
            p.d = 0x10D8
            p.run(0x018C34)
            self.assertEqual((p.word(0x10F8), p.byte(0x1108)), (0xB690, tick & 1))
            p.d = 0xD18
            p.run(0x2AD1D6)
            hp = max(0, 62 - 8 * (tick // 2))
            self.assertEqual((p.byte(0xD3F), p.byte(0xD40), p.byte(0x88F)), (hp | (128 if tick % 2 == 0 else 0), 5, 29 - tick % 2))
            self.assertEqual((p.byte(0xA1), p.byte(0x891)), (2 + tick // 2, 8))
            self.assertEqual(0x2ADD14 in p.trace, tick % 2 == 0)
            if tick % 2 == 0:
                self.assertLess(p.trace.index(0x08DA9B), p.trace.index(0x2ADCB8))
            self.assertEqual((p.byte(0xD19), p.byte(0x1F72), p.byte(0x1F1D)), (2, 0, 0) if hp else (4, 255, 1))
        self.assertEqual(p.byte(0x10D9), 6)

    def test_dcb8_predecrement_response_row_and_no_hit_expiry(self):
        p = self.virus()
        p.put(0x10D8, 1)
        p.put(0x10E2, 2)
        p.put(0x10F8, 0xDADE, 2)
        p.put(0x10DD, 128, 2)
        p.put(0x10E0, 128, 2)
        p.run(0x2AD1D6)
        self.assertNotIn(0x08D79A, p.trace)
        self.assertEqual((p.byte(0x88F), p.byte(0xD40)), (0, 28))
        p.put(0x895, 0)
        p.run(0x2AD1D6)
        self.assertEqual((p.byte(0xD3F), p.byte(0xD40), p.byte(0x88F)), (0xBF, 5, 29))
        p.put(0x10D8, 0)
        for left in reversed(range(1, 29)):
            p.run(0x2AD1D6)
            self.assertEqual((p.byte(0x88F), p.byte(0xD40)), (left, 5))
        # Repeat column two on the expiry visit. The scan still uses row five (zero damage).
        p.put(0x10D8, 1)
        p.put(0x1108, 0)
        p.run(0x2AD1D6)
        self.assertIn(0x08DAE9, p.trace)
        self.assertEqual((p.byte(0xD3F) & 127, p.byte(0x88F), p.byte(0xD40)), (63, 0, 28))
        p.put(0x1108, 0)
        p.run(0x2AD1D6)
        self.assertEqual((p.byte(0xD3F) & 127, p.byte(0x88F), p.byte(0xD40)), (62, 29, 5))

    def test_dd14_health_thresholds_mask_bit_seven_and_preserve_neighbors(self):
        for health in range(65):
            p = self.virus()
            p.put(0x895, 0)
            p.put(0xD3F, 0x80 | health)
            p.put(0x300, 0xBEEF, 2)
            p.put(0x308, 0x1234, 2)
            # Isolate the classification from hit resolution, including a synthetic high-bit result.
            def result(cpu):
                cpu.p = (cpu.p & ~(Z | N)) | (N if not health else 0)

            p.run(0x2AD1D6, hooks={0x08D752: lambda cpu: None, 0x08D79A: result})
            index = sum(health < limit for limit in (53, 45, 33, 25, 17, 9))
            self.assertEqual(span(p, 0x302, 6), read(self.image, 0x06DAE3 + 8 * index, 6))
            self.assertEqual((p.word(0x300), p.word(0x308), p.byte(0xA1)), (0xBEEF, 0x1234, 2))
            self.assertEqual((p.byte(0xD19), p.byte(0xD40), p.byte(0x88F)), (2 if health else 4, 5, 29))

    def test_dd14_aliases_and_wrapping_full_transfer_flag(self):
        for selector in (0, 1, 6, 32, 38, 64, 128, 224):
            p = self.probe(0xD18, a=selector)
            p.put(0xA1, 255)
            p.run(0x2ADD14)
            index = selector * 8 & 255
            self.assertEqual((p.x, p.m, p.ix, p.byte(0xA1), p.p & (Z | N)), (index, 8, 8, 0, Z))
            self.assertEqual(span(p, 0x302, 6), read(self.image, 0x06DAE3 + index, 6))

    def test_dcc7_scheduler_clock_reverse_table_and_mosaic_port(self):
        p = self.virus(relocated=True)
        p.d = 0
        p.put(0x891, 8)
        p.put(0x1FAC, 0xA7)
        p.put(0x9CC, 0)  # Logic clock deliberately held still.
        states = []
        for offset in range(1, 34):
            p.put(0x9CB, (offset + 240) & 255)
            p.run(0x2AD0D9)
            if offset % 4 == 0:
                states.append(p.byte(0x1FAC))
            self.assertEqual((p.byte(0x891), p.byte(0x1FAC)), (8 - offset // 4, states[-1] if states else 0xA7))
            p.run(0x7E2137, stop={0x7E213D})
            self.assertEqual(p.writes, [(0x062106, p.byte(0x1FAC))])
        self.assertEqual(states, [0x12, 0x22, 0x32, 0x42, 0x32, 0x22, 0x12, 0])
        p.run(0x7E2043, stop={0x7E20BB})
        self.assertEqual((p.byte(0xA1), p.byte(0xA2)), (0, 0))
        self.assertEqual([v for a, v in p.writes if a & 65535 == 0x4305], [32, 0])
        self.assertEqual([v for a, v in p.writes if a & 65535 == 0x4306], [2, 2])

    def test_dcc7_decrements_per_call_even_with_same_scheduler_byte(self):
        p = self.probe(0xD18)
        p.put(0x9CB, 4)
        p.put(0x9CC, 3)
        p.put(0x891, 8)
        for left in (7, 6):
            p.run(0x2ADCC7)
            self.assertEqual((p.x, p.byte(0x891), p.byte(0x1FAC)), (left, left, p.byte(0x06DB1B + left)))

    @staticmethod
    def draws(seed, count):
        results = []
        for _ in range(count):
            upper = 3 * seed >> 8 & 255
            seed = upper << 8 | ((upper + seed) & 255)
            results.append(seed & 255)
        return seed, results

    def test_d8eb_two_regions_independent_tick_masks_and_exhaustion(self):
        for tick in range(16):
            for free in (0, 1, 2):
                p = self.probe(0xD18)
                p.put(0x8A5, 1)
                p.put(0x9CC, tick)
                p.put(0x9D6, 0xA527, 2)
                p.put(0xD1D, 12, 2)
                p.put(0xD20, 65530, 2)
                for slot in range(0x1818 + 32 * free, 0x1D18, 32):
                    p.put(slot, 0x0100, 2)
                p.run(0x2AD8EB, limit=1800)
                requests = []
                positions = []
                seed = 0xA527
                for gate, bias, mask in ((1, -96, 96), (3, 16, 40)):
                    if tick == 0:
                        requests.extend((0x08CB42, 0x851E))
                        seed, _ = self.draws(seed, 1)
                    if not tick & gate:
                        requests.extend((0x08CB42, 0x08CB42, 0xDA97))
                        seed, (dx, dy) = self.draws(seed, 2)
                        positions.append(((12 - 32 + (dx & 63)) & 65535, (65530 + bias + (dy & mask)) & 65535))
                self.assertEqual([pc for pc in p.trace if pc in (0x08CB42, 0x851E, 0xDA97)], requests)
                self.assertEqual((p.word(0x9D6), p.word(8), p.m, p.ix), (seed, 3, 8, 8))
                for i, position in enumerate(positions[:free]):
                    slot = 0x1818 + 32 * i
                    self.assertEqual((p.word(slot + 5), p.word(slot + 8)), position)
                    self.assertEqual((p.word(slot + 10), p.byte(slot + 22)), (0x0502, 8))

    def test_virus_hold_releases_the_blue_obj2_row_before_the_last_message(self):
        p = self.probe(0xD18)
        p.put(0xD1A, 2)
        p.put(0xD51, 120)
        p.put(0x8A4, 1)  # Skip the wireframe path.
        normal = read(self.image, 0x05B220, 32)
        blue = read(self.image, 0x05B9A0, 32)
        for index, value in enumerate(normal):
            p.put(0x440 + index, value)
        for visit in range(1, 121):
            p.run(0x2AD679, stop=(0x2AD68F,))
            self.assertEqual(0x2AC0AE in p.trace, visit == 120)
            self.assertEqual(span(p, 0x440, 32), normal if visit < 120 else blue)
        self.assertEqual(p.byte(0xD1A), 4)
        p.put(0xD1A, 24)
        p.put(0x880, 1)
        p.put(0x9CC, 4)
        p.run(0x2AD679)
        self.assertEqual((p.byte(0xD1A), p.trace.count(0x08E10B)), (26, 2))
        for slot in (0x1818, 0x1838):
            self.assertEqual((p.byte(slot + 10), p.byte(slot + 11), p.byte(slot + 22)), (2, 5, 8))
        self.assertEqual(span(p, 0x440, 32), blue)

    def test_d8eb_last_scale_step_enables_bursts_on_same_visit(self):
        p = self.probe(0xD18)
        p.put(0xD1A, 0x18)
        p.put(0xD1D, 0x0E00, 2)
        p.put(0xD20, 0x0D00, 2)
        p.put(0x880, 2)
        p.put(0x9CC, 4)
        for visit in (1, 2):
            p.run(0x2AD679)
            self.assertEqual((p.byte(0x8A4), p.byte(0x8A5)), (visit - 1, visit - 1))
            self.assertEqual(0x2ADD04 in p.trace, visit == 1)
            self.assertEqual(p.trace.count(0x08E10B), 0 if visit == 1 else 2)
        self.assertEqual((p.word(0xD1D), p.word(0xD20), p.byte(0xD1A), p.byte(0xD51)), (0xE80, 0xD80, 26, 240))
        for visit in range(240):
            p.put(0x9CC, 1)
            p.run(0x2AD679)
            self.assertEqual(p.trace.count(0x08E10B), 2)
            self.assertEqual(p.byte(0xD1A), 26 if visit < 239 else 28)
        self.assertEqual(p.byte(0x8A5), 1)

    def test_f4f3_signed_subtraction_ranges_and_predecrement_owner(self):
        for value in (0, 1, 63, 64, 119, 120, 121, 239, 247, 248, 249, 255):
            p = self.probe(0x1818)
            p.put(0x1818, 1)
            p.put(0x1828, value)
            p.run(0x2AF334)
            remaining = (value - 1) & 255
            role = 2 if 120 <= remaining <= 247 else 3
            self.assertEqual(p.trace.count(0xDA97), 1 + int(value == 64))
            if value == 64:
                self.assertLess(p.trace.index(0x2AF514), p.trace.index(0x2AF4F3))
                self.assertEqual((p.word(0x1842), p.word(0x1844), p.byte(0x184A)), (0x0143, 0x1818, 0))
            slot = 0x1858 if value == 64 else 0x1838
            self.assertEqual((p.word(slot), p.word(slot + 10), p.byte(0x1828)), (1, 0x43 | role << 8, remaining))
            self.assertEqual((p.x, p.y, p.m, p.ix), (slot & 255, role, 8, 8))
            if value == 1:
                self.assertEqual((p.byte(0x181A), p.word(0xC9)), (8, 0x3F00))

    def test_f514_one_free_slot_goes_to_owner_and_failure_does_not_delay_timer(self):
        for free in (0, 1):
            p = self.probe(0x1818)
            for slot in range(0x1818, 0x1D18 - 32 * free, 32):
                p.put(slot, 0x0100, 2)
            p.put(0x1828, 64)
            p.put(0x1D0A, 77)
            p.run(0x2AF334, limit=1200)
            self.assertEqual((p.byte(0x1828), p.trace.count(0xDA97), p.m, p.ix), (63, 2, 8, 8))
            self.assertEqual((p.word(0x1D02), p.byte(0x1D0A)), (0x0143, 0) if free else (0, 77))

    def test_f4f3_complete_countdown_has_sixty_periodic_attempts_and_one_link(self):
        for first in range(4):
            p = self.probe(0x1818)
            p.put(0x1818, 1)
            p.put(0x1828, 240)
            attempts = []
            for visit in range(240):
                p.put(0x9CC, first + visit)
                p.run(0x2AF334)
                if 0x2AF514 in p.trace:
                    attempts.append((visit, 1))
                if 0x2AF4F3 in p.trace:
                    attempts.append((visit, p.y))
                for slot in (0x1838, 0x1858):
                    p.put(slot, 0, 2)  # Isolate the request frequency from subsequent lifetimes.
            self.assertEqual([v for v, role in attempts if role == 1], [176])
            self.assertEqual([sum(role == i for _, role in attempts) for i in (2, 3)], [30, 30])
            self.assertEqual(p.byte(0x181A), 8)

    def test_f514_role_one_follows_only_integer_words_until_marker_release(self):
        p = self.probe(0x1818)
        p.put(0x1818, 1)
        p.put(0x183C, 0x63)
        p.put(0x183F, 0x90)
        p.run(0x2AF514)
        p.d = 0x1838
        for visit in range(1, 20):
            p.put(0x181D, 100 + visit, 2)
            p.put(0x1820, 180 - visit, 2)
            p.run(0x2AF298)
            self.assertEqual(0x2AF392 in p.trace, visit == 9)
            self.assertEqual(p.byte(0x1839), 2 if visit < 18 else 4 if visit == 18 else 0)
            if 2 <= visit <= 18:
                self.assertEqual((p.word(0x183D), p.word(0x1840)), (100 + visit, 180 - visit))
                self.assertEqual((p.byte(0x183C), p.byte(0x183F)), (0x63, 0x90))
                self.assertIn(0xD859, p.trace)
            if visit == 9:
                self.assertEqual((p.word(0x9A2), p.byte(0x183A)), (0x001D, 1))

    def test_f4f3_camera_relative_periodic_roles_move_once_after_last_visibility(self):
        for count, role, speed, lifetime in ((128, 2, 4, 65), (114, 3, 6, 45)):
            p = self.probe(0x1818)
            p.put(0x1818, 1)
            p.put(0x1828, count)
            p.put(0x183C, 0x63)
            p.put(0x183F, 0x90)
            p.put(0x9D6, 0xA527, 2)
            p.run(0x2AF4F3)
            p.d = 0x1838
            self.assertEqual(p.byte(0x1843), role)
            for visit in range(1, lifetime + 1):
                p.run(0x2AF298)
                self.assertEqual(p.trace.count(0x08CB42), 2 if visit == 2 else 0)
                self.assertEqual(p.byte(0x1839), 2 if visit < lifetime - 1 else 4 if visit < lifetime else 0)
                if 2 <= visit < lifetime:
                    self.assertEqual((p.byte(0x184A), p.word(0x183D), p.word(0x1854)), (2, 227, speed << 8))
                    self.assertEqual((p.byte(0x183C), p.byte(0x183F)), (0x63, 0x90))
                    self.assertEqual(p.word(0x1840), (224 - speed * (visit - 2)) & 65535)
                if visit in (lifetime - 2, lifetime - 1):
                    self.assertEqual(p.byte(0x1846), 0)
                    self.assertIn(0xDA02, p.trace)

    def test_f514_full_ordinary_passes_with_parent_in_first_slot(self):
        p = self.probe()
        p.put(0x1818, 1)
        p.put(0x1822, 0x43)
        p.put(0x181D, 128, 2)
        p.put(0x1820, 180, 2)
        p.put(0x9D6, 0xA527, 2)
        p.run(0xD008)
        p.run(0xD008)
        self.assertIn(0x2AF2CE, p.trace)
        p.put(0xCB, 0x1F1F1F, 3)
        p.run(0xD008)
        self.assertEqual((p.byte(0x181A), p.byte(0x1828)), (4, 240))
        requests = peak = draws = 0
        events = []
        for visit in range(-31, 240):
            p.put(0x9CC, visit)
            p.put(0xE8, 0, 3)  # Reset the first three submission counters between isolated passes.
            p.run(0xD008, limit=20000)
            self.assertNotIn(0xDAAE, p.trace)
            active = sum(bool(p.byte(a)) for a in range(0x1838, 0x1D18, 32))
            peak = max(peak, active)
            requests += p.trace.count(0xDA97)
            draws += p.trace.count(0x08CB42)
            for pc in (0x2AF514, 0x2AF392, 0x2AF3A5):
                if pc in p.trace:
                    events.append((visit, pc))
        self.assertEqual((requests, draws, peak, active, p.word(0x9D6)), (61, 120, 16, 11, 0xB501))
        self.assertEqual(events, [(176, 0x2AF514), (184, 0x2AF392), (193, 0x2AF3A5)])
        self.assertEqual((p.byte(0x181A), p.byte(0x1828)), (8, 0))


if __name__ == "__main__":
    unittest.main()
