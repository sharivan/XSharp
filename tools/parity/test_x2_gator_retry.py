"""Wheel Gator, one spare life, the submerged shot and a second door entry."""

from copy import deepcopy
import hashlib
import os
from pathlib import Path
import struct
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_crab_rematch import drain, play, run, start, world
from test_x2_gator_wave import ARENA, BODY, PLAYER, CameraTask, prefix


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class GatorRetry(unittest.TestCase):
    def test_submerged_shot_death_and_retry_from_one_spare(self):
        p, _ = prefix(load_game("X2"), lambda *_: None, 540)
        self.assertEqual((3867, 1473, 3840, 1280), world(p))
        self.assertEqual(3, p.byte(0x1FB4))
        # Vary just the spare count and current HP. No attack, contact,
        # timing, death signal or checkpoint is injected.
        p.put(0x1FB3, 1)
        p.put(0x09FF, 1)
        clocks = hashlib.sha256()
        motion = hashlib.sha256()
        dying = hashlib.sha256()
        for t in range(540, 1023):
            drain(p)
            p.put(0xA8, 0, 2)
            run(p, stop={0x999B})
            clocks.update(struct.pack("<4H", p.byte(0x09CC), p.word(0x09D6), p.word(0x1E9D), p.word(0x1EA0)))
            self.assertEqual(t > 831, 0x998A in p.trace, t)
            self.assertIn(0xCE8C, p.trace)
            self.assertEqual(t <= 831, 0x08CB42 in p.trace, t)
            self.assertEqual(t <= 831 or t >= 862, 0x03EA7B in p.trace, t)
            self.assertEqual(1 if t < 831 else 0, p.byte(0x09FF), t)
            self.assertEqual(4 if t < 831 else 6, p.byte(0xD2), t)
            self.assertEqual(3, p.byte(0x1FB4), t)
            self.assertEqual(1, p.byte(0x1FB3), t)
            self.assertEqual(0, p.byte(0x1F36), t)
            self.assertEqual(t == 1022, p.pc == 0x999B, t)
            xy = (p.word(PLAYER + 5), p.byte(PLAYER + 4), p.word(PLAYER + 8), p.byte(PLAYER + 7))
            if t <= 831:
                motion.update(struct.pack("<6H", *xy, p.word(BODY + 8), p.byte(0x09FF)))
            else:
                dying.update(struct.pack("<4H", *xy))
                self.assertEqual(12, p.byte(PLAYER + 2))
                self.assertEqual(2 if t < 862 else 4 if t < 1022 else 6, p.byte(PLAYER + 3))
                self.assertEqual(862 - t if t < 862 else 1022 - t, p.byte(PLAYER + 0x8B))
                self.assertEqual(t < 862, bool(p.byte(PLAYER + 0x0E) & 1))
                self.assertEqual(t == 1022, bool(p.byte(0x1F1C)))
                self.assertEqual(0x33, p.byte(PLAYER + 0x17) & 127)
            if t >= 831:
                self.assertEqual(240 - (t - 831), p.byte(0xD6))
            if t in (787, 830, 831, 861, 862):
                pos = {787: (4024, 1479), 830: (3884, 1460), 862: (3877, 1463)}.get(t, (3881, 1461))
                self.assertEqual((31, 12, *pos), (p.byte(0x1322), p.byte(0x1323),
                                                   p.word(0x131D), p.word(0x1320)), t)
        self.assertEqual("2c08b14edb0114945ca7e75b507a975c9eed515dcb2752b0e9e30db28ca5911a", motion.hexdigest())
        self.assertEqual("19e1d42116f861ce24edb0a8099fa20e6a1509af9a6d55994450299e486c576e", dying.hexdigest())
        self.assertEqual("03cf40cd39f7d3fe9024a2b48228c7b512e55a0c222d32fd988a6a2a53341e31", clocks.hexdigest())
        # The stopped section presents the transition through the scheduler.
        # Resume at the spare count read, preserving all gameplay records.
        none = deepcopy(p)
        none.put(0x1FB3, 0)
        run(none, 0x99AA)
        self.assertEqual((10, 0, 0), (none.byte(0xD1), none.byte(0xD2), none.byte(0x1FB3)))
        run(p, 0x99AA, stop={0x86CD}, limit=60000)
        self.assertEqual((4, 0, 0, 3), (p.byte(0xD1), p.byte(0xD2), p.byte(0x1FB3), p.byte(0x1FB4)))
        start(p)
        self.assertEqual((190, 60410), (p.byte(0x09CC), p.word(0x09D6)))
        self.assertEqual((3712, 1280, 3584, 1280), world(p))
        self.assertEqual((16, 0, 0, 0, 0, 0), (p.byte(0x09FF), p.byte(0x1F1C), p.byte(0x1F36),
                                                p.word(ARENA), p.word(BODY), p.byte(0x1F62)))
        display = CameraTask(p)
        retry = hashlib.sha256()
        for t in range(350):
            play(p, 0x100 if 20 <= t <= 97 else 0)
            if p.byte(0x80):
                display.advance()
            self.assertEqual(t in (1, 65), 0x08DF90 in p.trace, t)
            if t < 3:
                # The second stationary visit requests the pulse. $00:E104
                # consumes one count before the first eight-pixel step.
                self.assertEqual(((0, 0, 3584), (40, 128, 3584), (39, 0, 3586))[t],
                                 (p.byte(0x1E89), p.byte(0x1E94), p.word(0x1E5D)))
            if t >= 2:
                retry.update(struct.pack("<7H", p.byte(0x09CC), p.word(0x09D6), p.word(0x1E5D),
                                         p.word(0x1E60), p.word(0x1E9D), p.word(0x1EA0), p.byte(0x1E88) & 1))
            self.assertEqual(t == 97, 0x01E01D in p.trace, t)
            self.assertEqual(t == 349, 0x03B691 in p.trace, t)
        self.assertEqual("4c5f1d2b19330e97efbf5aecc1081fa01d8a202db634036eed72f3d2c8a22267", retry.hexdigest())
        self.assertEqual((3867, 1469, 3840, 1280), world(p))
        self.assertEqual((3, 16, 0, 128), (p.byte(0x1FB4), p.byte(0x09FF), p.byte(0x1F36), p.byte(0x1F62)))


if __name__ == "__main__":
    unittest.main()
