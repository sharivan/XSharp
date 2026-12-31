"""B344/B345. Compare native queues and poses in both physical placements."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_x1_sigma3_defeat as check


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class DefeatRooms(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")
        cls.rows = check.describe(cls.image)

    def test_placement_pairs_and_player_priority(self):
        self.assertEqual({k: v["priority"] for k, v in self.rows.items()},
                         {(1, 1): 3, (1, 11): 2, (4, 4): 2, (4, 11): 2})
        self.assertEqual(len({v["event"] for v in self.rows.values()}), 4)
        self.assertEqual(len({v["job"] for v in self.rows.values()}), 4)

    def test_burst_creation_enters_the_same_pass(self):
        for room, row in self.rows.items():
            self.assertEqual([u for u, slot in row["births"]], list(range(64, 373, 4)), room)
            self.assertEqual(row["births"][0][1], 0x1948)
            self.assertLess(len({slot for u, slot in row["births"]}), len(row["births"]))

    def test_priority_does_not_reorder_opaque_objects(self):
        first = self.rows[1, 1]["pictures"]
        second = self.rows[1, 11]["pictures"]
        for u in check.SAMPLES:
            self.assertEqual(first[u], dict(second[u], water=0), u)
            self.assertEqual(second[u]["water"], second[u]["smoke"] + second[u]["burst"], u)
        self.assertEqual(second[64]["spans"], ((24, 24), (25, 28), (29, 53)))
        self.assertEqual(second[64]["witness"], (197, 148, 0x1948, 26, 52, 7, 10))
        self.assertEqual((second[64]["smoke"], second[64]["burst"]), (49, 145))
        self.assertEqual(second[193]["excluded"], 38)
        self.assertEqual(second[373]["witness"], (164, 139, 0x1928, 25, 58, 11, 16))
        self.assertEqual(second[373]["burst"], 928)
        self.assertEqual(second[374]["spans"], ((), (24, 48), ()))
        self.assertEqual(second[394]["spans"], ((), (24, 25), ()))
        self.assertEqual(second[395]["spans"], ((), (), ()))

    def test_intact_child_and_body_share_last_submission(self):
        attached = self.rows[4, 11]["attached"]
        self.assertEqual(self.rows[4, 4]["attached"], attached)
        self.assertEqual(attached[0], (7, 0, 239, 48, 0))
        for u in (1, 2, 60):
            self.assertEqual(attached[u], (7, 38, 239, 48, 2))
        self.assertEqual(attached[61], (7, 38, 239, 48, 4))
        self.assertEqual(attached[373], (7, 38, 259, 49, 18))
        self.assertEqual(attached[374], (0, 0, 0, 49, 20))

    def test_third_nonlethal_cut_and_odd_resume(self):
        for stage in (4, 11):
            row = self.rows[4, stage]
            self.assertEqual(row["cuts"], [(300, 31, 2, 59, 4), (360, 30, 1, 59, 4), (420, 29, 0, 59, 10)])
            first, second = row["fall"][421], row["fall"][422]
            for u in (1, 2, 60, 61):
                self.assertEqual(first["rows"][u], (673 * 256 + 48, False, 0))
                self.assertEqual(second["rows"][u], (674 * 256 + 96, True, 7))
            self.assertEqual(first["rows"][62], (674 * 256 + 96, True, 7))
            self.assertEqual(second["rows"][62], (675 * 256 + 160, False, 0))

    def test_detached_release_checks_both_camera_edges(self):
        for stage in (4, 11):
            fall = self.rows[4, stage]["fall"]
            self.assertEqual(fall[421]["edges"], [(0, 239), (0, -16), (-32, 0), (287, 0)])
            for t, expected in ((421, 98), (422, 97)):
                self.assertEqual(fall[t]["release"], (expected, 758 * 256 + 192))
                self.assertEqual(fall[t]["last"], expected - 2)

    def test_report_is_current(self):
        self.assertEqual(check.render(self.image, self.rows), check.DEST.read_text(encoding="utf8"))


if __name__ == "__main__":
    unittest.main()
