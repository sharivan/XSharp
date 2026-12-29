"""P01. Test mapper history, inclusive selector time and adjacent player calls."""
import json
import os
from pathlib import Path
import re
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_moth_switch as switch


def receipt():
    return json.loads(switch.DEST.with_suffix(".json").read_bytes())


class SelectorTests(unittest.TestCase):
    def test_markdown_and_cost_decomposition(self):
        data = receipt()
        self.assertEqual(switch.render(data), switch.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        ordinary, next_ordinary = data["MN"]
        change, held = data["MB"]
        self.assertEqual(sum(item[3] for item in change["calls"]), 18964)
        self.assertEqual(sum(d["hooks"] for d in [ordinary, change, next_ordinary, held]), 37)
        self.assertEqual(held["clocks"]-next_ordinary["clocks"], 86)
        self.assertEqual(held["selector"], next_ordinary["selector"])
        self.assertEqual((change["masks"][2::3], held["masks"][2::3]), ([0, 32], [0, 0]))
        self.assertEqual(data["controls"]["mapped"][:2], [ordinary["clocks"], ordinary["selector"][3]])
        self.assertEqual(data["controls"]["raw"][:2], [change["clocks"], change["selector"][3]])

    def test_inclusive_cost_uses_call_depth(self):
        rows = [(0x8BF5E, 222, 2), (0x8BD44, 268, 3), (0x8BD47, 282, 3),
                (0x8BD49, 313, 3), (0x8BF61, 355, 2)]
        self.assertEqual(switch.interval(rows, 0x8BF5E), [0x8BF5E, 0x8BD44, 0, 133, 4])
        for wrong in ((0x8BF62, 355, 1), (0x8BF63, 355, 2)):
            with self.assertRaisesRegex(ValueError, "caller"):
                switch.interval([*rows[:-1], wrong], 0x8BF5E)
        with self.assertRaisesRegex(ValueError, "nested"):
            switch.interval(rows[:1]+rows[-1:], 0x8BF5E)

    def test_detect_corrupt_measurements_and_forks(self):
        for field in ("masks", "cursor", "calls", "selector", "clocks", "hooks", "wall"):
            data = receipt()
            row = data["MB"][0]
            if field == "calls":
                row[field][1][3] -= 2
            elif isinstance(row[field], list):
                row[field][-1] += 1
            else:
                row[field] += 1
            with self.subTest(field=field), self.assertRaises(ValueError):
                switch.verify(data)
        for name in switch.SCENARIOS:
            data = receipt()
            data["controls"][name][1] += 2
            with self.subTest(name=name), self.assertRaisesRegex(ValueError, "input controls"):
                switch.verify(data)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Private USA X2 image")
    def test_headerless_offsets_widths_and_operands_in_the_report(self):
        asm = switch.game.moth.asm
        image = asm.load_game("X2")
        count = 0
        for line in switch.render(receipt()).splitlines():
            if not re.match(r"^\| \$[08]{2}:[0-9A-F]{4} \| \$[0-9A-F]{6} \| ", line):
                continue
            _, bus, offset, widths, text, _, _ = [cell.strip() for cell in line.split("|")]
            pc = int(bus[1:].replace(":", ""), 16)
            self.assertEqual(asm.offset(pc), int(offset[1:], 16))
            op = asm.decode(image, pc, *map(int, widths.split("/")))
            self.assertEqual(op.mnemonic+" "+op.operand.replace("$08:", "$"), text)
            count += 1
        self.assertEqual(count, 20)
        for site, target, *_ in receipt()["MB"][0]["calls"]:
            item = asm.decode(image, site, 16 if site == 0x8BF9D else 8, 16 if site == 0x8BF9D else 8)
            self.assertIn(item.mnemonic, ("JSR", "JSL"))
            self.assertEqual(int(item.operand[1:], 16)+(0x80000 if item.mnemonic == "JSR" else 0), target)


@unittest.skipUnless(os.getenv("XSHARP_TEST_MOTH_FULL") and os.getenv("XSHARP_TEST_SCENE_DIR"),
                     "Private USA X2 full inputs and normal captures")
class RestoredPlayer(unittest.TestCase):
    def test_first_player_from_both_archives_and_eight_counterfactuals(self):
        self.assertEqual(switch.evidence(Path(os.environ["XSHARP_TEST_MOTH_FULL"]),
                                         Path(os.environ["XSHARP_TEST_SCENE_DIR"])), receipt())


if __name__ == "__main__":
    unittest.main()
