"""Check directory bounds, alias lookup, disjoint receipts and per-game field order."""
from pathlib import Path
import os
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_sprite_assemblies as sprites
from native_sprite_assemblies import asm
from audit_research_symbols import evidence_ranges, verify
import native_lookup as lookup


class AssemblyLayout(unittest.TestCase):
    def test_distinct_part_layouts_and_signed_endpoints(self):
        self.assertEqual(list(sprites.parts("X1", bytes([1, 128, 127, 222, 32]), 0x008000)),
                         [(-128, 127, 222, 32, 16)])
        for g in ("X2", "X3"):
            self.assertEqual(list(sprites.parts(g, bytes([1, 16, 255, 0, 111]), 0x808000)),
                             [(-1, 0, 111, 16, 8)])
        for value in (bytes([0]), bytes([129])+bytes(516), bytes([1, 0, 0])):
            with self.assertRaises(ValueError):
                list(sprites.parts("X1", value, 0x808000))

    def test_lengths_and_bank_bounded_tables(self):
        self.assertEqual(sprites.extent(0x0D8000, 0x0D8210, 256), 176)
        for end in (0x0D8000, 0x0D8002, 0x0D8183, 0x0E8000):
            with self.assertRaises(ValueError):
                sprites.extent(0x0D8000, end, 128)

    def test_no_credit_for_tail_between_banks_interior_holes_or_overlapping_records(self):
        image = bytes(65536)
        lengths = {0x80FFF0: 5, 0x80FFF5: 9, 0x818000: 5}
        spans, gaps = sprites.partition(image, 0x80FFF0, lengths)
        self.assertEqual([s["length"] for s in spans], [14, 5])
        self.assertEqual(gaps, [dict(address="80:FFFE", fileOffset="007FFE", length=2)])
        for bad in ({0x808000: 5, 0x808006: 5}, {0x808000: 5, 0x808004: 5},
                    {0x808000: 6}, {0x808000: 5, 0x818001: 5}, {0x808100: 5}, {}):
            with self.assertRaises(ValueError):
                sprites.partition(image, 0x808000, bad)


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_"+g) for g in sprites.TABLES),
                     "Requires all three headerless USA images")
class AssemblyInventory(unittest.TestCase):
    def test_all_tables_and_distinct_records_excluding_boundary_tails(self):
        reports = {}
        for game, totals in {
                "X1": (176, 3437, 3143, 10839, 148595, 143),
                "X2": (176, 4072, 3381, 12744, 144121, 252),
                "X3": (187, 4691, 4081, 14634, 175585, 255)}.items():
            image = asm.load_game(game)
            reports[game] = r = sprites.catalogue(game, image)
            self.assertEqual((r["groups"], r["frames"], r["distinct"], r["pointerBytes"],
                              r["recordBytes"], sum(g["length"] for g in r["skippedTails"])), totals)
            self.assertEqual(r["recordBytes"], r["distinct"]+4*(r["smallParts"]+r["largeParts"]))
            offsets = set()
            for g, src, n, digest in evidence_ranges(r, game):
                self.assertEqual(g, game)
                offsets.update(verify(image, src, n, digest, game))
            self.assertEqual(len(offsets), r["pointerBytes"]+r["recordBytes"])
            for gap in r["skippedTails"]:
                start = int(gap["fileOffset"], 16)
                self.assertTrue(offsets.isdisjoint(range(start, start+gap["length"])))
                self.assertIsNone(sprites.locate(r, image, start))
        asm.verify(sprites.documents(reports), sprites.DEST)

    def test_group_frame_and_shared_record_lookup(self):
        image = asm.load_game("X3")
        path = sprites.DEST / "x3.json"

        def context(bus):
            match, = lookup.matching_spans("X3", image, asm.offset(bus), [path])
            return match["context"]

        self.assertEqual(context(0x8D8002), dict(role="group pointer", group="00", byte=2, target="0D:8231"))
        self.assertEqual(context(0x0D8232), dict(role="frame pointer", group="00", frame="00",
                                               byte=1, target="0D:B92A"))
        self.assertEqual(context(0x0DB92A)["field"], "piece count")
        for pos, field in enumerate(("flags", "signed X", "signed Y", "tile")):
            found = context(0x8DB92B+pos)
            self.assertEqual(found["selectors"], [{"group": "00", "frame": "00"},
                                                  {"group": "33", "frame": "27"}])
            self.assertEqual((found["piece"], found["field"]), (0, field))


if __name__ == "__main__":
    unittest.main()
