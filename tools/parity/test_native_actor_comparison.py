"""Verify both decision points even after future managed corrections."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_actor_comparison as paired


class ActorComparison(unittest.TestCase):
    def setUp(self):
        self.n = dict(rider=[[125, 257, 2, t] for t in range(128, 124, -1)])
        self.m = dict(rider=[[125, 257, 0] for _ in range(4)], levels=[[0, 0, 0, 0] for _ in range(522)])

    def test_edges_and_positions_are_separate_observations(self):
        self.assertEqual(paired.analyze(self.n, self.m),
                         dict(managedFlashStart=[], decreasingLayoutTicks=[], differentPositions=[]))
        for t in (0, 1, 4, 8, 9):
            self.m["levels"][t][0] = 1
        self.m["levels"][7][1] = 0.75
        self.m["rider"][1][1] += 1
        self.m["rider"][-1][0] -= 1
        self.assertEqual(paired.analyze(self.n, self.m),
                         dict(managedFlashStart=[0, 4, 8], decreasingLayoutTicks=[8], differentPositions=[2, 4]))

    def test_compare_rejects_truncation_or_out_of_range_levels(self):
        for k in ("rider", "levels"):
            d = deepcopy(self.m)
            d[k].pop()
            with self.assertRaises(ValueError):
                paired.analyze(self.n, d)
        for bad in (False, -0.5, 1.01, float("nan"), float("inf")):
            self.m["levels"][3][1] = bad
            with self.assertRaises(ValueError):
                paired.analyze(self.n, self.m)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2") and os.environ.get("XSHARP_TEST_ROM_X3"),
                         "Set X2 and X3 USA images")
    def test_reference_is_replayed_with_current_native_sources(self):
        results = paired.recorded({g: paired.asm.load_game(g) for g in ("X2", "X3")})
        paired.asm.verify(paired.documents(results), paired.DEST)
        self.assertEqual(set(results["inputs"]), set(paired.FILES))
        n = results["native"]
        self.assertEqual(n["rider"], [[26240, 25600, 2, t] for t in range(128, 124, -1)])
        fade = n["defeat"]
        self.assertEqual(fade["flashStart"], [70, 80, 90, 162, 172, 182])
        self.assertEqual(len(fade["samples"]), 521)
        for t in fade["flashStart"]:
            self.assertEqual([r[:2] for r in fade["samples"][t:t+2]], [[32767, 32767]]*2)
            self.assertNotEqual(fade["samples"][t+2][0], 32767)
        self.assertEqual([r[:2] for r in fade["samples"][489:]], [[0x421*i]*2 for i in range(31, -1, -1)])


if __name__ == "__main__":
    unittest.main()
