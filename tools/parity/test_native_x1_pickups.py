"""Exercise all placed pickup visits and the one-dispatch delay before sub-tank persistence."""
from collections import Counter
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_pickups as pickups


class TankTests(unittest.TestCase):
    def test_deferred_managed_claim_can_match(self):
        hypothetical = dict(before=[0]*4, contact=[0]*4, repeated=[0]*4)
        native = dict(contact=dict(mask=0), following=dict(same=dict(mask=32)))
        result = pickups.compare(native, hypothetical)
        self.assertFalse(result["nativeMaskAtContact"])
        self.assertTrue(result["nativeMaskNextVisit"])
        self.assertFalse(result["managedOwnedAtContact"])
        for row in ([1, 2, 3, 4], [1, False, 1, 1], [1, 0, -1, 0], []):
            with self.subTest(row=row), self.assertRaises(ValueError):
                pickups.compare(native, dict(hypothetical, contact=row))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set X1 USA 1.0")
    def test_support_precedes_phase_and_tank_mask_waits_for_eligibility(self):
        data = pickups.recorded(pickups.asm.load_game("X1"))
        pickups.asm.verify(pickups.documents(data), pickups.DEST)
        self.assertEqual(set(data["inputs"]), set(pickups.FILES))
        rows = data["placements"]
        self.assertEqual(Counter(r["selector"] for r in rows), {2: 17, 5: 4, 11: 8})
        self.assertEqual(sum(len(r["visits"]) for r in rows), 268)
        for r in rows:
            visits = r["visits"]
            self.assertEqual(next(i for i, v in enumerate(visits) if v["floor"]), len(visits)-4)
            self.assertEqual(next(i for i, v in enumerate(visits) if v["phase"] == 4), len(visits)-3)
        state = data["claim"]
        self.assertEqual(state["contact"]["state"], [2, 6, 0])
        self.assertEqual((state["contact"]["mask"], state["contact"]["locks"]), (0, [0]*6))
        after = state["following"]
        self.assertEqual(after["same"], after["move"])
        self.assertEqual(after["same"]["subTanks"], [128, 0, 0, 0])
        self.assertEqual(after["same"]["locks"], [1]*6)
        for case in ("zeroHp", "full", "outside"):
            self.assertEqual(after[case]["mask"], 0)
            self.assertEqual(after[case]["locks"], [0]*6)


if __name__ == "__main__":
    unittest.main()
