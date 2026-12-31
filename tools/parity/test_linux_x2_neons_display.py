"""P01. Native presentation provenance and optional paired Neons reference."""
import importlib.util
import os
from pathlib import Path
import unittest

import linux_x2_neons_display as check


class Presentation(unittest.TestCase):
    def test_the_observer_preserves_the_last_input_and_final_display(self):
        text = check.script(Path("/tmp/private-x2"), check.MODES[0])
        self.assertIn("local LAST = 917", text)
        self.assertEqual(text.count(" frame=i\n emu.frameadvance()"), 1)
        self.assertIn('store("queues","WRAM",8192)', text)
        self.assertIn('store("OAM","OAM",544)', text)
        self.assertIn('store("CGRAM","CGRAM",512)', text)
        self.assertIn('store("VRAM","VRAM",65536)', text)
        self.assertNotIn("memory.write", text)
        self.assertEqual(check.MODES, ("normal", "paused-a"))

    def test_held_fields_only_receive_the_brightness_and_main_screen_masks(self):
        writes = [(0x2100, 128), (0x2100, 9), (0x212C, 23), (0x212D, 0)]
        self.assertEqual(check.video_registers(writes, False), 9)
        with self.assertRaises(ValueError):
            check.video_registers(writes, True)
        for idx, pair in enumerate(((0x2100, 0), (0x2100, 16), (0x212C, 7), (0x212D, 1))):
            with self.assertRaises(ValueError):
                check.video_registers(writes[:idx]+[pair]+writes[idx+1:], False)

    def test_empty_queues_still_need_both_command_boundaries(self):
        low = bytearray(8192)
        low[0xE4] = 16
        rows = [(0xD36D, 0, 0, 16), (0xD29D, 0, 0, 16)]
        self.assertEqual(check.command(b"", low, rows), ())
        for invalid in (rows[:1], rows[1:], rows[::-1], [rows[0], (0xD42A, 0, 0, 16), rows[1]]):
            with self.assertRaises(ValueError):
                check.command(b"", low, invalid)
        for address, value in ((0xE4, 32), (0xE8, 33), (0x9CC, 1)):
            low[address] = value
            with self.assertRaises(ValueError):
                check.command(b"", low, rows)
            low[address] = 16 if address == 0xE4 else 0

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_NEONS_VIDEO") and importlib.util.find_spec("PIL"),
                         "Set XSHARP_TEST_X2_NEONS_VIDEO with the private Neons captures and install Pillow")
    def test_private_paired_displays(self):
        folder = check.private(Path(os.environ["XSHARP_TEST_X2_NEONS_VIDEO"]))
        self.assertEqual(check.analyze(folder), dict(
            displays=918, posts=892, players=727, commands=892, records=4727, parts=24984,
            uploads=891, max_objects=24, max_tiles=28,
            rgb24="cb6cc685b8c1a540836297f38c40ba288265e55718a321a183bdca4e2488eed2",
            oam="6016a37a6296494b9dc3ac9b18264b35820c4a7add3c30d85398b92790a3ef2f",
            views="35b24719e094b02103c9d161ecb1eb5c3913f0d619fed5b145a74167addf6d4f"))


if __name__ == "__main__":
    unittest.main()
