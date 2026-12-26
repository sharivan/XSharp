"""Surface jump inputs, map controls and historical .NET 9 measurements."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_surface_jump as probe
from test_x3_bank01_pickups import foreground


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class SurfaceJumpComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.native = probe.native()
        cls.rows, cls.hashes = probe.visits.recorded(probe.DEST, probe.CASES)
        cls.data = probe.analyze(cls.native, cls.rows)

    def test_reproduce_all_rows(self):
        self.assertEqual((sum(map(len, self.native.values())), sum(map(len, self.rows.values()))), (483, 483))
        probe.asm.verify(probe.documents(self.native, self.rows, self.hashes), probe.DEST)

    def test_translated_material_window_matches_the_original_foreground(self):
        p = foreground(probe.asm.load_game("X3"), 4, 4)
        p.d = 0x09D8
        p.put(p.d + 41, 0, 2)
        for x in (2648, 2664, 2680):
            p.put(p.d + 5, x, 2)
            for y in range(880, 1057, 16):
                p.put(p.d + 8, y, 2)
                p.run(0x04BE4F)
                self.assertEqual(p.a & 255, 0 if y < 960 else 14 if y == 960 else 13)

    def test_distinguish_collision_box_overlap_from_pure_water(self):
        for y in (912, *range(936, 1001), 1024):
            detail = self.data[f"hold{y}"]
            a, b = detail["cpu"], detail["managed"]
            self.assertEqual(a["selected"], int(944 <= y <= 975), y)
            self.assertEqual(a["firstRise"], 3 if 944 <= y <= 975 else None, y)
            self.assertEqual(b["mask"], 0 if y < 944 else 48 if y < 993 else 16, y)
            self.assertEqual(b["surface"], int(y >= 944), y)
            self.assertEqual(b["exact"], int(944 <= y <= 992), y)
            self.assertEqual(b["firstRise"], 1 if y >= 944 else None, y)
        self.assertEqual(sum(len(row["unequalY"]) for row in self.data.values()), 430)

    def test_launch_and_pulse_have_distinct_timing(self):
        for key in ("hold950", "tap950"):
            a, b = self.data[key]["cpu"], self.data[key]["managed"]
            self.assertEqual((a["launch"], a["firstImpulse"], b["firstImpulse"]), (2, 2, 0))
            self.assertEqual((a["firstMotion"], b["firstMotion"]), (3, 1))
        self.assertEqual(tuple(self.data["tap950"][s]["firstRise"] for s in ("cpu", "managed")), (None, None))
        self.assertEqual(tuple(self.data["hold950"][s]["endDeltaY"] for s in ("cpu", "managed")), (-4812, -7175))
        self.assertEqual(tuple(self.data["none950"][s]["firstImpulse"] for s in ("cpu", "managed")), (None, None))
        self.assertEqual(self.data["hold912"]["unequalY"], [])
        self.assertEqual(self.data["hold912"]["unequalVY"], [])
        self.assertEqual(self.data["hold943"]["unequalY"], [1, 2, 3, 4, 5, 6])

    def test_unmatched_controls_or_a_missed_press_invalidate_the_comparison(self):
        changed = deepcopy(self.rows)
        changed["hold950"][1][0] = 0
        with self.assertRaisesRegex(ValueError, "visit 1"):
            probe.analyze(self.native, changed)
        for field, pattern in (("press", "input"), ("floor", "floor"), ("x", "horizontal")):
            broken = deepcopy(self.rows)
            broken["tap950"][0][probe.MANAGED.index(field)] ^= 1
            with self.assertRaisesRegex(ValueError, pattern):
                probe.analyze(self.native, broken)
        broken = deepcopy(self.rows)
        del broken["hold1024"]
        with self.assertRaisesRegex(ValueError, "Missing"):
            probe.analyze(self.native, broken)


if __name__ == "__main__":
    unittest.main()
