"""B95. Lower attachment in the synthetic continuation of Slope Jumps."""
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_x2_moth_parts as parts


def receipt():
    return json.loads(parts.DEST.with_suffix(".json").read_bytes())


class Report(unittest.TestCase):
    def test_profile_and_per_slot_mutations(self):
        self.assertEqual(parts.render(receipt()), parts.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        paths = ([("first",)] + [("attached", i) for i in range(10)] + [("counts", i) for i in range(7)] +
                 [("samples", i, j) for i in range(12) for j in range(8)] +
                 [("totals", name) for name in receipt()["totals"]])
        for path in paths:
            changed = receipt()
            node = changed
            for key in path[:-1]:
                node = node[key]
            node[path[-1]] += 1
            with self.subTest(field=path), self.assertRaises(ValueError):
                parts.verify(changed)

    def test_player_and_fixed_group_between_the_third_and_fourth_priorities(self):
        low = bytearray(8192)
        first, second, third = parts.slope.FIXED
        for d in (first, second, third, parts.PLAYER):
            low[d+14] = 129
        low[second] = low[third] = 1
        low[second+14] = 0
        queue = tuple((base, i+1) for i, base in enumerate(range(0x700, 0x880, 64)))
        self.assertEqual(parts.ordered(low, queue), (1, 2, 3, third, parts.PLAYER, 4, 5, 6))
        low[parts.PLAYER+14] = 0
        self.assertEqual(parts.ordered(low, queue), (1, 2, 3, third, 4, 5, 6))


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2") and os.getenv("XSHARP_TEST_SCENE_DIR"),
                     "Supply private X2 USA image and reference directory")
class Opening(unittest.TestCase):
    def test_private_replay_and_exact_command_order(self):
        actual = parts.evidence(load_game("X2"), Path(os.environ["XSHARP_TEST_SCENE_DIR"]))
        self.assertEqual(actual, receipt())


if __name__ == "__main__":
    unittest.main()
