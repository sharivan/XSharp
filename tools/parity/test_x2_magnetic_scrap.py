"""X2 USA. Group $3B poses above X and the empty player contact path in both directions."""

import os
from pathlib import Path
import struct
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import M, X, Probe
from test_x2_slidame_contact import fork


def new_piece(image, pose, up, armored, x, y):
    d = 0x1318 if pose == 0 else 0x18B8
    p = Probe(image, d=d, db=6)
    left, right, top, bottom = struct.unpack("<4H", read(image, 0x06E9DA + 2 * 9, 8))
    assert left <= x < right
    for key, value in ((0x09D8, 1), (0x09E6, 0x81), (0x09FF, 16), (0x1FD0, 4 if armored else 0),
                       (0x1F53, 1 if up else 2), (d, 1), (d + 10, 0x0A if pose == 0 else 0x1A),
                       (d + 11, (0x80 if up else 0) | max(0, pose - 1))):
        p.put(key, value)
    for key, value in ((0x09DD, 3620), (0x09E0, 1640), (0x09F8, 0xA153), (0x09D6, 0xB0E0),
                       (0x1E5D, 3492), (0x1E60, top), (d + 5, x), (d + 8, y),
                       (d + 12, top), (d + 26, bottom)):
        p.put(key, value, 2)
    p.run(0x02D922 if pose == 0 else 0x04D859)
    return p


def step(p):
    p.p |= M | X
    for addr in range(0xE8, 0xEE):
        p.put(addr, 0)
    p.put(p.d + 14, p.byte(p.d + 14) & 0x7F)
    p.run(0x02D922 if p.d == 0x1318 else 0x04D8B0, limit=10000)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2MagneticScrap(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_full_columns_keep_player_hp_in_both_directions(self):
        for pose in (0, 1, 2):
            for up in (False, True):
                for armor in (False, True):
                    with self.subTest(pose=pose, up=up, armor=armor):
                        p = new_piece(self.image, pose, up, armor, 3620, 1744 if up else 1528)
                        d = p.d
                        self.assertEqual((0x3B, pose, 2 if pose == 0 else 4),
                                         (p.byte(d + 22), p.byte(d + 23) & 127, p.byte(d + 18)))
                        speed = 0 if up else -2 * ((384, 256, 512)[pose] + (p.word(0x09D6) & 63))
                        target = p.word(d + 30)
                        target -= (target >> 15) * 65536
                        y = p.word(d + 8) * 256
                        crossings = 0
                        for _ in range(400):
                            step(p)
                            speed += 8 if speed < target else -8
                            y -= speed
                            self.assertEqual((16, 0), (p.byte(0x09FF), p.byte(0x0A08)))
                            self.assertNotIn(0x08D752, p.trace)
                            if p.byte(d) == 0:
                                self.assertTrue(y // 256 < 1528 if up else y // 256 > 1744)
                                break
                            self.assertEqual((3620, y), (p.word(d + 5), p.word(d + 8) * 256 + p.byte(d + 7)))
                            self.assertEqual(int(pose == 0), p.trace.count(0x08D79A))
                            if 1632 <= y // 256 <= 1648:
                                crossings += 1
                        self.assertEqual(0, p.byte(d))
                        self.assertGreater(crossings, 0)

    def test_player_and_weapon_scans_are_independent(self):
        from test_x2_bank01_buster import SHOT, buster, visit
        b = buster(self.image, 0)
        visit(b)
        for up in (False, True):
            for armor in (False, True):
                with self.subTest(up=up, armor=armor):
                    p = new_piece(self.image, 0, up, armor, 3620, 1640)
                    d = p.d
                    self.assertEqual((0xDED4, 1, 1, 3), (p.word(d + 32), p.byte(d + 38),
                                                         p.byte(d + 39), p.byte(d + 40)))
                    step(p)
                    # This is a positive control, deliberately calling the player
                    # scan which the actual handler omits, at the same coordinates.
                    control = fork(p)
                    control.run(0x08D752)
                    self.assertEqual((15, 1), (control.byte(0x09FF) & 127, control.byte(0x0A08)))
                    for dx in (0, -32, 32):
                        q = fork(p)
                        for i in range(64):
                            q.put(SHOT + i, b.byte(SHOT + i))
                        q.put(SHOT + 5, q.word(d + 5) + dx, 2)
                        q.put(SHOT + 8, q.word(d + 8), 2)
                        step(q)
                        self.assertEqual((16, 0), (q.byte(0x09FF), q.byte(0x0A08)))
                        self.assertEqual(int(dx == 0), q.trace.count(0x08E0F0))
                        self.assertEqual(int(dx != 0), q.byte(d))

    def test_pararoid_scrap_runs_the_player_scan(self):
        # The neighboring projectile $06 shares row 3 but not the contact
        # routine. Start in open air with an identical player position.
        for armor in (False, True):
            for right in (False, True):
                p = new_piece(self.image, 0, True, armor, 3620, 1640)
                d = p.d
                for i in range(64):
                    p.put(d + i, 0)
                p.put(d, 1)
                p.put(d + 5, 3620 - (7 if right else -7), 2)
                p.put(d + 8, 1640, 2)
                p.put(d + 10, 6)
                p.put(d + 11, 0x40 if right else 0)
                p.put(0x1F53, 0)
                p.run(0x04CD09, limit=10000)
                self.assertEqual((16, 0), (p.byte(0x09FF), p.byte(0x0A08)))
                self.assertEqual((2, 3), (p.byte(d + 38), p.byte(d + 40)))
                p.run(0x04CD09, limit=10000)
                self.assertIn(0x08D752, p.trace)
                self.assertEqual((15 if armor else 14, 1), (p.byte(0x09FF) & 127, p.byte(0x0A08)))


if __name__ == "__main__":
    unittest.main()
