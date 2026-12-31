"""B306 checks for the arm weapon selected by each side of the first contact."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_armadillo_order as order

BUILD = os.environ.get("XSHARP_TEST_ARMADILLO_BUILD")
DIGEST = "08d5078428f9890f6dced33b79461341a50cf5786df64e7c41861e12d198f729"


class OrderScope(unittest.TestCase):
    def test_two_sides_and_isolated_callback_controls(self):
        cases = set(order.cases())
        self.assertEqual(len(cases), 22)
        self.assertEqual({(x, seed) for x, seed, omit in cases if omit},
                         {(x, seed) for x in (54, -54) for seed in (3, 4)})
        report = order.PAGE.read_text(encoding="utf-8")
        for marker in (order.host.BUILD, order.host.REVISION, DIGEST):
            self.assertIn(marker, report)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 to the private image")
class ArmOrder(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = order.asm.load_game("X1")
        cls.native = order.native(cls.image)
        if BUILD:
            cls.observed = order.verify(cls.native, order.host.commands(BUILD, order.cases()))

    def test_native_t0_and_child_birth(self):
        self.assertEqual(sum(map(len, self.native.values())), 208)
        for side in (-1, 1):
            visits = self.native[80 * side, 4]
            self.assertEqual(visits[0].shots, (("W0", False, side * 64, -3), ("M", True, side * 57, 0)))
            self.assertEqual(visits[5].shots[2:], (("W4", False, side * 64, -3), ("W2", False, side * 64, -3)))
            self.assertEqual(visits[6].shots[2:], (("W4", True, side * 64, -3), ("W2", True, side * 64, -3)))
            self.assertNotIn("M", [s[0] for s in visits[11].shots])

    def test_four_claims_and_one_first_collision(self):
        for dx in (80, -80):
            for seed, rolls in ((4, [4]), (128, [1, 5]), (4096, [0, 0, 2, 9]), (3, [3, 3, 3, 3])):
                rows = self.native[dx, seed]
                self.assertEqual([(t, r.claim, r.roll) for t, r in enumerate(rows) if r.claim != "-"],
                                 list(zip((0, 6, 7, 8), ("M", "W0", "W4", "W2"), rolls)))
                self.assertEqual((len(rows) - 1, rows[-1].first), (13, "W0"))
                self.assertEqual(rows[-1].phase, "HurtStart" if seed == 3 else "CounterStart")

    def test_contact_and_threat_have_distinct_edges(self):
        for side in (-1, 1):
            for dx, t, first, phase in ((54, 0, "M", "WaitGuard"), (55, 9, "W0", "CounterStart"),
                                         (102, 17, "W0", "CounterStart"), (103, 17, "W0", "CounterStart")):
                rows = self.native[side * dx, 4]
                self.assertEqual((len(rows) - 1, rows[-1].first, rows[-1].phase), (t, first, phase))
                self.assertEqual([(i, r.claim) for i, r in enumerate(rows) if r.claim != "-"],
                                 [(8, "W0")] if dx == 103 else [(0, "M")])

    @unittest.skipUnless(BUILD, "Set XSHARP_TEST_ARMADILLO_BUILD to the trusted Release test directory")
    def test_managed_early_contact_and_omission(self):
        managed, early, digest = self.observed
        self.assertEqual(digest, DIGEST)
        self.assertEqual(sum(map(len, managed.values())), 212)
        for dx in (54, -54):
            self.assertEqual(early[dx, 4, 0], [order.Early("Other", 31, "M")])
            self.assertEqual(early[dx, 4, 1], [order.Early("None", 32, "-")])
            self.assertEqual(early[dx, 3, 1], [order.Early("None", 32, "M")])
            for seed in (3, 4):
                self.assertEqual(managed[dx, seed, 0], managed[dx, seed, 1])

    @unittest.skipUnless(BUILD, "Set XSHARP_TEST_ARMADILLO_BUILD to the trusted Release test directory")
    def test_regeneration(self):
        self.assertEqual(order.render(self.image, self.native, self.observed), order.PAGE.read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()
