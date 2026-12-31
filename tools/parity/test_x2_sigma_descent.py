"""B275. Trace the entire all-parts shaft transition and block one dynamic allocation."""
import os
import unittest

import native_x2_sigma_descent as drop


def writes(*starts):
    return tuple(a for k in starts for a in range(k, k+32))


class Package(unittest.TestCase):
    def test_revision_with_static_crossings_and_no_child_program(self):
        value = drop.packaged()
        if value is None:
            self.skipTest("Different stage 05 package. The recorded assessment is specific to 12d90e3ea")
        self.assertEqual(value, (20, 10, False))


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Requires the private X2 USA image")
class Shaft(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = drop.asm.load_game("X2")
        cls.result = drop.replay(cls.image)
        cls.rows = drop.verify(cls.image, cls.result)

    def test_release_then_camera_request_and_effective_limit(self):
        r = self.rows
        self.assertEqual((r[2136].player, r[2137].player), ((0x083A, 4, 128, 16), (2, 4, 0, 16)))
        self.assertEqual([t for t, obs in r.items() if 0x02EB8F in obs.sites], list(range(2204, 2211)))
        self.assertEqual(self.result.counts[0x02EB8F], 21)
        self.assertEqual([(r[t].world[1], r[t].requests[-1], r[t].effective[-1], r[t].world[3])
                          for t in range(2203, 2207)], [(477, 272, 272, 272), (481, 3328, 272, 272),
                                                       (485, 3328, 278, 272), (489, 3328, 284, 278)])

    def test_admission_before_marker_and_graphics_requests(self):
        r = self.rows
        self.assertEqual((r[2453].world, r[2453].neo[:3]), ((3703, 1907, 3584, 1779), (1, 103, 0)))
        self.assertEqual((r[2454].player[2], r[2455].player[0]), (158, 0x021E))
        self.assertEqual((r[2463].neo[2], r[2464].neo[2], r[2464].child[:2]), (2, 514, (641, 0x3B33)))
        self.assertEqual(r[2464].stores, writes(0x320, 0x3A0))
        self.assertEqual((r[2601].world[1], r[2601].jobs), (2689, (1, 15, 5, 0, 0)))
        self.assertEqual(self.result.counts[0x01FDC2], 1)

    def test_at_trigger_both_writes_have_the_same_source(self):
        r = self.rows
        self.assertEqual(r[2211].stores, writes(0x360, 0x3C0))
        self.assertEqual((r[2489].world[1], r[2490].world[1]), (2045, 2051))
        self.assertEqual(r[2490].sites, (0x08C956, 0x08C981, 0x01FDE6))
        self.assertEqual(r[2490].stores, writes(0x3C0, 0x320, 0x3A0, 0x3C0))
        self.assertEqual((r[2490].jobs[3:], r[2490].colors[3]), ((2, 0), drop.shade(self.image, 0x05F094)))
        self.assertEqual(r[2490].colors, r[2489].colors)

    def test_player_rectangle_and_hold(self):
        for x, y, hp in ((3583, 2048, 16), (3839, 2048, 16), (3712, 2047, 16), (3712, 3200, 16),
                         (3712, 2048, 0), (3712, 2048, 128)):
            self.assertEqual(drop.boundaries(self.image, x, y, hp), [(641, 0, False)]*3)
        for x, y in ((3584, 2048), (3838, 3199)):
            for hold in (False, True):
                self.assertEqual(drop.boundaries(self.image, x, y, 144, hold),
                                 [(641, 0, False), (1153, 13, True), (1153, 13 if hold else 12, False)])

    def test_child_ticks_loop_and_last_retained_count(self):
        r = self.rows
        self.assertEqual([t for t, obs in r.items() if 0x08C981 in obs.sites], list(range(2490, 2686, 13)))
        for t in range(2490, 2690):
            i = t-2490
            self.assertEqual(r[t].child, (0x0481, 0x3B33, 0x82B6+3*min(4, i//13), 13-i%13))
            if t > 2490 and not i % 13:
                self.assertEqual(r[t].stores, writes(0x3C0))
        self.assertEqual(self.result.counts[0x08C950], 11)
        self.assertEqual([r[t].world[1] for t in (2689, 2690)], [3195, 3201])
        self.assertEqual({r[t].child for t in range(2689, 2932)}, {(0x481, 0x3B33, 0x82C2, 9)})
        self.assertEqual([a[1:] for a in drop.profile(self.image)], [(16, 206), (16, 160), (14, 133), (8, 97), (1, 80)])

    def test_blocked_allocator_keeps_initial_palette(self):
        q = {r.tick: r for r in self.result.control}
        self.assertEqual(q[2464].stores, writes(0x320, 0x3A0))
        self.assertEqual(q[2490].stores, writes(0x320, 0x3A0, 0x3C0))
        self.assertEqual(q[2490].jobs[3:], (1, 0))
        self.assertEqual([t for t in q if self.rows[t].colors != q[t].colors], list(range(2503, 2543)))
        self.assertTrue(all(not r.child[0] for r in q.values()))

    def test_cgram_delivery_and_stable_display_controls(self):
        r = self.rows
        self.assertEqual(len(r), 1089)
        self.assertEqual({r[t].registers for t in range(2136, 2932)}, {(15, 9, 0, 19, 0, 0, 0, 128, 0)})
        self.assertEqual(sum(bool(r[t].jobs[3]) for t in range(2136, 2932)), 23)
        self.assertEqual(r[1906].registers[3:], (23, 0, 128, 160, 159, 192))
        self.assertEqual(r[2093].registers, r[2136].registers)

    def test_landing_and_lighting(self):
        r = self.rows
        self.assertEqual(min(t for t in r if r[t].world[3] == 3328), 2735)
        self.assertEqual([(r[t].player[1], r[t].requests[2], r[t].neo[2]) for t in (2742, 2743, 2744)],
                         [(0, 272, 514), (4, 272, 514), (4, 3328, 1026)])
        self.assertEqual((r[2775].player[2], r[2931].world), (0xBA, (3632, 3503, 3584, 3328)))
        self.assertEqual([t for t in r if 0x2AE02D in r[t].sites], [2871, 2886, 2901, 2916, 2931])
        for t in range(2871, 2932, 15):
            self.assertEqual(r[t].stores, writes(0x320, 0x3A0))

    def test_report(self):
        self.assertEqual(drop.render(self.image, self.result), drop.DEST.read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()
