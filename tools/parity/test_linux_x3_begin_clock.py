"""Recorder and receipt safeguards. No emulator runs in this module."""
from pathlib import Path
import tempfile
import unittest
from unittest.mock import patch

import linux_x3_begin_clock as recorder


class Capture(unittest.TestCase):
    def test_the_three_passes_never_modify_input_or_record_peripheral_data(self):
        for mode in recorder.live.MODES:
            for name in recorder.ROUTES:
                with self.subTest(name=name, mode=mode):
                    text = recorder.script(Path("example"), name, mode)
                    self.assertIn("movie.getreadonly()", text)
                    self.assertIn("client.SetSoundOn(false)", text)
                    self.assertNotIn("joypad.set", text)
                    self.assertNotIn("memory.write", text)
                    self.assertNotIn("event.onmemoryread", text)
                    self.assertNotIn("@POINTS@", text)
                    if name == "vectors":
                        self.assertIn("(1<=i and i<=75)", text)
                    else:
                        self.assertIn("(39<=i and i<=74)", text)
                    if name == "xc3count":
                        self.assertIn("if emu.framecount()<38 then return end", text)
                        self.assertEqual(text.count("times:close()"), 1)
                        for pc in recorder.clock.SITES:
                            self.assertIn(hex(pc), text)
                    else:
                        self.assertNotIn("counts.csv", text)

    def test_a_missing_or_extra_vector_prevents_release_of_the_clock_logs(self):
        with tempfile.TemporaryDirectory() as d:
            path = Path(d)
            for frames in (range(1, 75), [*range(1, 76), 75]):
                events = [dict(frame=f, pc=recorder.clock.VECTOR) for f in frames]
                with patch.object(recorder.live, "paired", return_value=(events, {})):
                    with self.assertRaisesRegex(ValueError, "vector"):
                        recorder.verify(path, path)

    def test_a_shift_between_paired_measurements_is_rejected(self):
        events = [dict(frame=f, pc=recorder.clock.VECTOR) for f in range(1, 76)]
        with tempfile.TemporaryDirectory() as d:
            base = Path(d)
            with (patch.object(recorder.live, "paired", return_value=(events, {})),
                  patch.object(recorder.clock, "samples", side_effect=(
                      [dict(pc=recorder.clock.VECTOR, cycles=400)],
                      [dict(pc=recorder.clock.VECTOR, cycles=401)]))):
                with self.assertRaisesRegex(ValueError, "timing changed"):
                    recorder.verify(base, base)

    def test_capture_never_replaces_a_prior_run(self):
        with tempfile.TemporaryDirectory() as d:
            base = Path(d)
            with self.assertRaisesRegex(ValueError, "new"):
                recorder.capture(base, None, None, None, None)


if __name__ == "__main__":
    unittest.main()
