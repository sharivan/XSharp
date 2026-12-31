"""X1 Sigma III. D-Rex BG2, independent OBJ rows and first repeat damage."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_drex_planes as rex


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires X1 USA 1.0")
class DRexPlanes(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.report = rex.describe(rex.asm.load_game("X1"))
        cls.room = cls.report["samples"]

    def test_screen_enable_leads_first_actor_anchor_by_one_visit(self):
        self.assertEqual(self.report["selectors"], [(35, 0x23), (242, 0x24)])
        self.assertEqual([(t, self.room[t]["screen"], self.room[t]["scroll"]) for t in (0, 16, 17, 33, 34)],
                         [(0, 0x15, (722, 408)), (16, 0x15, (722, 152)),
                          (17, 0x15, (978, 408)), (33, 0x15, (978, 152)), (34, 0x17, (978, 152))])
        for t, sample in self.room.items():
            if t >= 35:
                x, y = sample["position"]
                self.assertEqual((sample["screen"], sample["scroll"]),
                                 (0x17, (722 + 4352 - x, (152 + 512 - y) & 65535)), t)
        self.assertEqual(self.room[245]["scroll"], (530, 0xFFFF))

    def test_bg2_jaw_in_scene_one_all_opaque_points_win_over_low_foreground(self):
        self.assertEqual(self.report["lower"], {
            "bounds": (673, 134, 763, 175), "count": 3276, "overlaps": [(3276, 0), (3276, 0)],
            "center": (0x34DA, 0x95A864), "changes": {0x85B7E0: 3276, 0x85F0C0: 3249}, "resource": "94",
        })

    def test_first_accepted_hit_changes_the_head_before_the_background(self):
        self.assertEqual(self.room[245]["head"], (0x39, 0, 29))
        self.assertEqual(self.report["hits"], {
            246: (11, 5, 60, 0x31, 1, 30, None),
            247: (11, 5, 59, 0x31, 1, 30, 0x85B7E0),
            248: (11, 5, 58, 0x39, 1, 30, 0x85F0A0),
            249: (11, 5, 57, 0x31, 1, 30, 0x85B7E0),
            305: (11, 5, 1, 0x31, 0, 29, 0x85B7E0),
            306: (11, 6, 0, 0x39, 0, 29, 0x85F0A0),
            307: (11, 6, 0, 0x39, 0, 29, None),
        })
        self.assertEqual(self.report["sources"], [None] + [0x85B7E0, 0x85F0A0] * 30 + [None])

    def test_counter_expiry_cannot_accept_an_earlier_pellet_on_that_pass(self):
        self.assertEqual(self.report["repeat"],
                         {247: (0, 59, 5), 248: (0, 58, 5), 305: (0, 1, 5), 306: (0, 0, 6), 307: (1, 60, 5)})

    def test_volley_and_secondary_flight_retain_the_second_obj_row(self):
        self.assertEqual(self.report["row_changes"],
                         [(t, 0x85F0C0 if t & 1 else 0x85F0A0) for t in range(833, 953)])
        self.assertEqual([self.room[t]["head"][0] for t in (832, 833, 834, 865, 952)],
                         [0x39, 0x3D, 0x39, 0x3D, 0x39])
        self.assertEqual(self.room[833]["shots"], [])
        self.assertEqual(self.room[834]["shots"], [(0x1428, 0, 7, 16, 148, 140)])
        self.assertEqual(self.room[865]["shots"], [(0x1428, 2, 11, 16, 692, 550), (0x1468, 4, 15, 1, 24, 20)])
        self.assertEqual(self.room[989]["shots"], [(0x1468, 12, 19, 12, 828, 660)])
        self.assertEqual(self.room[1000]["shots"], [(0x1468, 12, 20, 12, 810, 594)])
        self.assertEqual(self.room[1022]["shots"], [(0x1468, 14, 21, 10, 402, 298)])
        self.assertEqual(self.report["crop"], (0, 121, 12, 794, 590))

    def test_lethal_control_changes_pose_before_the_later_color_math_pass(self):
        self.assertEqual(self.report["unchanged"], 255)
        for t, values in self.report["ending"].items():
            self.assertEqual(values, (0x39, 0 if t < 288 else 24, 29 if t < 288 else 30 if t < 736 else 0,
                                      0x17 if t < 737 else 0x15, 0 if t < 544 else 0x3F, int(544 <= t < 736)), t)

    def test_checked_report(self):
        self.assertEqual(rex.DEST.read_text(encoding="utf-8"), rex.render(self.report))


if __name__ == "__main__":
    unittest.main()
