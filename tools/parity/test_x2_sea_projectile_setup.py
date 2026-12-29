"""X2 USA. The two Sea Canthller projectiles spend one dispatch on setup."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe


def prepare(image, slot, projectile, subtype, position, speed):
    p = Probe(image, d=slot, db=6)
    parent = 0x0DD8
    for offset, value in ((0, 1), (4, position[0]), (7, position[1]), (10, projectile), (11, subtype), (14, 0x80)):
        p.put(slot + offset, value)
    for offset, value in ((5, 120), (8, 96), (26, speed[0]), (28, speed[1]), (0x37, parent)):
        p.put(slot + offset, value & 0xFFFF, 2)
    p.put(parent + 26, 123, 2)
    p.put(parent + 28, 31, 2)
    return p


def motion(p, slot):
    return (p.word(slot + 5) * 256 + p.byte(slot + 4), p.word(slot + 8) * 256 + p.byte(slot + 7),
            p.word(slot + 26), p.word(slot + 28))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the local X2 USA image")
class SeaProjectileSetup(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_scanner_returns_without_movement_contacts_or_submission(self):
        for slot, fx, fy, vx, up in ((0x1318, 0, 0, 0, 0), (0x1358, 188, 163, 166, 482),
                                       (0x14D8, 223, 179, -111, -452)):
            for projectile, subtype in ((0x12, 0), (0x13, 0), (0x13, 1), (0x13, 2)):
                with self.subTest(slot=slot, projectile=projectile, subtype=subtype):
                    turret = projectile == 0x13
                    p = prepare(self.image, slot, projectile, subtype, (fx, fy), (vx, up))
                    p.run(0x00D1AA)
                    self.assertEqual(0x00FAFB if turret else 0x00FAF6, p.pc)
                    self.assertIn(0x03DE08 if turret else 0x01D0C4, p.trace)
                    self.assertFalse(set(p.trace).intersection({0x00D813, 0x08CB5C, 0x08D752, 0x08D79A, 0x00D859}))
                    self.assertEqual((2, 0, 4), tuple(p.byte(slot + i) for i in (1, 14, 18)))
                    self.assertEqual((120, 96), (p.word(slot + 34), p.word(slot + 36)))
                    self.assertEqual(29 if turret else 16, p.byte(slot + 23) & 127)
                    self.assertEqual((1, 2, 3) if turret else (4, 3, 3), tuple(p.byte(slot + i) for i in (38, 39, 40)))
                    expected = (vx & 0xFFFF, up & 0xFFFF) if turret else (123, 31)
                    self.assertEqual((120 * 256 + fx, 96 * 256 + fy, *expected), motion(p, slot))

    def test_first_range_check_precedes_lifetime_and_bubble_drag(self):
        slot = 0x1318
        for projectile in (0x12, 0x13):
            for x, accepted in ((-65, False), (-64, True), (0, True), (319, True), (320, False)):
                with self.subTest(projectile=projectile, x=x):
                    p = prepare(self.image, slot, projectile, 0, (223, 179), (166, 482))
                    p.put(slot + 5, 500 + x, 2)
                    p.put(0x1E5D, 500, 2)
                    p.run(0x00D1AA)
                    before = motion(p, slot)
                    if projectile == 0x13:
                        self.assertEqual(180, p.byte(slot + 61))
                    p.run(0x00D1AA, stop={0x08CB5C})
                    self.assertEqual(accepted, p.pc == 0x08CB5C)
                    self.assertEqual(2 if accepted else 4, p.byte(slot + 1))
                    if projectile == 0x13:
                        self.assertEqual(179 if accepted else 180, p.byte(slot + 61))
                    expected = (before[0] + 115, before[1] - 27, 0, 27) if accepted and projectile == 0x12 else before
                    self.assertEqual(expected, motion(p, slot))


if __name__ == "__main__":
    unittest.main()
