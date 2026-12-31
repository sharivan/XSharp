"""B406. Independently exercise the post-stage display, wait and input worker."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe
import test_x2_rematch_continuation as route


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2ReturnPassword(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X2")

    def test_intermission_poll_uses_current_buttons(self):
        # $AC/$AD describe opposite edges to the current $A8/$A9.
        for i in range(16):
            with self.subTest(bit=i):
                p = Probe(self.image, db=6, d=0x1E58)
                p.put(0xA8, 1 << i, 2)
                p.put(0xAC, 0xFFFF ^ (1 << i), 2)
                p.put(0x1E59, 4)
                p.run(0xEFE1)
                self.assertEqual(p.byte(0x1E59), 6 if (1 << i) & 0xD0C0 else 4)

    def test_worker_yields_and_fade_counters(self):
        p = route.profile(self.image)
        for a, v in ((0xD1, 4), (0xD2, 10), (0x1FAD, 12), (0x1FAE, 4), (0x1FB4, 1),
                     (0x1FD4, 1), (0x1FD5, 63), (0x1FD9, 255)):
            p.put(a, v)

        yields, queue, ramp = [], [], []

        def sample(c):
            route.route.wait(c)
            yields.append((c.trace[-1], c.byte(0x1E59), c.byte(0xB4)))
            c.put(0xA8, 0x1000, 2)

        def service(c):
            queue.append((c.trace[-1], c.a & 255, c.y & 255))

        # Run the real fade loops. Observe $816B's wait count without
        # dispatching a renderer or synthesizing a video or audio buffer.
        hooks = dict.fromkeys((0xAFB6, 0x8457, 0x84FB, 0x8507, 0x8465), service)
        hooks.update({0x815F: sample, 0x816B: lambda c: ramp.append((c.byte(0xB4), c.a & 255))})
        p.run(0x9A67, hooks=hooks, stop=(0x815F,), limit=190000)
        self.assertEqual((p.pc, p.trace[-1], p._pull(16)+1), (0x815F, 0x863E, 0xF001))
        self.assertEqual(p.trace.count(0xEFE1), 1)
        p.run(0xF001, hooks=hooks, stop=(0xF012,), limit=190000)
        self.assertEqual((p.pc, p.d, p._pull(16)+1), (0xF012, 0x1E58, 0xEF4E))
        p.run(0xEF4E, hooks=hooks, stop=(0xEF6F,), limit=190000)
        self.assertEqual(p.pc, 0xEF6F)
        self.assertEqual(yields, [(0xEFA4, 2, 0), (0xEFAC, 2, 0), (0xEFB4, 2, 0),
                                  (0xEF60, 2, 0), (0xEF60, 4, 15), (0xEF60, 6, 15), (0xF006, 6, 128),
                                  (0xEF6C, 0, 128)])
        self.assertEqual(queue, [(0xEF96, 0x1E, 0), (0xEFA1, 0x1E, 0x7C),
                                 (0xEFA9, 0x1E, 0x4A), (0xEFB1, 0x1E, 0x56)])
        self.assertEqual(ramp, [(b, 2) for b in (*range(1, 16), *range(14, -1, -1))])

    def test_tank_grants_feed_the_live_display_instead_of_the_selection_bytes(self):
        # One previously collected reserve (not placement number zero)
        # and one heart. Run the successful grant handlers first.
        p = Probe(self.image, db=6, d=0x1518)
        p.put(0x1FB6, 0x8A)
        p.put(0x1FD0, 0x42)
        p.put(0x1FD3, 0x80)
        p.put(0x09FF, 16)
        p.put(0x1FD1, 18)
        p.put(0x1FD2, 1)
        for i in range(8):
            p.put(0x1FBB + 2*i, 0xDC)

        def display(expected):
            p.d = 0x1E58
            p.put(0x09D6, 0xBE5D, 2)
            p.run(0xF013, limit=4000)
            self.assertEqual(p.word(0x09D6), 0x3B98)
            self.assertEqual("".join(str(1 + p.byte(0x7EFFCB+i)) for i in range(16)), expected)
            p.d = 0x1518

        display("2561385335247281")
        for slot, mask, digits in ((1, 0x10, "2511385335247251"), (2, 0x80, "2561385315247251")):
            p.put(p.d + 11, mask)
            p.run(0x01DBF6, stop=(0x01DC1A, 0x01DC15))
            self.assertEqual(p.pc, 0x01DC1A)
            self.assertIn(0x01DC0B, p.trace)
            self.assertEqual(p.byte(0x1FB6), 0x8A)
            self.assertEqual(p.byte(0x1FB6 + slot), 0x80)
            display(digits)
        p.put(p.d + 11, 8)
        p.run(0x01E463, stop=(0x01E47C,))
        self.assertEqual(p.trace[-1], 0x01E479)
        self.assertEqual((p.byte(0x1FD0), p.byte(0x1FD3)), (0xD2, 0x88))
        display("7561385365247251")

    def test_dead_or_full_reserve_pickup_cannot_publish_a_placement(self):
        for hp, owned in ((0, 0), (0x80, 1), (16, 4)):
            with self.subTest(hp=hp, owned=owned):
                p = Probe(self.image, db=6, d=0x1518)
                p.put(0x09FF, hp)
                p.put(p.d + 11, 0x20)
                p.put(0x1FD0, 0x4B)
                for i in range(owned):
                    p.put(0x1FB6+i, 0x80+i)
                p.run(0x01DBF6, stop=(0x01DC1A, 0x01DC15))
                self.assertEqual(p.pc, 0x01DC15)
                self.assertNotIn(0x01DC0B, p.trace)
                self.assertEqual(p.writes, [])
                self.assertEqual(p.byte(0x1FD0), 0x4B)

    def test_sixteen_cells_after_the_eighth_clear(self):
        # All stages cleared. Vary gear, heart flags, the special move,
        # hunter slots including retrieved parts, and the low RNG bits.
        for seed, gear, hearts, move, agile, serges, violen, after, display in (
            (0xBE5D, 0, 0, 0, 0, 0, 0, 0x3B98, "7561385435248281"),
            (0x634B, 0xEF, 0xAB, 128, 0x82, 0x87, 0x88, 0x2974, "2756885648227782"),
            (2, 0x33, 0x28, 128, 4, 5, 6, 2, "1568424422878656"),
            (0, 0xFF, 0xFF, 128, 128, 128, 128, 0, "8377814368227651"),
            (1, 0x80, 1, 0, 0, 0x82, 8, 1, "3511686884646251"),
            (3, 0x10, 3, 0, 3, 0, 128, 3, "6755126231846246"),
        ):
            with self.subTest(seed=seed):
                p = Probe(self.image, db=6, d=0x1E58)
                for a, v in ((0x1FD2, 1), (0x1FD0, gear), (0x1FD3, hearts), (0x1FB1, move),
                             (0x1FD6, agile), (0x1FD7, serges), (0x1FD8, violen)):
                    p.put(a, v)
                for i in range(8):
                    p.put(0x1FBB + 2*i, 0xDC)
                p.put(0x09D6, seed, 2)
                p.run(0xF013, limit=4000)
                self.assertEqual(p.word(0x09D6), after)
                self.assertEqual("".join(str(1 + p.byte(0x7EFFCB+i)) for i in range(16)), display)


if __name__ == "__main__":
    unittest.main()
