"""Bound the dynamic transfer lists and exercise native suspension and retirement."""
import os
from pathlib import Path
from struct import pack, unpack
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import audit_research_symbols as audit
import native_lookup
import native_tile_programs as tiles
from native_probe import Probe, Z


class Boundaries(unittest.TestCase):
    def test_nine_byte_records_and_early_terminator(self):
        row = pack("<HHHBH", 1026, 0x1200, 0xA800, 0x7F, 12)
        data = row+bytes(2)+row
        records, end = tiles.commands(data, 0x808000)
        self.assertEqual((end, len(records)), (0x808009, 1))
        self.assertEqual(tiles.commands(data, end), ([], end))
        self.assertEqual([unpack("<BHHHB", b) for b in tiles.chunks(records[0])],
                         [(128, 0x1200, 1024, 0xA800, 127), (128, 0x1400, 2, 0xAC00, 127)])

    def test_unsupported_size_bank_overflow_and_unmapped_range(self):
        for n, dest, source, bank in ((3, 0, 0, 127), (0x8002, 0, 0, 127), (4, 0x7FFF, 0, 127),
                                      (4, 0, 0xFFFD, 127), (2, 0, 0, 128), (2, 0, 0xFFFF, 128)):
            with self.subTest(n=n, source=source), self.assertRaises(ValueError):
                tiles.commands(pack("<HHHBH", n, dest, source, bank, 12)+bytes(2), 0x808000)
        for data in (b"", bytes(1), pack("<HHHBH", 32, 0, 0, 126, 12)):
            with self.assertRaises(ValueError):
                tiles.commands(data, 0x808000)
        with self.assertRaisesRegex(ValueError, "revision"):
            tiles.catalogue("X1", bytes(64))


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_"+g) for g in tiles.PROFILES),
                     "Requires all three USA images")
class TilePrograms(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {g: tiles.asm.load_game(g) for g in tiles.PROFILES}
        cls.data = {g: tiles.catalogue(g, image) for g, image in cls.images.items()}

    def test_disjoint_footprints_and_reproduction(self):
        tiles.asm.verify(tiles.documents(self.data), tiles.DEST)
        for g, expected in {"X1": (13, 16, 12, 7, 139, 41515, 2),
                            "X2": (13, 17, 11, 3, 103, 8071, 0),
                            "X3": (15, 33, 15, 13, 237, 13877, 10)}.items():
            data = self.data[g]
            counts = [n for stage in data["stages"] for n in stage["inheritedBytes"]]
            self.assertEqual((len(data["stages"]), len(counts), len(data["lists"]), len(data["commands"]),
                              data["controlBytes"], data["verifiedBytes"], sum(n > 0 for n in counts)), expected)
            used = set()
            for game, addr, size, digest in audit.evidence_ranges(data, g):
                self.assertEqual(g, game)
                pc = tiles.snes(addr) if isinstance(addr, str) else addr
                audit.verify(self.images[g], pc, size, digest, g)
                start = tiles.asm.offset(pc)
                self.assertTrue(used.isdisjoint(range(start, start+size)))
                used.update(range(start, start+size))
            self.assertEqual(len(used), data["verifiedBytes"])

    def test_all_bounded_pairs_queue_modes_and_actual_palette_dispatch(self):
        for g, totals in {"X1": (32, 92), "X2": (34, 28), "X3": (66, 110)}.items():
            self.assertEqual(tiles.replay(self.images[g], self.data[g]), totals)

    def test_x2_boundary_rechecks_budget_then_appends_a_short_tail_for_each_record(self):
        for i, count in enumerate((0, 5, 9)):
            cpu, records = tiles.probe(self.images["X2"], self.data["X2"], 0, i, cursor=248, delay=2)
            self.assertEqual((len(records), cpu.p & Z, cpu.byte(0xA5)), (count, Z, 0))
            self.assertEqual(cpu.trace.count(0xB137), 2 if count else 0)
            self.assertEqual(cpu.trace.count(0xB18A), count)
        self.assertEqual([unpack("<BHHHB", row)[2] for row in records],
                         [1024]*3+[480]+[1024]*4+[320])
        self.assertEqual(unpack("<BHHHB", records[4]), (128, 0x2700, 1024, 0xAD60, 43))
        self.assertEqual((cpu.word(0x58), cpu.word(0x5A)), (0xFD40, 0x1400))

    def test_x2_exact_remainder_from_a_post_yield_fixture(self):
        # None of the three X2 lengths is an exact multiple. Seed only the return
        # state to isolate that edge, using the final real descriptor and program.
        cpu = Probe(self.images["X2"], db=6, m=16, ix=16, x=0x5A, s=0x2FF)
        cpu.put(0x58, 0, 2)
        cpu.run(0x00B18D, stop={0x008157})
        self.assertIn(0x00B193, cpu.trace)
        self.assertNotIn(0x00B191, cpu.trace)
        self.assertEqual((cpu.pc, cpu.x, cpu.byte(0xA1)), (0x008157, 0x63, 1))

    def test_x3_staging_is_not_counted_as_cartridge_input(self):
        d = self.data["X3"]
        self.assertEqual([b["candidates"][0]["resource"] for b in d["staged"]],
                         ["81", "82", "A2", "A3", "55"])
        self.assertTrue(all(len(b["candidates"]) == 1 for b in d["staged"]))
        self.assertEqual(d["stages"][0]["inheritedBytes"], [0, 0, 0, 8192, 12280])
        cpu, rows = tiles.probe(self.images["X3"], d, 0, 4)
        self.assertEqual((cpu.byte(0x1F5D), cpu.m, cpu.ix), (0xFB, 8, 16))
        self.assertEqual(unpack("<BHHHB", rows[-1]), (128, 0x0DFC, 1024, 3072, 127))
        self.assertEqual(d["stages"][14]["table"], d["stages"][11]["table"])

    def test_lookup_aliases_shared_input_and_selector_limits(self):
        def lookup(game, pc):
            (item,) = native_lookup.matching_spans(game, self.images[game], tiles.asm.offset(pc),
                                                     [tiles.DEST/(game.lower()+".json")])
            return item["context"]
        self.assertEqual(lookup("X1", 0x86A1D6)["role"], "stage pointer")
        self.assertEqual({r["address"] for r in lookup("X2", 0x2BAD60)["matches"]},
                         {"06:9DB0", "06:9DC4"})
        self.assertEqual(lookup("X2", 0x069DB4)["matches"][0]["role"], "long source")
        self.assertEqual({r["stage"] for r in lookup("X3", 0x06A0D5)["matches"]}, {"0B", "0E"})
        for stage, index in ((0, -1), (0, 3), (13, 0), (-1, 0)):
            with self.assertRaises(ValueError):
                tiles.probe(self.images["X2"], self.data["X2"], stage, index)


if __name__ == "__main__":
    unittest.main()
