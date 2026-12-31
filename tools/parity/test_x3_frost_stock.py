"""P02 weapon-state and timing controls on either side of the stocked switch."""
from copy import deepcopy
import json
import os
from pathlib import Path
import unittest

import native_x3_frost_stock as study


def saved():
    return json.loads(study.DEST.with_suffix(".json").read_bytes())


class Checks(unittest.TestCase):
    def test_switches_and_idle_neighbors(self):
        data = saved()
        self.assertEqual(study.render(data), study.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        visits = data["visits"]
        self.assertEqual([sum(item["costs"]) for item in visits], [1186, 19952, 12984, 1186])
        self.assertEqual([sum(item["instructions"]) for item in visits], [48, 715, 464, 48])
        self.assertEqual(visits[1]["held"] | visits[2]["edge"], visits[2]["held"])
        self.assertEqual(visits[2]["held"], visits[3]["held"])
        self.assertEqual(visits[3]["edge"], 0)
        self.assertEqual([item["other"] for item in visits[1:3]], [1704, 1184])

    def test_only_the_altered_inputs_disagree(self):
        data = saved()
        rows = data["visits"][1:3] + data["variants"]
        differences = [[j for j, (x, y) in enumerate(zip(row["after"], managed, strict=True)) if x != y]
                       for row, managed in zip(rows, data["managed"], strict=True)]
        self.assertEqual(differences, [[], [], [4], [2, 3, 6]])
        self.assertEqual(rows[0]["before"], rows[2]["before"])
        self.assertEqual(rows[3]["after"][0:2], [201, 10])

    def test_ownership_and_energy_are_separate(self):
        checks = saved()["energy"]
        self.assertEqual({v & 0xC0 for v, *rest in checks}, {0, 64, 128, 192})
        for v, stop, cost, p in checks:
            empty = v & 63 == 0
            self.assertEqual(stop == "048054", empty)
            self.assertEqual(cost, 628 if empty else 680)
            self.assertEqual(bool(p & 2), empty)
            self.assertEqual(p & 0x30, 0x30)

    def test_rejects_interchanged_edges_and_double_counted_clocks(self):
        source = saved()
        for table, index, field, column in (
                ("visits", 1, "flags", 3), ("visits", 2, "nested", 1),
                ("visits", 1, "costs", 2), ("visits", 3, "after", 4),
                ("variants", 1, "after", 6), ("managed", 2, None, 4), ("energy", 1, None, 2)):
            with self.subTest(table=table, index=index, field=field):
                data = deepcopy(source)
                row = data[table][index]
                if field is not None:
                    row = row[field]
                row[column] ^= 2
                with self.assertRaises(ValueError):
                    study.verify(data)
        for name in ("held", "edge"):
            data = deepcopy(source)
            data["visits"][1][name], data["visits"][2][name] = (
                data["visits"][2][name], data["visits"][1][name])
            with self.assertRaises(ValueError):
                study.verify(data)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X3_STOCK_BUILD"), "Needs the private Release build")
    def test_compiled_transfer(self):
        data = saved()
        self.assertEqual(study.comparison(data, os.environ["XSHARP_TEST_X3_STOCK_BUILD"]), data["managed"])

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3") and os.environ.get("XSHARP_TEST_X3_CAPTURES"),
                         "Needs X3 USA and the private P02 capture")
    def test_continuous_and_isolated_switches(self):
        image = study.fp.asm.load_game("X3")
        root = Path(os.environ["XSHARP_TEST_X3_CAPTURES"])
        rows = list(study.traces(image, root))
        data = saved()
        for key in ("build", "comparison", "managed"):
            del data[key]
        self.assertEqual(study.native(image, rows), data)
        i, instructions, memory = rows[1]
        for site in (0x04B043, 0x04B04B, 0x04B7FB):
            with self.subTest(site=site):
                j = next(j for j, row in enumerate(instructions) if row[0] == site)
                changed = instructions.copy()
                pc, t, registers = changed[j]
                changed[j] = pc, t, (*registers[:5], registers[5] ^ (0x40 if site == 0x04B043 else 2), registers[6])
                if site == 0x04B04B:
                    changed[j+1] = (0x04B04D, *changed[j+1][1:])
                with self.assertRaises(ValueError):
                    study.summarize(i, changed, memory)


if __name__ == "__main__":
    unittest.main()
