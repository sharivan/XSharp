"""X3 USA $03:AD26..AEDF. Controlled rescue after both linked actors retire.

The ordinary player remains active. A fraction on each coordinate and
nonmaximal HP distinguish the integer swap from the later refill. Grant
the text job on each gameplay visit, like test_x3_intro_identity.
"""

from hashlib import sha256
import os
from struct import pack
import unittest

from test_x3_intro_return import lead, PLAYER, FIXED, load_game
from test_x3_intro_identity import run_job, drain


OWNER = 0x1578


def released(image):
    p = lead(image)
    for field in (0x1E5D, 0x1E7A, 0x1E66, 0x1E68, 0x1E6E, 0x1E70):
        p.put(field, 6144, 2)
    for offset, value in ((5, 6204), (8, 679), (0x22, 6204), (0x24, 679), (0x20, 0xB40E)):
        p.put(PLAYER + offset, value, 2)
    for field, value in ((PLAYER + 4, 217), (PLAYER + 7, 97), (PLAYER + 0x67, 3),
                         (PLAYER + 0x27, 11), (0x1F18, 13), (0x1F5F, 1)):
        p.put(field, value)
    for slot in range(0x1518, 0x1818, 48):
        if slot != OWNER:
            p.put(slot, 0)
    p.d = OWNER
    p.run(0x03BB98)
    p.put(OWNER + 2, 2)
    p.run(0x03BB98)
    p.put(OWNER + 2, 14)
    p.put(OWNER + 0x29, 0x0D58, 2)
    p.put(OWNER + 0x26, 5)
    p.put(FIXED + 4, 18)
    p.put(FIXED + 7, 199)
    p.d = FIXED
    p.run(0x03AD26)
    for _ in range(9):
        p.run(0x03AD60)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Private X3 USA image required")
class MacRescue(unittest.TestCase):
    def test_approach_swap_dialogue_and_airborne_departure(self):
        p = released(load_game("X3"))
        fingerprint = sha256()
        jobs = []
        tick = 0

        def position(base):
            return (p.word(base + 5), p.byte(base + 4), p.word(base + 8), p.byte(base + 7))

        def visit():
            nonlocal tick
            drain(p, tick)
            p.run(0x00D957, stop=(0x0084BC,), limit=24000)
            self.assertEqual(p.pc, 0x0084BC if tick == 409 else 0x00DA3A)
            self.assertEqual(p.byte(PLAYER + 0xB6), 2 if tick < 30 else 0)
            self.assertEqual((p.byte(0x1FD2), p.byte(PLAYER + 0x27)),
                             (28, 11) if tick < 409 else (16, 16))
            if tick == 0:
                self.assertEqual((p.byte(OWNER + 2), p.byte(FIXED + 2)), (16, 4))
            elif tick == 16:
                self.assertEqual((p.byte(PLAYER + 3), position(PLAYER)), (8, (6223, 241, 679, 97)))
            elif tick == 28:
                self.assertEqual((p.byte(FIXED + 2), position(FIXED)), (8, (6272, 18, 687, 199)))
            elif tick == 30:
                self.assertIn(0x03ADD3, p.trace)
                self.assertIn(0x02F9F5, p.trace)
                self.assertNotIn(0x02F9FA, p.trace)
                self.assertEqual((p.byte(0x1822), p.byte(0x181A)), (0x2A, 0))
                self.assertEqual(position(PLAYER), (6272, 241, 687, 97))
                self.assertEqual(position(FIXED), (6223, 18, 679, 199))
            elif tick == 31:
                self.assertIn(0x02F9FA, p.trace)
                self.assertEqual(p.byte(0x181A), 2)
            elif tick == 389:
                self.assertEqual((p.byte(FIXED + 2), p.word(FIXED + 28)), (16, 0x0AA6))
            elif tick == 409:
                self.assertIn(0x03AEC2, p.trace)
                self.assertEqual(position(FIXED), (6223, 18, 466, 207))
                self.assertEqual(p.byte(FIXED), 0)
            fingerprint.update(pack("<8H5B", *position(PLAYER), *position(FIXED),
                                    p.byte(FIXED + 2), p.byte(FIXED + 0x16),
                                    p.byte(FIXED + 0x17) & 127, p.byte(FIXED + 15), p.byte(FIXED + 19)))
            tick += 1

        while tick < 410:
            visit()
            for slot in (16, 32, 48):
                if p.byte(0x30 + slot):
                    start, target = tick - 1, p.word(0x32 + slot)
                    job = run_job(p, slot, visit)
                    jobs.append((slot, start, target, tick - 1, job.admissions))
        self.assertEqual(jobs, [(48, 122, 0xE624, 330, 209)])
        self.assertEqual(fingerprint.hexdigest(),
                         "8652aae0c3cc643e70fd2481f0446c3341565860cf3d1a65136e84b1fb97e62c")


if __name__ == "__main__":
    unittest.main()
