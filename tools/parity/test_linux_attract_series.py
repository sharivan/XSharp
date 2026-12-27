"""Power-on checks for the three USA title demos. The optional inputs remain outside Git."""
import csv
import json
import os
from pathlib import Path
import sys
from tempfile import TemporaryDirectory
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_x1_attract as one
import linux_x1_attract_marker as detail
import linux_x2_attract as two
import linux_x3_attract as title
import linux_x3_attract_zero as zero


def reference(stem):
    return json.loads((title.DEST/(stem+".json")).read_text(encoding="utf-8"))


class TitleObservations(unittest.TestCase):
    def test_guides_match_measurements(self):
        for module, name in ((one, "x1-playback"), (two, "x2-playback"), (zero, "zero")):
            with self.subTest(name=name):
                data = reference(name)
                self.assertEqual(module.describe(data), (title.DEST/(name+".md")).read_text(encoding="utf-8"))
                self.assertNotIn("/workspace/", json.dumps(data))
                self.assertNotIn("buttons", json.dumps(data))

    def test_video_and_logic_counts_are_separate(self):
        a = reference("x1-playback")
        b = reference("x2-playback")
        c = reference("zero")
        p, q = a["playback"], a["detail"]
        self.assertEqual((p["callbacks"], q["callbacks"], p["cx4Sha1"], p["core"]), (0, 0, None, "Snes9x"))
        self.assertEqual(p["domains"], ["WRAM:131072", "VRAM:65536"])
        self.assertEqual(p["elapsed"], p["last"]+1-p["first"])
        self.assertEqual((p["inferredCalls"], p["holds"], p["elapsed"]), (8976, 611, 9587))
        self.assertEqual((p["added"], q["fire"]["extra"], q["fire"]["noRecoveryPulses"]), (93, 93, 88))
        self.assertEqual(q["checkpoint"]["slot"], 0x1D28)
        self.assertEqual(a["overlap"]["frames"], detail.LAST+1-detail.FIRST)
        self.assertEqual(a["overlap"]["fields"], q["frames"]*(len(one.BYTES)+len(one.WORDS)))
        self.assertEqual((b["calls"], b["active"], len(b["gaps"])), (5833, 5877, 44))
        self.assertEqual(b["gaps"], sorted(set(b["gaps"])))
        self.assertEqual((b["recovery"], b["nextSeed"], b["terminalHp"]), (0x8EEE, 0xAC9A, 2))
        self.assertEqual((b["setupFields"], b["lastFields"], b["verified"]), (6718, 26, 122483))
        self.assertEqual(c["pairs"]-sum(row["frames"] for row in c["overlap"].values()), c["distinctFrames"])
        meter, jobs, drop, fade = (c["windows"][k] for k in ("meter", "jobs", "drop", "fade"))
        self.assertEqual(meter["splitFrames"], [[17666, 17667], [17984, 17985]])
        self.assertEqual((meter["flaggedCycles"], meter["switchWrites"]), (2106, 12))
        self.assertEqual((jobs["polls"], jobs["grants"], len(jobs["checkpoints"])), (1567, 20, 17))
        self.assertEqual((drop["actorVisits"], drop["actorFields"], drop["fraction"]), (83, 996, 0xC2))
        self.assertEqual((fade["grantFields"], fade["blankFrame"], fade["playerClear"]), (217, 18379, 18381))

    def test_frame_end_is_mandatory_and_ordered_on_snes9x(self):
        with TemporaryDirectory() as folder:
            path = Path(folder)/"states.csv"
            for window in (one.DEMO, detail.WINDOW):
                def read(values):
                    with path.open("w", newline="", encoding="ascii") as stream:
                        out = csv.writer(stream)
                        keys = ["frame", "site", *window.bytes, *window.words]
                        out.writerow(keys)
                        for t, label, value in values:
                            sample = dict(frame=t, site=label, stage=3, index=6, scrollX=value)
                            out.writerow([sample.get(k, 0) for k in keys])
                    return one.read_states(path, window)
                first = (13800, "end", 65535)
                self.assertEqual(read([first])[0]["scrollX"], 65535)
                for sample in (first, (13802, "end", 0), (13801, "call", 0), (13801, "end", 65536)):
                    with self.assertRaises(ValueError):
                        read([first, sample])

    def test_x1_equal_duration_can_still_be_a_new_input(self):
        row = dict(counter=3, cursor=6, logic=255, frame=1)
        self.assertFalse(one.progression(row, dict(row, frame=2)))
        self.assertTrue(one.progression(row, dict(row, cursor=8, logic=0, frame=2)))
        self.assertTrue(one.progression(row, dict(row, counter=2, logic=0, frame=2)))
        for changed in (dict(logic=0), dict(cursor=8), dict(logic=1, counter=2)):
            with self.assertRaises(ValueError):
                one.progression(row, dict(row, frame=2, **changed))

    def test_x2_gap_rejects_an_advanced_clock_or_dispatch(self):
        a = dict(frame=1, site="end", visit=4, reads=1, phase=4, state=2, counter=3, cursor=0, oldSeed=55)
        b = dict(a, frame=2)
        call = dict(frame=1, site="00E28B")
        rows = [call, a, b, dict(call, frame=3), dict(b, frame=3, visit=5, reads=2)]
        self.assertEqual(two.gaps(rows), ([1, 3], [2]))
        for modified in (rows+[call], rows+[dict(b, site="008E21")], rows[:2]+[dict(b, reads=2)]+rows[3:]):
            with self.assertRaises(ValueError):
                two.gaps(modified)

    def test_x3_rejects_a_missing_pause_or_changed_remaining_word(self):
        holds = [(i*75+80, i, i+10, i+20, 3*i, 0) for i in range(17)]
        cpu = {"reader": dict(pauses=holds, entries=20, polls=1567, counts=(3, 5, 17))}
        rows = [dict(site="00818F", frame=16243+i, reads=p, counter=k, selector=s, fb=n)
                for p, i, k, s, n, _ in holds]
        for site, count in (("008187", 1567), ("00B762", 3), ("00B7DD", 5), ("00B1FC", 1)):
            rows.extend([dict(site=site)]*count)
        self.assertEqual(zero.check_jobs(rows, cpu)["grants"], 20)
        for bad in (rows[1:], [dict(rows[0], fb=2)]+rows[1:], rows[:-1]):
            with self.assertRaises(ValueError):
                zero.check_jobs(bad, cpu)

    def test_overlap_uses_wram_location_and_width_instead_of_column_label(self):
        a = title.Window((), dict(level=0xB3), dict(scroll=0xB4), 1, 0)
        b = title.Window((), dict(brightness=0xB3, level=0xB4), {}, 1, 0)
        left = (a, {1: (dict(level=2, scroll=1024), "ram", "png")})
        def right(v=2, ram="ram", png="png"):
            return (b, {1: (dict(brightness=v, level=0), ram, png)})
        self.assertEqual(title.common_frames(left, right())["fields"], 1)
        for changed in (right(1), right(ram="next"), right(png="new"), (b, {})):
            with self.assertRaises(ValueError):
                title.common_frames(left, changed)

    def test_scripts_differ_only_in_pausing(self):
        with TemporaryDirectory() as folder:
            run = Path(folder)/"pass"
            for win, renderer in [(one.DEMO, one.render), (detail.WINDOW, detail.render), (two.DEMO, title.render),
                                  *((win, zero.render) for win in zero.WINDOWS.values())]:
                start, pause = [renderer(run, mode, win) for mode in title.MODES]
                self.assertEqual(start.replace("local STEP=false", "local STEP=true"), pause)
                self.assertIn("local STEP=true", pause)
                self.assertNotIn("@", start)
                self.assertIn("client.SetSoundOn(false)", start)
                self.assertIn("cfg.FrameSkip==0", start)
                if win.game == "X1":
                    self.assertIn("Snes9x", start)
                    self.assertNotIn("event.onbus", start)
                else:
                    self.assertIn("BSNESv115+", start)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_X1_TITLE_PAIR") and os.getenv("XSHARP_TEST_X1_MARKER_PAIR"),
                         "Private X1 demonstration and checkpoint pairs required")
    def test_private_x1(self):
        self.assertEqual(one.verify(Path(os.environ["XSHARP_TEST_X1_TITLE_PAIR"]),
                                    Path(os.environ["XSHARP_TEST_X1_MARKER_PAIR"])), reference("x1-playback"))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_X2_TITLE_PAIR"), "Private X2 demonstration pair required")
    def test_private_x2(self):
        self.assertEqual(two.verify(Path(os.environ["XSHARP_TEST_X2_TITLE_PAIR"])), reference("x2-playback"))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_X3_ZERO_ROOT") and os.getenv("XSHARP_TEST_X3_EXIT_PAIR"),
                         "Private X3 switch and exit observations required")
    def test_private_x3(self):
        root = Path(os.environ["XSHARP_TEST_X3_ZERO_ROOT"])
        sources = {k: Path(os.environ.get("XSHARP_TEST_X3_ZERO_"+k.upper(), root/k)) for k in zero.WINDOWS}
        self.assertEqual(zero.verify(sources, Path(os.environ["XSHARP_TEST_X3_EXIT_PAIR"])), reference("zero"))


if __name__ == "__main__":
    unittest.main()
