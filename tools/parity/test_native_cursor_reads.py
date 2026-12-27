"""Exercise contiguous fields read from one operand while Y advances."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_lookup as lookup
from test_native_data_reads import fixture


class CursorReads(unittest.TestCase):
    def test_repeated_reader_lists_are_selected_by_position_then_by_code(self):
        image, note = fixture()
        template = note["dataReads"][0]
        note["dataReads"] = [dict(template, firstIndex=start, count=3, stride=2) for start in (0, 6, 12)]
        for position in range(18):
            for bus in (0x8010 + position, 0x808010 + position):
                hit = lookup.listing("X1", image, note, bus=bus)
                self.assertEqual([row["firstIndex"] for row in hit["dataReads"]], [6 * (position // 6)])
        code = lookup.listing("X1", image, note, bus=0x8000)
        self.assertEqual([row["firstIndex"] for row in code["dataReads"]], [0, 6, 12])
        self.assertIsNone(lookup.listing("X1", image, note, bus=0x8022))


    @staticmethod
    def chain():
        # A byte, a byte, a word and a word, all from $8100,Y.
        header = bytes.fromhex(
            "B9 00 81 9D 21 00 C8 B9 00 81 09 02 9D 22 00 C8 C2 21 "
            "B9 00 81 65 05 9D 05 00 C8 C8 B9 00 81 18 65 08 9D 08 00 C8 C8"
        )
        image = header + bytes(256 - len(header)) + bytes(range(60))
        _, note = fixture()
        note["blocks"][0].update(m=8, x=16, count=19)
        note["pointers"][0].update(target="008100")
        row = dict(at="008100", firstIndex=7, count=3, stride=6,
                   uses=["008000", "008007", "008012", "00801C"],
                   advanceThrough="008026", meaning="Use a common base and advance Y.")
        note["dataReads"] = [row]
        ops = {ins.bus: ins for ins in asm.walk(image, 0x8000, 19, 8, 16, {})}
        return image, note, ops

    def test_each_field_in_each_record_maps_to_the_correct_read(self):
        image, note, ops = self.chain()
        doc, spans, _ = asm.render_note(note, image, "synthetic")
        self.assertEqual(spans[-1], asm.receipt(image, 0x8107, 18))
        self.assertIn("00:8026", doc)
        accesses = ["00:8000", "00:8007", "00:8012", "00:8012", "00:801C", "00:801C"]
        for pos in range(18):
            report = lookup.listing("X1", image, note, bus=0x808107 + pos)
            self.assertEqual(report["dataReads"][0]["widths"], [1, 1, 2, 2])
            self.assertEqual([item["source"] for item in report["instructions"]], [accesses[pos % 6]])
        for pos in (0x8106, 0x8119):
            self.assertIsNone(lookup.listing("X1", image, note, bus=pos))


    def test_cursor_must_be_proven_by_the_actual_instruction_bytes(self):
        image, note, ops = self.chain()
        row = note["dataReads"][0]
        for pc in (0x8000, 0x8006, 0x800F, 0x8010, 0x8015, 0x801A, 0x801B, 0x8025, 0x8026):
            with self.subTest(missing=hex(pc)), self.assertRaises(ValueError):
                asm.table_footprint(image, row, {k: op for k, op in ops.items() if k != pc})
        for index, opcode in (
            (6, 0xEA), (6, 0x88), (6, 0xE8), (7, 0xBD), (8, 0x01), (16, 0xE2), (17, 0x30),
            (21, 0x80), (27, 0xEA), (31, 0xC8), (37, 0xEA), (38, 0xEA),
        ):
            with self.subTest(index=index, opcode=hex(opcode)):
                altered = image[:index] + bytes([opcode]) + image[index + 1:]
                with self.assertRaises(ValueError):
                    asm.table_footprint(altered, row, ops)
                with self.assertRaises(ValueError):
                    asm.render_note(note, altered, "synthetic")

    def test_cursor_rejects_missing_fields_mixed_modes_and_unbounded_extents(self):
        image, note, ops = self.chain()
        row = note["dataReads"][0]
        for changed in (
            dict(advanceThrough="008025"), dict(advanceThrough="008027"), dict(advanceThrough="008024"),
            dict(advanceThrough="018026"), dict(advanceThrough="007FFF"), dict(uses=row["uses"][1:]),
            dict(uses=list(reversed(row["uses"]))), dict(uses=row["uses"][:2]),
            dict(uses=row["uses"] + ["008026"]), dict(uses=row["uses"] + ["008000"]),
            dict(uses=["008000", "008007", "00801C", "008012"]), dict(stride=5), dict(stride=7),
            dict(firstIndex=False), dict(firstIndex=-1), dict(count=0), dict(count=10000),
            dict(use="008000"), dict(dbr="00"),
        ):
            with self.subTest(changed=changed), self.assertRaises(ValueError):
                asm.table_footprint(image, dict(row, **changed), ops)
        single = dict(row, use="008000", stride=1)
        del single["uses"]
        with self.assertRaises(ValueError):
            asm.table_footprint(image, single, ops)
        for field in (dict(x=8), dict(x=None), dict(m=16)):
            broken = dict(ops)
            broken[0x8007] = ops[0x8007]._replace(**field)
            with self.assertRaises(ValueError):
                asm.table_footprint(image, row, broken)

    def test_cursor_cannot_wrap_the_index_or_the_data_bank(self):
        image, note, _ = self.chain()
        row = note["dataReads"][0]
        padded = image + bytes(65536)
        for x, start in ((8, 238), (16, 0x7EF0)):
            ops = {op.bus: op for op in asm.walk(padded, 0x8000, 19, 8, x, {})}
            with self.assertRaises(ValueError):
                asm.table_footprint(padded, dict(row, firstIndex=start), ops)
            at, _, span = asm.table_footprint(padded, dict(row, firstIndex=start - 2), ops)
            self.assertEqual((at, span["length"]), (0x8100 + start - 2, 18))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the X2 USA image")
    def test_slidame_count_and_payload_queries_have_distinct_sources(self):
        image = asm.load_game("X2")
        note = asm.read_note(asm.SOURCE / "x2-actor-slidame.json")
        base = 0x06BF3D
        cursor = 20
        for index, count in enumerate((3, 3, 4, 4, 5, 5, 5, 5, 5, 6)):
            offset = int.from_bytes(asm.read(image, base + 2 * index, 2), "little")
            self.assertEqual((offset, asm.read(image, base + offset, 1)[0]), (cursor, count))
            for at, pc in ((base + offset, "01:B3B9"), (base + offset + 1, "01:B3D6"),
                           (base + offset + 6 * count, "01:B3F4")):
                hit = lookup.listing("X2", image, note, bus=at)
                self.assertEqual([op["source"] for op in hit["instructions"] if "table read" in op["match"]], [pc])
                self.assertEqual([r["firstIndex"] for r in hit["dataReads"] if r["at"] == "06BF3D"],
                                 [offset if pc == "01:B3B9" else offset + 1])
            cursor += 1 + count * 6
        self.assertEqual(base + cursor, 0x06C069)


if __name__ == "__main__":
    unittest.main()
