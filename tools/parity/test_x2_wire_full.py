"""P04. Full Wire Sponge scheduler and low-WRAM checks for X2 USA."""

from copy import deepcopy
import json
import os
from pathlib import Path
import unittest

import native_x2_wire_full as wire


def receipt():
    return json.loads(wire.DEST.with_suffix(".json").read_bytes())


class WireEndToEnd(unittest.TestCase):
    def test_decoder_can_handoff_within_a_field(self):
        case = receipt()[wire.seed.GAP]
        wire.verify(receipt())
        task = case["task"]
        self.assertEqual((len(task["edges"]), task["holds"], task["missing"]), (52, [2185], [2185]))
        self.assertEqual(len({e[1] for e in task["edges"]}), 35)
        self.assertEqual(sum(last-first+1 for first, last in case["worker"]["yields"]), 51)
        self.assertEqual([e[0]+1 for e in task["edges"] if e[0] >= 2186],
                         [2188, 2189, 2190, 2194, 2195, 2196, 2200, 2201, 2202, 2203])
        self.assertEqual([e[:7] for e in task["edges"] if e[1] == 0xB2DA], [
            [1761, 0xB2DA, -20, 10, 18, 0xB2DD, 112], [2184, 0xB2DA, 12, 42, 50, 0xB2DD, 144],
        ])

    def test_pending_post_can_follow_or_precede_the_command(self):
        case = receipt()[wire.seed.BASIC]
        task = case["task"]
        self.assertEqual(task["counts"]["players"], 6693)
        self.assertEqual([e[0]+1 for e in task["edges"] if e[0] in task["missing"]],
                         [2006, 2567, 2577, 2587, 2845])
        self.assertEqual([e[0]+1 for e in task["edges"] if e[0]+1 in task["missing"]], [2606, 2819])
        self.assertEqual(task["edges"][5], [2818, 0x7E26D4, 6788, 6824, 6832, 0xD2AA, 7126, 0])
        self.assertEqual(sum(last-first+1 for first, last in case["cost"]["scroll"]), 604)

    def test_pickup_is_a_distinct_gate(self):
        case = receipt()[wire.seed.BASIC]
        self.assertEqual([x[3:7] for x in case["heart"]], [
            [0, 0, 16, 16], [1, 6, 16, 16], [1, 6, 16, 16], [1, 6, 17, 17],
            [1, 6, 18, 18], [0, 6, 18, 18], [0, 0, 18, 18],
        ])
        self.assertEqual([x[-2:] for x in case["heart"]], [
            [7444, 210412], *([[6559, 210265]]*5), [7444, 210182],
        ])
        self.assertEqual(case["task"]["counts"]["admissions"]-case["cost"]["climate"]["07F771"], 89)
        self.assertEqual(case["hud"]["reads"], 8*7)

    def test_report_and_changed_controls(self):
        data = receipt()
        self.assertEqual(wire.render(data), wire.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        gap, basic = wire.NAMES
        for path in ((gap, "task", "edges", 0, 1), (gap, "worker", "delay", 0),
                     (gap, "worker", "calls", "819D/60"), (basic, "task", "edges", 5, 6),
                     (basic, "task", "counts", "players"), (basic, "cost", "hdma"),
                     (basic, "hud", "reads"), (basic, "cost", "climate", "07F771")):
            changed = deepcopy(data)
            value = changed
            for k in path[:-1]:
                value = value[k]
            value[path[-1]] += 1
            with self.subTest(path=path), self.assertRaises(ValueError):
                wire.verify(changed)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_WIRE_FULL") == "1" and os.getenv("XSHARP_TEST_ROM_X2")
                         and os.getenv("XSHARP_TEST_SCENE_DIR"), "Enable both long X2 Wire Sponge replays")
    def test_all_controller_inputs(self):
        actual = wire.evidence(wire.moth.asm.load_game("X2"), Path(os.environ["XSHARP_TEST_SCENE_DIR"]))
        self.assertEqual(actual, receipt())


if __name__ == "__main__":
    unittest.main()
