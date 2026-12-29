"""B51. Separate the movement, mirrored receiver and damage paths on stage 09."""
import copy
import json
import os
from pathlib import Path
import unittest

from annotated_routines import read
import native_x2_strike_laser as study


def report():
    return json.loads(study.DEST.with_suffix(".json").read_bytes())


class LaserReport(unittest.TestCase):
    def test_regenerate_and_count(self):
        data = report()
        self.assertEqual(study.DEST.with_suffix(".md").read_text(encoding="utf-8"), study.render(data))
        self.assertEqual(len(set(study.SOURCES)), 20)
        self.assertEqual(sum(c["original"]["visits"] for c in data["cases"]), 124)
        self.assertEqual(sum(v["visits"] for c in data["cases"] for v in c["controls"]), 861)
        self.assertEqual(data["revision"], "999a448e642383ac27becbd99b747a622864db12")

    def test_existing_discrepancy_and_the_damage_only_control(self):
        data = report()
        self.assertEqual([c["controls"][0]["hits"] for c in data["cases"]], [[9], [16], [18], [22]])
        self.assertEqual([c["controls"][0]["hp"] for c in data["cases"]], [[2], [0], [2], [0]])
        self.assertEqual([c["controls"][0]["debit"] for c in data["cases"]], [128, 16, 128, 16])
        self.assertEqual([c["controls"][0]["endX"] for c in data["cases"]], [1888, 1858, 1923, 1857])
        self.assertEqual([c["controls"][1]["hits"] for c in data["cases"]],
                         [[9], [16, 17, 18, 19], [18], [22, 23, 24, 25]])
        for c in data["cases"]:
            self.assertNotEqual(c["controls"][1]["hits"], c["original"]["hits"])
            self.assertEqual(c["controls"][1]["hp"], c["original"]["hp"])

    def test_exact_edge_needs_the_last_pixel(self):
        cases = report()["cases"]
        self.assertEqual([c["controls"][3]["different"] for c in cases],
                         [[2, 0, 0], [0, 0, 0], [0, 0, 0], [5, 0, 0]])
        self.assertEqual([c["controls"][6]["hits"][0] for c in cases], [7, 15, 16, 20])
        for c in cases:
            self.assertNotEqual(c["controls"][6]["hp"], c["original"]["hp"])
            self.assertEqual(c["controls"][7]["different"], [0, 0, 0])

    def test_reject_broken_counts_mask_and_release(self):
        for mask, field, value in ((0, "different", [12, 14, 0]), (1, "mask", 2),
                                    (7, "endX", 1851), (7, "different", [1, 0, 0])):
            with self.subTest(mask=mask, field=field):
                data = report()
                data["cases"][0]["controls"][mask][field] = value
                with self.assertRaises(ValueError):
                    study.verify(data)

    def test_incomplete_control_logs(self):
        for lines in ([], ["Begin 1888 1"], ["0 1830 1312"]):
            with self.assertRaises(ValueError):
                study.parse(lines)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Needs the approved X2 USA image")
class LaserCPU(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.result = study.native()

    def test_shape_words_and_edge_forks(self):
        image = study.cpu.StrikeReceivers.image
        for pointer, values in ((0x06CD8A, [253, 0, 8, 14]),
                                (0x06B790, [0, 0, 5, 5]), (0x06BA17, [0, 0, 8, 8])):
            self.assertEqual(read(image, pointer, 4), bytes(values))
        self.assertEqual(self.result[2], {0: (1847, [1, 1, 1, 0, 0]), 1: (1850, [1, 1, 1, 0, 0])})

    def test_damage_pulls_return_and_retirement(self):
        paths, starts, _ = self.result
        for case in report()["cases"]:
            key = case["x"], case["charged"]
            self.assertEqual(starts[key], [(1831, 0), (1831, 2), (1831, 0), (1831, 0)])
            self.assertEqual(study.describe(paths[key]), case["original"])
        self.assertEqual([r.hook[1] for r in paths[1888, 1][14:19]], [2, 2, 2, 6, 6])
        self.assertEqual([r.player for r in paths[1888, 1][17:19]], [1888, 1882])
        self.assertEqual(paths[1923, 0][19].hook[1], 4)
        self.assertIsNone(paths[1923, 0][36].hook)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_CLOCK_BUILD"), "Needs the pinned .NET 9 test build")
    def test_all_managed_visits_and_preserved_mismatches(self):
        lines = study.managed(Path(os.environ["XSHARP_TEST_CLOCK_BUILD"]))
        controls = study.parse(lines)
        self.assertEqual(study.compare(self.result, controls), report())
        # A transient change that preserves final coordinates and HP must still fail.
        bad = copy.deepcopy(controls)
        path = bad[0][1888, 1, 7]
        path[16] = path[16]._replace(debit=0)
        with self.assertRaises(AssertionError):
            study.compare(self.result, bad)


if __name__ == "__main__":
    unittest.main()
