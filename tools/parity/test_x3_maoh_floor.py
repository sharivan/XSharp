"""B362. CPU regression for the ten impacts and a continuous gameplay route to victory."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x3_maoh_floor as fight


class Inputs(unittest.TestCase):
    def test_periodic_inputs_and_left_override(self):
        keys = fight.controls
        self.assertEqual(keys(1064, 6912), 0)
        self.assertEqual(keys(1065, 6912), 0x8200)
        self.assertEqual(keys(1065, 6911), 0x8000)
        self.assertEqual([i for i in range(67) if keys(1065+i, 6911) & 0x4000], [19, 27])
        self.assertTrue(all(keys(t, 6800) & 0x300 == 0x200 for t in range(2601, 2683)))
        self.assertFalse(keys(2683, 6800) & 0x200)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the pinned X3 USA image")
class MaohFloor(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.study = fight.measure(fight.asm.load_game("X3"))
        cls.shape, run, cls.end, cls.materials = cls.study
        cls.hits, cls.hurts, cls.impacts, cls.levels, cls.branch, cls.feet = run

    def test_ten_impacts_and_culled_refreshes(self):
        self.assertEqual([a.t for a in self.impacts],
                         [1181, 1277, 1380, 1611, 1965, 2319, 2543, 2639, 2874, 2981])
        self.assertEqual([a.refreshes for a in self.impacts], [4, 10, 10, 10, 10, 10, 4, 10, 10, 10])
        self.assertEqual([a.t for a in self.impacts if a.leader == 0x0D58], [1181, 2543])
        self.assertTrue(all(a.y == 383 for a in self.impacts))
        self.assertEqual(self.impacts[0].old, (294, 295, 294, 295, 294, 292, 292, 292, 292, 292))
        self.assertEqual(self.impacts[0].new, (294, 176, 241, 25, 294, 0, 0, 0, 0, 0, 0))
        self.assertEqual(self.impacts[3].new[:-1], self.impacts[3].old)
        self.assertEqual(self.impacts[4].new[1:4], (77, 241, 240))

    def test_extra_commit_resolves_the_cleared_grid_padding(self):
        self.assertEqual(self.shape, (28, 8, 36, 175))
        self.assertEqual({a.grid for a in self.impacts}, {0x7EE9A5, 0x7EE9A6})
        self.assertEqual([a.last-0x7E2900 for a in self.impacts], [0, 14, 22, 14, 16, 12, 0, 12, 0, 12])
        self.assertEqual([a.new[-1] for a in self.impacts], [0]*10)
        first = self.impacts[0]
        self.assertEqual(self.branch.old, first.old)
        self.assertEqual(self.branch.new, (*first.new[:10], 295))
        self.assertEqual((self.branch.last, self.branch.refreshes), (0x7E2900, 4))

    def test_dynamic_floor_descriptors(self):
        self.assertEqual([k for k, _, initial in self.materials if not initial],
                         [24, 25, 77, 175, 176, 240, 241])
        self.assertEqual([k for k, m, _ in self.materials if m == 59], [24, 25, 77, 175, 176, 294, 295])
        self.assertEqual([k for k, m, _ in self.materials if m == 0], [0, 240, 241, 292])

    def test_identical_center_yields_different_landings(self):
        self.assertEqual(self.levels, [(1035, 6912, 383, 294, 295, 294), (1977, 6926, 399, 175, 240, 241),
                                      (2110, 6913, 383, 175, 240, 241), (2334, 6929, 399, 240, 241, 77),
                                      (2650, 6871, 383, 295, 294, 25)])
        self.assertEqual(self.feet, ((0x7E353E, 175, 240, 6913, 387, 0),
                                    (0x7E3720, 240, 295, 6913, 383, 4),
                                    (0x7E3722, 241, 294, 6913, 383, 4)))

    def test_sixteen_hits_without_forcing_a_collision(self):
        self.assertEqual([r[0] for r in self.hits],
                         [1089, 1156, 1223, 1357, 1424, 1692, 1759, 1826,
                          1893, 2161, 2228, 2295, 2709, 2776, 2843, 2987])
        self.assertEqual([r[3] for r in self.hits], [0x10D8]*15 + [0x1118])
        self.assertEqual([r[-2] for r in self.hits], list(range(30, -1, -2)))
        self.assertEqual(self.hits[-1], (2987, 6824, 383, 0x1118, 6957, 324, 315, 0, 8))
        self.assertEqual([r[0] for r in self.hurts], [1267, 1359, 1602, 1945, 2037, 2301, 2622, 2861])

    def test_palette_and_linked_retirement(self):
        self.assertEqual(self.end["jobs"], [(3050, 3570, 0x96F6, 521), (4003, 4236, 0xE624, 234)])
        self.assertEqual(self.end["phases"], [(2988, 0), (3113, 1), (3205, 2), (3297, 3),
                                              (3419, 4), (3539, 5), (3571, 255)])
        self.assertEqual(self.end["slots"], list(zip((2988, 3611, 3641, 3661, 3671, 3681, 3701, 3721, 3741),
                                                    range(8, -1, -1), strict=True)))
        self.assertIn((3881, 0, 0, 0x06FF, 0, 0x041E, 0, 0), self.end["states"])

    def test_actual_window_and_exit(self):
        self.assertEqual(self.end["windows"], [(2988, ()), (3904, ((0x1858, 2),)), (3905, ((0x1858, 4),)),
                                               (3906, ((0x1858, 0),)), (4003, ((0x1858, 2),)),
                                               (4237, ((0x1858, 4),)), (4270, ((0x1858, 6),)), (4271, ())])
        self.assertEqual(self.end["end"], (4356, 8, 480, 0x001A, 0x88, 0x041A, True))

    def test_victory_timer_and_rise_on_the_same_player(self):
        rows = self.end["departure"]
        self.assertEqual(len(rows), 337)
        self.assertEqual([(i, r[4], r[5]) for i, r in enumerate(rows)
                          if i == 0 or r[5] != rows[i-1][5]],
                         [(0, 480, 0x001A), (1, 479, 0x041A), (2, 478, 0x061A),
                          (3, 477, 0x081A), (251, 229, 0x0A1A), (309, 171, 0x0C1A),
                          (317, 163, 0x0E1A), (336, 144, 0x0018)])
        self.assertEqual([r[1] for r in rows[317:]], [0x17FDF - 2726*i for i in range(20)])
        self.assertEqual([r[6] for r in rows], [8]*336 + [10])
        self.assertEqual(fight.departure_digest(rows),
                         "7082F5618B761B9A4EAC34F1B0D912F2E9E1825FB5D9BCCC6BFBD85CEF6C09F1")

    def test_generated_report(self):
        self.assertEqual(fight.DEST.read_text(encoding="utf-8"), fight.render(*self.study))


if __name__ == "__main__":
    unittest.main()
