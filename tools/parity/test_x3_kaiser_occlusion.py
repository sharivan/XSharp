"""R48 / B195. Regression checks for X3 high BG2 intersecting the Kaiser group."""
import os
import unittest

import native_x3_kaiser_occlusion as study


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class KaiserOcclusion(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.opaque, cls.samples = study.measure(study.asm.load_game("X3"))
        cls.rows = {r.visit: r for r in cls.samples}

    def test_first_visible_object_of_each_record_and_two_opposite_winners(self):
        initial = self.rows[0]
        self.assertEqual((self.opaque, initial.slots, initial.body, initial.scroll),
                         (5822, 55, (1972, 2688), (716, -512)))
        self.assertEqual(initial.poses, (40, 0, 11, 14))
        self.assertEqual(initial.first, (124, 2618, 865, 804))
        self.assertEqual(initial.shared, (124, 504, 747, 155))
        self.assertEqual(initial.witnesses, ((157, 134, 58, 3, 195, 95, "BG2H"),
                                             (167, 90, 16, 0, 207, 95, "OBJ3")))

    def test_pure_offset_and_priority_controls(self):
        self.assertEqual(tuple(self.rows), (0, 3, 67, 68, 151, 152, 175, 560, 561, 643, 644, 667))
        for t, row in self.rows.items():
            with self.subTest(visit=t):
                self.assertEqual((row.offset_only, row.promote_only), (0, 0))
                self.assertEqual(row.hidden, row.shared[3])
                self.assertEqual(row.hidden, 185 if 152 <= t < 644 else 155)
                self.assertEqual(row.first[3], 804)

    def test_reversals_and_landings(self):
        for t, x, h, count in ((151, 1888, 800, 1452), (152, 1888, 801, 1461),
                               (643, 1971, 718, 1460), (644, 1972, 716, 1530)):
            row = self.rows[t]
            self.assertEqual((row.body, row.scroll, sum(row.shared)), ((x, 2623), (h, -447), count))
        self.assertEqual(self.rows[175].shared, (124, 508, 719, 185))
        self.assertEqual(self.rows[667].shared, self.rows[0].shared)
        self.assertEqual(self.rows[667].poses, self.rows[0].poses)

    def test_public_report(self):
        self.assertEqual(study.DEST.read_text(encoding="utf-8"), study.render(self.opaque, self.samples))


if __name__ == "__main__":
    unittest.main()
