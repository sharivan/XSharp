from hashlib import sha256
import json
import os
from pathlib import Path
import sys
from tempfile import TemporaryDirectory
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_lookup as lookup
import annotated_routines as asm


class NativeLookup(unittest.TestCase):
    def setUp(self):
        self.image = bytearray(32768)
        self.image[0:13] = bytes.fromhex("85 05 B5 05 B1 05 22 20 80 80 7C 10 80")
        self.image[16:20] = bytes.fromhex("20 80 21 80")
        self.image[32:34] = bytes.fromhex("6B 6B")
        self.note = {
            "game": "X1", "id": "subject", "title": "Example",
            "blocks": [
                {"at": "808000", "m": 8, "x": 16, "count": 5, "notes": {"808000": "Write first byte."}},
                {"at": "808020", "m": 8, "x": 16, "count": 1, "notes": {"808020": "Return."}},
            ],
            "fields": [{"base": "Slot", "offset": "+05", "size": 1,
                        "meaning": "First byte", "refs": ["808000"]}],
            "pointers": [
                {"at": "808007", "use": "808006", "target": "808020", "width": 3},
                {"at": "808010", "use": "80800A", "target": "808020", "width": 2, "bank": "80"},
                {"at": "808012", "use": "80800A", "target": "808021", "width": 2, "bank": "80"},
            ],
        }

    def find(self, **kwargs):
        return lookup.listing("X1", self.image, self.note, **kwargs)

    def test_short_and_long_pointers_share_the_target_but_keep_their_storage(self):
        result = self.find(bus=0x008020)
        self.assertEqual([p["encoded"] for p in result["pointers"]], ["20 80 80", "20 80"])
        self.assertEqual([p["fileOffset"] for p in result["pointers"]], ["000007", "000010"])
        self.assertEqual([(r["fileOffset"], r["length"]) for r in result["instructions"]],
                         [("000006", 4), ("00000A", 3), ("000020", 1)])
        self.assertEqual([r["source"] for r in result["instructions"]], ["80:8006", "80:800A", "80:8020"])
        self.assertEqual(result["instructions"][0]["match"], ["control transfer", "pointer target"])
        self.assertEqual(result["instructions"][1]["match"], ["pointer target"])
        self.assertEqual(result["instructions"][2]["match"], ["instruction"])
        self.assertEqual(self.find(bus=0x808011)["pointers"][0]["at"], "808010")
        self.assertEqual(len(self.find(bus=0x808011)["pointers"]), 1)
        self.assertEqual(len(self.find(bus=0x80800A)["pointers"]), 2)
        self.assertEqual(self.find(bus=0x808009)["instructions"][0]["match"], ["operand", "pointer storage"])

    def test_file_offsets_use_the_headerless_high_mirror(self):
        for pos in ("20", "0x0020", "000020"):
            bus = lookup.file_bus(self.image, pos)
            self.assertEqual(bus, 0x808020)
            self.assertEqual(self.find(bus=bus), self.find(bus=0x008020))
        self.assertEqual(lookup.file_bus(self.image * 2, "8000"), 0x818000)
        for token in ("8000", "0x8000", "-1", "", "1_2", " 0", "808000", "0000000", "80:00"):
            with self.assertRaises(ValueError):
                lookup.file_bus(self.image, token)

    def test_evidence_is_half_open_revision_specific_and_byte_checked(self):
        digest = sha256(self.image[16:20]).hexdigest()
        row = {"address": "$00:8010", "length": 4, "sha256": digest}
        other = {**row, "romSha1": asm.REVISIONS["X2"], "sha256": "0" * 64}
        with TemporaryDirectory() as root:
            path = Path(root) / "case.json"
            path.write_text(json.dumps({"romSha1": asm.REVISIONS["X1"], "spans": [row, row, other]}))
            query = lambda i: lookup.matching_spans("X1", self.image, i, [path])
            self.assertEqual(query(15), [])
            self.assertEqual(query(20), [])
            self.assertEqual(query(19), [{"path": "case.json", "ranges": [
                dict(address="00:8010", fileOffset="000010", length=4, index=3, sha256=digest)]}])
            self.image[19] ^= 1
            with self.assertRaisesRegex(ValueError, "different bytes"):
                query(16)

    def test_direct_page_filters_indexed_and_indirect_instructions(self):
        record = self.find(dp=5)
        self.assertEqual([r["source"] for r in record["instructions"]], ["80:8000"])
        self.assertEqual(record["fields"], self.note["fields"])
        self.assertEqual(record["pointers"], [])
        self.assertIsNone(self.find(dp=0x25))

    def test_unknown_addresses_and_unrelated_games_are_not_folded_onto_rom(self):
        self.assertIsNone(self.find(bus=0x000020))
        self.assertIsNone(self.find(bus=0x7F8020))
        self.assertIsNone(lookup.listing("X2", self.image, self.note, dp=5))
        for args in [{}, dict(dp=-1), dict(dp=256), dict(bus=0x1000000), dict(dp=2, bus=0x8000)]:
            with self.assertRaises(ValueError):
                self.find(**args)

    def test_rejects_wrong_pointer_evidence(self):
        self.image[16] = 0xFF
        with self.assertRaisesRegex(ValueError, "Pointer at"):
            self.find(bus=0x808020)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "The local X1 image is required")
class OriginalLookup(unittest.TestCase):
    def test_two_regions_at_one_pixel_have_distinct_records_and_a_shared_handler(self):
        image = asm.load_game("X1")
        first, second = [lookup.route("X1", image, 10, i) for i in (61, 62)]
        self.assertNotEqual(first["record"], second["record"])
        self.assertEqual([v["values"]["subtype"] for v in (first, second)], [10, 11])
        for row in [first, second]:
            self.assertEqual(row["directory"], "80:F5B0")
            self.assertEqual(row["word"], "80:F5B0")
            self.assertEqual((row["values"]["x"], row["values"]["y"]), (4704, 144))
        self.assertEqual(first["target"], second["target"])
        self.assertIsNotNone(first["longOperand"])
        for bad in [(16, 0), (-1, 0), (10, -1), (10, 9999)]:
            with self.assertRaises(ValueError):
                lookup.route("X1", image, *bad)


if __name__ == "__main__":
    unittest.main()
