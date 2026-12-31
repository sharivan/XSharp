"""X2 USA Disk Boy. Direct action and projectile clocks for both facings."""
import os
import unittest
from hashlib import sha256
from struct import pack

from annotated_routines import load_game
from test_x2_airborne_search import PLAYER, clocks
from test_x2_disk_boy_ascent import BODY, SHIELD, reset
from test_x2_disk_boy_guard import pair, visit

DISK = 0x1318
FLIGHT = (0, 2, 4, 5, 6, 7, 8, 9, 14, 15, 19, 20, 21, 23, 26, 27, 28, 29, 30, 31, 57, 58)


def handler(cpu, direct, pc):
    cpu.trace.clear()
    cpu.d = direct
    cpu.run(pc, limit=5500)
    return 62 + sum(clocks(cpu)) + 42


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Supply the X2 USA image")
class DiskBoyThrow(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def choose(self, x, band, waiting):
        initial = (578 if x < 720 else 862) if waiting else x
        p = pair(self.image, player_x=initial)
        visit(p)
        if waiting:
            visit(p)
            p.put(BODY+53, 1)
        reset(p)
        p.put(PLAYER+5, x, 2)
        p.put(0x1F1E, int(band == 1))
        p.put(0x0A07, 8 if band == 2 else 0)
        p.put(0x09D6, (0, 0x550B, 0x5504, 0x5501)[band], 2)
        work = handler(p, BODY, 0x058C1F)
        self.assertEqual((p.word(BODY+2), p.byte(BODY+52), p.byte(BODY+55)), (0x0204, band, 0))
        self.assertEqual(p.trace.count(0x08CB42), 1)
        return p, work

    def test_fresh_and_expired_guards_hide_the_shield(self):
        for band, left, right, late_left, late_right in (
            (1, 5112, 5080, 9866, 9920),
            (2, 5204, 5172, 9958, 10012),
            (3, 5194, 5162, 9948, 10002),
        ):
            for waiting in (False, True):
                for x in (593, 847):
                    with self.subTest(band=band, waiting=waiting, x=x):
                        p, work = self.choose(x, band, waiting)
                        expected = (late_left, late_right) if waiting else (left, right)
                        self.assertEqual(expected[x > 720], work)
                        self.assertEqual(handler(p, SHIELD, 0x058E83), 798)
                        self.assertEqual((p.byte(0xE9), p.byte(0xEA)), (0, 1))

    def release(self, x, occupied):
        p, _ = self.choose(x, 3, True)
        for step in range(1, 28):
            reset(p)
            if step == 27:
                for i in range(occupied):
                    p.put(DISK+64*i+1, 2)
            work = handler(p, BODY, 0x058C1F)
            self.assertEqual(p.trace.count(0x00851E), int(step == 27))
        self.assertLess(p.trace.index(0x00851E), p.trace.index(0x00DB1C))
        return p, work

    def test_throw_cue_precedes_pool_exhaustion(self):
        for occupied, expected in ((0, 9432), (1, 9606), (7, 10650), (8, 10224)):
            p, work = self.release(593, occupied)
            self.assertEqual(work, expected)
            self.assertEqual(p.byte(BODY+56), int(occupied < 8))
            if occupied < 8:
                slot = DISK + 64*occupied
                self.assertEqual((p.word(slot), p.byte(slot+10), p.word(slot+55)), (1, 0x20, BODY))

    def test_aim_branches(self):
        for dx, dy, expected in (
            (0, 0, 1286), (0, -64, 1286), (0, 64, 1416), (-64, 0, 1638), (64, 0, 1508),
            (16, -64, 1526), (32, -64, 1766), (48, -64, 2006), (64, -64, 2154),
            (64, 64, 2284), (-64, -64, 2284), (-64, 64, 2414),
        ):
            with self.subTest(dx=dx, dy=dy):
                p = pair(self.image, player_x=720+dx)
                p.put(PLAYER+8, 896+dy, 2)
                reset(p)
                p.d = BODY
                p.run(0x08DD6A)
                self.assertEqual(sum(clocks(p)), expected)

    def test_both_flights_including_blinks_and_expiration(self):
        for x, expected in (
            (593, "c01c542c77810c1e9bd4881825afd587c478cf445d85a544a5ae88a1b4f407df"),
            (847, "362b0e0b1175fbc5e542ec7672bda5897aa4d268e9298d9a65069fd2285fe8f4"),
        ):
            p, _ = self.release(x, 0)
            p.put(PLAYER+8, 800, 2)
            trace = sha256()
            for n in range(1, 102):
                reset(p)
                p.put(0x1E5D, 610 if n == 1 else p.word(DISK+5)-124, 2)
                p.put(0x09CC, n)
                # The scheduler clears the prior draw bit, preserving contact.
                p.put(DISK+14, p.byte(DISK+14) & 1)
                work = handler(p, DISK, 0x058FFB)
                trace.update(pack("<H", work))
                trace.update(bytes(p.byte(DISK+i) for i in FLIGHT))
            self.assertEqual(p.byte(BODY+56), 0)
            self.assertEqual(trace.hexdigest(), expected)


if __name__ == "__main__":
    unittest.main()
