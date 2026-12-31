"""B195. X3 controls for a real charged shot from the left wall."""
import os
import unittest

import native_x3_kaiser_wall as study
from native_x3_kaiser_wall import BODY, LINKS


class WallControls(unittest.TestCase):
    def test_shared_approach_and_one_varying_bit(self):
        self.assertEqual([study.controls(t, 185) for t in (1, 146, 166, 170, 172, 176, 184, 185, 187, 202)],
                         [0x4200, 0xC200, 0x4200, 0xC200, 0xC000, 0xC100, 0xC100, 0x8100, 0x8000, 0])
        for t in range(1, 225):
            self.assertEqual(study.controls(t, 183) ^ study.controls(t, 209),
                             0x4000 if 183 <= t < 209 else 0)
        for args in ((1, 182), (1, 210), (0, 183), (True, 185), (1, 185.0)):
            with self.assertRaises(ValueError):
                study.controls(*args)

    def test_equal_edges_touch_and_positive_gaps_miss(self):
        shot = 1847, 2646, 20, 16
        head = 1876, 2656, 8, 16
        part = 1852, 2684, 16, 22
        self.assertEqual(study.gaps(head, shot), (1, -22))
        self.assertEqual(study.gaps(shot, part), (-31, 0))
        self.assertEqual(study.gaps(shot, part), study.gaps(part, shot))


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class WallReleases(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = study.asm.load_game("X3")
        cls.shots, cls.poses = study.measure(cls.image)

    def test_launch_and_turn(self):
        self.assertEqual([self.poses[t][:4] for t in (145, 146, 165, 166, 170, 175, 182, 183, 184, 201)],
                         [(1814, 2735, 0x0200, 0), (1814, 2735, 0x0006, 0),
                          (1814, 2681, 0x0206, 0), (1814, 2681, 0x0012, 0),
                          (1814, 2681, 0x0010, 0), (1814, 2681, 0x0410, 0),
                          (1825, 2651, 0x0410, 0), (1825, 2651, 0x0206, 0),
                          (1826, 2647, 0x0206, 64), (1829, 2629, 0x0208, 64)])
        self.assertEqual(self.shots[183].facing, 0)
        self.assertEqual({row.facing for t, row in self.shots.items() if t > 183}, {64})

    def test_box_pointers_and_response_table(self):
        for addr, expected in ((0x06B867, (5, 0, 20, 16)), (0x06EDA8, (-12, -32, 8, 16)),
                               (0x06EA3D, (-36, -4, 16, 22))):
            self.assertEqual(study.unpack("<bbBB", study.asm.read(self.image, addr, 4)), expected)
        self.assertEqual(study.asm.read(self.image, 0x04CFE4, 2), bytes.fromhex("EC CF"))
        self.assertEqual(study.asm.read(self.image, 0x06E962, 1), bytes([2]))
        self.assertEqual(study.asm.read(self.image, 0x06E66A, 1), bytes([0x80]))

    def test_both_windows_and_the_last_link(self):
        self.assertEqual(list(self.shots), list(range(183, 210)))
        self.assertEqual(sum(len(s.checks) for s in self.shots.values()), 980)
        for edge, shot in self.shots.items():
            with self.subTest(edge=edge):
                if 184 <= edge <= 187 or 201 <= edge <= 208:
                    self.assertEqual(shot.response, ((BODY, 0x04BD, 2),))
                    self.assertEqual((shot.accepted.visit, shot.accepted.hitbox), (edge+5, 0xEDA8))
                    self.assertEqual((shot.hp, shot.flash, shot.state), (0x9E, 60, 8))
                elif edge == 209:
                    self.assertEqual(shot.response, ((LINKS[2], 0x01C5, 0x80),))
                    self.assertEqual((shot.hp, shot.flash, shot.state), (32, 0, 4))
                else:
                    self.assertIsNone(shot.accepted)
                    self.assertEqual(shot.response, ())
                    self.assertEqual((shot.hp, shot.flash, shot.state), (32, 0, 0 if edge == 183 else 2))

    def test_one_row_and_one_pixel_boundaries(self):
        def checks(edge, t):
            return [v for v in self.shots[edge].checks if v.visit == t]

        for edge, y, gap in ((187, 2624, 0), (188, 2622, 2), (200, 2623, 1), (201, 2624, 0)):
            hit = checks(edge, edge+5)[0]
            self.assertEqual((hit.owner, hit.y, hit.dy, hit.carry), (BODY, y, gap, gap == 0))
        self.assertEqual(tuple(k.owner for k in checks(209, 212)), (BODY, *LINKS))
        self.assertEqual(checks(208, 212)[-1], study.Check(212, LINKS[2], 1852, 2643, 0xEA3D, -31, 3, False))
        self.assertEqual(checks(208, 213)[0], study.Check(213, BODY, 1860, 2643, 0xEDA8, -7, -19, True))
        self.assertEqual(checks(209, 212)[0], study.Check(212, BODY, 1852, 2646, 0xEDA8, 1, -22, False))
        self.assertEqual(checks(209, 212)[-1], study.Check(212, LINKS[2], 1852, 2646, 0xEA3D, -31, 0, True))

    def test_report(self):
        self.assertEqual(study.render(self.shots, self.poses), study.DEST.read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()
