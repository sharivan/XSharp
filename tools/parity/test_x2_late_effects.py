"""X2 USA weapon and rocket dispatch, pad overlay and two effect actions."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import Probe
from test_x2_bank01_buster import SHOT, buster
from test_x2_bank01_rocket import D as ROCKET, rocket


PAD = 0x1548
FX = 0x1818


def pad_visits(image, *, full=False, defer=False):
    """Reconstruct the floor wait for the stage-12 pad leading to Flame Stag.

    Match the hub test's zero-based visits from 100. Keep the pad, allocator
    and effect passes. $1F2B inhibits player presentation and camera movement.
    """
    p = Probe(image, db=6)
    for addr, value in ((PAD, 1), (PAD + 1, 1), (PAD + 2, 2), (PAD + 10, 13), (PAD + 11, 5),
                        (0x1F2B, 1), (0x1FAD, 12), (0x1FB4, 1), (0xA03, 4), (0x9E6, 0x81),
                        (FX + 4, 0x56), (FX + 7, 0x78)):
        p.put(addr, value)
    for addr, value in ((PAD + 5, 440), (PAD + 8, 922), (0x09DD, 440), (0x09E0, 927),
                        (0x1E5D, 312), (0x1E60, 784), (FX + 5, 457), (FX + 8, 912)):
        p.put(addr, value, 2)
    if full:
        for slot in range(FX, 0x1D18, 32):
            p.put(slot, 1)
    for t in range(100, 149):
        p.d = 0
        p.put(0x09CC, t + 1)
        p.put(0x1F29, int(full or (defer and t == 124)))
        for addr in (0xE9, 0xEA, 0xA4, 0xA5, 0x1F38):
            p.put(addr, 0)
        p.run(0xCEAB, stop={0xCF3C}, limit=6000)
        yield t, p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2LateEffects(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_buster_and_rocket_keep_their_slot_across_both_program_banks(self):
        entries = (
            (SHOT, 0xD0F0, 0xD104, 0xF959, 0x0185B6, (0x1234, 0x5678), (125, 94), (129, 94)),
            (ROCKET, 0xD211, 0xD225, 0xFD90, 0x01CA9A, (7424, 5040), (7808, 4992), (7808, 4992)),
        )
        for d, start, jump, bridge, far, before, first, second in entries:
            for alias in (0, 0x800000):
                with self.subTest(slot=d, alias=alias):
                    p = buster(self.image, 0) if d == SHOT else rocket(self.image)
                    p.d = d
                    p.put(d + 14, 0x80)
                    p.put(d + 5, before[0], 2)
                    p.put(d + 8, before[1], 2)
                    for prior, expected in ((before, first), (first, second)):
                        p.run(alias | start)
                        i = p.trace.index(alias | jump)
                        self.assertEqual(p.trace[i + 1:i + 3], [alias | bridge, far])
                        self.assertEqual((p.pc, p.s, p.d, p.db, p.m, p.ix),
                                         (alias | (bridge + 4), 0x1FF, d, 6, 8, 8))
                        self.assertEqual((p.word(d + 34), p.word(d + 36)), prior)
                        self.assertEqual((p.word(d + 5), p.word(d + 8)), expected)


    def test_stag_pad_hides_player_then_delays_overlay_until_second_pass(self):
        self.assertEqual(read(self.image, 0x06E89F, 4), bytes([0x8F, 0x82, 0, 0]))
        for defer in (False, True):
            begin = 124 + int(defer)
            for t, p in pad_visits(self.image, defer=defer):
                with self.subTest(visit=t, defer=defer):
                    self.assertEqual((p.byte(0x1FB4), p.byte(0x1F36)), (1, 0) if t < 148 else (5, 0x80))
                    self.assertEqual(p.byte(0x09E6), 0x81 if t < 124 else 0)
                    if t == 124:
                        self.assertLess(p.trace.index(0x2AF0E4), p.trace.index(0xD02D if defer else 0xD008))
                        self.assertEqual((p.word(FX + 10), p.byte(FX + 2)), (0x2C10 if defer else 0x10, 26))
                    if t == begin:
                        self.assertIn(0x03EAC3, p.trace)
                        self.assertNotIn(0x03EC5E, p.trace)
                        self.assertNotIn(0xD859, p.trace)
                        self.assertEqual((p.word(FX), p.word(FX + 5), p.word(FX + 8)), (0x101, 457, 912))
                        self.assertEqual((p.byte(FX + 17), p.byte(FX + 19), p.word(FX + 20)), (0x30, 1, 0xD728))
                    if begin < t <= begin + 17:
                        order = [0x03EC5E, 0x03EC68, 0x03EC6D, 0x08C673, 0xD859]
                        self.assertEqual([q for q in p.trace if q in order], order)
                        self.assertEqual((p.word(FX + 5), p.word(FX + 8)), (464 if t & 1 else 416, 927))
                        self.assertEqual((p.byte(FX + 4), p.byte(FX + 7)), (0x56, 0x78))
                        self.assertEqual(p.byte(FX + 14), 0x81)
                        self.assertEqual(bool(p.byte(FX + 15) & 0x80), t == begin + 17)
                    if t == begin + 18:
                        self.assertIn(0x03EC62, p.trace)
                        self.assertIn(0xDB5C, p.trace)
                        self.assertTrue({0x03EC68, 0x08C673, 0xD859}.isdisjoint(p.trace))
                        self.assertEqual((p.word(FX), p.word(FX + 2), p.word(FX + 14)), (0, 0, 0))
                        self.assertNotEqual(p.word(FX + 5), p.word(0x09DD))
                        self.assertEqual((p.word(FX + 20), p.byte(PAD + 16)), (0xD74F, 6 - int(defer)))
                    if t > begin + 18:
                        self.assertNotIn(0x03EAC3, p.trace)

    def test_full_small_pool_loses_only_the_pad_overlay(self):
        for t, p in pad_visits(self.image, full=True):
            if t == 124:
                self.assertEqual(p.trace.count(0xDA9C), 40)
                self.assertNotIn(0x2AF0EA, p.trace)
                self.assertEqual((p.byte(0x9E6), p.byte(PAD + 16)), (0, 24))
            self.assertNotIn(0x03EAC3, p.trace)
            self.assertEqual((p.byte(0x1FB4), p.byte(0x1F36)), (1, 0) if t < 148 else (5, 0x80))


    def test_action_1c_rejects_before_motion_and_displays_after_motion(self):
        # Explicit dispatch. No producer is assumed for the neighboring mode.
        cases = ((-65, 0, 0x400, 0), (-64, 0, 0x400, 0), (319, 0, 0, 0), (320, 0, -0x400, 0),
                 (0, -65, 0, -0x400), (0, -64, 0, -0x400), (0, 287, 0, 0), (0, 288, 0, 0x400),
                 (287, -16, 0x180, 0), (-33, 240, 0x180, 0x180), (0, 0, -0x180, 0x180),
                 (-1, -1, 0x180, -0x180), (0, 0, -0x8000, -0x8000), (319, 0, 0x180, 0))
        for x, y, vx, up in cases:
            with self.subTest(x=x, y=y, vx=vx, up=up):
                p = self.probe()
                p.put(FX, 0x101, 2)
                p.put(FX + 2, 0x1C)
                p.put(FX + 10, 16)
                p.put(FX + 15, 0x80)
                p.put(FX + 19, 7)
                p.put(FX + 26, vx & 0xFFFF, 2)
                p.put(FX + 28, up & 0xFFFF, 2)
                sx, sy = x * 256 + 0x90, y * 256 + 0x10
                p.put(FX + 4, sx & 0xFFFFFF, 3)
                p.put(FX + 7, sy & 0xFFFFFF, 3)
                p.run(0xD008, limit=2000)
                keep = -64 <= x < 320 and -64 <= y < 288
                order = [0x03EC7C, 0xD813] + ([0x08C673, 0xD9AF, 0xD859] if keep else [0xDB5C])
                observed = [q for q in p.trace if q in (0x03EC7C, 0xD813, 0x08C673, 0xD9AF, 0xD859, 0xDB5C)]
                self.assertEqual(observed, order)
                self.assertEqual((p.word(FX), p.byte(FX + 19)), (0x101, 6) if keep else (0, 7))
                if keep:
                    sx += vx
                    sy -= up
                self.assertEqual(p.word(FX + 4) | (p.byte(FX + 6) << 16), sx & 0xFFFFFF)
                self.assertEqual(p.word(FX + 7) | (p.byte(FX + 9) << 16), sy & 0xFFFFFF)
                visible = -32 <= sx // 256 < 288 and -16 <= sy // 256 < 240
                self.assertEqual(p.byte(FX + 14), 0x81 if keep and visible else 0)
                if x == 319 and vx:
                    p.run(0xD008, limit=2000)
                    self.assertEqual((p.word(FX), p.byte(FX + 19)), (0, 6))
