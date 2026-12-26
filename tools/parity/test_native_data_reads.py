"""Verify indexed and explicitly sized table reads without asset extraction."""
import hashlib
from itertools import permutations
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_lookup as lookup
from audit_research_symbols import evidence_ranges, verify


def fixture():
    image = bytes.fromhex("B9 10 80 60") + bytes(12) + bytes(range(33))
    note = dict(id="x1-test", game="X1", title="Table", summary="Example.",
                blocks=[dict(at="008000", m=16, x=8, count=2, role="Test.",
                             notes={"008000": "DBR zero. Y spans 0..31."})],
                fields=[dict(base="Y", offset="0", size=1, meaning="Index.", refs=["008000"])],
                pointers=[dict(at="008001", width=2, bank="00", target="008010",
                               use="008000", meaning="Array base.")],
                dataReads=[dict(at="008010", count=32, stride=1, use="008000", meaning="Low byte only.")],
                sources=["tools/parity/test_native_data_reads.py"], gaps=["External setup."])
    return image, note


class ResearchTables(unittest.TestCase):
    def test_nonzero_index_shifts_the_first_evidence_byte_but_keeps_the_operand(self):
        image, note = fixture()
        row = note["dataReads"][0]
        row.update(firstIndex=1, count=30)
        document, spans, _ = asm.render_note(note, image, "synthetic")
        self.assertEqual((spans[-1]["address"], spans[-1]["length"]), ("00:8011", 31))
        self.assertEqual(spans[-1]["sha256"], hashlib.sha256(bytes(range(1, 32))).hexdigest())
        self.assertIn("`00:8011` | `000011`", document)
        found = lookup.listing("X1", image, note, bus=0x808010)
        self.assertEqual(found["instructions"][0]["match"], ["pointer target"])
        for pos in (0x808011, 0x80802F):
            found = lookup.listing("X1", image, note, bus=pos)
            self.assertEqual(found["instructions"][0]["match"], ["table read"])
            self.assertEqual(found["dataReads"][0]["at"], "008010")
        self.assertIsNone(lookup.listing("X1", image, note, bus=0x808030))
        for bad in (-1, True, 1.5, 227):
            row.update(firstIndex=bad)
            with self.assertRaises(ValueError):
                asm.render_note(note, image + bytes(512), "synthetic")

    def test_two_word_readers_cover_every_record_and_lookup_selects_the_field(self):
        image, note = fixture()
        image = bytes.fromhex("B9 10 80 B9 12 80 60") + image[7:]
        note["blocks"][0]["count"] = 3
        note["dataReads"] = [dict(at="008010", count=8, stride=4,
                                  uses=["008000", "008003"], meaning="Both words.")]
        doc, spans, _ = asm.render_note(note, image, "synthetic")
        self.assertIn("`00:8000`, `00:8003` | 8 | 4 | 2 + 2 | 32", doc)
        self.assertEqual(spans[-1]["length"], 32)
        for i in range(32):
            found = lookup.listing("X1", image, note, bus=0x808010 + i)
            self.assertEqual(found["dataReads"][0]["widths"], [2, 2])
            self.assertEqual([op["source"] for op in found["instructions"]],
                             ["00:8000" if i % 4 < 2 else "00:8003"])
        self.assertIsNone(lookup.listing("X1", image, note, bus=0x808030))

    def test_group_rejects_gaps_duplicate_readers_mixed_indices_and_wrong_order(self):
        image = bytes.fromhex("B9 20 80 B9 21 80 B9 22 80 BD 21 80") + bytes(400)
        row = dict(at="008020", count=2, stride=2, uses=["008000", "008003"])
        ops = {i.bus: i for i in asm.walk(image, 0x8000, 4, 8, 8, {})}
        self.assertEqual(asm.table_footprint(image, row, ops)[2]["length"], 4)
        for updates in [dict(uses=[]), dict(uses=["008000"]), dict(uses=["008000", "008000"]),
                        dict(uses=["008003", "008000"]), dict(uses=["008000", "008006"]),
                        dict(uses=["008000", "008009"]), dict(uses=["008000", "00800A"]),
                        dict(use="008000"), dict(count=True), dict(count=129), dict(stride=3)]:
            with self.subTest(change=updates), self.assertRaises(ValueError):
                asm.table_footprint(image, dict(row, **updates), ops)
        ops[0x8003] = ops[0x8003]._replace(x=16)
        with self.assertRaisesRegex(ValueError, "index register"):
            asm.table_footprint(image, row, ops)

    def test_last_index_includes_the_high_byte_and_overlaps_are_counted_once(self):
        image, note = fixture()
        note["dataReads"].append(dict(note["dataReads"][0], count=16, stride=2))
        document, spans, _ = asm.render_note(note, image, "synthetic")
        self.assertIn("`00:8010` | `000010` | `00:8000` | 32 | 1 | 2 | 33", document)
        self.assertEqual([span["length"] for span in spans], [4, 33, 32])
        self.assertEqual(spans[1]["sha256"], hashlib.sha256(bytes(range(33))).hexdigest())
        receipt = {"entries": [{"game": "X1", "romSha1": asm.REVISIONS["X1"], "ranges": spans}]}
        touched = set()
        for g, base, length, digest in evidence_ranges(receipt, "fixture"):
            self.assertEqual(g, "X1")
            touched.update(verify(image, base, length, digest, "fixture"))
        self.assertEqual(touched, set(range(4)) | set(range(16, 49)))

    def test_lookup_reaches_the_last_high_byte_even_through_the_mirror(self):
        image, note = fixture()
        found = lookup.listing("X1", image, note, bus=0x808030)
        self.assertEqual(found["instructions"][0]["match"], ["table read"])
        self.assertEqual(found["dataReads"][0]["length"], 33)
        self.assertEqual(found["pointers"][0]["target"], "008010")
        self.assertIsNone(lookup.listing("X1", image, note, bus=0x808031))
        self.assertEqual(lookup.listing("X1", image, note, bus=0x8000)["dataReads"], found["dataReads"])

    def test_count_is_reviewed_but_cannot_exceed_the_index_width_or_image(self):
        image, note = fixture()
        for changes in (dict(count=0), dict(count=True), dict(count=33), dict(stride=0),
                        dict(stride=3), dict(use="008003"), dict(use="008001"), dict(at="008012")):
            with self.subTest(change=changes), self.assertRaises(ValueError):
                asm.render_note(dict(note, dataReads=[dict(note["dataReads"][0], **changes)]), image, "test")
        with self.assertRaisesRegex(ValueError, "index range"):
            asm.render_note(dict(note, dataReads=[dict(note["dataReads"][0], count=257)]),
                            image + bytes(512), "test")

    def test_word_move_requires_three_immediate_operands_and_the_exact_source_length(self):
        image = bytes.fromhex("A2 10 80 A0 DF 08 A9 06 00 54 00 80") + bytes(11)
        instructions = {op.bus: op for op in asm.walk(image, 0x8000, 4, 16, 16, {})}
        row = dict(at="808010", count=7, stride=1, use="008009")
        start, use, width, span = asm.data_read(image, row, instructions)
        self.assertEqual((start, use, width, span["length"]), (0x808010, 0x8009, 1, 7))
        for changes in (dict(at="008010"), dict(count=6), dict(count=8), dict(stride=2), dict(firstIndex=1)):
            with self.subTest(change=changes), self.assertRaises(ValueError):
                asm.data_read(image, dict(row, **changes), instructions)
        instructions[0x8000] = instructions[0x8000]._replace(raw=bytes.fromhex("AE 10 80"))
        with self.assertRaisesRegex(ValueError, "setup"):
            asm.data_read(image, row, instructions)

    def test_word_move_accepts_distinct_immediates_in_any_order(self):
        row = dict(at="008010", count=128, stride=1, use="008009")
        for triple in permutations(("A9 7F 00", "A2 10 80", "A0 80 03")):
            image = bytes.fromhex(" ".join(triple)+" 54 00 00") + bytes(132)
            ops = {op.bus: op for op in asm.walk(image, 0x8000, 4, 16, 16, {})}
            self.assertEqual(asm.data_read(image, row, ops)[3]["length"], 128)
        ops[0x8000] = ops[0x8003]
        with self.assertRaisesRegex(ValueError, "setup"):
            asm.data_read(image, row, ops)

    def test_store_and_long_operand_bank_mismatch_cannot_certify_table_data(self):
        row = dict(at="008010", count=2, stride=1, use="008000")
        for code in ("9D 10 80", "BF 10 80 80"):
            image = bytes.fromhex(code) + bytes(64)
            with self.assertRaises(ValueError):
                asm.data_read(image, row, {0x8000: asm.decode(image, 0x8000, 8, 8)})


if __name__ == "__main__":
    unittest.main()
