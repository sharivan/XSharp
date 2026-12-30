"""P02 checks for the full Frost Shield post survey."""
from collections import Counter
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x3_frost_interrupts as survey


def receipt():
    return json.loads(survey.DEST.with_suffix(".json").read_bytes())


class FrostDecisions(unittest.TestCase):
    def test_all_classes_and_regeneration(self):
        data = receipt()
        rows = survey.verify(data)
        self.assertEqual(survey.DEST.with_suffix(".md").read_text(encoding="utf-8"), survey.render(data))
        self.assertEqual(len(rows), 22)
        self.assertEqual([r["display"] for r in rows if not r["post"]], [828])
        self.assertEqual([r["display"] for r in rows if r["pc"] == 0x817F], [2911, 4012])
        self.assertEqual(sum(r["pc"] == 0x038DF0 for r in rows), 8)
        self.assertEqual(Counter(r["live"] for r in rows if "live" in r), {True: 10, False: 1})
        self.assertEqual(sum(len(survey.live.selected(k)) for k in ("CB", "CC", "CF")), 287)

    def test_previous_and_next_slot_and_the_temporary_directory_index(self):
        rows = {r["display"]: r for r in survey.verify(receipt())}
        for i, x, old, live in ((757, 27, 0xD98, True), (778, 0x1318, 0x1358, False),
                                (788, 0x10D8, 0x10D8, True), (4337, 96, 0x18F8, True)):
            row = rows[i]
            self.assertEqual((row["x"], row["old"], row["live"]), (x, old, live))
        self.assertEqual((rows[778]["index"], rows[778]["count"]), (1, 4))
        self.assertEqual((rows[788]["accepted"], rows[788]["retries"], rows[788]["cost"]), (58, 42, 5298))

    def test_reject_wrong_stack_location_directory_or_task_phase(self):
        for i, k, v in ((757, "x", 0xD98), (757, "group", 10), (4337, "sp", 0x12D),
                        (778, "x", 0x1358), (778, "live", True), (778, "status", 0xA5),
                        (778, "index", 2), (788, "rti", 0), (788, "cost", 5296),
                        (828, "post", 255), (2911, "sp", 0x12B), (4012, "status", 0x34)):
            data = receipt()
            row = next(r for r in data["frost"]["decisions"] if r["display"] == i)
            row[k] = v
            with self.subTest(display=i, key=k), self.assertRaises(ValueError):
                survey.verify(data)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Private X3 USA image")
    def test_every_saved_instruction_in_the_pinned_revision(self):
        survey.verify(receipt(), survey.cat.asm.load_game("X3"))


if __name__ == "__main__":
    unittest.main()
