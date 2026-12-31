"""B362. Numerical regressions from X3 CP2 through Maoh's arm and body contacts."""
import os
import unittest

import native_x3_maoh_room as room


class MaohStage(unittest.TestCase):
    def test_package_matches_native_room_boundaries(self):
        self.assertEqual(room.package(), (6672, 132, 140, 127, 30, 6910, 157))
        self.assertEqual([t for t in range(480) if room.buttons(t) & ~room.buttons(t-1) & 0x8000],
                         [60, 85, 110, 135, 160, 185, 210])


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Requires the pinned X3 USA image")
class MaohRoom(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = room.asm.load_game("X3")
        cls.study = room.measure(cls.image)
        cls.views, cls.jobs, cls.hits, cls.colors, cls.admissions, cls.samples, cls.controls, cls.arms = cls.study

    def test_door_and_admissions_precede_the_active_selector(self):
        self.assertEqual(self.admissions, {(0x1548, 0x8807): 147, (0x0D18, 80): 301, (0x1D78, 16): 340})
        for t, step in ((235, 4), (287, 6), (405, 8), (486, 8), (487, 0)):
            self.assertEqual(self.views[t].door, step)
        self.assertEqual(self.hits[0x01E265], [487])
        self.assertEqual(self.views[381].pilot, (6672, 383, 16))
        self.assertEqual(self.views[406].camera, (6656, 256))
        self.assertEqual(self.hits[0x02E7DE][0], 487)
        self.assertEqual(self.hits[0x39BC7B][0], 487)
        self.assertEqual(self.hits[0x39BCEB], [488])
        self.assertEqual(self.views[489].parent, (6912, 472, 6912))

    def test_partial_allocations_do_not_fabricate_the_other_leader(self):
        for count in range(9):
            with self.subTest(vacancies=count):
                n, slots = room.partial_allocation(self.image, count)
                self.assertEqual(n, max(count, 2) if count < 8 else 0)
                self.assertEqual(slots, tuple((0x0D58+64*i, key, 18 if i < 2 else 20, 0x0D18)
                                              for i, key in enumerate((1, 0, 2, 3, 4, 5, 6, 7)[:count])))

    def test_seven_service_jobs_and_two_color_rows(self):
        self.assertEqual(self.jobs, [(487, 497, 0xB1FC, 6, 11), (621, 623, 0xB1FC, 0x0210, 3),
                                     (624, 632, 0xB5CC, 0x0211, 9), (633, 635, 0xB1FC, 0x0311, 3),
                                     (636, 643, 0xB5CC, 0x0312, 8), (644, 646, 0xB1FC, 0x0412, 3),
                                     (647, 651, 0xB5CC, 0x0413, 5)])
        self.assertEqual(self.colors, [(487, 0, 0x0CBD20), (495, 1, 0x0CE908)])
        self.assertEqual(self.hits[0x39BD94], list(range(653, 780)))
        self.assertEqual([self.views[t].fade for t in (489, 612, 653, 779)],
                         [(0,)*3, (31,)*3, (31,)*3, (0,)*3])
        self.assertEqual([self.views[t].layers for t in (612, 653)], [0x13, 0x17])
        self.assertEqual(self.views[620].bg2, (0, 0))
        self.assertEqual([v.ready for v in self.views[808:811]], [0, 1, 1])

    def test_rise_then_fill_and_receiver_enable(self):
        self.assertEqual(self.hits[0x02E936], [810])
        self.assertEqual(self.hits[0x02E963], list(range(811, 968)))
        self.assertEqual(self.hits[0x02E969], [968])
        self.assertEqual(self.hits[0x02E989], list(range(970, 1033, 2)))
        self.assertEqual(self.hits[0x02E992], [1034])
        for t in range(810, 968):
            self.assertEqual(self.views[t].parent, (6976, 472-(t-810), 6912))
            self.assertEqual(self.views[t].offset, 1008+t-810)
        self.assertEqual([self.views[t].hp for t in (969, 970, 1032, 1034)], [0, 1, 32, 32])
        self.assertEqual(self.views[1034].receiver, 16)

    def test_bg2_and_object_plane_intersections(self):
        self.assertEqual(self.samples[653][:6], (9358, 143, 223, 28, 1427, 1099))
        self.assertEqual(self.samples[849][:6], (14450, 103, 223, 42, 1887, 1316))
        self.assertEqual(self.samples[967][:6], (22350, 0, 181, 42, 1887, 1304))
        self.assertEqual(self.samples[810][-1], ((0x0D58, 4, 0, 0x0FB72B), (0x0D98, 4, 0, 0x0FB72B),
                                                 (0x0D18, 6, 2, 0x0FB78D)))
        self.assertEqual(self.views[811].bg2, (3648, 1138))
        self.assertEqual(self.views[967].bg2, (3648, 1293))

    def test_two_arm_choices_holds_and_contact(self):
        for name, which, speed, extra, points in (("aim", 1, (248, 992), (0xDD8, 0xE58, 0xED8), 3335),
                                                  ("vertical", 0, (0, 1024), (0xE18, 0xE98, 0xF18), 1887)):
            rows, events, _ = self.controls[name]
            self.assertEqual(events[1035][3], speed)
            self.assertEqual([events[t][0][which+2] for t in (1035, 1052, 1112, 1129)], [4, 6, 8, 2])
            self.assertEqual(events[1129][0][1], 0)
            self.assertEqual(rows[1130].slot, (2, 6))
            self.assertEqual(self.arms[name, 1052], ((0xD58, 0xD98, *extra, 0xD18), 54, points))
        self.assertEqual([self.controls["aim"][0][t].pilot[2] for t in (1044, 1045)], [16, 143])

    def test_jump_and_pellet_change_the_oscillation_control(self):
        idle, _, _ = self.controls["oscillate"]
        rows, _, slots = self.controls["shoot"]
        self.assertEqual([idle[t].hp for t in (1091, 1092, 1151)], [32]*3)
        self.assertEqual([rows[t].slot[1] for t in (1035, 1161, 1162, 1163)], [12, 12, 6, 12])
        self.assertEqual(slots[1086][:3], (1, 6934, 320))
        self.assertEqual(slots[1091][:3], (1, 6957, 320))
        self.assertEqual(slots[1092][0], 0)
        self.assertEqual(slots[1092][-1], (0x21,)*3+(0x29,)*6)
        self.assertEqual([(rows[t].hp, rows[t].guard, rows[t].receiver)
                          for t in (1090, 1091, 1092, 1150, 1151)],
                         [(32, 0, 16), (158, 60, 1), (30, 59, 1), (30, 1, 1), (30, 0, 16)])

    def test_public_report(self):
        self.assertEqual(room.DEST.read_text(encoding="utf-8"), room.render(*self.study))


if __name__ == "__main__":
    unittest.main()
