"""Indirect record receipts use a synthetic bank and no copyrighted fixture."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_lookup as lookup


def fixture():
    # A = selector, then read an unsigned byte, a word and one more byte.
    routine = bytes.fromhex("0A A8 C220 B94080 8D1000 E220 A000 B110 C8 C220 B110 E220 C8 C8 B110 60")
    image = bytearray(0x60)
    image[:len(routine)] = routine
    image[0x40:0x44] = bytes.fromhex("5080 5480")
    image[0x50:0x58] = bytes(range(8))
    note = dict(id="x1-test", game="X1", title="Synthetic directory", summary="Two records.",
                blocks=[dict(at="008000", count=16, m=8, x=8, role="Read all fields.", notes={"008000": "Two bytes per pointer."})],
                sources=["tools/parity/test_native_indirect_reads.py"],
                fields=[dict(base="WRAM", offset="$10", size=2, refs=["008007"], meaning="Pointer.")],
                pointers=[dict(at="008040", width=2, bank="00", use="008004", target="008050", meaning="First."),
                          dict(at="008042", width=2, bank="00", use="008004", target="008054", meaning="Second.")],
                dataReads=[dict(at="008050", count=2, stride=4, meaning="Two synthetic records.",
                                uses=["00800E", "008013", "008019"],
                                throughPointers=dict(table="008040", entry="008000", load="008004", store="008007", dp=0))],
                gaps=["Synthetic only."])
    return bytes(image), note


def instructions(image):
    return {op.bus: op for op in asm.walk(image, 0x8000, 16, 8, 8, {})}


class DirectoryReads(unittest.TestCase):
    def setUp(self):
        self.image, self.note = fixture()
        self.row = self.note["dataReads"][0]
        self.ops = instructions(self.image)

    def test_exact_fields_and_mirrors(self):
        source, layout, span = asm.table_footprint(self.image, self.row, self.ops)
        self.assertEqual((source, layout), (0x8050, [(0x800E, 1), (0x8013, 2), (0x8019, 1)]))
        self.assertEqual(span, asm.receipt(self.image, 0x8050, 8))
        text, spans, _ = asm.render_note(self.note, self.image, "synthetic")
        self.assertIn("Directory `00:8040`", text)
        self.assertEqual(spans[-1], span)
        for base in (0x8050, 0x808050):
            for i in range(8):
                result = lookup.listing("X1", self.image, self.note, bus=base + i)
                sites = [op["source"] for op in result["instructions"] if "table read" in op["match"]]
                self.assertEqual(sites, [["00:800E", "00:8013", "00:8013", "00:8019"][i % 4]])
                self.assertEqual(result["dataReads"][0]["widths"], [1, 2, 1])
        for address in (0x804F, 0x8058, 0x808058):
            self.assertIsNone(lookup.listing("X1", self.image, self.note, bus=address))

    def test_reject_wrong_bounds_aliases_and_mixed_declarations(self):
        for update in (dict(at="008040"), dict(count=True), dict(count=129), dict(count=3),
                       dict(stride=0), dict(stride=5), dict(stride=3), dict(firstIndex=0),
                       dict(advanceThrough="00801B"), dict(use="008013"), dict(dbr="00"),
                       dict(uses=self.row["uses"][:-1]), dict(uses=self.row["uses"][::-1]),
                       dict(uses=["00800E", "00800E"]), dict(uses=["008034"])):
            with self.subTest(update=update), self.assertRaises(ValueError):
                asm.table_footprint(self.image, dict(self.row, **update), self.ops)
        for update in (dict(entry="008020"), dict(dp=True), dict(dp=1), dict(table="008041"),
                       dict(table="018040"), dict(load="008007"), dict(store="00800E")):
            row = deepcopy(self.row)
            row["throughPointers"].update(update)
            with self.subTest(update=update), self.assertRaises(ValueError):
                asm.table_footprint(self.image, row, self.ops)

    def test_consumed_words_and_loop_indices_are_checked(self):
        for location, byte in ((0x42, 0x50), (0x42, 0x55), (0x0D, 1), (0x0F, 0x11),
                               (0x10, 0xEA), (0x12, 0x00), (0x18, 0xEA), (0x19, 0xB2)):
            changed = bytearray(self.image)
            changed[location] = byte
            with self.subTest(offset=location), self.assertRaises(ValueError):
                asm.table_footprint(bytes(changed), self.row, instructions(bytes(changed)))

    def test_every_executed_width_needs_a_review(self):
        for pc in self.ops:
            with self.subTest(pc=pc), self.assertRaises(ValueError):
                asm.table_footprint(self.image, self.row, {k: v for k, v in self.ops.items() if k != pc})
        for pc, op in self.ops.items():
            with self.subTest(width=pc), self.assertRaises(ValueError):
                asm.table_footprint(self.image, self.row, {**self.ops, pc: op._replace(m=24 - op.m)})

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Approved X3 USA required")
    def test_each_digit_payload_and_terminator_maps_to_its_own_instruction(self):
        image = asm.load_game("X3")
        note = asm.read_note(asm.SOURCE / "x3-shared-05c2a5.json")
        text, spans, _ = asm.render_note(note, image, asm.REVISIONS["X3"])
        self.assertIn("Directory `06:C84E`", text)
        self.assertEqual(spans[-1], {"address": "06:C862", "length": 80,
                                   "sha256": "81a77e460a81c9275320f9bd6f7a32ac3a4081b5b1d6bed6325f23f76d1431a3"})
        sites = ["05:C345", "05:C357", "05:C357", *(["05:C367"] * 4), "05:C345"]
        for i in range(80):
            report = lookup.listing("X3", image, note, bus=0x86C862 + i)
            selected = [op["source"] for op in report["instructions"] if "table read" in op["match"]]
            self.assertEqual(selected, [sites[i % 8]])


if __name__ == "__main__":
    unittest.main()
