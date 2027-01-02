"""X2 B206. Wire Sponge pipe edges before and after a half-pixel storm step."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_sponge_pipe as pipe


class SpongePipe(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data = pipe.read()

    def test_offline_report_and_foot_samples(self):
        self.assertEqual(pipe.render(self.data), pipe.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        n = self.data["native"]
        self.assertEqual(n["counts"], [896, 240, 768])
        self.assertEqual([len(r[2]) for r in n["witnesses"]], [2, 3, 3, 3]*2)
        for top, offset in ((592, 0), (720, 256)):
            samples = [r[-1] for _, y, r in n["witnesses"] if y == top]
            self.assertEqual([s[2]+0x2800-offset for s in samples], [0x60AA, 0x60AC, 0x60B6, 0x60B8])
            self.assertEqual([s[3] for s in samples], [0x158, 0x159, 0x14E, 0x14F])
            self.assertEqual([s[4] for s in samples], [59, 0, 0, 59])

    def test_wind_carry_and_floor_threshold(self):
        for top in (592, 720):
            for frac in range(256):
                for x, required in ((1894, frac < 128), (1978, frac >= 128)):
                    case = (top, x, top-17, frac)
                    self.assertEqual(pipe.displaced(*case),
                                     [x*256+frac-128, (top-16-required)*256, 4*required])
        m = self.data["managed"]
        self.assertEqual(m["before"]["differs"], [0, 0, 0, 0])
        self.assertEqual(m["count"], 4992)
        self.assertEqual(m["before"], m["beforeLate"])
        self.assertEqual(m["afterEarly"]["differs"], [0, 512, 256, 512])
        self.assertEqual(m["afterEarly"], m["afterLate"])
        self.assertEqual(self.data["native"]["weather"]["gains"], 256)
        self.assertEqual(self.data["native"]["weather"]["losses"], 256)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_CURRENT_BUILD"), "Set XSHARP_TEST_CURRENT_BUILD to a fresh test build")
    def test_current_engine_applies_wind_before_testing_both_lips(self):
        from managed_field_symbols import current_documents
        build = Path(os.environ["XSHARP_TEST_CURRENT_BUILD"]).resolve(strict=True)
        with pipe.packaged():
            pass
        records = [*current_documents(build, (*pipe.SOURCES, "XSharp/Engine/Entities/Entity.cs")), str(pipe.PACKAGE)]
        expected = []
        for cases, storm, early in ((pipe.INPUTS, 0, 1), (pipe.EDGES, 2, 1), (pipe.EDGES, 2, 0)):
            for case in cases:
                records.append(" ".join(map(str, (*case, storm, early))))
                x, y, support = (pipe.displaced if storm else pipe.expected)(*case)
                expected.append([x, y, support, support])
        lines = pipe.run_control(build, "#define CURRENT_PIPE\n" + pipe.CONTROL, records, x2_enemies=True)
        self.assertEqual(len(expected), len(lines))
        for line, row in zip(lines, expected, strict=True):
            self.assertEqual(list(map(int, line.split())), row)

    def test_reject_corrupt_witnesses(self):
        for keys in (("native", "bands", 1, 0), ("native", "witnesses", 7, 2, 2, 2),
                     ("native", "weather", "gains"), ("native", "weather", "route", 6, 1),
                     ("managed", "afterEarly", "differs", 1)):
            broken = deepcopy(self.data)
            node = broken
            for key in keys[:-1]:
                node = node[key]
            node[keys[-1]] += 1
            with self.subTest(keys=keys), self.assertRaises(ValueError):
                pipe.verify(broken)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Private X2 USA image required")
    def test_storm_checks_side_before_floor_at_three_ledge_exits(self):
        p = pipe.foreground(pipe.asm.load_game("X2"), 2)
        for edge in (3216, 4000, 4384):
            with self.subTest(edge=edge):
                row, *_ = pipe.probe(p, edge + 5, 400, -1, 1, 128)
                self.assertEqual(row, [(edge + 6)*256 + 128, 400*256, 2])
                missed, *_ = pipe.probe(p, edge + 5, 400, 0, 1, 128)
                self.assertEqual(missed, [(edge + 5)*256 + 128, 399*256, 4])

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Private X2 USA image required")
    def test_native_package_and_storm(self):
        self.assertEqual(pipe.study(pipe.asm.load_game("X2")), self.data["native"])

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_PIPE_BUILD"), "Pinned .NET 9 build required")
    def test_managed_player_and_helper(self):
        self.assertEqual(pipe.compare(os.environ["XSHARP_TEST_X2_PIPE_BUILD"]), self.data["managed"])


if __name__ == "__main__":
    unittest.main()
