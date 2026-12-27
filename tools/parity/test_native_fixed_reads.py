"""Validate single absolute cartridge reads and their exact bank and byte width."""
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_lookup as lookup
from test_native_data_reads import fixture


def _trial(opcode=0xAD, target=0x8010, m=16, x=8):
    image, note = fixture()
    image = bytes([opcode]) + target.to_bytes(2, "little") + image[3:]
    note["blocks"][0].update(m=m, x=x, notes={"008000": "The input bank is zero."})
    note["dataReads"][0].update(count=1, stride=2, dbr="00", meaning="One fixed value.")
    return image, note, {0x8000: asm.decode(image, 0x8000, m, x)}


class FixedReads(unittest.TestCase):
    def test_render_and_lookup_include_only_the_bytes_the_cpu_reads(self):
        image, note, _ = _trial()
        doc, spans, _ = asm.render_note(note, image, "synthetic")
        self.assertEqual(spans[-1], asm.receipt(image, 0x8010, 2))
        self.assertIn("Fixed read with reviewed DBR `$00`", doc)
        for bus in (0x8010, 0x808011):
            result = lookup.listing("X1", image, note, bus=bus)
            self.assertEqual((result["dataReads"][0]["width"], result["dataReads"][0]["dbr"]), (2, "00"))
            self.assertIn("table read", result["instructions"][0]["match"])
        self.assertIsNone(lookup.listing("X1", image, note, bus=0x808012))

    def test_byte_and_word_readers_use_the_correct_register_width(self):
        for code in (0xAD, 0x6D, 0xED, 0x2D, 0x4D, 0x0D, 0x2C, 0xCD, 0xAE, 0xAC, 0xEC, 0xCC):
            for m, x in ((8, 16), (16, 8)):
                with self.subTest(opcode=code, m=m, x=x):
                    image, note, ops = _trial(code, m=m, x=x)
                    width = (x if code in (0xAE, 0xAC, 0xEC, 0xCC) else m) // 8
                    row = dict(note["dataReads"][0], stride=width)
                    start, readers, span = asm.table_footprint(image, row, ops)
                    self.assertEqual((start, readers, span["length"]), (0x8010, [(0x8000, width)], width))
                    with self.assertRaises(ValueError):
                        asm.table_footprint(image, dict(row, stride=3-width), ops)
                    unknown = dict(ops)
                    unknown[0x8000] = ops[0x8000]._replace(m=None, x=None)
                    with self.assertRaises(ValueError):
                        asm.table_footprint(image, row, unknown)

    def test_unknown_bank_mirror_wrong_operand_and_unproved_extent_are_rejected(self):
        image, note, ops = _trial()
        row = note["dataReads"][0]
        missing = row.copy()
        del missing["dbr"]
        for bad in (missing, *(dict(row, dbr=v) for v in (None, "?", "0", "000", 0, False, "80", "01")),
                    dict(row, at="808010"), dict(row, at="008011"), dict(row, stride=1),
                    dict(row, firstIndex=0), dict(row, count=2), dict(row, count=True),
                    dict(row, width=1), dict(row, use="008001")):
            with self.subTest(bad=bad), self.assertRaises(ValueError):
                asm.table_footprint(image, bad, ops)
        start, _, span = asm.table_footprint(image, dict(row, dbr="80", at="808010"), ops)
        self.assertEqual((start, span["length"]), (0x808010, 2))

    def test_exclude_ram_io_wram_and_words_straddling_a_bank_boundary(self):
        for bus in (0x000010, 0x801FFF, 0x862100, 0x004200, 0x006000, 0x807FFF,
                    0x7E8000, 0x7FFFFF, 0x00FFFF, 0x80FFFF):
            image, note, ops = _trial(target=bus & 0xFFFF)
            row = dict(note["dataReads"][0], at=f"{bus:06X}", dbr=f"{bus >> 16:02X}")
            with self.subTest(bus=bus), self.assertRaises(ValueError):
                asm.table_footprint(image + bytes(0x10000), row, ops)
        image, note, ops = _trial(target=0xFFFF, m=8)
        row = dict(note["dataReads"][0], at="00FFFF", stride=1)
        self.assertEqual(asm.data_read(image + bytes(0x10000), row, ops)[2], 1)

    def test_reject_writes_read_modify_writes_jumps_and_mixed_forms(self):
        for opcode in (0x8D, 0x0E, 0xEE, 0x9C, 0x4C, 0x20, 0x6C, 0xBD, 0xB9, 0xAF, 0x54):
            image, note, ops = _trial(opcode)
            with self.subTest(opcode=opcode), self.assertRaises(ValueError):
                asm.table_footprint(image, note["dataReads"][0], ops)
        image = bytes.fromhex("BD 10 80 BD 12 80") + bytes(14)
        ops = {op.bus: op for op in asm.walk(image, 0x8000, 2, 16, 8, {})}
        group = dict(at="008010", count=1, stride=4, uses=["008000", "008003"])
        self.assertEqual(asm.table_footprint(image, group, ops)[2]["length"], 4)
        with self.assertRaises(ValueError):
            asm.table_footprint(image, dict(group, dbr="00"), ops)


if __name__ == "__main__":
    unittest.main()
