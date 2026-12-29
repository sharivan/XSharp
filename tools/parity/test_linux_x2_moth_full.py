"""Regression controls for the last input of the two complete X2 entry runs."""
import csv
import os
from pathlib import Path
import sys
from tempfile import TemporaryDirectory
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_x2_moth_full as full


class CompleteMoth(unittest.TestCase):
    def test_last_input_guards_keep_the_original_short_runs_strict(self):
        for key, end in (("MN", 917), ("MB", 797)):
            self.assertEqual(full.live.selected(key+"ALL"), list(range(1, end+1)))
            self.assertEqual(full.live.selected(key), list(range(1, 496)))
            self.assertEqual(sorted(set(full.screens(key))), list(full.screens(key)))
            self.assertEqual(full.screens(key)[-2:], (end-1, end))
            for mode in full.live.MODES:
                previous = full.entry.script(Path("/tmp/control"), key, mode)
                script = full.script(Path("/tmp/control"), key, mode)
                self.assertNotIn("local last=", previous)
                self.assertIn("local LAST = 495", previous)
                self.assertIn(f"local LAST = {end}", script)
                self.assertIn('assert(movie.getreadonly(),"Writable movie")', script)
                self.assertIn("local last=i==LAST and movie.length()==i", script)
                self.assertIn("client.ispaused()==(STEP or i==0) or (last and not STEP and client.ispaused())", script)
                self.assertFalse(any(s in script for s in ("memory.write", "joypad.set", "savestate.load")))
                self.assertTrue(all(hex(pc) in script for pc in full.WORKERS+full.WEAPON))
                for changed in (script, previous+previous):
                    with self.assertRaisesRegex(ValueError, "guard"):
                        full.live.audit.through_last_input(changed)

    def test_private_destination_is_checked_before_the_sources(self):
        with TemporaryDirectory() as temp:
            root = Path(temp)
            (root/".git").mkdir()
            with self.assertRaisesRegex(ValueError, "outside Git"):
                full.collect(root, "MB", "normal", None, None, None, None, 1)
            (root/".git").rmdir()
            (root/"MB/normal").mkdir(parents=True)
            with self.assertRaisesRegex(ValueError, "outside Git"):
                full.collect(root, "MB", "normal", None, None, None, None, 1)

    def test_duplicate_end_missing_port_and_reordered_rows(self):
        with TemporaryDirectory() as temp:
            folder = Path(temp)

            def check(last=797, tick=3, bus=0x06420B, value=1):
                with (folder/"ports.csv").open("w", encoding="ascii", newline="") as stream:
                    writer = csv.DictWriter(stream, full.entry.WRITTEN)
                    writer.writeheader()
                    for i, b, v, t in ((0, 0, 0, 1), (496, 0x064300, 1, 2), (last, bus, value, tick)):
                        row = dict.fromkeys(full.entry.WRITTEN, 0)
                        row.update(frame=i, bus=b, value=v, cycles=t)
                        writer.writerow(row)
                return full.writes(folder, "MB")

            self.assertEqual([r["frame"] for r in check()], [0, 496, 797])
            for bad in (dict(last=796), dict(last=798), dict(bus=0), dict(tick=2), dict(value=256)):
                with self.subTest(bad=bad), self.assertRaises(ValueError):
                    check(**bad)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_MOTH_FULL") and os.getenv("XSHARP_TEST_SCENE_DIR"),
                         "Private complete Moth recordings")
    def test_independent_complete_inputs_and_both_capture_modes(self):
        for key, end in full.END.items():
            events, proof = full.paired(Path(os.environ["XSHARP_TEST_MOTH_FULL"]),
                                        Path(os.environ["XSHARP_TEST_SCENE_DIR"]), key)
            self.assertEqual(proof["samples"], end+1)
            self.assertEqual(proof["images"], len(full.screens(key)))
            self.assertEqual(len(full.entry.grouping(events, end)), end)
            self.assertEqual(sum(e["pc"] == 0x7E2000 for e in events), end)


if __name__ == "__main__":
    unittest.main()
