"""X1 scene-profile checks. The managed comparison uses its own explicit CLI."""
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_x1_scene_scroll as scene


def sequence():
    movement = [(8 * i, i) for i in range(1, 785)]
    rows = [(64 * i, 8 * i, 0x800 + ((i + 28) % 64) * 32) for i in range(1, 99)]
    return movement, rows


class ProgressionFormat(unittest.TestCase):
    def test_every_interior_move_and_clear_address_must_match(self):
        moves, rows = sequence()
        result = scene.compact(moves, rows, 6274)
        self.assertEqual((result["firstClear"], result["lastClear"], result["moves"]), (64, 6272, 784))
        # Disturb a single intermediate offset without changing the end.
        moves[301] = (moves[301][0], 301)
        with self.assertRaises(ValueError):
            scene.compact(moves, rows, 6274)
        moves, rows = sequence()
        # Crossing 36 wraps the clear address to the start of the map.
        self.assertEqual(rows[35][2], 0x800)
        rows[35] = (*rows[35][:2], 0x1000)
        with self.assertRaises(ValueError):
            scene.compact(moves, rows, 6274)

    def test_reject_missing_row_or_tail_and_early_extra_wait(self):
        moves, rows = sequence()
        for changed, waits in ((rows[:-1], 6274), (rows, 6273)):
            with self.assertRaises(ValueError):
                scene.compact(moves, changed, waits)
        moves[25] = (moves[25][0] + 1, moves[25][1])
        with self.assertRaises(ValueError):
            scene.compact(moves, rows, 6274)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for X1 USA")
class SceneSchedule(unittest.TestCase):
    def test_entry_default_and_last_clock_residue_against_the_record(self):
        image = asm.load_game("X1")
        d = scene.request(image)
        self.assertEqual((d["address"], d["fileOffset"], d["length"]), ("84:E8C7", "0268C7", 602))
        stored = json.loads((scene.DEST / "timing.json").read_text(encoding="utf-8"))
        rows = {row["id"]: row["native"] for row in stored["cases"]}
        for index, expected in ((7, (57, 6267)), (8, (32, 3138)), (9, (4, 425))):
            config = d["cases"][index]
            profile = scene.original(image, config)
            self.assertEqual(profile, rows[config["id"]])
            self.assertEqual((profile["firstClear"], profile["waits"]), expected)

    def test_recorded_controller_progressions_and_controls(self):
        managed = scene.recorded(scene.DEST)
        for initial in range(8):
            row = managed[f"scene-{initial}"]
            self.assertEqual((row["firstMove"], row["movementStride"], row["step"]), (8 - initial, 8, 2))
            self.assertEqual((row["firstClear"], row["clearStride"], row["clears"]), (32 - initial, 32, 98))
            self.assertEqual(row["waits"], 3138 - initial)
        self.assertEqual(managed["scene-0"], managed["two-pixel"])
        self.assertEqual(managed["default"]["waits"], 425)
        self.assertEqual(len(managed["default"]["extraWaitAfterOffsets"]), 31)


if __name__ == "__main__":
    unittest.main()
