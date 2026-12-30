"""B92. Sole Solar and player in one actor, terrain, camera and small-object update."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_solar_stem import (
    BODY, PLAYER, SCENE, STEM, Watch, clear, fork, point, reset_lists, setup, solar,
    submitted, table, through,
)


def position(p, x, y, top):
    """Controlled player start, no equipment, fixed camera bounds, ordinary fall and run limits."""
    for off, value in ((5, x), (8, y), (2, 0), (0x5C, 0x0178), (0x5F, 0xFA80)):
        p.put(PLAYER+off, value, 2)
    p.put(0x1FD1, 16)
    for a in (0x1E5D, 0x1E66, 0x1E68, 0x1E7A):
        p.put(a, 904, 2)
    for a in (0x1E60, 0x1E6A, 0x1E6C, 0x1E7C):
        p.put(a, top, 2)
    return p


def visit(p, t, held=0, edge=0):
    """Use the existing scripted-input words and run the whole $00:CE73 pass."""
    reset_lists(p)
    clear(p, t-1)
    p.put(PLAYER+0x36, 0, 2)
    p.put(PLAYER+0x3A, 0, 2)
    p.put(PLAYER+0x9C, held, 2)
    p.put(PLAYER+0x9E, edge, 2)
    p.run(0x00CE73, limit=24000)


def falling(prefix, x, last):
    p = position(fork(prefix), x, 780, 728)
    for t in range(82, last+1):
        visit(p, t)
    return p


def state(p):
    return (*point(p, PLAYER), p.byte(PLAYER+7), p.word(PLAYER+2),
            p.byte(PLAYER+43), p.byte(PLAYER+44), p.byte(PLAYER+94))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SolarSupportTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        image = load_game("X2")
        cls.event = solar(image)[1]
        cls.prefix = table(image)
        cls.high = through(setup(cls.prefix, cls.event), 81)
        cls.approach = falling(cls.high, 1049, 99)

    def safe(self, p):
        self.assertEqual((p.byte(PLAYER+39), p.byte(BODY+39), p.byte(BODY+38)), (16, 8, 255))
        self.assertEqual((p.word(BODY+32), p.word(PLAYER+32)), (0xC525, 0xA153))
        self.assertNotIn(0x08DBE4, p.trace)

    def test_airborne_landing_on_the_first_rise_uses_last_ticks_flag(self):
        self.assertEqual((self.event.index, self.event.x, self.event.y), (11, 1032, 904))
        p = position(setup(self.prefix, self.event), 1035, 835, 790)
        checks = []

        def sample(pc):
            if pc in (0x08943A, 0x08D8A5, 0x08CD25, 0x08CD46, 0x00CF10, 0x00CF21):
                checks.append((pc, p.word(PLAYER+8), p.byte(PLAYER+7), p.a & 65535, p.byte(PLAYER+44)))
            if pc == 0x08D8A5:
                self.assertEqual((p.db, p.d, p.m, p.ix, p.x, p.y), (6, 0, 8, 16, 0xC525, 0xA153))

        for t in range(82):
            if t == 18:
                p.trace = Watch(sample)
            visit(p, t)
            p.trace = list(p.trace)
            self.safe(p)
            self.assertEqual(0x08CC7F in p.trace, t >= 18)
            self.assertEqual(0x08CD2E in p.trace, t >= 18)
            if t == 17:
                self.assertEqual(state(p), (1035, 873, 64, 0x208, 0, 0, 0))
            if t == 18:
                self.assertEqual(state(p), (1035, 874, 192, 0x208, 0, 4, 0))
                self.assertEqual((p.word(PLAYER+36), p.word(PLAYER+28)), (873, 0xFB80))
                self.assertEqual([(a, y, frac, flags) for a, y, frac, _, flags in checks], [
                    (0x08943A, 873, 64, 0), (0x08D8A5, 877, 192, 0), (0x08CD25, 877, 192, 0),
                    (0x08CD46, 875, 192, 4), (0x00CF10, 874, 192, 4), (0x00CF21, 874, 192, 4),
                ])
                self.assertEqual((checks[2][3], checks[3][3]), (875, 874))
            if t == 19:
                self.assertEqual(state(p), (1035, 873, 192, 0x20A, 0, 4, 4))
                order = (0x08943A, 0x0898E2, 0x08BA31, 0x089979, 0x089493, 0x00CEA8, 0x07AF44,
                         0x08CCE7, 0x08CD25, 0x07AF47, 0x07B361, 0x08CD46, 0x00CF10, 0x00CF39)
                self.assertEqual([pc for pc in p.trace if pc in order], list(order))
            if t >= 19:
                self.assertEqual((p.word(BODY+8), p.word(STEM+8), p.word(PLAYER+8), p.byte(PLAYER+7)),
                                 (921-t, 953-t, 892-t, 192))
        self.assertEqual(state(p), (1035, 811, 192, 0x200, 0, 4, 4))

    def test_pickup_from_actual_terrain_and_dormant_control(self):
        for light in (0, 2):
            p = position(setup(self.prefix, self.event), 1035, 870, 790)
            p.put(SCENE, light)
            for t in range(21):
                visit(p, t)
                self.safe(p)
                moved = t >= 18 and not light
                self.assertEqual(0x08CC7F in p.trace, moved)
                if t >= 9:
                    self.assertEqual(p.word(PLAYER+43), 0x400 if moved else 4)
                    self.assertEqual(p.byte(PLAYER+7), 64)
                if t >= 17:
                    self.assertEqual(p.word(PLAYER+8), 879 if light else (879, 876, 873, 872)[t-17])
            self.assertEqual(p.word(BODY+2), 2 if light else 0x402)
            self.assertTrue(submitted(p, STEM, 3))

    def test_falling_onto_the_open_body_and_downward_ride(self):
        p = falling(self.high, 1035, 97)
        self.assertEqual(state(p), (1035, 810, 0, 0x208, 0, 0, 0))
        for t in range(98, 207):
            visit(p, t)
            self.safe(p)
            self.assertEqual(p.word(PLAYER+43), 0x400)
            self.assertEqual(p.byte(BODY+44), 129)
            self.assertEqual(0x0898E2 in p.trace, t == 99)
            if t == 98:
                self.assertEqual(state(p), (1035, 812, 0, 0x208, 0, 4, 0))
                self.assertEqual(p.word(PLAYER+28), 0xFC00)
            else:
                y = 840 + min(42, max(t-142, 0))
                self.assertEqual((p.word(BODY+8), p.word(PLAYER+8), p.word(STEM+8)), (y, y-29, y+32), t)
        self.assertEqual((p.word(0x1318), p.byte(0x1322), p.word(0x1320)), (1, 7, 877))

    def test_open_body_last_right_column_and_first_miss(self):
        for x in (1048, 1049):
            p = falling(self.high, x, 98)
            self.safe(p)
            self.assertEqual((p.word(PLAYER+8), p.byte(PLAYER+44), p.byte(BODY+44)),
                             (812, 4, 129) if x == 1048 else (814, 0, 128))
            visit(p, 99)
            self.assertEqual(0x08BA31 in p.trace, x == 1048)

    def test_jump_and_walk_off_release_on_the_next_pass(self):
        q = falling(self.high, 1035, 115)
        p = fork(q)
        visit(p, 116, 0x8000, 0x8000)
        self.assertEqual((p.word(PLAYER+2), p.word(PLAYER+28), p.byte(PLAYER+44)), (6, 0x553, 4))
        visit(p, 117, 0x8000)
        self.assertEqual(state(p), (1035, 805, 237, 0x206, 0, 0, 4))
        self.assertNotIn(0x08CD2E, p.trace)
        visit(p, 118, 0x8000)
        self.assertEqual(p.byte(PLAYER+94), 0)
        p = fork(q)
        for t in range(116, 131):
            visit(p, t, 0x0100)
            self.safe(p)
            self.assertEqual((p.byte(PLAYER+44), p.byte(PLAYER+94)),
                             (4 if t <= 127 else 0, 4 if t <= 128 else 0))
            if t >= 127:
                self.assertEqual((p.word(PLAYER+5), p.word(PLAYER+2)), (
                    (1047, 0x204), (1049, 0x204), (1049, 8), (1050, 0x208),
                )[t-127])

    def test_real_side_approach_slide_and_jump_away_in_both_directions(self):
        for x, held, flag, wall, release in ((1049, 0x200, 2, 1048, 1049), (1013, 0x100, 1, 1014, 1013)):
            p = fork(self.approach) if flag == 2 else falling(self.high, x, 99)
            self.assertEqual((p.word(PLAYER+5), p.byte(PLAYER+44)), (x, 0))
            for t in range(100, 111):
                visit(p, t, held | (0x8000 if t >= 104 else 0), 0x8000 if t == 104 else 0)
                self.safe(p)
                self.assertEqual(p.byte(BODY+44), 128)
                self.assertNotIn(0x08CD2E, p.trace)
                self.assertEqual(p.byte(PLAYER+44), flag if t < 110 else 0)
                self.assertEqual(p.word(PLAYER+5), wall if t < 110 else release)
                if t == 100:
                    self.assertEqual((p.word(PLAYER+8), p.byte(PLAYER+7)), (822, 192))
                    self.assertIn(0x08CCD3, p.trace)
                if t == 101:
                    self.assertIn(0x089946, p.trace)
                    self.assertIn(0x08BA57, p.trace)
                    self.assertEqual(p.word(PLAYER+2), 0x12)
                if t == 104:
                    self.assertIn(0x089C19, p.trace)
                    self.assertIn(0x08BA47, p.trace)
                    self.assertEqual(p.word(PLAYER+2), 0x10)
                if t == 109:
                    self.assertEqual((p.word(PLAYER+2), p.word(PLAYER+28)), (0x410, 0x553))
            self.assertEqual((p.word(PLAYER+8), p.byte(PLAYER+7)), (822, 109))

    def test_delay_same_input_for_bottom_contact_or_the_stem_height(self):
        for first in (107, 109):
            p = fork(self.approach)
            for t in range(100, 112):
                visit(p, t, 0x200 if t >= first else 0)
                self.safe(p)
                self.assertEqual(p.byte(PLAYER+44), 8 if t == first == 107 else 0)
                self.assertEqual(0x08CD02 in p.trace, t == first == 107)
                self.assertNotIn(0x08CD10, p.trace)
                self.assertTrue(submitted(p, STEM, 3))
                if t == first:
                    self.assertEqual((p.word(PLAYER+5), p.word(PLAYER+8), p.byte(PLAYER+7)),
                                     (1047, 863, 128) if first == 107 else (1047, 872, 0))
                if t == first == 109:
                    self.assertEqual(p.word(STEM+8), 872)
                    self.assertEqual(p.trace.count(0x08D865), 1)
                    self.assertLess(p.trace.index(0x08D865), p.trace.index(0x03EB98))
            self.assertEqual(p.byte(PLAYER+43), 4)

    def test_null_body_descriptor_leaves_a_live_submitted_stem(self):
        p = falling(self.high, 1035, 97)
        p.put(BODY+32, 0, 2)
        for t in range(98, 113):
            visit(p, t)
            self.assertIn(0x08D86B, p.trace)
            self.assertEqual((p.byte(BODY+44), p.byte(PLAYER+44), p.byte(PLAYER+39)), (128, 0, 16))
            self.assertTrue(submitted(p, STEM, 3))
            if t == 109:
                self.assertEqual((point(p, PLAYER), point(p, STEM)), ((1035, 872), (1032, 872)))
                self.assertEqual(p.word(PLAYER+43), 0)
            if t == 111:
                self.assertEqual(state(p), (1035, 879, 128, 0x208, 4, 0, 0))
        self.assertEqual(state(p), (1035, 879, 128, 0x20A, 4, 0, 4))

    def test_skip_only_the_first_two_top_tests_and_restore_inside_the_side_band(self):
        p = falling(self.high, 1035, 97)
        p.put(BODY+32, 0, 2)
        for t in (98, 99):
            visit(p, t)
        p.put(BODY+32, 0xC525, 2)
        for t, expected in enumerate((1041, 1047, 1048), 100):
            visit(p, t)
            self.safe(p)
            self.assertEqual(0x08CCBF in p.trace, t <= 101)
            self.assertEqual((p.word(PLAYER+5), p.byte(PLAYER+44)), (expected, 2))

    def test_side_direction_inhibitor_and_wall_probe_override(self):
        p = fork(self.approach)
        visit(p, 100, 0x200)
        q = fork(p)
        q.put(PLAYER+45, 0x36)
        visit(q, 101, 0x200)
        self.assertIn(0x089944, q.trace)
        self.assertNotIn(0x089946, q.trace)
        self.assertEqual(q.word(PLAYER+2), 0x208)
        for t in range(101, 104):
            visit(p, t, 0x200)
        for prior in (0, 2):
            q = fork(p)
            q.put(PLAYER+44, prior)
            visit(q, 104, 0x8200, 0x8000)
            self.assertEqual(0x089C19 in q.trace, bool(prior))
            self.assertEqual((q.word(PLAYER+2), q.byte(PLAYER+129)), (0x10, 1 if prior else 2))

    def test_general_crush_request_requires_removing_the_body_guard(self):
        q = fork(self.approach)
        for t in range(100, 107):
            visit(q, t)
        for mask in (0, 128):
            for terrain in (0, 4):
                # Isolate the same helper at the pre-correction underside position.
                p = fork(q)
                p.d = BODY
                p.put(PLAYER+5, 1047, 2)
                p.put(PLAYER+8, 860, 2)
                p.put(PLAYER+43, terrain)
                p.put(BODY+44, mask)
                p.run(0x08CC7F, limit=5000)
                crush = terrain == 4 and not mask
                self.assertEqual((p.word(PLAYER+8), p.byte(PLAYER+44)), (863, 8))
                self.assertEqual(0x08CD10 in p.trace, crush)
                self.assertEqual(0x08DBE4 in p.trace, crush)
                self.assertEqual((p.byte(PLAYER+38), p.byte(PLAYER+39)), (127, 128) if crush else (0, 16))


if __name__ == "__main__":
    unittest.main()
