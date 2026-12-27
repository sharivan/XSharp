"""Verify the private branch boundary, input pulse and stage-prefix evidence."""
from copy import deepcopy
import json
import os
from pathlib import Path
import sys
from tempfile import TemporaryDirectory
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_x3_pause_staging as live


class StagePrefix(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data = json.loads((live.DEST/"paired.json").read_bytes())

    def test_paired_samples_do_not_count_as_movie_playback(self):
        for name, text in live.documents(self.data).items():
            self.assertEqual((live.DEST/name).read_text(encoding="utf-8"), text)
        self.assertEqual(self.data["pairs"], 921)
        self.assertEqual(self.data["columns"], live.SNAPSHOT)
        for branch in live.CLOSE:
            b = self.data["branches"][branch]
            self.assertEqual((b["pairs"], b["callbacks"], b["distinctImages"]),
                             (307, 243, 107) if branch == "pulse" else (307, 237, 109))
            self.assertEqual(b["warnings"], [dict(waterboxHashMismatch=1, x11BadMatch=2)]*2)
            self.assertEqual(set(b["files"]), {*live.TRACES, "domains.csv", "frames.csv"})
            for d in (*b["files"].values(), b["pngListSha256"], b["rgbaListSha256"]):
                self.assertRegex(d, "^[0-9a-fA-F]{64}$")

    def test_equal_raw_pulse_is_mapped_only_on_the_unavailable_page(self):
        pulse, blocked, single = [live.frames(self.data, k) for k in ("pulse", "blocked", "single")]
        self.assertEqual([pulse[f]["raw"] for f in blocked], [r["raw"] for r in blocked.values()])
        self.assertEqual([f for f in blocked if pulse[f] != blocked[f]][0], 110)
        self.assertEqual([f for f in single if pulse[f] != single[f]][0], 126)
        self.assertEqual([q[126]["phase"] for q in (pulse, blocked, single)], [2, 4, 2])
        self.assertEqual([q[126]["pressed"] for q in (pulse, blocked, single)], [0, 4096, 0])
        self.assertEqual([q[127]["phase"] for q in (pulse, blocked, single)], [2, 4, 4])
        self.assertEqual([pulse[i]["pressed"] for i in (127, 159, 160, 161)], [0, 0, 4096, 0])
        self.assertEqual([q[160]["pressed"] for q in (blocked, single)], [0, 0])

    def test_prefix_precedes_completion_and_video_return_precedes_fade(self):
        for name, b in self.data["branches"].items():
            stage = b["expansions"][4]
            self.assertEqual((stage[0], stage[2]-stage[1], stage[3]), (14, 32, 19456))
            self.assertEqual(stage[2]-b["prefixAt"], 20)
            self.assertEqual(b["dma"][4], [b["close"]+20, 0x7F0000, 0x2E00, 0x1100])
            self.assertEqual(b["restore"]-b["dma"][4][0], 39)
            self.assertEqual(b["raster"][0], [0x7E226D, 233, 17, 0])
            self.assertEqual(b["raster"][2], [0x7E2271, 42, 86 if name == "pulse" else 85, 97114])
            self.assertLess(b["raster"][3][-1], b["raster"][4][-1])

    def test_bad_timestamps_invalid_inputs_and_shifted_dma_fail(self):
        for key in ("time", "mapped", "destination", "raster", "busy", "visit", "contrast"):
            data = deepcopy(self.data)
            b = data["branches"]["single"]
            if key == "time":
                b["transitions"][1][0] = 80
            elif key == "mapped":
                b["transitions"][1][4] ^= 4096
            elif key == "destination":
                b["dma"][4][-1] *= 2
            elif key == "raster":
                b["raster"][2][3] -= 1
            elif key == "busy":
                b["waitBusy"] = 0
            elif key == "visit":
                b["inputVisits"] += 1
            else:
                data["contrastToPulse"]["single"]["rows"] += 1
            with self.subTest(key=key), self.assertRaises(ValueError):
                live.validate(data)

    def test_input_script_identity_and_rejection_of_existing_directories(self):
        with TemporaryDirectory() as d:
            root = Path(d).resolve()
            for name, step in live.CLOSE.items():
                for mode in live.MODES:
                    script = live.script(root, mode, name)
                    self.assertEqual(script.count("memory.write_u8"), 2 if name == "blocked" else 0)
                    self.assertIn("movie.stop()", script)
                    self.assertIn(f"or (i=={step})", script)
                    self.assertEqual(script.count("joypad.set("), 1)
            with self.assertRaises(ValueError):
                live.script(root, "normal", "other")
            with self.assertRaises(ValueError):
                live.verify(dict.fromkeys(live.CLOSE, root))
            with patch.object(live.audit, "capture") as run, patch.object(live.audit, "inspect", return_value=("X3", 1363)), \
                    patch.object(live.audit, "digest", return_value=self.data["movieSha256"]), \
                    patch.object(live.sys, "platform", "linux"), self.assertRaises(ValueError):
                live.capture(root, Path("EmuHawk.exe"), root/"private.bk2", None, None, "normal", "pulse")
            run.assert_not_called()

    def test_replay_private_pair_checks_when_supplied(self):
        folders = {k: os.environ.get("XSHARP_TEST_X3_PAUSE_"+k.upper()) for k in live.CLOSE}
        if not any(folders.values()):
            self.skipTest("Private X3 pause runs are unavailable")
        self.assertTrue(all(folders.values()), "Supply all three X3 pause runs")
        ref = os.environ.get("XSHARP_TEST_X3_MIRROR_CLIMB")
        self.assertEqual(live.verify({k: Path(v) for k, v in folders.items()}, Path(ref) if ref else None), self.data)


if __name__ == "__main__":
    unittest.main()
