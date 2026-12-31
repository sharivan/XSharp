"""Short airport regression cases and optional validation of both longer routes."""
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_airport_scene as study


class AirportSceneRecord(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rows = json.loads(study.EVIDENCE.read_text(encoding="utf8"))

    def test_gate_contiguous_panels_and_camera(self):
        gate = self.rows["gate"]
        ranges = gate["gate"]
        self.assertEqual([t for a, b, *_ in ranges for t in range(a, b+1)], list(range(2834, 3047)))
        self.assertEqual([(a, n) for a, _, *rest, n in ranges if n], [(2835, 6), (2887, 6), (3046, 3)])
        for a, b, phase, image, action, pieces, priority, edits in ranges:
            for t in range(a, b+1):
                visible = 2835 <= t <= 2886 or 2963 <= t <= 3045
                self.assertEqual(pieces > 0, visible, t)
                self.assertEqual(priority, [3] if visible else [], t)
        self.assertEqual(gate["travel"], [[2835, 6010, 111, 6138, 239], [2887, 6010, 111, 6138, 239],
                                          [2962, 5976, 111, 6104, 239], [3046, 5976, 111, 6104, 239]])

    def test_rider_gap_does_not_restore_the_airborne_image(self):
        for branch in ("gate", "lower"):
            run = self.rows[branch]
            self.assertEqual(run["contact"], [[0, 1, 70, 0, 4, 1], [2, 16, 70, 0, 0, 0],
                                              [17, 349, 70, 0, 4, 1], [350, 410, 70, 4, 4, 1]])
            self.assertEqual(run["pose"][:2], [[0, 0, 70, 0, 27], [1, 80, 70, 0, 0]])
            self.assertEqual(run["pose"][-1], [761, 762, 0, 0, 0])
            self.assertEqual({r[-1] for r in run["pose"][1:]}, {0, 1, 2})
            self.assertEqual(run["movement"][-2:], [[16, 160, 0, 64, 0xD2A0, 18], [161, 410, 0, 64, 0xD2A0, 0]])
        self.assertEqual(self.rows["gate"]["pose"], self.rows["lower"]["pose"])

    def test_both_cannons_and_rounds_absent_until_weapon_check(self):
        self.assertEqual([r[:2] for r in self.rows["prefix"] if r[3]], [[2311, 2329], [2421, 2441]])
        self.assertEqual(self.rows["prefix"][-1], [2486, 2650, 0, 0, 1, 1])
        for key, capture in (("gate", 3201), ("lower", 2828)):
            self.assertEqual(self.rows[key]["start"], capture)
            self.assertEqual(self.rows[key]["cannon"], [[2651, capture + 762, 0, 0, 1, 1]])


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for X1 USA")
class AirportScene(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = study.asm.load_game("X1")
        cls.data = study.controls(cls.image)

    @classmethod
    def tearDownClass(cls):
        study.controls.cache_clear()

    def test_asymmetric_deck_and_presentation_cutoff(self):
        counts = {3: (24, 1793), 2: (21, 1703), 1: (21, 1631), 0: (18, 1559)}
        for t, y, attr, frame, n, left, right, extents in self.data["deck"]:
            self.assertEqual(attr, 0x6B)
            if t <= 160:
                self.assertGreaterEqual(y, 288)
                self.assertEqual((n, left, right, extents), (*counts[frame], 501, (-52, 38)))
            else:
                self.assertLess(y, 288)
                self.assertEqual((n, left, right, extents), (0, 0, 0, None))

    def test_priority_and_collision_change_together(self):
        self.assertEqual([r[0] for r in self.data["maps"]],
                         [0x7E33BC, 0x7E33DC, 0x7E33FC, 0x7E33BE, 0x7E33DE, 0x7E33FE])
        for i, (_, (closed, old), (opened, new)) in enumerate(self.data["maps"]):
            self.assertEqual((old, new), (0x3D if i < 3 else 0, 0))
            self.assertEqual(self.data["art"][opened], (1, 3, 256))
            self.assertEqual(self.data["art"][closed], (0, 7, 256) if i < 3 else (1, 3, 256))
        self.assertEqual([r[-1] for r in self.data["gate"]], [768]*6 + [512, 256, 96])

    def test_destroyed_body_and_fresh_scanner_have_different_claims(self):
        for n in (98, 100):
            self.assertEqual(self.data["columns"][n, False], (1, 129, 1))
            self.assertEqual(self.data["columns"][n, True], (0, 0, 1))
        self.assertEqual(self.data["restarts"], {1: ((3312, 0), 0), 2: ((6672, 0), 2)})

    def test_lift_survives_both_clears_with_no_cannon_or_shot(self):
        self.assertEqual(self.data["exits"], [(0x201, 0, 1, 1, 1), (0x201, 0x4FF, 1, 1, 1)])

    def test_report_and_metadata(self):
        source = study.EVIDENCE.read_text(encoding="utf8")
        route = json.loads(source)
        self.assertEqual(source, study._serialize(route))
        self.assertEqual(study.render(self.image, self.data, route), study.DEST.read_text(encoding="utf8"))


if __name__ == "__main__":
    unittest.main()
