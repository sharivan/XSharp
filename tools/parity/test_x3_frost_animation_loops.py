"""P02. Script transitions with a relative-word read on the US X3 CPU."""
from base64 import b64decode
from collections import Counter
import json
import os
from pathlib import Path
import unittest


CLOCK = os.environ.get("XSHARP_TEST_X3_CLOCK")


@unittest.skipUnless(CLOCK, "Requires the Frost Shield CPU projection")
class AnimationLoops(unittest.TestCase):
    def test_two_dash_cells_keep_the_same_image_and_recovery_advances_every_other_tick(self):
        counts = Counter()
        for memory, before, after in self.ticks():
            page = before["Page"]
            old, new = before["Pose"] & 127, after["Pose"] & 127
            if page == 0x9D8 and old == new and old in (55, 58):
                self.assertEqual((1, 1), (before["Timer"], after["Timer"]))
                self.assertEqual(before["Pointer"] + 3, after["Pointer"])
                self.assertEqual(0, before["Flags"] & 128)
                counts["adjacent"] += 1
            if page == 0x9D8 and (old, new) == (11, 12):
                self.assertEqual(0xCEFE, after["Pointer"])
                counts["walk"] += 1
            if 0x1518 <= page < 0x1818 and memory[page+10] == 2 and (3 <= old <= 5 or 7 <= old <= 9):
                if before["Timer"] == 2:
                    self.assertEqual((old, 1, before["Pointer"]), (new, after["Timer"], after["Pointer"]))
                    counts["waiting"] += 1
                elif before["Timer"] == 1:
                    self.assertEqual(2, after["Timer"])
                    repeat = (old, new) in ((4, 3), (8, 7))
                    self.assertEqual(repeat, bool(before["Flags"] & 128))
                    self.assertEqual(before["Pointer"] + (-9 if repeat else 3), after["Pointer"])
                    counts["loop" if repeat else "advance"] += 1
        self.assertEqual((40, 34, 41, 134), tuple(counts[k] for k in ("adjacent", "walk", "loop", "advance")))
        self.assertEqual(180, counts["waiting"])

    def test_relative_branches_require_a_known_script_transition(self):
        # Sheet and the two images identify the transition in these actors.
        # 4 -> 3 is an ordinary forward step of the platform's script.
        expected = {
            (0x00, 12, 3): 30,
            (0x09, 8, 4): 315,
            (0x09, 31, 0): 59,
            (0x10, 22, 20): 100,
            (0x20, 33, 11): 278,
            (0x6F, 21, 0): 12,
            (0x70, 21, 0): 18,
            (0x71, 21, 0): 41,
            (0x73, 4, 0): 30,
            (0x73, 4, 3): 212,
        }
        seen = Counter()
        for memory, before, after in self.ticks():
            if before["Timer"] != 1:
                continue
            key = memory[before["Page"] + 22], before["Pose"] & 127, after["Pose"] & 127
            if key not in expected:
                continue
            relative = key != (0x73, 4, 3)
            self.assertEqual(relative, bool(before["Flags"] & 128))
            self.assertEqual(relative, after["Pointer"] < before["Pointer"])
            if not relative:
                self.assertEqual(before["Pointer"] + 3, after["Pointer"])
            seen[key] += 1
        self.assertEqual(expected, seen)

    @staticmethod
    def ticks():
        for phase in ("continuous", "continuation", "terminal"):
            with (Path(CLOCK) / "Frost Shield" / (phase + ".jsonl")).open() as stream:
                for line in stream:
                    task = json.loads(line)
                    memory = b64decode(task["Memory"], validate=True)
                    sweep = (task.get("CameraVisit") or {}).get("Sweep") or task.get("Restricted") or {}
                    for call in sweep.get("Display", {}).get("Ticks", ()):
                        yield memory, call["Before"], call["After"]


if __name__ == "__main__":
    unittest.main()
