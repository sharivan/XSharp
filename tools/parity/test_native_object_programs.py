"""Structural evidence for both indexing levels, shared tails and bounded transfer scripts."""
import os
from pathlib import Path
from struct import pack
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_object_programs as obj
import native_object_comparison as comparison
from audit_research_symbols import evidence_ranges, verify


class Boundaries(unittest.TestCase):
    def test_nonmonotonic_stage_table_and_first_physical_record(self):
        image = pack("<6H", 6, 10, 8, 14, 12, 14) + bytes(4)
        stages, end = obj.directory(image, 0x008000)
        self.assertEqual(end, 12)
        self.assertEqual([v["selectors"] for v in stages], [["00:800E"], ["00:800E"], ["00:800C"]])
        for fields in [(3, 4), (4, 5), (6, 4, 6), (2, 3), (2, 0x8000), (2, 2)]:
            with self.assertRaises(ValueError):
                obj.directory(pack("<"+"H"*len(fields), *fields), 0x008000)

    def test_overlay_is_counted_once_and_two_missing_bytes_remain_outside(self):
        spans = obj.intervals(bytes(64), {(0x008000, 13), (0x008006, 7), (0x00800F, 7)})
        self.assertEqual([(s["fileOffset"], s["length"]) for s in spans], [("000000", 13), ("00000F", 7)])

    def test_terminal_and_marker_bytes_are_not_rows(self):
        rows, length = obj.scatter_rows(bytes([255, 6, 1, 2, 129, 127]), 0x008000)
        self.assertEqual(length, 5)
        self.assertEqual([(v["yieldFirst"], v["units"], v["page"]) for v in rows],
                         [(True, 6, 1), (False, 2, 1)])
        self.assertEqual(obj.scatter_rows(bytes(2), 0x008000), ([], 1))
        for data in ([255], [1, 0], [255, 0, 128], [1, 0, 0, 128], [255, 255, 128]):
            with self.assertRaises(ValueError):
                obj.scatter_rows(bytes(data), 0x008000)

    def test_unmapped_color_data_and_truncated_rows_are_rejected(self):
        for data in ([1, 0, 0, 0, 0], [1, 16], [1, 32, 128, 0, 0]):
            with self.assertRaises(ValueError):
                obj.palette_rows(bytes(data), obj.PROFILES["X1"], 0x008000)


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_"+g) for g in obj.PROFILES),
                     "Requires the three pinned original revisions")
class ProgramInventory(unittest.TestCase):
    def test_disjoint_coverage_and_set_boundaries(self):
        reports = {}
        for game, totals in {"X1": (36, 143, 131, 169, 19524, 16, 5, 2),
                             "X2": (15, 170, 145, 169, 16947, 19, 10, 5),
                             "X3": (18, 271, 186, 224, 18306, 22, 12, 11)}.items():
            image = obj.asm.load_game(game)
            reports[game] = d = obj.catalogue(game, image)
            seen = set()
            for g, source, n, digest in evidence_ranges(d, game):
                span = verify(image, source, n, digest, g)
                self.assertEqual(g, game)
                self.assertTrue(seen.isdisjoint(span))
                seen.update(span)
            final = d["stages"][obj.PROFILES[game].lists-1]
            larger = sum(v["requestedBytes"] > v["outputBytes"] for _, _, v in obj.request_cases(d))
            self.assertEqual((len(d["stages"]), sum(len(s["selectors"]) for s in d["stages"]),
                              len(d["loadSets"]), len(d["scatter"]), len(seen),
                              comparison.extents(d)[-1]["Count"], len(final["selectors"]), larger), totals)
            if game == "X1":
                self.assertNotIn(obj.asm.offset(0x868875), seen)
                self.assertEqual(d["palettePrograms"][-1]["excluded"], "menu coordinates")
            if game == "X2":
                self.assertEqual(d["gaps"], [dict(address="2A:B876", length=2)])
                self.assertTrue(seen.isdisjoint([obj.asm.offset(0x2AB876)+i for i in range(2)]))
            if game == "X3":
                self.assertEqual([x["length"] for x in d["sharedSuffixes"]], [1, 7, 7])
        obj.asm.verify(obj.documents(reports), obj.DEST)


if __name__ == "__main__":
    unittest.main()
