"""Physical read receipts, paired IDs, launch state and negative route controls."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_fragment_reads as pieces
from audit_research_symbols import evidence_ranges, verify


def recorded():
    return pieces.asm.read_note(pieces.DEST/"x2.json")


class RouteSummary(unittest.TestCase):
    def test_pairs_cannot_be_identified_by_subtype_alone(self):
        data = recorded()
        self.assertEqual(data["sources"], pieces.source_digests())
        self.assertEqual((data["visits"], data["controls"], len(data["ranges"])), (229, 624, 39))
        counts = pieces.validate(data["routes"])
        self.assertEqual(sum(counts.values()), 229)
        row = {(r["kind"], r["index"]): (r["address"], r["group"], r["pose"])
               for r in data["descriptors"]}
        self.assertEqual(len(row), 39)
        self.assertEqual(row[43, 14], ("06:EB70", 11, 10))
        self.assertEqual(row[55, 14], ("06:ED6C", 73, 24))
        self.assertEqual(row[55, 64], ("06:EE34", 115, 9))
        self.assertNotIn((43, 73), row)
        pieces.asm.verify(pieces.documents(data), pieces.DEST)

    def test_missing_visits_duplicate_rows_wrong_mask_and_wrong_bank(self):
        data = recorded()["routes"]
        first = pieces.ROUTES[0]
        for field, replacement in ((0, 55), (1, 0x1819), (2, 256), (3, 0x86EB38), (4, 0), (4, True)):
            corrupt = deepcopy(data)
            corrupt[first][0][field] = replacement
            with self.subTest(field=field, value=replacement), self.assertRaises(ValueError):
                pieces.validate(corrupt)
        for change in (lambda d: d.pop(first), lambda d: d[first].pop(),
                       lambda d: d[first].insert(0, d[first][0])):
            corrupt = deepcopy(data)
            change(corrupt)
            with self.assertRaises(ValueError):
                pieces.validate(corrupt)

    def test_two_caller_draws_precede_the_prepared_child(self):
        self.assertEqual([pieces.draw(seed) for seed in (0xF268, 0xD73F, 0x85C4, 0x9155)],
                         [0xD73F, 0x85C4, 0x9155, 0xB308])
        self.assertEqual(recorded()["intro"],
                         {"ordinary": [0x85C4, 0x700, 0x580, 48], "forced": [0xB308, 0x80, 0x380, 48]})


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Needs the private X2 USA revision")
class Cartridge(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = pieces.asm.load_game("X2")

    def test_ranges_stop_at_velocity_table(self):
        data = recorded()
        source = "docs/parity/native-x2-fragment-reads/x2.json"
        physical = set()
        for game, bus, length, digest in evidence_ranges(data, source):
            self.assertEqual((game, length), ("X2", 4))
            span = set(verify(self.image, bus, length, digest, source))
            self.assertFalse(physical.intersection(span))
            physical.update(span)
        self.assertEqual((len(physical), max(physical)), (156, 0x36E37))
        self.assertFalse(list(evidence_ranges(dict(data, romSha1="0"*40), source)))

    def test_check_the_stored_boundaries_and_all_launch_controls(self):
        data = recorded()
        self.assertEqual(pieces.recorded(self.image, data), data)
        with self.assertRaises(ValueError):
            pieces.recorded(self.image, dict(data, sources={}))
        with self.assertRaises(ValueError):
            pieces.report(self.image[:4096], data["routes"])

    def test_real_refleczer_allocation_and_child_reads(self):
        actual = pieces.capture(self.image, pieces.REFLECZER)
        self.assertEqual(actual, recorded()["routes"][pieces.REFLECZER])
        self.assertEqual([row[2] for row in actual], [192, 192, 191, 191, 132, 131])


if __name__ == "__main__":
    unittest.main()
