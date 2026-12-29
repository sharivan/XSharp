"""P04 counters, input edges and read-only power-on recorder safeguards."""
from copy import deepcopy
import json
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_x2_reset_movie as power


class PowerOn(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.receipt = json.loads(power.DEST.with_suffix(".json").read_bytes())

    def test_all_observations_include_the_pre_input_state(self):
        record = self.receipt
        self.assertEqual(record["inputs"] + 1, record["samples"])
        self.assertEqual(record["samples"], 7601)
        self.assertEqual(record["images"], 32)
        self.assertEqual(record["lag"], 43)
        self.assertEqual(record["wram"], "7DF82696ECE73ACBBCCD2D1C84FFB1EA8140C3E80953A33FE907E4649117A9A2")
        self.assertEqual(power.render(record), power.DEST.with_suffix(".md").read_text(encoding="utf-8"))

    def test_interrupt_publication_is_a_single_pending_byte(self):
        cpu = self.receipt["cpu"]
        self.assertEqual(cpu["vectors"] - cpu["starts"], 184)
        self.assertEqual(cpu["starts"], cpu["clears"])
        self.assertEqual(cpu["finalClears"] + cpu["restarts"], 143)
        self.assertEqual(cpu["windows"], [[235, 321], [415, 415], [449, 449], [453, 453], [509, 545],
                                        [553, 562], [647, 647], [649, 653], [796, 797], [799, 837]])
        self.assertEqual(sum(b-a for a, b in cpu["transfers"][:3]), 87)

    def test_incomplete_or_lag_filtered_receipt_is_rejected(self):
        for field, value in (("lag", 42), ("samples", 7600), ("images", 31)):
            with self.subTest(field=field), self.assertRaisesRegex(ValueError, "Unexpected recording"):
                power.render(dict(self.receipt, **{field: value}))

    def test_release_and_held_start_cannot_replace_the_title_edge(self):
        for i, field, changed in ((0, 4, 0x1000), (2, 4, 0x1000), (3, 3, 0x1000),
                                  (8, 7, 0xDA), (9, 4, 0), (10, 8, 0)):
            copy = deepcopy(self.receipt)
            copy["cpu"]["observations"][i][field] = changed
            with self.subTest(i=i), self.assertRaises(ValueError):
                power.render(copy)

    def test_recorder_starts_before_frame_one_and_only_observes(self):
        for mode in power.MODES:
            text = power.script(Path("scratch"), mode)
            for token in ("first==0 and client.ispaused()", "movie.getreadonly()", "not movie.startsfromsavestate()",
                          "client.SetSoundOn(false)", "emu.frameadvance()", "client.ispaused()==(frame==7600)" if mode == "normal" else "client.ispaused()==step",
                          "client.getversion()", "movie.length()==7600", "event.unregisterbyid"):
                self.assertIn(token, text)
            for token in ("joypad.set", "memory.write", "savestate.", "client.reboot", "movie.stop("):
                self.assertNotIn(token, text)
            self.assertIn("local step="+("false" if mode == "normal" else "true"), text)
        with self.assertRaises(ValueError):
            power.script(Path("scratch"), "turbo")


if __name__ == "__main__":
    unittest.main()
