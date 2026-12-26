"""Map command inventory, two write paths and the relocated queue readers."""
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_map_programs as maps


class MapGeometry(unittest.TestCase):
    def test_inclusive_y_and_horizontal_equality_before_vertical_test(self):
        # Coordinates are aligned down to 16. Camera X=0 puts X=272 at h=304.
        self.assertTrue(maps.accepted(272, 0x4000, (0, 0)))
        self.assertFalse(maps.accepted(256, 0x4000, (0, 0)))
        self.assertFalse(maps.accepted(288, 0, (0, 0)))
        self.assertTrue(maps.accepted(256, 239, (0, 0)))
        self.assertFalse(maps.accepted(256, 240, (0, 0)))
        self.assertTrue(maps.accepted(0, 0, (32, 16)))
        self.assertFalse(maps.accepted(0, 0, (33, 16)))
        self.assertFalse(maps.accepted(0, 0, (32, 17)))
        self.assertTrue(maps.accepted(65535, 65535, (0, 0)))

    def test_malformed_commands_fail_before_a_map_read(self):
        for raw in (b"\x03\x00", b"\x01\x81", b"\x01\x01", b"\x02\x82\x00\x00",
                    b"\x01\x82" + b"\x00"*4 + b"\xff\x7f\x00"):
            with self.subTest(raw=raw), self.assertRaises(ValueError):
                maps.program(raw, 0x008000)
        self.assertEqual(maps.program(b"\x01\x80", 0x008000), (1, 0x008001, []))
        with self.assertRaises(ValueError):
            maps.catalogue(bytes(8), "X1")

    def test_directory_aliases_and_holes_are_distinguished_even_in_the_high_mirror(self):
        def saved(game):
            return json.loads((maps.DEST / (game+".json")).read_text(encoding="utf-8"))
        x1, x3 = saved("x1"), saved("x3")
        self.assertEqual(maps.locate(x1, 0x04B98D)[0]["selectors"], ["0B/00", "0B/01"])
        self.assertEqual(maps.locate(x1, 0x84C1B0)[0]["selectors"], ["00/00"])
        self.assertEqual(maps.locate(x1, 0x84BD6A), [])
        self.assertEqual(maps.locate(x3, 0x85E7EB), [])
        self.assertEqual(maps.locate(x3, 0x05EE89)[0]["selectors"], ["0A/0A"])
        self.assertEqual([m["selector"] for m in maps.locate(x3, 0x05E7E3)], ["0B/00", "0C/00"])
        with self.assertRaises(ValueError):
            maps.locate(x1, 0x7EC1B0)


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_"+g) for g in maps.PROFILES), "Set all three USA revisions")
class NativeMaps(unittest.TestCase):
    def test_first_shift_carry_is_retained_only_by_x1(self):
        for game, p in maps.PROFILES.items():
            with self.subTest(game=game):
                image = maps.asm.load_game(game)
                indexes = []
                for selector in (0, 128):
                    cpu = maps.Probe(image, db=6, a=selector)
                    cpu.put(p.stage, 0)
                    cpu.run(p.start + 17, stop=(p.start + (0x2C if game == "X1" else 0x33),))
                    indexes.append(cpu.x)
                n = maps.layouts.GAMES[game].stages * p.width
                self.assertEqual(indexes, [n, n + int(game == "X1")])

    def test_map_writes_inline_pair_content_and_dma_registers(self):
        expected = {
            "X1": (96, 96, 93, 205, 4048, 7, 3292, 814, 712),
            "X2": (164, 164, 164, 303, 4291, 91, 2420, 1074, 336),
            "X3": (75, 77, 75, 155, 2459, 0, 1424, 622, 320),
        }
        reports = {}
        for game in maps.PROFILES:
            with self.subTest(game=game):
                report = maps.catalogue(maps.asm.load_game(game), game)
                reports[game] = report
                a, b = report["mapCalls"], report["cameraCalls"]
                self.assertEqual((report["physicalPointers"], a["entries"], len(report["programs"]),
                                  report["strips"], report["uniqueBytes"], report["backwards"],
                                  a["wordWrites"], b["packets"], b["peakBytes"]), expected[game])
                self.assertEqual(b["empty"], int(game == "X3"))
                self.assertEqual(2*(b["horizontal"] + b["vertical"]), b["packets"])
                self.assertGreater(report["sharedSourceBytes"], 0)
                for note in maps.NOTES[game]:
                    self.assertTrue((maps.DEST.parent/"native-code"/game.lower()/(note+".md")).is_file())
        maps.asm.verify(maps.documents(reports), maps.DEST)


if __name__ == "__main__":
    unittest.main()
