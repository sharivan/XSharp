"""X3 USA. Controlled Zero approach through the two loader jobs to Mac's release of control.

t=0 is the first gameplay visit after injecting the approach coordinates,
the retained type of the inactive fixed record and the post-handoff fields.
The 374 visits exclude boot, doors before this room, combat and the rescue.
Each scheduler grant is available immediately after the scene, with the
producer drawing a new gameplay visit between grants. This is a CPU clock.
"""
import os
import unittest

from annotated_routines import load_game
from test_x3_bank01_pickups import foreground
from test_x3_bank03_successors import setup_jobs, geometry
from test_x3_intro_identity import run_job
from test_x3_stage01_checkpoint import scene


PLAYER = 0x09D8
FIXED = 0x0CC8


def lead(image):
    """Admit the original stage 00 records by crossing two camera columns."""
    p = foreground(image, 0, 0)
    setup_jobs(p)
    p.run(0x00DD75, limit=50000)
    for col in (5856, 5888):
        for a, v in ((0x1E5D, col), (0x1E7A, col - 1), (0x1E60, 512), (0x1E7C, 512)):
            p.put(a, v, 2)
        p.run(0x00DE3A, limit=5500)
    for a in (0x1E5D, 0x1E7A, 0x1E66, 0x1E68, 0x1E6E, 0x1E70):
        p.put(a, 5888, 2)
    for a in (0x1E60, 0x1E7C, 0x1E6A, 0x1E6C, 0x1E78, 0x1E7E):
        p.put(a, 512, 2)
    for a, v in ((0x09DD, 6096), (0x09E0, 679), (0x09FA, 6096), (0x09FC, 679),
                 (0x09D6, 0x8A95), (0x09F8, 0xB404), (0x0A37, 0xFA80), (0x7EFFC0, 0x8040),
                 (0xD0, 0x0402), (0xD2, 4)):
        p.put(a, v, 2)
    for a, v in ((0x1F18, 4), (0x1F22, 4), (0x1FFF, 2), (0x0A8E, 2), (0x0CD2, 1),
                 (0x0A03, 4), (0x7EFFC2, 0x20), (0x1FB5, 1), (0x1FB2, 1), (0x1FD2, 28),
                 (0x09FF, 28), (0x09D8, 1), (0x09D9, 2), (0x09F6, 64)):
        p.put(a, v)
    p.d = PLAYER
    p.run(0x04A63C)
    p.a = 0x50
    p.run(0x04B8F4)
    p.d = 0
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class IntroReturn(unittest.TestCase):
    def test_approach_and_linked_pair(self):
        p = lead(load_game("X3"))
        t = 0
        jobs = []

        def visit():
            nonlocal t
            p.d = 0
            p.put(0xA8, 256 if t < 259 else 0, 2)
            scene(p, t)
            p.put(0x1F38, 0)
            if t == 18:
                self.assertLess(p.trace.index(0x01E0F1), p.trace.index(0x03BBDC))
                self.assertEqual((p.byte(0x1F28), p.byte(0x157A), p.word(FIXED)), (1, 2, 0))
            if t == 19:
                self.assertIn(0x03BC17, p.trace)
                self.assertEqual((p.word(FIXED), p.byte(FIXED + 2), geometry(p, FIXED)),
                                 (0x04FF, 0, (6272, 592)))
            if t == 20:
                self.assertIn(0x03AD26, p.trace)
                self.assertEqual(p.byte(FIXED + 2), 2)
            if t in (71, 176):
                self.assertEqual(p.word(0x1E5D), 5890 if t == 71 else 6144)
            if t == 258:
                self.assertIn(0x39C030, p.trace)
                self.assertEqual((p.byte(0x1F28), p.byte(0x157A), p.byte(0x1F18)), (0, 6, 5))
            if t == 259:
                self.assertIn(0x03BC6D, p.trace)
                self.assertEqual((p.byte(0x157A), p.byte(0x40)), (8, 2))
            if t == 261:
                self.assertEqual((p.byte(0x157A), p.byte(0x159E), p.byte(0x1F18)), (10, 5, 13))
            if t in (267, 326):
                self.assertEqual((p.byte(0x157A), p.byte(0x40), p.word(0x0D22)), (12, 0, 0))
            if t == 327:
                self.assertIn(0x03BCBE, p.trace)
                self.assertEqual((p.word(0x0D22), geometry(p, 0x0D18), p.byte(0x0D3F)),
                                 (0x0162, (6320, 592), 32))
                self.assertEqual((p.word(0x0D62), geometry(p, 0x0D58), p.byte(0x0D7F),
                                  p.word(0x0D64)), (0x014C, (6272, 560), 5, 0x0D18))
            if t == 372:
                self.assertLess(p.trace.index(0x08B9AF), p.trace.index(0x04D130))
                self.assertEqual((geometry(p, 0x0D18), p.word(0x09DA)), ((6320, 671), 0x0018))
            if t == 373:
                self.assertEqual((p.word(0x09DA), p.byte(0x1FFF)), (0x0200, 2))
            t += 1

        while t < 374:
            visit()
            for slot in (0x10, 0x20, 0x30):
                if p.byte(0x30 + slot):
                    start, target = t - 1, p.word(0x32 + slot)
                    job = run_job(p, slot, visit)
                    jobs.append((slot, start, target, t - 1, job.admissions))
        self.assertEqual(jobs, [(16, 258, 0xB1FC, 260, 3), (16, 261, 0xB1FC, 266, 6)])


if __name__ == "__main__":
    unittest.main()
