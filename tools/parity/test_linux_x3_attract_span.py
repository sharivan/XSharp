"""Check the aggregate, event attribution and optional full private X3 traces."""
import csv
import json
import os
from pathlib import Path
import sys
from tempfile import TemporaryDirectory
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_x3_attract as title
import linux_x3_attract_intro as intro
import linux_x3_attract_stop as end


def reference(name):
    return json.loads((title.DEST/(name+".json")).read_text(encoding="utf-8"))


class FirstAttract(unittest.TestCase):
    def test_opening_measures_the_extra_grants_and_preserves_the_high_byte(self):
        r = reference("intro")
        self.assertEqual(intro.describe(r), (title.DEST/"intro.md").read_text(encoding="utf-8"))
        self.assertEqual((r["frames"], r["callbacks"]), (783, 1037))
        self.assertEqual(r["dispatch"], [10812, 10888, 11563])
        self.assertEqual(r["received"], dict(savedY=0x400, logic=200, seed=10478, state=80))
        self.assertEqual(r["carriedY"], r["received"]["savedY"] | 255)
        self.assertEqual(r["sites"]["0780E4"], [11039, 11174, 48])
        self.assertEqual(r["sites"]["0780F5"], [11041, 11178, 48+len(r["delayedPolls"])])
        self.assertEqual(r["sites"]["078165"], [11436, 11561, 126])
        self.assertEqual(r["changes"]["vector"], [[10812, 0x23C0], [11039, 0x24AE], [11177, 0x23C0]])

    def test_one_handoff_frame_and_two_gaps_in_the_input_clock(self):
        a, b, prefix = map(reference, ("intro", "exit", "movie"))
        self.assertEqual(end.describe(b), (title.DEST/"exit.md").read_text(encoding="utf-8"))
        for k in ("romSha1", "cx4Sha1", "core", "coreFileSha256", "emuHawkSha256", "modes", "domains"):
            self.assertEqual(a[k], b[k])
            self.assertEqual(b[k], prefix[k])
        self.assertEqual(a["handoffSha256"], b["handoffSha256"])
        self.assertEqual(a["sites"]["0089EC"][:2], [prefix["loader"]]*2)
        self.assertEqual(b["comparedFields"], 183*18)
        self.assertEqual(b["prefixFrames"], prefix["frames"])
        self.assertEqual(b["comparedFields"], prefix["comparedFields"]+1)
        self.assertEqual((b["frames"], b["callbacks"], b["visits"]), (6768, 19596, 6594))
        self.assertEqual((b["first"], b["finalRead"], b["exitFrame"]), (11930, 18348, 18349))
        self.assertEqual(b["gaps"], [dict(frame=17667, afterRead=5737, visit=5912),
                                     dict(frame=17985, afterRead=6054, visit=6229)])
        self.assertEqual(b["calls"]+len(b["gaps"]), b["finalRead"]-b["first"]+1)
        self.assertEqual((b["cursorChanges"], b["terminalCursor"], b["terminalCounter"]), (398, 794, 0))
        self.assertEqual(b["transitions"]["phase"][-2:], [[18348, 6], [18349, 0]])
        self.assertEqual(b["verified"], b["calls"]*22-11-(b["calls"]-1))

    def test_exit_window_rejects_late_reads_and_inconsistent_frame_counters(self):
        from dataclasses import replace
        window = replace(end.EXIT, post=1)
        calls = [(1, "0089EC", -1, 0), (1, "008BE1", 0, 0), (1, "0588B2", 0, 1),
                 (1, "008D63", 0, 1), (1, "008DFA", 0, 1), (1, "end", 0, 1), (2, "end", 0, 1)]
        with TemporaryDirectory() as tmp:
            path = Path(tmp)/"states.csv"

            def parse(rows):
                with path.open("w", encoding="ascii", newline="") as f:
                    writer = csv.writer(f)
                    writer.writerow(window.columns)
                    for row in rows:
                        writer.writerow([*row, *([0]*(len(window.columns)-len(row)))])
                return title.read_states(path, window)

            self.assertEqual(len(parse(calls)), 7)
            for modified in (calls[:4]+calls[5:], calls[:-1], calls+[(3, "end", 0, 1)],
                             calls[:5]+calls[4:], calls[:-1]+[(4, "end", 0, 1)],
                             calls[:-1]+[(2, "end", 0, 1, 256)],
                             calls[:-1]+[(2, "0588B2", 0, 2), (2, "end", 0, 2)],
                             calls[:3]+[(1, "008D63", 0, 0)]+calls[4:]):
                with self.subTest(last=modified[-1]), self.assertRaises(ValueError):
                    parse(modified)

    def test_window_watches_and_pausing_are_independent(self):
        with TemporaryDirectory() as tmp:
            for window in (title.ENTRY, intro.INTRO, end.EXIT):
                folder = Path(tmp)/"run"
                a, b = [title.render(folder, mode, window) for mode in title.MODES]
                self.assertEqual(a.replace("local STEP=false", "local STEP=true"), b)
                self.assertIn("local STEP=true", b)
                self.assertIn("client.SetSoundOn(false)", a)
                self.assertIn("if STEP then client.pause() end", b)
                self.assertIn("cfg.FrameSkip==0", a)
                self.assertEqual(a.count("reads>0 and last==0"), int(window.stop is not None))
                self.assertIn(",".join(map(str, window.sites)), a)
                self.assertNotIn("@", a)
            with self.assertRaises(ValueError):
                title.render(Path(tmp)/"bad]]", "normal", end.EXIT)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X3_INTRO_PAIR"), "Private X3 opening pair required")
    def test_private_opening(self):
        actual = intro.verify(Path(os.environ["XSHARP_TEST_X3_INTRO_PAIR"]))
        self.assertEqual(actual, reference("intro"))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X3_EXIT_PAIR"), "Private X3 natural exit pair required")
    def test_private_natural_exit(self):
        actual = end.verify(Path(os.environ["XSHARP_TEST_X3_EXIT_PAIR"]))
        self.assertEqual(actual, reference("exit"))


if __name__ == "__main__":
    unittest.main()
