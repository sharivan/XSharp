"""Reject malformed metadata and count overlapping or bank-crossing input only once."""
from hashlib import sha256
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_resource_streams as streams
from native_resource_streams import asm
import audit_research_symbols as audit


class StreamGrammar(unittest.TestCase):
    def test_x1_control_consumes_a_shared_byte_even_when_all_literals(self):
        src = bytes([0xFF, 0]) + bytes(8) + bytes(2)
        s = streams.scan("X1", src, 0x808000, 16)
        self.assertEqual(s, dict(inputBytes=12, outputBytes=16, controlBytes=2, literalBytes=8,
                                 sharedBytes=2, sharedUses=8, polls=0))
        for n in (0, 7, 15, 0x8001):
            with self.assertRaisesRegex(ValueError, "output size"):
                streams.scan("X1", src, 0x808000, n)
        with self.assertRaisesRegex(ValueError, "Truncated"):
            streams.scan("X1", src[:-1], 0x808000, 16)

    def test_lz_exact_eighth_slot_needs_no_prefetch_or_post_copy_poll(self):
        src = bytes([1]) + bytes(7) + bytes([12, 1])
        for g in ("X2", "X3"):
            stats = streams.scan(g, src, 0x008000, 10)
            self.assertTrue(stats["finalCopy"])
            self.assertEqual((stats["finalSlot"], stats["inputBytes"], stats["overlapped"]), (8, 10, 1))
            self.assertEqual((stats["polls"], stats["consecutivePollPairs"]), (1, 0))
            stats = streams.scan(g, src+bytes(2), 0x808000, 11)
            self.assertEqual((stats["polls"], stats["consecutivePollPairs"]), (3, 1))
            self.assertEqual((stats["finalSlot"], stats["inputBytes"]), (1, 12))

    def test_lz_rejects_short_oversized_or_out_of_history_tokens(self):
        for src in ("", "00", "80 04", "80 04 01", "40 00 00 01", "40 00 08 00",
                    "40 00 08 02", "40 00 0C 01", "40 00 09 01"):
            with self.subTest(data=src), self.assertRaises(ValueError):
                streams.scan("X2", bytes.fromhex(src), 0x008000, 3)

    def test_crossing_uses_separate_receipts_at_ffff_then_8000(self):
        image = bytes(0x7FFF)+bytes([4, 5, 6, 7])
        fragments = list(streams.fragments(image, 0x80FFFF, 4))
        self.assertEqual([(f["address"], f["fileOffset"], f["length"]) for f in fragments],
                         [("80:FFFF", "007FFF", 1), ("81:8000", "008000", 3)])
        self.assertEqual(fragments[1]["sha256"], sha256(bytes([5, 6, 7])).hexdigest())
        with self.assertRaises(ValueError):
            list(streams.fragments(image, 0x80FFFF, 5))
        with self.assertRaises(ValueError):
            list(streams.fragments(image, 0x7EFFFF, 4))

    def test_descriptor_formats_reject_invalid_bounds_and_unmapped_sources(self):
        for g, w in streams.WORKERS.items():
            image = bytearray(0x38000)
            p = asm.offset(w.directory)
            for address, size in [(0x008000, 32), (0x008000, 0), (0x7F8000, 32), (0x010001, 32)]:
                ptr, n = address.to_bytes(3, "little"), size.to_bytes(2, "little")
                image[p:p+5] = n+ptr if g == "X1" else ptr+n
                if address == 0x008000 and size:
                    self.assertEqual(streams.descriptor(g, image, 0), (w.directory, address, size))
                else:
                    with self.assertRaises(ValueError):
                        streams.descriptor(g, image, 0)
            for i in (-1, w.count):
                with self.assertRaises(ValueError):
                    streams.descriptor(g, image, i)


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_"+g) for g in streams.WORKERS),
                     "The three original revisions are required")
class StreamInventory(unittest.TestCase):
    def test_all_resources_and_disjoint_input_receipts(self):
        reports = {}
        for game, expected in {
            "X1": (169, 169, 555273, 16, 2764, 0),
            "X2": (165, 165, 446030, 13, 139641, 23),
            "X3": (221, 218, 558192, 17, 172310, 22),
        }.items():
            image = asm.load_game(game)
            reports[game] = data = streams.catalogue(game, image)
            totals = data["uniqueTotals"]
            self.assertEqual((data["entriesCount"], data["distinct"], totals["inputBytes"],
                              totals["crossings"], totals["polls"],
                              sum(r.get("finalSlot") == 8 for r in data["resources"])), expected)
            marked = bytearray(len(image))
            for key, address, length, digest in audit.evidence_ranges(data, game):
                self.assertEqual(key, game)
                offsets = audit.verify(image, address, length, digest, game)
                self.assertFalse(any(marked[offsets.start:offsets.stop]))
                marked[offsets.start:offsets.stop] = b"\x01"*length
            self.assertEqual(sum(marked), expected[2]+expected[0]*5)
        aliases = [(r["id"], r["aliasOf"]) for r in reports["X3"]["resources"] if "aliasOf" in r]
        self.assertEqual(aliases, [("DA", "D7"), ("DB", "D8"), ("DC", "D9")])
        asm.verify(streams.documents(reports), streams.DEST)


if __name__ == "__main__":
    unittest.main()
