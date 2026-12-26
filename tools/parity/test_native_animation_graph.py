"""Check graph bounds, aliased selectors, branch fields and native clock expiry."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import audit_research_symbols as audit
import native_animation_graph as graph
import native_lookup


class Structure(unittest.TestCase):
    def test_alias_table_prefix_and_zero_period(self):
        image = bytes.fromhex("06 80 80 06 80 80 02 00 05 01 03 00 80 04 FD FF")
        groups, tables = graph.directory(image, 0x808000)
        self.assertEqual(groups, [0x808006]*2)
        self.assertEqual(tables, {0x808006: [0x808008]})
        nodes, occupied = graph.walk(image, 0x808000, groups, tables)
        self.assertEqual(len(occupied), len(image))
        self.assertEqual(graph.path(nodes, 0x808008),
                         dict(visited=2, ticks=261, loop="80:800B", prefix=1, period=1, periodTicks=256))
        self.assertEqual(graph.relative(0x80800E, 0xFFFD), 0x80800B)

    def test_malformed_directories_and_truncated_frames(self):
        for row in ("", "00 80 80", "03 80 81", "02 80 80", "03 80 80 01 00",
                    "03 80 80 03 00 06 00", "03 80 80 04 00"):
            with self.subTest(row=row), self.assertRaises(ValueError):
                graph.directory(bytes.fromhex(row), 0x808000)
        for tail in ("", "01 00 00", "01 80 00 FF"):
            image = bytes.fromhex("03 80 80 02 00 "+tail)
            with self.assertRaises(ValueError):
                graph.walk(image, 0x808000, *graph.directory(image, 0x808000))

    def test_no_frame_created_in_the_middle_of_another_row(self):
        image = bytes.fromhex("03 80 80 02 00 01 80 00 FE FF")
        nodes, _ = graph.walk(image, 0x808000, *graph.directory(image, 0x808000))
        self.assertEqual(list(nodes), [0x808005])
        self.assertEqual(nodes[0x808005]["stop"], "target inside another field")
        self.assertEqual(nodes[0x808005]["target"], "80:8006")
        with self.assertRaisesRegex(ValueError, "revision"):
            graph.catalogue("X1", image)


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_"+g) for g in graph.PROFILES),
                     "Requires all three USA images")
class TimedRows(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {g: graph.asm.load_game(g) for g in graph.PROFILES}
        cls.reports = {g: graph.catalogue(g, image) for g, image in cls.images.items()}

    def test_reproduction_and_disjoint_physical_spans(self):
        graph.asm.verify(graph.documents(self.reports), graph.DEST)
        for game, expected in {"X1": (176, 157, 1203, 1631, 1194, 4518, 42445, 18688, 0),
                               "X2": (182, 151, 1613, 2432, 1597, 5038, 46052, 21898, 5),
                               "X3": (215, 164, 1823, 2892, 1690, 5774, 149073, 24607, 6)}.items():
            d = self.reports[game]
            over = sum(len(t["groups"]) for t in d["directories"] if len(t["entries"]) > 128)
            self.assertEqual((d["groups"], len(d["directories"]), d["uniqueSlots"], d["pairs"],
                              len(d["paths"]), len(d["frames"]), d["ticks"], d["bytesCovered"], over), expected)
            positions = set()
            for g, addr, length, digest in audit.evidence_ranges(d, game):
                self.assertEqual(g, game)
                bus = graph.snes(addr) if isinstance(addr, str) else addr
                audit.verify(self.images[g], bus, length, digest, game)
                pos = graph.asm.offset(bus)
                offsets = range(pos, pos+length)
                self.assertTrue(positions.isdisjoint(offsets))
                positions.update(offsets)
            self.assertEqual(len(positions), d["bytesCovered"])
            holes = set()
            for gap in d["gaps"]:
                pos = int(gap["fileOffset"], 16)
                holes.update(range(pos, pos+gap["size"]))
            self.assertFalse(positions & holes)
            self.assertEqual(len(positions | holes), max(positions)-min(positions)+1)

    def test_low_byte_selector_on_shared_tables_and_expiry_after_consumption(self):
        for g, d in self.reports.items():
            cpu = graph.probe_context(g, self.images[g])
            longest = max(d["directories"], key=lambda t: len(t["entries"]))
            for group in longest["groups"]:
                for index in (0, len(longest["entries"])-1):
                    graph.select(cpu, d, longest, group, index)
                    self.assertEqual((cpu.m, cpu.ix, cpu.p, cpu.s), (8, 8, 0xF1, 0x2FF))
            for branch in (0, 128):
                name = next(k for k, r in d["frames"].items()
                            if int(r["flags"], 16) & 128 == branch and int(r["flags"], 16) & 127
                            and "stop" not in r and r["duration"] > 1)
                for cleared in (True, False):
                    graph.advance(cpu, d, name, complete=True, consume=cleared)
                    self.assertTrue(cpu.byte(cpu.d+0x17) & 128)

    def test_zero_is_256_decrements_until_a_reload(self):
        d = self.reports["X2"]
        self.assertEqual(d["zeroDelays"], ["2F:C111"])
        cpu = graph.probe_context("X2", self.images["X2"])
        graph.advance(cpu, d, "2F:C111", complete=True)
        self.assertEqual(graph.state(cpu)[:2], (0xC111, 0))
        self.assertTrue(cpu.byte(cpu.d+0x17) & 128)
        cpu.run(graph.PROFILES["X2"].advance)
        self.assertEqual(graph.state(cpu)[:2], (0xC111, 255))

    def test_three_open_targets_calculated_but_never_dereferenced(self):
        for g, expected in {"X1": ("53", "03", 240, "AF:C8AC", "AF:C8B0"),
                            "X2": ("63", "01", 36, "2F:BCF2", "2F:3CF6"),
                            "X3": ("25", "01", 20, "3F:B906", "3F:390F")}.items():
            d = self.reports[g]
            edge, = d["unresolved"]
            pc = edge["boundary"]
            target = d["frames"][pc]["target"]
            self.assertEqual((edge["groups"][0], edge["selector"], edge["ticks"], pc, target), expected)
            self.assertNotIn(target, d["frames"])
            cpu = graph.probe_context(g, self.images[g])
            graph.advance(cpu, d, pc, complete=True)
            self.assertEqual(cpu.word(cpu.d+0x14), (graph.snes(pc)+3) & 65535)
            self.assertEqual((cpu.a, cpu.m), (graph.snes(target) & 65535, 16))

    def test_cross_list_candidates_with_both_values_of_pending_bit(self):
        for g, d in self.reports.items():
            r = d["assemblies"]
            self.assertEqual((len(r["otherLists"]), len(r["withoutList"])),
                             {"X1": (11, 0), "X2": (40, 6), "X3": (51, 28)}[g])
            graph.replay_crossings(self.images[g], d)

    def test_lookup_reports_overlapping_interpretations_and_shared_groups(self):
        def find(g, bus):
            item, = native_lookup.matching_spans(g, self.images[g], graph.asm.offset(bus),
                                                  [graph.DEST/(g.lower()+".json")])
            return item["context"]
        self.assertEqual(find("X2", 0x2FA002)["table"], "2F:A222")
        self.assertIn("18", find("X2", 0x2FA223)["groups"])
        self.assertEqual({r["role"] for r in find("X1", 0xAFC8AF)["matches"]},
                         {"relative low", "duration"})
        self.assertEqual({r["role"] for r in find("X1", 0xAFC8B0)["matches"]},
                         {"relative high", "events and branch"})


if __name__ == "__main__":
    unittest.main()
