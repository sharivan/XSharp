"""P04. Checkpoint timing and the two-clock admission boundary in Gap Jumps."""

from copy import deepcopy
import csv
import gzip
import json
import os
from pathlib import Path
import unittest

import native_x2_wire_gap as gap


def receipt():
    return json.loads(gap.DEST.with_suffix(".json").read_bytes())


class DecoderClock(unittest.TestCase):
    def test_two_interruptions_and_only_one_checkpoint_return(self):
        data = receipt()["decoded"]
        with (gap.BASE/"graphics-decode-cpu-gap.csv").open(encoding="utf-8") as stream:
            rows = [{k: int(v) for k, v in item.items()} for item in csv.DictReader(stream)]
        self.assertEqual(len(rows), data["checkpoints"])
        self.assertEqual(rows[0], data["first"])
        self.assertEqual([r for r in rows if r["start_frame"] != r["end_frame"]], data["split"])
        self.assertEqual([r for r in rows if r["returning_from_scheduler"]], [data["resumed"]])
        self.assertEqual([r["remaining"] for r in data["split"]], [32, 0])

    def test_continuous_spans_and_refreshes(self):
        decoded = receipt()["decoded"]
        with gzip.open(gap.BASE/"snes-ntsc-refresh-gap.csv.gz", "rt", encoding="utf-8") as stream:
            rows = list(csv.DictReader(stream))
        self.assertEqual(len(rows), decoded["clocks"])
        self.assertEqual([sum(int(r[key]) for r in rows)
                          for key in ("intrinsic_master_cycles", "elapsed_master_cycles")], decoded["totals"])
        waits = [int(r["elapsed_master_cycles"])-int(r["intrinsic_master_cycles"]) for r in rows]
        self.assertEqual(set(waits), {0, 40})
        self.assertEqual(waits.count(40), 243)
        source = json.loads((gap.BASE/"snes-ntsc-refresh-gap-source.json").read_bytes())
        self.assertEqual(source["continuous_spans"], decoded["spans"])
        hits = {int(r["master_cycles"]): r for r in rows}
        for span in decoded["spans"]:
            r = hits[span["start_cycle"]]
            self.assertEqual((span["start_cycle"]+span["physical_origin"]) % 1364, int(r["horizontal_master_cycles"]))
            self.assertEqual(span["start_scanline"], int(r["scanline"]))

    def test_sep_final_cycle_and_post_ownership(self):
        baseline, bit, sep = receipt()["controls"]
        for trial in (bit, sep):
            sep_start = baseline["checkpoint"]+40+trial["delay"]
            self.assertEqual(sep_start, trial["checkpoint"])
            self.assertEqual(sep_start+22-6 >= 6, trial["resume"] == 0x8186)
        self.assertEqual(bit["poll"][2], bit["checkpoint"]+22+32-8)
        self.assertEqual(sep["poll"][2], sep["checkpoint"]+22-6)
        self.assertEqual(bit["players"], baseline["players"])
        self.assertEqual(sep["players"][1], baseline["players"][2])
        self.assertEqual(bit["posts"][-1], [0x8125, 0x60, 255])
        self.assertEqual(sep["posts"][-1], [0x8125, 0x60, 0])

    def test_report_and_altered_anchors(self):
        data = receipt()
        self.assertEqual(gap.render(data), gap.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for path in (("replaced", 0), ("engine", 0, "delta", 3), ("playback", "admissions"),
                     ("playback", "edges", 19, 6), ("playback", "selected", 1, "sites", 1, 1),
                     ("decoded", "handoff", 1, 3), ("decoded", "split", 0, "elapsed_master_cycles"),
                     ("decoded", "spans", 2, "physical_origin"), ("controls", 0, "checkpoint"),
                     ("controls", 1, "posts", 1, 2), ("controls", 2, "sites", 4, 1),
                     ("controls", 2, "players", 1, 0)):
            changed = deepcopy(data)
            node = changed
            for key in path[:-1]:
                node = node[key]
            node[path[-1]] += 1
            with self.subTest(path=path), self.assertRaises(ValueError):
                gap.verify(changed)


@unittest.skipUnless(os.getenv("XSHARP_TEST_SCENE_DIR") and os.getenv("XSHARP_TEST_ROM_X2"),
                     "Requires the private USA image and Gap Jumps recording")
class ContinuousGapClock(unittest.TestCase):
    def test_all_inputs_through_the_first_step_after_the_hold(self):
        root = Path(os.environ["XSHARP_TEST_SCENE_DIR"])
        self.assertEqual(gap.evidence(gap.moth.asm.load_game("X2"), root), receipt())


if __name__ == "__main__":
    unittest.main()
