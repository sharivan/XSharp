"""B353. Commanded Wolf Sigma motion, support, contact and parent release."""
from math import isqrt
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_wolf_hand as probe


def units(row):
    return tuple(256*n + f for n, f in zip(row.center, row.fractions))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 to the approved X1 image")
class RightHand(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = probe.asm.load_game("X1")
        cls.study = probe.describe(cls.image)
        cls.rows = cls.study.rows

    def test_all_step_transitions_from_command_to_orbit(self):
        states = [(u, v.state, v.step) for u, v in self.rows.items()
                  if u == 1197 or (v.state, v.step) != (self.rows[u-1].state, self.rows[u-1].step)]
        self.assertEqual(states, [(1197, 6, 2), (1233, 6, 4), (1256, 6, 6), (1316, 6, 8),
                                  (1362, 6, 10), (1380, 6, 12), (1392, 4, 0)])
        self.assertEqual([(u, row.shot) for u, row in self.rows.items() if row.shot],
                         [(1249, ((0x1428, 0x30, (57, 112)),)), (1380, ((0x1428, 0x30, (198, 112)),))])
        self.assertEqual({r.phase for u, r in self.rows.items() if u < 1393}, {24})
        self.assertEqual(self.rows[1393].phase, 25)

    def test_outbound_vector_then_sixty_stationary_scans(self):
        aim = self.rows[1233]
        self.assertEqual((aim.center, aim.fractions, aim.target), ((198, 112), (0, 128), (128, 176)))
        self.assertEqual((aim.products, aim.distance, aim.direction, aim.rate, aim.wait),
                         ((70, 64), 94, 20, (-722, -722), 23))
        for i in range(1, 24):
            row = self.rows[1233+i]
            self.assertEqual(units(row), (50688-722*i, 28800+722*i))
            self.assertEqual(row.wait, 23-i if i < 23 else 60)
        for u in range(1257, 1317):
            row = self.rows[u]
            self.assertEqual((row.center, row.fractions, row.wait), ((133, 177), (34, 94), 1316-u))

    def test_recomputed_direction_and_two_pixel_miss(self):
        for u in range(1317, 1363):
            row = self.rows[u]
            self.assertEqual(row.home, (198, 112))
            self.assertEqual((row.direction, row.rate), (5, (409, 307)) if u in (1358, 1360) else (4, (361, 361)))
            x, y = units(self.rows[u-1])
            self.assertEqual(units(row), (x+row.rate[0], y-row.rate[1]))
        self.assertEqual((self.rows[1361].center, self.rows[1361].step), ((196, 114), 8))
        self.assertEqual((self.rows[1362].center, self.rows[1362].fractions), ((198, 112), (96, 236)))

    def test_command_read_before_acknowledgement(self):
        self.assertTrue(all(row.command == (1, 1) for u, row in self.rows.items() if u < 1392))
        self.assertEqual((self.rows[1392].command, self.rows[1392].action, self.rows[1392].reload), ((1, 0), 2, 0))
        self.assertEqual((self.rows[1393].command, self.rows[1393].action, self.rows[1393].reload), ((0, 0), 0, 56))

    def test_moving_the_target_one_visit_after_aim_preserves_the_route(self):
        self.assertEqual(len(self.study.shifted), 160)
        for u, row in self.study.shifted.items():
            self.assertEqual((row.player, row.target), ((80, 176), (128, 176)))
            self.assertEqual(row, self.rows[u]._replace(player=row.player, flags=row.flags))

    def test_independent_distance_and_sector_edges(self):
        self.assertEqual(len(self.study.aims), 36)
        for point, (row, first) in self.study.aims.items():
            a, b = sorted((abs(point[0]-198), abs(point[1]-112)), reverse=True)
            distance = isqrt(a*a + b*b - 1) if b else a
            self.assertEqual((row.products, row.target, row.distance, row.wait), ((a, b), point, distance, distance//4))
            if point[1] == 176:
                self.assertEqual(row.direction, 21 if point[0] <= 124 else 20 if point[0] <= 141 else 19)
                self.assertEqual((first.step, first.wait), (4, row.wait-1))
        for x, path in self.study.trips.items():
            hold = next(u for u, row in path.items() if row.step == 6)
            self.assertEqual((hold, path[hold].center, max(path), path[max(path)].reload),
                             {124: (1257, (121, 170), 1396, 51), 125: (1257, (130, 180), 1396, 51),
                              126: (1257, (130, 180), 1396, 51), 127: (1256, (133, 177), 1393, 56)}[x])
            self.assertEqual(path[max(path)-1].command, (1, 0))

    def test_close_target_has_no_minimum_clamp(self):
        for y in range(112, 118):
            aim, first = self.study.aims[198, y]
            self.assertEqual(aim.direction, 0 if y == 112 else 16)
            self.assertEqual((first.step, first.wait), (4, 255) if y < 116 else (6, 60))
            self.assertEqual(first.center, (198, 108 if y == 112 else 116))

    def test_two_platform_cuts_and_correction_cap(self):
        cuts = self.study.overlap
        self.assertEqual(len(cuts), 78)
        for (dx, dy), row in cuts.items():
            self.assertEqual(row.rider, int(abs(dx) <= 21 and -28 <= dy <= -7))
        self.assertEqual([cuts[0, dy].player[1] for dy in range(-28, -6)], [149]*9 + list(range(150, 163)))
        self.assertEqual([cuts[0, dy].flags for dy in (-29, -28, -20, -19, -7, -6)], [0, 4, 4, 132, 132, 136])

    def test_prior_rider_and_flag_gating(self):
        clear, held = self.study.riding[0], self.study.riding[4]
        self.assertEqual(len(clear), 46)
        for u, row in clear.items():
            x, y = self.rows[u].center
            self.assertEqual((row.player, row.flags, row.rider), ((x, y-28), 4, 1))
        self.assertEqual(clear[1317].player, (134, 147))
        self.assertEqual((held[1317].player, held[1317].rider), ((133, 147), 1))
        self.assertEqual(clear[1362].player, (198, 84))

    def test_secondary_overlap_is_wider_than_hurt_admission(self):
        self.assertEqual([u for u, row in self.rows.items() if row.flags == 136], list(range(1251, 1327)))
        self.assertEqual([u for u, row in self.rows.items() if row.flags == 128], [1327])
        self.assertEqual(list(self.study.hits), list(range(1252, 1326)))
        for u, hit in self.study.hits.items():
            self.assertEqual(hit, (0x0EA8, self.rows[u].center, 0xD863, 8))

    def test_regenerate(self):
        probe.volleys.check_host()
        self.assertEqual(probe.render(self.image, self.study), probe.DEST.read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()
