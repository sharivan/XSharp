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
        for phase in ("continuous", "continuation", "terminal"):
            with (Path(CLOCK) / "Frost Shield" / (phase + ".jsonl")).open() as stream:
                for line in stream:
                    task = json.loads(line)
                    memory = b64decode(task["Memory"], validate=True)
                    sweep = (task.get("CameraVisit") or {}).get("Sweep") or task.get("Restricted") or {}
                    for call in sweep.get("Display", {}).get("Ticks", ()):
                        before, after = call["Before"], call["After"]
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


if __name__ == "__main__":
    unittest.main()
