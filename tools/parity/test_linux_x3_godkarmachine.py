"""Optional consecutive-frame evidence for the supplied X3 USA capture pairs."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_x3_godkarmachine as live


# Consecutive BSNES presentations and complete memory-domain digests.
# The XSharp integration tests separately exercise the corresponding rules.
EXPECTED = {
    "fusion": ("36a138d55469662f62671625a8acc702662f9f02381daddbae10ef81cd6c3866",
               "49260a7e33a576a7218cb7d3576acec9409e0f0370864cac3b2a4a84df3b38c4"),
    "damage": ("44f5253e98c7bf30cb7b6d35524a3fabf0df8a50cb98a2a730fdf096b0a1ad5c",
               "a870f20c157e9bd3360eabb3d37fd8f12e5c9e45b3c0084a750aa7963e0027e4"),
}


class FusionCapture(unittest.TestCase):
    def test_both_runs_use_the_same_inputs_and_core(self):
        import tempfile
        with tempfile.TemporaryDirectory() as folder:
            path = Path(folder)
            for trial in live.TRIALS:
                normal = live.script(path, "normal", trial)
                paused = live.script(path, "paused", trial)
                self.assertEqual(normal, paused.replace("local STEP=true", "local STEP=false"))
                self.assertIn("BSNESv115+", normal)
                self.assertIn("assert(emu.framecount()==n", normal)
                self.assertIn("client.speedmode(100)", normal)
                self.assertIn("client.SetSoundOn(false)", normal)
                self.assertNotIn("@SITES@", normal)
                self.assertNotIn("@FIRE@", normal)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_X3_FUSION"), "Requires private BSNESv115+ captures")
    def test_capture_pairs(self):
        folder = live.private(Path(os.environ["XSHARP_TEST_X3_FUSION"]))
        for trial, bounds in live.TRIALS.items():
            with self.subTest(trial=trial):
                normal, paused = [folder / trial / mode for mode in live.MODES]
                result = live.compare(normal, paused, *bounds)
                self.assertEqual(result["count"], 2201 if trial == "fusion" else 361)
                self.assertEqual(EXPECTED[trial], (result["rgba"], result["hashes"]["samples.csv"]))
                self.assertEqual(8, len(live.check_audio(paused)["activeCursorUpdates"]))
                if trial == "fusion":
                    self.assertEqual(335, live.check_fusion(normal, bounds[0])["reveal"])
                    self.assertEqual([2782, 3008, 3103], live.check_waves(normal, bounds[0]))
                else:
                    self.assertEqual([2881, 2953], live.check_damage(normal, bounds[0])["hits"])


if __name__ == "__main__":
    unittest.main()
