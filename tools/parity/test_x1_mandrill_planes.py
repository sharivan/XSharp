"""Check X1 Mandrill encounter presentation without persisting decoded graphics."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_mandrill_planes as study


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for X1 USA")
class MandrillPlanes(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = study.asm.load_game("X1")
        cls.cases, cls.reference = study.describe(cls.image)

    @classmethod
    def tearDownClass(cls):
        study.describe.cache_clear()

    def test_entrance_mask_and_partial_recovery(self):
        self.assertEqual(self.cases[6]["addresses"], (0x8597A6, 0x8597AE))
        self.assertEqual(self.cases[11]["addresses"], (0x85A3C9, 0x85A3D1))
        for case in self.cases.values():
            rows = {t: (mask, level, frame, pieces, total, lit)
                    for t, mask, level, frame, pieces, total, lit in case["entry"]}
            for t in rows:
                level = min(31, t) if t <= 180 else max(0, 211 - t)
                mask = 0xAF if t < 180 else 0x9F if t < 212 else 0
                self.assertEqual(rows[t][:2], (mask, level))
            self.assertEqual(rows[60][2:], (14, 0, 0, 0))
            for t in (61, 100, 140):
                self.assertEqual(rows[t][2:], (14, 15, 180, 180))
            for t in (68, 108, 148, 179):
                self.assertEqual(rows[t][2:], (15, 0, 0, 0))
            self.assertEqual([rows[t][-1] for t in (180, 181, 195, 210, 211, 212)],
                             [0, 182, 1050, 2514, 2514, 2514])

    def test_two_complete_spark_paths_in_each_room(self):
        left, right = study.LEFT, study.RIGHT
        for case in self.cases.values():
            sparks = case["sparks"]
            self.assertEqual(sparks["turns"], [
                (441, left, 2, 182, 186), (441, right, 2, 182, 186), (455, right, 4, 234, 186),
                (482, left, 4, 21, 186), (497, right, 2, 234, 21), (524, left, 2, 21, 21),
                (551, right, 4, 21, 21)])
            for slot in left, right:
                visits = [v for v in sparks["visits"] if v[1] == slot]
                self.assertEqual([v[0] for v in visits], list(range(441, 561)))
                self.assertEqual({(v[2], v[5]) for v in visits}, {(2, 25), (2, 26), (4, 25), (4, 26)})
                self.assertEqual(visits[1][3:5], (178 if slot == left else 186, 186))

    def test_reused_spark_slots_keep_their_queues_in_both_rooms(self):
        for stage in (6, 11):
            with self.subTest(stage=stage):
                base, graphics, _ = study._room(self.image, stage)
                study._entrance(base, graphics, {})
                reused = study._sparks(base, graphics, {}, retained=(6, 2))
                self.assertEqual(reused, self.cases[stage]["sparks"])

    def test_spark_row_changes_every_sampled_pixel(self):
        for case in self.cases.values():
            self.assertEqual(case["sparks"]["colors"], {
                25: (4, 672, 672, (1, 5, 6, 7, 8, 9)),
                26: (4, 560, 560, (1, 5, 6, 7, 8, 9, 10))})

    def test_lethal_selector_replaces_distinct_motions(self):
        self.assertEqual([s[2:6] for s in self.cases[6]["hits"]], [
            (20, 0xCFA0, 7632, 930), (24, 0xCFA4, 7632, 842),
            (22, 0xCFA0, 7488, 930), (7, 0xCF9C, 7617, 848)])
        self.assertEqual(self.cases[11]["hits"][0][2:6], (22, 0xCFA0, 1344, 674))
        for case in self.cases.values():
            for shot in case["hits"]:
                self.assertEqual(shot[-2:], (3, 0x80))
            self.assertEqual(case["survivor"][-2:], (22, 0x81))

    def test_defeat_loop_wraps_and_submission_stops_on_new_phase(self):
        control = self.cases[6]["clocks"][2]
        self.assertEqual(len(control), 504)
        for case in self.cases.values():
            for clock in case["clocks"]:
                self.assertEqual(clock[:61], control[:61])
        for u, phase, image, cursor, ticks, marker, queued, bursts in control:
            if u < 16:
                frame = (3, 4, 5, 6, 5, 6, 5, 6)[u // 2]
                self.assertEqual((image, cursor, ticks, marker), (frame, 0xDFDF + 3*(u//2), 2-u%2, 0))
            else:
                self.assertEqual((image, cursor, ticks, marker), (5, 0xDFF7, 127-(u-16)%127, 128))
            self.assertEqual(queued, int(phase < 20))
            self.assertEqual(queued, int(u < 374))
            self.assertEqual(bursts, int(61 <= u <= 374))

    def test_defeat_pose_shift_and_physical_queue_cut(self):
        self.assertEqual({(x+1, y): v for (x, y), v in self.reference[5][1].items()}, self.reference[6][1])
        rows = self.cases[6]["pictures"]
        self.assertEqual(rows[:4], [(0, 3, 29, 2117), (2, 4, 28, 2369), (4, 5, 31, 2235), (6, 6, 31, 2235)])
        self.assertEqual(rows[-2:], [(373, 5, 31, 2235), (374, 5, 0, 0)])

    def test_first_row_matches_the_pinned_host_sheet(self):
        self.assertEqual(sorted(self.reference), [3, 4, 5, 6, 13, 14, 15, 25, 26])
        study.check_host(self.image, self.reference)

    def test_report_is_current(self):
        self.assertEqual(study.render(self.image, self.cases), study.DEST.read_text(encoding="utf8"))


if __name__ == "__main__":
    unittest.main()
