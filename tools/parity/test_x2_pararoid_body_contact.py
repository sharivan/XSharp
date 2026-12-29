"""X2 USA. S-38 changes the body's player and weapon responses together."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe

BODY = 0x0D18
PLAYER = 0x09D8


def body(image, flags, *, right=False, status=0x81, armored=False):
    p = Probe(image, d=BODY, db=6)
    for a, v in ((PLAYER, 1), (PLAYER + 14, 0x81), (PLAYER + 39, 16), (0x1FD0, 4 if armored else 0),
                 (BODY, 1), (BODY + 1, 2), (BODY + 10, 18), (BODY + 14, status),
                 (BODY + 15, flags), (BODY + 17, 0x42 if right else 2), (BODY + 38, 2), (BODY + 39, 36),
                 (BODY + 40, 3), (BODY + 51, 2)):
        p.put(a, v)
    for a, v in ((PLAYER + 32, 0xA153), (BODY + 5, 4034), (BODY + 8, 1966), (BODY + 32, 0xC320)):
        p.put(a, v, 2)
    # End before the animation install or the state handler's RTS.
    p.run(0x01C69B, stop={0x01C6BE, 0x01C6C2}, limit=50)
    return p


def touch(p, dx, dy):
    p.put(PLAYER + 5, 4034 + dx, 2)
    p.put(PLAYER + 8, 1966 + dy, 2)
    p.run(0x01C323, stop={0x01C347}, limit=4000)
    return p.byte(PLAYER + 39) & 127, 0x08D752 in p.trace, 0x08D79A in p.trace


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the approved X2 USA image")
class PararoidBodyContact(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_completion_flag_switches_box_damage_and_weapon_row(self):
        for flags in (0, 0x7F, 0x80, 0xFF):
            p = body(self.image, flags)
            fields = p.word(BODY + 32), p.byte(BODY + 38), p.byte(BODY + 40), p.byte(BODY + 51)
            if flags < 128:
                self.assertEqual((0xC320, 2, 3, 2), fields)
                self.assertEqual((16, False, False), touch(p, 0, 0))
            else:
                self.assertEqual((0xC33E, 4, 0, 0), fields)
                self.assertEqual((12, True, True), touch(p, 0, 0))
        p = body(self.image, 0x80)
        p.put(BODY + 1, 4)
        self.assertEqual((16, False, False), touch(p, 0, 0))
        # $08:D758 tests the whole prior submission byte. Clearing
        # only the high bit does not close the contact gate.
        self.assertEqual((16, True, True), touch(body(self.image, 0x80, status=0), 0, 0))
        self.assertEqual((12, True, True), touch(body(self.image, 0x80, status=1), 0, 0))

    def test_shell_bounds_and_body_armor(self):
        for armored in (False, True):
            for right in (False, True):
                cx, cy = (-9 if right else 9), -13
                for side in (-1, 1):
                    for gap in (-1, 0, 1):
                        for x, y in ((cx + side * (14 + gap), cy), (cx, cy + side * (39 + gap))):
                            with self.subTest(armored=armored, right=right, x=x, y=y):
                                p = body(self.image, 0x80, right=right, armored=armored)
                                hp = 16 if gap > 0 else 13 if armored else 12
                                self.assertEqual((hp, True, True), touch(p, x, y))


if __name__ == '__main__':
    unittest.main()
