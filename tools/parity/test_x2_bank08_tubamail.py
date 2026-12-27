"""X2 USA $58 defeat, linked jet and detached smoke on synthetic slots."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe


BODY = 0x0D18
SMALL = 0x1818
DRAW = 0x00D859


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank08Tubamail(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def falling(self, sign, material=0):
        p = Probe(self.image, db=6, d=BODY)
        for off, value in ((0, 1), (1, 6), (10, 0x58), (0x10, 64 if sign > 0 else 0),
                           (0x11, 68 if sign > 0 else 4), (0x2F, 1), (0x33, 14)):
            p.put(BODY + off, value)
        for off, value in ((5, 100), (8, 300), (0x1C, -512), (0x20, 0xD905)):
            p.put(BODY + off, value, 2)
        # All map IDs default to zero, as in the terrain service probe.
        p.put(0x09C2, 0x7EB000, 3)
        p.put(0x7EB000, material)
        return p

    def step(self, p, tick):
        p.d = BODY
        p.put(0x09CC, tick)
        p.put(BODY + 0x22, p.word(BODY + 5), 2)
        p.put(BODY + 0x24, p.word(BODY + 8), 2)
        commands = []
        p.run(0x08FA04, stop={DRAW}, hooks={0x00851E: lambda c: commands.append(c.a & 255)}, limit=6000)
        self.assertEqual(p.pc, DRAW)
        return commands

    def test_setup_twenty_movements_double_terminal_command_and_final_smoke(self):
        for sign in (-1, 1):
            p = self.falling(sign)
            x, y = 100 * 256, 300 * 256
            for visit in range(21):
                commands = self.step(p, visit)
                self.assertEqual(commands, [35] * ((visit % 4 == 0) + (visit == 20)))
                self.assertEqual(p.trace.count(0x08CD5E), 0 < visit < 20)
                self.assertEqual(p.trace.count(0x08CB42), 1 + (visit == 20))
                self.assertEqual(p.trace.count(0x00DA97), 1 + (visit == 20))
                if visit == 20:
                    self.assertLess(p.trace.index(0x08E0F0), p.trace.index(0x08DFF5))
                    self.assertLess(p.trace.index(0x08DFF5), p.trace.index(0x08FAA6))
                self.assertEqual(p.byte(BODY + 1), 4 if visit == 20 else 6)
                self.assertEqual(p.byte(BODY + 2), 4 if visit >= 12 else 2)
                self.assertEqual(p.byte(BODY + 0x34), 20 - visit)
                self.assertEqual(p.byte(BODY + 17) & 14, 0 if visit & 2 else 14)
                if visit:
                    x += sign * min(0x480, 448 + 64 * visit)
                    y += 8 * visit
                self.assertEqual((p.word(BODY+5)*256 + p.byte(BODY+4), p.word(BODY+8)*256 + p.byte(BODY+7)), (x, y))
                effect = SMALL + 32 * (visit + (visit == 20))
                self.assertEqual((p.byte(effect+10), p.byte(effect+11), p.byte(effect+2)), (16, 20, 16))
                self.assertEqual((p.word(effect+5), p.word(effect+8)), (x // 256, y // 256 + 4))
                self.assertEqual((p.word(effect+26), p.word(effect+28)), (-256 * sign & 65535, 128))

    def test_full_pool_avoids_the_trail_draw_and_terrain_retains_the_fraction(self):
        for sign in (-1, 1):
            p = self.falling(sign, 0x3B)
            for effect in range(SMALL, 0x1D18, 32):
                p.put(effect, 1)
            self.assertEqual(self.step(p, 0), [35])
            self.assertNotIn(0x08CB42, p.trace)
            self.assertEqual(self.step(p, 1), [35])
            self.assertEqual(p.trace.count(0x08CB42), 1)
            self.assertEqual(p.byte(BODY + 1), 4)
            self.assertEqual(p.byte(BODY + 0x2B), 6 if sign < 0 else 5)
            self.assertEqual(p.word(BODY + 5), 107 if sign < 0 else 100)
            self.assertEqual((p.word(BODY + 8), p.byte(BODY + 7)), (296, 8))

    def test_jet_stops_before_parent_read_and_smoke_finishes_after_the_marker(self):
        p = self.falling(1)
        p.a = 0x25
        p.run(0x03A569)
        p.d = SMALL
        for visit in range(8):
            p.run(0x03EAC3, stop={DRAW})
            self.assertEqual(p.byte(SMALL + 23) & 127, 5 + visit // 2 % 3)
            self.assertEqual((p.byte(SMALL + 1), p.byte(SMALL + 2), p.byte(SMALL + 11)), (1, 22, 0))
            self.assertEqual(p.pc == DRAW, visit != 0)
        self.step(p, 0)
        self.assertEqual(p.byte(SMALL + 3), 1)
        p.d = SMALL
        p.run(0x03EAC3)
        self.assertNotIn(0x03EC29, p.trace)
        self.assertEqual(p.byte(SMALL), 0)
        p.d = small = SMALL + 32
        for visit in range(25):
            p.run(0x03EAC3, stop={DRAW})
            self.assertEqual(p.pc == DRAW, visit != 0)
            self.assertEqual((p.word(small + 5), p.word(small + 8) * 256 + p.byte(small + 7)),
                             (100 - visit, 304 * 256 - visit * 128))
        self.assertEqual((p.byte(small + 23) & 127, p.byte(small + 15)), (31, 128))
        p.run(0x03EAC3)
        self.assertEqual(p.byte(small), 0)
