"""Cross-check the two polar conversions, a host sample and command 13 against command 10."""
from copy import deepcopy
import json
import os
import unittest

import native_cx4_polar as polar


class PolarStudy(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data = json.loads((polar.DEST/"x2.json").read_text(encoding="utf-8"))
        cls.model = polar.model()

    def test_sweep_is_unique_and_the_stored_managed_digest_has_an_independent_check(self):
        head, velocity = polar.columns(self.model)
        self.assertEqual((len(set(polar.PAIRS)), len(set(polar.SPEEDS))), (433, 19))
        self.assertEqual((len(head), len(velocity)), (433, 9728))
        self.assertEqual(self.data["managedSha256"], polar.digest(self.model))
        polar.asm.verify(polar.documents(self.data), polar.DEST)
        for case, index, sample in (("polar-head", -1, False), ("polar-velocity", 0, 1)):
            malformed = deepcopy(self.model)
            malformed[case][0][index] = sample
            with self.assertRaises(ValueError):
                polar.columns(malformed)
        with self.assertRaises(ValueError):
            polar.columns({"polar-head": head})

    def test_unit_axis_wrapping_and_premature_mask_are_three_separate_cases(self):
        rows = self.data["headingDiff"]
        self.assertEqual(len(rows), 13)
        self.assertEqual([r for r in rows if tuple(r[:2]) in polar.LOCAL], [[-1, 0, 1, 1, 256], [1, 0, 1, 255, 0]])
        self.assertEqual([(x, y) for x, y, length, raw, cs in rows if raw & 511 == cs],
                         [(x, -1) for x in (100, 256, 512, 1023)])
        self.assertEqual(sum(tuple(r[:2]) in polar.WRAP for r in rows), 7)
        q = {(x, y): (n, offset) for x, y, n, offset in self.data["quotients"]}
        self.assertEqual([q[x, 0] for x in (-1, 0, 1, 2)], [(-1, 639), (1, 641), (-1, 639), (0, 640)])
        self.assertEqual(q[4095, 91], (1294, 910))
        self.assertEqual(self.data["visits"]["02:98"], 24*len(polar.PAIRS))
        self.assertEqual({k: v for k, v in self.data["branches"].items() if not all(v)}, {"02:92": [433, 0]})

    def test_negative_component_rounding_has_four_angles_and_four_speeds(self):
        rows = []
        for a, s, x, y in self.model["polar-velocity"]:
            vx, up = polar.component(a+128, s), polar.component(a, s)
            if (vx, up) != (x, y):
                rows.append([a, s, vx, up, x, y])
                self.assertEqual(abs(vx-x)+abs(up-y), 1)
        self.assertEqual(rows, self.data["velocityDiff"])
        self.assertEqual([(r[0], r[1]) for r in rows], [(a, s) for s in (323, 1984, 32767, -32768)
                                                       for a in (239, 272, 367, 400)])
        self.assertEqual(rows[0], [239, 323, -316, 63, -317, 63])

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_CX4") and os.environ.get("XSHARP_TEST_ROM_X2"),
                         "X2 USA image and private CX4 data ROM required")
    def test_execute_all_three_commands_and_the_actual_host_wrappers(self):
        image = polar.asm.load_game("X2")
        result = polar.measure(image, polar.data_rom(os.environ["XSHARP_TEST_CX4"]), self.model)
        self.assertEqual(result, self.data)
        self.assertEqual((len(result["searchlight"]), len(result["moth"])), (14, 35))
        self.assertEqual(result["searchlight"][-2:], [[100, -1, 16, 32, 512, 175, 0],
                                                       [100, -1, 4, 224, 512, 175, 0]])
        self.assertEqual([row[-2:] for row in result["moth"] if row[0] == 163],
                         [[-427, 925], [-427, 925], [1, 925], [-1, 925], [-1, 925]])


if __name__ == "__main__":
    unittest.main()
