"""B94. Natural marker admission, camera and occupancy controls in X2 USA."""
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_x2_moth_approach as route


class PublicReport(unittest.TestCase):
    @staticmethod
    def receipt():
        return json.loads(route.DEST.with_suffix(".json").read_bytes())

    def test_check_every_control_and_boundary(self):
        self.assertEqual(route.render(self.receipt()), route.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for path in (("origin",), ("first",), ("stages", 0, 1), ("stages", 7, -1),
                     ("selected", 2, 6), ("selected", 7, 7), ("selected", 10, 5),
                     ("controls", "16", 0, 3), ("controls", "17", 1, 2), ("controls", "jump", 1, 2)):
            data = self.receipt()
            ref = data
            for key in path[:-1]:
                ref = ref[key]
            ref[path[-1]] += 1
            with self.subTest(field=path), self.assertRaises(ValueError):
                route.verify(data)
        for name, value in self.receipt()["totals"].items():
            data = self.receipt()
            if isinstance(value, int):
                data["totals"][name] += 1
            else:
                data["totals"][name]["tiles"] += 1
            with self.subTest(total=name), self.assertRaises(ValueError):
                route.verify(data)

    def test_unchanged_recording_length_and_independent_synthetic_controls(self):
        self.assertEqual(route.slope.LAST, 568)
        buttons = [route.synthetic(i) for i in range(1, route.END+1)]
        self.assertEqual(buttons[:18], [304]+[256]*17)
        self.assertEqual([i for i, word in enumerate(buttons, 1) if word == 0x8000], [81, *range(404, 409)])
        self.assertEqual(buttons.count(0), 401)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2") and os.getenv("XSHARP_TEST_SCENE_DIR"),
                     "Supply private X2 USA image and reference directory")
class FollowUp(unittest.TestCase):
    def test_verified_recording_then_controller_only_follow_up(self):
        actual = route.evidence(load_game("X2"), Path(os.environ["XSHARP_TEST_SCENE_DIR"]))
        self.assertEqual(actual, PublicReport.receipt())


if __name__ == "__main__":
    unittest.main()
