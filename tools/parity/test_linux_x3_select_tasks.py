"""Check the X3 task waits independently of the static queue model."""
from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_x3_select_tasks as live


class TaskWaits(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data = json.loads((live.DEST/"observed.json").read_bytes())

    def test_documented_private_pairs(self):
        for name, text in live.documents(self.data).items():
            self.assertEqual((live.DEST/name).read_text(encoding="utf-8"), text)
        branches = self.data["branches"]
        self.assertEqual(sum(d["pairs"] for d in branches.values()), 755)
        self.assertEqual(sum(d["dmaWrites"] for d in branches.values()), 108)
        for d in branches.values():
            self.assertEqual(d["warnings"], [dict(waterboxHashMismatch=1, x11BadMatch=2)]*2)

    def test_progress_moves_only_the_common_packet_in_full_inventory(self):
        b = self.data["branches"]
        self.assertEqual(b["all"]["packets"][1:], b["later"]["packets"][:-1])
        self.assertEqual(b["all"]["grants"], b["later"]["grants"])
        self.assertEqual(b["all"]["packets"][0], [102, 0, 103, 56, 0x9CC4])
        self.assertEqual(b["later"]["packets"][-1], [288, 0, 289, 56, 0x9CC4])
        self.assertEqual([p[1] for p in b["some"]["packets"]], [4, 5, 3, 7])
        self.assertEqual([p[1] for p in b["all"]["packets"][1:]], [4, 1, 5, 6, 8, 3, 2, 7])

    def test_twenty_saves_restore_the_temporary_direct_page(self):
        for name, count in (("some", 4), ("all", 8), ("later", 8)):
            data = self.data["branches"][name]
            self.assertEqual(len(data["grants"]), count)
            self.assertEqual(data["completion"], 123 if name == "some" else 111)
            for start, end, bit, page, state, saved, restored, flags in data["grants"]:
                self.assertEqual((end-start, page, state, saved, restored), (1, 0x1E58, 0x102, 0x130, 0x135))
                self.assertEqual(flags, 0x74 if bit == 6 else 0x34)

    def test_reject_wrong_page_overflow_order_and_trace(self):
        for key, row, field, value in (("grants", 6, 7, 0x34), ("grants", 0, 3, 0),
                                       ("grants", 2, 1, 105), ("packets", 5, 1, 3),
                                       ("packets", 3, 3, 160), ("packets", 0, 4, 0x9CB2),
                                       ("files", None, "frames.csv", "bad")):
            data = deepcopy(self.data)
            table = data["branches"]["all"][key]
            (table if row is None else table[row])[field] = value
            with self.subTest(key=key, row=row, field=field), self.assertRaises(ValueError):
                live.validate(data)

    def test_replay_private_pairs(self):
        paths = {key: os.getenv("XSHARP_TEST_X3_SELECT_"+key.upper()) for key in live.SETUPS}
        if not any(paths.values()):
            self.skipTest("Set XSHARP_TEST_X3_SELECT_SOME, _ALL and _LATER for the six private runs")
        self.assertTrue(all(paths.values()), "Supply all three comparison directories")
        self.assertEqual(live.collect({key: Path(path) for key, path in paths.items()}), self.data)


if __name__ == "__main__":
    unittest.main()
