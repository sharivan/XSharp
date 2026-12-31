"""Private stage-00 capture checks and fixture-free OAM decoder tests."""
import os
from pathlib import Path
import sys
import tempfile
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_x3_flight as live
from linux_x2_water import private
from linux_x3_boss_trace import MODES


class OpeningDisplay(unittest.TestCase):
    @unittest.skipUnless(os.getenv("XSHARP_TEST_X3_FLIGHT"), "Requires the two private flight recordings")
    def test_meter_first_appears_on_the_display_after_the_ready_request(self):
        import csv

        for mode in MODES:
            root = private(Path(os.environ["XSHARP_TEST_X3_FLIGHT"])) / mode
            with (root / "calls.csv").open() as events:
                starts = [(int(row["n"]), int(row["pc"])) for row in csv.DictReader(events)
                          if int(row["pc"]) in (0x049752, 0x04976E)]
            self.assertEqual(starts, [(2924, 0x049752), (2944, 0x04976E)])
            data = (root / "low.bin").read_bytes()
            self.assertEqual(len(data), 9248 * (live.LAST-live.FIRST+1))
            meter = [(8, 80, 134), (8, 64, 128), (8, 48, 128), (8, 48, 130), (8, 32, 132)]
            for n in range(live.FIRST, live.LAST+1):
                end = (n-live.FIRST+1)*9248
                seen = [(x, y, t) for row, x, y, t, attr, size in live.objects(data[end-544:end])
                        if x == 8 and y <= 80 and attr == 0x34 and size == 16]
                self.assertEqual(seen, meter if n > starts[1][0] else [], (mode, n))

    def test_stage_load_does_not_modify_the_player_or_dialogue(self):
        with tempfile.TemporaryDirectory() as folder:
            normal, paused = [live.TRACE.script(Path(folder), mode) for mode in MODES]
            self.assertEqual(normal, paused.replace("local STEP=true", "local STEP=false"))
            self.assertIn("client.SetSoundOn(false)", normal)
            self.assertIn("client.speedmode(100)", normal)
            self.assertIn("BSNESv115+", normal)
            self.assertIn("assert(emu.framecount()==n", normal)
            self.assertNotIn("memory.write", normal)
            self.assertIn("n%6<2", normal)

    def test_wrapped_coordinates_and_both_tile_flip_bits(self):
        oam = bytearray(544)
        oam[:4] = bytes([253, 248, 8, 0xE2])
        oam[512] = 3
        row, *part = next(live.objects(oam))
        self.assertEqual((1, [-3, -8, 8, 0xE2, 16]), (row, part))
        tiles = bytearray(32*32)
        tiles[32*8] = 128
        tiles[32*25+14+17] = 1
        self.assertEqual({(12, 7): 1, (-3, -8): 8}, live.indices(tiles, [part]))

    def test_transparent_points_let_later_objects_show_through(self):
        tiles = bytearray(64)
        tiles[0] = 128
        tiles[33] = 192
        parts = [(0, 0, i, 0, 8) for i in (0, 1)]
        self.assertEqual({(0, 0): 1, (1, 0): 2}, live.indices(tiles, parts))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_X3_FLIGHT") and os.getenv("XSHARP_TEST_ROM_X3"),
                         "Requires private BSNESv115+ recordings and X3 USA")
    def test_flight_colors_shots_speech_and_display_on_consecutive_updates(self):
        base = private(Path(os.environ["XSHARP_TEST_X3_FLIGHT"]))
        normal, paused = [base / mode for mode in MODES]
        result = live.TRACE.compare(normal, paused)
        self.assertEqual(1231, result["count"])
        self.assertEqual("2fa936fe62d4843fe5f73d754009fe351517040daf0af2b2cc2dc772b95a318f", result["rgba"])
        self.assertEqual({
            "samples.csv": "c2d09e0cbcec70b43a08dc6fd45486730c36740f2cb7ddc0e648500aa2272f3d",
            "low.bin": "edefc6779b1ac61dfc36c59f4306371fb1897fdae73e8c72dcbf9c34404371cc",
            "calls.csv": "cad33500cafcbed25af6403c369cb621ce8a212180818be2b66bfd2c6aac955f",
        }, result["hashes"])
        self.assertEqual({
            "effects": {
                "visible": [1233, 1142],
                "actors": "568006ecba8e3ef197cd7825c04cfe1945e0d88c3c57b6f3baaff3990d71b09c",
                "seeds": "bb5f9e06a1cbc3a9305ae91d67d5527be46fbeadd207f388065168de46265d0e",
            },
            "trails": {
                "tiles": "754d6ee690f1287e631544fe6e11524507d067c8204f90e8fb42d35fdcf8ba38",
                "palette": "c74a31b8197155d75fbc15e855ddc2a7a78feb03a873d085fde504c3a82c97ce",
                "pieces": 1534,
                "absent": [(2215, 71, 116, 4, 0, 8), (2223, 135, 173, 4, 0, 8)],
            },
            "flash": 91,
            "opens": [2515, 2531, 2547, 2563, 2579, 2667, 2683, 2699, 2715, 2731, 2747],
            "images": "2f1f588a35e3b82af7540e0f59ca6b3d601dc79abe0149358daa284101694c81",
            "compared": 486487, "masked": 22898,
        }, live.check_room(normal))


if __name__ == "__main__":
    unittest.main()
