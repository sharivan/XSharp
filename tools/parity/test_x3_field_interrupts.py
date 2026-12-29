"""Check the public Frost Shield time budget independently of the private movies."""
import json
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x3_interrupts as frost


def receipt():
    return json.loads((frost.DEST/"p02-frost-interrupt.json").read_bytes())


class Interrupts(unittest.TestCase):
    def test_render_and_all_eight_segments_on_each_path(self):
        data = receipt()
        doc = (frost.DEST/"p02-frost-interrupt.md").read_text(encoding="utf-8")
        self.assertEqual(doc, frost.render(data))
        self.assertEqual(sum(len(p["elapsed"]) for p in data["paths"]), 280)
        paths = {row["sample"]: row for row in data["paths"]}
        for i, counts, spill in ((733, [6, 135], [0, 17]), (789, [6, 152], [1, 152]),
                                  (827, [7, 101], [0, 0])):
            self.assertEqual((paths[i]["reads"], paths[i]["spill"]), (counts, spill))
        row = paths[733]
        self.assertEqual(row["enter"], [733, 234, 157])
        self.assertEqual(row["first"], [733, 218, 27])
        self.assertEqual(row["end"], [734, 226, 28])
        self.assertEqual(sum(row["elapsed"][:-1]), 335022)
        self.assertEqual(sum(row["elapsed"]), 345936)
        self.assertEqual(row["lead"] + sum(row["elapsed"]) + 138, 358856)
        self.assertEqual(sum(row["refresh"][:-1]), 245)

    def test_held_task_and_acknowledged_task_can_have_matching_task_fields(self):
        records = {r["sample"]: r for r in receipt()["boundaries"]}
        for i in (2911, 4012, 828):
            self.assertEqual([records[i][k] for k in ("task", "wait", "sp")], [2, 1, 0x134])
            expected = (0x8131, 0x37, 0) if i == 828 else (0x817F, 0x14, 255)
            self.assertEqual(tuple(records[i][k] for k in ("saved", "p", "post")), expected)
        self.assertEqual(records[788]["x"], 0x10D8)
        self.assertEqual([records[i]["saved"] for i in (734, 790)], [0x038DF0]*2)

    def test_reject_extra_busy_read_missing_refresh_and_shifted_vector(self):
        for group, index, key, item in (("paths", 14, "reads", 0), ("paths", 14, "refresh", 2),
                                        ("paths", 14, "elapsed", 5), ("paths", 14, "residual", None),
                                        ("paths", 14, "end", 0), ("boundaries", 1, "saved", None),
                                        ("boundaries", 4, "post", None)):
            data = receipt()
            row = data[group][index]
            if item is None:
                row[key] += 1
            else:
                row[key][item] += 1
            with self.subTest(group=group, field=key), self.assertRaises(ValueError):
                frost.validate_receipt(data)

    def test_refresh_order_wrap_and_ambiguity(self):
        first = dict(cycles=0, v=234, h=157)
        last = dict(cycles=286706, v=182, h=224)
        self.assertEqual(frost.refresh(first, last), 210)
        self.assertEqual(frost.refresh(first, dict(last, h=32)), 209)
        for bad in (dict(last, cycles=-1), dict(last, h=134), dict(last, cycles=262*1364)):
            with self.assertRaises(ValueError):
                frost.refresh(first, bad)


if __name__ == "__main__":
    unittest.main()
