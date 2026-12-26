"""Cross-game checks for the two 256-byte windows and their audited private prefix."""
import json
import os
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest

import linux_x2_cx4 as movie
import native_cx4_windows as w


def read(name):
    return json.loads((w.DEST/name).read_text(encoding="utf-8"))


class WindowControls(unittest.TestCase):
    def test_regenerated_public_receipts_and_both_device_paths(self):
        data = read("windows.json")
        self.assertEqual(data["images"], {g: w.asm.REVISIONS[g] for g in ("X2", "X3")})
        self.assertEqual(data["cx4Sha1"], w.FIRMWARE)
        w.asm.verify(w.documents(data), w.DEST, False)
        direct = data["direct"]
        self.assertEqual(len(direct["trials"]), 79)
        self.assertEqual([r[0] for r in direct["trials"]], list(map(list, w.cases())))
        self.assertEqual({pc for pc in direct["visits"] if pc.startswith("04:")},
                         {f"04:{i:02X}" for i in range(155)})
        self.assertEqual(len(direct["branches"]), 15)
        self.assertTrue(all(min(r) > 0 for r in direct["branches"].values()))
        self.assertEqual([r[1] for r in direct["trials"][2:5]],
                         [[2, 0, 224, 33], [0, 0, 225, 33], [0, 2, 224, 33]])

    def test_negative_rounding_occurs_after_the_sign_change(self):
        self.assertEqual([w.slope(a) for a in (0, 1, 16, 64, 127, 128, 191, 239, 254, 255)],
                         [0, 3, 50, 256, 20859, -20860, -256, -51, -4, 0])
        self.assertTrue(all(w.slope(i) == w.slope(i+256) for i in range(256)))
        for addr in (0x2FF, 0x380):
            with self.assertRaisesRegex(ValueError, "tangent address"):
                w.Tangent()[addr]

    def test_disabled_sentinel_and_intersection_with_scanline_223(self):
        def sample(x, y=0, bias=256):
            return w.edges((256, 0, x, y, 0, 0, bias))
        off = (255, 0)
        self.assertEqual(sample(255), [off]*256)
        self.assertEqual(sample(256), [(0, 1)]*223+[off]*33)
        self.assertEqual(sample(511, 221), [off]*222+[(255, 255)]+[off]*33)
        self.assertEqual(sample(512), [off]*256)
        self.assertEqual(sample(300, 222), [off]*256)
        self.assertEqual(sample(300, 224), [off]*256)
        for x, y, bias in ((-1, 0, 0), (8192, 0, 0), (256, 8192, 0), (256, 0, 65536)):
            with self.assertRaisesRegex(ValueError, "bounded map"):
                sample(x, y, bias)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2") and os.environ.get("XSHARP_TEST_ROM_X3"),
                         "X2 and X3 USA required")
    def test_each_cartridge_executes_the_full_window_page(self):
        for game in ("X2", "X3"):
            with self.subTest(game=game):
                self.assertEqual(w.direct(w.asm.load_game(game)), read("windows.json")["direct"])

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_CX4") and os.environ.get("XSHARP_TEST_ROM_X2"),
                         "Private X2 cartridge and data ROM required")
    def test_private_quarter_wave_and_direct_calls(self):
        firmware = w.data_rom(os.environ["XSHARP_TEST_CX4"])
        for index in range(0x300, 0x380):
            self.assertEqual(firmware[index], w.Tangent()[index])
        self.assertEqual(w.direct(w.asm.load_game("X2"), firmware), read("windows.json")["direct"])


class SeaWindowsReceipt(unittest.TestCase):
    def test_aggregate_counts_and_reproducible_links(self):
        data = read("movie.json")
        self.assertEqual((data["frames"], data["firstCommandFrame"], data["copiedBytes"]), (661, 220, 167240))
        self.assertEqual(data["counts"], {"039242": 207, "039324": 163, "039512": 63, "03953E": 163})
        self.assertEqual(data["first"]["039512"], [369, 79, [65519, 42]])
        self.assertEqual(data["first"]["039324"], [432, 222, [272, 1135, 359, 1224, 94, 94, 256]])
        w.asm.verify(movie.documents(data), w.DEST, False)
        for key, value in (("frames", 660), ("core", "Snes9x"), ("copiedBytes", 167239), ("parity", [1])):
            with self.assertRaises(ValueError):
                movie.documents(dict(data, **{key: value}))

    def test_invalid_lengths_and_an_image_change_beyond_the_sixtieth_input(self):
        audit = movie.audit
        for length in (0, 60, 662, 61.0):
            with self.assertRaisesRegex(ValueError, "Invalid movie prefix"):
                audit.read_run(None, "normal", "X2", 660, visits=length)
        run = dict(movie="a", rom="b", emulator="c", core="d", fields=["index"],
                   rows=[[i] for i in range(661)], states=[[0]*len(audit.FIELDS)]*661,
                   pixels=["rgb"]*661, dimensions=[(256, 224)]*661,
                   images={str(i): "png" for i in range(661)})
        audit.compare(run, run, "paused")
        with self.assertRaisesRegex(ValueError, "short movie prefixes"):
            audit.compare(run, dict(run, rows=run["rows"][:-1]), "paused")
        with self.assertRaisesRegex(ValueError, "different PNG at frame 660"):
            audit.compare(run, dict(run, images={**run["images"], "660": "changed"}), "paused")

    def test_bad_hook_clock_order_or_failed_page_digest(self):
        first = "220,0,039242,4888,153,1200,2,223,272,996,400,1120,0,"+"A"*64+","+"B"*64
        with TemporaryDirectory() as folder:
            path = Path(folder)/"edges.csv"
            header = ",".join(movie.COLUMNS)+"\n"
            path.write_text(header+first+"\n", encoding="ascii")
            self.assertEqual(next(movie.entries(path))["x"], 153)
            for row in (first.replace("220,", "219,", 1), first.replace("220,", "661,", 1),
                        first.replace("220,0", "220,256"), first.replace("039242", "039241"),
                        first[:-1], first.replace("039242", "039512")):
                path.write_text(header+first+"\n"+row+"\n", encoding="ascii")
                with self.assertRaises(ValueError):
                    list(movie.entries(path))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_CX4_PAIR") and os.environ.get("XSHARP_TEST_X2_CAPTURES"),
                         "Private Linux Sea Canthller pair and full reference required")
    def test_private_pair_and_all_recorded_calls(self):
        folder = Path(os.environ["XSHARP_TEST_X2_CX4_PAIR"])
        scene = Path(os.environ["XSHARP_TEST_X2_CAPTURES"])/"Sea Canthller/scene.csv"
        self.assertEqual(movie.verify(folder, scene), read("movie.json"))
        first = next(movie.entries(folder/"normal/edges.csv"))
        data = w.data_rom(folder/"normal/emulator/Firmware/SNES_cx4.rom")
        with self.assertRaisesRegex(ValueError, "Changed command result on frame 220"):
            movie.compare_observations((folder/"normal/source.sfc").read_bytes(), data,
                                       [dict(first, left="0"*64)])


if __name__ == "__main__":
    unittest.main()
