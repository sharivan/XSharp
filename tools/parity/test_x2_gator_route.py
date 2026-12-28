"""X2 US, Wheel Gator with starting equipment. Only the controller changes."""

import hashlib
import os
from pathlib import Path
import struct
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from test_x2_gator_wave import BODY, PLAYER, load_game, play, prefix


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class GatorRoute(unittest.TestCase):
    def test_two_recoils_capture_and_first_volley(self):
        self.check_route(False,
                         "38d49288e158fc25e0a49ba7b1e678de377a4ccfbf24168105c43029ca80f9df",
                         "ce0ebc9d88c27c8647c00886b3f49eb2f210a664dadab1dcee5adbc79d97043c")

    def test_walk_and_charge_after_escaping(self):
        self.check_route(True,
                         "8d4ca366acc19a2a65ad90dd6ce7d6b97561a1d2a1e237385f7105204ff56ce7",
                         "627bab658a0f0c4355edf1f2d11a157ec740846750bc42433bddd833f3163506")

    def check_route(self, fire, expected_motion, expected_speeds):
        approach = hashlib.sha256()

        def observe(t, p, _):
            if t < 3:
                return
            dx, dy = p.word(PLAYER + 26), p.word(PLAYER + 28)
            if t == 24:
                self.assertIn(0x08B9BA, p.trace)
                self.assertEqual((0, 0xF800), (dx, dy))
            if 291 <= t <= 293:
                self.assertLess(p.trace.index(0x00D9CC), p.trace.index(0x08A78A))
                self.assertEqual(dy, 0xFA80)
            if t == 349:
                self.assertIn(0x01E150, p.trace)
                self.assertEqual((376, 0xFA80), (dx, dy))
            approach.update(struct.pack("<HH", dx, dy))

        p, _ = prefix(load_game("X2"), observe, 540)
        self.assertEqual("fefc51e177552212112c8f90e12fd9102f059861cc70aeb2efce1724d3460307", approach.hexdigest())
        motion, speeds = hashlib.sha256(), hashlib.sha256()

        def position(slot, axis):
            return p.word(slot + axis) * 256 + p.byte(slot + axis - 1)

        for t in range(539, 1851):
            if t > 539:
                edge = (0x200 if t & 1 else 0x100) if 1226 <= t <= 1261 else 0
                if fire and 1288 <= t <= 1290:
                    edge |= 0x100
                if fire and 1290 <= t <= 1432:
                    edge |= 0x4000
                play(p, edge)
            self.assertEqual(p.byte(0xD2), 4, t)
            self.assertEqual(bool(p.byte(0x1F54)), 1135 <= t <= 1275, t)
            self.assertEqual(p.byte(0x09FF), 16 if t < 831 else 14 if t < 1744 else 12, t)
            self.assertEqual(p.byte(BODY + 39), 30 if fire and t >= 1445 else 32, t)
            if fire and 1289 <= t <= 1290:
                self.assertIn(0x00D9EA, p.trace)
                self.assertEqual((2, 2, 4, 256), (p.byte(PLAYER + 2), p.byte(PLAYER + 3),
                                                  p.byte(PLAYER + 94), p.word(PLAYER + 26)), t)
            if t in (831, 1744):
                self.assertEqual((0, 0), (p.word(PLAYER + 26), p.word(PLAYER + 28)))
            if t in (832, 1745):
                self.assertIn(0x08BE8C, p.trace)
                self.assertEqual((0xFF76, 512), (p.word(PLAYER + 26), p.word(PLAYER + 28)))
            if t in (833, 1746):
                self.assertLess(p.trace.index(0x089A69), p.trace.index(0x00D928))
                self.assertEqual(p.word(PLAYER + 28), 0xFFC0)
            if 1280 <= t <= 1283:
                self.assertEqual(p.word(PLAYER + 28), 0xFF40)
                self.assertNotIn(0x00D9CC, p.trace)
            if t == 843:
                self.assertLess(p.trace.index(0x00D9B6), p.trace.index(0x08CF94))
                self.assertEqual((3862, 242, 0xFF76),
                                 (p.word(PLAYER + 5), p.byte(PLAYER + 4), p.word(PLAYER + 26)))
            if t == 1135:
                self.assertLess(p.trace.index(0x03C0A9), p.trace.index(0x03C0B2))
            if 1135 <= t <= 1276:
                self.assertEqual((62, 192), (p.byte(PLAYER + 4), p.byte(PLAYER + 7)), t)
            if t == 1276:
                self.assertIn(0x03BBC7, p.trace)
            motion.update(struct.pack("<HHIIHIIHHHHHH",
                                      p.byte(0x09CC), p.word(0x09D6), position(PLAYER, 5), position(PLAYER, 8),
                                      p.byte(PLAYER + 39), position(BODY, 5), position(BODY, 8), p.byte(BODY + 39),
                                      p.byte(BODY + 23) & 127, p.byte(0x1F54), p.word(0x1E9D),
                                      p.word(BODY + 26), p.word(BODY + 28)))
            speeds.update(struct.pack("<HH", p.word(PLAYER + 26), p.word(PLAYER + 28)))
        self.assertEqual(expected_motion, motion.hexdigest())
        self.assertEqual(expected_speeds, speeds.hexdigest())


if __name__ == "__main__":
    unittest.main()
