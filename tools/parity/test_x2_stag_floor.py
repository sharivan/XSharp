"""B402. Keep Stag's corrected terrain edge separate from the submitted opaque rows."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_stag_floor as stag


class StagFloor(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.d = stag.read()
        cls.samples = {(v[0], v[2], v[3]): v for v in cls.d["samples"]}

    def test_report_and_coverage(self):
        self.assertEqual(stag.render(self.d), stag.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        self.assertEqual([tuple(r[:3]) for r in self.d["cases"]], stag.CASES)
        self.assertEqual([sum(v[k] for v in self.d["cases"]) for k in (3, 4, 5)], [1176, 108, 1092])
        for _, _, grounded, n, k, probes, signature in self.d["cases"]:
            self.assertEqual((n, k, probes), (104, 10, 97) if grounded else (92, 8, 85))
            self.assertEqual(len(signature), 64)

    def test_all_descriptors_and_fractional_boundaries(self):
        pairs = set()
        for stage, descriptor, gap, fraction, y, material, probes, bit, result, last in self.d["boundary"]:
            floor = 688 if stage == 4 else 1472
            pairs.add((stage, descriptor, gap, fraction))
            self.assertEqual((y, last), (floor-gap+28, fraction))
            self.assertEqual((material, probes, bit, result),
                             (0, 3, 0, floor-29) if gap == 29 else (0x3B, 1, 1, floor-25))
        self.assertEqual(pairs, {(s, d, g, f) for s in (4, 12) for d in stag.SHAPES
                                 for g in (29, 28, 25, 24) for f in (0, 193)})

    def test_pose_switch_precedes_the_fall(self):
        for stage in (4, 12):
            a, b, c, d, e = [self.samples[stage, 0, t] for t in (5, 6, 19, 20, 61)]
            self.assertEqual((a[4], b[4], c[4], d[4], e[4]), (51, 52, 52, 52, 52))
            self.assertEqual([v[-1] for v in (a, b, c, d, e)], [29, 30, 30, 158, 158])
            self.assertEqual((a[6], a[14] - b[14]), (e[6], 8))
            self.assertEqual(self.samples[stage, 0, 62][6] - e[6], 64)

    def test_first_contact_and_last_opaque_row(self):
        for stage, top in ((4, 480), (12, 1264)):
            floor = top + 208
            before = self.samples[stage, 0, 88]
            self.assertEqual(before[9:13], [floor - 6, 0, 0, 0])
            for gate in (0, 101):
                impact = self.samples[stage, gate, 89]
                self.assertEqual(impact[5:7], [(floor-27)*256+128, (floor-25)*256+128])
                self.assertEqual(impact[9:13], [floor+1, 59, 1, int(gate==0)])
                self.assertEqual(impact[13:15], [floor-1, floor-7])
                self.assertEqual(impact[7:9], [-1792, 64] if gate else [0, 0])

    def test_delayed_player_admission(self):
        for stage, floor in ((4, 688), (12, 1472)):
            a, b, c = [self.samples[stage, 101, t] for t in (99, 100, 101)]
            self.assertEqual([v[7] for v in (a, b, c)], [-2048, -2048, 0])
            self.assertEqual([v[6] % 256 for v in (a, b, c)], [128, 192, 0])
            self.assertEqual([v[12] for v in (a, b, c)], [0, 0, 1])
            self.assertEqual([v[14] for v in (a, b, c)], [floor-7]*3)

    def test_two_mirrored_assemblies(self):
        by_pose = {(v[0], v[1]): v for v in self.d["drawings"]}
        for pose, start, count, dots, end, bottom_count in ((51, 0x109A2C, 22, 1079, 26, 18),
                                                            (52, 0x109A85, 21, 1040, 18, 1)):
            left, right = by_pose[pose, 0], by_pose[pose, 1]
            self.assertEqual(left[5:7], [-1-right[6], -1-right[5]])
            self.assertNotEqual(left[10], right[10])
            for row in (left, right):
                self.assertEqual(row[2:5], [start, count, dots])
                self.assertEqual(row[8:10], [end, bottom_count])
                width, height, ox, oy = row[11:]
                self.assertEqual(row[7:9], [-oy, height-oy-1])
                self.assertEqual((width, ox), (39, 23) if pose == 51 else (43, 18))

    def test_modified_evidence(self):
        for name, i, k in (("cases", 0, 4), ("drawings", 3, 8), ("drawings", 0, 13),
                           ("samples", 2, 14), ("boundary", 2, 5)):
            amended = deepcopy(self.d)
            amended[name][i][k] += 1
            with self.assertRaises(ValueError):
                stag.check(amended)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires approved X2 image")
    def test_boundary_controls(self):
        self.assertEqual(stag.boundaries(stag.asm.load_game("X2")), self.d["boundary"])

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_STAG_BUILD") and os.environ.get("XSHARP_TEST_ROM_X2"),
                         "Requires approved image and trusted X2 build with embedded Stag sheet")
    def test_assemblies_and_compiled_control(self):
        build = Path(os.environ["XSHARP_TEST_X2_STAG_BUILD"]).resolve(strict=True)
        self.assertEqual(stag.study(stag.asm.load_game("X2"), build), self.d)


if __name__ == "__main__":
    unittest.main()
