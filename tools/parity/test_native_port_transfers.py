"""Transfer control, source bounds and zero-filled probes for the reviewed uploaders."""
import os
from pathlib import Path
from struct import pack, pack_into
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import audit_research_symbols as audit
import native_lookup
import native_port_transfers as pt


class HeaderGrammar(unittest.TestCase):
    def test_count_and_terminal_address_can_cross_bank_boundaries(self):
        for tail in range(1, 10):
            source = 0x810000-tail
            image = bytes(32768-tail) + pack("<HHBHH", 1, 0xFFFF, 0, 0, 0xABCD)
            rows, end = pt.envelope(image, source)
            self.assertEqual([r["count"] for r in rows], [1, 0])
            self.assertEqual(rows[1]["target"], "ABCD")
            self.assertEqual(pt.asm.offset(end), len(image))
            self.assertEqual(rows[1]["header"], pt.asm.label(pt.advance(source, 5)))

    def test_invalid_or_truncated_headers_and_destination_overflows(self):
        for data in (bytes(4), bytes(3), pack("<HH", 1, 0), pack("<HHB", 1, 5, 0),
                     pack("<HH", 2, 0xFFFF)+bytes(6), pack("<HHB", 1, 0, 0)*128+bytes(4)):
            with self.subTest(size=len(data)), self.assertRaises(ValueError):
                pt.envelope(data, 0x808000)

    def test_directory_masks_word_and_adds_bank_in_eight_bits(self):
        for base, bank, expected in ((0x808000, 0x81, 1), (0x008000, 0x85, 0x85)):
            for high in [0, 0x8000]:
                image = pack("<HB", high | 0x0123, bank)
                self.assertEqual(pt.target(image, base, 0), expected << 16 | 0x8123)


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_"+g) for g in pt.PROFILES),
                     "Requires all three USA images")
class TransferMetadata(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {g: pt.asm.load_game(g) for g in pt.PROFILES}
        cls.data = {g: pt.catalogue(g, im) for g, im in cls.images.items()}
        cls.fixture = {g: pt.control_fixture(cls.images[g], d) for g, d in cls.data.items()}

    def test_regeneration_distinct_intervals_aliases_and_output_exclusions(self):
        pt.asm.verify(pt.documents(self.data), pt.DEST)
        for g, expected in {"X1": (73, 60, 79, 100411, 11), "X2": (100, 86, 122, 117789, 25),
                            "X3": (100, 82, 116, 105079, 23)}.items():
            d = self.data[g]
            self.assertEqual((len(d["entries"]), d["streams"], d["blocks"],
                              d["opaqueBytes"], len(d["gaps"])), expected)
            self.assertEqual(d["crossings"], 3)
            self.assertEqual(d["headerBytes"], 4*(d["streams"]+d["blocks"]))
            offsets = set()
            for game, address, length, digest in audit.evidence_ranges(d, g):
                self.assertEqual(g, game)
                address = int(address.replace(":", ""), 16) if isinstance(address, str) else address
                audit.verify(self.images[g], address, length, digest, g)
                pos = pt.asm.offset(address)
                offsets.update(range(pos, pos+length))
            self.assertEqual(len(offsets), sum(d[k] for k in ("directoryBytes", "headerBytes", "opaqueBytes")))
            for gap in d["gaps"]:
                pos = int(gap["fileOffset"], 16)
                self.assertEqual(gap["size"], 1)
                self.assertNotIn(pos, offsets)
                with self.assertRaises(ValueError):
                    pt.locate(d, self.images[g], pos)
            for s in d["entries"]:
                for b in s.get("blocks", []):
                    pos = int(b["fileOffset"], 16)+4
                    self.assertFalse(any(self.fixture[g][pos:pos+b["count"]]))
            with self.assertRaisesRegex(ValueError, "self-reference"):
                pt.probe(self.fixture[g], d, 3)

    def test_physical_lookup_separates_header_and_opaque_bytes_without_export(self):
        d, im = self.data["X2"], self.images["X2"]
        pos = int(d["entries"][0]["startOffset"], 16)
        for i, role in enumerate(("count", "count", "destination", "destination", "opaque")):
            found, = native_lookup.matching_spans("X2", im, pos+i, [pt.DEST/"x2.json"])
            self.assertEqual(found["context"]["role"], role)
            self.assertNotIn("value", found["context"])
        self.assertFalse(pt.locate(d, im, 0x48009)["assigned"])
        self.assertTrue(pt.locate(d, im, 0x48008)["assigned"])

    def test_crossing_delayed_echoes_and_commands(self):
        for g, index in (("X1", 0x1A), ("X2", 0x25), ("X3", 0x4D)):
            d, fixture = self.data[g], self.fixture[g]
            fast = pt.probe(fixture, d, index, command=0xFA)
            slow = pt.probe(fixture, d, index, command=0xFA, delay=2)
            self.assertGreater(len(slow.trace), len(fast.trace))
            self.assertEqual(fast.writes, slow.writes)
            self.assertEqual(fast.byte(0x12), int(d["entries"][index]["after"][:2], 16))
            self.assertEqual(fast.word(0x10), 0x8000)
            self.assertEqual(fast.byte(2), 0xFA)

    def test_x3_disallows_other_mode_while_zero_bypasses_command(self):
        d, fixture = self.data["X3"], self.fixture["X3"]
        p = pt.PROFILES["X3"]
        cpu = pt.TransferProbe(fixture, p, 1, 0xFB)
        cpu.run(p.entry, stop={0x0080F5})
        self.assertEqual(cpu.pc, 0x0080F5)
        self.assertFalse(any(a & 65535 == 0x2140 for a, _ in cpu.writes))
        pt.probe(fixture, d, 0, command=0xFB)
        for alias, owner in ((0x2B, 0x2A), (0x32, 0x28)):
            self.assertEqual(d["entries"][alias]["aliasOf"], f"{owner:02X}")
            left, right = [pt.probe(fixture, d, i) for i in (alias, owner)]
            self.assertEqual((left.headers, left.zeroes), (right.headers, right.zeroes))

    def test_token_carry_avoids_zero_and_preserves_full_word_counter(self):
        p = pt.PROFILES["X1"]
        for count, token in [(252, 255), (253, 4), (254, 1), (256, 3), (257, 4)]:
            fixture = bytearray(self.fixture["X1"])
            start = 0x89FFFE
            pos = pt.asm.offset(start)
            pack_into("<HB", fixture, pt.asm.offset(p.directory)+3, 0x7FFE, 0)
            pack_into("<HH", fixture, pos, count, 0)
            fixture[pos+4:pos+count+8] = bytes(count+4)
            rows, end = pt.envelope(fixture, start)
            entry = dict(start=pt.asm.label(start), blocks=rows, after=pt.asm.label(end))
            cpu = pt.probe(bytes(fixture), dict(game="X1", entries=[{}, entry]), 1)
            self.assertEqual(cpu.zeroes, count)
            self.assertEqual(cpu.echo, token)


if __name__ == "__main__":
    unittest.main()
