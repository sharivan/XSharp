"""B407. Test both speeches and change only the two pending queue words."""
import os
import unittest

import native_x2_final_projection as scene


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Requires the private X2 USA image")
class Projection(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = scene.asm.load_game("X2")
        cls.result = scene.replay(cls.image)

    def test_visits_and_text_jobs(self):
        self.assertEqual((len(self.result.frames), len(self.result.cases)), (1050, 11))
        self.assertEqual(self.result.jobs, {(0, 475): (49, 171), (7, 475): (49, 171), (7, 986): (50, 285)})
        for parts in (0, 7):
            self.assertEqual([self.result.counts[parts, True, z, s] for z in (0, 1) for s in (0, 8)],
                             [182, 120, 5, 5])
        self.assertEqual([self.result.counts[7, False, z, s] for z in (0, 2) for s in (0, 8)],
                         [269, 149, 8, 0])

    def test_first_speech_all_poses(self):
        for k, (a, b) in self.result.cases.items():
            if k[0][0] == 3760:
                self.assertEqual((a.overlap, a.bounds), (130, (178, 189, 154, 190)))
                self.assertEqual((a.slots, b.slots), ((0xD18, 0x9D8, 0x1318), (0x1318, 0x9D8, 0xD18)))
                self.assertEqual((a.point[0][2], b.point[0][2]),
                                 (223 if k[0][2] == 0x2B else 239, 198))
                self.assertEqual((a.overlap, a.bounds, a.silhouette), (b.overlap, b.bounds, b.silhouette))

    def test_first_contact_both_zero_and_swapped(self):
        for parts, color in ((0, 223), (7, 239)):
            k = next(k for k in self.result.cases if k[0][2] == (45 if parts else 43) and not (k[0][4] | k[2][4]))
            a, b = self.result.cases[k]
            self.assertEqual(a.ranges, ((16, 34), (35, 42), (43, 74)))
            self.assertEqual(b.ranges, ((16, 47), (48, 55), (56, 74)))
            self.assertEqual(a.point, ((16, 0, color), (59, 16, 198)))
            self.assertEqual(b.point, ((32, 16, 198), (56, 0, color)))

    def test_second_speech_neither_order_overlaps(self):
        for t in range(895, 1321):
            a, b = self.result.cases[self.result.frames[7, t]]
            self.assertEqual((a.overlap, b.overlap), (0, 0))

    def test_report(self):
        self.assertEqual(scene.render(self.image, self.result), scene.DEST.read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()
