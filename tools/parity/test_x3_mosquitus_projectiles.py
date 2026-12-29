"""Doppler II $5B projectile requests through the complete $1318 pool.

The body and the player are stationary inputs. The child and selector
clocks run in the USA program. No emulator, audio device or game data is
written. Aggregate digests are shared with MosquitusControlShotTests.cs.
"""
from hashlib import sha256
import os
import unittest

import annotated_routines as asm
from test_x3_miniboss_defeat import BODY, scene


SHOT = 0x1318


def setup(image, mode, right=False, full=False):
    p = scene(image, 0x5B)
    for address, value in (
        (BODY + 1, 2), (BODY + 0x11, 0x69 if right else 0x29),
        (BODY + 0x16, 0x82), (BODY + 0x17, 0x80),
        (0x7FCD94, 8), (0x7FCD95, 3), (0x7FCD96, 5),
        (0x1F54, 2), (0x1F55, 10),
    ):
        p.put(address, value)
    for address, value in (
        (BODY + 5, 2687), (BODY + 8, 1856), (BODY + 0x20, 0xED48),
        (0x09DD, 2800 if right else 2588), (0x09E0, 1916),
    ):
        p.put(address, value, 2)
    if full:
        for slot in range(SHOT, SHOT + 8 * 64, 64):
            p.put(slot + 1, 2)
    p.db = 6
    p.d = BODY
    p.run({0: 0x08997F, 2: 0x0899C7, 4: 0x0899DA, 6: 0x0899EC}[mode])
    return p


def sweep(p, visit):
    p.put(0x09CB, visit)
    p.put(0x09CC, visit)
    p.put(0x0A43, 0)
    p.d = 0
    p.run(0x00DC59, limit=10000)


def shot_bytes(p, mode):
    # $17 bit 7 signals a pending image. The pose is in bits 0 through 6.
    indices = [1, 3 if mode == 0 else 2, *range(4, 10), 15, 19, 20, 21, 23]
    indices += [26, 27, 28, 29, 58, 60] if mode == 0 else [58, 54]
    return bytes(p.byte(SHOT + i) & (127 if i == 23 else 255) for i in indices)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class MosquitusProjectiles(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_full_pool_leaves_shared_delays_and_cells_untouched(self):
        for mode in (0, 2, 4, 6):
            p = setup(self.image, mode, full=True)
            self.assertEqual([p.word(SHOT + i * 64) for i in range(8)], [0x0200] * 8)
            self.assertEqual((p.byte(0x7FCD94), p.byte(0x7FCD95)), (8, 3))

    def test_wall_and_floor_steer_toward_the_owner_before_returning(self):
        for right, turn, done, expected in (
            (False, 38, 58, "F214CBC7B777FA888AE1FD4DCCA8265B8B7000C203A5E8DCDC1C261CFDD60C0D"),
            (True, 73, 128, "14C1DFC55577E954B564CA76A8A580243133E23244FF6FE7949DEAA160724A1A"),
        ):
            p = setup(self.image, 0, right)
            digest = sha256()
            for t in range(1, done + 1):
                sweep(p, t)
                digest.update(shot_bytes(p, 0))
                self.assertEqual(p.byte(SHOT + 3), 2 if t >= turn else 0)
                self.assertEqual(p.byte(BODY + 0x36), 128 if t == done else 0)
            self.assertEqual(digest.hexdigest().upper(), expected)
            self.assertEqual(p.word(SHOT), 0x0441)
            sweep(p, done + 1)
            self.assertEqual(p.word(SHOT), 0)

    def test_floor_programs_have_distinct_restore_and_secondary_clocks(self):
        for mode, done, expected in (
            (2, 511, "119E4CCE634E6BE280BD6E2E480BD83BB89CAB5F181D71D45F7E18F6FA448C77"),
            (4, 2111, "42DE307D15777B3597748C6A2C2B46F9603DA336EE3B4B6EDB1D663119831717"),
            (6, 410, "CE818EF01AD6846523121D0B80F721EC8C712D900EB57588649137C274A4892A"),
        ):
            with self.subTest(mode=mode):
                p = setup(self.image, mode)
                digest = sha256()
                launches = []
                for t in range(1, done + 1):
                    sweep(p, t)
                    digest.update(shot_bytes(p, mode))
                    if 0x08B5A0 in p.trace:
                        launches.append(t)
                        self.assertEqual(p.trace.count(0x08B5A0), 4)
                    if mode == 4 and t == 2000:
                        self.assertEqual(digest.hexdigest().upper(),
                                         "24AA4BA785766FCE9B200060D0AD77A3DE4D886E35C766BD74F2EC1FFE05185F")
                self.assertEqual(launches, [146, 402] if mode == 6 else [])
                self.assertEqual(digest.hexdigest().upper(), expected)
                self.assertEqual(p.byte(0x7FCDA5), 1 if mode == 4 else 3)
                self.assertEqual(p.word(SHOT), 0x0441)
                sweep(p, done + 1)
                self.assertEqual(p.word(SHOT), 0)


if __name__ == "__main__":
    unittest.main()
