"""X2 USA Sigma Virus admission, player handshake and returned positions probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import C, N, V, Z, Probe
from test_x2_bank00_services import ports
from test_x2_boss_victory import clear_queues
from test_x2_room_effects import VIRUS, replacement


def virus_opening(image, end=484):
    """The player starts with the $9E command from the preceding form.

    Seed the grounded pose, fixed camera and device reads. The real player
    and enemy scans run in order. Acknowledge queues between scans, without
    interrupt, audio service, terrain changes or separate small-effect tick.
    """
    p = replacement(image)
    p.d = 0
    p.put(0x09D8, 0x0201, 2)
    p.put(0x09DA, 0, 2)
    p.put(0x09E6, 0x81)
    p.put(0x09F8, 0xA153, 2)
    p.put(0x0A09, 0x9609, 2)
    p.run(0x08DCDD)
    for t in range(1, end + 1):
        p.d = 0
        clear_queues(p)
        p.put(0x1F38, 0)
        p.put(0xA5, 0)
        p.put(0x09CB, t & 255)
        p.run(0xCE8C, stop={0xCF10}, limit=30000, hooks={0x8457: lambda c: None, 0x849D: lambda c: None})
        yield t, p


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank2ASigma(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_support_clears_workspace_then_enters_past_the_guard(self):
        for supported in (False, True):
            p = self.probe(VIRUS)
            p.put(0x0A03, 4 if supported else 0)
            p.put(0x0A7D, 0x90)
            p.put(0x0A60, 0x33)
            p.put(0x09CB, 1)
            for a in range(0x87F, 0x8C1):
                p.put(a, 0x44)
            p.run(0x2AD0D4)
            self.assertEqual((p.byte(0x087F), p.byte(0x08C0)), (0x44, 0x44))
            self.assertEqual(ports(p, 0x0880, 0x08BF),
                             [(i, 0) for i in range(0x08BF, 0x087F, -1)] if supported else [])
            self.assertEqual((p.byte(VIRUS + 2), p.byte(0x0A7B), p.byte(0x0A7D), p.byte(0x0A46), p.byte(0x0A60)),
                             (2, 0xBA, 0x10, 0x80, 0) if supported else (0, 0, 0x90, 0, 0x33))
            self.assertNotIn(0x08DD20, p.trace)
            self.assertEqual(0x08DD27 in p.trace, supported)
        for step in (0, 7, 8, 9, 0x88):
            p = self.probe(VIRUS)
            p.put(VIRUS + 2, 2)
            p.put(0x09DB, step)
            p.put(0x1F45, 5)
            p.put(0x1F4F, 6)
            p.run(0x2AD0D4)
            self.assertEqual((p.byte(VIRUS + 2), p.byte(0x1F45), p.byte(0x1F4F), p.byte(0x1F72)),
                             (4, 0, 0, 0) if step == 8 else (2, 5, 6, 0))

    def test_player_first_scan_controls_setup_and_damage_release(self):
        d = VIRUS
        markers = {
            1: (0, 2, 0, 0x041E, 0xBA), 2: (0, 2, 0, 0x043A, 0), 3: (0, 2, 0, 0x063A, 0),
            57: (0, 2, 0, 0x063A, 0), 58: (0, 4, 0, 0x083A, 0), 59: (0, 6, 0, 0x083A, 0),
            185: (0, 8, 0, 0x083A, 0), 186: (2, 0, 0, 0x083A, 0), 322: (2, 0, 2, 0x083A, 0),
            357: (2, 0, 4, 0x083A, 0), 483: (2, 2, 0, 0x083A, 0x80), 484: (2, 4, 0, 0x0200, 0)
        }
        for t, p in virus_opening(self.image):
            self.assertLess(p.trace.index(0x089428), p.trace.index(0x2AD0D4))
            self.assertEqual((p.byte(0x1F72), p.byte(0x0895)), (int(t >= 59), int(59 <= t < 483)))
            self.assertEqual(0x2ADC5B in p.trace, t >= 483)
            self.assertEqual(p.word(0x0880), min(136, max(0, t - 186)))
            self.assertEqual(p.byte(d + 0x3D), 3 * (t - 186) & 127 if 187 <= t < 357 else 0)
            self.assertEqual(p.byte(0x089D), (t - 356) % 64 if t >= 357 else 0)
            self.assertEqual(p.byte(d + 0x39), 185 - t if 59 <= t < 185 else 483 - t if 357 <= t < 483 else 0)
            self.assertEqual(p.word(0x09DC) | (p.byte(0x09DE) << 16),
                             3712 * 256 - 376 * min(54, max(0, t - 3)))
            if t in markers:
                self.assertEqual((p.byte(d + 1), p.byte(d + 2), p.byte(d + 3), p.word(0x09DA), p.byte(0x0A7B)),
                                 markers[t], t)
            if t == 59:
                self.assertEqual([pc for pc in p.trace if pc in (0x2AD124, 0x2ADA86, 0x2ADA9D, 0x2AD1A3)],
                                 [0x2AD124, 0x2ADA86, 0x2ADA9D, 0x2AD1A3])
                self.assertEqual((p.byte(d + 0x27), p.word(d + 0x20), p.byte(d + 0x28)), (64, 0xDADE, 28))
            if t == 483:
                self.assertEqual([pc for pc in p.trace if pc in (0x08DD02, 0x2AD238, 0x2ADB72, 0x2ADC5B)],
                                 [0x08DD02, 0x2AD238, 0x2ADB72, 0x2ADC5B])

    def test_health_branch_reads_raw_byte_and_consumes_one_draw_only_below_16(self):
        for hp in (1, 15, 16, 17, 0x81):
            for seed in range(4):
                p = self.probe(VIRUS)
                p.put(VIRUS + 2, 0x0502, 2)
                p.put(VIRUS + 39, hp)
                p.put(0x09D6, seed, 2)
                p.run(0x2AD242)
                self.assertEqual(p.trace.count(0x08CB42), int(hp < 16))
                self.assertEqual(p.word(VIRUS + 2), (6, 6, 6, 8)[seed] if hp < 16 else 4)
                self.assertEqual((p.d, p.db, p.m, p.ix), (VIRUS, 6, 8, 8))

    def assert_channels(self, p, table):
        """Use the WRAM interrupt copy, then restore the actor's DBR after our stop."""
        p.d = 0
        p.run(0x7E2156)
        expected = []
        if table:
            for channel, values in ((4, (0, 0x31, 0x72, 9, 0, 0)), (3, (1, 0x26, table, 9, 0, 0))):
                expected.extend((0x4300 + 16 * channel + i, v) for i, v in zip((0, 1, 2, 3, 4, 7), values))
        self.assertEqual(ports(p, 0x4300, 0x437F), expected)
        self.assertEqual(p.byte(0xC4), 0x18 if table else 0)
        p.run(0x7E2314, stop={0x7E232B})
        self.assertEqual(ports(p, 0x420C, 0x420C), [(0x420C, 0x18 if table else 0)])
        p.d, p.db = VIRUS, 6

    def test_hdma_is_staged_inactive_then_uses_alternating_window_pairs(self):
        for full in (False, True):
            d = VIRUS
            p = self.probe()
            p.run(0x801A, stop={0x8047}, limit=4000)
            p.d = d
            p.put(d + 2, 0x0C0C, 2)
            p.put(d + 5, 3712, 2)
            p.put(d + 8, 3456, 2)
            p.put(d + 0x39, 3)
            if full:
                for slot in range(0x1318, 0x1518, 64):
                    p.put(slot, 1)
            for a, n in ((0xC8, 6), (0x0972, 34)):
                for i in range(n):
                    p.put(a + i, 0x66)
            p.run(0x2ADA86)
            self.assertEqual(span(p, 0xC8, 6), bytes([48, 32, 0, 0, 0, 0]))
            p.run(0x2ADA9D)
            self.assertEqual(span(p, 0x08E6, 14), bytes([0, 0, 0x31, 0x72, 9, 0, 0, 0, 1, 0x26, 0x7A, 9, 0, 0]))
            self.assertEqual(span(p, 0x0972, 8), bytes([120, 0, 72, 0x33, 1, 0, 0, 0x66]))
            for base in (0x097A, 0x098A):
                self.assertEqual(span(p, base, 10), bytes([120, 0, 0, 72, 0, 0, 1, 0, 0, 0]))
            self.assertEqual(span(p, 0x0984, 6), bytes([0x66]) * 6)
            p.d = 0
            p.run(0x7E20FF, stop={0x7E212D})
            self.assertEqual(ports(p, 0x2125, 0x2132),
                             [(0x2130, 32), (0x2131, 0), (0x2125, 48), (0x2132, 32), (0x2132, 64), (0x2132, 128)])
            self.assert_channels(p, None)
            for t in range(1, 10):
                p.run(0x2AD469)
                self.assertEqual(0x2ADB33 in p.trace, t == 9)
                self.assertEqual(p.byte(0x0898), 256 - t)
            self.assertEqual((p.byte(d + 3), p.word(0x0892), p.byte(0xC4)), (14, 0 if full else 0x1318, int(not full)))
            if not full:
                self.assertEqual((p.byte(0x1322), p.word(0x131D), p.word(0x1320)), (0x2D, 3712, 3520))
            self.assert_channels(p, None if full else 0x7A)
            for i, (x, pair_a, pair_b) in enumerate(((3713, 0x8979, 0), (3715, 0x8979, 0x8B7B), (3717, 0x8D7D, 0x8B7B))):
                p.run(0x2AD469, limit=4000)
                self.assertEqual((p.word(d + 5), p.byte(0x08A6)), (x, 2 - 2 * (i & 1)))
                self.assertEqual((p.word(0x097E), p.word(0x098E)), (0, 0) if full else (pair_a, pair_b))
                if i < 2:
                    self.assert_channels(p, None if full else (0x7A, 0x8A)[i])
            self.assertIn(0x2ADCE0, p.trace)
            self.assertEqual((p.byte(d + 3), p.byte(0x08E6), p.byte(0x08ED), p.byte(0xC4)),
                             (16, 0, 0, 0 if full else 8))
            self.assertEqual(p.word(0x1318), int(full))
            self.assert_channels(p, None)

    def test_two_independent_modular_sums_keep_last_adc_flags(self):
        vectors = ((0, -1), (1, -1), (0x7FFF, 1), (0x8000, -1), (0x8000, -32768), (0xFFFF, 1), (0xFFFF, 32767))
        for x, dx in vectors:
            for y, dy in vectors:
                for high in (0, 0xFF):
                    p = self.probe(VIRUS, p=N | V | C | Z)
                    p.put(VIRUS + 4, (x << 8) | 0x77, 3)
                    p.put(VIRUS + 7, (y << 8) | 0xAA, 3)
                    p.put(0x7F80, high << 16 | (dx & 65535), 3)
                    p.put(0x7F83, (high ^ 255) << 16 | (dy & 65535), 3)
                    p.run(0x2ADBD3)
                    result = (y + dy) & 65535
                    flags = (C if y + (dy & 65535) > 65535 else 0) | (Z if not result else 0)
                    flags |= (N if result & 0x8000 else 0) | (V if (y ^ result) & (dy ^ result) & 0x8000 else 0)
                    self.assertEqual((p.word(0x0899), p.word(0x089B)), ((x + dx) & 65535, result))
                    self.assertEqual((p.a, p.p & (C | N | V | Z), p.m, p.ix, p.d), (result, flags, 8, 8, VIRUS))

    def test_command_2d_readbacks_then_two_attempts_even_at_capacity(self):
        for free in range(3):
            p = replacement(self.image)
            p.d = d = VIRUS
            p.put(d + 2, 0x080A, 2)
            p.put(d + 20, 7, 2)
            p.put(d + 0x3C, 0x030201, 3)
            p.put(0x0880, 0x0188, 2)
            # Return ports are independent of the outbound request in Probe.
            p.put(0x7F80, -3713, 3)
            p.put(0x7F83, 65537 - 3456, 3)
            for slot in range(0x1318 + 64 * free, 0x1518, 64):
                p.put(slot, 1)
            p.run(0x2AD3B5)
            self.assertEqual([pc for pc in p.trace if pc in (0x7E2683, 0x2ADBD3, 0x2ADBEA, 0x00DB1C)],
                             [0x7E2683, 0x2ADBD3, 0x2ADBEA, 0x00DB1C, 0x2ADBEA, 0x00DB1C])
            self.assertEqual(ports(p, 0x7F4F, 0x7F4F), [(0x7F4F, 0x2D)])
            request = dict(ports(p, 0x7F80, 0x7F91))
            self.assertEqual([request[a] for a in range(0x7F80, 0x7F92)],
                             [0, 0, 0, 0, 40, 0, 0, 224, 255, 1, 2, 3, 0, 16, 0, 0, 136, 1])
            self.assertEqual((p.word(0x0899), p.word(0x089B), p.word(d + 2), p.byte(d + 57)), (65535, 1, 0x0A0A, 31))
            self.assertEqual(p.trace.count(0x851E), free)
            for i, slot in enumerate((0x1318, 0x1358)):
                self.assertEqual((p.word(slot + 10), p.word(slot + 5), p.word(slot + 8), p.word(slot + 51)),
                                 (0x2C, 65535, 1, (39, 487)[i]) if i < free else (0, 0, 0, 0))
