"""B404. Keep the $9761 scene and the late $979A diagnostic distinct."""
from hashlib import sha256
import json
import os
from pathlib import Path
import unittest

import linux_x2_gator_entry as entry
import linux_x2_gator_flash as flash


class StageTwelve(unittest.TestCase):
    def test_preload_and_state_markers_are_independent(self):
        root = Path("private")
        before, late = entry.script(root, "g3"), flash.script(root, "g3")
        self.assertIn("if a==0x009761 and not applied", before)
        self.assertIn("if a==0x00979A and not applied", late)
        self.assertEqual(before.count("memory.write_"), late.count("memory.write_"))
        for name in flash.RUNS[1:]:
            replay = entry.script(root, name)
            self.assertIn("emu.framecount()==2545", replay)
            self.assertIn("for n=2546,3390 do", replay)
            self.assertNotIn("memory.write_", replay)
            self.assertIn("for n=2576,3420 do", flash.script(root, name))

    def test_equal_copies_do_not_establish_the_correct_graphics(self):
        data = bytearray(65536)
        expected = bytes(12288)
        entry.check_patterns(data, expected)
        for i in (0x2200, 0x51ff):
            data[i] = 1
            with self.assertRaisesRegex(ValueError, "VRAM"):
                entry.check_patterns(data, expected)
            data[i] = 0
        with self.assertRaises(ValueError):
            entry.check_patterns(data[:-1], expected)

    def test_both_origins_keep_their_own_display_counter(self):
        report = json.loads(entry.REPORT.read_text(encoding="utf-8"))
        self.assertEqual((report["firstDisplay"], report["displays"]), (2546, 845))
        self.assertEqual((report["firstTransfer"], report["lastTransfer"]), ([2627, 2629], [3322, 3324]))
        self.assertEqual(report["white"][0], [2731, 2732])
        self.assertEqual(flash.WHITE[0], (2761, 2762))
        self.assertEqual((report["changes"], report["transfers"]), (130, 169))
        self.assertEqual(sum(report["byIndex"].values()), report["bg3Pixels"])
        self.assertEqual(report["bg3Pixels"] - sum(flash.PIXELS.values()), 4748)
        self.assertNotEqual(report["rgb24"], flash.RGB)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
    def test_original_transfer(self):
        from native_x2_gator_flash import asm
        report = json.loads(entry.REPORT.read_text(encoding="utf-8"))
        data = entry.characters(asm.load_game("X2"))
        self.assertEqual(sha256(data).hexdigest(), report["patternSha256"])

    @unittest.skipUnless(os.getenv("XSHARP_TEST_B404_ENTRY"), "Requires five preload controls")
    def test_normal_paused_mask_and_interrupts(self):
        self.assertEqual(entry.verify(Path(os.environ["XSHARP_TEST_B404_ENTRY"])),
                         json.loads(entry.REPORT.read_text(encoding="utf-8")))


if __name__ == "__main__":
    unittest.main()
