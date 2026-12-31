"""Receipt, negative tests and optional two-run check for the private X2 recording."""
import copy
import csv
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_x2_crystal_display as clocks


class CrystalDisplay(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.evidence = json.loads(clocks.PAGE.with_suffix(".json").read_bytes())

    def test_report_matches_its_receipt(self):
        self.assertEqual(clocks.render(self.evidence), clocks.PAGE.with_suffix(".md").read_text(encoding="utf8"))
        self.assertEqual(len(set(self.evidence["evidence"]["displays"])), 24)

    def test_reject_changed_receipts(self):
        for key, wrong in (("count", 917), ("wram", "0"*64), ("trace", "1"*64), ("displays", [])):
            altered = copy.deepcopy(self.evidence)
            altered["evidence"][key] = wrong
            with self.subTest(key=key), self.assertRaises(ValueError):
                clocks.render(altered)

    def test_read_only_window_and_distinct_stepping(self):
        scripts = [clocks.script(Path("/private/example"), m) for m in clocks.power.MODES]
        for code in scripts:
            self.assertNotIn("memory.write", code)
            self.assertNotIn("joypad.set", code)
            self.assertIn("movie.getreadonly()", code)
            self.assertIn("if i==5820 then", code)
            self.assertIn("if i==6470 then", code)
        self.assertNotEqual(*scripts)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_CRYSTAL_DISPLAY"), "Private replay pair required")
    def test_replay_pair_and_rejected_callback(self):
        path = Path(os.environ["XSHARP_TEST_CRYSTAL_DISPLAY"]).resolve()
        self.assertEqual(clocks.paired(path), self.evidence)
        with (path/"normal"/"sites.csv").open(encoding="ascii", newline="") as stream:
            _, *data = csv.reader(stream)
        lines = [list(map(int, r)) for r in data]
        for pc, key in ((0x01D65F, "lock"), (0x019E9B, "timer"), (0x019EE2, "phase"), (0x08DF86, "gate")):
            changed = [r[:] for r in lines]
            target = next(r for r in changed if r[1] == pc)
            target[clocks.COLUMNS.index(key)] ^= 1
            with self.subTest(pc=pc), self.assertRaises(ValueError):
                clocks.validate_sites(changed)


if __name__ == "__main__":
    unittest.main()
